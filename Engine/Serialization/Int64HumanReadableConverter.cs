using System;
using System.Globalization;

namespace Engine.Serialization
{
	// Token: 0x020000CD RID: 205
	[HumanReadableConverter(typeof(long))]
	internal class Int64HumanReadableConverter : IHumanReadableConverter
	{
		// Token: 0x060008D8 RID: 2264 RVA: 0x0002D084 File Offset: 0x0002B284
		public string ConvertToString(object value)
		{
			return ((long)value).ToString(CultureInfo.InvariantCulture);
		}

		// Token: 0x060008D9 RID: 2265 RVA: 0x0002D0AC File Offset: 0x0002B2AC
		public object ConvertFromString(Type type, string data)
		{
			return long.Parse(data, CultureInfo.InvariantCulture);
		}
	}
}
