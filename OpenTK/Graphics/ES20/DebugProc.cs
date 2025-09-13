using System;
using System.Runtime.InteropServices;

namespace OpenTK.Graphics.ES20
{
	// Token: 0x0200050E RID: 1294
	// (Invoke) Token: 0x06003D22 RID: 15650
	[UnmanagedFunctionPointer(CallingConvention.Winapi)]
	public delegate void DebugProc(DebugSource source, DebugType type, int id, DebugSeverity severity, int length, IntPtr message, IntPtr userParam);
}
