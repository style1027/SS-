using System;

namespace OpenTK.Graphics.OpenGL4
{
	// Token: 0x02000671 RID: 1649
	[Flags]
	public enum AttribMask
	{
		// Token: 0x04006389 RID: 25481
		DepthBufferBit = 256,
		// Token: 0x0400638A RID: 25482
		StencilBufferBit = 1024,
		// Token: 0x0400638B RID: 25483
		ColorBufferBit = 16384,
		// Token: 0x0400638C RID: 25484
		MultisampleBit = 536870912,
		// Token: 0x0400638D RID: 25485
		MultisampleBit3Dfx = 536870912,
		// Token: 0x0400638E RID: 25486
		MultisampleBitArb = 536870912,
		// Token: 0x0400638F RID: 25487
		MultisampleBitExt = 536870912
	}
}
