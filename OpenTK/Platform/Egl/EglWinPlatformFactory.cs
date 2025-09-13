using System;
using OpenTK.Graphics;
using OpenTK.Platform.Windows;

namespace OpenTK.Platform.Egl
{
	// Token: 0x0200006F RID: 111
	internal class EglWinPlatformFactory : WinFactory
	{
		// Token: 0x06000735 RID: 1845 RVA: 0x00018770 File Offset: 0x00016970
		public override IGraphicsContext CreateGLContext(GraphicsMode mode, IWindowInfo window, IGraphicsContext shareContext, bool directRendering, int major, int minor, GraphicsContextFlags flags)
		{
			WinWindowInfo winWindowInfo = (WinWindowInfo)window;
			IntPtr display = this.GetDisplay(winWindowInfo.DeviceContext);
			EglWindowInfo window2 = new EglWindowInfo(winWindowInfo.Handle, display);
			return new EglWinContext(mode, window2, shareContext, major, minor, flags);
		}

		// Token: 0x06000736 RID: 1846 RVA: 0x000187AC File Offset: 0x000169AC
		public override IGraphicsContext CreateGLContext(ContextHandle handle, IWindowInfo window, IGraphicsContext shareContext, bool directRendering, int major, int minor, GraphicsContextFlags flags)
		{
			WinWindowInfo winWindowInfo = (WinWindowInfo)window;
			IntPtr display = this.GetDisplay(winWindowInfo.DeviceContext);
			EglWindowInfo window2 = new EglWindowInfo(winWindowInfo.Handle, display);
			return new EglWinContext(handle, window2, shareContext, major, minor, flags);
		}

		// Token: 0x06000737 RID: 1847 RVA: 0x000187E8 File Offset: 0x000169E8
		public override GraphicsContext.GetCurrentContextDelegate CreateGetCurrentGraphicsContext()
		{
			return () => new ContextHandle(Egl.GetCurrentContext());
		}

		// Token: 0x06000738 RID: 1848 RVA: 0x00018808 File Offset: 0x00016A08
		private IntPtr GetDisplay(IntPtr dc)
		{
			IntPtr display = Egl.GetDisplay(dc);
			if (display == IntPtr.Zero)
			{
				display = Egl.GetDisplay(IntPtr.Zero);
			}
			return display;
		}
	}
}
