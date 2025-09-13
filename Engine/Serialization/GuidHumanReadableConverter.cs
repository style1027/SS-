using System;

namespace Engine.Serialization
{
	// Token: 0x020000C2 RID: 194
	[HumanReadableConverter(typeof(Guid))]
	internal class GuidHumanReadableConverter : IHumanReadableConverter
	{
		// Token: 0x06000895 RID: 2197 RVA: 0x0002C69C File Offset: 0x0002A89C
		public string ConvertToString(object value)
		{
			return ((Guid)value).ToString("D");
		}

		// Token: 0x06000896 RID: 2198 RVA: 0x0002C6C4 File Offset: 0x0002A8C4
		public object ConvertFromString(Type type, string data)
		{
			object result;
			try
			{
				result = new Guid(data);
			}
			catch
			{
				result = Guid.Empty;
			}
			return result;
		}
	}
}
