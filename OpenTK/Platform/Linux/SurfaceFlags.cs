using System;

namespace OpenTK.Platform.Linux
{
	// Token: 0x02000B79 RID: 2937
	[Flags]
	internal enum SurfaceFlags
	{
		// Token: 0x0400B890 RID: 47248
		Scanout = 1,
		// Token: 0x0400B891 RID: 47249
		Cursor64x64 = 2,
		// Token: 0x0400B892 RID: 47250
		Rendering = 4,
		// Token: 0x0400B893 RID: 47251
		Write = 8
	}
}
