using System;
using OpenTK.Graphics;
using OpenTK.Input;
using OpenTK.Platform.Egl;
using OpenTK.Platform.Linux;
using OpenTK.Platform.MacOS;
using OpenTK.Platform.SDL2;
using OpenTK.Platform.Windows;
using OpenTK.Platform.X11;

namespace OpenTK.Platform
{
	// Token: 0x02000060 RID: 96
	internal sealed class Factory : IPlatformFactory, IDisposable
	{
		// Token: 0x060006A1 RID: 1697 RVA: 0x00017988 File Offset: 0x00015B88
		static Factory()
		{
			Toolkit.Init();
		}

		// Token: 0x060006A2 RID: 1698 RVA: 0x00017990 File Offset: 0x00015B90
		public Factory()
		{
			Toolkit.Init();
			if (Configuration.RunningOnSdl2)
			{
				Factory.Default = new Sdl2Factory();
			}
			else if (Configuration.RunningOnX11)
			{
				Factory.Default = new X11Factory();
			}
			else if (Configuration.RunningOnLinux)
			{
				Factory.Default = new LinuxFactory();
			}
			else if (Configuration.RunningOnWindows)
			{
				Factory.Default = new WinFactory();
			}
			else if (Configuration.RunningOnMacOS)
			{
				Factory.Default = new MacOSFactory();
			}
			else
			{
				Factory.Default = new Factory.UnsupportedPlatform();
			}
			if (Configuration.RunningOnSdl2)
			{
				Factory.Embedded = Factory.Default;
			}
			else if (Egl.IsSupported)
			{
				if (Configuration.RunningOnLinux)
				{
					Factory.Embedded = Factory.Default;
				}
				else if (Configuration.RunningOnX11)
				{
					Factory.Embedded = new EglX11PlatformFactory();
				}
				else if (Configuration.RunningOnWindows)
				{
					Factory.Embedded = new EglWinPlatformFactory();
				}
				else if (Configuration.RunningOnMacOS)
				{
					Factory.Embedded = new EglMacPlatformFactory();
				}
				else
				{
					Factory.Embedded = new Factory.UnsupportedPlatform();
				}
			}
			else
			{
				Factory.Embedded = new Factory.UnsupportedPlatform();
			}
			if (Factory.Default is Factory.UnsupportedPlatform && !(Factory.Embedded is Factory.UnsupportedPlatform))
			{
				Factory.Default = Factory.Embedded;
			}
		}

		// Token: 0x1700015A RID: 346
		// (get) Token: 0x060006A3 RID: 1699 RVA: 0x00017AB0 File Offset: 0x00015CB0
		// (set) Token: 0x060006A4 RID: 1700 RVA: 0x00017AB8 File Offset: 0x00015CB8
		public static IPlatformFactory Default
		{
			get
			{
				return Factory.default_implementation;
			}
			private set
			{
				Factory.default_implementation = value;
			}
		}

		// Token: 0x1700015B RID: 347
		// (get) Token: 0x060006A5 RID: 1701 RVA: 0x00017AC0 File Offset: 0x00015CC0
		// (set) Token: 0x060006A6 RID: 1702 RVA: 0x00017AC8 File Offset: 0x00015CC8
		public static IPlatformFactory Embedded
		{
			get
			{
				return Factory.embedded_implementation;
			}
			private set
			{
				Factory.embedded_implementation = value;
			}
		}

		// Token: 0x060006A7 RID: 1703 RVA: 0x00017AD0 File Offset: 0x00015CD0
		public INativeWindow CreateNativeWindow(int x, int y, int width, int height, string title, GraphicsMode mode, GameWindowFlags options, DisplayDevice device)
		{
			return Factory.default_implementation.CreateNativeWindow(x, y, width, height, title, mode, options, device);
		}

		// Token: 0x060006A8 RID: 1704 RVA: 0x00017AF4 File Offset: 0x00015CF4
		public IDisplayDeviceDriver CreateDisplayDeviceDriver()
		{
			return Factory.default_implementation.CreateDisplayDeviceDriver();
		}

		// Token: 0x060006A9 RID: 1705 RVA: 0x00017B00 File Offset: 0x00015D00
		public IGraphicsContext CreateGLContext(GraphicsMode mode, IWindowInfo window, IGraphicsContext shareContext, bool directRendering, int major, int minor, GraphicsContextFlags flags)
		{
			return Factory.default_implementation.CreateGLContext(mode, window, shareContext, directRendering, major, minor, flags);
		}

		// Token: 0x060006AA RID: 1706 RVA: 0x00017B18 File Offset: 0x00015D18
		public IGraphicsContext CreateGLContext(ContextHandle handle, IWindowInfo window, IGraphicsContext shareContext, bool directRendering, int major, int minor, GraphicsContextFlags flags)
		{
			return Factory.default_implementation.CreateGLContext(handle, window, shareContext, directRendering, major, minor, flags);
		}

		// Token: 0x060006AB RID: 1707 RVA: 0x00017B30 File Offset: 0x00015D30
		public GraphicsContext.GetCurrentContextDelegate CreateGetCurrentGraphicsContext()
		{
			return Factory.default_implementation.CreateGetCurrentGraphicsContext();
		}

		// Token: 0x060006AC RID: 1708 RVA: 0x00017B3C File Offset: 0x00015D3C
		public IKeyboardDriver2 CreateKeyboardDriver()
		{
			return Factory.default_implementation.CreateKeyboardDriver();
		}

		// Token: 0x060006AD RID: 1709 RVA: 0x00017B48 File Offset: 0x00015D48
		public IMouseDriver2 CreateMouseDriver()
		{
			return Factory.default_implementation.CreateMouseDriver();
		}

		// Token: 0x060006AE RID: 1710 RVA: 0x00017B54 File Offset: 0x00015D54
		public IGamePadDriver CreateGamePadDriver()
		{
			return Factory.default_implementation.CreateGamePadDriver();
		}

		// Token: 0x060006AF RID: 1711 RVA: 0x00017B60 File Offset: 0x00015D60
		public IJoystickDriver2 CreateJoystickDriver()
		{
			return Factory.default_implementation.CreateJoystickDriver();
		}

		// Token: 0x060006B0 RID: 1712 RVA: 0x00017B6C File Offset: 0x00015D6C
		[Obsolete]
		public IJoystickDriver CreateLegacyJoystickDriver()
		{
			return Factory.default_implementation.CreateLegacyJoystickDriver();
		}

		// Token: 0x060006B1 RID: 1713 RVA: 0x00017B78 File Offset: 0x00015D78
		public void RegisterResource(IDisposable resource)
		{
			Factory.default_implementation.RegisterResource(resource);
		}

		// Token: 0x060006B2 RID: 1714 RVA: 0x00017B88 File Offset: 0x00015D88
		private void Dispose(bool manual)
		{
			if (!this.disposed)
			{
				if (manual)
				{
					Factory.Default.Dispose();
					if (Factory.Embedded != Factory.Default)
					{
						Factory.Embedded.Dispose();
					}
				}
				this.disposed = true;
			}
		}

		// Token: 0x060006B3 RID: 1715 RVA: 0x00017BBC File Offset: 0x00015DBC
		public void Dispose()
		{
			this.Dispose(true);
			GC.SuppressFinalize(this);
		}

		// Token: 0x060006B4 RID: 1716 RVA: 0x00017BCC File Offset: 0x00015DCC
		~Factory()
		{
			this.Dispose(false);
		}

		// Token: 0x040001C4 RID: 452
		private bool disposed;

		// Token: 0x040001C5 RID: 453
		private static IPlatformFactory default_implementation;

		// Token: 0x040001C6 RID: 454
		private static IPlatformFactory embedded_implementation;

		// Token: 0x02000061 RID: 97
		private class UnsupportedPlatform : PlatformFactoryBase
		{
			// Token: 0x060006B5 RID: 1717 RVA: 0x00017BFC File Offset: 0x00015DFC
			public override INativeWindow CreateNativeWindow(int x, int y, int width, int height, string title, GraphicsMode mode, GameWindowFlags options, DisplayDevice device)
			{
				throw new PlatformNotSupportedException(Factory.UnsupportedPlatform.error_string);
			}

			// Token: 0x060006B6 RID: 1718 RVA: 0x00017C08 File Offset: 0x00015E08
			public override IDisplayDeviceDriver CreateDisplayDeviceDriver()
			{
				throw new PlatformNotSupportedException(Factory.UnsupportedPlatform.error_string);
			}

			// Token: 0x060006B7 RID: 1719 RVA: 0x00017C14 File Offset: 0x00015E14
			public override IGraphicsContext CreateGLContext(GraphicsMode mode, IWindowInfo window, IGraphicsContext shareContext, bool directRendering, int major, int minor, GraphicsContextFlags flags)
			{
				throw new PlatformNotSupportedException(Factory.UnsupportedPlatform.error_string);
			}

			// Token: 0x060006B8 RID: 1720 RVA: 0x00017C20 File Offset: 0x00015E20
			public override IGraphicsContext CreateGLContext(ContextHandle handle, IWindowInfo window, IGraphicsContext shareContext, bool directRendering, int major, int minor, GraphicsContextFlags flags)
			{
				throw new PlatformNotSupportedException(Factory.UnsupportedPlatform.error_string);
			}

			// Token: 0x060006B9 RID: 1721 RVA: 0x00017C2C File Offset: 0x00015E2C
			public override GraphicsContext.GetCurrentContextDelegate CreateGetCurrentGraphicsContext()
			{
				throw new PlatformNotSupportedException(Factory.UnsupportedPlatform.error_string);
			}

			// Token: 0x060006BA RID: 1722 RVA: 0x00017C38 File Offset: 0x00015E38
			public override IKeyboardDriver2 CreateKeyboardDriver()
			{
				throw new PlatformNotSupportedException(Factory.UnsupportedPlatform.error_string);
			}

			// Token: 0x060006BB RID: 1723 RVA: 0x00017C44 File Offset: 0x00015E44
			public override IMouseDriver2 CreateMouseDriver()
			{
				throw new PlatformNotSupportedException(Factory.UnsupportedPlatform.error_string);
			}

			// Token: 0x060006BC RID: 1724 RVA: 0x00017C50 File Offset: 0x00015E50
			public override IJoystickDriver2 CreateJoystickDriver()
			{
				throw new PlatformNotSupportedException(Factory.UnsupportedPlatform.error_string);
			}

			// Token: 0x040001C7 RID: 455
			private static readonly string error_string = "Please, refer to http://www.opentk.com for more information.";
		}
	}
}
