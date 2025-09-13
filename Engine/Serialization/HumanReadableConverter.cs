using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;

namespace Engine.Serialization
{
	// Token: 0x020000C5 RID: 197
	public static class HumanReadableConverter
	{
		// Token: 0x0600089E RID: 2206 RVA: 0x0002C784 File Offset: 0x0002A984
		public static string ConvertToString(object value)
		{
			Type type = value.GetType();
			string result;
			try
			{
				result = HumanReadableConverter.GetConverter(type, true).ConvertToString(value);
			}
			catch (Exception innerException)
			{
				throw new InvalidOperationException("Cannot convert value of type \"" + type.FullName + "\" to string.", innerException);
			}
			return result;
		}

		// Token: 0x0600089F RID: 2207 RVA: 0x0002C7DC File Offset: 0x0002A9DC
		public static bool TryConvertFromString(Type type, string data, out object result)
		{
			bool result2;
			try
			{
				result = HumanReadableConverter.GetConverter(type, true).ConvertFromString(type, data);
				result2 = true;
			}
			catch (Exception)
			{
				result = null;
				result2 = false;
			}
			return result2;
		}

		// Token: 0x060008A0 RID: 2208 RVA: 0x0002C81C File Offset: 0x0002AA1C
		public static bool TryConvertFromString<T>(string data, out T result)
		{
			object result2;
			bool flag = HumanReadableConverter.TryConvertFromString(typeof(T), data, out result2);
			bool result3;
			if (flag)
			{
				result = (T)((object)result2);
				result3 = true;
			}
			else
			{
				result = default(T);
				result3 = false;
			}
			return result3;
		}

		// Token: 0x060008A1 RID: 2209 RVA: 0x0002C860 File Offset: 0x0002AA60
		public static object ConvertFromString(Type type, string data)
		{
			object result;
			try
			{
				result = HumanReadableConverter.GetConverter(type, true).ConvertFromString(type, data);
			}
			catch
			{
				result = Guid.Empty;
			}
			return result;
		}

		// Token: 0x060008A2 RID: 2210 RVA: 0x0002C8A0 File Offset: 0x0002AAA0
		public static T ConvertFromString<T>(string data)
		{
			return (T)((object)HumanReadableConverter.ConvertFromString(typeof(T), data));
		}

		// Token: 0x060008A3 RID: 2211 RVA: 0x0002C8C8 File Offset: 0x0002AAC8
		public static bool IsTypeSupported(Type type)
		{
			return HumanReadableConverter.GetConverter(type, false) != null;
		}

		// Token: 0x060008A4 RID: 2212 RVA: 0x0002C8E4 File Offset: 0x0002AAE4
		public static string ValuesListToString<T>(char separator, params T[] values)
		{
			string[] array = new string[values.Length];
			for (int i = 0; i < values.Length; i++)
			{
				array[i] = HumanReadableConverter.ConvertToString(values[i]);
			}
			return string.Join(separator.ToString(), array);
		}

		// Token: 0x060008A5 RID: 2213 RVA: 0x0002C934 File Offset: 0x0002AB34
		public static T[] ValuesListFromString<T>(char separator, string data)
		{
			bool flag = !string.IsNullOrEmpty(data);
			T[] result;
			if (flag)
			{
				string[] array = data.Split(new char[]
				{
					separator
				});
				T[] array2 = new T[array.Length];
				for (int i = 0; i < array.Length; i++)
				{
					array2[i] = HumanReadableConverter.ConvertFromString<T>(array[i]);
				}
				result = array2;
			}
			else
			{
				result = new T[0];
			}
			return result;
		}

		// Token: 0x060008A6 RID: 2214 RVA: 0x0002C9A0 File Offset: 0x0002ABA0
		private static IHumanReadableConverter GetConverter(Type type, bool throwIfNotFound)
		{
			bool flag = type == null;
			if (flag)
			{
				throw new ArgumentNullException("type");
			}
			Dictionary<Type, IHumanReadableConverter> humanReadableConvertersByType = HumanReadableConverter.m_humanReadableConvertersByType;
			IHumanReadableConverter result;
			lock (humanReadableConvertersByType)
			{
				IHumanReadableConverter value;
				bool flag3 = !HumanReadableConverter.m_humanReadableConvertersByType.TryGetValue(type, out value);
				if (flag3)
				{
					HumanReadableConverter.ScanAssembliesForConverters();
					bool flag4 = !HumanReadableConverter.m_humanReadableConvertersByType.TryGetValue(type, out value);
					if (flag4)
					{
						bool flag5 = value == null;
						if (flag5)
						{
							foreach (KeyValuePair<Type, IHumanReadableConverter> item in HumanReadableConverter.m_humanReadableConvertersByType)
							{
								bool flag6 = type.GetTypeInfo().IsSubclassOf(item.Key);
								if (flag6)
								{
									value = item.Value;
									break;
								}
							}
						}
						HumanReadableConverter.m_humanReadableConvertersByType.Add(type, value);
					}
				}
				bool flag7 = value != null;
				if (flag7)
				{
					result = value;
				}
				else
				{
					if (throwIfNotFound)
					{
						throw new InvalidOperationException("IHumanReadableConverter for type \"" + type.FullName + "\" not found in any loaded assembly.");
					}
					result = null;
				}
			}
			return result;
		}

		// Token: 0x060008A7 RID: 2215 RVA: 0x0002CAE4 File Offset: 0x0002ACE4
		private static void ScanAssembliesForConverters()
		{
			foreach (Assembly item in from a in TypeCache.LoadedAssemblies
			where !TypeCache.IsKnownSystemAssembly(a)
			select a)
			{
				bool flag = !HumanReadableConverter.m_scannedAssemblies.Contains(item);
				if (flag)
				{
					foreach (TypeInfo definedType in item.DefinedTypes)
					{
						HumanReadableConverterAttribute customAttribute = definedType.GetCustomAttribute<HumanReadableConverterAttribute>();
						bool flag2 = customAttribute != null && !HumanReadableConverter.m_humanReadableConvertersByType.ContainsKey(customAttribute.Type);
						if (flag2)
						{
							IHumanReadableConverter value = (IHumanReadableConverter)Activator.CreateInstance(definedType.AsType());
							HumanReadableConverter.m_humanReadableConvertersByType.Add(customAttribute.Type, value);
						}
					}
					HumanReadableConverter.m_scannedAssemblies.Add(item);
				}
			}
		}

		// Token: 0x040003C3 RID: 963
		private static Dictionary<Type, IHumanReadableConverter> m_humanReadableConvertersByType = new Dictionary<Type, IHumanReadableConverter>();

		// Token: 0x040003C4 RID: 964
		private static HashSet<Assembly> m_scannedAssemblies = new HashSet<Assembly>();
	}
}
