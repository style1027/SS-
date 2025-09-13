using System;
using OpenTK.Graphics;
using OpenTK.Input;

namespace OpenTK.Platform
{
	// Token: 0x0200005F RID: 95
	internal interface IPlatformFactory : IDisposable
	{
		// Token: 0x06000696 RID: 1686
		INativeWindow CreateNativeWindow(int x, int y, int width, int height, string title, GraphicsMode mode, GameWindowFlags options, DisplayDevice device);

		// Token: 0x06000697 RID: 1687
		IDisplayDeviceDriver CreateDisplayDeviceDriver();

		// Token: 0x06000698 RID: 1688
		IGraphicsContext CreateGLContext(GraphicsMode mode, IWindowInfo window, IGraphicsContext shareContext, bool directRendering, int major, int minor, GraphicsContextFlags flags);

		// Token: 0x06000699 RID: 1689
		IGraphicsContext CreateGLContext(ContextHandle handle, IWindowInfo window, IGraphicsContext shareContext, bool directRendering, int major, int minor, GraphicsContextFlags flags);

		// Token: 0x0600069A RID: 1690
		GraphicsContext.GetCurrentContextDelegate CreateGetCurrentGraphicsContext();

		// Token: 0x0600069B RID: 1691
		IKeyboardDriver2 CreateKeyboardDriver();

		// Token: 0x0600069C RID: 1692
		IMouseDriver2 CreateMouseDriver();

		// Token: 0x0600069D RID: 1693
		IGamePadDriver CreateGamePadDriver();

		// Token: 0x0600069E RID: 1694
		IJoystickDriver2 CreateJoystickDriver();

		// Token: 0x0600069F RID: 1695
		[Obsolete]
		IJoystickDriver CreateLegacyJoystickDriver();

		// Token: 0x060006A0 RID: 1696
		void RegisterResource(IDisposable resource);
	}
}
