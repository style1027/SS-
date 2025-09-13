using System;
using Engine.Media;

namespace Engine.Graphics
{
	// Token: 0x0200013B RID: 315
	public sealed class PrimitivesRenderer3D : BasePrimitivesRenderer<FlatBatch3D, TexturedBatch3D, FontBatch3D>
	{
		// Token: 0x06000BCB RID: 3019 RVA: 0x0003C114 File Offset: 0x0003A314
		public FlatBatch3D FlatBatch(int layer = 0, DepthStencilState depthStencilState = null, RasterizerState rasterizerState = null, BlendState blendState = null)
		{
			depthStencilState = (depthStencilState ?? DepthStencilState.Default);
			rasterizerState = (rasterizerState ?? RasterizerState.CullNoneScissor);
			blendState = (blendState ?? BlendState.AlphaBlend);
			return base.FindFlatBatch(layer, depthStencilState, rasterizerState, blendState);
		}

		// Token: 0x06000BCC RID: 3020 RVA: 0x0003C158 File Offset: 0x0003A358
		public TexturedBatch3D TexturedBatch(Texture2D texture, bool useAlphaTest = false, int layer = 0, DepthStencilState depthStencilState = null, RasterizerState rasterizerState = null, BlendState blendState = null, SamplerState samplerState = null)
		{
			depthStencilState = (depthStencilState ?? DepthStencilState.Default);
			rasterizerState = (rasterizerState ?? RasterizerState.CullNoneScissor);
			blendState = (blendState ?? BlendState.AlphaBlend);
			samplerState = (samplerState ?? SamplerState.LinearClamp);
			return base.FindTexturedBatch(texture, useAlphaTest, layer, depthStencilState, rasterizerState, blendState, samplerState);
		}

		// Token: 0x06000BCD RID: 3021 RVA: 0x0003C1B0 File Offset: 0x0003A3B0
		public FontBatch3D FontBatch(BitmapFont font, int layer = 0, DepthStencilState depthStencilState = null, RasterizerState rasterizerState = null, BlendState blendState = null, SamplerState samplerState = null)
		{
			depthStencilState = (depthStencilState ?? DepthStencilState.Default);
			rasterizerState = (rasterizerState ?? RasterizerState.CullNoneScissor);
			blendState = (blendState ?? BlendState.AlphaBlend);
			samplerState = (samplerState ?? SamplerState.LinearClamp);
			return base.FindFontBatch(font, layer, depthStencilState, rasterizerState, blendState, samplerState);
		}
	}
}
