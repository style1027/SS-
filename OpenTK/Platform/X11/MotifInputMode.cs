using System;

namespace OpenTK.Platform.X11
{
	// Token: 0x02000120 RID: 288
	[Flags]
	internal enum MotifInputMode
	{
		// Token: 0x04000A17 RID: 2583
		Modeless = 0,
		// Token: 0x04000A18 RID: 2584
		ApplicationModal = 1,
		// Token: 0x04000A19 RID: 2585
		SystemModal = 2,
		// Token: 0x04000A1A RID: 2586
		FullApplicationModal = 3
	}
}
