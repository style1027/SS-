using System;
using System.Runtime.InteropServices;

namespace OpenTK.Platform.Linux
{
	// Token: 0x02000B8D RID: 2957
	internal class Udev
	{
		// Token: 0x06005C25 RID: 23589
		[DllImport("libudev", CallingConvention = CallingConvention.Cdecl, EntryPoint = "udev_new")]
		public static extern IntPtr New();

		// Token: 0x06005C26 RID: 23590
		[DllImport("libudev", CallingConvention = CallingConvention.Cdecl, EntryPoint = "udev_destroy")]
		public static extern void Destroy(IntPtr Udev);

		// Token: 0x0400B8EA RID: 47338
		private const string lib = "libudev";
	}
}
