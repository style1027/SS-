using System;

namespace OpenTK.Platform.Linux
{
	// Token: 0x02000B81 RID: 2945
	[Flags]
	internal enum OpenFlags
	{
		// Token: 0x0400B8AD RID: 47277
		ReadOnly = 0,
		// Token: 0x0400B8AE RID: 47278
		WriteOnly = 1,
		// Token: 0x0400B8AF RID: 47279
		ReadWrite = 2,
		// Token: 0x0400B8B0 RID: 47280
		NonBlock = 2048,
		// Token: 0x0400B8B1 RID: 47281
		CloseOnExec = 524288
	}
}
