using System;

namespace Engine.Graphics
{
	// Token: 0x0200012A RID: 298
	public sealed class TexturedBatch2D : BaseTexturedBatch
	{
		// Token: 0x06000B5B RID: 2907 RVA: 0x0003983C File Offset: 0x00037A3C
		public TexturedBatch2D()
		{
			base.DepthStencilState = DepthStencilState.None;
			base.RasterizerState = RasterizerState.CullNoneScissor;
			base.BlendState = BlendState.AlphaBlend;
			base.SamplerState = SamplerState.LinearClamp;
		}

		// Token: 0x06000B5C RID: 2908 RVA: 0x00039878 File Offset: 0x00037A78
		public void QueueBatch(TexturedBatch2D batch, Matrix? matrix = null, Color? color = null)
		{
			int count = this.TriangleVertices.Count;
			this.TriangleVertices.AddRange(batch.TriangleVertices);
			for (int i = 0; i < batch.TriangleIndices.Count; i++)
			{
				this.TriangleIndices.Add((int)((ushort)(batch.TriangleIndices[i] + count)));
			}
			bool flag = matrix != null && matrix != Matrix.Identity;
			if (flag)
			{
				base.TransformTriangles(matrix.Value, count, -1);
			}
			bool flag2 = color != null && color != Color.White;
			if (flag2)
			{
				base.TransformTrianglesColors(color.Value, count, -1);
			}
		}

		// Token: 0x06000B5D RID: 2909 RVA: 0x0003996C File Offset: 0x00037B6C
		public void QueueTriangle(Vector2 p1, Vector2 p2, Vector2 p3, float depth, Vector2 texCoord1, Vector2 texCoord2, Vector2 texCoord3, Color color)
		{
			int count = this.TriangleVertices.Count;
			this.TriangleVertices.Count += 3;
			this.TriangleVertices.Array[count] = new VertexPositionColorTexture(new Vector3(p1.X, p1.Y, depth), color, texCoord1);
			this.TriangleVertices.Array[count + 1] = new VertexPositionColorTexture(new Vector3(p2.X, p2.Y, depth), color, texCoord2);
			this.TriangleVertices.Array[count + 2] = new VertexPositionColorTexture(new Vector3(p3.X, p3.Y, depth), color, texCoord3);
			int count2 = this.TriangleIndices.Count;
			this.TriangleIndices.Count += 3;
			this.TriangleIndices.Array[count2] = (int)((ushort)count);
			this.TriangleIndices.Array[count2 + 1] = (int)((ushort)(count + 1));
			this.TriangleIndices.Array[count2 + 2] = (int)((ushort)(count + 2));
		}

		// Token: 0x06000B5E RID: 2910 RVA: 0x00039A7C File Offset: 0x00037C7C
		public void QueueTriangle(Vector2 p1, Vector2 p2, Vector2 p3, float depth, Vector2 texCoord1, Vector2 texCoord2, Vector2 texCoord3, Color color1, Color color2, Color color3)
		{
			int count = this.TriangleVertices.Count;
			this.TriangleVertices.Count += 3;
			this.TriangleVertices.Array[count] = new VertexPositionColorTexture(new Vector3(p1.X, p1.Y, depth), color1, texCoord1);
			this.TriangleVertices.Array[count + 1] = new VertexPositionColorTexture(new Vector3(p2.X, p2.Y, depth), color2, texCoord2);
			this.TriangleVertices.Array[count + 2] = new VertexPositionColorTexture(new Vector3(p3.X, p3.Y, depth), color3, texCoord3);
			int count2 = this.TriangleIndices.Count;
			this.TriangleIndices.Count += 3;
			this.TriangleIndices.Array[count2] = (int)((ushort)count);
			this.TriangleIndices.Array[count2 + 1] = (int)((ushort)(count + 1));
			this.TriangleIndices.Array[count2 + 2] = (int)((ushort)(count + 2));
		}

		// Token: 0x06000B5F RID: 2911 RVA: 0x00039B8C File Offset: 0x00037D8C
		public void QueueQuad(Vector2 corner1, Vector2 corner2, float depth, Vector2 texCoord1, Vector2 texCoord2, Color color)
		{
			int count = this.TriangleVertices.Count;
			this.TriangleVertices.Count += 4;
			this.TriangleVertices.Array[count] = new VertexPositionColorTexture(new Vector3(corner1.X, corner1.Y, depth), color, new Vector2(texCoord1.X, texCoord1.Y));
			this.TriangleVertices.Array[count + 1] = new VertexPositionColorTexture(new Vector3(corner1.X, corner2.Y, depth), color, new Vector2(texCoord1.X, texCoord2.Y));
			this.TriangleVertices.Array[count + 2] = new VertexPositionColorTexture(new Vector3(corner2.X, corner2.Y, depth), color, new Vector2(texCoord2.X, texCoord2.Y));
			this.TriangleVertices.Array[count + 3] = new VertexPositionColorTexture(new Vector3(corner2.X, corner1.Y, depth), color, new Vector2(texCoord2.X, texCoord1.Y));
			int count2 = this.TriangleIndices.Count;
			this.TriangleIndices.Count += 6;
			this.TriangleIndices.Array[count2] = (int)((ushort)count);
			this.TriangleIndices.Array[count2 + 1] = (int)((ushort)(count + 1));
			this.TriangleIndices.Array[count2 + 2] = (int)((ushort)(count + 2));
			this.TriangleIndices.Array[count2 + 3] = (int)((ushort)(count + 2));
			this.TriangleIndices.Array[count2 + 4] = (int)((ushort)(count + 3));
			this.TriangleIndices.Array[count2 + 5] = (int)((ushort)count);
		}

		// Token: 0x06000B60 RID: 2912 RVA: 0x00039D40 File Offset: 0x00037F40
		public void QueueQuad(Vector2 p1, Vector2 p2, Vector2 p3, Vector2 p4, float depth, Vector2 texCoord1, Vector2 texCoord2, Vector2 texCoord3, Vector2 texCoord4, Color color)
		{
			int count = this.TriangleVertices.Count;
			this.TriangleVertices.Count += 4;
			this.TriangleVertices.Array[count] = new VertexPositionColorTexture(new Vector3(p1.X, p1.Y, depth), color, texCoord1);
			this.TriangleVertices.Array[count + 1] = new VertexPositionColorTexture(new Vector3(p2.X, p2.Y, depth), color, texCoord2);
			this.TriangleVertices.Array[count + 2] = new VertexPositionColorTexture(new Vector3(p3.X, p3.Y, depth), color, texCoord3);
			this.TriangleVertices.Array[count + 3] = new VertexPositionColorTexture(new Vector3(p4.X, p4.Y, depth), color, texCoord4);
			int count2 = this.TriangleIndices.Count;
			this.TriangleIndices.Count += 6;
			this.TriangleIndices.Array[count2] = (int)((ushort)count);
			this.TriangleIndices.Array[count2 + 1] = (int)((ushort)(count + 1));
			this.TriangleIndices.Array[count2 + 2] = (int)((ushort)(count + 2));
			this.TriangleIndices.Array[count2 + 3] = (int)((ushort)(count + 2));
			this.TriangleIndices.Array[count2 + 4] = (int)((ushort)(count + 3));
			this.TriangleIndices.Array[count2 + 5] = (int)((ushort)count);
		}

		// Token: 0x06000B61 RID: 2913 RVA: 0x00039EB8 File Offset: 0x000380B8
		public void QueueQuad(Vector2 p1, Vector2 p2, Vector2 p3, Vector2 p4, float depth, Vector2 texCoord1, Vector2 texCoord2, Vector2 texCoord3, Vector2 texCoord4, Color color1, Color color2, Color color3, Color color4)
		{
			int count = this.TriangleVertices.Count;
			this.TriangleVertices.Count += 4;
			this.TriangleVertices.Array[count] = new VertexPositionColorTexture(new Vector3(p1.X, p1.Y, depth), color1, texCoord1);
			this.TriangleVertices.Array[count + 1] = new VertexPositionColorTexture(new Vector3(p2.X, p2.Y, depth), color2, texCoord2);
			this.TriangleVertices.Array[count + 2] = new VertexPositionColorTexture(new Vector3(p3.X, p3.Y, depth), color3, texCoord3);
			this.TriangleVertices.Array[count + 3] = new VertexPositionColorTexture(new Vector3(p4.X, p4.Y, depth), color4, texCoord4);
			int count2 = this.TriangleIndices.Count;
			this.TriangleIndices.Count += 6;
			this.TriangleIndices.Array[count2] = (int)((ushort)count);
			this.TriangleIndices.Array[count2 + 1] = (int)((ushort)(count + 1));
			this.TriangleIndices.Array[count2 + 2] = (int)((ushort)(count + 2));
			this.TriangleIndices.Array[count2 + 3] = (int)((ushort)(count + 2));
			this.TriangleIndices.Array[count2 + 4] = (int)((ushort)(count + 3));
			this.TriangleIndices.Array[count2 + 5] = (int)((ushort)count);
		}

		// Token: 0x06000B62 RID: 2914 RVA: 0x0003A02E File Offset: 0x0003822E
		public void Flush(bool clearAfterFlush = true)
		{
			base.Flush(PrimitivesRenderer2D.ViewportMatrix(), clearAfterFlush);
		}
	}
}
