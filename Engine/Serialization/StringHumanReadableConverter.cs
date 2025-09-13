using System;

namespace Engine.Serialization
{
	// Token: 0x020000E6 RID: 230
	[HumanReadableConverter(typeof(string))]
	internal class StringHumanReadableConverter : IHumanReadableConverter
	{
		// Token: 0x06000934 RID: 2356 RVA: 0x0002DDF0 File Offset: 0x0002BFF0
		public string ConvertToString(object value)
		{
			return (string)value;
		}

		// Token: 0x06000935 RID: 2357 RVA: 0x0002DE08 File Offset: 0x0002C008
		public object ConvertFromString(Type type, string data)
		{
			return data;
		}
	}
}
