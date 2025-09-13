using System;
using OpenTK.Graphics;
using OpenTK.Input;

namespace OpenTK.Platform.MacOS
{
	// Token: 0x02000076 RID: 118
	internal class MacOSFactory : PlatformFactoryBase
	{
		// Token: 0x06000770 RID: 1904 RVA: 0x00018C20 File Offset: 0x00016E20
		public MacOSFactory()
		{
			NSApplication.Initialize();
			this.InputDriver = new HIDInput();
		}

		// Token: 0x06000771 RID: 1905 RVA: 0x00018C38 File Offset: 0x00016E38
		public override INativeWindow CreateNativeWindow(int x, int y, int width, int height, string title, GraphicsMode mode, GameWindowFlags options, DisplayDevice device)
		{
			return new CocoaNativeWindow(x, y, width, height, title, mode, options, device);
		}

		// Token: 0x06000772 RID: 1906 RVA: 0x00018C4C File Offset: 0x00016E4C
		public override IDisplayDeviceDriver CreateDisplayDeviceDriver()
		{
			return new QuartzDisplayDeviceDriver();
		}

		// Token: 0x06000773 RID: 1907 RVA: 0x00018C54 File Offset: 0x00016E54
		public override IGraphicsContext CreateGLContext(GraphicsMode mode, IWindowInfo window, IGraphicsContext shareContext, bool directRendering, int major, int minor, GraphicsContextFlags flags)
		{
			return new CocoaContext(mode, window, shareContext, major, minor);
		}

		// Token: 0x06000774 RID: 1908 RVA: 0x00018C64 File Offset: 0x00016E64
		public override IGraphicsContext CreateGLContext(ContextHandle handle, IWindowInfo window, IGraphicsContext shareContext, bool directRendering, int major, int minor, GraphicsContextFlags flags)
		{
			return new CocoaContext(handle, window, shareContext, major, minor);
		}

		// Token: 0x06000775 RID: 1909 RVA: 0x00018C74 File Offset: 0x00016E74
		public override GraphicsContext.GetCurrentContextDelegate CreateGetCurrentGraphicsContext()
		{
			return () => new ContextHandle(CocoaContext.CurrentContext);
		}

		// Token: 0x06000776 RID: 1910 RVA: 0x00018C94 File Offset: 0x00016E94
		public override IKeyboardDriver2 CreateKeyboardDriver()
		{
			return this.InputDriver.KeyboardDriver;
		}

		// Token: 0x06000777 RID: 1911 RVA: 0x00018CA4 File Offset: 0x00016EA4
		public override IMouseDriver2 CreateMouseDriver()
		{
			return this.InputDriver.MouseDriver;
		}

		// Token: 0x06000778 RID: 1912 RVA: 0x00018CB4 File Offset: 0x00016EB4
		public override IJoystickDriver2 CreateJoystickDriver()
		{
			return this.InputDriver.JoystickDriver;
		}

		// Token: 0x06000779 RID: 1913 RVA: 0x00018CC4 File Offset: 0x00016EC4
		protected override void Dispose(bool manual)
		{
			if (!this.IsDisposed)
			{
				if (manual)
				{
					this.InputDriver.Dispose();
				}
				base.Dispose(manual);
			}
		}

		// Token: 0x04000263 RID: 611
		internal const float ScrollFactor = 0.1f;

		// Token: 0x04000264 RID: 612
		internal static bool ExclusiveFullscreen;

		// Token: 0x04000265 RID: 613
		private readonly IInputDriver2 InputDriver;
	}
}
