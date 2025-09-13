using System;

namespace OpenTK.Graphics.ES20
{
	// Token: 0x02000925 RID: 2341
	public enum ExtMapBufferRange
	{
		// Token: 0x04009ACD RID: 39629
		MapReadBitExt = 1,
		// Token: 0x04009ACE RID: 39630
		MapWriteBitExt,
		// Token: 0x04009ACF RID: 39631
		MapInvalidateRangeBitExt = 4,
		// Token: 0x04009AD0 RID: 39632
		MapInvalidateBufferBitExt = 8,
		// Token: 0x04009AD1 RID: 39633
		MapFlushExplicitBitExt = 16,
		// Token: 0x04009AD2 RID: 39634
		MapUnsynchronizedBitExt = 32
	}
}
