using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Reflection;

namespace Engine.Graphics
{
	// Token: 0x02000125 RID: 293
	public class LitShader : Shader
	{
		// Token: 0x17000142 RID: 322
		// (set) Token: 0x06000B11 RID: 2833 RVA: 0x00038472 File Offset: 0x00036672
		public Texture2D Texture
		{
			set
			{
				this.m_textureParameter.SetValue(value);
			}
		}

		// Token: 0x17000143 RID: 323
		// (set) Token: 0x06000B12 RID: 2834 RVA: 0x00038482 File Offset: 0x00036682
		public SamplerState SamplerState
		{
			set
			{
				this.m_samplerStateParameter.SetValue(value);
			}
		}

		// Token: 0x17000144 RID: 324
		// (set) Token: 0x06000B13 RID: 2835 RVA: 0x00038492 File Offset: 0x00036692
		public Vector4 MaterialColor
		{
			set
			{
				this.m_materialColorParameter.SetValue(value);
			}
		}

		// Token: 0x17000145 RID: 325
		// (set) Token: 0x06000B14 RID: 2836 RVA: 0x000384A2 File Offset: 0x000366A2
		public Vector4 EmissionColor
		{
			set
			{
				this.m_emissionColorParameter.SetValue(value);
			}
		}

		// Token: 0x17000146 RID: 326
		// (set) Token: 0x06000B15 RID: 2837 RVA: 0x000384B2 File Offset: 0x000366B2
		public float AlphaThreshold
		{
			set
			{
				this.m_alphaThresholdParameter.SetValue(value);
			}
		}

		// Token: 0x17000147 RID: 327
		// (set) Token: 0x06000B16 RID: 2838 RVA: 0x000384C2 File Offset: 0x000366C2
		public Vector3 AmbientLightColor
		{
			set
			{
				this.m_ambientLightColorParameter.SetValue(value);
			}
		}

		// Token: 0x17000148 RID: 328
		// (set) Token: 0x06000B17 RID: 2839 RVA: 0x000384D2 File Offset: 0x000366D2
		public Vector3 DiffuseLightColor1
		{
			set
			{
				this.m_diffuseLightColor1Parameter.SetValue(value);
			}
		}

		// Token: 0x17000149 RID: 329
		// (set) Token: 0x06000B18 RID: 2840 RVA: 0x000384E2 File Offset: 0x000366E2
		public Vector3 DiffuseLightColor2
		{
			set
			{
				this.m_diffuseLightColor2Parameter.SetValue(value);
			}
		}

		// Token: 0x1700014A RID: 330
		// (set) Token: 0x06000B19 RID: 2841 RVA: 0x000384F2 File Offset: 0x000366F2
		public Vector3 DiffuseLightColor3
		{
			set
			{
				this.m_diffuseLightColor3Parameter.SetValue(value);
			}
		}

		// Token: 0x1700014B RID: 331
		// (set) Token: 0x06000B1A RID: 2842 RVA: 0x00038502 File Offset: 0x00036702
		public Vector3 LightDirection1
		{
			set
			{
				this.m_directionToLight1Parameter.SetValue(-value);
			}
		}

		// Token: 0x1700014C RID: 332
		// (set) Token: 0x06000B1B RID: 2843 RVA: 0x00038517 File Offset: 0x00036717
		public Vector3 LightDirection2
		{
			set
			{
				this.m_directionToLight2Parameter.SetValue(-value);
			}
		}

		// Token: 0x1700014D RID: 333
		// (set) Token: 0x06000B1C RID: 2844 RVA: 0x0003852C File Offset: 0x0003672C
		public Vector3 LightDirection3
		{
			set
			{
				this.m_directionToLight3Parameter.SetValue(-value);
			}
		}

		// Token: 0x1700014E RID: 334
		// (set) Token: 0x06000B1D RID: 2845 RVA: 0x00038541 File Offset: 0x00036741
		public float FogStart
		{
			set
			{
				this.m_fogStartParameter.SetValue(value);
			}
		}

		// Token: 0x1700014F RID: 335
		// (set) Token: 0x06000B1E RID: 2846 RVA: 0x00038551 File Offset: 0x00036751
		public float FogLength
		{
			set
			{
				this.m_fogLengthParameter.SetValue(value);
			}
		}

		// Token: 0x17000150 RID: 336
		// (set) Token: 0x06000B1F RID: 2847 RVA: 0x00038561 File Offset: 0x00036761
		public Vector3 FogColor
		{
			set
			{
				this.m_fogColorParameter.SetValue(value);
			}
		}

		// Token: 0x17000151 RID: 337
		// (set) Token: 0x06000B20 RID: 2848 RVA: 0x00038571 File Offset: 0x00036771
		public float Time
		{
			set
			{
				this.m_time.SetValue(value);
			}
		}

		// Token: 0x17000152 RID: 338
		// (get) Token: 0x06000B21 RID: 2849 RVA: 0x00038584 File Offset: 0x00036784
		// (set) Token: 0x06000B22 RID: 2850 RVA: 0x0003859C File Offset: 0x0003679C
		public int InstancesCount
		{
			get
			{
				return this.m_instancesCount;
			}
			set
			{
				bool flag = value < 0 || value > this.Transforms.MaxWorldMatrices;
				if (flag)
				{
					throw new InvalidOperationException("Invalid instances count.");
				}
				this.m_instancesCount = value;
			}
		}

		// Token: 0x06000B23 RID: 2851 RVA: 0x000385D8 File Offset: 0x000367D8
		public LitShader(string vsc, string psc, int lightsCount, bool useEmissionColor, bool useVertexColor, bool useTexture, bool useFog, bool useAlphaThreshold, int maxInstancesCount = 1) : base(vsc, psc, LitShader.PrepareShaderMacros(lightsCount, useEmissionColor, useVertexColor, useTexture, useFog, useAlphaThreshold, maxInstancesCount))
		{
			bool flag = lightsCount < 0 || lightsCount > 3;
			if (flag)
			{
				throw new ArgumentException("lightsCount");
			}
			bool flag2 = maxInstancesCount < 0 || maxInstancesCount > 32;
			if (flag2)
			{
				throw new ArgumentException("maxInstancesCount");
			}
			this.m_worldMatrixParameter = base.GetParameter("u_worldMatrix", true);
			this.m_worldViewMatrixParameter = base.GetParameter("u_worldViewMatrix", true);
			this.m_worldViewProjectionMatrixParameter = base.GetParameter("u_worldViewProjectionMatrix", true);
			this.m_textureParameter = base.GetParameter("u_texture", true);
			this.m_samplerStateParameter = base.GetParameter("u_samplerState", true);
			this.m_materialColorParameter = base.GetParameter("u_materialColor", true);
			this.m_emissionColorParameter = base.GetParameter("u_emissionColor", true);
			this.m_alphaThresholdParameter = base.GetParameter("u_alphaThreshold", true);
			this.m_ambientLightColorParameter = base.GetParameter("u_ambientLightColor", true);
			this.m_diffuseLightColor1Parameter = base.GetParameter("u_diffuseLightColor1", true);
			this.m_directionToLight1Parameter = base.GetParameter("u_directionToLight1", true);
			this.m_diffuseLightColor2Parameter = base.GetParameter("u_diffuseLightColor2", true);
			this.m_directionToLight2Parameter = base.GetParameter("u_directionToLight2", true);
			this.m_diffuseLightColor3Parameter = base.GetParameter("u_diffuseLightColor3", true);
			this.m_directionToLight3Parameter = base.GetParameter("u_directionToLight3", true);
			this.m_fogStartParameter = base.GetParameter("u_fogStart", true);
			this.m_fogLengthParameter = base.GetParameter("u_fogLength", true);
			this.m_fogColorParameter = base.GetParameter("u_fogColor", true);
			this.m_time = base.GetParameter("u_time", true);
			this.Transforms = new ShaderTransforms(maxInstancesCount);
			this.m_lightsCount = lightsCount;
			this.m_instancesCount = 1;
			this.m_useFog = useFog;
			this.MaterialColor = Vector4.One;
			if (useEmissionColor)
			{
				this.EmissionColor = Vector4.Zero;
			}
			bool flag3 = lightsCount >= 1;
			if (flag3)
			{
				this.AmbientLightColor = new Vector3(0.2f);
				this.DiffuseLightColor1 = new Vector3(0.8f);
				this.LightDirection1 = Vector3.Normalize(new Vector3(1f, -1f, 1f));
			}
			bool flag4 = lightsCount >= 2;
			if (flag4)
			{
				this.DiffuseLightColor2 = new Vector3(0.4f);
				this.LightDirection2 = Vector3.Normalize(new Vector3(-1f, -0.5f, -0.25f));
			}
			bool flag5 = lightsCount >= 3;
			if (flag5)
			{
				this.DiffuseLightColor3 = new Vector3(0.2f);
				this.LightDirection3 = Vector3.Normalize(new Vector3(0f, 1f, 0f));
			}
			if (useFog)
			{
				this.FogLength = 100f;
			}
		}

		// Token: 0x06000B24 RID: 2852 RVA: 0x000388B8 File Offset: 0x00036AB8
		public LitShader(int lightsCount, bool useEmissionColor, bool useVertexColor, bool useTexture, bool useFog, bool useAlphaThreshold, int maxInstancesCount = 1) : base(new StreamReader(typeof(Shader).GetTypeInfo().Assembly.GetManifestResourceStream("Engine.Resources.Lit.vsh")).ReadToEnd(), new StreamReader(typeof(Shader).GetTypeInfo().Assembly.GetManifestResourceStream("Engine.Resources.Lit.psh")).ReadToEnd(), LitShader.PrepareShaderMacros(lightsCount, useEmissionColor, useVertexColor, useTexture, useFog, useAlphaThreshold, maxInstancesCount))
		{
			bool flag = lightsCount < 0 || lightsCount > 3;
			if (flag)
			{
				throw new ArgumentException("lightsCount");
			}
			bool flag2 = maxInstancesCount < 0 || maxInstancesCount > 32;
			if (flag2)
			{
				throw new ArgumentException("maxInstancesCount");
			}
			this.m_worldMatrixParameter = base.GetParameter("u_worldMatrix", true);
			this.m_worldViewMatrixParameter = base.GetParameter("u_worldViewMatrix", true);
			this.m_worldViewProjectionMatrixParameter = base.GetParameter("u_worldViewProjectionMatrix", true);
			this.m_textureParameter = base.GetParameter("u_texture", true);
			this.m_samplerStateParameter = base.GetParameter("u_samplerState", true);
			this.m_materialColorParameter = base.GetParameter("u_materialColor", true);
			this.m_emissionColorParameter = base.GetParameter("u_emissionColor", true);
			this.m_alphaThresholdParameter = base.GetParameter("u_alphaThreshold", true);
			this.m_ambientLightColorParameter = base.GetParameter("u_ambientLightColor", true);
			this.m_diffuseLightColor1Parameter = base.GetParameter("u_diffuseLightColor1", true);
			this.m_directionToLight1Parameter = base.GetParameter("u_directionToLight1", true);
			this.m_diffuseLightColor2Parameter = base.GetParameter("u_diffuseLightColor2", true);
			this.m_directionToLight2Parameter = base.GetParameter("u_directionToLight2", true);
			this.m_diffuseLightColor3Parameter = base.GetParameter("u_diffuseLightColor3", true);
			this.m_directionToLight3Parameter = base.GetParameter("u_directionToLight3", true);
			this.m_fogStartParameter = base.GetParameter("u_fogStart", true);
			this.m_fogLengthParameter = base.GetParameter("u_fogLength", true);
			this.m_fogColorParameter = base.GetParameter("u_fogColor", true);
			this.Transforms = new ShaderTransforms(maxInstancesCount);
			this.m_lightsCount = lightsCount;
			this.m_instancesCount = 1;
			this.m_useFog = useFog;
			this.MaterialColor = Vector4.One;
			if (useEmissionColor)
			{
				this.EmissionColor = Vector4.Zero;
			}
			bool flag3 = lightsCount >= 1;
			if (flag3)
			{
				this.AmbientLightColor = new Vector3(0.2f);
				this.DiffuseLightColor1 = new Vector3(0.8f);
				this.LightDirection1 = Vector3.Normalize(new Vector3(1f, -1f, 1f));
			}
			bool flag4 = lightsCount >= 2;
			if (flag4)
			{
				this.DiffuseLightColor2 = new Vector3(0.4f);
				this.LightDirection2 = Vector3.Normalize(new Vector3(-1f, -0.5f, -0.25f));
			}
			bool flag5 = lightsCount >= 3;
			if (flag5)
			{
				this.DiffuseLightColor3 = new Vector3(0.2f);
				this.LightDirection3 = Vector3.Normalize(new Vector3(0f, 1f, 0f));
			}
			if (useFog)
			{
				this.FogLength = 100f;
			}
		}

		// Token: 0x06000B25 RID: 2853 RVA: 0x00038BD4 File Offset: 0x00036DD4
		public override void PrepareForDrawingOverride()
		{
			this.Transforms.UpdateMatrices(this.m_instancesCount, this.m_useFog, false, true);
			this.m_worldViewProjectionMatrixParameter.SetValue(this.Transforms.WorldViewProjection, this.InstancesCount);
			bool flag = this.m_lightsCount >= 1;
			if (flag)
			{
				this.m_worldMatrixParameter.SetValue(this.Transforms.World, this.InstancesCount);
			}
			bool useFog = this.m_useFog;
			if (useFog)
			{
				this.m_worldViewMatrixParameter.SetValue(this.Transforms.WorldView, this.InstancesCount);
			}
		}

		// Token: 0x06000B26 RID: 2854 RVA: 0x00038C74 File Offset: 0x00036E74
		public static ShaderMacro[] PrepareShaderMacros(int lightsCount, bool useEmissionColor, bool useVertexColor, bool useTexture, bool useFog, bool useAlphaThreshold, int maxInstancesCount)
		{
			List<ShaderMacro> list = new List<ShaderMacro>();
			bool flag = lightsCount > 0;
			if (flag)
			{
				list.Add(new ShaderMacro("USE_LIGHTING"));
			}
			bool flag2 = lightsCount == 1;
			if (flag2)
			{
				list.Add(new ShaderMacro("ONE_LIGHT"));
			}
			bool flag3 = lightsCount == 2;
			if (flag3)
			{
				list.Add(new ShaderMacro("TWO_LIGHTS"));
			}
			bool flag4 = lightsCount == 3;
			if (flag4)
			{
				list.Add(new ShaderMacro("THREE_LIGHTS"));
			}
			if (useEmissionColor)
			{
				list.Add(new ShaderMacro("USE_EMISSIONCOLOR"));
			}
			if (useVertexColor)
			{
				list.Add(new ShaderMacro("USE_VERTEXCOLOR"));
			}
			if (useTexture)
			{
				list.Add(new ShaderMacro("USE_TEXTURE"));
			}
			if (useFog)
			{
				list.Add(new ShaderMacro("USE_FOG"));
			}
			if (useAlphaThreshold)
			{
				list.Add(new ShaderMacro("USE_ALPHATHRESHOLD"));
			}
			bool flag5 = maxInstancesCount > 1;
			if (flag5)
			{
				list.Add(new ShaderMacro("USE_INSTANCING"));
			}
			list.Add(new ShaderMacro("MAX_INSTANCES_COUNT", maxInstancesCount.ToString(CultureInfo.InvariantCulture)));
			return list.ToArray();
		}

		// Token: 0x040004BB RID: 1211
		public ShaderParameter m_worldMatrixParameter;

		// Token: 0x040004BC RID: 1212
		public ShaderParameter m_worldViewMatrixParameter;

		// Token: 0x040004BD RID: 1213
		public ShaderParameter m_worldViewProjectionMatrixParameter;

		// Token: 0x040004BE RID: 1214
		public ShaderParameter m_textureParameter;

		// Token: 0x040004BF RID: 1215
		public ShaderParameter m_samplerStateParameter;

		// Token: 0x040004C0 RID: 1216
		public ShaderParameter m_materialColorParameter;

		// Token: 0x040004C1 RID: 1217
		public ShaderParameter m_emissionColorParameter;

		// Token: 0x040004C2 RID: 1218
		public ShaderParameter m_alphaThresholdParameter;

		// Token: 0x040004C3 RID: 1219
		public ShaderParameter m_ambientLightColorParameter;

		// Token: 0x040004C4 RID: 1220
		public ShaderParameter m_diffuseLightColor1Parameter;

		// Token: 0x040004C5 RID: 1221
		public ShaderParameter m_directionToLight1Parameter;

		// Token: 0x040004C6 RID: 1222
		public ShaderParameter m_diffuseLightColor2Parameter;

		// Token: 0x040004C7 RID: 1223
		public ShaderParameter m_directionToLight2Parameter;

		// Token: 0x040004C8 RID: 1224
		public ShaderParameter m_diffuseLightColor3Parameter;

		// Token: 0x040004C9 RID: 1225
		public ShaderParameter m_directionToLight3Parameter;

		// Token: 0x040004CA RID: 1226
		public ShaderParameter m_fogStartParameter;

		// Token: 0x040004CB RID: 1227
		public ShaderParameter m_fogLengthParameter;

		// Token: 0x040004CC RID: 1228
		public ShaderParameter m_fogColorParameter;

		// Token: 0x040004CD RID: 1229
		public ShaderParameter m_time;

		// Token: 0x040004CE RID: 1230
		public int m_instancesCount;

		// Token: 0x040004CF RID: 1231
		public int m_lightsCount;

		// Token: 0x040004D0 RID: 1232
		public bool m_useFog;

		// Token: 0x040004D1 RID: 1233
		public readonly ShaderTransforms Transforms;
	}
}
