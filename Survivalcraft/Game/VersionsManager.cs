using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Xml.Linq;
using Engine;
using Engine.Serialization;
using XmlUtilities;

namespace Game
{
	// Token: 0x020003A1 RID: 929
	public static class VersionsManager
	{
		// Token: 0x1700044E RID: 1102
		// (get) Token: 0x06001EB6 RID: 7862 RVA: 0x001182C3 File Offset: 0x001164C3
		public static Platform Platform
		{
			get
			{
				return Platform.Android;
			}
		}

		// Token: 0x1700044F RID: 1103
		// (get) Token: 0x06001EB7 RID: 7863 RVA: 0x001182C6 File Offset: 0x001164C6
		public static BuildConfiguration BuildConfiguration
		{
			get
			{
				return BuildConfiguration.Release;
			}
		}

		// Token: 0x17000450 RID: 1104
		// (get) Token: 0x06001EB8 RID: 7864 RVA: 0x001182C9 File Offset: 0x001164C9
		// (set) Token: 0x06001EB9 RID: 7865 RVA: 0x001182D0 File Offset: 0x001164D0
		public static string Version { get; set; }

		// Token: 0x17000451 RID: 1105
		// (get) Token: 0x06001EBA RID: 7866 RVA: 0x001182D8 File Offset: 0x001164D8
		// (set) Token: 0x06001EBB RID: 7867 RVA: 0x001182DF File Offset: 0x001164DF
		public static string SerializationVersion { get; set; }

		// Token: 0x17000452 RID: 1106
		// (get) Token: 0x06001EBC RID: 7868 RVA: 0x001182E7 File Offset: 0x001164E7
		// (set) Token: 0x06001EBD RID: 7869 RVA: 0x001182EE File Offset: 0x001164EE
		public static string LastLaunchedVersion { get; set; }

		// Token: 0x06001EBE RID: 7870 RVA: 0x001182F8 File Offset: 0x001164F8
		static VersionsManager()
		{
			AssemblyName assemblyName = new AssemblyName(typeof(VersionsManager).GetTypeInfo().Assembly.FullName);
			VersionsManager.Version = string.Format("{0}.{1}.{2}.{3}-lj{4}", new object[]
			{
				assemblyName.Version.Major,
				assemblyName.Version.Minor,
				assemblyName.Version.Build,
				assemblyName.Version.Revision,
				"x25.01.17"
			});
			VersionsManager.SerializationVersion = string.Format("{0}.{1}", assemblyName.Version.Major, assemblyName.Version.Minor);
			Assembly[] array = TypeCache.LoadedAssemblies.ToArray<Assembly>();
			for (int i = 0; i < array.Length; i++)
			{
				foreach (TypeInfo definedType in array[i].DefinedTypes)
				{
					if (!definedType.IsAbstract && !definedType.IsInterface && typeof(VersionConverter).GetTypeInfo().IsAssignableFrom(definedType))
					{
						VersionConverter item = (VersionConverter)Activator.CreateInstance(definedType.AsType());
						VersionsManager.m_versionConverters.Add(item);
					}
				}
			}
		}

		// Token: 0x06001EBF RID: 7871 RVA: 0x0011846C File Offset: 0x0011666C
		public static void Initialize()
		{
			VersionsManager.LastLaunchedVersion = SettingsManager.LastLaunchedVersion;
			SettingsManager.LastLaunchedVersion = VersionsManager.Version;
			if (VersionsManager.Version != VersionsManager.LastLaunchedVersion)
			{
				AnalyticsManager.LogEvent("[VersionsManager] Upgrade game", new AnalyticsParameter[]
				{
					new AnalyticsParameter("LastVersion", VersionsManager.LastLaunchedVersion),
					new AnalyticsParameter("CurrentVersion", VersionsManager.Version)
				});
			}
		}

		// Token: 0x06001EC0 RID: 7872 RVA: 0x001184DC File Offset: 0x001166DC
		public static void UpgradeProjectXml(XElement projectNode)
		{
			string attributeValue = XmlUtils.GetAttributeValue<string>(projectNode, "Version", "1.0");
			if (attributeValue != VersionsManager.SerializationVersion)
			{
				List<VersionConverter> list = VersionsManager.FindTransform(attributeValue, VersionsManager.SerializationVersion, VersionsManager.m_versionConverters, 0);
				if (list == null)
				{
					throw new InvalidOperationException(string.Concat(new string[]
					{
						"Cannot find conversion path from version \"",
						attributeValue,
						"\" to version \"",
						VersionsManager.SerializationVersion,
						"\""
					}));
				}
				foreach (VersionConverter item in list)
				{
					Log.Information(string.Concat(new string[]
					{
						"Upgrading world version \"",
						item.SourceVersion,
						"\" to \"",
						item.TargetVersion,
						"\"."
					}));
					item.ConvertProjectXml(projectNode);
				}
				string attributeValue2 = XmlUtils.GetAttributeValue<string>(projectNode, "Version", "1.0");
				if (attributeValue2 != VersionsManager.SerializationVersion)
				{
					throw new InvalidOperationException(string.Concat(new string[]
					{
						"Upgrade produced invalid project version. Expected \"",
						VersionsManager.SerializationVersion,
						"\", found \"",
						attributeValue2,
						"\"."
					}));
				}
			}
		}

		// Token: 0x06001EC1 RID: 7873 RVA: 0x00118624 File Offset: 0x00116824
		public static void UpgradeWorld(string directoryName)
		{
			WorldInfo worldInfo = WorldsManager.GetWorldInfo(directoryName);
			if (worldInfo == null)
			{
				throw new InvalidOperationException("Cannot determine version of world at \"" + directoryName + "\"");
			}
			if (worldInfo.SerializationVersion != VersionsManager.SerializationVersion)
			{
				ProgressManager.UpdateProgress("Upgrading World To " + VersionsManager.SerializationVersion, 0f);
				List<VersionConverter> list = VersionsManager.FindTransform(worldInfo.SerializationVersion, VersionsManager.SerializationVersion, VersionsManager.m_versionConverters, 0);
				if (list == null)
				{
					throw new InvalidOperationException(string.Concat(new string[]
					{
						"Cannot find conversion path from version \"",
						worldInfo.SerializationVersion,
						"\" to version \"",
						VersionsManager.SerializationVersion,
						"\""
					}));
				}
				foreach (VersionConverter item in list)
				{
					Log.Information(string.Concat(new string[]
					{
						"Upgrading world version \"",
						item.SourceVersion,
						"\" to \"",
						item.TargetVersion,
						"\"."
					}));
					item.ConvertWorld(directoryName);
				}
				WorldInfo worldInfo2 = WorldsManager.GetWorldInfo(directoryName);
				if (worldInfo2.SerializationVersion != VersionsManager.SerializationVersion)
				{
					throw new InvalidOperationException(string.Concat(new string[]
					{
						"Upgrade produced invalid project version. Expected \"",
						VersionsManager.SerializationVersion,
						"\", found \"",
						worldInfo2.SerializationVersion,
						"\"."
					}));
				}
				AnalyticsManager.LogEvent("[VersionConverter] Upgrade world", new AnalyticsParameter[]
				{
					new AnalyticsParameter("SourceVersion", worldInfo.SerializationVersion),
					new AnalyticsParameter("TargetVersion", VersionsManager.SerializationVersion)
				});
			}
		}

		// Token: 0x06001EC2 RID: 7874 RVA: 0x001187E0 File Offset: 0x001169E0
		public static int CompareVersions(string v1, string v2)
		{
			string[] array = v1.Split(new char[]
			{
				'.'
			});
			string[] array2 = v2.Split(new char[]
			{
				'.'
			});
			for (int i = 0; i < MathUtils.Min(array.Length, array2.Length); i++)
			{
				int result;
				int result2;
				int num = (!int.TryParse(array[i], out result) || !int.TryParse(array2[i], out result2)) ? string.CompareOrdinal(array[i], array2[i]) : (result - result2);
				if (num != 0)
				{
					return num;
				}
			}
			return array.Length - array2.Length;
		}

		// Token: 0x06001EC3 RID: 7875 RVA: 0x00118860 File Offset: 0x00116A60
		public static List<VersionConverter> FindTransform(string sourceVersion, string targetVersion, IEnumerable<VersionConverter> converters, int depth)
		{
			if (depth > 100)
			{
				throw new InvalidOperationException("Too deep recursion when searching for version converters. Check for possible loops in transforms.");
			}
			if (sourceVersion == targetVersion)
			{
				return new List<VersionConverter>();
			}
			List<VersionConverter> result = null;
			int num = int.MaxValue;
			foreach (VersionConverter converter in converters)
			{
				if (converter.SourceVersion == sourceVersion)
				{
					List<VersionConverter> list = VersionsManager.FindTransform(converter.TargetVersion, targetVersion, converters, depth + 1);
					if (list != null && list.Count < num)
					{
						num = list.Count;
						list.Insert(0, converter);
						result = list;
					}
				}
			}
			return result;
		}

		// Token: 0x04001561 RID: 5473
		public static List<VersionConverter> m_versionConverters = new List<VersionConverter>();
	}
}
