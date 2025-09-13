using System;

namespace Engine.Serialization
{
	// Token: 0x020000C1 RID: 193
	[HumanReadableConverter(typeof(Enum))]
	internal class EnumHumanReadableConverter : IHumanReadableConverter
	{
		// Token: 0x06000892 RID: 2194 RVA: 0x0002C658 File Offset: 0x0002A858
		public string ConvertToString(object value)
		{
			return ((Enum)value).ToString();
		}

		// Token: 0x06000893 RID: 2195 RVA: 0x0002C678 File Offset: 0x0002A878
		public object ConvertFromString(Type type, string data)
		{
			return Enum.Parse(type, data, false);
		}
	}
}
