using System;

namespace OpenTK.Graphics.OpenGL4
{
	// Token: 0x0200062E RID: 1582
	public enum ArbMapBufferRange
	{
		// Token: 0x04006150 RID: 24912
		MapReadBit = 1,
		// Token: 0x04006151 RID: 24913
		MapWriteBit,
		// Token: 0x04006152 RID: 24914
		MapInvalidateRangeBit = 4,
		// Token: 0x04006153 RID: 24915
		MapInvalidateBufferBit = 8,
		// Token: 0x04006154 RID: 24916
		MapFlushExplicitBit = 16,
		// Token: 0x04006155 RID: 24917
		MapUnsynchronizedBit = 32
	}
}
