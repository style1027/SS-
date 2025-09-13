using System;

namespace OpenTK.Platform.MacOS
{
	// Token: 0x02000B26 RID: 2854
	[Flags]
	internal enum NSWindowStyle
	{
		// Token: 0x0400B571 RID: 46449
		Borderless = 0,
		// Token: 0x0400B572 RID: 46450
		Titled = 1,
		// Token: 0x0400B573 RID: 46451
		Closable = 2,
		// Token: 0x0400B574 RID: 46452
		Miniaturizable = 4,
		// Token: 0x0400B575 RID: 46453
		Resizable = 8,
		// Token: 0x0400B576 RID: 46454
		Utility = 16,
		// Token: 0x0400B577 RID: 46455
		DocModal = 64,
		// Token: 0x0400B578 RID: 46456
		NonactivatingPanel = 128,
		// Token: 0x0400B579 RID: 46457
		TexturedBackground = 256,
		// Token: 0x0400B57A RID: 46458
		Unscaled = 2048,
		// Token: 0x0400B57B RID: 46459
		UnifiedTitleAndToolbar = 4096,
		// Token: 0x0400B57C RID: 46460
		Hud = 8192,
		// Token: 0x0400B57D RID: 46461
		FullScreenWindow = 16384
	}
}
