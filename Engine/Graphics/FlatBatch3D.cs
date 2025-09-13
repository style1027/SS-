using System;
using System.Collections.Generic;

namespace Engine.Graphics
{
	// Token: 0x02000135 RID: 309
	public sealed class FlatBatch3D : BaseFlatBatch
	{
		// Token: 0x06000B8E RID: 2958 RVA: 0x0003A974 File Offset: 0x00038B74
		public void QueueLine(Vector3 p1, Vector3 p2, Color color)
		{
			int count = this.LineVertices.Count;
			this.LineVertices.Add(new VertexPositionColor(p1, color));
			this.LineVertices.Add(new VertexPositionColor(p2, color));
			this.LineIndices.Add((int)((ushort)count));
			this.LineIndices.Add((int)((ushort)(count + 1)));
		}

		// Token: 0x06000B8F RID: 2959 RVA: 0x0003A9D4 File Offset: 0x00038BD4
		public void QueueLine(Vector3 p1, Vector3 p2, Color color1, Color color2)
		{
			int count = this.LineVertices.Count;
			this.LineVertices.Add(new VertexPositionColor(p1, color1));
			this.LineVertices.Add(new VertexPositionColor(p2, color2));
			this.LineIndices.Add((int)((ushort)count));
			this.LineIndices.Add((int)((ushort)(count + 1)));
		}

		// Token: 0x06000B90 RID: 2960 RVA: 0x0003AA34 File Offset: 0x00038C34
		public void QueueLineStrip(IEnumerable<Vector3> points, Color color)
		{
			int count = this.LineVertices.Count;
			int num = 0;
			foreach (Vector3 point in points)
			{
				this.LineVertices.Add(new VertexPositionColor(point, color));
				num++;
			}
			for (int i = 0; i < num - 1; i++)
			{
				this.LineIndices.Add((int)((ushort)(count + i)));
				this.LineIndices.Add((int)((ushort)(count + i + 1)));
			}
		}

		// Token: 0x06000B91 RID: 2961 RVA: 0x0003AAE0 File Offset: 0x00038CE0
		public void QueueTriangle(Vector3 p1, Vector3 p2, Vector3 p3, Color color)
		{
			int count = this.TriangleVertices.Count;
			this.TriangleVertices.Add(new VertexPositionColor(p1, color));
			this.TriangleVertices.Add(new VertexPositionColor(p2, color));
			this.TriangleVertices.Add(new VertexPositionColor(p3, color));
			this.TriangleIndices.Add((int)((ushort)count));
			this.TriangleIndices.Add((int)((ushort)(count + 1)));
			this.TriangleIndices.Add((int)((ushort)(count + 2)));
		}

		// Token: 0x06000B92 RID: 2962 RVA: 0x0003AB64 File Offset: 0x00038D64
		public void QueueTriangle(Vector3 p1, Vector3 p2, Vector3 p3, Color color1, Color color2, Color color3)
		{
			int count = this.TriangleVertices.Count;
			this.TriangleVertices.Add(new VertexPositionColor(p1, color1));
			this.TriangleVertices.Add(new VertexPositionColor(p2, color2));
			this.TriangleVertices.Add(new VertexPositionColor(p3, color3));
			this.TriangleIndices.Add((int)((ushort)count));
			this.TriangleIndices.Add((int)((ushort)(count + 1)));
			this.TriangleIndices.Add((int)((ushort)(count + 2)));
		}

		// Token: 0x06000B93 RID: 2963 RVA: 0x0003ABE8 File Offset: 0x00038DE8
		public void QueueQuad(Vector3 p1, Vector3 p2, Vector3 p3, Vector3 p4, Color color)
		{
			int count = this.TriangleVertices.Count;
			this.TriangleVertices.Add(new VertexPositionColor(p1, color));
			this.TriangleVertices.Add(new VertexPositionColor(p2, color));
			this.TriangleVertices.Add(new VertexPositionColor(p3, color));
			this.TriangleVertices.Add(new VertexPositionColor(p4, color));
			this.TriangleIndices.Add((int)((ushort)count));
			this.TriangleIndices.Add((int)((ushort)(count + 1)));
			this.TriangleIndices.Add((int)((ushort)(count + 2)));
			this.TriangleIndices.Add((int)((ushort)(count + 2)));
			this.TriangleIndices.Add((int)((ushort)(count + 3)));
			this.TriangleIndices.Add((int)((ushort)count));
		}

		// Token: 0x06000B94 RID: 2964 RVA: 0x0003ACB0 File Offset: 0x00038EB0
		public void QueueBoundingBox(BoundingBox boundingBox, Color color)
		{
			this.QueueLine(new Vector3(boundingBox.Min.X, boundingBox.Min.Y, boundingBox.Min.Z), new Vector3(boundingBox.Max.X, boundingBox.Min.Y, boundingBox.Min.Z), color);
			this.QueueLine(new Vector3(boundingBox.Max.X, boundingBox.Min.Y, boundingBox.Min.Z), new Vector3(boundingBox.Max.X, boundingBox.Max.Y, boundingBox.Min.Z), color);
			this.QueueLine(new Vector3(boundingBox.Max.X, boundingBox.Max.Y, boundingBox.Min.Z), new Vector3(boundingBox.Min.X, boundingBox.Max.Y, boundingBox.Min.Z), color);
			this.QueueLine(new Vector3(boundingBox.Min.X, boundingBox.Max.Y, boundingBox.Min.Z), new Vector3(boundingBox.Min.X, boundingBox.Min.Y, boundingBox.Min.Z), color);
			this.QueueLine(new Vector3(boundingBox.Min.X, boundingBox.Min.Y, boundingBox.Max.Z), new Vector3(boundingBox.Max.X, boundingBox.Min.Y, boundingBox.Max.Z), color);
			this.QueueLine(new Vector3(boundingBox.Max.X, boundingBox.Min.Y, boundingBox.Max.Z), new Vector3(boundingBox.Max.X, boundingBox.Max.Y, boundingBox.Max.Z), color);
			this.QueueLine(new Vector3(boundingBox.Max.X, boundingBox.Max.Y, boundingBox.Max.Z), new Vector3(boundingBox.Min.X, boundingBox.Max.Y, boundingBox.Max.Z), color);
			this.QueueLine(new Vector3(boundingBox.Min.X, boundingBox.Max.Y, boundingBox.Max.Z), new Vector3(boundingBox.Min.X, boundingBox.Min.Y, boundingBox.Max.Z), color);
			this.QueueLine(new Vector3(boundingBox.Min.X, boundingBox.Min.Y, boundingBox.Min.Z), new Vector3(boundingBox.Min.X, boundingBox.Min.Y, boundingBox.Max.Z), color);
			this.QueueLine(new Vector3(boundingBox.Min.X, boundingBox.Max.Y, boundingBox.Min.Z), new Vector3(boundingBox.Min.X, boundingBox.Max.Y, boundingBox.Max.Z), color);
			this.QueueLine(new Vector3(boundingBox.Max.X, boundingBox.Max.Y, boundingBox.Min.Z), new Vector3(boundingBox.Max.X, boundingBox.Max.Y, boundingBox.Max.Z), color);
			this.QueueLine(new Vector3(boundingBox.Max.X, boundingBox.Min.Y, boundingBox.Min.Z), new Vector3(boundingBox.Max.X, boundingBox.Min.Y, boundingBox.Max.Z), color);
		}

		// Token: 0x06000B95 RID: 2965 RVA: 0x0003B0F8 File Offset: 0x000392F8
		public void QueueBoundingFrustum(BoundingFrustum boundingFrustum, Color color)
		{
			Vector3[] array = boundingFrustum.FindCorners();
			this.QueueLine(array[0], array[1], color);
			this.QueueLine(array[1], array[2], color);
			this.QueueLine(array[2], array[3], color);
			this.QueueLine(array[3], array[0], color);
			this.QueueLine(array[4], array[5], color);
			this.QueueLine(array[5], array[6], color);
			this.QueueLine(array[6], array[7], color);
			this.QueueLine(array[7], array[4], color);
			this.QueueLine(array[0], array[4], color);
			this.QueueLine(array[1], array[5], color);
			this.QueueLine(array[2], array[6], color);
			this.QueueLine(array[3], array[7], color);
		}

		// Token: 0x06000B96 RID: 2966 RVA: 0x0003B218 File Offset: 0x00039418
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
				Vector3.Transform(ref array[i].Position, ref matrix, out array[i].Position);
			}
		}

		// Token: 0x06000B97 RID: 2967 RVA: 0x0003B27C File Offset: 0x0003947C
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
				Vector3.Transform(ref array[i].Position, ref matrix, out array[i].Position);
			}
		}
	}
}
