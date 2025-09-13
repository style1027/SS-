using System;

namespace OpenTK.Graphics.ES10
{
	// Token: 0x020004D8 RID: 1240
	[Flags]
	public enum ClearBufferMask
	{
		// Token: 0x04004BEF RID: 19439
		DepthBufferBit = 256,
		// Token: 0x04004BF0 RID: 19440
		StencilBufferBit = 1024,
		// Token: 0x04004BF1 RID: 19441
		ColorBufferBit = 16384
	}
}
