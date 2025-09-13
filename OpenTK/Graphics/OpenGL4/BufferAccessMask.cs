using System;

namespace OpenTK.Graphics.OpenGL4
{
	// Token: 0x0200067D RID: 1661
	[Flags]
	public enum BufferAccessMask
	{
		// Token: 0x040063F2 RID: 25586
		MapReadBit = 1,
		// Token: 0x040063F3 RID: 25587
		MapWriteBit = 2,
		// Token: 0x040063F4 RID: 25588
		MapInvalidateRangeBit = 4,
		// Token: 0x040063F5 RID: 25589
		MapInvalidateBufferBit = 8,
		// Token: 0x040063F6 RID: 25590
		MapFlushExplicitBit = 16,
		// Token: 0x040063F7 RID: 25591
		MapUnsynchronizedBit = 32,
		// Token: 0x040063F8 RID: 25592
		MapPersistentBit = 64,
		// Token: 0x040063F9 RID: 25593
		MapCoherentBit = 128
	}
}
