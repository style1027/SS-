using System;

namespace OpenTK.Platform.X11
{
	// Token: 0x02000112 RID: 274
	internal struct XcursorCursors
	{
		// Token: 0x040009B2 RID: 2482
		public IntPtr dpy;

		// Token: 0x040009B3 RID: 2483
		public int refcount;

		// Token: 0x040009B4 RID: 2484
		public int ncursor;

		// Token: 0x040009B5 RID: 2485
		public unsafe IntPtr* cursors;
	}
}
