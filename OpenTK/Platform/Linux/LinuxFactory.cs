using System;
using System.IO;
using OpenTK.Graphics;
using OpenTK.Input;
using OpenTK.Platform.Egl;

namespace OpenTK.Platform.Linux
{
	// Token: 0x02000B74 RID: 2932
	internal class LinuxFactory : PlatformFactoryBase
	{
		// Token: 0x170004D8 RID: 1240
		// (get) Token: 0x06005B89 RID: 23433 RVA: 0x000F7FC8 File Offset: 0x000F61C8
		private int gpu_fd
		{
			get
			{
				int fd;
				lock (this)
				{
					if (this._fd == 0)
					{
						this._fd = LinuxFactory.CreateDisplay(out this.gbm_device, out this.egl_display);
					}
					fd = this._fd;
				}
				return fd;
			}
		}

		// Token: 0x06005B8A RID: 23434 RVA: 0x000F8020 File Offset: 0x000F6220
		private static int CreateDisplay(out IntPtr gbm_device, out IntPtr egl_display)
		{
			int num = 0;
			gbm_device = IntPtr.Zero;
			egl_display = IntPtr.Zero;
			string[] files = Directory.GetFiles("/dev/dri");
			foreach (string text in files)
			{
				if (Path.GetFileName(text).StartsWith("card"))
				{
					int num2 = LinuxFactory.SetupDisplay(text, out gbm_device, out egl_display);
					if (num2 >= 0)
					{
						try
						{
							if (LinuxDisplayDriver.QueryDisplays(num2, null))
							{
								num = num2;
								break;
							}
						}
						catch (Exception)
						{
						}
						Libc.close(num2);
					}
				}
			}
			if (num == 0)
			{
				throw new PlatformNotSupportedException();
			}
			return num;
		}

		// Token: 0x06005B8B RID: 23435 RVA: 0x000F80C0 File Offset: 0x000F62C0
		private static int SetupDisplay(string gpu, out IntPtr gbm_device, out IntPtr egl_display)
		{
			gbm_device = IntPtr.Zero;
			egl_display = IntPtr.Zero;
			int num = Libc.open(gpu, OpenFlags.ReadWrite | OpenFlags.CloseOnExec);
			if (num < 0)
			{
				return num;
			}
			gbm_device = Gbm.CreateDevice(num);
			if (gbm_device == IntPtr.Zero)
			{
				throw new NotSupportedException("[KMS] Failed to create GBM device");
			}
			egl_display = Egl.GetDisplay(gbm_device);
			if (egl_display == IntPtr.Zero)
			{
				throw new NotSupportedException("[KMS] Failed to create EGL display");
			}
			int num2;
			int num3;
			if (!Egl.Initialize(egl_display, out num2, out num3))
			{
				ErrorCode error = Egl.GetError();
				throw new NotSupportedException("[KMS] Failed to initialize EGL display. Error code: " + error);
			}
			return num;
		}

		// Token: 0x06005B8C RID: 23436 RVA: 0x000F817C File Offset: 0x000F637C
		protected override void Dispose(bool manual)
		{
			if (this.egl_display != IntPtr.Zero)
			{
				Egl.Terminate(this.egl_display);
				this.egl_display = IntPtr.Zero;
			}
			if (this.gbm_device != IntPtr.Zero)
			{
				Gbm.DestroyDevice(this.gbm_device);
				this.gbm_device = IntPtr.Zero;
			}
			if (this._fd >= 0)
			{
				Libc.close(this._fd);
			}
			base.Dispose(manual);
		}

		// Token: 0x06005B8D RID: 23437 RVA: 0x000F81F8 File Offset: 0x000F63F8
		public override INativeWindow CreateNativeWindow(int x, int y, int width, int height, string title, GraphicsMode mode, GameWindowFlags options, DisplayDevice display_device)
		{
			return new LinuxNativeWindow(this.egl_display, this.gbm_device, this.gpu_fd, x, y, width, height, title, mode, options, display_device);
		}

		// Token: 0x06005B8E RID: 23438 RVA: 0x000F822C File Offset: 0x000F642C
		public override IDisplayDeviceDriver CreateDisplayDeviceDriver()
		{
			return new LinuxDisplayDriver(this.gpu_fd);
		}

		// Token: 0x06005B8F RID: 23439 RVA: 0x000F823C File Offset: 0x000F643C
		public override IGraphicsContext CreateGLContext(GraphicsMode mode, IWindowInfo window, IGraphicsContext shareContext, bool directRendering, int major, int minor, GraphicsContextFlags flags)
		{
			return new LinuxGraphicsContext(mode, (LinuxWindowInfo)window, shareContext, major, minor, flags);
		}

		// Token: 0x06005B90 RID: 23440 RVA: 0x000F8254 File Offset: 0x000F6454
		public override GraphicsContext.GetCurrentContextDelegate CreateGetCurrentGraphicsContext()
		{
			return () => new ContextHandle(Egl.GetCurrentContext());
		}

		// Token: 0x06005B91 RID: 23441 RVA: 0x000F8274 File Offset: 0x000F6474
		public override IKeyboardDriver2 CreateKeyboardDriver()
		{
			IKeyboardDriver2 mouseKeyboardDriver;
			lock (this)
			{
				this.MouseKeyboardDriver = (this.MouseKeyboardDriver ?? new LinuxInput());
				mouseKeyboardDriver = this.MouseKeyboardDriver;
			}
			return mouseKeyboardDriver;
		}

		// Token: 0x06005B92 RID: 23442 RVA: 0x000F82C0 File Offset: 0x000F64C0
		public override IMouseDriver2 CreateMouseDriver()
		{
			IMouseDriver2 mouseKeyboardDriver;
			lock (this)
			{
				this.MouseKeyboardDriver = (this.MouseKeyboardDriver ?? new LinuxInput());
				mouseKeyboardDriver = this.MouseKeyboardDriver;
			}
			return mouseKeyboardDriver;
		}

		// Token: 0x06005B93 RID: 23443 RVA: 0x000F830C File Offset: 0x000F650C
		public override IJoystickDriver2 CreateJoystickDriver()
		{
			IJoystickDriver2 joystickDriver;
			lock (this)
			{
				this.JoystickDriver = (this.JoystickDriver ?? new LinuxJoystick());
				joystickDriver = this.JoystickDriver;
			}
			return joystickDriver;
		}

		// Token: 0x0400B83D RID: 47165
		private const string gpu_path = "/dev/dri";

		// Token: 0x0400B83E RID: 47166
		private int _fd;

		// Token: 0x0400B83F RID: 47167
		private IntPtr gbm_device;

		// Token: 0x0400B840 RID: 47168
		private IntPtr egl_display;

		// Token: 0x0400B841 RID: 47169
		private IJoystickDriver2 JoystickDriver;

		// Token: 0x0400B842 RID: 47170
		private LinuxInput MouseKeyboardDriver;
	}
}
