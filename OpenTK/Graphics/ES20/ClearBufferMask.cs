using System;

namespace OpenTK.Graphics.ES20
{
	// Token: 0x020008F8 RID: 2296
	[Flags]
	public enum ClearBufferMask
	{
		// Token: 0x040097E9 RID: 38889
		DepthBufferBit = 256,
		// Token: 0x040097EA RID: 38890
		AccumBufferBit = 512,
		// Token: 0x040097EB RID: 38891
		StencilBufferBit = 1024,
		// Token: 0x040097EC RID: 38892
		ColorBufferBit = 16384,
		// Token: 0x040097ED RID: 38893
		CoverageBufferBitNv = 32768
	}
}
