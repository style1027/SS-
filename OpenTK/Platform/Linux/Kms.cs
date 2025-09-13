using System;
using System.Runtime.InteropServices;

namespace OpenTK.Platform.Linux
{
	// Token: 0x02000BAA RID: 2986
	internal class Kms
	{
		// Token: 0x06005CAE RID: 23726
		[DllImport("libkms", CallingConvention = CallingConvention.Cdecl, EntryPoint = "kms_bo_map")]
		public static extern int MapBuffer(IntPtr bo, out IntPtr @out);

		// Token: 0x06005CAF RID: 23727
		[DllImport("libkms", CallingConvention = CallingConvention.Cdecl, EntryPoint = "kms_bo_unmap")]
		public static extern int UnmapBuffer(IntPtr bo);

		// Token: 0x0400B9CF RID: 47567
		private const string lib = "libkms";
	}
}
