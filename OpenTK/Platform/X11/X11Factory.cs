using System;
using OpenTK.Graphics;
using OpenTK.Input;

namespace OpenTK.Platform.X11
{
	// Token: 0x0200006C RID: 108
	internal class X11Factory : PlatformFactoryBase
	{
		// Token: 0x17000168 RID: 360
		// (get) Token: 0x06000714 RID: 1812 RVA: 0x000183D0 File Offset: 0x000165D0
		private IInputDriver2 InputDriver
		{
			get
			{
				if (this.input_driver == null)
				{
					if (XI2MouseKeyboard.IsSupported(IntPtr.Zero))
					{
						this.input_driver = new XI2Input();
					}
					else
					{
						this.input_driver = new X11Input();
					}
				}
				return this.input_driver;
			}
		}

		// Token: 0x06000715 RID: 1813 RVA: 0x00018404 File Offset: 0x00016604
		public X11Factory()
		{
			Functions.XInitThreads();
		}

		// Token: 0x06000716 RID: 1814 RVA: 0x00018414 File Offset: 0x00016614
		public override INativeWindow CreateNativeWindow(int x, int y, int width, int height, string title, GraphicsMode mode, GameWindowFlags options, DisplayDevice device)
		{
			return new X11GLNative(x, y, width, height, title, mode, options, device);
		}

		// Token: 0x06000717 RID: 1815 RVA: 0x00018428 File Offset: 0x00016628
		public override IDisplayDeviceDriver CreateDisplayDeviceDriver()
		{
			return new X11DisplayDevice();
		}

		// Token: 0x06000718 RID: 1816 RVA: 0x00018430 File Offset: 0x00016630
		public override IGraphicsContext CreateGLContext(GraphicsMode mode, IWindowInfo window, IGraphicsContext shareContext, bool directRendering, int major, int minor, GraphicsContextFlags flags)
		{
			return new X11GLContext(mode, window, shareContext, directRendering, major, minor, flags);
		}

		// Token: 0x06000719 RID: 1817 RVA: 0x00018444 File Offset: 0x00016644
		public override IGraphicsContext CreateGLContext(ContextHandle handle, IWindowInfo window, IGraphicsContext shareContext, bool directRendering, int major, int minor, GraphicsContextFlags flags)
		{
			return new X11GLContext(handle, window, shareContext, directRendering, major, minor, flags);
		}

		// Token: 0x0600071A RID: 1818 RVA: 0x00018458 File Offset: 0x00016658
		public override GraphicsContext.GetCurrentContextDelegate CreateGetCurrentGraphicsContext()
		{
			return () => new ContextHandle(Glx.GetCurrentContext());
		}

		// Token: 0x0600071B RID: 1819 RVA: 0x00018478 File Offset: 0x00016678
		public override IKeyboardDriver2 CreateKeyboardDriver()
		{
			return this.InputDriver.KeyboardDriver;
		}

		// Token: 0x0600071C RID: 1820 RVA: 0x00018488 File Offset: 0x00016688
		public override IMouseDriver2 CreateMouseDriver()
		{
			return this.InputDriver.MouseDriver;
		}

		// Token: 0x0600071D RID: 1821 RVA: 0x00018498 File Offset: 0x00016698
		public override IJoystickDriver2 CreateJoystickDriver()
		{
			return this.InputDriver.JoystickDriver;
		}

		// Token: 0x0600071E RID: 1822 RVA: 0x000184A8 File Offset: 0x000166A8
		protected override void Dispose(bool manual)
		{
			base.Dispose(manual);
			if (manual && this.input_driver != null)
			{
				this.input_driver.Dispose();
				this.input_driver = null;
			}
		}

		// Token: 0x040001D0 RID: 464
		private IInputDriver2 input_driver;
	}
}
