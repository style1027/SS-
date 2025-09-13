using System;

namespace Engine.Graphics
{
	// Token: 0x02000148 RID: 328
	public sealed class TexturedBatch3D : BaseTexturedBatch
	{
		// Token: 0x06000C40 RID: 3136 RVA: 0x0003D7B4 File Offset: 0x0003B9B4
		public void QueueTriangle(Vector3 p1, Vector3 p2, Vector3 p3, Vector2 texCoord1, Vector2 texCoord2, Vector2 texCoord3, Color color)
		{
			int count = this.TriangleVertices.Count;
			this.TriangleVertices.Count += 3;
			this.TriangleVertices.Array[count] = new VertexPositionColorTexture(p1, color, texCoord1);
			this.TriangleVertices.Array[count + 1] = new VertexPositionColorTexture(p2, color, texCoord2);
			this.TriangleVertices.Array[count + 2] = new VertexPositionColorTexture(p3, color, texCoord3);
			int count2 = this.TriangleIndices.Count;
			this.TriangleIndices.Count += 3;
			this.TriangleIndices.Array[count2] = (int)((ushort)count);
			this.TriangleIndices.Array[count2 + 1] = (int)((ushort)(count + 1));
			this.TriangleIndices.Array[count2 + 2] = (int)((ushort)(count + 2));
		}

		// Token: 0x06000C41 RID: 3137 RVA: 0x0003D88C File Offset: 0x0003BA8C
		public void QueueTriangle(Vector3 p1, Vector3 p2, Vector3 p3, Vector2 texCoord1, Vector2 texCoord2, Vector2 texCoord3, Color color1, Color color2, Color color3)
		{
			int count = this.TriangleVertices.Count;
			this.TriangleVertices.Count += 3;
			this.TriangleVertices.Array[count] = new VertexPositionColorTexture(p1, color1, texCoord1);
			this.TriangleVertices.Array[count + 1] = new VertexPositionColorTexture(p2, color2, texCoord2);
			this.TriangleVertices.Array[count + 2] = new VertexPositionColorTexture(p3, color3, texCoord3);
			int count2 = this.TriangleIndices.Count;
			this.TriangleIndices.Count += 3;
			this.TriangleIndices.Array[count2] = (int)((ushort)count);
			this.TriangleIndices.Array[count2 + 1] = (int)((ushort)(count + 1));
			this.TriangleIndices.Array[count2 + 2] = (int)((ushort)(count + 2));
		}

		// Token: 0x06000C42 RID: 3138 RVA: 0x0003D964 File Offset: 0x0003BB64
		public void QueueQuad(Vector3 p1, Vector3 p2, Vector3 p3, Vector3 p4, Vector2 texCoord1, Vector2 texCoord2, Vector2 texCoord3, Vector2 texCoord4, Color color)
		{
			int count = this.TriangleVertices.Count;
			this.TriangleVertices.Count += 4;
			this.TriangleVertices.Array[count] = new VertexPositionColorTexture(p1, color, texCoord1);
			this.TriangleVertices.Array[count + 1] = new VertexPositionColorTexture(p2, color, texCoord2);
			this.TriangleVertices.Array[count + 2] = new VertexPositionColorTexture(p3, color, texCoord3);
			this.TriangleVertices.Array[count + 3] = new VertexPositionColorTexture(p4, color, texCoord4);
			int count2 = this.TriangleIndices.Count;
			this.TriangleIndices.Count += 6;
			this.TriangleIndices.Array[count2] = (int)((ushort)count);
			this.TriangleIndices.Array[count2 + 1] = (int)((ushort)(count + 1));
			this.TriangleIndices.Array[count2 + 2] = (int)((ushort)(count + 2));
			this.TriangleIndices.Array[count2 + 3] = (int)((ushort)(count + 2));
			this.TriangleIndices.Array[count2 + 4] = (int)((ushort)(count + 3));
			this.TriangleIndices.Array[count2 + 5] = (int)((ushort)count);
		}

		// Token: 0x06000C43 RID: 3139 RVA: 0x0003DA94 File Offset: 0x0003BC94
		public void QueueQuad(Vector3 p1, Vector3 p2, Vector3 p3, Vector3 p4, Vector2 texCoord1, Vector2 texCoord2, Vector2 texCoord3, Vector2 texCoord4, Color color1, Color color2, Color color3, Color color4)
		{
			int count = this.TriangleVertices.Count;
			this.TriangleVertices.Count += 4;
			this.TriangleVertices.Array[count] = new VertexPositionColorTexture(p1, color1, texCoord1);
			this.TriangleVertices.Array[count + 1] = new VertexPositionColorTexture(p2, color2, texCoord2);
			this.TriangleVertices.Array[count + 2] = new VertexPositionColorTexture(p3, color3, texCoord3);
			this.TriangleVertices.Array[count + 3] = new VertexPositionColorTexture(p4, color4, texCoord4);
			int count2 = this.TriangleIndices.Count;
			this.TriangleIndices.Count += 6;
			this.TriangleIndices.Array[count2] = (int)((ushort)count);
			this.TriangleIndices.Array[count2 + 1] = (int)((ushort)(count + 1));
			this.TriangleIndices.Array[count2 + 2] = (int)((ushort)(count + 2));
			this.TriangleIndices.Array[count2 + 3] = (int)((ushort)(count + 2));
			this.TriangleIndices.Array[count2 + 4] = (int)((ushort)(count + 3));
			this.TriangleIndices.Array[count2 + 5] = (int)((ushort)count);
		}

		// Token: 0x06000C44 RID: 3140 RVA: 0x0003DBC4 File Offset: 0x0003BDC4
		public new void TransformTriangles(Matrix matrix, int start = 0, int end = -1)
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
	}
}
