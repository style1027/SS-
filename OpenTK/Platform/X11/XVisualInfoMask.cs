using System;

namespace OpenTK.Platform.X11
{
	// Token: 0x02000129 RID: 297
	[Flags]
	internal enum XVisualInfoMask
	{
		// Token: 0x04000BC8 RID: 3016
		No = 0,
		// Token: 0x04000BC9 RID: 3017
		ID = 1,
		// Token: 0x04000BCA RID: 3018
		Screen = 2,
		// Token: 0x04000BCB RID: 3019
		Depth = 4,
		// Token: 0x04000BCC RID: 3020
		Class = 8,
		// Token: 0x04000BCD RID: 3021
		Red = 16,
		// Token: 0x04000BCE RID: 3022
		Green = 32,
		// Token: 0x04000BCF RID: 3023
		Blue = 64,
		// Token: 0x04000BD0 RID: 3024
		ColormapSize = 128,
		// Token: 0x04000BD1 RID: 3025
		BitsPerRGB = 256,
		// Token: 0x04000BD2 RID: 3026
		All = 511
	}
}
