using System;
using System.Runtime.InteropServices;

namespace OpenTK.Graphics.OpenGL
{
	// Token: 0x020004CC RID: 1228
	// (Invoke) Token: 0x06003084 RID: 12420
	[UnmanagedFunctionPointer(CallingConvention.Winapi)]
	public delegate void DebugProcArb(DebugSource source, DebugType type, int id, DebugSeverity severity, int length, IntPtr message, IntPtr userParam);
}
