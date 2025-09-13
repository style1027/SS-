using System;
using System.Globalization;

namespace Engine.Serialization
{
	// Token: 0x020000B3 RID: 179
	[HumanReadableConverter(typeof(byte))]
	internal class ByteHumanReadableConverter : IHumanReadableConverter
	{
		// Token: 0x0600084D RID: 2125 RVA: 0x0002BAA4 File Offset: 0x00029CA4
		public string ConvertToString(object value)
		{
			return ((byte)value).ToString(CultureInfo.InvariantCulture);
		}

		// Token: 0x0600084E RID: 2126 RVA: 0x0002BACC File Offset: 0x00029CCC
		public object ConvertFromString(Type type, string data)
		{
			return byte.Parse(data, CultureInfo.InvariantCulture);
		}
	}
}
