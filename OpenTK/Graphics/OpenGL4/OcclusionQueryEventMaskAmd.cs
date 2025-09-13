using System;

namespace OpenTK.Graphics.OpenGL4
{
	// Token: 0x020006FC RID: 1788
	[Flags]
	public enum OcclusionQueryEventMaskAmd
	{
		// Token: 0x04006B3E RID: 27454
		QueryDepthPassEventBitAmd = 1,
		// Token: 0x04006B3F RID: 27455
		QueryDepthFailEventBitAmd = 2,
		// Token: 0x04006B40 RID: 27456
		QueryStencilFailEventBitAmd = 4,
		// Token: 0x04006B41 RID: 27457
		QueryDepthBoundsFailEventBitAmd = 8,
		// Token: 0x04006B42 RID: 27458
		QueryAllEventBitsAmd = -1
	}
}
