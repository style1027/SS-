using System;
using System.Collections.Generic;
using System.Linq;
using Engine;

namespace Game
{
	// Token: 0x020002BD RID: 701
	public static class EnumUtils
	{
		// Token: 0x06001892 RID: 6290 RVA: 0x000E5400 File Offset: 0x000E3600
		public static string GetEnumName(Type type, int value)
		{
			int num = EnumUtils.GetEnumValues(type).IndexOf(value);
			if (num >= 0)
			{
				return EnumUtils.GetEnumNames(type)[num];
			}
			return "<invalid enum>";
		}

		// Token: 0x06001893 RID: 6291 RVA: 0x000E5430 File Offset: 0x000E3630
		public static IList<string> GetEnumNames(Type type)
		{
			return EnumUtils.Cache.Query(type).Names;
		}

		// Token: 0x06001894 RID: 6292 RVA: 0x000E5442 File Offset: 0x000E3642
		public static IList<int> GetEnumValues(Type type)
		{
			return EnumUtils.Cache.Query(type).Values;
		}

		// Token: 0x0200066E RID: 1646
		public struct NamesValues
		{
			// Token: 0x04002192 RID: 8594
			public ReadOnlyList<string> Names;

			// Token: 0x04002193 RID: 8595
			public ReadOnlyList<int> Values;
		}

		// Token: 0x0200066F RID: 1647
		public static class Cache
		{
			// Token: 0x06002F63 RID: 12131 RVA: 0x00164024 File Offset: 0x00162224
			public static EnumUtils.NamesValues Query(Type type)
			{
				Dictionary<Type, EnumUtils.NamesValues> namesValuesByType = EnumUtils.Cache.m_namesValuesByType;
				EnumUtils.NamesValues result;
				lock (namesValuesByType)
				{
					EnumUtils.NamesValues value;
					if (!EnumUtils.Cache.m_namesValuesByType.TryGetValue(type, out value))
					{
						value = new EnumUtils.NamesValues
						{
							Names = new ReadOnlyList<string>(new List<string>(Enum.GetNames(type))),
							Values = new ReadOnlyList<int>(new List<int>(Enum.GetValues(type).Cast<int>()))
						};
						EnumUtils.Cache.m_namesValuesByType.Add(type, value);
					}
					EnumUtils.NamesValues namesValues = value;
					result = namesValues;
				}
				return result;
			}

			// Token: 0x04002194 RID: 8596
			public static Dictionary<Type, EnumUtils.NamesValues> m_namesValuesByType = new Dictionary<Type, EnumUtils.NamesValues>();
		}
	}
}
