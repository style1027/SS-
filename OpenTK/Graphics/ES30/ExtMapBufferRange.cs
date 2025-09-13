using System;

namespace OpenTK.Graphics.ES30
{
	// Token: 0x020007D4 RID: 2004
	public enum ExtMapBufferRange
	{
		// Token: 0x040083B2 RID: 33714
		MapReadBitExt = 1,
		// Token: 0x040083B3 RID: 33715
		MapWriteBitExt,
		// Token: 0x040083B4 RID: 33716
		MapInvalidateRangeBitExt = 4,
		// Token: 0x040083B5 RID: 33717
		MapInvalidateBufferBitExt = 8,
		// Token: 0x040083B6 RID: 33718
		MapFlushExplicitBitExt = 16,
		// Token: 0x040083B7 RID: 33719
		MapUnsynchronizedBitExt = 32
	}
}
