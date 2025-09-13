using System;
using System.Collections.Generic;
using Engine;
using Engine.Graphics;

namespace Game
{
	// Token: 0x02000145 RID: 325
	public static class BevelledShapeRenderer
	{
		// Token: 0x06000653 RID: 1619 RVA: 0x00024A4C File Offset: 0x00022C4C
		public static void QueueShape(FlatBatch2D batch, IEnumerable<BevelledShapeRenderer.Point> points, float pixelsPerUnit, float antialiasSize, float bevelSize, bool flatShading, Color centerColor, Color bevelColor, float directional, float ambient)
		{
			if ((bevelColor == Color.Transparent || bevelSize == 0f) && centerColor == Color.Transparent)
			{
				return;
			}
			BevelledShapeRenderer.TmpPoints.Count = 0;
			BevelledShapeRenderer.TmpPoints.AddRange(points);
			BevelledShapeRenderer.TmpPositions.Count = 0;
			BevelledShapeRenderer.RoundCorners(BevelledShapeRenderer.TmpPoints, true, pixelsPerUnit, MathUtils.Abs(bevelSize), BevelledShapeRenderer.TmpPositions);
			BevelledShapeRenderer.RemoveDuplicates(BevelledShapeRenderer.TmpPositions);
			BevelledShapeRenderer.TmpNormals.Count = 0;
			PathRenderer.GeneratePathNormals(BevelledShapeRenderer.TmpPositions, null, true, BevelledShapeRenderer.TmpNormals);
			if (bevelColor != Color.Transparent && bevelSize != 0f)
			{
				float num = MathUtils.Abs(bevelSize);
				Vector2 directionToLight = Vector2.Normalize((bevelSize > 0f) ? new Vector2(-1f, -2f) : (-new Vector2(-1f, -2f)));
				BevelledShapeRenderer.TmpPathPoints.Count = 0;
				BevelledShapeRenderer.GeneratePathPoints(BevelledShapeRenderer.TmpPositions, 0f, 0f, 0f, num, bevelColor, bevelColor, bevelColor, bevelColor, 0f, float.PositiveInfinity, BevelledShapeRenderer.TmpPathPoints);
				BevelledShapeRenderer.LightPoints(BevelledShapeRenderer.TmpPathPoints, true, flatShading, directionToLight, directional, ambient);
				PathRenderer.QueuePath(batch, BevelledShapeRenderer.TmpPathPoints, BevelledShapeRenderer.TmpNormals, null, true, flatShading, 0f);
				BevelledShapeRenderer.TmpPositions2.Count = 0;
				for (int i = 0; i < BevelledShapeRenderer.TmpNormals.Count; i++)
				{
					BevelledShapeRenderer.TmpPositions2.Add(BevelledShapeRenderer.TmpPathPoints[i].Position + BevelledShapeRenderer.TmpNormals[i] * num);
				}
				BevelledShapeRenderer.TmpIndices.Count = 0;
				BevelledShapeRenderer.Triangulate(BevelledShapeRenderer.TmpPositions2, BevelledShapeRenderer.TmpIndices);
				int count = batch.TriangleVertices.Count;
				for (int j = 0; j < BevelledShapeRenderer.TmpPositions2.Count; j++)
				{
					batch.TriangleVertices.Add(new VertexPositionColor(new Vector3(BevelledShapeRenderer.TmpPositions2[j], 0f), centerColor));
				}
				for (int k = 0; k < BevelledShapeRenderer.TmpIndices.Count; k++)
				{
					batch.TriangleIndices.Add((int)((ushort)((int)BevelledShapeRenderer.TmpIndices[k] + count)));
				}
				if (antialiasSize > 0f)
				{
					BevelledShapeRenderer.TmpPathPoints.Count = 0;
					float outerRadiusR = num + antialiasSize;
					BevelledShapeRenderer.GeneratePathPoints(BevelledShapeRenderer.TmpPositions, 0f, num, 0f, outerRadiusR, bevelColor, bevelColor, Color.Transparent, Color.Transparent, 0f, float.PositiveInfinity, BevelledShapeRenderer.TmpPathPoints);
					BevelledShapeRenderer.LightPoints(BevelledShapeRenderer.TmpPathPoints, true, flatShading, directionToLight, directional, ambient);
					PathRenderer.QueuePath(batch, BevelledShapeRenderer.TmpPathPoints, BevelledShapeRenderer.TmpNormals, null, true, flatShading, 0f);
					BevelledShapeRenderer.TmpPathPoints.Count = 0;
					BevelledShapeRenderer.GeneratePathPoints(BevelledShapeRenderer.TmpPositions, 0f, 0f, antialiasSize, 0f, bevelColor, bevelColor, Color.Transparent, Color.Transparent, 0f, float.PositiveInfinity, BevelledShapeRenderer.TmpPathPoints);
					BevelledShapeRenderer.LightPoints(BevelledShapeRenderer.TmpPathPoints, true, flatShading, directionToLight, directional, ambient);
					PathRenderer.QueuePath(batch, BevelledShapeRenderer.TmpPathPoints, BevelledShapeRenderer.TmpNormals, null, true, flatShading, 0f);
					return;
				}
			}
			else if (centerColor != Color.Transparent)
			{
				BevelledShapeRenderer.TmpIndices.Count = 0;
				BevelledShapeRenderer.Triangulate(BevelledShapeRenderer.TmpPositions, BevelledShapeRenderer.TmpIndices);
				int count2 = batch.TriangleVertices.Count;
				for (int l = 0; l < BevelledShapeRenderer.TmpPositions.Count; l++)
				{
					batch.TriangleVertices.Add(new VertexPositionColor(new Vector3(BevelledShapeRenderer.TmpPositions[l], 0f), centerColor));
				}
				for (int m = 0; m < BevelledShapeRenderer.TmpIndices.Count; m++)
				{
					batch.TriangleIndices.Add((int)((ushort)((int)BevelledShapeRenderer.TmpIndices[m] + count2)));
				}
				if (antialiasSize > 0f)
				{
					BevelledShapeRenderer.TmpPathPoints.Count = 0;
					BevelledShapeRenderer.GeneratePathPoints(BevelledShapeRenderer.TmpPositions, 0f, 0f, antialiasSize, 0f, centerColor, centerColor, Color.Transparent, Color.Transparent, 0f, float.PositiveInfinity, BevelledShapeRenderer.TmpPathPoints);
					PathRenderer.QueuePath(batch, BevelledShapeRenderer.TmpPathPoints, BevelledShapeRenderer.TmpNormals, null, true, flatShading, 0f);
				}
			}
		}

		// Token: 0x06000654 RID: 1620 RVA: 0x00024E80 File Offset: 0x00023080
		public static void QueueShapeShadow(FlatBatch2D batch, IEnumerable<BevelledShapeRenderer.Point> points, float pixelsPerUnit, float shadowSize, Color shadowColor)
		{
			BevelledShapeRenderer.TmpPoints.Count = 0;
			BevelledShapeRenderer.TmpPoints.AddRange(points);
			BevelledShapeRenderer.TmpPositions.Count = 0;
			BevelledShapeRenderer.RoundCorners(BevelledShapeRenderer.TmpPoints, true, pixelsPerUnit, shadowSize, BevelledShapeRenderer.TmpPositions);
			BevelledShapeRenderer.RemoveDuplicates(BevelledShapeRenderer.TmpPositions);
			BevelledShapeRenderer.TmpNormals.Count = 0;
			PathRenderer.GeneratePathNormals(BevelledShapeRenderer.TmpPositions, null, true, BevelledShapeRenderer.TmpNormals);
			BevelledShapeRenderer.TmpPathPoints.Count = 0;
			BevelledShapeRenderer.GeneratePathPoints(BevelledShapeRenderer.TmpPositions, 0f, 0f, shadowSize, 0f, shadowColor, Color.Transparent, Color.Transparent, Color.Transparent, 0f, float.PositiveInfinity, BevelledShapeRenderer.TmpPathPoints);
			PathRenderer.QueuePath(batch, BevelledShapeRenderer.TmpPathPoints, BevelledShapeRenderer.TmpNormals, null, true, true, 0f);
			BevelledShapeRenderer.TmpIndices.Count = 0;
			BevelledShapeRenderer.Triangulate(BevelledShapeRenderer.TmpPositions, BevelledShapeRenderer.TmpIndices);
			int count = batch.TriangleVertices.Count;
			for (int i = 0; i < BevelledShapeRenderer.TmpPositions.Count; i++)
			{
				batch.TriangleVertices.Add(new VertexPositionColor(new Vector3(BevelledShapeRenderer.TmpPositions[i], 0f), shadowColor));
			}
			for (int j = 0; j < BevelledShapeRenderer.TmpIndices.Count; j++)
			{
				batch.TriangleIndices.Add((int)((ushort)((int)BevelledShapeRenderer.TmpIndices[j] + count)));
			}
		}

		// Token: 0x06000655 RID: 1621 RVA: 0x00024FD4 File Offset: 0x000231D4
		public static void QueueShape(TexturedBatch2D batch, IEnumerable<BevelledShapeRenderer.Point> points, Vector2 textureScale, Vector2 textureOffset, float pixelsPerUnit, float antialiasSize, float bevelSize, bool flatShading, Color centerColor, Color bevelColor, float directional, float ambient)
		{
			BevelledShapeRenderer.TmpBatch.Clear();
			BevelledShapeRenderer.QueueShape(BevelledShapeRenderer.TmpBatch, points, pixelsPerUnit, antialiasSize, bevelSize, flatShading, centerColor, bevelColor, directional, ambient);
			Vector2 vector = new Vector2
			{
				X = 1f,
				Y = 1f
			} / (textureScale * new Vector2((float)batch.Texture.Width, (float)batch.Texture.Height));
			int count = batch.TriangleVertices.Count;
			foreach (VertexPositionColor triangleVertex in BevelledShapeRenderer.TmpBatch.TriangleVertices)
			{
				DynamicArray<VertexPositionColorTexture> triangleVertices = batch.TriangleVertices;
				VertexPositionColorTexture item = new VertexPositionColorTexture
				{
					Position = triangleVertex.Position,
					Color = triangleVertex.Color
				};
				Vector3 position = triangleVertex.Position;
				item.TexCoord = position.XY * vector + textureOffset;
				triangleVertices.Add(item);
			}
			foreach (int num in BevelledShapeRenderer.TmpBatch.TriangleIndices)
			{
				ushort triangleIndex = (ushort)num;
				batch.TriangleIndices.Add((int)((ushort)((int)triangleIndex + count)));
			}
		}

		// Token: 0x06000656 RID: 1622 RVA: 0x00025150 File Offset: 0x00023350
		public static void QueueQuad(FlatBatch2D batch, Vector2 p1, Vector2 p2, float pixelsPerUnit, float antialiasSize, float bevelSize, float roundingRadius, int roundingCount, bool flatShading, Color centerColor, Color bevelColor, float directional, float ambient)
		{
			BevelledShapeRenderer.TmpQuadPoints.Count = 0;
			BevelledShapeRenderer.TmpQuadPoints.Add(new BevelledShapeRenderer.Point
			{
				Position = new Vector2(p1.X, p1.Y),
				RoundingRadius = roundingRadius,
				RoundingCount = roundingCount
			});
			BevelledShapeRenderer.TmpQuadPoints.Add(new BevelledShapeRenderer.Point
			{
				Position = new Vector2(p2.X, p1.Y),
				RoundingRadius = roundingRadius,
				RoundingCount = roundingCount
			});
			BevelledShapeRenderer.TmpQuadPoints.Add(new BevelledShapeRenderer.Point
			{
				Position = new Vector2(p2.X, p2.Y),
				RoundingRadius = roundingRadius,
				RoundingCount = roundingCount
			});
			BevelledShapeRenderer.TmpQuadPoints.Add(new BevelledShapeRenderer.Point
			{
				Position = new Vector2(p1.X, p2.Y),
				RoundingRadius = roundingRadius,
				RoundingCount = roundingCount
			});
			BevelledShapeRenderer.QueueShape(batch, BevelledShapeRenderer.TmpQuadPoints, pixelsPerUnit, antialiasSize, bevelSize, flatShading, centerColor, bevelColor, directional, ambient);
		}

		// Token: 0x06000657 RID: 1623 RVA: 0x00025278 File Offset: 0x00023478
		public static void QueueQuad(TexturedBatch2D batch, Vector2 p1, Vector2 p2, Vector2 textureScale, Vector2 textureOffset, float pixelsPerUnit, float antialiasSize, float bevelSize, float roundingRadius, int roundingCount, bool flatShading, Color centerColor, Color bevelColor, float directional, float ambient)
		{
			BevelledShapeRenderer.TmpQuadPoints.Count = 0;
			BevelledShapeRenderer.TmpQuadPoints.Add(new BevelledShapeRenderer.Point
			{
				Position = new Vector2(p1.X, p1.Y),
				RoundingRadius = roundingRadius,
				RoundingCount = roundingCount
			});
			BevelledShapeRenderer.TmpQuadPoints.Add(new BevelledShapeRenderer.Point
			{
				Position = new Vector2(p2.X, p1.Y),
				RoundingRadius = roundingRadius,
				RoundingCount = roundingCount
			});
			BevelledShapeRenderer.TmpQuadPoints.Add(new BevelledShapeRenderer.Point
			{
				Position = new Vector2(p2.X, p2.Y),
				RoundingRadius = roundingRadius,
				RoundingCount = roundingCount
			});
			BevelledShapeRenderer.TmpQuadPoints.Add(new BevelledShapeRenderer.Point
			{
				Position = new Vector2(p1.X, p2.Y),
				RoundingRadius = roundingRadius,
				RoundingCount = roundingCount
			});
			BevelledShapeRenderer.QueueShape(batch, BevelledShapeRenderer.TmpQuadPoints, textureScale, textureOffset, pixelsPerUnit, antialiasSize, bevelSize, flatShading, centerColor, bevelColor, directional, ambient);
		}

		// Token: 0x06000658 RID: 1624 RVA: 0x000253A4 File Offset: 0x000235A4
		public static void RemoveDuplicates(DynamicArray<Vector2> positions)
		{
			int count = 0;
			Vector2? vector = null;
			for (int i = 0; i < positions.Count; i++)
			{
				Vector2 value = positions[i];
				if (value != vector)
				{
					positions[count++] = value;
					vector = new Vector2?(value);
				}
			}
			positions.Count = count;
		}

		// Token: 0x06000659 RID: 1625 RVA: 0x00025414 File Offset: 0x00023614
		public static void Triangulate(DynamicArray<Vector2> source, DynamicArray<ushort> destination)
		{
			BevelledShapeRenderer.TmpIndicesTriangulation.Count = source.Count;
			for (int i = 0; i < source.Count; i++)
			{
				BevelledShapeRenderer.TmpIndicesTriangulation.Array[i] = (ushort)i;
			}
			for (;;)
			{
				IL_2F:
				for (int num = BevelledShapeRenderer.TmpIndicesTriangulation.Count - 1; num >= 3; num--)
				{
					ushort num2 = BevelledShapeRenderer.TmpIndicesTriangulation[(num - 1 + BevelledShapeRenderer.TmpIndicesTriangulation.Count) % BevelledShapeRenderer.TmpIndicesTriangulation.Count];
					ushort num3 = BevelledShapeRenderer.TmpIndicesTriangulation[num];
					ushort num4 = BevelledShapeRenderer.TmpIndicesTriangulation[(num + 1) % BevelledShapeRenderer.TmpIndicesTriangulation.Count];
					Vector2 vector = source[(int)num2];
					Vector2 vector2 = source[(int)num3];
					Vector2 vector3 = source[(int)num4];
					if (Vector2.Cross(vector2 - vector, vector3 - vector2) >= 0f)
					{
						destination.Add(num2);
						destination.Add(num3);
						destination.Add(num4);
						BevelledShapeRenderer.TmpIndicesTriangulation.RemoveAt(num);
						goto IL_2F;
					}
				}
				break;
			}
			if (BevelledShapeRenderer.TmpIndicesTriangulation.Count == 3)
			{
				destination.AddRange(BevelledShapeRenderer.TmpIndicesTriangulation);
			}
		}

		// Token: 0x0600065A RID: 1626 RVA: 0x00025530 File Offset: 0x00023730
		private static void LightPoints(DynamicArray<PathRenderer.Point> points, bool loop, bool flatShading, Vector2 directionToLight, float directional, float ambient)
		{
			if (flatShading)
			{
				for (int i = 0; i < points.Count; i++)
				{
					int index = i;
					int index2 = loop ? ((i + 1) % points.Count) : MathUtils.Min(i + 1, points.Count - 1);
					PathRenderer.Point value = points[index];
					Vector2 v = -Vector2.Perpendicular(Vector2.Normalize(points[index2].Position - value.Position));
					float num = directional * Vector2.Dot(v, directionToLight);
					Color color = new Color(new Vector3(num + ambient));
					value.InnerColorL *= color;
					value.InnerColorR *= color;
					value.OuterColorL *= color;
					value.OuterColorR *= color;
					points[index] = value;
				}
				return;
			}
			for (int j = 0; j < points.Count; j++)
			{
				int index3 = loop ? ((j - 1 + points.Count) % points.Count) : MathUtils.Max(j - 1, 0);
				int index4 = j;
				int index5 = loop ? ((j + 1) % points.Count) : MathUtils.Min(j + 1, points.Count - 1);
				PathRenderer.Point point = points[index3];
				PathRenderer.Point value2 = points[index4];
				PathRenderer.Point point2 = points[index5];
				Vector2 obj = (value2.Position != point.Position) ? Vector2.Normalize(value2.Position - point.Position) : Vector2.Zero;
				Vector2 vector = (point2.Position != value2.Position) ? Vector2.Normalize(point2.Position - value2.Position) : Vector2.Zero;
				Vector2 v2 = -Vector2.Perpendicular(Vector2.Normalize(obj + vector));
				Color color2 = new Color(new Vector3(directional * Vector2.Dot(v2, directionToLight) + ambient));
				value2.InnerColorL *= color2;
				value2.InnerColorR *= color2;
				value2.OuterColorL *= color2;
				value2.OuterColorR *= color2;
				points[index4] = value2;
			}
		}

		// Token: 0x0600065B RID: 1627 RVA: 0x000257C8 File Offset: 0x000239C8
		private static void GeneratePathPoints(DynamicArray<Vector2> positions, float innerRadiusL, float innerRadiusR, float outerRadiusL, float outerRadiusR, Color innerColorL, Color innerColorR, Color outerColorL, Color outerColorR, float lengthScale, float miterLimit, DynamicArray<PathRenderer.Point> result)
		{
			foreach (Vector2 position in positions)
			{
				result.Add(new PathRenderer.Point
				{
					Position = position,
					InnerRadiusL = innerRadiusL,
					InnerRadiusR = innerRadiusR,
					OuterRadiusL = outerRadiusL,
					OuterRadiusR = outerRadiusR,
					InnerColorL = innerColorL,
					InnerColorR = innerColorR,
					OuterColorL = outerColorL,
					OuterColorR = outerColorR,
					LengthScale = lengthScale,
					MiterLimit = miterLimit
				});
			}
		}

		// Token: 0x0600065C RID: 1628 RVA: 0x00025880 File Offset: 0x00023A80
		public static void RoundCorners(DynamicArray<BevelledShapeRenderer.Point> points, bool loop, float pixelsPerUnit, float bevelSize, DynamicArray<Vector2> result)
		{
			int num = loop ? points.Count : (points.Count - 2);
			for (int i = 0; i < num; i++)
			{
				BevelledShapeRenderer.Point point = points[i];
				BevelledShapeRenderer.Point point2 = points[(i + 1) % points.Count];
				BevelledShapeRenderer.Point point3 = points[(i + 2) % points.Count];
				BevelledShapeRenderer.RoundCorner(point.Position, point2.Position, point3.Position, point2.RoundingRadius, point2.RoundingCount, pixelsPerUnit, bevelSize, result);
			}
		}

		// Token: 0x0600065D RID: 1629 RVA: 0x00025900 File Offset: 0x00023B00
		public static void RoundCorner(Vector2 p0, Vector2 p1, Vector2 p2, float radius, int count, float pixelsPerUnit, float bevelSize, DynamicArray<Vector2> result)
		{
			Vector2 vector = p0 - p1;
			Vector2 vector2 = p2 - p1;
			float num = vector.Length();
			float num2 = vector2.Length();
			float num3 = MathUtils.Min(num * 0.49f, num2 * 0.49f, radius);
			if (num3 > 0f)
			{
				Vector2 vector3 = vector / num;
				Vector2 vector4 = vector2 / num2;
				Vector2 vector5 = p1 + vector3 * num3;
				Vector2 vector6 = p1 + vector4 * num3;
				Vector2 v = p1 - vector5;
				Vector2 v2 = p1 - vector6;
				Line2 i = new Line2(vector5, vector5 + Vector2.Perpendicular(v));
				Line2 l2 = new Line2(vector6, vector6 + Vector2.Perpendicular(v2));
				Vector2? vector7 = Line2.Intersection(i, l2);
				if (vector7 != null)
				{
					float num4 = Vector2.Distance(vector7.Value, vector5);
					if (count < 0)
					{
						float num5 = 0.25f;
						float num6 = (num4 + bevelSize) * pixelsPerUnit;
						float num7 = MathUtils.Acos(1f - num5 / num6);
						count = ((!float.IsNaN(num7)) ? ((int)MathUtils.Clamp(MathUtils.Ceiling((3.1415927f / num7 - 4f) / 4f), 0f, 50f)) : 0);
					}
					float num8 = Vector2.Angle(vector5 - vector7.Value, Vector2.UnitY);
					float num9 = MathUtils.NormalizeAngle(Vector2.Angle(vector6 - vector7.Value, Vector2.UnitY) - num8);
					result.Add(vector5);
					for (int j = 1; j <= count; j++)
					{
						float x = num8 + num9 * (float)j / (float)(count + 1);
						Vector2 item = vector7.Value + new Vector2(num4 * MathUtils.Sin(x), num4 * MathUtils.Cos(x));
						result.Add(item);
					}
					result.Add(vector6);
					return;
				}
			}
			result.Add(p1);
		}

		// Token: 0x040002FB RID: 763
		public static FlatBatch2D TmpBatch = new FlatBatch2D();

		// Token: 0x040002FC RID: 764
		public static DynamicArray<BevelledShapeRenderer.Point> TmpQuadPoints = new DynamicArray<BevelledShapeRenderer.Point>();

		// Token: 0x040002FD RID: 765
		public static DynamicArray<BevelledShapeRenderer.Point> TmpPoints = new DynamicArray<BevelledShapeRenderer.Point>();

		// Token: 0x040002FE RID: 766
		public static DynamicArray<Vector2> TmpPositions = new DynamicArray<Vector2>();

		// Token: 0x040002FF RID: 767
		public static DynamicArray<Vector2> TmpPositions2 = new DynamicArray<Vector2>();

		// Token: 0x04000300 RID: 768
		public static DynamicArray<Vector2> TmpNormals = new DynamicArray<Vector2>();

		// Token: 0x04000301 RID: 769
		public static DynamicArray<ushort> TmpIndices = new DynamicArray<ushort>();

		// Token: 0x04000302 RID: 770
		public static DynamicArray<ushort> TmpIndicesTriangulation = new DynamicArray<ushort>();

		// Token: 0x04000303 RID: 771
		private static DynamicArray<PathRenderer.Point> TmpPathPoints = new DynamicArray<PathRenderer.Point>();

		// Token: 0x02000513 RID: 1299
		public struct Point : IEquatable<BevelledShapeRenderer.Point>
		{
			// Token: 0x06002B91 RID: 11153 RVA: 0x001589A1 File Offset: 0x00156BA1
			public bool Equals(BevelledShapeRenderer.Point other)
			{
				return this.Position == other.Position && this.RoundingRadius == other.RoundingRadius && this.RoundingCount == other.RoundingCount;
			}

			// Token: 0x04001D2F RID: 7471
			public Vector2 Position;

			// Token: 0x04001D30 RID: 7472
			public float RoundingRadius;

			// Token: 0x04001D31 RID: 7473
			public int RoundingCount;
		}
	}
}
