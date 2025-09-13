using System;

namespace OpenTK.Platform.Linux
{
	// Token: 0x02000B8B RID: 2955
	[Flags]
	internal enum PollFlags : short
	{
		// Token: 0x0400B8E1 RID: 47329
		In = 1,
		// Token: 0x0400B8E2 RID: 47330
		Pri = 2,
		// Token: 0x0400B8E3 RID: 47331
		Out = 4,
		// Token: 0x0400B8E4 RID: 47332
		Error = 8,
		// Token: 0x0400B8E5 RID: 47333
		Hup = 16,
		// Token: 0x0400B8E6 RID: 47334
		Invalid = 32
	}
}
