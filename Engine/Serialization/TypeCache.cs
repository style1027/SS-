using System;
using System.Collections.Generic;
using System.Reflection;

namespace Engine.Serialization
{
	// Token: 0x020000E9 RID: 233
	public static class TypeCache
	{
		// Token: 0x1700010C RID: 268
		// (get) Token: 0x0600093B RID: 2363 RVA: 0x0002DE50 File Offset: 0x0002C050
		public static ReadOnlyList<Assembly> LoadedAssemblies
		{
			get
			{
				Dictionary<string, Type> typesByName = TypeCache.m_typesByName;
				ReadOnlyList<Assembly> result;
				lock (typesByName)
				{
					bool rescanAssemblies = TypeCache.m_rescanAssemblies;
					if (rescanAssemblies)
					{
						TypeCache.m_loadedAssemblies = new List<Assembly>(AppDomain.CurrentDomain.GetAssemblies());
						TypeCache.m_rescanAssemblies = false;
					}
					result = new ReadOnlyList<Assembly>(TypeCache.m_loadedAssemblies);
				}
				return result;
			}
		}

		// Token: 0x0600093C RID: 2364 RVA: 0x0002DEC0 File Offset: 0x0002C0C0
		static TypeCache()
		{
			TypeCache.AddShortTypeName("bool", typeof(bool).FullName);
			TypeCache.AddShortTypeName("sbyte", typeof(sbyte).FullName);
			TypeCache.AddShortTypeName("byte", typeof(byte).FullName);
			TypeCache.AddShortTypeName("short", typeof(short).FullName);
			TypeCache.AddShortTypeName("ushort", typeof(ushort).FullName);
			TypeCache.AddShortTypeName("int", typeof(int).FullName);
			TypeCache.AddShortTypeName("uint", typeof(uint).FullName);
			TypeCache.AddShortTypeName("long", typeof(long).FullName);
			TypeCache.AddShortTypeName("ulong", typeof(ulong).FullName);
			TypeCache.AddShortTypeName("float", typeof(float).FullName);
			TypeCache.AddShortTypeName("double", typeof(double).FullName);
			TypeCache.AddShortTypeName("char", typeof(char).FullName);
			TypeCache.AddShortTypeName("string", typeof(string).FullName);
			TypeCache.AddShortTypeName("Vector2", typeof(Vector2).FullName);
			TypeCache.AddShortTypeName("Vector3", typeof(Vector3).FullName);
			TypeCache.AddShortTypeName("Vector4", typeof(Vector4).FullName);
			TypeCache.AddShortTypeName("Quaternion", typeof(Quaternion).FullName);
			TypeCache.AddShortTypeName("Matrix", typeof(Matrix).FullName);
			TypeCache.AddShortTypeName("Color", typeof(Color).FullName);
			TypeCache.AddShortTypeName("Point2", typeof(Point2).FullName);
			TypeCache.AddShortTypeName("Point3", typeof(Point3).FullName);
			TypeCache.AddShortTypeName("Rectangle", typeof(Rectangle).FullName);
			TypeCache.AddShortTypeName("Box", typeof(Box).FullName);
			TypeCache.AddShortTypeName("BoundingRectangle", typeof(BoundingRectangle).FullName);
			TypeCache.AddShortTypeName("BoundingBox", typeof(BoundingBox).FullName);
			TypeCache.AddShortTypeName("BoundingCircle", typeof(BoundingCircle).FullName);
			TypeCache.AddShortTypeName("BoundingSphere", typeof(BoundingSphere).FullName);
			TypeCache.AddShortTypeName("Plane", typeof(Plane).FullName);
			TypeCache.AddShortTypeName("Ray2", typeof(Ray2).FullName);
			TypeCache.AddShortTypeName("Ray3", typeof(Ray3).FullName);
			AppDomain.CurrentDomain.AssemblyLoad += delegate(object <p0>, AssemblyLoadEventArgs <p1>)
			{
				Dictionary<string, Type> typesByName = TypeCache.m_typesByName;
				lock (typesByName)
				{
					TypeCache.m_rescanAssemblies = true;
				}
			};
		}

		// Token: 0x0600093D RID: 2365 RVA: 0x0002E224 File Offset: 0x0002C424
		public static bool IsKnownSystemAssembly(Assembly assembly)
		{
			string text = assembly.FullName.ToLower();
			bool flag = text.Contains("b77a5c561934e089");
			bool result;
			if (flag)
			{
				result = true;
			}
			else
			{
				bool flag2 = text.Contains("31bf3856ad364e35");
				if (flag2)
				{
					result = true;
				}
				else
				{
					bool flag3 = text.Contains("b03f5f7f11d50a3a");
					if (flag3)
					{
						result = true;
					}
					else
					{
						bool flag4 = text.Contains("89845dcd8080cc91");
						if (flag4)
						{
							result = true;
						}
						else
						{
							bool flag5 = text.Contains("opentk");
							if (flag5)
							{
								result = true;
							}
							else
							{
								bool flag6 = text.Contains("sharpdx");
								result = flag6;
							}
						}
					}
				}
			}
			return result;
		}

		// Token: 0x0600093E RID: 2366 RVA: 0x0002E2C4 File Offset: 0x0002C4C4
		public static Type FindType(string typeName, bool skipSystemAssemblies, bool throwIfNotFound)
		{
			Dictionary<string, Type> typesByName = TypeCache.m_typesByName;
			Type result;
			lock (typesByName)
			{
				Type value = null;
				bool flag2 = !TypeCache.m_typesByName.TryGetValue(typeName, out value);
				if (flag2)
				{
					string longTypeName = TypeCache.GetLongTypeName(typeName);
					foreach (Assembly loadedAssembly in TypeCache.LoadedAssemblies)
					{
						bool flag3 = !skipSystemAssemblies || !TypeCache.IsKnownSystemAssembly(loadedAssembly);
						if (flag3)
						{
							value = loadedAssembly.GetType(longTypeName);
							bool flag4 = value != null;
							if (flag4)
							{
								break;
							}
						}
					}
					bool flag5 = value == null;
					if (flag5)
					{
						if (throwIfNotFound)
						{
							throw new InvalidOperationException("Type \"" + longTypeName + "\" not found in any loaded assembly.");
						}
						return null;
					}
					else
					{
						TypeCache.m_typesByName.Add(typeName, value);
					}
				}
				result = value;
			}
			return result;
		}

		// Token: 0x0600093F RID: 2367 RVA: 0x0002E3E0 File Offset: 0x0002C5E0
		public static string GetShortTypeName(string longTypeName)
		{
			string value;
			bool flag = TypeCache.m_longToShort.TryGetValue(longTypeName, out value);
			string result;
			if (flag)
			{
				result = value;
			}
			else
			{
				result = longTypeName;
			}
			return result;
		}

		// Token: 0x06000940 RID: 2368 RVA: 0x0002E40C File Offset: 0x0002C60C
		public static string GetLongTypeName(string shortTypeName)
		{
			string value;
			bool flag = TypeCache.m_shortToLong.TryGetValue(shortTypeName, out value);
			string result;
			if (flag)
			{
				result = value;
			}
			else
			{
				result = shortTypeName;
			}
			return result;
		}

		// Token: 0x06000941 RID: 2369 RVA: 0x0002E435 File Offset: 0x0002C635
		private static void AddShortTypeName(string shortTypeName, string longTypeName)
		{
			TypeCache.m_shortToLong.Add(shortTypeName, longTypeName);
			TypeCache.m_longToShort.Add(longTypeName, shortTypeName);
		}

		// Token: 0x040003C9 RID: 969
		private static Dictionary<string, Type> m_typesByName = new Dictionary<string, Type>();

		// Token: 0x040003CA RID: 970
		private static Dictionary<string, string> m_shortToLong = new Dictionary<string, string>();

		// Token: 0x040003CB RID: 971
		private static Dictionary<string, string> m_longToShort = new Dictionary<string, string>();

		// Token: 0x040003CC RID: 972
		private static List<Assembly> m_loadedAssemblies = new List<Assembly>();

		// Token: 0x040003CD RID: 973
		private static bool m_rescanAssemblies = true;
	}
}
