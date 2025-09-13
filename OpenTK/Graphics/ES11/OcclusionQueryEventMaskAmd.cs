using System;

namespace OpenTK.Graphics.ES11
{
	// Token: 0x02000A82 RID: 2690
	[Flags]
	public enum OcclusionQueryEventMaskAmd
	{
		// Token: 0x0400AFB3 RID: 44979
		QueryDepthPassEventBitAmd = 1,
		// Token: 0x0400AFB4 RID: 44980
		QueryDepthFailEventBitAmd = 2,
		// Token: 0x0400AFB5 RID: 44981
		QueryStencilFailEventBitAmd = 4,
		// Token: 0x0400AFB6 RID: 44982
		QueryDepthBoundsFailEventBitAmd = 8,
		// Token: 0x0400AFB7 RID: 44983
		QueryAllEventBitsAmd = -1
	}
}
