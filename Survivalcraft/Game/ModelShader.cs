using System;
using System.Collections.Generic;
using System.Globalization;
using Engine;
using Engine.Graphics;

namespace Game
{
	// Token: 0x02000305 RID: 773
	public class ModelShader : Shader
	{
		// Token: 0x17000347 RID: 839
		// (set) Token: 0x060019FF RID: 6655 RVA: 0x000F1202 File Offset: 0x000EF402
		public Texture2D Texture
		{
			set
			{
				this.m_textureParameter.SetValue(value);
			}
		}

		// Token: 0x17000348 RID: 840
		// (set) Token: 0x06001A00 RID: 6656 RVA: 0x000F1210 File Offset: 0x000EF410
		public SamplerState SamplerState
		{
			set
			{
				this.m_samplerStateParameter.SetValue(value);
			}
		}

		// Token: 0x17000349 RID: 841
		// (set) Token: 0x06001A01 RID: 6657 RVA: 0x000F121E File Offset: 0x000EF41E
		public Vector4 MaterialColor
		{
			set
			{
				this.m_materialColorParameter.SetValue(value);
			}
		}

		// Token: 0x1700034A RID: 842
		// (set) Token: 0x06001A02 RID: 6658 RVA: 0x000F122C File Offset: 0x000EF42C
		public Vector4 EmissionColor
		{
			set
			{
				this.m_emissionColorParameter.SetValue(value);
			}
		}

		// Token: 0x1700034B RID: 843
		// (set) Token: 0x06001A03 RID: 6659 RVA: 0x000F123A File Offset: 0x000EF43A
		public float AlphaThreshold
		{
			set
			{
				this.m_alphaThresholdParameter.SetValue(value);
			}
		}

		// Token: 0x1700034C RID: 844
		// (set) Token: 0x06001A04 RID: 6660 RVA: 0x000F1248 File Offset: 0x000EF448
		public Vector3 AmbientLightColor
		{
			set
			{
				this.m_ambientLightColorParameter.SetValue(value);
			}
		}

		// Token: 0x1700034D RID: 845
		// (set) Token: 0x06001A05 RID: 6661 RVA: 0x000F1256 File Offset: 0x000EF456
		public Vector3 DiffuseLightColor1
		{
			set
			{
				this.m_diffuseLightColor1Parameter.SetValue(value);
			}
		}

		// Token: 0x1700034E RID: 846
		// (set) Token: 0x06001A06 RID: 6662 RVA: 0x000F1264 File Offset: 0x000EF464
		public Vector3 DiffuseLightColor2
		{
			set
			{
				this.m_diffuseLightColor2Parameter.SetValue(value);
			}
		}

		// Token: 0x1700034F RID: 847
		// (set) Token: 0x06001A07 RID: 6663 RVA: 0x000F1272 File Offset: 0x000EF472
		public Vector3 LightDirection1
		{
			set
			{
				this.m_directionToLight1Parameter.SetValue(-value);
			}
		}

		// Token: 0x17000350 RID: 848
		// (set) Token: 0x06001A08 RID: 6664 RVA: 0x000F1285 File Offset: 0x000EF485
		public Vector3 LightDirection2
		{
			set
			{
				this.m_directionToLight2Parameter.SetValue(-value);
			}
		}

		// Token: 0x17000351 RID: 849
		// (set) Token: 0x06001A09 RID: 6665 RVA: 0x000F1298 File Offset: 0x000EF498
		public Vector3 FogColor
		{
			set
			{
				this.m_fogColorParameter.SetValue(value);
			}
		}

		// Token: 0x17000352 RID: 850
		// (set) Token: 0x06001A0A RID: 6666 RVA: 0x000F12A6 File Offset: 0x000EF4A6
		public Vector3 FogBottomTopDensity
		{
			set
			{
				this.m_fogBottomTopDensityParameter.SetValue(value);
			}
		}

		// Token: 0x17000353 RID: 851
		// (set) Token: 0x06001A0B RID: 6667 RVA: 0x000F12B4 File Offset: 0x000EF4B4
		public Vector2 HazeStartDensity
		{
			set
			{
				this.m_hazeStartDensityParameter.SetValue(value);
			}
		}

		// Token: 0x17000354 RID: 852
		// (set) Token: 0x06001A0C RID: 6668 RVA: 0x000F12C2 File Offset: 0x000EF4C2
		public Vector2 FogStartInvLength
		{
			set
			{
				this.m_fogStartInvLengthParameter.SetValue(value);
			}
		}

		// Token: 0x17000355 RID: 853
		// (set) Token: 0x06001A0D RID: 6669 RVA: 0x000F12D0 File Offset: 0x000EF4D0
		public float FogYMultiplier
		{
			set
			{
				this.m_fogYMultiplierParameter.SetValue(value);
			}
		}

		// Token: 0x17000356 RID: 854
		// (set) Token: 0x06001A0E RID: 6670 RVA: 0x000F12DE File Offset: 0x000EF4DE
		public Vector3 WorldUp
		{
			set
			{
				this.m_worldUpParameter.SetValue(value);
			}
		}

		// Token: 0x17000357 RID: 855
		// (get) Token: 0x06001A0F RID: 6671 RVA: 0x000F12EC File Offset: 0x000EF4EC
		// (set) Token: 0x06001A10 RID: 6672 RVA: 0x000F12F4 File Offset: 0x000EF4F4
		public int InstancesCount
		{
			get
			{
				return this.m_instancesCount;
			}
			set
			{
				if (value < 0 || value > this.Transforms.MaxWorldMatrices)
				{
					throw new InvalidOperationException("Invalid instances count.");
				}
				this.m_instancesCount = value;
			}
		}

		// Token: 0x06001A11 RID: 6673 RVA: 0x000F131A File Offset: 0x000EF51A
		public ModelShader(string vsc, string psc, bool useAlphaThreshold, int maxInstancesCount = 1) : base(vsc, psc, ModelShader.PrepareShaderMacros(useAlphaThreshold, maxInstancesCount, null))
		{
			this.SetParameter();
			this.Transforms = new ShaderTransforms(maxInstancesCount);
		}

		// Token: 0x06001A12 RID: 6674 RVA: 0x000F1340 File Offset: 0x000EF540
		public ModelShader(string vsc, string psc, bool useAlphaThreshold, int maxInstancesCount = 1, ShaderMacro[] shaderMacros = null) : base(vsc, psc, ModelShader.PrepareShaderMacros(useAlphaThreshold, maxInstancesCount, shaderMacros))
		{
			this.SetParameter();
			this.Transforms = new ShaderTransforms(maxInstancesCount);
		}

		// Token: 0x06001A13 RID: 6675 RVA: 0x000F1368 File Offset: 0x000EF568
		public void SetParameter()
		{
			this.m_worldMatrixParameter = base.GetParameter("u_worldMatrix", false);
			this.m_worldViewProjectionMatrixParameter = base.GetParameter("u_worldViewProjectionMatrix", false);
			this.m_textureParameter = base.GetParameter("u_texture", false);
			this.m_samplerStateParameter = base.GetParameter("u_samplerState", false);
			this.m_materialColorParameter = base.GetParameter("u_materialColor", false);
			this.m_emissionColorParameter = base.GetParameter("u_emissionColor", false);
			this.m_alphaThresholdParameter = base.GetParameter("u_alphaThreshold", true);
			this.m_ambientLightColorParameter = base.GetParameter("u_ambientLightColor", false);
			this.m_diffuseLightColor1Parameter = base.GetParameter("u_diffuseLightColor1", false);
			this.m_directionToLight1Parameter = base.GetParameter("u_directionToLight1", false);
			this.m_diffuseLightColor2Parameter = base.GetParameter("u_diffuseLightColor2", false);
			this.m_directionToLight2Parameter = base.GetParameter("u_directionToLight2", false);
			this.m_fogColorParameter = base.GetParameter("u_fogColor", false);
			this.m_fogBottomTopDensityParameter = base.GetParameter("u_fogBottomTopDensity", false);
			this.m_hazeStartDensityParameter = base.GetParameter("u_hazeStartDensity", false);
			this.m_fogYMultiplierParameter = base.GetParameter("u_fogYMultiplier", false);
			this.m_worldUpParameter = base.GetParameter("u_worldUp", false);
		}

		// Token: 0x06001A14 RID: 6676 RVA: 0x000F14A8 File Offset: 0x000EF6A8
		public override void PrepareForDrawingOverride()
		{
			this.Transforms.UpdateMatrices(this.m_instancesCount, false, false, true);
			this.m_worldViewProjectionMatrixParameter.SetValue(this.Transforms.WorldViewProjection, this.InstancesCount);
			this.m_worldMatrixParameter.SetValue(this.Transforms.World, this.InstancesCount);
		}

		// Token: 0x06001A15 RID: 6677 RVA: 0x000F1504 File Offset: 0x000EF704
		public static ShaderMacro[] PrepareShaderMacros(bool useAlphaThreshold, int maxInstancesCount, ShaderMacro[] shaderMacros = null)
		{
			List<ShaderMacro> list = new List<ShaderMacro>();
			if (useAlphaThreshold)
			{
				list.Add(new ShaderMacro("ALPHATESTED"));
			}
			list.Add(new ShaderMacro("MAX_INSTANCES_COUNT", maxInstancesCount.ToString(CultureInfo.InvariantCulture)));
			if (shaderMacros != null && shaderMacros.Length != 0)
			{
				foreach (ShaderMacro shaderMacro in shaderMacros)
				{
					list.Add(shaderMacro);
				}
			}
			return list.ToArray();
		}

		// Token: 0x0400119F RID: 4511
		public ShaderParameter m_worldMatrixParameter;

		// Token: 0x040011A0 RID: 4512
		public ShaderParameter m_worldViewProjectionMatrixParameter;

		// Token: 0x040011A1 RID: 4513
		public ShaderParameter m_textureParameter;

		// Token: 0x040011A2 RID: 4514
		public ShaderParameter m_samplerStateParameter;

		// Token: 0x040011A3 RID: 4515
		public ShaderParameter m_materialColorParameter;

		// Token: 0x040011A4 RID: 4516
		public ShaderParameter m_emissionColorParameter;

		// Token: 0x040011A5 RID: 4517
		public ShaderParameter m_alphaThresholdParameter;

		// Token: 0x040011A6 RID: 4518
		public ShaderParameter m_ambientLightColorParameter;

		// Token: 0x040011A7 RID: 4519
		public ShaderParameter m_diffuseLightColor1Parameter;

		// Token: 0x040011A8 RID: 4520
		public ShaderParameter m_directionToLight1Parameter;

		// Token: 0x040011A9 RID: 4521
		public ShaderParameter m_diffuseLightColor2Parameter;

		// Token: 0x040011AA RID: 4522
		public ShaderParameter m_directionToLight2Parameter;

		// Token: 0x040011AB RID: 4523
		public ShaderParameter m_fogColorParameter;

		// Token: 0x040011AC RID: 4524
		private ShaderParameter m_fogBottomTopDensityParameter;

		// Token: 0x040011AD RID: 4525
		private ShaderParameter m_hazeStartDensityParameter;

		// Token: 0x040011AE RID: 4526
		public ShaderParameter m_fogStartInvLengthParameter;

		// Token: 0x040011AF RID: 4527
		public ShaderParameter m_fogYMultiplierParameter;

		// Token: 0x040011B0 RID: 4528
		public ShaderParameter m_worldUpParameter;

		// Token: 0x040011B1 RID: 4529
		public int m_instancesCount;

		// Token: 0x040011B2 RID: 4530
		public ShaderTransforms Transforms;
	}
}
