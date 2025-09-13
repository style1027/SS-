using System;

namespace OpenTK.Graphics.ES20
{
	// Token: 0x020009A6 RID: 2470
	[Flags]
	public enum OcclusionQueryEventMaskAmd
	{
		// Token: 0x0400A0EC RID: 41196
		QueryDepthPassEventBitAmd = 1,
		// Token: 0x0400A0ED RID: 41197
		QueryDepthFailEventBitAmd = 2,
		// Token: 0x0400A0EE RID: 41198
		QueryStencilFailEventBitAmd = 4,
		// Token: 0x0400A0EF RID: 41199
		QueryDepthBoundsFailEventBitAmd = 8,
		// Token: 0x0400A0F0 RID: 41200
		QueryAllEventBitsAmd = -1
	}
}
