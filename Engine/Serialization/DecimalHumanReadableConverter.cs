using System;
using System.Globalization;

namespace Engine.Serialization
{
	// Token: 0x020000BA RID: 186
	[HumanReadableConverter(typeof(decimal))]
	internal class DecimalHumanReadableConverter : IHumanReadableConverter
	{
		// Token: 0x06000863 RID: 2147 RVA: 0x0002BF5C File Offset: 0x0002A15C
		public string ConvertToString(object value)
		{
			return ((decimal)value).ToString("R", CultureInfo.InvariantCulture);
		}

		// Token: 0x06000864 RID: 2148 RVA: 0x0002BF88 File Offset: 0x0002A188
		public object ConvertFromString(Type type, string data)
		{
			return decimal.Parse(data, CultureInfo.InvariantCulture);
		}
	}
}
