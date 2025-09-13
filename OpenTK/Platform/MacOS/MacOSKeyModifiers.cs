using System;

namespace OpenTK.Platform.MacOS
{
	// Token: 0x02000B34 RID: 2868
	[Flags]
	internal enum MacOSKeyModifiers
	{
		// Token: 0x0400B674 RID: 46708
		None = 0,
		// Token: 0x0400B675 RID: 46709
		Shift = 512,
		// Token: 0x0400B676 RID: 46710
		CapsLock = 1024,
		// Token: 0x0400B677 RID: 46711
		Control = 4096,
		// Token: 0x0400B678 RID: 46712
		Command = 256,
		// Token: 0x0400B679 RID: 46713
		Option = 2048
	}
}
