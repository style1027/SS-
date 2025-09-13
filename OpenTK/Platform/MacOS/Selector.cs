using System;
using System.Runtime.InteropServices;

namespace OpenTK.Platform.MacOS
{
	// Token: 0x02000B21 RID: 2849
	internal static class Selector
	{
		// Token: 0x06005A86 RID: 23174
		[DllImport("/usr/lib/libobjc.dylib", EntryPoint = "sel_registerName")]
		public static extern IntPtr Get(string name);

		// Token: 0x0400B55B RID: 46427
		public static readonly IntPtr Init = Selector.Get("init");

		// Token: 0x0400B55C RID: 46428
		public static readonly IntPtr InitWithCoder = Selector.Get("initWithCoder:");

		// Token: 0x0400B55D RID: 46429
		public static readonly IntPtr Alloc = Selector.Get("alloc");

		// Token: 0x0400B55E RID: 46430
		public static readonly IntPtr Retain = Selector.Get("retain");

		// Token: 0x0400B55F RID: 46431
		public static readonly IntPtr Release = Selector.Get("release");

		// Token: 0x0400B560 RID: 46432
		public static readonly IntPtr Autorelease = Selector.Get("autorelease");
	}
}
