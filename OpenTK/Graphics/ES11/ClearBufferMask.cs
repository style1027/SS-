using System;

namespace OpenTK.Graphics.ES11
{
	// Token: 0x02000A26 RID: 2598
	[Flags]
	public enum ClearBufferMask
	{
		// Token: 0x0400AABF RID: 43711
		DepthBufferBit = 256,
		// Token: 0x0400AAC0 RID: 43712
		AccumBufferBit = 512,
		// Token: 0x0400AAC1 RID: 43713
		StencilBufferBit = 1024,
		// Token: 0x0400AAC2 RID: 43714
		ColorBufferBit = 16384,
		// Token: 0x0400AAC3 RID: 43715
		CoverageBufferBitNv = 32768
	}
}
