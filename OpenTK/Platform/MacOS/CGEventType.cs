using System;

namespace OpenTK.Platform.MacOS
{
	// Token: 0x02000B46 RID: 2886
	internal enum CGEventType
	{
		// Token: 0x0400B6CE RID: 46798
		Null,
		// Token: 0x0400B6CF RID: 46799
		LeftMouseDown,
		// Token: 0x0400B6D0 RID: 46800
		LeftMouseUp,
		// Token: 0x0400B6D1 RID: 46801
		RightMouseDown,
		// Token: 0x0400B6D2 RID: 46802
		RightMouseUp,
		// Token: 0x0400B6D3 RID: 46803
		MouseMoved,
		// Token: 0x0400B6D4 RID: 46804
		LeftMouseDragged,
		// Token: 0x0400B6D5 RID: 46805
		RightMouseDragged,
		// Token: 0x0400B6D6 RID: 46806
		KeyDown = 10,
		// Token: 0x0400B6D7 RID: 46807
		KeyUp,
		// Token: 0x0400B6D8 RID: 46808
		FlagsChanged,
		// Token: 0x0400B6D9 RID: 46809
		ScrollWheel = 22,
		// Token: 0x0400B6DA RID: 46810
		TabletPointer,
		// Token: 0x0400B6DB RID: 46811
		TabletProximity,
		// Token: 0x0400B6DC RID: 46812
		OtherMouseDown,
		// Token: 0x0400B6DD RID: 46813
		OtherMouseUp,
		// Token: 0x0400B6DE RID: 46814
		OtherMouseDragged,
		// Token: 0x0400B6DF RID: 46815
		TapDisabledByTimeout = -2,
		// Token: 0x0400B6E0 RID: 46816
		TapDisabledByUserInput
	}
}
