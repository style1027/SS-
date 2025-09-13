using System;

namespace OpenTK.Platform.X11
{
	// Token: 0x0200011E RID: 286
	[Flags]
	internal enum MotifFunctions
	{
		// Token: 0x04000A08 RID: 2568
		All = 1,
		// Token: 0x04000A09 RID: 2569
		Resize = 2,
		// Token: 0x04000A0A RID: 2570
		Move = 4,
		// Token: 0x04000A0B RID: 2571
		Minimize = 8,
		// Token: 0x04000A0C RID: 2572
		Maximize = 16,
		// Token: 0x04000A0D RID: 2573
		Close = 32
	}
}
