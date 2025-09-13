using System;
using System.Runtime.InteropServices;
using OpenTK.Graphics;
using OpenTK.Input;

namespace OpenTK.Platform.Windows
{
	// Token: 0x0200006E RID: 110
	internal class WinFactory : PlatformFactoryBase
	{
		// Token: 0x17000169 RID: 361
		// (get) Token: 0x06000725 RID: 1829 RVA: 0x00018588 File Offset: 0x00016788
		// (set) Token: 0x06000726 RID: 1830 RVA: 0x00018590 File Offset: 0x00016790
		internal static IntPtr OpenGLHandle { get; private set; }

		// Token: 0x06000727 RID: 1831 RVA: 0x00018598 File Offset: 0x00016798
		public WinFactory()
		{
			if (Environment.OSVersion.Version.Major <= 4)
			{
				throw new PlatformNotSupportedException("OpenTK requires Windows XP or higher");
			}
			WinFactory.LoadOpenGL();
			if (Environment.OSVersion.Version.Major >= 6 && Toolkit.Options.EnableHighResolution)
			{
				Functions.SetProcessDPIAware();
			}
		}

		// Token: 0x06000728 RID: 1832 RVA: 0x000185FC File Offset: 0x000167FC
		private static void LoadOpenGL()
		{
			WinFactory.OpenGLHandle = Functions.LoadLibrary("OPENGL32.DLL");
			if (WinFactory.OpenGLHandle == IntPtr.Zero)
			{
				throw new ApplicationException(string.Format("LoadLibrary(\"{0}\") call failed with code {1}", "OPENGL32.DLL", Marshal.GetLastWin32Error()));
			}
		}

		// Token: 0x06000729 RID: 1833 RVA: 0x00018648 File Offset: 0x00016848
		public override INativeWindow CreateNativeWindow(int x, int y, int width, int height, string title, GraphicsMode mode, GameWindowFlags options, DisplayDevice device)
		{
			return new WinGLNative(x, y, width, height, title, options, device);
		}

		// Token: 0x0600072A RID: 1834 RVA: 0x0001865C File Offset: 0x0001685C
		public override IDisplayDeviceDriver CreateDisplayDeviceDriver()
		{
			return new WinDisplayDeviceDriver();
		}

		// Token: 0x0600072B RID: 1835 RVA: 0x00018664 File Offset: 0x00016864
		public override IGraphicsContext CreateGLContext(GraphicsMode mode, IWindowInfo window, IGraphicsContext shareContext, bool directRendering, int major, int minor, GraphicsContextFlags flags)
		{
			return new WinGLContext(mode, (WinWindowInfo)window, shareContext, major, minor, flags);
		}

		// Token: 0x0600072C RID: 1836 RVA: 0x0001867C File Offset: 0x0001687C
		public override IGraphicsContext CreateGLContext(ContextHandle handle, IWindowInfo window, IGraphicsContext shareContext, bool directRendering, int major, int minor, GraphicsContextFlags flags)
		{
			return new WinGLContext(handle, (WinWindowInfo)window, shareContext, major, minor, flags);
		}

		// Token: 0x0600072D RID: 1837 RVA: 0x00018694 File Offset: 0x00016894
		public override GraphicsContext.GetCurrentContextDelegate CreateGetCurrentGraphicsContext()
		{
			return () => new ContextHandle(Wgl.GetCurrentContext());
		}

		// Token: 0x0600072E RID: 1838 RVA: 0x000186B4 File Offset: 0x000168B4
		public override IKeyboardDriver2 CreateKeyboardDriver()
		{
			return this.InputDriver.KeyboardDriver;
		}

		// Token: 0x0600072F RID: 1839 RVA: 0x000186C4 File Offset: 0x000168C4
		public override IMouseDriver2 CreateMouseDriver()
		{
			return this.InputDriver.MouseDriver;
		}

		// Token: 0x06000730 RID: 1840 RVA: 0x000186D4 File Offset: 0x000168D4
		public override IGamePadDriver CreateGamePadDriver()
		{
			return this.InputDriver.GamePadDriver;
		}

		// Token: 0x06000731 RID: 1841 RVA: 0x000186E4 File Offset: 0x000168E4
		public override IJoystickDriver2 CreateJoystickDriver()
		{
			return this.InputDriver.JoystickDriver;
		}

		// Token: 0x1700016A RID: 362
		// (get) Token: 0x06000732 RID: 1842 RVA: 0x000186F4 File Offset: 0x000168F4
		private IInputDriver2 InputDriver
		{
			get
			{
				IInputDriver2 result;
				lock (this.SyncRoot)
				{
					if (this.inputDriver == null)
					{
						this.inputDriver = new WinRawInput();
					}
					result = this.inputDriver;
				}
				return result;
			}
		}

		// Token: 0x06000733 RID: 1843 RVA: 0x00018744 File Offset: 0x00016944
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

		// Token: 0x040001D3 RID: 467
		private const string OpenGLName = "OPENGL32.DLL";

		// Token: 0x040001D4 RID: 468
		private readonly object SyncRoot = new object();

		// Token: 0x040001D5 RID: 469
		private IInputDriver2 inputDriver;
	}
}
