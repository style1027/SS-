using System;
using OpenTK.Graphics;
using OpenTK.Platform.SDL2;

namespace OpenTK.Platform.Egl
{
	// Token: 0x020005E4 RID: 1508
	internal class EglSdl2PlatformFactory : Sdl2Factory
	{
		// Token: 0x060046EB RID: 18155 RVA: 0x000C33C0 File Offset: 0x000C15C0
		public override IGraphicsContext CreateGLContext(GraphicsMode mode, IWindowInfo window, IGraphicsContext shareContext, bool directRendering, int major, int minor, GraphicsContextFlags flags)
		{
			flags |= GraphicsContextFlags.Embedded;
			return base.CreateGLContext(mode, window, shareContext, directRendering, major, minor, flags);
		}
	}
}
