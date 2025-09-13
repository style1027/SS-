using System;

namespace OpenTK.Platform.Linux
{
	// Token: 0x02000B7B RID: 2939
	internal class LinuxDisplay
	{
		// Token: 0x170004EA RID: 1258
		// (get) Token: 0x06005BDB RID: 23515 RVA: 0x000F8D88 File Offset: 0x000F6F88
		public unsafe ModeConnector* pConnector
		{
			get
			{
				return (ModeConnector*)((void*)this.Connector);
			}
		}

		// Token: 0x170004EB RID: 1259
		// (get) Token: 0x06005BDC RID: 23516 RVA: 0x000F8D98 File Offset: 0x000F6F98
		public unsafe ModeCrtc* pCrtc
		{
			get
			{
				return (ModeCrtc*)((void*)this.Crtc);
			}
		}

		// Token: 0x170004EC RID: 1260
		// (get) Token: 0x06005BDD RID: 23517 RVA: 0x000F8DA8 File Offset: 0x000F6FA8
		public unsafe ModeEncoder* pEncoder
		{
			get
			{
				return (ModeEncoder*)((void*)this.Encoder);
			}
		}

		// Token: 0x170004ED RID: 1261
		// (get) Token: 0x06005BDE RID: 23518 RVA: 0x000F8DB8 File Offset: 0x000F6FB8
		public unsafe int Id
		{
			get
			{
				if (this.Crtc == IntPtr.Zero)
				{
					throw new InvalidOperationException();
				}
				return this.pCrtc->crtc_id;
			}
		}

		// Token: 0x06005BDF RID: 23519 RVA: 0x000F8DE0 File Offset: 0x000F6FE0
		public unsafe LinuxDisplay(int fd, IntPtr c, IntPtr e, IntPtr r)
		{
			this.FD = fd;
			this.Connector = c;
			this.Encoder = e;
			this.Crtc = r;
			this.OriginalMode = this.pCrtc->mode;
		}

		// Token: 0x0400B896 RID: 47254
		public int FD;

		// Token: 0x0400B897 RID: 47255
		public IntPtr Connector;

		// Token: 0x0400B898 RID: 47256
		public IntPtr Crtc;

		// Token: 0x0400B899 RID: 47257
		public IntPtr Encoder;

		// Token: 0x0400B89A RID: 47258
		public ModeInfo OriginalMode;
	}
}
