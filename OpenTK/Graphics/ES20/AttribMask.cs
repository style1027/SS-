using System;

namespace OpenTK.Graphics.ES20
{
	// Token: 0x020008EB RID: 2283
	[Flags]
	public enum AttribMask
	{
		// Token: 0x0400977C RID: 38780
		CurrentBit = 1,
		// Token: 0x0400977D RID: 38781
		PointBit = 2,
		// Token: 0x0400977E RID: 38782
		LineBit = 4,
		// Token: 0x0400977F RID: 38783
		PolygonBit = 8,
		// Token: 0x04009780 RID: 38784
		PolygonStippleBit = 16,
		// Token: 0x04009781 RID: 38785
		PixelModeBit = 32,
		// Token: 0x04009782 RID: 38786
		LightingBit = 64,
		// Token: 0x04009783 RID: 38787
		FogBit = 128,
		// Token: 0x04009784 RID: 38788
		DepthBufferBit = 256,
		// Token: 0x04009785 RID: 38789
		AccumBufferBit = 512,
		// Token: 0x04009786 RID: 38790
		StencilBufferBit = 1024,
		// Token: 0x04009787 RID: 38791
		ViewportBit = 2048,
		// Token: 0x04009788 RID: 38792
		TransformBit = 4096,
		// Token: 0x04009789 RID: 38793
		EnableBit = 8192,
		// Token: 0x0400978A RID: 38794
		ColorBufferBit = 16384,
		// Token: 0x0400978B RID: 38795
		HintBit = 32768,
		// Token: 0x0400978C RID: 38796
		EvalBit = 65536,
		// Token: 0x0400978D RID: 38797
		ListBit = 131072,
		// Token: 0x0400978E RID: 38798
		TextureBit = 262144,
		// Token: 0x0400978F RID: 38799
		ScissorBit = 524288,
		// Token: 0x04009790 RID: 38800
		MultisampleBit = 536870912,
		// Token: 0x04009791 RID: 38801
		MultisampleBit3Dfx = 536870912,
		// Token: 0x04009792 RID: 38802
		MultisampleBitArb = 536870912,
		// Token: 0x04009793 RID: 38803
		MultisampleBitExt = 536870912,
		// Token: 0x04009794 RID: 38804
		AllAttribBits = -1
	}
}
