using System;
using OpenTK.Platform.Egl;

namespace OpenTK.Platform.Linux
{
	// Token: 0x02000B89 RID: 2953
	internal class LinuxWindowInfo : EglWindowInfo
	{
		// Token: 0x170004EE RID: 1262
		// (get) Token: 0x06005C10 RID: 23568 RVA: 0x000F9B38 File Offset: 0x000F7D38
		// (set) Token: 0x06005C11 RID: 23569 RVA: 0x000F9B40 File Offset: 0x000F7D40
		public int FD { get; private set; }

		// Token: 0x170004EF RID: 1263
		// (get) Token: 0x06005C12 RID: 23570 RVA: 0x000F9B4C File Offset: 0x000F7D4C
		// (set) Token: 0x06005C13 RID: 23571 RVA: 0x000F9B54 File Offset: 0x000F7D54
		public LinuxDisplay DisplayDevice { get; private set; }

		// Token: 0x170004F0 RID: 1264
		// (get) Token: 0x06005C14 RID: 23572 RVA: 0x000F9B60 File Offset: 0x000F7D60
		// (set) Token: 0x06005C15 RID: 23573 RVA: 0x000F9B68 File Offset: 0x000F7D68
		public IntPtr BufferManager { get; private set; }

		// Token: 0x06005C16 RID: 23574 RVA: 0x000F9B74 File Offset: 0x000F7D74
		public LinuxWindowInfo(IntPtr display, int fd, IntPtr gbm, LinuxDisplay display_device) : base(IntPtr.Zero, display, IntPtr.Zero)
		{
			if (display_device == null)
			{
				throw new ArgumentNullException();
			}
			this.FD = fd;
			this.BufferManager = gbm;
			this.DisplayDevice = display_device;
		}
	}
}
