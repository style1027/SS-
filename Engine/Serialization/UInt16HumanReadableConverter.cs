using System;
using System.Globalization;

namespace Engine.Serialization
{
	// Token: 0x020000EA RID: 234
	[HumanReadableConverter(typeof(ushort))]
	internal class UInt16HumanReadableConverter : IHumanReadableConverter
	{
		// Token: 0x06000942 RID: 2370 RVA: 0x0002E454 File Offset: 0x0002C654
		public string ConvertToString(object value)
		{
			return ((ushort)value).ToString(CultureInfo.InvariantCulture);
		}

		// Token: 0x06000943 RID: 2371 RVA: 0x0002E47C File Offset: 0x0002C67C
		public object ConvertFromString(Type type, string data)
		{
			return ushort.Parse(data, CultureInfo.InvariantCulture);
		}
	}
}
