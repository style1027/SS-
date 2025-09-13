using System;
using System.Runtime.InteropServices;

namespace OpenTK.Graphics.OpenGL4
{
	// Token: 0x020005F8 RID: 1528
	// (Invoke) Token: 0x06005907 RID: 22791
	[UnmanagedFunctionPointer(CallingConvention.Winapi)]
	public delegate void DebugProcArb(DebugSource source, DebugType type, int id, DebugSeverity severity, int length, IntPtr message, IntPtr userParam);
}
