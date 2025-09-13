using System;

namespace OpenTK.Graphics.ES30
{
	// Token: 0x020007A6 RID: 1958
	[Flags]
	public enum ClearBufferMask
	{
		// Token: 0x04007F7E RID: 32638
		DepthBufferBit = 256,
		// Token: 0x04007F7F RID: 32639
		AccumBufferBit = 512,
		// Token: 0x04007F80 RID: 32640
		StencilBufferBit = 1024,
		// Token: 0x04007F81 RID: 32641
		ColorBufferBit = 16384,
		// Token: 0x04007F82 RID: 32642
		CoverageBufferBitNv = 32768
	}
}
