using System;

namespace OpenTK.Platform.Linux
{
	// Token: 0x02000B92 RID: 2962
	internal enum InputEventType
	{
		// Token: 0x0400B8F1 RID: 47345
		None,
		// Token: 0x0400B8F2 RID: 47346
		DeviceAdded,
		// Token: 0x0400B8F3 RID: 47347
		DeviceRemoved,
		// Token: 0x0400B8F4 RID: 47348
		KeyboardKey = 300,
		// Token: 0x0400B8F5 RID: 47349
		PointerMotion = 400,
		// Token: 0x0400B8F6 RID: 47350
		PointerMotionAbsolute,
		// Token: 0x0400B8F7 RID: 47351
		PointerButton,
		// Token: 0x0400B8F8 RID: 47352
		PointerAxis,
		// Token: 0x0400B8F9 RID: 47353
		TouchDown = 500,
		// Token: 0x0400B8FA RID: 47354
		TouchUP,
		// Token: 0x0400B8FB RID: 47355
		TouchMotion,
		// Token: 0x0400B8FC RID: 47356
		TouchCancel,
		// Token: 0x0400B8FD RID: 47357
		TouchFrame
	}
}
