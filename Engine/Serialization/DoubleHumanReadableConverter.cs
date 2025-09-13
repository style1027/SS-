using System;
using System.Globalization;

namespace Engine.Serialization
{
	// Token: 0x020000BC RID: 188
	[HumanReadableConverter(typeof(double))]
	internal class DoubleHumanReadableConverter : IHumanReadableConverter
	{
		// Token: 0x06000869 RID: 2153 RVA: 0x0002BFDC File Offset: 0x0002A1DC
		public string ConvertToString(object value)
		{
			return ((double)value).ToString("R", CultureInfo.InvariantCulture);
		}

		// Token: 0x0600086A RID: 2154 RVA: 0x0002C008 File Offset: 0x0002A208
		public object ConvertFromString(Type type, string data)
		{
			return double.Parse(data, CultureInfo.InvariantCulture);
		}
	}
}
