using System;

namespace OpenTK.Graphics
{
	// Token: 0x020000E7 RID: 231
	internal interface IGraphicsMode
	{
		// Token: 0x06000984 RID: 2436
		GraphicsMode SelectGraphicsMode(ColorFormat color, int depth, int stencil, int samples, ColorFormat accum, int buffers, bool stereo);
	}
}
