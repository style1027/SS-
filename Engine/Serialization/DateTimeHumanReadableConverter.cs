using System;
using System.Globalization;

namespace Engine.Serialization
{
	// Token: 0x020000B9 RID: 185
	[HumanReadableConverter(typeof(DateTime))]
	internal class DateTimeHumanReadableConverter : IHumanReadableConverter
	{
		// Token: 0x06000860 RID: 2144 RVA: 0x0002BEFC File Offset: 0x0002A0FC
		public string ConvertToString(object value)
		{
			return ((DateTime)value).Ticks.ToString(CultureInfo.InvariantCulture);
		}

		// Token: 0x06000861 RID: 2145 RVA: 0x0002BF2C File Offset: 0x0002A12C
		public object ConvertFromString(Type type, string data)
		{
			return new DateTime(long.Parse(data, CultureInfo.InvariantCulture));
		}
	}
}
