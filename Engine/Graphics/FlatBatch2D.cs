using System;
using System.Collections.Generic;

namespace Engine.Graphics
{
	// Token: 0x02000121 RID: 289
	public sealed class FlatBatch2D : BaseFlatBatch
	{
		// Token: 0x06000AEC RID: 2796 RVA: 0x00036A9A File Offset: 0x00034C9A
		public FlatBatch2D()
		{
			base.DepthStencilState = DepthStencilState.None;
			base.RasterizerState = RasterizerState.CullNoneScissor;
			base.BlendState = BlendState.AlphaBlend;
		}

		// Token: 0x06000AED RID: 2797 RVA: 0x00036AC8 File Offset: 0x00034CC8
		public void QueueBatchTriangles(FlatBatch2D batch, Matrix? matrix = null, Color? color = null)
		{
			int count = this.TriangleVertices.Count;
			this.TriangleVertices.AddRange(batch.TriangleVertices);
			int count2 = this.TriangleIndices.Count;
			int count3 = batch.TriangleIndices.Count;
			this.TriangleIndices.Count += count3;
			for (int i = 0; i < count3; i++)
			{
				this.TriangleIndices[i + count2] = (int)((ushort)(batch.TriangleIndices[i] + count));
			}
			bool flag = matrix != null && matrix != Matrix.Identity;
			if (flag)
			{
				this.TransformTriangles(matrix.Value, count, -1);
			}
			bool flag2 = color != null && color != Color.White;
			if (flag2)
			{
				base.TransformTrianglesColors(color.Value, count, -1);
			}
		}

		// Token: 0x06000AEE RID: 2798 RVA: 0x00036BE4 File Offset: 0x00034DE4
		public void QueueBatchLines(FlatBatch2D batch, Matrix? matrix = null, Color? color = null)
		{
			int count = this.LineVertices.Count;
			this.LineVertices.AddRange(batch.LineVertices);
			int count2 = this.LineIndices.Count;
			int count3 = batch.LineIndices.Count;
			this.LineIndices.Count += count3;
			for (int i = 0; i < count3; i++)
			{
				this.LineIndices[i + count2] = (int)((ushort)(batch.LineIndices[i] + count));
			}
			bool flag = matrix != null && matrix != Matrix.Identity;
			if (flag)
			{
				this.TransformLines(matrix.Value, count, -1);
			}
			bool flag2 = color != null && color != Color.White;
			if (flag2)
			{
				base.TransformLinesColors(color.Value, count, -1);
			}
		}

		// Token: 0x06000AEF RID: 2799 RVA: 0x00036CFE File Offset: 0x00034EFE
		public void QueueBatch(FlatBatch2D batch, Matrix? matrix = null, Color? color = null)
		{
			this.QueueBatchLines(batch, matrix, color);
			this.QueueBatchTriangles(batch, matrix, color);
		}

		// Token: 0x06000AF0 RID: 2800 RVA: 0x00036D18 File Offset: 0x00034F18
		public void QueueLine(Vector2 p1, Vector2 p2, float depth, Color color)
		{
			int count = this.LineVertices.Count;
			this.LineVertices.Add(new VertexPositionColor(new Vector3(p1, depth), color));
			this.LineVertices.Add(new VertexPositionColor(new Vector3(p2, depth), color));
			this.LineIndices.Add((int)((ushort)count));
			this.LineIndices.Add((int)((ushort)(count + 1)));
		}

		// Token: 0x06000AF1 RID: 2801 RVA: 0x00036D84 File Offset: 0x00034F84
		public void QueueLineStrip(IEnumerable<Vector2> points, float depth, Color color)
		{
			int count = this.LineVertices.Count;
			int num = 0;
			foreach (Vector2 point in points)
			{
				this.LineVertices.Add(new VertexPositionColor(new Vector3(point, depth), color));
				num++;
			}
			for (int i = 0; i < num - 1; i++)
			{
				this.LineIndices.Add((int)((ushort)(count + i)));
				this.LineIndices.Add((int)((ushort)(count + i + 1)));
			}
		}

		// Token: 0x06000AF2 RID: 2802 RVA: 0x00036E34 File Offset: 0x00035034
		public void QueueRectangle(Vector2 corner1, Vector2 corner2, float depth, Color color)
		{
			int count = this.LineVertices.Count;
			this.LineVertices.Add(new VertexPositionColor(new Vector3(corner1.X, corner1.Y, depth), color));
			this.LineVertices.Add(new VertexPositionColor(new Vector3(corner1.X, corner2.Y, depth), color));
			this.LineVertices.Add(new VertexPositionColor(new Vector3(corner2.X, corner2.Y, depth), color));
			this.LineVertices.Add(new VertexPositionColor(new Vector3(corner2.X, corner1.Y, depth), color));
			this.LineIndices.Add((int)((ushort)count));
			this.LineIndices.Add((int)((ushort)(count + 1)));
			this.LineIndices.Add((int)((ushort)(count + 1)));
			this.LineIndices.Add((int)((ushort)(count + 2)));
			this.LineIndices.Add((int)((ushort)(count + 2)));
			this.LineIndices.Add((int)((ushort)(count + 3)));
			this.LineIndices.Add((int)((ushort)(count + 3)));
			this.LineIndices.Add((int)((ushort)count));
		}

		// Token: 0x06000AF3 RID: 2803 RVA: 0x00036F60 File Offset: 0x00035160
		public void QueueEllipse(Vector2 center, Vector2 radius, float depth, Color color, int sides = 32, float startAngle = 0f, float endAngle = 6.2831855f)
		{
			Vector2 p = Vector2.Zero;
			for (int i = 0; i <= sides; i++)
			{
				float x = MathUtils.Lerp(startAngle, endAngle, (float)i / (float)sides);
				Vector2 vector = center + radius * new Vector2(MathUtils.Sin(x), 0f - MathUtils.Cos(x));
				bool flag = i > 0;
				if (flag)
				{
					this.QueueLine(p, vector, depth, color);
				}
				p = vector;
			}
		}

		// Token: 0x06000AF4 RID: 2804 RVA: 0x00036FDC File Offset: 0x000351DC
		public void QueueDisc(Vector2 center, Vector2 radius, float depth, Color color, int sides = 32, float startAngle = 0f, float endAngle = 6.2831855f)
		{
			Vector2 p = Vector2.Zero;
			for (int i = 0; i <= sides; i++)
			{
				float x = MathUtils.Lerp(startAngle, endAngle, (float)i / (float)sides);
				Vector2 vector = center + radius * new Vector2(MathUtils.Sin(x), 0f - MathUtils.Cos(x));
				bool flag = i > 0;
				if (flag)
				{
					this.QueueTriangle(p, vector, center, depth, color);
				}
				p = vector;
			}
		}

		// Token: 0x06000AF5 RID: 2805 RVA: 0x00037058 File Offset: 0x00035258
		public void QueueDisc(Vector2 center, Vector2 outerRadius, Vector2 innerRadius, float depth, Color outerColor, Color innerColor, int sides = 32, float startAngle = 0f, float endAngle = 6.2831855f)
		{
			Vector2 p = Vector2.Zero;
			Vector2 p2 = Vector2.Zero;
			for (int i = 0; i <= sides; i++)
			{
				float x = MathUtils.Lerp(startAngle, endAngle, (float)i / (float)sides);
				Vector2 v = new Vector2(MathUtils.Sin(x), 0f - MathUtils.Cos(x));
				Vector2 vector = center + outerRadius * v;
				Vector2 vector2 = center + innerRadius * v;
				bool flag = i > 0;
				if (flag)
				{
					this.QueueTriangle(p, vector, p2, depth, outerColor, outerColor, innerColor);
					this.QueueTriangle(vector, vector2, p2, depth, outerColor, innerColor, innerColor);
				}
				p = vector;
				p2 = vector2;
			}
		}

		// Token: 0x06000AF6 RID: 2806 RVA: 0x00037114 File Offset: 0x00035314
		public void QueueTriangle(Vector2 p1, Vector2 p2, Vector2 p3, float depth, Color color)
		{
			int count = this.TriangleVertices.Count;
			this.TriangleVertices.Add(new VertexPositionColor(new Vector3(p1.X, p1.Y, depth), color));
			this.TriangleVertices.Add(new VertexPositionColor(new Vector3(p2.X, p2.Y, depth), color));
			this.TriangleVertices.Add(new VertexPositionColor(new Vector3(p3.X, p3.Y, depth), color));
			this.TriangleIndices.Add((int)((ushort)count));
			this.TriangleIndices.Add((int)((ushort)(count + 1)));
			this.TriangleIndices.Add((int)((ushort)(count + 2)));
		}

		// Token: 0x06000AF7 RID: 2807 RVA: 0x000371D0 File Offset: 0x000353D0
		public void QueueTriangle(Vector2 p1, Vector2 p2, Vector2 p3, float depth, Color color1, Color color2, Color color3)
		{
			int count = this.TriangleVertices.Count;
			this.TriangleVertices.Add(new VertexPositionColor(new Vector3(p1.X, p1.Y, depth), color1));
			this.TriangleVertices.Add(new VertexPositionColor(new Vector3(p2.X, p2.Y, depth), color2));
			this.TriangleVertices.Add(new VertexPositionColor(new Vector3(p3.X, p3.Y, depth), color3));
			this.TriangleIndices.Add((int)((ushort)count));
			this.TriangleIndices.Add((int)((ushort)(count + 1)));
			this.TriangleIndices.Add((int)((ushort)(count + 2)));
		}

		// Token: 0x06000AF8 RID: 2808 RVA: 0x0003728C File Offset: 0x0003548C
		public void QueueQuad(Vector2 corner1, Vector2 corner2, float depth, Color color)
		{
			int count = this.TriangleVertices.Count;
			this.TriangleVertices.Add(new VertexPositionColor(new Vector3(corner1.X, corner1.Y, depth), color));
			this.TriangleVertices.Add(new VertexPositionColor(new Vector3(corner1.X, corner2.Y, depth), color));
			this.TriangleVertices.Add(new VertexPositionColor(new Vector3(corner2.X, corner2.Y, depth), color));
			this.TriangleVertices.Add(new VertexPositionColor(new Vector3(corner2.X, corner1.Y, depth), color));
			this.TriangleIndices.Add((int)((ushort)count));
			this.TriangleIndices.Add((int)((ushort)(count + 1)));
			this.TriangleIndices.Add((int)((ushort)(count + 2)));
			this.TriangleIndices.Add((int)((ushort)(count + 2)));
			this.TriangleIndices.Add((int)((ushort)(count + 3)));
			this.TriangleIndices.Add((int)((ushort)count));
		}

		// Token: 0x06000AF9 RID: 2809 RVA: 0x00037398 File Offset: 0x00035598
		public void QueueQuad(Vector2 p1, Vector2 p2, Vector2 p3, Vector2 p4, float depth, Color color)
		{
			int count = this.TriangleVertices.Count;
			this.TriangleVertices.Count += 4;
			this.TriangleVertices.Array[count] = new VertexPositionColor(new Vector3(p1.X, p1.Y, depth), color);
			this.TriangleVertices.Array[count + 1] = new VertexPositionColor(new Vector3(p2.X, p2.Y, depth), color);
			this.TriangleVertices.Array[count + 2] = new VertexPositionColor(new Vector3(p3.X, p3.Y, depth), color);
			this.TriangleVertices.Array[count + 3] = new VertexPositionColor(new Vector3(p4.X, p4.Y, depth), color);
			int count2 = this.TriangleIndices.Count;
			this.TriangleIndices.Count += 6;
			this.TriangleIndices.Array[count2] = (int)((ushort)count);
			this.TriangleIndices.Array[count2 + 1] = (int)((ushort)(count + 1));
			this.TriangleIndices.Array[count2 + 2] = (int)((ushort)(count + 2));
			this.TriangleIndices.Array[count2 + 3] = (int)((ushort)(count + 2));
			this.TriangleIndices.Array[count2 + 4] = (int)((ushort)(count + 3));
			this.TriangleIndices.Array[count2 + 5] = (int)((ushort)count);
		}

		// Token: 0x06000AFA RID: 2810 RVA: 0x00037508 File Offset: 0x00035708
		public void QueueQuad(Vector2 p1, Vector2 p2, Vector2 p3, Vector2 p4, float depth, Color color1, Color color2, Color color3, Color color4)
		{
			int count = this.TriangleVertices.Count;
			this.TriangleVertices.Count += 4;
			this.TriangleVertices.Array[count] = new VertexPositionColor(new Vector3(p1.X, p1.Y, depth), color1);
			this.TriangleVertices.Array[count + 1] = new VertexPositionColor(new Vector3(p2.X, p2.Y, depth), color2);
			this.TriangleVertices.Array[count + 2] = new VertexPositionColor(new Vector3(p3.X, p3.Y, depth), color3);
			this.TriangleVertices.Array[count + 3] = new VertexPositionColor(new Vector3(p4.X, p4.Y, depth), color4);
			int count2 = this.TriangleIndices.Count;
			this.TriangleIndices.Count += 6;
			this.TriangleIndices.Array[count2] = (int)((ushort)count);
			this.TriangleIndices.Array[count2 + 1] = (int)((ushort)(count + 1));
			this.TriangleIndices.Array[count2 + 2] = (int)((ushort)(count + 2));
			this.TriangleIndices.Array[count2 + 3] = (int)((ushort)(count + 2));
			this.TriangleIndices.Array[count2 + 4] = (int)((ushort)(count + 3));
			this.TriangleIndices.Array[count2 + 5] = (int)((ushort)count);
		}

		// Token: 0x06000AFB RID: 2811 RVA: 0x00037678 File Offset: 0x00035878
		public new void TransformLines(Matrix matrix, int start = 0, int end = -1)
		{
			VertexPositionColor[] array = this.LineVertices.Array;
			bool flag = end < 0;
			if (flag)
			{
				end = this.LineVertices.Count;
			}
			for (int i = start; i < end; i++)
			{
				Vector2 v = array[i].Position.XY;
				Vector2.Transform(ref v, ref matrix, out v);
				array[i].Position.X = v.X;
				array[i].Position.Y = v.Y;
			}
		}

		// Token: 0x06000AFC RID: 2812 RVA: 0x0003770C File Offset: 0x0003590C
		public new void TransformTriangles(Matrix matrix, int start = 0, int end = -1)
		{
			VertexPositionColor[] array = this.TriangleVertices.Array;
			bool flag = end < 0;
			if (flag)
			{
				end = this.TriangleVertices.Count;
			}
			for (int i = start; i < end; i++)
			{
				Vector2 v = array[i].Position.XY;
				Vector2.Transform(ref v, ref matrix, out v);
				array[i].Position.X = v.X;
				array[i].Position.Y = v.Y;
			}
		}

		// Token: 0x06000AFD RID: 2813 RVA: 0x0003779D File Offset: 0x0003599D
		public void Flush(bool clearAfterFlush = true)
		{
			base.Flush(PrimitivesRenderer2D.ViewportMatrix(), clearAfterFlush);
		}
	}
}
