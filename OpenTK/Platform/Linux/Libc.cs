using System;
using System.Runtime.InteropServices;
using System.Text;

namespace OpenTK.Platform.Linux
{
	// Token: 0x02000B7F RID: 2943
	internal class Libc
	{
		// Token: 0x06005BFF RID: 23551
		[DllImport("libc")]
		public static extern int dup(int file);

		// Token: 0x06005C00 RID: 23552
		[DllImport("libc")]
		public static extern int dup2(int file1, int file2);

		// Token: 0x06005C01 RID: 23553
		[DllImport("libc")]
		public static extern int ioctl(int d, JoystickIoctlCode request, ref int data);

		// Token: 0x06005C02 RID: 23554
		[DllImport("libc")]
		public static extern int ioctl(int d, JoystickIoctlCode request, StringBuilder data);

		// Token: 0x06005C03 RID: 23555
		[DllImport("libc")]
		public static extern int ioctl(int d, EvdevIoctlCode request, out EvdevInputId data);

		// Token: 0x06005C04 RID: 23556
		[DllImport("libc")]
		public static extern int ioctl(int d, KeyboardIoctlCode request, ref IntPtr data);

		// Token: 0x06005C05 RID: 23557
		[DllImport("libc")]
		public static extern int ioctl(int d, KeyboardIoctlCode request, int data);

		// Token: 0x06005C06 RID: 23558
		[DllImport("libc")]
		public static extern int open([MarshalAs(UnmanagedType.LPStr)] string pathname, OpenFlags flags);

		// Token: 0x06005C07 RID: 23559
		[DllImport("libc")]
		public static extern int open(IntPtr pathname, OpenFlags flags);

		// Token: 0x06005C08 RID: 23560
		[DllImport("libc")]
		public static extern int close(int fd);

		// Token: 0x06005C09 RID: 23561
		[DllImport("libc")]
		public unsafe static extern IntPtr read(int fd, void* buffer, UIntPtr count);

		// Token: 0x06005C0A RID: 23562 RVA: 0x000F9AC8 File Offset: 0x000F7CC8
		public unsafe static int read(int fd, out byte b)
		{
			fixed (byte* ptr = &b)
			{
				return Libc.read(fd, (void*)ptr, (UIntPtr)1U).ToInt32();
			}
		}

		// Token: 0x06005C0B RID: 23563 RVA: 0x000F9AF4 File Offset: 0x000F7CF4
		public unsafe static int read(int fd, out short s)
		{
			fixed (short* ptr = &s)
			{
				return Libc.read(fd, (void*)ptr, (UIntPtr)2U).ToInt32();
			}
		}

		// Token: 0x06005C0C RID: 23564
		[DllImport("libc")]
		[return: MarshalAs(UnmanagedType.Bool)]
		public static extern bool isatty(int fd);

		// Token: 0x06005C0D RID: 23565
		[DllImport("libc", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
		public static extern int poll(ref PollFD fd, IntPtr fd_count, int timeout);

		// Token: 0x06005C0E RID: 23566 RVA: 0x000F9B20 File Offset: 0x000F7D20
		public static int poll(ref PollFD fd, int fd_count, int timeout)
		{
			return Libc.poll(ref fd, (IntPtr)fd_count, timeout);
		}

		// Token: 0x0400B8A7 RID: 47271
		private const string lib = "libc";
	}
}
