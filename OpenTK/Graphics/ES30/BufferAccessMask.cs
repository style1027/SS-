using System;

namespace OpenTK.Graphics.ES30
{
	// Token: 0x0200079D RID: 1949
	[Flags]
	public enum BufferAccessMask
	{
		// Token: 0x04007F4C RID: 32588
		MapReadBit = 1,
		// Token: 0x04007F4D RID: 32589
		MapWriteBit = 2,
		// Token: 0x04007F4E RID: 32590
		MapInvalidateRangeBit = 4,
		// Token: 0x04007F4F RID: 32591
		MapInvalidateBufferBit = 8,
		// Token: 0x04007F50 RID: 32592
		MapFlushExplicitBit = 16,
		// Token: 0x04007F51 RID: 32593
		MapUnsynchronizedBit = 32
	}
}
