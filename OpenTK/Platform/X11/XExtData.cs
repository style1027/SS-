using System;

namespace OpenTK.Platform.X11
{
	// Token: 0x0200011A RID: 282
	internal class XExtData
	{
		// Token: 0x040009F9 RID: 2553
		private int number;

		// Token: 0x040009FA RID: 2554
		private XExtData next;

		// Token: 0x040009FB RID: 2555
		private XExtData.FreePrivateDelegate FreePrivate;

		// Token: 0x040009FC RID: 2556
		private IntPtr private_data;

		// Token: 0x0200011B RID: 283
		// (Invoke) Token: 0x06000A9B RID: 2715
		private delegate int FreePrivateDelegate(XExtData extension);
	}
}
