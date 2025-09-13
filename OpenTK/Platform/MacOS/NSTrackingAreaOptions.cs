using System;

namespace OpenTK.Platform.MacOS
{
	// Token: 0x02000B2D RID: 2861
	[Flags]
	internal enum NSTrackingAreaOptions
	{
		// Token: 0x0400B5E7 RID: 46567
		MouseEnteredAndExited = 1,
		// Token: 0x0400B5E8 RID: 46568
		MouseMoved = 2,
		// Token: 0x0400B5E9 RID: 46569
		CursorUpdate = 4,
		// Token: 0x0400B5EA RID: 46570
		ActiveWhenFirstResponder = 16,
		// Token: 0x0400B5EB RID: 46571
		ActiveInKeyWindow = 32,
		// Token: 0x0400B5EC RID: 46572
		ActiveInActiveApp = 64,
		// Token: 0x0400B5ED RID: 46573
		ActiveAlways = 128,
		// Token: 0x0400B5EE RID: 46574
		AssumeInside = 256,
		// Token: 0x0400B5EF RID: 46575
		InVisibleRect = 512,
		// Token: 0x0400B5F0 RID: 46576
		EnabledDuringMouseDrag = 1024
	}
}
