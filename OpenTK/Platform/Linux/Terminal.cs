using System;
using System.Runtime.InteropServices;

namespace OpenTK.Platform.Linux
{
	// Token: 0x02000B9E RID: 2974
	internal class Terminal
	{
		// Token: 0x06005C9C RID: 23708
		[DllImport("libc", CallingConvention = CallingConvention.Cdecl, EntryPoint = "isatty")]
		[return: MarshalAs(UnmanagedType.I4)]
		public static extern bool IsTerminal(int fd);

		// Token: 0x06005C9D RID: 23709
		[DllImport("libc", CallingConvention = CallingConvention.Cdecl, EntryPoint = "tcgetattr")]
		public static extern int GetAttributes(int fd, out TerminalState state);

		// Token: 0x06005C9E RID: 23710
		[DllImport("libc", CallingConvention = CallingConvention.Cdecl, EntryPoint = "tcsetattr")]
		public static extern int SetAttributes(int fd, OptionalActions actions, ref TerminalState state);

		// Token: 0x0400B925 RID: 47397
		private const string lib = "libc";
	}
}
