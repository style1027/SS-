using System;
using System.Collections.Generic;

namespace Engine.Graphics
{
	// Token: 0x0200000C RID: 12
	public class SkyShader : Shader
	{
		// Token: 0x17000009 RID: 9
		// (set) Token: 0x060000B1 RID: 177 RVA: 0x000092C7 File Offset: 0x000074C7
		public Texture2D Texture
		{
			set
			{
				this.m_textureParameter.SetValue(value);
			}
		}

		// Token: 0x1700000A RID: 10
		// (set) Token: 0x060000B2 RID: 178 RVA: 0x000092D5 File Offset: 0x000074D5
		public SamplerState SamplerState
		{
			set
			{
				this.m_samplerStateParameter.SetValue(value);
			}
		}

		// Token: 0x1700000B RID: 11
		// (set) Token: 0x060000B3 RID: 179 RVA: 0x000092E3 File Offset: 0x000074E3
		public Vector4 Color
		{
			set
			{
				this.m_colorParameter.SetValue(value);
			}
		}

		// Token: 0x1700000C RID: 12
		// (set) Token: 0x060000B4 RID: 180 RVA: 0x000092F1 File Offset: 0x000074F1
		public float AlphaThreshold
		{
			set
			{
				this.m_alphaThresholdParameter.SetValue(value);
			}
		}

		// Token: 0x060000B5 RID: 181 RVA: 0x000092FF File Offset: 0x000074FF
		public SkyShader(string vsc, string psc, bool useVertexColor, bool useTexture, bool useAlphaThreshold) : base(vsc, psc, SkyShader.PrepareShaderMacros(useVertexColor, useTexture, useAlphaThreshold, null))
		{
			this.SetParameter();
			this.Transforms = new ShaderTransforms(1);
			this.Color = Vector4.One;
		}

		// Token: 0x060000B6 RID: 182 RVA: 0x00009331 File Offset: 0x00007531
		public SkyShader(string vsc, string psc, bool useVertexColor, bool useTexture, bool useAlphaThreshold, ShaderMacro[] shaderMacros = null) : base(vsc, psc, SkyShader.PrepareShaderMacros(useVertexColor, useTexture, useAlphaThreshold, shaderMacros))
		{
			this.SetParameter();
			this.Transforms = new ShaderTransforms(1);
			this.Color = Vector4.One;
		}

		// Token: 0x060000B7 RID: 183 RVA: 0x00009364 File Offset: 0x00007564
		public void SetParameter()
		{
			this.m_worldViewProjectionMatrixParameter = base.GetParameter("u_worldViewProjectionMatrix", true);
			this.m_textureParameter = base.GetParameter("u_texture", true);
			this.m_samplerStateParameter = base.GetParameter("u_samplerState", true);
			this.m_colorParameter = base.GetParameter("u_color", true);
			this.m_alphaThresholdParameter = base.GetParameter("u_alphaThreshold", true);
		}

		// Token: 0x060000B8 RID: 184 RVA: 0x000093CB File Offset: 0x000075CB
		public override void PrepareForDrawingOverride()
		{
			this.Transforms.UpdateMatrices(1, false, false, true);
			this.m_worldViewProjectionMatrixParameter.SetValue(this.Transforms.WorldViewProjection, 1);
		}

		// Token: 0x060000B9 RID: 185 RVA: 0x000093F4 File Offset: 0x000075F4
		public static ShaderMacro[] PrepareShaderMacros(bool useVertexColor, bool useTexture, bool useAlphaThreshold, ShaderMacro[] shaderMacros = null)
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
			if (useAlphaThreshold)
			{
				list.Add(new ShaderMacro("USE_ALPHATHRESHOLD"));
			}
			if (shaderMacros != null && shaderMacros.Length != 0)
			{
				foreach (ShaderMacro shaderMacro in shaderMacros)
				{
					list.Add(shaderMacro);
				}
			}
			return list.ToArray();
		}

		// Token: 0x04000072 RID: 114
		public ShaderParameter m_worldViewProjectionMatrixParameter;

		// Token: 0x04000073 RID: 115
		public ShaderParameter m_textureParameter;

		// Token: 0x04000074 RID: 116
		public ShaderParameter m_samplerStateParameter;

		// Token: 0x04000075 RID: 117
		public ShaderParameter m_colorParameter;

		// Token: 0x04000076 RID: 118
		public ShaderParameter m_alphaThresholdParameter;

		// Token: 0x04000077 RID: 119
		public readonly ShaderTransforms Transforms;
	}
}
