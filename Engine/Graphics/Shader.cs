using System;
using System.Collections.Generic;
using System.Xml.Linq;

namespace Engine.Graphics
{
	// Token: 0x02000140 RID: 320
	public class Shader : GraphicsResource
	{
		// Token: 0x17000185 RID: 389
		// (get) Token: 0x06000BF7 RID: 3063 RVA: 0x0003C8D8 File Offset: 0x0003AAD8
		// (set) Token: 0x06000BF8 RID: 3064 RVA: 0x0003C8EF File Offset: 0x0003AAEF
		public string DebugName
		{
			get
			{
				return string.Empty;
			}
			set
			{
			}
		}

		// Token: 0x17000186 RID: 390
		// (get) Token: 0x06000BF9 RID: 3065 RVA: 0x0003C8F2 File Offset: 0x0003AAF2
		// (set) Token: 0x06000BFA RID: 3066 RVA: 0x0003C8FA File Offset: 0x0003AAFA
		public object Tag { get; set; }

		// Token: 0x17000187 RID: 391
		// (get) Token: 0x06000BFB RID: 3067 RVA: 0x0003C903 File Offset: 0x0003AB03
		public ReadOnlyList<ShaderParameter> Parameters
		{
			get
			{
				return new ReadOnlyList<ShaderParameter>(this.m_parameters);
			}
		}

		// Token: 0x06000BFC RID: 3068 RVA: 0x0003C910 File Offset: 0x0003AB10
		public void Construct(string vertexShaderCode, string pixelShaderCode, params ShaderMacro[] shaderMacros)
		{
			try
			{
				this.InitializeShader(vertexShaderCode, pixelShaderCode, shaderMacros);
				this.CompileShaders();
			}
			catch
			{
				this.Dispose();
				throw;
			}
		}

		// Token: 0x06000BFD RID: 3069 RVA: 0x0003C950 File Offset: 0x0003AB50
		public Shader(string vertexShaderCode, string pixelShaderCode, params ShaderMacro[] shaderMacros)
		{
			this.Construct(vertexShaderCode, pixelShaderCode, shaderMacros);
		}

		// Token: 0x06000BFE RID: 3070 RVA: 0x0003C97A File Offset: 0x0003AB7A
		public override void Dispose()
		{
			base.Dispose();
			this.DeleteShaders();
		}

		// Token: 0x06000BFF RID: 3071 RVA: 0x0003C98B File Offset: 0x0003AB8B
		internal void PrepareForDrawing()
		{
			this.m_glymulParameter.SetValue((Display.RenderTarget != null) ? -1f : 1f);
			this.PrepareForDrawingOverride();
		}

		// Token: 0x06000C00 RID: 3072 RVA: 0x0003C9B4 File Offset: 0x0003ABB4
		internal Shader.VertexAttributeData[] GetVertexAttribData(VertexDeclaration vertexDeclaration)
		{
			Shader.VertexAttributeData[] value;
			bool flag = !this.m_vertexAttributeDataByDeclaration.TryGetValue(vertexDeclaration, out value);
			if (flag)
			{
				value = new Shader.VertexAttributeData[8];
				foreach (Shader.ShaderAttributeData shaderAttributeDatum in this.m_shaderAttributeData)
				{
					VertexElement vertexElement = null;
					for (int i = 0; i < vertexDeclaration.m_elements.Length; i++)
					{
						bool flag2 = vertexDeclaration.m_elements[i].Semantic == shaderAttributeDatum.Semantic;
						if (flag2)
						{
							vertexElement = vertexDeclaration.m_elements[i];
							break;
						}
					}
					bool flag3 = !(vertexElement != null);
					if (flag3)
					{
						throw new InvalidOperationException("VertexElement not found for shader attribute \"" + shaderAttributeDatum.Semantic + "\".");
					}
					value[shaderAttributeDatum.Location] = new Shader.VertexAttributeData
					{
						Size = vertexElement.Format.GetElementsCount(),
						Offset = vertexElement.Offset
					};
				}
				this.m_vertexAttributeDataByDeclaration.Add(vertexDeclaration, value);
			}
			return value;
		}

		// Token: 0x06000C01 RID: 3073 RVA: 0x0003CAF4 File Offset: 0x0003ACF4
		private static void ParseShaderMetadata(string shaderCode, Dictionary<string, string> semanticsByAttribute, Dictionary<string, string> samplersByTexture)
		{
			string[] array = shaderCode.Split(new char[]
			{
				'\n'
			});
			for (int i = 0; i < array.Length; i++)
			{
				try
				{
					string text = array[i];
					text = text.Trim();
					bool flag = text.StartsWith("//");
					if (flag)
					{
						text = text.Substring(2).TrimStart(Array.Empty<char>());
						bool flag2 = text.StartsWith("<") && text.EndsWith("/>");
						if (flag2)
						{
							XElement xElement = XElement.Parse(text);
							bool flag3 = xElement.Name == "Semantic";
							if (flag3)
							{
								bool flag4 = xElement.Attribute("Attribute") == null;
								if (flag4)
								{
									throw new InvalidOperationException("Missing \"Attribute\" attribute in shader metadata.");
								}
								bool flag5 = xElement.Attribute("Name") == null;
								if (flag5)
								{
									throw new InvalidOperationException("Missing \"Name\" attribute in shader metadata.");
								}
								semanticsByAttribute.Add(xElement.Attribute("Attribute").Value, xElement.Attribute("Name").Value);
							}
							else
							{
								bool flag6 = !(xElement.Name == "Sampler");
								if (flag6)
								{
									throw new InvalidOperationException("Unrecognized shader metadata node.");
								}
								bool flag7 = xElement.Attribute("Texture") == null;
								if (flag7)
								{
									throw new InvalidOperationException("Missing \"Texture\" attribute in shader metadata.");
								}
								bool flag8 = xElement.Attribute("Name") == null;
								if (flag8)
								{
									throw new InvalidOperationException("Missing \"Name\" attribute in shader metadata.");
								}
								samplersByTexture.Add(xElement.Attribute("Texture").Value, xElement.Attribute("Name").Value);
							}
						}
					}
				}
				catch (Exception ex)
				{
					throw new InvalidOperationException(string.Format("Error in shader metadata, line {0}. {1}", i + 1, ex.Message));
				}
			}
		}

		// Token: 0x06000C02 RID: 3074 RVA: 0x0003CD24 File Offset: 0x0003AF24
		private string PrependShaderMacros(string shaderCode, ShaderMacro[] shaderMacros, bool isVertexShader)
		{
			string str = "";
			bool flag = !shaderCode.StartsWith("#version ");
			if (flag)
			{
				str = str + "#version 110" + Environment.NewLine;
			}
			else
			{
				string versioncode = shaderCode.Split(new char[]
				{
					'\n'
				})[0];
				string versionnum = versioncode.Split(new char[]
				{
					' '
				})[1];
				str = str + "#version " + versionnum + Environment.NewLine;
				shaderCode = "//" + shaderCode;
			}
			str = str + "#define GLSL" + Environment.NewLine;
			if (isVertexShader)
			{
				str = ((!Display.UseReducedZRange) ? (str + "#define OPENGL_POSITION_FIX gl_Position.y *= u_glymul; gl_Position.z = 2.0 * gl_Position.z - gl_Position.w;" + Environment.NewLine) : (str + "#define OPENGL_POSITION_FIX gl_Position.y *= u_glymul;" + Environment.NewLine));
				str = str + "uniform float u_glymul;" + Environment.NewLine;
			}
			foreach (ShaderMacro shaderMacro in shaderMacros)
			{
				str = string.Concat(new string[]
				{
					str,
					"#define ",
					shaderMacro.Name,
					" ",
					shaderMacro.Value,
					Environment.NewLine
				});
			}
			str = str + "#line 1" + Environment.NewLine;
			return str + shaderCode;
		}

		// Token: 0x06000C03 RID: 3075 RVA: 0x0003CE75 File Offset: 0x0003B075
		public override void HandleDeviceLost()
		{
			this.DeleteShaders();
		}

		// Token: 0x06000C04 RID: 3076 RVA: 0x0003CE7F File Offset: 0x0003B07F
		public override void HandleDeviceReset()
		{
			this.CompileShaders();
		}

		// Token: 0x06000C05 RID: 3077 RVA: 0x0003CE89 File Offset: 0x0003B089
		internal void CompileShaders()
		{
		}

		// Token: 0x06000C06 RID: 3078 RVA: 0x0003CE8C File Offset: 0x0003B08C
		internal void DeleteShaders()
		{
			bool flag = this.m_program != 0;
			if (flag)
			{
				bool flag2 = this.m_vertexShader != 0;
				if (flag2)
				{
				}
				bool flag3 = this.m_pixelShader != 0;
				if (flag3)
				{
				}
				GLWrapper.DeleteProgram(this.m_program);
				this.m_program = 0;
			}
			bool flag4 = this.m_vertexShader != 0;
			if (flag4)
			{
				this.m_vertexShader = 0;
			}
			bool flag5 = this.m_pixelShader != 0;
			if (flag5)
			{
				this.m_pixelShader = 0;
			}
		}

		// Token: 0x06000C07 RID: 3079 RVA: 0x0003CF08 File Offset: 0x0003B108
		public ShaderParameter GetParameter(string name, bool allowNull = false)
		{
			return new ShaderParameter();
		}

		// Token: 0x06000C08 RID: 3080 RVA: 0x0003CF20 File Offset: 0x0003B120
		public override int GetGpuMemoryUsage()
		{
			return 16384;
		}

		// Token: 0x06000C09 RID: 3081 RVA: 0x0003CF37 File Offset: 0x0003B137
		public virtual void PrepareForDrawingOverride()
		{
		}

		// Token: 0x06000C0A RID: 3082 RVA: 0x0003CF3C File Offset: 0x0003B13C
		private void InitializeShader(string vertexShaderCode, string pixelShaderCode, ShaderMacro[] shaderMacros)
		{
			bool flag = vertexShaderCode == null;
			if (flag)
			{
				throw new ArgumentNullException("vertexShaderCode");
			}
			bool flag2 = pixelShaderCode == null;
			if (flag2)
			{
				throw new ArgumentNullException("pixelShaderCode");
			}
			bool flag3 = shaderMacros == null;
			if (flag3)
			{
				throw new ArgumentNullException("shaderMacros");
			}
			this.m_vertexShaderCode = vertexShaderCode;
			this.m_pixelShaderCode = pixelShaderCode;
			this.m_shaderMacros = (ShaderMacro[])shaderMacros.Clone();
		}

		// Token: 0x0400056B RID: 1387
		internal int m_program;

		// Token: 0x0400056C RID: 1388
		internal int m_vertexShader;

		// Token: 0x0400056D RID: 1389
		internal int m_pixelShader;

		// Token: 0x0400056E RID: 1390
		internal Dictionary<VertexDeclaration, Shader.VertexAttributeData[]> m_vertexAttributeDataByDeclaration = new Dictionary<VertexDeclaration, Shader.VertexAttributeData[]>();

		// Token: 0x0400056F RID: 1391
		internal List<Shader.ShaderAttributeData> m_shaderAttributeData = new List<Shader.ShaderAttributeData>();

		// Token: 0x04000570 RID: 1392
		private ShaderParameter m_glymulParameter;

		// Token: 0x04000571 RID: 1393
		private Dictionary<string, ShaderParameter> m_parametersByName;

		// Token: 0x04000572 RID: 1394
		internal ShaderParameter[] m_parameters;

		// Token: 0x04000573 RID: 1395
		private string m_vertexShaderCode;

		// Token: 0x04000574 RID: 1396
		private string m_pixelShaderCode;

		// Token: 0x04000575 RID: 1397
		private ShaderMacro[] m_shaderMacros;

		// Token: 0x020001B6 RID: 438
		internal struct ShaderAttributeData
		{
			// Token: 0x0400076D RID: 1901
			public string Semantic;

			// Token: 0x0400076E RID: 1902
			public int Location;
		}

		// Token: 0x020001B7 RID: 439
		internal struct VertexAttributeData
		{
			// Token: 0x0400076F RID: 1903
			public int Size;

			// Token: 0x04000770 RID: 1904
			public bool Normalize;

			// Token: 0x04000771 RID: 1905
			public int Offset;
		}
	}
}
