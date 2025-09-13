using System;
using System.Runtime.InteropServices;

namespace OpenTK.Platform.SDL2
{
	// Token: 0x020005AC RID: 1452
	// (Invoke) Token: 0x060046E6 RID: 18150
	[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
	internal delegate int EventFilter(IntPtr userdata, IntPtr @event);
}
