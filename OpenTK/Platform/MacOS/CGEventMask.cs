using System;

namespace OpenTK.Platform.MacOS
{
	// Token: 0x02000B45 RID: 2885
	[Flags]
	internal enum CGEventMask : long
	{
		// Token: 0x0400B6BB RID: 46779
		LeftMouseDown = 2L,
		// Token: 0x0400B6BC RID: 46780
		LeftMouseUp = 4L,
		// Token: 0x0400B6BD RID: 46781
		RightMouseDown = 8L,
		// Token: 0x0400B6BE RID: 46782
		RightMouseUp = 16L,
		// Token: 0x0400B6BF RID: 46783
		MouseMoved = 32L,
		// Token: 0x0400B6C0 RID: 46784
		LeftMouseDragged = 2L,
		// Token: 0x0400B6C1 RID: 46785
		RightMouseDragged = 8L,
		// Token: 0x0400B6C2 RID: 46786
		KeyDown = 1024L,
		// Token: 0x0400B6C3 RID: 46787
		KeyUp = 2048L,
		// Token: 0x0400B6C4 RID: 46788
		FlagsChanged = 4096L,
		// Token: 0x0400B6C5 RID: 46789
		ScrollWheel = 4194304L,
		// Token: 0x0400B6C6 RID: 46790
		TabletPointer = 8388608L,
		// Token: 0x0400B6C7 RID: 46791
		TabletProximity = 16777216L,
		// Token: 0x0400B6C8 RID: 46792
		OtherMouseDown = 33554432L,
		// Token: 0x0400B6C9 RID: 46793
		OtherMouseUp = 67108864L,
		// Token: 0x0400B6CA RID: 46794
		OtherMouseDragged = 134217728L,
		// Token: 0x0400B6CB RID: 46795
		All = -1L,
		// Token: 0x0400B6CC RID: 46796
		AllMouse = 239075390L
	}
}
