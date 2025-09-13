using System;
using System.Runtime.InteropServices;

namespace OpenTK.Platform.Linux
{
	// Token: 0x02000B8E RID: 2958
	// (Invoke) Token: 0x06005C29 RID: 23593
	[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
	internal delegate int OpenRestrictedCallback(IntPtr path, int flags, IntPtr data);
}
