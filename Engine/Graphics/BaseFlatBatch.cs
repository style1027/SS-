using System;

namespace Engine.Graphics
{
	// Token: 0x0200011C RID: 284
	public abstract class BaseFlatBatch : BaseBatch
	{
		// Token: 0x06000A8A RID: 2698 RVA: 0x00034ED5 File Offset: 0x000330D5
		internal BaseFlatBatch()
		{
		}

		// Token: 0x06000A8B RID: 2699 RVA: 0x00034F0C File Offset: 0x0003310C
		public override bool IsEmpty()
		{
			bool flag = this.LineIndices.Count == 0;
			return flag && this.TriangleIndices.Count == 0;
		}

		// Token: 0x06000A8C RID: 2700 RVA: 0x00034F43 File Offset: 0x00033143
		public override void Clear()
		{
			this.LineVertices.Clear();
			this.LineIndices.Clear();
			this.TriangleVertices.Clear();
			this.TriangleIndices.Clear();
		}

		// Token: 0x06000A8D RID: 2701 RVA: 0x00034F76 File Offset: 0x00033176
		public void Flush(Matrix matrix, bool clearAfterFlush = true)
		{
			this.Flush(matrix, Vector4.One, clearAfterFlush);
		}

		// Token: 0x06000A8E RID: 2702 RVA: 0x00034F87 File Offset: 0x00033187
		public override void Flush(Matrix matrix, Vector4 color, bool clearAfterFlush = true)
		{
			Display.DepthStencilState = base.DepthStencilState;
			Display.RasterizerState = base.RasterizerState;
			Display.BlendState = base.BlendState;
			this.FlushWithDeviceState(matrix, color, clearAfterFlush);
		}

		// Token: 0x06000A8F RID: 2703 RVA: 0x00034FB8 File Offset: 0x000331B8
		public void FlushWithCurrentState(Matrix matrix, bool clearAfterFlush = true)
		{
			bool flag = !this.IsEmpty();
			if (flag)
			{
				BaseFlatBatch.m_shader.Transforms.World[0] = matrix;
				this.FlushWithDeviceState(BaseFlatBatch.m_shader, clearAfterFlush);
			}
		}

		// Token: 0x06000A90 RID: 2704 RVA: 0x00034FF8 File Offset: 0x000331F8
		public void FlushWithCurrentStateAndShader(Shader shader, bool clearAfterFlush = true)
		{
			bool flag = this.TriangleIndices.Count > 0;
			if (flag)
			{
				int num = 0;
				int num3;
				for (int num2 = this.TriangleIndices.Count; num2 > 0; num2 -= num3)
				{
					num3 = MathUtils.Min(num2, 196605);
					Display.DrawUserIndexed<VertexPositionColor>(PrimitiveType.TriangleList, shader, VertexPositionColor.VertexDeclaration, this.TriangleVertices.Array, 0, this.TriangleVertices.Count, this.TriangleIndices.Array, num, num3);
					num += num3;
				}
			}
			bool flag2 = this.LineIndices.Count > 0;
			if (flag2)
			{
				int num4 = 0;
				int num6;
				for (int num5 = this.LineIndices.Count; num5 > 0; num5 -= num6)
				{
					num6 = MathUtils.Min(num5, 131070);
					Display.DrawUserIndexed<VertexPositionColor>(PrimitiveType.LineList, shader, VertexPositionColor.VertexDeclaration, this.LineVertices.Array, 0, this.LineVertices.Count, this.LineIndices.Array, num4, num6);
					num4 += num6;
				}
			}
			if (clearAfterFlush)
			{
				this.Clear();
			}
		}

		// Token: 0x06000A91 RID: 2705 RVA: 0x00035110 File Offset: 0x00033310
		public void FlushWithDeviceState(Matrix matrix, Vector4 color, bool clearAfterFlush = true)
		{
			bool flag = !this.IsEmpty();
			if (flag)
			{
				BaseFlatBatch.m_shader.Transforms.World[0] = matrix;
				BaseFlatBatch.m_shader.Color = color;
				this.FlushWithDeviceState(BaseFlatBatch.m_shader, clearAfterFlush);
			}
		}

		// Token: 0x06000A92 RID: 2706 RVA: 0x0003515C File Offset: 0x0003335C
		public void FlushWithDeviceState(Shader shader, bool clearAfterFlush = true)
		{
			bool flag = this.TriangleIndices.Count > 0;
			if (flag)
			{
				int num = 0;
				int num3;
				for (int num2 = this.TriangleIndices.Count; num2 > 0; num2 -= num3)
				{
					num3 = Math.Min(num2, 196605);
					Display.DrawUserIndexed<VertexPositionColor>(PrimitiveType.TriangleList, shader, VertexPositionColor.VertexDeclaration, this.TriangleVertices.Array, 0, this.TriangleVertices.Count, this.TriangleIndices.Array, num, num3);
					num += num3;
				}
			}
			bool flag2 = this.LineIndices.Count > 0;
			if (flag2)
			{
				int num4 = 0;
				int num6;
				for (int num5 = this.LineIndices.Count; num5 > 0; num5 -= num6)
				{
					num6 = Math.Min(num5, 131070);
					Display.DrawUserIndexed<VertexPositionColor>(PrimitiveType.LineList, shader, VertexPositionColor.VertexDeclaration, this.LineVertices.Array, 0, this.LineVertices.Count, this.LineIndices.Array, num4, num6);
					num4 += num6;
				}
			}
			if (clearAfterFlush)
			{
				this.Clear();
			}
		}

		// Token: 0x06000A93 RID: 2707 RVA: 0x00035274 File Offset: 0x00033474
		public void TransformLines(Matrix matrix, int start = 0, int end = -1)
		{
			VertexPositionColor[] array = this.LineVertices.Array;
			bool flag = end < 0;
			if (flag)
			{
				end = this.LineVertices.Count;
			}
			for (int i = start; i < end; i++)
			{
				Vector3.Transform(ref array[i].Position, ref matrix, out array[i].Position);
			}
		}

		// Token: 0x06000A94 RID: 2708 RVA: 0x000352D8 File Offset: 0x000334D8
		public void TransformLinesColors(Color color, int start = 0, int end = -1)
		{
			VertexPositionColor[] array = this.LineVertices.Array;
			bool flag = end < 0;
			if (flag)
			{
				end = this.LineVertices.Count;
			}
			for (int i = start; i < end; i++)
			{
				VertexPositionColor[] array2 = array;
				int num = i;
				array2[num].Color = array2[num].Color * color;
			}
		}

		// Token: 0x06000A95 RID: 2709 RVA: 0x00035338 File Offset: 0x00033538
		public void TransformTriangles(Matrix matrix, int start = 0, int end = -1)
		{
			VertexPositionColor[] array = this.TriangleVertices.Array;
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

		// Token: 0x06000A96 RID: 2710 RVA: 0x0003539C File Offset: 0x0003359C
		public void TransformTrianglesColors(Color color, int start = 0, int end = -1)
		{
			VertexPositionColor[] array = this.TriangleVertices.Array;
			bool flag = end < 0;
			if (flag)
			{
				end = this.TriangleVertices.Count;
			}
			for (int i = start; i < end; i++)
			{
				VertexPositionColor[] array2 = array;
				int num = i;
				array2[num].Color = array2[num].Color * color;
			}
		}

		// Token: 0x04000497 RID: 1175
		internal static UnlitShader m_shader = new UnlitShader(true, false, false, false);

		// Token: 0x04000498 RID: 1176
		public readonly DynamicArray<VertexPositionColor> LineVertices = new DynamicArray<VertexPositionColor>();

		// Token: 0x04000499 RID: 1177
		public readonly DynamicArray<int> LineIndices = new DynamicArray<int>();

		// Token: 0x0400049A RID: 1178
		public readonly DynamicArray<VertexPositionColor> TriangleVertices = new DynamicArray<VertexPositionColor>();

		// Token: 0x0400049B RID: 1179
		public readonly DynamicArray<int> TriangleIndices = new DynamicArray<int>();
	}
}
