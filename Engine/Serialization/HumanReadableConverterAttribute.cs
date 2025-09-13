using System;

namespace Engine.Serialization
{
	// Token: 0x020000C6 RID: 198
	[AttributeUsage(AttributeTargets.Class)]
	public class HumanReadableConverterAttribute : Attribute
	{
		// Token: 0x060008A9 RID: 2217 RVA: 0x0002CC26 File Offset: 0x0002AE26
		public HumanReadableConverterAttribute(Type type)
		{
			this.Type = type;
		}

		// Token: 0x040003C5 RID: 965
		public Type Type;
	}
}
