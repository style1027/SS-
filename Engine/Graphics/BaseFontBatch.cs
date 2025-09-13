using System;
using Engine.Media;

namespace Engine.Graphics
{
	// Token: 0x0200011D RID: 285
	public abstract class BaseFontBatch : BaseBatch
	{
		// Token: 0x17000132 RID: 306
		// (get) Token: 0x06000A98 RID: 2712 RVA: 0x0003540C File Offset: 0x0003360C
		// (set) Token: 0x06000A99 RID: 2713 RVA: 0x00035414 File Offset: 0x00033614
		public BitmapFont Font { get; set; }

		// Token: 0x17000133 RID: 307
		// (get) Token: 0x06000A9A RID: 2714 RVA: 0x0003541D File Offset: 0x0003361D
		// (set) Token: 0x06000A9B RID: 2715 RVA: 0x00035425 File Offset: 0x00033625
		public SamplerState SamplerState { get; set; }

		// Token: 0x06000A9C RID: 2716 RVA: 0x0003542E File Offset: 0x0003362E
		public BaseFontBatch()
		{
		}

		// Token: 0x06000A9D RID: 2717 RVA: 0x00035450 File Offset: 0x00033650
		public override bool IsEmpty()
		{
			return this.TriangleIndices.Count == 0;
		}

		// Token: 0x06000A9E RID: 2718 RVA: 0x00035470 File Offset: 0x00033670
		public override void Clear()
		{
			this.TriangleVertices.Clear();
			this.TriangleIndices.Clear();
		}

		// Token: 0x06000A9F RID: 2719 RVA: 0x0003548B File Offset: 0x0003368B
		public void Flush(Matrix matrix, bool clearAfterFlush = true)
		{
			this.Flush(matrix, Vector4.One, clearAfterFlush);
		}

		// Token: 0x06000AA0 RID: 2720 RVA: 0x0003549C File Offset: 0x0003369C
		public override void Flush(Matrix matrix, Vector4 color, bool clearAfterFlush = true)
		{
			Display.DepthStencilState = base.DepthStencilState;
			Display.RasterizerState = base.RasterizerState;
			Display.BlendState = base.BlendState;
			this.FlushWithDeviceState(this.Font, this.SamplerState, matrix, color, clearAfterFlush);
		}

		// Token: 0x06000AA1 RID: 2721 RVA: 0x000354DC File Offset: 0x000336DC
		public void FlushWithDeviceState(BitmapFont font, SamplerState samplerState, Matrix matrix, Vector4 color, bool clearAfterFlush = true)
		{
			BaseFontBatch.m_shader.Texture = font.Texture;
			BaseFontBatch.m_shader.SamplerState = samplerState;
			BaseFontBatch.m_shader.Transforms.World[0] = matrix;
			BaseFontBatch.m_shader.Color = color;
			this.FlushWithDeviceState(BaseFontBatch.m_shader, clearAfterFlush);
		}

		// Token: 0x06000AA2 RID: 2722 RVA: 0x00035538 File Offset: 0x00033738
		public void FlushWithDeviceState(Shader shader, bool clearAfterFlush = true)
		{
			bool flag = this.TriangleIndices.Count > 0;
			if (flag)
			{
				int num = 0;
				int num3;
				for (int num2 = this.TriangleIndices.Count; num2 > 0; num2 -= num3)
				{
					num3 = MathUtils.Min(num2, 196605);
					Display.DrawUserIndexed<VertexPositionColorTexture>(PrimitiveType.TriangleList, shader, VertexPositionColorTexture.VertexDeclaration, this.TriangleVertices.Array, 0, this.TriangleVertices.Count, this.TriangleIndices.Array, num, num3);
					num += num3;
				}
			}
			if (clearAfterFlush)
			{
				this.Clear();
			}
		}

		// Token: 0x06000AA3 RID: 2723 RVA: 0x000355CC File Offset: 0x000337CC
		public void FlushWithCurrentStateAndShader(Shader shader, bool clearAfterFlush = true)
		{
			bool flag = this.TriangleIndices.Count > 0;
			if (flag)
			{
				int num = 0;
				int num3;
				for (int num2 = this.TriangleIndices.Count; num2 > 0; num2 -= num3)
				{
					num3 = Math.Min(num2, 196605);
					Display.DrawUserIndexed<VertexPositionColorTexture>(PrimitiveType.TriangleList, shader, VertexPositionColorTexture.VertexDeclaration, this.TriangleVertices.Array, 0, this.TriangleVertices.Count, this.TriangleIndices.Array, num, num3);
					num += num3;
				}
			}
			if (clearAfterFlush)
			{
				this.Clear();
			}
		}

		// Token: 0x06000AA4 RID: 2724 RVA: 0x00035660 File Offset: 0x00033860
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

		// Token: 0x06000AA5 RID: 2725 RVA: 0x000356C4 File Offset: 0x000338C4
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

		// Token: 0x06000AA6 RID: 2726 RVA: 0x00035724 File Offset: 0x00033924
		public Vector2 CalculateTextOffset(string text, int start, int count, TextAnchor anchor, Vector2 scale, Vector2 spacing)
		{
			Vector2 zero = Vector2.Zero;
			bool flag = anchor > TextAnchor.Default;
			if (flag)
			{
				Vector2 vector = this.Font.MeasureText(text, start, count, scale, spacing);
				bool flag2 = (anchor & TextAnchor.HorizontalCenter) > TextAnchor.Default;
				if (flag2)
				{
					zero.X = (0f - vector.X) / 2f;
				}
				else
				{
					bool flag3 = (anchor & TextAnchor.Right) > TextAnchor.Default;
					if (flag3)
					{
						zero.X = 0f - vector.X;
					}
				}
				bool flag4 = (anchor & TextAnchor.VerticalCenter) > TextAnchor.Default;
				if (flag4)
				{
					zero.Y = (0f - vector.Y) / 2f;
				}
				else
				{
					bool flag5 = (anchor & TextAnchor.Bottom) > TextAnchor.Default;
					if (flag5)
					{
						zero.Y = 0f - vector.Y;
					}
				}
			}
			return zero;
		}

		// Token: 0x0400049C RID: 1180
		public static UnlitShader m_shader = new UnlitShader(true, true, false, false);

		// Token: 0x0400049D RID: 1181
		public readonly DynamicArray<VertexPositionColorTexture> TriangleVertices = new DynamicArray<VertexPositionColorTexture>();

		// Token: 0x0400049E RID: 1182
		public readonly DynamicArray<int> TriangleIndices = new DynamicArray<int>();
	}
}
