using System;
using System.Globalization;

namespace Engine.Serialization
{
	// Token: 0x020000CB RID: 203
	[HumanReadableConverter(typeof(int))]
	internal class Int32HumanReadableConverter : IHumanReadableConverter
	{
		// Token: 0x060008D2 RID: 2258 RVA: 0x0002D010 File Offset: 0x0002B210
		public string ConvertToString(object value)
		{
			return ((int)value).ToString(CultureInfo.InvariantCulture);
		}

		// Token: 0x060008D3 RID: 2259 RVA: 0x0002D038 File Offset: 0x0002B238
		public object ConvertFromString(Type type, string data)
		{
			return int.Parse(data, CultureInfo.InvariantCulture);
		}
	}
}
