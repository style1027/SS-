using System;
using Engine.Media;

namespace Engine.Graphics
{
	// Token: 0x0200013A RID: 314
	public sealed class PrimitivesRenderer2D : BasePrimitivesRenderer<FlatBatch2D, TexturedBatch2D, FontBatch2D>
	{
		// Token: 0x06000BC5 RID: 3013 RVA: 0x0003BF6C File Offset: 0x0003A16C
		public static Matrix ViewportMatrix()
		{
			Viewport viewport = Display.Viewport;
			float num = 1f / (float)viewport.Width;
			float num2 = 1f / (float)viewport.Height;
			return new Matrix(2f * num, 0f, 0f, 0f, 0f, -2f * num2, 0f, 0f, 0f, 0f, 1f, 0f, -1f, 1f, 0f, 1f);
		}

		// Token: 0x06000BC6 RID: 3014 RVA: 0x0003BFFC File Offset: 0x0003A1FC
		public FlatBatch2D FlatBatch(int layer = 0, DepthStencilState depthStencilState = null, RasterizerState rasterizerState = null, BlendState blendState = null)
		{
			depthStencilState = (depthStencilState ?? DepthStencilState.None);
			rasterizerState = (rasterizerState ?? RasterizerState.CullNoneScissor);
			blendState = (blendState ?? BlendState.AlphaBlend);
			return base.FindFlatBatch(layer, depthStencilState, rasterizerState, blendState);
		}

		// Token: 0x06000BC7 RID: 3015 RVA: 0x0003C040 File Offset: 0x0003A240
		public TexturedBatch2D TexturedBatch(Texture2D texture, bool useAlphaTest = false, int layer = 0, DepthStencilState depthStencilState = null, RasterizerState rasterizerState = null, BlendState blendState = null, SamplerState samplerState = null)
		{
			depthStencilState = (depthStencilState ?? DepthStencilState.None);
			rasterizerState = (rasterizerState ?? RasterizerState.CullNoneScissor);
			blendState = (blendState ?? BlendState.AlphaBlend);
			samplerState = (samplerState ?? SamplerState.LinearClamp);
			return base.FindTexturedBatch(texture, useAlphaTest, layer, depthStencilState, rasterizerState, blendState, samplerState);
		}

		// Token: 0x06000BC8 RID: 3016 RVA: 0x0003C098 File Offset: 0x0003A298
		public FontBatch2D FontBatch(BitmapFont font = null, int layer = 0, DepthStencilState depthStencilState = null, RasterizerState rasterizerState = null, BlendState blendState = null, SamplerState samplerState = null)
		{
			font = (font ?? BitmapFont.DebugFont);
			depthStencilState = (depthStencilState ?? DepthStencilState.None);
			rasterizerState = (rasterizerState ?? RasterizerState.CullNoneScissor);
			blendState = (blendState ?? BlendState.AlphaBlend);
			samplerState = (samplerState ?? SamplerState.LinearClamp);
			return base.FindFontBatch(font, layer, depthStencilState, rasterizerState, blendState, samplerState);
		}

		// Token: 0x06000BC9 RID: 3017 RVA: 0x0003C0F8 File Offset: 0x0003A2F8
		public void Flush(bool clearAfterFlush = true, int maxLayer = 2147483647)
		{
			base.Flush(PrimitivesRenderer2D.ViewportMatrix(), clearAfterFlush, maxLayer);
		}
	}
}
