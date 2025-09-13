using System;

namespace OpenTK.Platform.X11
{
	// Token: 0x0200012C RID: 300
	internal enum EventMode
	{
		// Token: 0x04000BEB RID: 3051
		AsyncPointer,
		// Token: 0x04000BEC RID: 3052
		SyncPointer,
		// Token: 0x04000BED RID: 3053
		ReplayPointer,
		// Token: 0x04000BEE RID: 3054
		AsyncKeyboard,
		// Token: 0x04000BEF RID: 3055
		SyncKeyboard,
		// Token: 0x04000BF0 RID: 3056
		ReplayKeyboard,
		// Token: 0x04000BF1 RID: 3057
		AsyncBoth,
		// Token: 0x04000BF2 RID: 3058
		SyncBoth
	}
}
