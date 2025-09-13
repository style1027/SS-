using System;
using System.Runtime.InteropServices;

namespace OpenTK.Graphics.OpenGL4
{
	// Token: 0x020005F9 RID: 1529
	// (Invoke) Token: 0x0600590B RID: 22795
	[UnmanagedFunctionPointer(CallingConvention.Winapi)]
	public delegate void DebugProc(DebugSource source, DebugType type, int id, DebugSeverity severity, int length, IntPtr message, IntPtr userParam);
}
