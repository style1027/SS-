using System;
using OpenTK.Graphics;
using OpenTK.Platform.X11;

namespace OpenTK.Platform.Egl
{
	// Token: 0x0200006D RID: 109
	internal class EglX11PlatformFactory : X11Factory
	{
		// Token: 0x06000720 RID: 1824 RVA: 0x000184DC File Offset: 0x000166DC
		public override IGraphicsContext CreateGLContext(GraphicsMode mode, IWindowInfo window, IGraphicsContext shareContext, bool directRendering, int major, int minor, GraphicsContextFlags flags)
		{
			X11WindowInfo x11WindowInfo = (X11WindowInfo)window;
			EglWindowInfo window2 = new EglWindowInfo(x11WindowInfo.Handle, Egl.GetDisplay(x11WindowInfo.Display));
			return new EglUnixContext(mode, window2, shareContext, major, minor, flags);
		}

		// Token: 0x06000721 RID: 1825 RVA: 0x00018518 File Offset: 0x00016718
		public override IGraphicsContext CreateGLContext(ContextHandle handle, IWindowInfo window, IGraphicsContext shareContext, bool directRendering, int major, int minor, GraphicsContextFlags flags)
		{
			X11WindowInfo x11WindowInfo = (X11WindowInfo)window;
			EglWindowInfo window2 = new EglWindowInfo(x11WindowInfo.Handle, Egl.GetDisplay(x11WindowInfo.Display));
			return new EglUnixContext(handle, window2, shareContext, major, minor, flags);
		}

		// Token: 0x06000722 RID: 1826 RVA: 0x00018554 File Offset: 0x00016754
		public override GraphicsContext.GetCurrentContextDelegate CreateGetCurrentGraphicsContext()
		{
			return () => new ContextHandle(Egl.GetCurrentContext());
		}
	}
}
