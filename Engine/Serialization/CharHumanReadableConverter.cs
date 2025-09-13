using System;

namespace Engine.Serialization
{
	// Token: 0x020000B5 RID: 181
	[HumanReadableConverter(typeof(char))]
	internal class CharHumanReadableConverter : IHumanReadableConverter
	{
		// Token: 0x06000853 RID: 2131 RVA: 0x0002BB18 File Offset: 0x00029D18
		public string ConvertToString(object value)
		{
			return ((char)value).ToString();
		}

		// Token: 0x06000854 RID: 2132 RVA: 0x0002BB38 File Offset: 0x00029D38
		public object ConvertFromString(Type type, string data)
		{
			return data[0];
		}
	}
}
