using System;
using System.Globalization;

namespace Engine.Serialization
{
	// Token: 0x020000EE RID: 238
	[HumanReadableConverter(typeof(ulong))]
	internal class UInt64HumanReadableConverter : IHumanReadableConverter
	{
		// Token: 0x0600094E RID: 2382 RVA: 0x0002E53C File Offset: 0x0002C73C
		public string ConvertToString(object value)
		{
			return ((ulong)value).ToString(CultureInfo.InvariantCulture);
		}

		// Token: 0x0600094F RID: 2383 RVA: 0x0002E564 File Offset: 0x0002C764
		public object ConvertFromString(Type type, string data)
		{
			return ulong.Parse(data, CultureInfo.InvariantCulture);
		}
	}
}
