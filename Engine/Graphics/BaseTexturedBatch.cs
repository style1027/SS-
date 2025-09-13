using System;

namespace Engine.Graphics
{
	// Token: 0x0200011F RID: 287
	public abstract class BaseTexturedBatch : BaseBatch
	{
		// Token: 0x17000137 RID: 311
		// (get) Token: 0x06000AB2 RID: 2738 RVA: 0x00035E28 File Offset: 0x00034028
		// (set) Token: 0x06000AB3 RID: 2739 RVA: 0x00035E30 File Offset: 0x00034030
		public Texture2D Texture { get; set; }

		// Token: 0x17000138 RID: 312
		// (get) Token: 0x06000AB4 RID: 2740 RVA: 0x00035E39 File Offset: 0x00034039
		// (set) Token: 0x06000AB5 RID: 2741 RVA: 0x00035E41 File Offset: 0x00034041
		public bool UseAlphaTest { get; set; }

		// Token: 0x17000139 RID: 313
		// (get) Token: 0x06000AB6 RID: 2742 RVA: 0x00035E4A File Offset: 0x0003404A
		// (set) Token: 0x06000AB7 RID: 2743 RVA: 0x00035E52 File Offset: 0x00034052
		public SamplerState SamplerState { get; set; }

		// Token: 0x06000AB8 RID: 2744 RVA: 0x00035E5B File Offset: 0x0003405B
		public BaseTexturedBatch()
		{
		}

		// Token: 0x06000AB9 RID: 2745 RVA: 0x00035E7C File Offset: 0x0003407C
		public override bool IsEmpty()
		{
			return this.TriangleIndices.Count == 0;
		}

		// Token: 0x06000ABA RID: 2746 RVA: 0x00035E9C File Offset: 0x0003409C
		public override void Clear()
		{
			this.TriangleVertices.Clear();
			this.TriangleIndices.Clear();
		}

		// Token: 0x06000ABB RID: 2747 RVA: 0x00035EB7 File Offset: 0x000340B7
		public void Flush(Matrix matrix, bool clearAfterFlush = true)
		{
			this.Flush(matrix, Vector4.One, clearAfterFlush);
		}

		// Token: 0x06000ABC RID: 2748 RVA: 0x00035EC8 File Offset: 0x000340C8
		public override void Flush(Matrix matrix, Vector4 color, bool clearAfterFlush = true)
		{
			Display.DepthStencilState = base.DepthStencilState;
			Display.RasterizerState = base.RasterizerState;
			Display.BlendState = base.BlendState;
			this.FlushWithDeviceState(this.UseAlphaTest, this.Texture, this.SamplerState, matrix, color, clearAfterFlush);
		}

		// Token: 0x06000ABD RID: 2749 RVA: 0x00035F18 File Offset: 0x00034118
		public void FlushWithCurrentState(bool useAlphaTest, Texture2D texture, SamplerState samplerState, Matrix matrix, bool clearAfterFlush = true)
		{
			if (useAlphaTest)
			{
				BaseTexturedBatch.m_shaderAlphaTest.Texture = texture;
				BaseTexturedBatch.m_shaderAlphaTest.SamplerState = samplerState;
				BaseTexturedBatch.m_shaderAlphaTest.Transforms.World[0] = matrix;
				BaseTexturedBatch.m_shaderAlphaTest.AlphaThreshold = 0f;
				this.FlushWithCurrentStateAndShader(BaseTexturedBatch.m_shaderAlphaTest, clearAfterFlush);
			}
			else
			{
				BaseTexturedBatch.m_shader.Texture = texture;
				BaseTexturedBatch.m_shader.SamplerState = samplerState;
				BaseTexturedBatch.m_shader.Transforms.World[0] = matrix;
				this.FlushWithCurrentStateAndShader(BaseTexturedBatch.m_shader, clearAfterFlush);
			}
		}

		// Token: 0x06000ABE RID: 2750 RVA: 0x00035FBC File Offset: 0x000341BC
		public void FlushWithCurrentStateAndShader(Shader shader, bool clearAfterFlush = true)
		{
			int num = 0;
			int num3;
			for (int num2 = this.TriangleIndices.Count; num2 > 0; num2 -= num3)
			{
				num3 = MathUtils.Min(num2, 196605);
				Display.DrawUserIndexed<VertexPositionColorTexture>(PrimitiveType.TriangleList, shader, VertexPositionColorTexture.VertexDeclaration, this.TriangleVertices.Array, 0, this.TriangleVertices.Count, this.TriangleIndices.Array, num, num3);
				num += num3;
			}
			if (clearAfterFlush)
			{
				this.Clear();
			}
		}

		// Token: 0x06000ABF RID: 2751 RVA: 0x0003603C File Offset: 0x0003423C
		public void FlushWithDeviceState(bool useAlphaTest, Texture2D texture, SamplerState samplerState, Matrix matrix, Vector4 color, bool clearAfterFlush = true)
		{
			if (useAlphaTest)
			{
				BaseTexturedBatch.m_shaderAlphaTest.Texture = texture;
				BaseTexturedBatch.m_shaderAlphaTest.SamplerState = samplerState;
				BaseTexturedBatch.m_shaderAlphaTest.Transforms.World[0] = matrix;
				BaseTexturedBatch.m_shaderAlphaTest.Color = color;
				BaseTexturedBatch.m_shaderAlphaTest.AlphaThreshold = 0f;
				this.FlushWithDeviceState(BaseTexturedBatch.m_shaderAlphaTest, clearAfterFlush);
			}
			else
			{
				BaseTexturedBatch.m_shader.Texture = texture;
				BaseTexturedBatch.m_shader.SamplerState = samplerState;
				BaseTexturedBatch.m_shader.Transforms.World[0] = matrix;
				BaseTexturedBatch.m_shader.Color = color;
				this.FlushWithDeviceState(BaseTexturedBatch.m_shader, clearAfterFlush);
			}
		}

		// Token: 0x06000AC0 RID: 2752 RVA: 0x000360FC File Offset: 0x000342FC
		public void FlushWithDeviceState(Shader shader, bool clearAfterFlush = true)
		{
			int num = 0;
			int num3;
			for (int num2 = this.TriangleIndices.Count; num2 > 0; num2 -= num3)
			{
				num3 = MathUtils.Min(num2, 196605);
				Display.DrawUserIndexed<VertexPositionColorTexture>(PrimitiveType.TriangleList, shader, VertexPositionColorTexture.VertexDeclaration, this.TriangleVertices.Array, 0, this.TriangleVertices.Count, this.TriangleIndices.Array, num, num3);
				num += num3;
			}
			if (clearAfterFlush)
			{
				this.Clear();
			}
		}

		// Token: 0x06000AC1 RID: 2753 RVA: 0x0003617C File Offset: 0x0003437C
		public void TransformTriangles(Matrix matrix, int start = 0, int end = -1)
		{
			VertexPositionColorTexture[] array = this.TriangleVertices.Array;
			bool flag = end < 0;
			if (flag)
			{
				end = this.TriangleVertices.Count;
			}
			for (int i = start; i < end; i++)
			{
				Vector3.Transform(ref array[i].Position, ref matrix, out array[i].Position);
			}
		}

		// Token: 0x06000AC2 RID: 2754 RVA: 0x000361E0 File Offset: 0x000343E0
		public void TransformTrianglesColors(Color color, int start = 0, int end = -1)
		{
			VertexPositionColorTexture[] array = this.TriangleVertices.Array;
			bool flag = end < 0;
			if (flag)
			{
				end = this.TriangleVertices.Count;
			}
			for (int i = start; i < end; i++)
			{
				VertexPositionColorTexture[] array2 = array;
				int num = i;
				array2[num].Color = array2[num].Color * color;
			}
		}

		// Token: 0x040004A6 RID: 1190
		public static UnlitShader m_shader = new UnlitShader(true, true, false, false);

		// Token: 0x040004A7 RID: 1191
		public static UnlitShader m_shaderAlphaTest = new UnlitShader(true, true, false, true);

		// Token: 0x040004A8 RID: 1192
		public readonly DynamicArray<VertexPositionColorTexture> TriangleVertices = new DynamicArray<VertexPositionColorTexture>();

		// Token: 0x040004A9 RID: 1193
		public readonly DynamicArray<int> TriangleIndices = new DynamicArray<int>();
	}
}
