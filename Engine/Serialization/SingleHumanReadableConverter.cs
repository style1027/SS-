using System;
using System.Globalization;

namespace Engine.Serialization
{
	// Token: 0x020000E2 RID: 226
	[HumanReadableConverter(typeof(float))]
	internal class SingleHumanReadableConverter : IHumanReadableConverter
	{
		// Token: 0x06000928 RID: 2344 RVA: 0x0002DD24 File Offset: 0x0002BF24
		public string ConvertToString(object value)
		{
			return ((float)value).ToString("R", CultureInfo.InvariantCulture);
		}

		// Token: 0x06000929 RID: 2345 RVA: 0x0002DD50 File Offset: 0x0002BF50
		public object ConvertFromString(Type type, string data)
		{
			return float.Parse(data, CultureInfo.InvariantCulture);
		}
	}
}
