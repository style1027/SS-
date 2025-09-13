using System;

namespace OpenTK.Graphics.ES11
{
	// Token: 0x02000A3B RID: 2619
	public enum ExtMapBufferRange
	{
		// Token: 0x0400ABB6 RID: 43958
		MapReadBitExt = 1,
		// Token: 0x0400ABB7 RID: 43959
		MapWriteBitExt,
		// Token: 0x0400ABB8 RID: 43960
		MapInvalidateRangeBitExt = 4,
		// Token: 0x0400ABB9 RID: 43961
		MapInvalidateBufferBitExt = 8,
		// Token: 0x0400ABBA RID: 43962
		MapFlushExplicitBitExt = 16,
		// Token: 0x0400ABBB RID: 43963
		MapUnsynchronizedBitExt = 32
	}
}
