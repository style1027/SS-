using System;

namespace OpenTK.Platform.X11
{
	// Token: 0x02000B53 RID: 2899
	internal struct XkbDesc
	{
		// Token: 0x0400B76F RID: 46959
		internal IntPtr dpy;

		// Token: 0x0400B770 RID: 46960
		internal ushort flags;

		// Token: 0x0400B771 RID: 46961
		internal ushort device_spec;

		// Token: 0x0400B772 RID: 46962
		internal byte min_key_code;

		// Token: 0x0400B773 RID: 46963
		internal byte max_key_code;

		// Token: 0x0400B774 RID: 46964
		internal IntPtr ctrls;

		// Token: 0x0400B775 RID: 46965
		internal IntPtr server;

		// Token: 0x0400B776 RID: 46966
		internal IntPtr map;

		// Token: 0x0400B777 RID: 46967
		internal IntPtr indicators;

		// Token: 0x0400B778 RID: 46968
		internal unsafe XkbNames* names;

		// Token: 0x0400B779 RID: 46969
		internal IntPtr compat;

		// Token: 0x0400B77A RID: 46970
		internal IntPtr geom;
	}
}
