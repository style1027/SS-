using System;

namespace OpenTK.Platform.MacOS
{
	// Token: 0x02000B2B RID: 2859
	internal enum NSEventType
	{
		// Token: 0x0400B5BD RID: 46525
		LeftMouseDown = 1,
		// Token: 0x0400B5BE RID: 46526
		LeftMouseUp,
		// Token: 0x0400B5BF RID: 46527
		RightMouseDown,
		// Token: 0x0400B5C0 RID: 46528
		RightMouseUp,
		// Token: 0x0400B5C1 RID: 46529
		MouseMoved,
		// Token: 0x0400B5C2 RID: 46530
		LeftMouseDragged,
		// Token: 0x0400B5C3 RID: 46531
		RightMouseDragged,
		// Token: 0x0400B5C4 RID: 46532
		MouseEntered,
		// Token: 0x0400B5C5 RID: 46533
		MouseExited,
		// Token: 0x0400B5C6 RID: 46534
		KeyDown,
		// Token: 0x0400B5C7 RID: 46535
		KeyUp,
		// Token: 0x0400B5C8 RID: 46536
		FlagsChanged,
		// Token: 0x0400B5C9 RID: 46537
		AppKitDefined,
		// Token: 0x0400B5CA RID: 46538
		SystemDefined,
		// Token: 0x0400B5CB RID: 46539
		ApplicationDefined,
		// Token: 0x0400B5CC RID: 46540
		Periodic,
		// Token: 0x0400B5CD RID: 46541
		CursorUpdate,
		// Token: 0x0400B5CE RID: 46542
		Rotate,
		// Token: 0x0400B5CF RID: 46543
		BeginGesture,
		// Token: 0x0400B5D0 RID: 46544
		EndGesture,
		// Token: 0x0400B5D1 RID: 46545
		ScrollWheel = 22,
		// Token: 0x0400B5D2 RID: 46546
		TabletPoint,
		// Token: 0x0400B5D3 RID: 46547
		TabletProximity,
		// Token: 0x0400B5D4 RID: 46548
		OtherMouseDown,
		// Token: 0x0400B5D5 RID: 46549
		OtherMouseUp,
		// Token: 0x0400B5D6 RID: 46550
		OtherMouseDragged,
		// Token: 0x0400B5D7 RID: 46551
		Gesture = 29,
		// Token: 0x0400B5D8 RID: 46552
		Magnify,
		// Token: 0x0400B5D9 RID: 46553
		Swipe,
		// Token: 0x0400B5DA RID: 46554
		SmartMagnify,
		// Token: 0x0400B5DB RID: 46555
		QuickLook
	}
}
