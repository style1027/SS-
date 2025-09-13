using System;

namespace OpenTK.Platform.Linux
{
	// Token: 0x02000B86 RID: 2950
	internal struct Stat
	{
		// Token: 0x0400B8C0 RID: 47296
		public IntPtr dev;

		// Token: 0x0400B8C1 RID: 47297
		public IntPtr ino;

		// Token: 0x0400B8C2 RID: 47298
		public IntPtr mode;

		// Token: 0x0400B8C3 RID: 47299
		public IntPtr nlink;

		// Token: 0x0400B8C4 RID: 47300
		public IntPtr uid;

		// Token: 0x0400B8C5 RID: 47301
		public IntPtr gid;

		// Token: 0x0400B8C6 RID: 47302
		public IntPtr rdev;

		// Token: 0x0400B8C7 RID: 47303
		public IntPtr size;

		// Token: 0x0400B8C8 RID: 47304
		public IntPtr blksize;

		// Token: 0x0400B8C9 RID: 47305
		public IntPtr blocks;

		// Token: 0x0400B8CA RID: 47306
		public IntPtr atime;

		// Token: 0x0400B8CB RID: 47307
		public IntPtr mtime;

		// Token: 0x0400B8CC RID: 47308
		public IntPtr ctime;
	}
}
