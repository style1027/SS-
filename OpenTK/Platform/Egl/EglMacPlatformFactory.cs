using System;
using OpenTK.Graphics;
using OpenTK.Platform.MacOS;

namespace OpenTK.Platform.Egl
{
	// Token: 0x02000077 RID: 119
	internal class EglMacPlatformFactory : MacOSFactory
	{
		// Token: 0x0600077C RID: 1916 RVA: 0x00018CF4 File Offset: 0x00016EF4
		public override IGraphicsContext CreateGLContext(GraphicsMode mode, IWindowInfo window, IGraphicsContext shareContext, bool directRendering, int major, int minor, GraphicsContextFlags flags)
		{
			throw new NotImplementedException();
		}

		// Token: 0x0600077D RID: 1917 RVA: 0x00018CFC File Offset: 0x00016EFC
		public override IGraphicsContext CreateGLContext(ContextHandle handle, IWindowInfo window, IGraphicsContext shareContext, bool directRendering, int major, int minor, GraphicsContextFlags flags)
		{
			throw new NotImplementedException();
		}
	}
}
