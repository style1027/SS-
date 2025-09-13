using System;
using Engine.Serialization;

namespace TemplatesDatabase
{
	// Token: 0x02000007 RID: 7
	[HumanReadableConverter(typeof(ProceduralValue))]
	public class ProceduralValueStringConverter : IHumanReadableConverter
	{
		// Token: 0x06000051 RID: 81 RVA: 0x00003580 File Offset: 0x00001780
		public string ConvertToString(object value)
		{
			return ((ProceduralValue)value).Procedure;
		}

		// Token: 0x06000052 RID: 82 RVA: 0x00003590 File Offset: 0x00001790
		public object ConvertFromString(Type type, string data)
		{
			return new ProceduralValue
			{
				Procedure = data
			};
		}
	}
}
