using System;
using System.Collections.Generic;
using System.Diagnostics;

namespace Engine.Graphics
{
	// Token: 0x02000136 RID: 310
	internal static class GLWrapper
	{
		// Token: 0x06000B99 RID: 2969 RVA: 0x0003B2E8 File Offset: 0x000394E8
		public static void Initialize()
		{
		}

		// Token: 0x06000B9A RID: 2970 RVA: 0x0003B2EC File Offset: 0x000394EC
		public static void InitializeCache()
		{
			GLWrapper.m_arrayBuffer = -1;
			GLWrapper.m_elementArrayBuffer = -1;
			GLWrapper.m_texture2D = -1;
			GLWrapper.m_activeTexturesByUnit = new int[]
			{
				-1,
				-1,
				-1,
				-1,
				-1,
				-1,
				-1,
				-1
			};
			GLWrapper.m_program = -1;
			GLWrapper.m_framebuffer = -1;
			GLWrapper.m_clearColor = null;
			GLWrapper.m_clearDepth = null;
			GLWrapper.m_clearStencil = null;
			GLWrapper.m_colorMask = null;
			GLWrapper.m_depthMask = null;
			GLWrapper.m_polygonOffsetFactor = 0f;
			GLWrapper.m_polygonOffsetUnits = 0f;
			GLWrapper.m_blendColor = new Vector4(float.MinValue);
			GLWrapper.m_vertexAttribArray = new bool?[16];
			GLWrapper.m_rasterizerState = null;
			GLWrapper.m_depthStencilState = null;
			GLWrapper.m_blendState = null;
			GLWrapper.m_textureSamplerStates = new Dictionary<int, SamplerState>();
			GLWrapper.m_lastShader = null;
			GLWrapper.m_lastVertexDeclaration = null;
			GLWrapper.m_lastVertexOffset = IntPtr.Zero;
			GLWrapper.m_lastArrayBuffer = -1;
			GLWrapper.m_viewport = null;
			GLWrapper.m_scissorRectangle = null;
		}

		// Token: 0x06000B9B RID: 2971 RVA: 0x0003B3E4 File Offset: 0x000395E4
		public static void ClearColor(Vector4 color)
		{
			bool flag = color != GLWrapper.m_clearColor;
			if (flag)
			{
				GLWrapper.m_clearColor = new Vector4?(color);
			}
		}

		// Token: 0x06000B9C RID: 2972 RVA: 0x0003B42C File Offset: 0x0003962C
		public static void ClearDepth(float depth)
		{
			float? clearDepth = GLWrapper.m_clearDepth;
			bool flag = !(depth == clearDepth.GetValueOrDefault() & clearDepth != null);
			if (flag)
			{
				GLWrapper.m_clearDepth = new float?(depth);
			}
		}

		// Token: 0x06000B9D RID: 2973 RVA: 0x0003B468 File Offset: 0x00039668
		public static void ClearStencil(int stencil)
		{
			int? clearStencil = GLWrapper.m_clearStencil;
			bool flag = !(stencil == clearStencil.GetValueOrDefault() & clearStencil != null);
			if (flag)
			{
				GLWrapper.m_clearStencil = new int?(stencil);
			}
		}

		// Token: 0x06000B9E RID: 2974 RVA: 0x0003B4A4 File Offset: 0x000396A4
		public static void ColorMask(int colorMask)
		{
			colorMask &= 15;
			int num = colorMask;
			int? colorMask2 = GLWrapper.m_colorMask;
			bool flag = !(num == colorMask2.GetValueOrDefault() & colorMask2 != null);
			if (flag)
			{
				GLWrapper.m_colorMask = new int?(colorMask);
			}
		}

		// Token: 0x06000B9F RID: 2975 RVA: 0x0003B4E4 File Offset: 0x000396E4
		public static bool DepthMask(bool depthMask)
		{
			bool? depthMask2 = GLWrapper.m_depthMask;
			bool flag = !(depthMask == depthMask2.GetValueOrDefault() & depthMask2 != null);
			bool result;
			if (flag)
			{
				GLWrapper.m_depthMask = new bool?(depthMask);
				result = true;
			}
			else
			{
				result = false;
			}
			return result;
		}

		// Token: 0x06000BA0 RID: 2976 RVA: 0x0003B528 File Offset: 0x00039728
		public static void PolygonOffset(float factor, float units)
		{
			bool flag = factor != GLWrapper.m_polygonOffsetFactor || units != GLWrapper.m_polygonOffsetUnits;
			if (flag)
			{
				GLWrapper.m_polygonOffsetFactor = factor;
				GLWrapper.m_polygonOffsetUnits = units;
			}
		}

		// Token: 0x06000BA1 RID: 2977 RVA: 0x0003B560 File Offset: 0x00039760
		public static void BlendColor(Vector4 blendColor)
		{
			bool flag = blendColor != GLWrapper.m_blendColor;
			if (flag)
			{
				GLWrapper.m_blendColor = blendColor;
			}
		}

		// Token: 0x06000BA2 RID: 2978 RVA: 0x0003B588 File Offset: 0x00039788
		public static void VertexAttribArray(int index, bool enable)
		{
			bool flag = enable && (GLWrapper.m_vertexAttribArray[index] == null || !GLWrapper.m_vertexAttribArray[index].Value);
			if (flag)
			{
				GLWrapper.m_vertexAttribArray[index] = new bool?(true);
			}
			else
			{
				bool flag2 = !enable && (GLWrapper.m_vertexAttribArray[index] == null || GLWrapper.m_vertexAttribArray[index].Value);
				if (flag2)
				{
					GLWrapper.m_vertexAttribArray[index] = new bool?(false);
				}
			}
		}

		// Token: 0x06000BA3 RID: 2979 RVA: 0x0003B620 File Offset: 0x00039820
		public static void BindFramebuffer(int framebuffer)
		{
			bool flag = framebuffer != GLWrapper.m_framebuffer;
			if (flag)
			{
				GLWrapper.m_framebuffer = framebuffer;
			}
		}

		// Token: 0x06000BA4 RID: 2980 RVA: 0x0003B648 File Offset: 0x00039848
		public static void UseProgram(int program)
		{
			bool flag = program != GLWrapper.m_program;
			if (flag)
			{
				GLWrapper.m_program = program;
			}
		}

		// Token: 0x06000BA5 RID: 2981 RVA: 0x0003B670 File Offset: 0x00039870
		public static void DeleteProgram(int program)
		{
			bool flag = GLWrapper.m_program == program;
			if (flag)
			{
				GLWrapper.m_program = -1;
			}
		}

		// Token: 0x06000BA6 RID: 2982 RVA: 0x0003B694 File Offset: 0x00039894
		public static void DeleteTexture(int texture)
		{
			bool flag = GLWrapper.m_texture2D == texture;
			if (flag)
			{
				GLWrapper.m_texture2D = -1;
			}
			for (int i = 0; i < GLWrapper.m_activeTexturesByUnit.Length; i++)
			{
				bool flag2 = GLWrapper.m_activeTexturesByUnit[i] == texture;
				if (flag2)
				{
					GLWrapper.m_activeTexturesByUnit[i] = -1;
				}
			}
			GLWrapper.m_textureSamplerStates.Remove(texture);
		}

		// Token: 0x06000BA7 RID: 2983 RVA: 0x0003B6F4 File Offset: 0x000398F4
		public static void DeleteFramebuffer(int framebuffer)
		{
			bool flag = GLWrapper.m_framebuffer == framebuffer;
			if (flag)
			{
				GLWrapper.m_framebuffer = -1;
			}
		}

		// Token: 0x06000BA8 RID: 2984 RVA: 0x0003B718 File Offset: 0x00039918
		public static void ApplyViewportScissor(Viewport viewport, Rectangle scissorRectangle, bool isScissorEnabled)
		{
			bool flag = GLWrapper.m_viewport == null || viewport.X != GLWrapper.m_viewport.Value.X || viewport.Y != GLWrapper.m_viewport.Value.Y || viewport.Width != GLWrapper.m_viewport.Value.Width || viewport.Height != GLWrapper.m_viewport.Value.Height;
			if (flag)
			{
				int num = (Display.RenderTarget == null) ? (Display.BackbufferSize.Y - viewport.Y - viewport.Height) : viewport.Y;
			}
			bool flag2 = GLWrapper.m_viewport == null || viewport.MinDepth != GLWrapper.m_viewport.Value.MinDepth || viewport.MaxDepth != GLWrapper.m_viewport.Value.MaxDepth;
			if (flag2)
			{
			}
			GLWrapper.m_viewport = new Viewport?(viewport);
			bool flag3 = !isScissorEnabled;
			if (!flag3)
			{
				bool flag4 = GLWrapper.m_scissorRectangle != null;
				if (flag4)
				{
					bool flag5 = !(scissorRectangle != GLWrapper.m_scissorRectangle);
					if (flag5)
					{
						return;
					}
				}
				bool flag6 = Display.RenderTarget == null;
				if (flag6)
				{
					scissorRectangle.Top = Display.BackbufferSize.Y - scissorRectangle.Top - scissorRectangle.Height;
				}
				GLWrapper.m_scissorRectangle = new Rectangle?(scissorRectangle);
			}
		}

		// Token: 0x06000BA9 RID: 2985 RVA: 0x0003B8A8 File Offset: 0x00039AA8
		public static void ApplyRasterizerState(RasterizerState state)
		{
			bool flag = state != GLWrapper.m_rasterizerState;
			if (flag)
			{
				GLWrapper.m_rasterizerState = state;
			}
		}

		// Token: 0x06000BAA RID: 2986 RVA: 0x0003B8D0 File Offset: 0x00039AD0
		public static void ApplyDepthStencilState(DepthStencilState state)
		{
			bool flag = state == GLWrapper.m_depthStencilState;
			if (!flag)
			{
				GLWrapper.m_depthStencilState = state;
				bool flag2 = state.DepthBufferTestEnable || state.DepthBufferWriteEnable;
				if (flag2)
				{
					GLWrapper.DepthMask(state.DepthBufferWriteEnable);
				}
			}
		}

		// Token: 0x06000BAB RID: 2987 RVA: 0x0003B91C File Offset: 0x00039B1C
		public static void ApplyBlendState(BlendState state)
		{
			bool flag = state == GLWrapper.m_blendState;
			if (!flag)
			{
				GLWrapper.m_blendState = state;
				bool flag2 = state.ColorBlendFunction == BlendFunction.Add && state.ColorSourceBlend == Blend.One && state.ColorDestinationBlend == Blend.Zero && state.AlphaBlendFunction == BlendFunction.Add && state.AlphaSourceBlend == Blend.One && state.AlphaDestinationBlend == Blend.Zero;
				if (!flag2)
				{
					GLWrapper.BlendColor(state.BlendFactor);
				}
			}
		}

		// Token: 0x06000BAC RID: 2988 RVA: 0x0003B988 File Offset: 0x00039B88
		public static void ApplyRenderTarget(RenderTarget2D renderTarget)
		{
			bool flag = renderTarget != null;
			if (flag)
			{
				GLWrapper.BindFramebuffer(renderTarget.m_frameBuffer);
			}
			else
			{
				GLWrapper.BindFramebuffer(GLWrapper.m_mainFramebuffer);
			}
		}

		// Token: 0x06000BAD RID: 2989 RVA: 0x0003B9BC File Offset: 0x00039BBC
		public static void ApplyShaderAndBuffers(Shader shader, VertexDeclaration vertexDeclaration, IntPtr vertexOffset, int arrayBuffer, int? elementArrayBuffer)
		{
			shader.PrepareForDrawing();
			bool flag = elementArrayBuffer != null;
			if (flag)
			{
			}
			GLWrapper.UseProgram(shader.m_program);
			bool flag2 = shader != GLWrapper.m_lastShader || vertexOffset != GLWrapper.m_lastVertexOffset || arrayBuffer != GLWrapper.m_lastArrayBuffer || vertexDeclaration.m_elements != GLWrapper.m_lastVertexDeclaration.m_elements;
			if (flag2)
			{
				Shader.VertexAttributeData[] vertexAttribData = shader.GetVertexAttribData(vertexDeclaration);
				for (int i = 0; i < vertexAttribData.Length; i++)
				{
					bool flag3 = vertexAttribData[i].Size != 0;
					if (flag3)
					{
						GLWrapper.VertexAttribArray(i, true);
					}
					else
					{
						GLWrapper.VertexAttribArray(i, false);
					}
				}
				GLWrapper.m_lastShader = shader;
				GLWrapper.m_lastVertexDeclaration = vertexDeclaration;
				GLWrapper.m_lastVertexOffset = vertexOffset;
				GLWrapper.m_lastArrayBuffer = arrayBuffer;
			}
			int num = 0;
			int num2 = 0;
			ShaderParameter shaderParameter;
			for (;;)
			{
				bool flag4 = num2 >= shader.m_parameters.Length;
				if (flag4)
				{
					break;
				}
				shaderParameter = shader.m_parameters[num2];
				bool isChanged = shaderParameter.IsChanged;
				if (isChanged)
				{
					switch (shaderParameter.Type)
					{
					case ShaderParameterType.Float:
						shaderParameter.IsChanged = false;
						goto IL_16E;
					case ShaderParameterType.Vector2:
						shaderParameter.IsChanged = false;
						goto IL_16E;
					case ShaderParameterType.Vector3:
						shaderParameter.IsChanged = false;
						goto IL_16E;
					case ShaderParameterType.Vector4:
						shaderParameter.IsChanged = false;
						goto IL_16E;
					case ShaderParameterType.Matrix:
						shaderParameter.IsChanged = false;
						goto IL_16E;
					case ShaderParameterType.Texture2D:
					case ShaderParameterType.Sampler2D:
						goto IL_16E;
					}
					goto Block_9;
					IL_16E:;
				}
				bool flag5 = shaderParameter.Type == ShaderParameterType.Texture2D;
				if (flag5)
				{
					bool flag6 = num >= 8;
					if (flag6)
					{
						goto Block_11;
					}
					bool isChanged2 = shaderParameter.IsChanged;
					if (isChanged2)
					{
					}
					ShaderParameter obj = shader.m_parameters[num2 + 1];
					Texture2D texture2D = (Texture2D)shaderParameter.Resource;
					SamplerState samplerState = (SamplerState)obj.Resource;
					bool flag7 = texture2D != null;
					if (flag7)
					{
						bool flag8 = samplerState == null;
						if (flag8)
						{
							goto Block_13;
						}
						bool flag9 = GLWrapper.m_activeTexturesByUnit[num] != texture2D.m_texture;
						if (flag9)
						{
						}
						SamplerState value;
						bool flag10 = !GLWrapper.m_textureSamplerStates.TryGetValue(texture2D.m_texture, out value) || value != samplerState;
						if (flag10)
						{
							GLWrapper.m_textureSamplerStates[texture2D.m_texture] = samplerState;
						}
					}
					else
					{
						bool flag11 = GLWrapper.m_activeTexturesByUnit[num] != 0;
						if (flag11)
						{
						}
					}
					num++;
					shaderParameter.IsChanged = false;
				}
				num2++;
			}
			return;
			Block_9:
			throw new InvalidOperationException("Unsupported shader parameter type.");
			Block_11:
			throw new InvalidOperationException("Too many simultaneous textures.");
			Block_13:
			throw new InvalidOperationException("Associated SamplerState is not set for texture \"" + shaderParameter.Name + "\".");
		}

		// Token: 0x06000BAE RID: 2990 RVA: 0x0003BC58 File Offset: 0x00039E58
		public static void Clear(RenderTarget2D renderTarget, Vector4? color, float? depth, int? stencil)
		{
			bool flag = color != null;
			if (flag)
			{
				GLWrapper.ClearColor(color.Value);
				GLWrapper.ColorMask(15);
			}
			bool flag2 = depth != null;
			if (flag2)
			{
				GLWrapper.ClearDepth(depth.Value);
				bool flag3 = GLWrapper.DepthMask(true);
				if (flag3)
				{
					GLWrapper.m_depthStencilState = null;
				}
			}
			bool flag4 = stencil != null;
			if (flag4)
			{
				GLWrapper.ClearStencil(stencil.Value);
			}
		}

		// Token: 0x06000BAF RID: 2991 RVA: 0x0003BCD0 File Offset: 0x00039ED0
		public static void HandleContextLost()
		{
			try
			{
				Log.Information("Device lost");
				Display.HandleDeviceLost();
				GC.Collect();
				GLWrapper.InitializeCache();
				Display.Resize();
				Display.HandleDeviceReset();
				Log.Information("Device reset");
			}
			catch (Exception ex)
			{
				Log.Error("Failed to recreate graphics resources. Reason: {0}", new object[]
				{
					ex.Message
				});
			}
		}

		// Token: 0x06000BB0 RID: 2992 RVA: 0x0003BD48 File Offset: 0x00039F48
		[Conditional("DEBUG")]
		public static void CheckGLError()
		{
		}

		// Token: 0x04000527 RID: 1319
		internal static int m_mainFramebuffer;

		// Token: 0x04000528 RID: 1320
		internal static int m_mainColorbuffer;

		// Token: 0x04000529 RID: 1321
		private static int m_arrayBuffer;

		// Token: 0x0400052A RID: 1322
		private static int m_elementArrayBuffer;

		// Token: 0x0400052B RID: 1323
		private static int m_texture2D;

		// Token: 0x0400052C RID: 1324
		private static int[] m_activeTexturesByUnit;

		// Token: 0x0400052D RID: 1325
		private static int m_program;

		// Token: 0x0400052E RID: 1326
		private static int m_framebuffer;

		// Token: 0x0400052F RID: 1327
		private static Vector4? m_clearColor;

		// Token: 0x04000530 RID: 1328
		private static float? m_clearDepth;

		// Token: 0x04000531 RID: 1329
		private static int? m_clearStencil;

		// Token: 0x04000532 RID: 1330
		private static int? m_colorMask;

		// Token: 0x04000533 RID: 1331
		private static bool? m_depthMask;

		// Token: 0x04000534 RID: 1332
		private static float m_polygonOffsetFactor;

		// Token: 0x04000535 RID: 1333
		private static float m_polygonOffsetUnits;

		// Token: 0x04000536 RID: 1334
		private static Vector4 m_blendColor;

		// Token: 0x04000537 RID: 1335
		private static bool?[] m_vertexAttribArray;

		// Token: 0x04000538 RID: 1336
		private static RasterizerState m_rasterizerState;

		// Token: 0x04000539 RID: 1337
		private static DepthStencilState m_depthStencilState;

		// Token: 0x0400053A RID: 1338
		private static BlendState m_blendState;

		// Token: 0x0400053B RID: 1339
		private static Dictionary<int, SamplerState> m_textureSamplerStates;

		// Token: 0x0400053C RID: 1340
		private static Shader m_lastShader;

		// Token: 0x0400053D RID: 1341
		private static VertexDeclaration m_lastVertexDeclaration;

		// Token: 0x0400053E RID: 1342
		private static IntPtr m_lastVertexOffset;

		// Token: 0x0400053F RID: 1343
		private static int m_lastArrayBuffer;

		// Token: 0x04000540 RID: 1344
		private static Viewport? m_viewport;

		// Token: 0x04000541 RID: 1345
		private static Rectangle? m_scissorRectangle;

		// Token: 0x04000542 RID: 1346
		private static bool GL_EXT_texture_filter_anisotropic;

		// Token: 0x04000543 RID: 1347
		private static bool GL_OES_packed_depth_stencil;
	}
}
