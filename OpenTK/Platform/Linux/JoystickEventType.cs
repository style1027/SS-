using System;

namespace OpenTK.Platform.Linux
{
	// Token: 0x02000B83 RID: 2947
	[Flags]
	internal enum JoystickEventType : byte
	{
		// Token: 0x0400B8B5 RID: 47285
		Button = 1,
		// Token: 0x0400B8B6 RID: 47286
		Axis = 2,
		// Token: 0x0400B8B7 RID: 47287
		Init = 128
	}
}
