using System;
using OpenTK.Graphics;
using OpenTK.Input;

namespace OpenTK.Platform.SDL2
{
	// Token: 0x020005A1 RID: 1441
	internal class Sdl2Factory : PlatformFactoryBase
	{
		// Token: 0x1700042E RID: 1070
		// (get) Token: 0x0600460C RID: 17932 RVA: 0x000C0BBC File Offset: 0x000BEDBC
		// (set) Token: 0x0600460D RID: 17933 RVA: 0x000C0BC4 File Offset: 0x000BEDC4
		public static bool UseFullscreenDesktop { get; set; }

		// Token: 0x0600460E RID: 17934 RVA: 0x000C0BCC File Offset: 0x000BEDCC
		public Sdl2Factory()
		{
			Sdl2Factory.UseFullscreenDesktop = true;
		}

		// Token: 0x0600460F RID: 17935 RVA: 0x000C0BE8 File Offset: 0x000BEDE8
		public override INativeWindow CreateNativeWindow(int x, int y, int width, int height, string title, GraphicsMode mode, GameWindowFlags options, DisplayDevice device)
		{
			return new Sdl2NativeWindow(x, y, width, height, title, options, device);
		}

		// Token: 0x06004610 RID: 17936 RVA: 0x000C0BFC File Offset: 0x000BEDFC
		public override IDisplayDeviceDriver CreateDisplayDeviceDriver()
		{
			return new Sdl2DisplayDeviceDriver();
		}

		// Token: 0x06004611 RID: 17937 RVA: 0x000C0C04 File Offset: 0x000BEE04
		public override IGraphicsContext CreateGLContext(GraphicsMode mode, IWindowInfo window, IGraphicsContext shareContext, bool directRendering, int major, int minor, GraphicsContextFlags flags)
		{
			return new Sdl2GraphicsContext(mode, window, shareContext, major, minor, flags);
		}

		// Token: 0x06004612 RID: 17938 RVA: 0x000C0C14 File Offset: 0x000BEE14
		public override IGraphicsContext CreateGLContext(ContextHandle handle, IWindowInfo window, IGraphicsContext shareContext, bool directRendering, int major, int minor, GraphicsContextFlags flags)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06004613 RID: 17939 RVA: 0x000C0C1C File Offset: 0x000BEE1C
		public override GraphicsContext.GetCurrentContextDelegate CreateGetCurrentGraphicsContext()
		{
			return () => Sdl2GraphicsContext.GetCurrentContext();
		}

		// Token: 0x06004614 RID: 17940 RVA: 0x000C0C3C File Offset: 0x000BEE3C
		public override IKeyboardDriver2 CreateKeyboardDriver()
		{
			return this.InputDriver.KeyboardDriver;
		}

		// Token: 0x06004615 RID: 17941 RVA: 0x000C0C4C File Offset: 0x000BEE4C
		public override IMouseDriver2 CreateMouseDriver()
		{
			return this.InputDriver.MouseDriver;
		}

		// Token: 0x06004616 RID: 17942 RVA: 0x000C0C5C File Offset: 0x000BEE5C
		public override IJoystickDriver2 CreateJoystickDriver()
		{
			return this.InputDriver.JoystickDriver;
		}

		// Token: 0x06004617 RID: 17943 RVA: 0x000C0C6C File Offset: 0x000BEE6C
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

		// Token: 0x04005211 RID: 21009
		private readonly Sdl2InputDriver InputDriver = new Sdl2InputDriver();
	}
}
