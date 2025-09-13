using System;

namespace OpenTK.Platform.Linux
{
	// Token: 0x02000B9F RID: 2975
	[Flags]
	internal enum InputFlags
	{
		// Token: 0x0400B927 RID: 47399
		IGNBRK = 1,
		// Token: 0x0400B928 RID: 47400
		BRKINT = 2,
		// Token: 0x0400B929 RID: 47401
		IGNPAR = 4,
		// Token: 0x0400B92A RID: 47402
		PARMRK = 8,
		// Token: 0x0400B92B RID: 47403
		INPCK = 16,
		// Token: 0x0400B92C RID: 47404
		ISTRIP = 32,
		// Token: 0x0400B92D RID: 47405
		INLCR = 64,
		// Token: 0x0400B92E RID: 47406
		IGNCR = 128,
		// Token: 0x0400B92F RID: 47407
		ICRNL = 256,
		// Token: 0x0400B930 RID: 47408
		IUCLC = 512,
		// Token: 0x0400B931 RID: 47409
		IXON = 1024,
		// Token: 0x0400B932 RID: 47410
		IXANY = 2048,
		// Token: 0x0400B933 RID: 47411
		IXOFF = 4096,
		// Token: 0x0400B934 RID: 47412
		IMAXBEL = 8192,
		// Token: 0x0400B935 RID: 47413
		IUTF8 = 16384
	}
}
