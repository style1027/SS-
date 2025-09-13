using System;
using Engine;
using Engine.Graphics;

namespace Game
{
	// Token: 0x02000150 RID: 336
	public class SkyPrimitiveRender
	{
		// Token: 0x0600068C RID: 1676 RVA: 0x0002755C File Offset: 0x0002575C
		public void Textured_FlushWithCurrentStateAndShader(BaseTexturedBatch baseTexturedBatch, Shader shader, bool clearAfterFlush = true)
		{
			int num = 0;
			int num3;
			for (int num2 = baseTexturedBatch.TriangleIndices.Count; num2 > 0; num2 -= num3)
			{
				num3 = MathUtils.Min(num2, 196605);
				Display.DrawUserIndexed<VertexPositionColorTexture>(PrimitiveType.TriangleList, shader, VertexPositionColorTexture.VertexDeclaration, baseTexturedBatch.TriangleVertices.Array, 0, baseTexturedBatch.TriangleVertices.Count, baseTexturedBatch.TriangleIndices.Array, num, num3);
				num += num3;
			}
			if (clearAfterFlush)
			{
				baseTexturedBatch.Clear();
			}
		}

		// Token: 0x0600068D RID: 1677 RVA: 0x000275CC File Offset: 0x000257CC
		public void Flush(PrimitivesRenderer3D primitiveRend, Matrix matrix, bool clearAfterFlush = true, int maxLayer = 2147483647)
		{
			if (primitiveRend.m_sortNeeded)
			{
				primitiveRend.m_sortNeeded = false;
				primitiveRend.m_allBatches.Sort(delegate(BaseBatch b1, BaseBatch b2)
				{
					if (b1.Layer < b2.Layer)
					{
						return -1;
					}
					if (b1.Layer <= b2.Layer)
					{
						return 0;
					}
					return 1;
				});
			}
			foreach (BaseBatch baseBatch in primitiveRend.m_allBatches)
			{
				if (baseBatch.Layer > maxLayer)
				{
					break;
				}
				if (!baseBatch.IsEmpty() && baseBatch is TexturedBatch3D)
				{
					BaseTexturedBatch baseTexturedBatch = (BaseTexturedBatch)baseBatch;
					Display.DepthStencilState = baseTexturedBatch.DepthStencilState;
					Display.RasterizerState = baseTexturedBatch.RasterizerState;
					Display.BlendState = baseTexturedBatch.BlendState;
					if (baseTexturedBatch.UseAlphaTest)
					{
						this.ShaderAlphaTest.Texture = baseTexturedBatch.Texture;
						this.ShaderAlphaTest.SamplerState = baseTexturedBatch.SamplerState;
						this.ShaderAlphaTest.Transforms.World[0] = matrix;
						this.ShaderAlphaTest.AlphaThreshold = 0f;
						ModsManager.HookAction("SetShaderParameter", delegate(ModLoader modLoader)
						{
							modLoader.SetShaderParameter(this.ShaderAlphaTest, this.Camera);
							return true;
						});
						baseTexturedBatch.FlushWithDeviceState(this.ShaderAlphaTest, clearAfterFlush);
					}
					else
					{
						this.Shader.Texture = baseTexturedBatch.Texture;
						this.Shader.SamplerState = baseTexturedBatch.SamplerState;
						this.Shader.Transforms.World[0] = matrix;
						ModsManager.HookAction("SetShaderParameter", delegate(ModLoader modLoader)
						{
							modLoader.SetShaderParameter(this.Shader, this.Camera);
							return true;
						});
						baseTexturedBatch.FlushWithDeviceState(this.Shader, clearAfterFlush);
					}
				}
				else
				{
					baseBatch.Flush(matrix, Vector4.One, true);
				}
			}
		}

		// Token: 0x0400031D RID: 797
		public SkyShader Shader;

		// Token: 0x0400031E RID: 798
		public SkyShader ShaderAlphaTest;

		// Token: 0x0400031F RID: 799
		public Camera Camera;
	}
}
