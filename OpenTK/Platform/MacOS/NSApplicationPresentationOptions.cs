using System;

namespace OpenTK.Platform.MacOS
{
	// Token: 0x02000B2E RID: 2862
	internal enum NSApplicationPresentationOptions
	{
		// Token: 0x0400B5F2 RID: 46578
		Default,
		// Token: 0x0400B5F3 RID: 46579
		AutoHideDock,
		// Token: 0x0400B5F4 RID: 46580
		HideDock,
		// Token: 0x0400B5F5 RID: 46581
		AutoHideMenuBar = 4,
		// Token: 0x0400B5F6 RID: 46582
		HideMenuBar = 8,
		// Token: 0x0400B5F7 RID: 46583
		DisableAppleMenu = 16,
		// Token: 0x0400B5F8 RID: 46584
		DisableProcessSwitching = 32,
		// Token: 0x0400B5F9 RID: 46585
		DisableForceQuit = 64,
		// Token: 0x0400B5FA RID: 46586
		DisableSessionTermination = 128,
		// Token: 0x0400B5FB RID: 46587
		DisableHideApplication = 256,
		// Token: 0x0400B5FC RID: 46588
		DisableMenuBarTransparency = 512,
		// Token: 0x0400B5FD RID: 46589
		FullScreen = 1024,
		// Token: 0x0400B5FE RID: 46590
		AutoHideToolbar = 2048
	}
}
