using System;

namespace MessagePack
{
	// Token: 0x02000017 RID: 23
	internal enum ValueType : byte
	{
		// Token: 0x0400004E RID: 78
		Null,
		// Token: 0x0400004F RID: 79
		True,
		// Token: 0x04000050 RID: 80
		False,
		// Token: 0x04000051 RID: 81
		Double,
		// Token: 0x04000052 RID: 82
		Long,
		// Token: 0x04000053 RID: 83
		ULong,
		// Token: 0x04000054 RID: 84
		Decimal,
		// Token: 0x04000055 RID: 85
		String
	}
}
