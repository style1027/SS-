using System;

namespace OpenTK.Graphics.ES30
{
	// Token: 0x02000858 RID: 2136
	[Flags]
	public enum OcclusionQueryEventMaskAmd
	{
		// Token: 0x04008A62 RID: 35426
		QueryDepthPassEventBitAmd = 1,
		// Token: 0x04008A63 RID: 35427
		QueryDepthFailEventBitAmd = 2,
		// Token: 0x04008A64 RID: 35428
		QueryStencilFailEventBitAmd = 4,
		// Token: 0x04008A65 RID: 35429
		QueryDepthBoundsFailEventBitAmd = 8,
		// Token: 0x04008A66 RID: 35430
		QueryAllEventBitsAmd = -1
	}
}
