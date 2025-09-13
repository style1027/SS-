using System;

namespace OpenTK.Platform.X11
{
	// Token: 0x02000B51 RID: 2897
	[Flags]
	internal enum XkbKeyboardMask
	{
		// Token: 0x0400B756 RID: 46934
		Controls = 1,
		// Token: 0x0400B757 RID: 46935
		ServerMap = 2,
		// Token: 0x0400B758 RID: 46936
		IClientMap = 4,
		// Token: 0x0400B759 RID: 46937
		IndicatorMap = 8,
		// Token: 0x0400B75A RID: 46938
		Names = 16,
		// Token: 0x0400B75B RID: 46939
		CompatibilityMap = 32,
		// Token: 0x0400B75C RID: 46940
		Geometry = 64,
		// Token: 0x0400B75D RID: 46941
		AllComponents = 128
	}
}
