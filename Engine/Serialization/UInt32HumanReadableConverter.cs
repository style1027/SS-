using System;
using System.Globalization;

namespace Engine.Serialization
{
	// Token: 0x020000EC RID: 236
	[HumanReadableConverter(typeof(uint))]
	internal class UInt32HumanReadableConverter : IHumanReadableConverter
	{
		// Token: 0x06000948 RID: 2376 RVA: 0x0002E4C8 File Offset: 0x0002C6C8
		public string ConvertToString(object value)
		{
			return ((uint)value).ToString(CultureInfo.InvariantCulture);
		}

		// Token: 0x06000949 RID: 2377 RVA: 0x0002E4F0 File Offset: 0x0002C6F0
		public object ConvertFromString(Type type, string data)
		{
			return uint.Parse(data, CultureInfo.InvariantCulture);
		}
	}
}
