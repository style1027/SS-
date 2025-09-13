using System;

namespace OpenTK.Platform.Linux
{
	// Token: 0x02000BA0 RID: 2976
	[Flags]
	internal enum OutputFlags
	{
		// Token: 0x0400B937 RID: 47415
		OPOST = 2,
		// Token: 0x0400B938 RID: 47416
		OLCUC = 4,
		// Token: 0x0400B939 RID: 47417
		ONLCR = 8,
		// Token: 0x0400B93A RID: 47418
		OCRNL = 16,
		// Token: 0x0400B93B RID: 47419
		ONOCR = 32,
		// Token: 0x0400B93C RID: 47420
		ONLRET = 64,
		// Token: 0x0400B93D RID: 47421
		OFILL = 128,
		// Token: 0x0400B93E RID: 47422
		OFDEL = 256
	}
}
