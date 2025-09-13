using System;
using System.Globalization;

namespace Engine.Serialization
{
	// Token: 0x020000C9 RID: 201
	[HumanReadableConverter(typeof(short))]
	internal class Int16HumanReadableConverter : IHumanReadableConverter
	{
		// Token: 0x060008CC RID: 2252 RVA: 0x0002CF9C File Offset: 0x0002B19C
		public string ConvertToString(object value)
		{
			return ((short)value).ToString(CultureInfo.InvariantCulture);
		}

		// Token: 0x060008CD RID: 2253 RVA: 0x0002CFC4 File Offset: 0x0002B1C4
		public object ConvertFromString(Type type, string data)
		{
			return short.Parse(data, CultureInfo.InvariantCulture);
		}
	}
}
