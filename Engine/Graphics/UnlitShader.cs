using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;

namespace Engine.Graphics
{
	// Token: 0x0200012B RID: 299
	public class UnlitShader : Shader
	{
		// Token: 0x17000165 RID: 357
		// (set) Token: 0x06000B63 RID: 2915 RVA: 0x0003A03E File Offset: 0x0003823E
		public Texture2D Texture
		{
			set
			{
				this.m_textureParameter.SetValue(value);
			}
		}

		// Token: 0x17000166 RID: 358
		// (set) Token: 0x06000B64 RID: 2916 RVA: 0x0003A04E File Offset: 0x0003824E
		public SamplerState SamplerState
		{
			set
			{
				this.m_samplerStateParameter.SetValue(value);
			}
		}

		// Token: 0x17000167 RID: 359
		// (set) Token: 0x06000B65 RID: 2917 RVA: 0x0003A05E File Offset: 0x0003825E
		public Vector4 Color
		{
			set
			{
				this.m_colorParameter.SetValue(value);
			}
		}

		// Token: 0x17000168 RID: 360
		// (set) Token: 0x06000B66 RID: 2918 RVA: 0x0003A06E File Offset: 0x0003826E
		public Vector4 AdditiveColor
		{
			set
			{
				this.m_additiveColorParameter.SetValue(value);
			}
		}

		// Token: 0x17000169 RID: 361
		// (set) Token: 0x06000B67 RID: 2919 RVA: 0x0003A07E File Offset: 0x0003827E
		public float AlphaThreshold
		{
			set
			{
				this.m_alphaThresholdParameter.SetValue(value);
			}
		}

		// Token: 0x1700016A RID: 362
		// (set) Token: 0x06000B68 RID: 2920 RVA: 0x0003A08E File Offset: 0x0003828E
		public float Time
		{
			set
			{
				this.m_time.SetValue(value);
			}
		}

		// Token: 0x06000B69 RID: 2921 RVA: 0x0003A0A0 File Offset: 0x000382A0
		public UnlitShader(string vsc, string psc, bool useVertexColor, bool useTexture, bool useAdditiveColor, bool useAlphaThreshold) : base(vsc, psc, UnlitShader.PrepareShaderMacros(useVertexColor, useTexture, useAdditiveColor, useAlphaThreshold))
		{
			this.m_worldViewProjectionMatrixParameter = base.GetParameter("u_worldViewProjectionMatrix", true);
			this.m_textureParameter = base.GetParameter("u_texture", true);
			this.m_samplerStateParameter = base.GetParameter("u_samplerState", true);
			this.m_colorParameter = base.GetParameter("u_color", true);
			this.m_additiveColorParameter = base.GetParameter("u_additiveColor", true);
			this.m_alphaThresholdParameter = base.GetParameter("u_alphaThreshold", true);
			this.m_time = base.GetParameter("u_time", true);
			this.Transforms = new ShaderTransforms(1);
			this.Color = Vector4.One;
		}

		// Token: 0x06000B6A RID: 2922 RVA: 0x0003A15C File Offset: 0x0003835C
		public UnlitShader(bool useVertexColor, bool useTexture, bool useAdditiveColor, bool useAlphaThreshold) : base(new StreamReader(typeof(Shader).GetTypeInfo().Assembly.GetManifestResourceStream("Engine.Resources.Unlit.vsh")).ReadToEnd(), new StreamReader(typeof(Shader).GetTypeInfo().Assembly.GetManifestResourceStream("Engine.Resources.Unlit.psh")).ReadToEnd(), UnlitShader.PrepareShaderMacros(useVertexColor, useTexture, useAdditiveColor, useAlphaThreshold))
		{
			this.m_worldViewProjectionMatrixParameter = base.GetParameter("u_worldViewProjectionMatrix", true);
			this.m_textureParameter = base.GetParameter("u_texture", true);
			this.m_samplerStateParameter = base.GetParameter("u_samplerState", true);
			this.m_colorParameter = base.GetParameter("u_color", true);
			this.m_additiveColorParameter = base.GetParameter("u_additiveColor", true);
			this.m_alphaThresholdParameter = base.GetParameter("u_alphaThreshold", true);
			this.Transforms = new ShaderTransforms(1);
			this.Color = Vector4.One;
		}

		// Token: 0x06000B6B RID: 2923 RVA: 0x0003A24F File Offset: 0x0003844F
		public override void PrepareForDrawingOverride()
		{
			this.Transforms.UpdateMatrices(1, false, false, true);
			this.m_worldViewProjectionMatrixParameter.SetValue(this.Transforms.WorldViewProjection, 1);
		}

		// Token: 0x06000B6C RID: 2924 RVA: 0x0003A27C File Offset: 0x0003847C
		public static ShaderMacro[] PrepareShaderMacros(bool useVertexColor, bool useTexture, bool useAdditiveColor, bool useAlphaThreshold)
		{
			List<ShaderMacro> list = new List<ShaderMacro>();
			if (useVertexColor)
			{
				list.Add(new ShaderMacro("USE_VERTEXCOLOR"));
			}
			if (useTexture)
			{
				list.Add(new ShaderMacro("USE_TEXTURE"));
			}
			if (useAdditiveColor)
			{
				list.Add(new ShaderMacro("USE_ADDITIVECOLOR"));
			}
			if (useAlphaThreshold)
			{
				list.Add(new ShaderMacro("USE_ALPHATHRESHOLD"));
			}
			return list.ToArray();
		}

		// Token: 0x040004E5 RID: 1253
		public ShaderParameter m_worldViewProjectionMatrixParameter;

		// Token: 0x040004E6 RID: 1254
		public ShaderParameter m_textureParameter;

		// Token: 0x040004E7 RID: 1255
		public ShaderParameter m_samplerStateParameter;

		// Token: 0x040004E8 RID: 1256
		public ShaderParameter m_colorParameter;

		// Token: 0x040004E9 RID: 1257
		private ShaderParameter m_additiveColorParameter;

		// Token: 0x040004EA RID: 1258
		public ShaderParameter m_alphaThresholdParameter;

		// Token: 0x040004EB RID: 1259
		public ShaderParameter m_time;

		// Token: 0x040004EC RID: 1260
		public readonly ShaderTransforms Transforms;
	}
}
