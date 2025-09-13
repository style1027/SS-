using System;
using System.Runtime.InteropServices;

namespace OpenTK.Platform.Linux
{
	// Token: 0x02000B8F RID: 2959
	// (Invoke) Token: 0x06005C2D RID: 23597
	[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
	internal delegate void CloseRestrictedCallback(int fd, IntPtr data);
}
