using System;
using System.Runtime.InteropServices;

namespace OpenTK.Platform.Linux
{
	// Token: 0x02000B67 RID: 2919
	// (Invoke) Token: 0x06005B71 RID: 23409
	[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
	internal delegate void VBlankCallback(int fd, int sequence, int tv_sec, int tv_usec, IntPtr user_data);
}
