using System;
using OpenTK.Graphics;

namespace OpenTK.Platform.SDL2
{
	// Token: 0x020005A3 RID: 1443
	internal class Sdl2GraphicsMode : IGraphicsMode
	{
		// Token: 0x0600462B RID: 17963 RVA: 0x000C1278 File Offset: 0x000BF478
		public GraphicsMode SelectGraphicsMode(ColorFormat color, int depth, int stencil, int samples, ColorFormat accum, int buffers, bool stereo)
		{
			return new GraphicsMode(new IntPtr?(IntPtr.Zero), color, depth, stencil, samples, accum, buffers, stereo);
		}
	}
}
