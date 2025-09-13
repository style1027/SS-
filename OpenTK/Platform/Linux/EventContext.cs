using System;

namespace OpenTK.Platform.Linux
{
	// Token: 0x02000B6D RID: 2925
	internal struct EventContext
	{
		// Token: 0x0400B800 RID: 47104
		public int version;

		// Token: 0x0400B801 RID: 47105
		public IntPtr vblank_handler;

		// Token: 0x0400B802 RID: 47106
		public IntPtr page_flip_handler;

		// Token: 0x0400B803 RID: 47107
		public static readonly int Version = 2;
	}
}
