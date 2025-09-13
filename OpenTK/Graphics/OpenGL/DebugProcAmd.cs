using System;
using System.Runtime.InteropServices;

namespace OpenTK.Graphics.OpenGL
{
	// Token: 0x020004CB RID: 1227
	// (Invoke) Token: 0x06003080 RID: 12416
	[UnmanagedFunctionPointer(CallingConvention.Winapi)]
	public delegate void DebugProcAmd(int id, AmdDebugOutput category, AmdDebugOutput severity, int length, IntPtr message, IntPtr userParam);
}
