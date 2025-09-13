using System;
using System.Runtime.InteropServices;
using OpenTK.Graphics;
using OpenTK.Platform.Egl;

namespace OpenTK.Platform.Linux
{
	// Token: 0x02000B8A RID: 2954
	internal class LinuxGraphicsContext : EglUnixContext
	{
		// Token: 0x06005C17 RID: 23575 RVA: 0x000F9BA8 File Offset: 0x000F7DA8
		public LinuxGraphicsContext(GraphicsMode mode, LinuxWindowInfo window, IGraphicsContext sharedContext, int major, int minor, GraphicsContextFlags flags) : base(mode, window, sharedContext, major, minor, flags)
		{
			if (mode.Buffers < 1)
			{
				throw new ArgumentException();
			}
			this.fd = window.FD;
			this.PageFlip = new PageFlipCallback(this.HandlePageFlip);
			this.PageFlipPtr = Marshal.GetFunctionPointerForDelegate(this.PageFlip);
		}

		// Token: 0x06005C18 RID: 23576 RVA: 0x000F9C04 File Offset: 0x000F7E04
		public override void SwapBuffers()
		{
			base.SwapBuffers();
			this.bo_next = this.LockSurface();
			int framebuffer = this.GetFramebuffer(this.bo_next);
			if (this.is_flip_queued)
			{
				this.WaitFlip(true);
				if (this.is_flip_queued)
				{
					return;
				}
			}
			this.QueueFlip(framebuffer);
		}

		// Token: 0x06005C19 RID: 23577 RVA: 0x000F9C50 File Offset: 0x000F7E50
		public override void Update(IWindowInfo window)
		{
			this.WaitFlip(true);
			base.SwapBuffers();
			this.bo = this.LockSurface();
			int framebuffer = this.GetFramebuffer(this.bo);
			this.SetScanoutRegion(framebuffer);
		}

		// Token: 0x170004F1 RID: 1265
		// (get) Token: 0x06005C1A RID: 23578 RVA: 0x000F9C8C File Offset: 0x000F7E8C
		// (set) Token: 0x06005C1B RID: 23579 RVA: 0x000F9C94 File Offset: 0x000F7E94
		public override int SwapInterval
		{
			get
			{
				return this.swap_interval;
			}
			set
			{
				this.swap_interval = MathHelper.Clamp(value, 0, 1);
			}
		}

		// Token: 0x06005C1C RID: 23580 RVA: 0x000F9CA4 File Offset: 0x000F7EA4
		private void WaitFlip(bool block)
		{
			PollFD pollFD = default(PollFD);
			pollFD.fd = this.fd;
			pollFD.events = PollFlags.In;
			EventContext eventContext = default(EventContext);
			eventContext.version = EventContext.Version;
			eventContext.page_flip_handler = this.PageFlipPtr;
			int timeout = block ? -1 : 0;
			while (this.is_flip_queued)
			{
				pollFD.revents = (PollFlags)0;
				if (Libc.poll(ref pollFD, 1, timeout) < 0 || (short)(pollFD.revents & (PollFlags.Error | PollFlags.Hup)) != 0 || (short)(pollFD.revents & PollFlags.In) == 0)
				{
					break;
				}
				Drm.HandleEvent(this.fd, ref eventContext);
			}
			if (!this.is_flip_queued)
			{
				IntPtr handle = this.WindowInfo.Handle;
				Gbm.ReleaseBuffer(handle, this.bo);
				this.bo = this.bo_next;
			}
		}

		// Token: 0x06005C1D RID: 23581 RVA: 0x000F9D68 File Offset: 0x000F7F68
		private void QueueFlip(int buffer)
		{
			LinuxWindowInfo linuxWindowInfo = this.WindowInfo as LinuxWindowInfo;
			if (linuxWindowInfo == null)
			{
				throw new InvalidOperationException();
			}
			int num = Drm.ModePageFlip(this.fd, linuxWindowInfo.DisplayDevice.Id, buffer, PageFlipFlags.FlipEvent, IntPtr.Zero);
			this.is_flip_queued = true;
		}

		// Token: 0x06005C1E RID: 23582 RVA: 0x000F9DB4 File Offset: 0x000F7FB4
		private unsafe void SetScanoutRegion(int buffer)
		{
			LinuxWindowInfo linuxWindowInfo = this.WindowInfo as LinuxWindowInfo;
			if (linuxWindowInfo == null)
			{
				throw new InvalidOperationException();
			}
			ModeInfo* modes = linuxWindowInfo.DisplayDevice.pConnector->modes;
			int connector_id = linuxWindowInfo.DisplayDevice.pConnector->connector_id;
			int id = linuxWindowInfo.DisplayDevice.Id;
			int x = 0;
			int y = 0;
			int count = 1;
			int num = Drm.ModeSetCrtc(this.fd, id, buffer, x, y, &connector_id, count, modes);
		}

		// Token: 0x06005C1F RID: 23583 RVA: 0x000F9E2C File Offset: 0x000F802C
		private BufferObject LockSurface()
		{
			IntPtr handle = this.WindowInfo.Handle;
			return Gbm.LockFrontBuffer(handle);
		}

		// Token: 0x06005C20 RID: 23584 RVA: 0x000F9E4C File Offset: 0x000F804C
		private int GetFramebuffer(BufferObject bo)
		{
			if (!(bo == BufferObject.Zero))
			{
				int handle = bo.Handle;
				if (handle != 0)
				{
					int width = bo.Width;
					int height = bo.Height;
					int bitsPerPixel = this.Mode.ColorFormat.BitsPerPixel;
					int depth = this.Mode.Depth;
					int stride = bo.Stride;
					int num;
					if (width != 0 && height != 0 && bitsPerPixel != 0 && Drm.ModeAddFB(this.fd, width, height, (byte)depth, (byte)bitsPerPixel, stride, handle, out num) == 0)
					{
						bo.SetUserData((IntPtr)num, LinuxGraphicsContext.DestroyFB);
						return num;
					}
				}
			}
			return -1;
		}

		// Token: 0x06005C21 RID: 23585 RVA: 0x000F9EEC File Offset: 0x000F80EC
		private void HandlePageFlip(int fd, int sequence, int tv_sec, int tv_usec, IntPtr user_data)
		{
			this.is_flip_queued = false;
		}

		// Token: 0x06005C22 RID: 23586 RVA: 0x000F9EF8 File Offset: 0x000F80F8
		private static void HandleDestroyFB(BufferObject bo, IntPtr data)
		{
			IntPtr device = bo.Device;
			int num = data.ToInt32();
			if (num != 0)
			{
				Drm.ModeRmFB(Gbm.DeviceGetFD(device), num);
			}
		}

		// Token: 0x06005C23 RID: 23587 RVA: 0x000F9F28 File Offset: 0x000F8128
		protected unsafe override void Dispose(bool manual)
		{
			if (manual)
			{
				LinuxWindowInfo linuxWindowInfo = this.WindowInfo as LinuxWindowInfo;
				if (linuxWindowInfo != null)
				{
					int connector_id = linuxWindowInfo.DisplayDevice.pConnector->connector_id;
					ModeInfo originalMode = linuxWindowInfo.DisplayDevice.OriginalMode;
					Drm.ModeSetCrtc(this.fd, linuxWindowInfo.DisplayDevice.pCrtc->crtc_id, linuxWindowInfo.DisplayDevice.pCrtc->buffer_id, linuxWindowInfo.DisplayDevice.pCrtc->x, linuxWindowInfo.DisplayDevice.pCrtc->y, &connector_id, 1, &originalMode);
				}
			}
			base.Dispose(manual);
		}

		// Token: 0x0400B8D8 RID: 47320
		private BufferObject bo;

		// Token: 0x0400B8D9 RID: 47321
		private BufferObject bo_next;

		// Token: 0x0400B8DA RID: 47322
		private int fd;

		// Token: 0x0400B8DB RID: 47323
		private bool is_flip_queued;

		// Token: 0x0400B8DC RID: 47324
		private int swap_interval;

		// Token: 0x0400B8DD RID: 47325
		private readonly IntPtr PageFlipPtr;

		// Token: 0x0400B8DE RID: 47326
		private readonly PageFlipCallback PageFlip;

		// Token: 0x0400B8DF RID: 47327
		private static readonly DestroyUserDataCallback DestroyFB = new DestroyUserDataCallback(LinuxGraphicsContext.HandleDestroyFB);
	}
}
