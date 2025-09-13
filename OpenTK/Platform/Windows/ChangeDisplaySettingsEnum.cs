using System;

namespace OpenTK.Platform.Windows
{
	// Token: 0x020000AF RID: 175
	[Flags]
	internal enum ChangeDisplaySettingsEnum
	{
		// Token: 0x04000431 RID: 1073
		UpdateRegistry = 1,
		// Token: 0x04000432 RID: 1074
		Test = 2,
		// Token: 0x04000433 RID: 1075
		Fullscreen = 4
	}
}
