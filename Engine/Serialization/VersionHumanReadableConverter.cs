using System;

namespace Engine.Serialization
{
	// Token: 0x020000F6 RID: 246
	[HumanReadableConverter(typeof(Version))]
	internal class VersionHumanReadableConverter : IHumanReadableConverter
	{
		// Token: 0x06000966 RID: 2406 RVA: 0x0002E8DC File Offset: 0x0002CADC
		public string ConvertToString(object value)
		{
			return ((Version)value).ToString();
		}

		// Token: 0x06000967 RID: 2407 RVA: 0x0002E8FC File Offset: 0x0002CAFC
		public object ConvertFromString(Type type, string data)
		{
			return Version.Parse(data);
		}
	}
}
