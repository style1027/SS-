using System;
using System.Runtime.InteropServices;

namespace OpenTK.Platform.Linux
{
	// Token: 0x02000B76 RID: 2934
	// (Invoke) Token: 0x06005BB7 RID: 23479
	[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
	internal delegate void DestroyUserDataCallback(BufferObject bo, IntPtr data);
}
