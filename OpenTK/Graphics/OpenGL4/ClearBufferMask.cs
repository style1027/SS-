using System;

namespace OpenTK.Graphics.OpenGL4
{
	// Token: 0x0200068D RID: 1677
	[Flags]
	public enum ClearBufferMask
	{
		// Token: 0x0400644F RID: 25679
		None = 0,
		// Token: 0x04006450 RID: 25680
		DepthBufferBit = 256,
		// Token: 0x04006451 RID: 25681
		AccumBufferBit = 512,
		// Token: 0x04006452 RID: 25682
		StencilBufferBit = 1024,
		// Token: 0x04006453 RID: 25683
		ColorBufferBit = 16384,
		// Token: 0x04006454 RID: 25684
		CoverageBufferBitNv = 32768
	}
}
