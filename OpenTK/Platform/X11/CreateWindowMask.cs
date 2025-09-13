using System;

namespace OpenTK.Platform.X11
{
	// Token: 0x02000126 RID: 294
	[Flags]
	internal enum CreateWindowMask : long
	{
		// Token: 0x04000A5E RID: 2654
		CWBackPixmap = 1L,
		// Token: 0x04000A5F RID: 2655
		CWBackPixel = 2L,
		// Token: 0x04000A60 RID: 2656
		CWSaveUnder = 1024L,
		// Token: 0x04000A61 RID: 2657
		CWEventMask = 2048L,
		// Token: 0x04000A62 RID: 2658
		CWDontPropagate = 4096L,
		// Token: 0x04000A63 RID: 2659
		CWColormap = 8192L,
		// Token: 0x04000A64 RID: 2660
		CWCursor = 16384L,
		// Token: 0x04000A65 RID: 2661
		CWBorderPixmap = 4L,
		// Token: 0x04000A66 RID: 2662
		CWBorderPixel = 8L,
		// Token: 0x04000A67 RID: 2663
		CWBitGravity = 16L,
		// Token: 0x04000A68 RID: 2664
		CWWinGravity = 32L,
		// Token: 0x04000A69 RID: 2665
		CWBackingStore = 64L,
		// Token: 0x04000A6A RID: 2666
		CWBackingPlanes = 128L,
		// Token: 0x04000A6B RID: 2667
		CWBackingPixel = 256L,
		// Token: 0x04000A6C RID: 2668
		CWOverrideRedirect = 512L
	}
}
