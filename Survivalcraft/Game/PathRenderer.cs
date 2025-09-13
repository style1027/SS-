using System;
using Engine;
using Engine.Graphics;

namespace Game
{
	// Token: 0x0200014E RID: 334
	internal static class PathRenderer
	{
		// Token: 0x0600067A RID: 1658 RVA: 0x000265AC File Offset: 0x000247AC
		public static int TrimPathStart(DynamicArray<Vector2> positions, BoundingRectangle rectangle)
		{
			int count = positions.Count;
			int num = -1;
			for (int i = 0; i < positions.Count; i++)
			{
				if (!rectangle.Contains(positions[i]))
				{
					num = i;
					break;
				}
			}
			if (num < 0)
			{
				positions.Count = 0;
			}
			else if (num > 0)
			{
				positions.RemoveRange(0, num - 1);
				Ray2 ray = new Ray2(positions[1], Vector2.Normalize(positions[0] - positions[1]));
				float valueOrDefault = ray.Intersection(rectangle).GetValueOrDefault();
				positions[0] = ray.Position + ray.Direction * valueOrDefault;
			}
			return count - positions.Count;
		}

		// Token: 0x0600067B RID: 1659 RVA: 0x00026664 File Offset: 0x00024864
		public static int TrimPathEnd(DynamicArray<Vector2> positions, BoundingRectangle rectangle)
		{
			positions.Reverse();
			int result = PathRenderer.TrimPathStart(positions, rectangle);
			positions.Reverse();
			return result;
		}

		// Token: 0x0600067C RID: 1660 RVA: 0x00026688 File Offset: 0x00024888
		public static int TrimPathStart(DynamicArray<Vector2> positions, BoundingCircle circle)
		{
			int count = positions.Count;
			int num = -1;
			for (int i = 0; i < positions.Count; i++)
			{
				if (!circle.Contains(positions[i]))
				{
					num = i;
					break;
				}
			}
			if (num < 0)
			{
				positions.Count = 0;
			}
			else if (num > 0)
			{
				positions.RemoveRange(0, num - 1);
				Ray2 ray = new Ray2(positions[1], Vector2.Normalize(positions[0] - positions[1]));
				float valueOrDefault = ray.Intersection(circle).GetValueOrDefault();
				positions[0] = ray.Position + ray.Direction * valueOrDefault;
			}
			return count - positions.Count;
		}

		// Token: 0x0600067D RID: 1661 RVA: 0x00026740 File Offset: 0x00024940
		public static int TrimPathEnd(DynamicArray<Vector2> positions, BoundingCircle circle)
		{
			positions.Reverse();
			int result = PathRenderer.TrimPathStart(positions, circle);
			positions.Reverse();
			return result;
		}

		// Token: 0x0600067E RID: 1662 RVA: 0x00026764 File Offset: 0x00024964
		public static void GeneratePathNormals(DynamicArray<Vector2> positions, DynamicArray<bool> visibility, bool loop, DynamicArray<Vector2> normals)
		{
			if (positions.Count == 0)
			{
				return;
			}
			Vector2[] array = positions.Array;
			bool[] array2 = (visibility != null) ? visibility.Array : null;
			if (array2 != null)
			{
				if (loop)
				{
					for (int i = 0; i < positions.Count; i++)
					{
						int num = (i - 1 + positions.Count) % positions.Count;
						int num2 = i;
						int num3 = (i + 1) % positions.Count;
						normals.Add((array2[num] || array2[num2]) ? PathRenderer.Normal2(array[num2] - array[num], array[num3] - array[num2]) : default(Vector2));
					}
					return;
				}
				normals.Add(array2[0] ? PathRenderer.Normal1(array[1] - array[0]) : default(Vector2));
				for (int j = 1; j < positions.Count - 1; j++)
				{
					normals.Add((array2[j - 1] || array2[j]) ? PathRenderer.Normal2(array[j] - array[j - 1], array[j + 1] - array[j]) : default(Vector2));
				}
				if (positions.Count >= 2)
				{
					normals.Add(array2[positions.Count - 2] ? PathRenderer.Normal1(array[positions.Count - 1] - array[positions.Count - 2]) : default(Vector2));
					return;
				}
			}
			else
			{
				if (loop)
				{
					for (int k = 0; k < positions.Count; k++)
					{
						int num4 = (k - 1 + positions.Count) % positions.Count;
						int num5 = k;
						int num6 = (k + 1) % positions.Count;
						normals.Add(PathRenderer.Normal2(array[num5] - array[num4], array[num6] - array[num5]));
					}
					return;
				}
				normals.Add(PathRenderer.Normal1(array[1] - array[0]));
				for (int l = 1; l < positions.Count - 1; l++)
				{
					normals.Add(PathRenderer.Normal2(array[l] - array[l - 1], array[l + 1] - array[l]));
				}
				if (positions.Count >= 2)
				{
					normals.Add(PathRenderer.Normal1(array[positions.Count - 1] - array[positions.Count - 2]));
				}
			}
		}

		// Token: 0x0600067F RID: 1663 RVA: 0x00026A18 File Offset: 0x00024C18
		public static void QueuePath(FlatBatch2D batch, DynamicArray<PathRenderer.Point> points, DynamicArray<bool> visibility, bool loop, bool flatShading, float depth = 0f)
		{
			PathRenderer.TmpPositions.Count = 0;
			foreach (PathRenderer.Point point in points)
			{
				PathRenderer.TmpPositions.Add(point.Position);
			}
			PathRenderer.TmpNormals.Count = 0;
			PathRenderer.GeneratePathNormals(PathRenderer.TmpPositions, visibility, loop, PathRenderer.TmpNormals);
			PathRenderer.QueuePathInternal(batch, points, PathRenderer.TmpNormals, visibility, loop, flatShading, depth);
		}

		// Token: 0x06000680 RID: 1664 RVA: 0x00026AA8 File Offset: 0x00024CA8
		public static void QueuePath(FlatBatch2D batch, DynamicArray<PathRenderer.Point> points, DynamicArray<Vector2> normals, DynamicArray<bool> visibility, bool loop, bool flatShading, float depth = 0f)
		{
			PathRenderer.QueuePathInternal(batch, points, normals, visibility, loop, flatShading, depth);
		}

		// Token: 0x06000681 RID: 1665 RVA: 0x00026ABC File Offset: 0x00024CBC
		public static void QueuePath(FlatBatch2D batch, DynamicArray<Vector2> positions, DynamicArray<bool> visibility, bool loop, bool flatShading, float innerRadius, float outerRadius, Color innerColor, Color outerColor, float miterLimit, float depth = 0f)
		{
			PathRenderer.QueuePath(batch, positions, visibility, loop, flatShading, innerRadius, innerRadius, outerRadius, outerRadius, innerColor, innerColor, outerColor, outerColor, miterLimit, depth);
		}

		// Token: 0x06000682 RID: 1666 RVA: 0x00026AE8 File Offset: 0x00024CE8
		public static void QueuePath(FlatBatch2D batch, DynamicArray<Vector2> positions, DynamicArray<bool> visibility, bool loop, bool flatShading, float innerRadiusL, float innerRadiusR, float outerRadiusL, float outerRadiusR, Color innerColorL, Color innerColorR, Color outerColorL, Color outerColorR, float miterLimit, float depth = 0f)
		{
			PathRenderer.Point value = new PathRenderer.Point
			{
				InnerRadiusL = innerRadiusL,
				InnerRadiusR = innerRadiusR,
				OuterRadiusL = outerRadiusL,
				OuterRadiusR = outerRadiusR,
				InnerColorL = innerColorL,
				InnerColorR = innerColorR,
				OuterColorL = outerColorL,
				OuterColorR = outerColorR,
				MiterLimit = miterLimit
			};
			PathRenderer.TmpPoints.Count = positions.Count;
			for (int i = 0; i < positions.Count; i++)
			{
				value.Position = positions[i];
				PathRenderer.TmpPoints[i] = value;
			}
			PathRenderer.TmpNormals.Count = 0;
			PathRenderer.GeneratePathNormals(positions, visibility, loop, PathRenderer.TmpNormals);
			PathRenderer.QueuePathInternal(batch, PathRenderer.TmpPoints, PathRenderer.TmpNormals, visibility, loop, flatShading, depth);
		}

		// Token: 0x06000683 RID: 1667 RVA: 0x00026BBC File Offset: 0x00024DBC
		public static void QueuePath(TexturedBatch2D batch, DynamicArray<PathRenderer.Point> points, DynamicArray<bool> visibility, bool loop, bool flatShading, float lengthOffset, float depth = 0f)
		{
			PathRenderer.TmpPositions.Count = 0;
			foreach (PathRenderer.Point point in points)
			{
				PathRenderer.TmpPositions.Add(point.Position);
			}
			PathRenderer.TmpNormals.Count = 0;
			PathRenderer.GeneratePathNormals(PathRenderer.TmpPositions, visibility, loop, PathRenderer.TmpNormals);
			PathRenderer.QueuePathInternal(batch, points, PathRenderer.TmpNormals, visibility, loop, flatShading, lengthOffset, depth);
		}

		// Token: 0x06000684 RID: 1668 RVA: 0x00026C50 File Offset: 0x00024E50
		public static void QueuePath(TexturedBatch2D batch, DynamicArray<PathRenderer.Point> points, DynamicArray<Vector2> normals, DynamicArray<bool> visibility, bool loop, bool flatShading, float lengthOffset, float depth = 0f)
		{
			PathRenderer.QueuePathInternal(batch, points, normals, visibility, loop, flatShading, lengthOffset, depth);
		}

		// Token: 0x06000685 RID: 1669 RVA: 0x00026C64 File Offset: 0x00024E64
		public static void QueuePath(TexturedBatch2D batch, DynamicArray<Vector2> positions, DynamicArray<bool> visibility, bool loop, bool flatShading, float innerRadius, float outerRadius, Color innerColor, Color outerColor, float lengthScale, float lengthOffset, float miterLimit, float depth = 0f)
		{
			PathRenderer.QueuePath(batch, positions, visibility, loop, flatShading, innerRadius, innerRadius, outerRadius, outerRadius, innerColor, innerColor, outerColor, outerColor, lengthScale, lengthOffset, miterLimit, depth);
		}

		// Token: 0x06000686 RID: 1670 RVA: 0x00026C94 File Offset: 0x00024E94
		public static void QueuePath(TexturedBatch2D batch, DynamicArray<Vector2> positions, DynamicArray<bool> visibility, bool loop, bool flatShading, float innerRadiusL, float innerRadiusR, float outerRadiusL, float outerRadiusR, Color innerColorL, Color innerColorR, Color outerColorL, Color outerColorR, float lengthScale, float lengthOffset, float miterLimit, float depth = 0f)
		{
			PathRenderer.Point value = new PathRenderer.Point
			{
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
			};
			PathRenderer.TmpPoints.Count = positions.Count;
			for (int i = 0; i < positions.Count; i++)
			{
				value.Position = positions[i];
				PathRenderer.TmpPoints[i] = value;
			}
			PathRenderer.TmpNormals.Count = 0;
			PathRenderer.GeneratePathNormals(positions, visibility, loop, PathRenderer.TmpNormals);
			PathRenderer.QueuePathInternal(batch, PathRenderer.TmpPoints, PathRenderer.TmpNormals, visibility, loop, flatShading, lengthOffset, depth);
		}

		// Token: 0x06000687 RID: 1671 RVA: 0x00026D70 File Offset: 0x00024F70
		private static void QueuePathInternal(FlatBatch2D batch, DynamicArray<PathRenderer.Point> points, DynamicArray<Vector2> normals, DynamicArray<bool> visibility, bool loop, bool flatShading, float depth)
		{
			int num = loop ? normals.Count : (normals.Count - 1);
			for (int i = 0; i < num; i++)
			{
				if (visibility == null || visibility[i])
				{
					int index = i;
					int index2 = (i + 1) % normals.Count;
					PathRenderer.Point point = points[index];
					PathRenderer.Point point2 = points[index2];
					Vector2 position = point.Position;
					Vector2 position2 = point2.Position;
					Vector2 vector = normals[index];
					Vector2 vector2 = normals[index2];
					if (vector.LengthSquared() > point.MiterLimit)
					{
						vector = PathRenderer.Normal1(position2 - position);
					}
					if (vector2.LengthSquared() > point2.MiterLimit)
					{
						vector2 = PathRenderer.Normal1(position2 - position);
					}
					if (point.OuterRadiusL != 0f || point2.OuterRadiusL != 0f)
					{
						Vector2 vector3 = vector * (0f - point.InnerRadiusL);
						Vector2 vector4 = vector * (0f - point.OuterRadiusL);
						Vector2 vector5 = vector2 * (0f - point2.InnerRadiusL);
						Vector2 vector6 = vector2 * (0f - point2.OuterRadiusL);
						if (flatShading)
						{
							batch.QueueQuad(position + vector4, position + vector3, position2 + vector5, position2 + vector6, 0f, point.OuterColorR, point.InnerColorR, point.InnerColorR, point.OuterColorR);
						}
						else
						{
							batch.QueueQuad(position + vector4, position + vector3, position2 + vector5, position2 + vector6, 0f, point.OuterColorR, point.InnerColorR, point2.InnerColorR, point2.OuterColorR);
						}
					}
					if (point.OuterRadiusR != 0f || point2.OuterRadiusR != 0f)
					{
						Vector2 vector7 = vector * point.InnerRadiusR;
						Vector2 vector8 = vector * point.OuterRadiusR;
						Vector2 vector9 = vector2 * point2.InnerRadiusR;
						Vector2 vector10 = vector2 * point2.OuterRadiusR;
						if (flatShading)
						{
							batch.QueueQuad(position + vector8, position + vector7, position2 + vector9, position2 + vector10, 0f, point.OuterColorR, point.InnerColorR, point.InnerColorR, point.OuterColorR);
						}
						else
						{
							batch.QueueQuad(position + vector8, position + vector7, position2 + vector9, position2 + vector10, 0f, point.OuterColorR, point.InnerColorR, point2.InnerColorR, point2.OuterColorR);
						}
					}
				}
			}
		}

		// Token: 0x06000688 RID: 1672 RVA: 0x00027044 File Offset: 0x00025244
		private static void QueuePathInternal(TexturedBatch2D batch, DynamicArray<PathRenderer.Point> points, DynamicArray<Vector2> normals, DynamicArray<bool> visibility, bool loop, bool flatShading, float lengthOffset, float depth)
		{
			float num = lengthOffset;
			int num2 = loop ? normals.Count : (normals.Count - 1);
			for (int i = 0; i < num2; i++)
			{
				if (visibility == null || visibility[i])
				{
					int index = i;
					int index2 = (i + 1) % normals.Count;
					PathRenderer.Point point = points[index];
					PathRenderer.Point point2 = points[index2];
					Vector2 position = point.Position;
					Vector2 position2 = point2.Position;
					float num3 = 1f / point.LengthScale;
					Vector2 vector = position2 - position;
					float num4 = vector.Length();
					Vector2 v = vector / num4 * num3;
					Vector2 vector2 = normals[index];
					Vector2 vector3 = normals[index2];
					if (vector2.LengthSquared() > point.MiterLimit)
					{
						vector2 = PathRenderer.Normal1(position2 - position);
					}
					if (vector3.LengthSquared() > point2.MiterLimit)
					{
						vector3 = PathRenderer.Normal1(position2 - position);
					}
					Vector2 vector4 = new Vector2(num, 0.5f);
					num += num4 * num3;
					Vector2 vector5 = new Vector2(num, 0.5f);
					if (point.OuterRadiusL > 0f || point2.OuterRadiusL > 0f)
					{
						Vector2 vector6 = vector2 * (0f - point.InnerRadiusL);
						Vector2 vector7 = vector2 * (0f - point.OuterRadiusL);
						Vector2 vector8 = vector3 * (0f - point2.InnerRadiusL);
						Vector2 vector9 = vector3 * (0f - point2.OuterRadiusL);
						Vector2 vector10 = new Vector2(Vector2.Dot(vector6, v), -0.5f * point.InnerRadiusL / point.OuterRadiusL);
						Vector2 vector11 = new Vector2(Vector2.Dot(vector7, v), -0.5f);
						Vector2 vector12 = new Vector2(Vector2.Dot(vector8, v), -0.5f * point2.InnerRadiusL / point2.OuterRadiusL);
						Vector2 vector13 = new Vector2(Vector2.Dot(vector9, v), -0.5f);
						if (flatShading)
						{
							batch.QueueQuad(position + vector7, position + vector6, position2 + vector8, position2 + vector9, 0f, vector4 + vector11, vector4 + vector10, vector5 + vector12, vector5 + vector13, point.OuterColorR, point.InnerColorR, point.InnerColorR, point.OuterColorR);
						}
						else
						{
							batch.QueueQuad(position + vector7, position + vector6, position2 + vector8, position2 + vector9, 0f, vector4 + vector11, vector4 + vector10, vector5 + vector12, vector5 + vector13, point.OuterColorR, point.InnerColorR, point2.InnerColorR, point2.OuterColorR);
						}
					}
					if (point.OuterRadiusR != 0f || point2.OuterRadiusR != 0f)
					{
						Vector2 vector14 = vector2 * point.InnerRadiusR;
						Vector2 vector15 = vector2 * point.OuterRadiusR;
						Vector2 vector16 = vector3 * point2.InnerRadiusR;
						Vector2 vector17 = vector3 * point2.OuterRadiusR;
						Vector2 vector18 = new Vector2(Vector2.Dot(vector14, v), 0.5f * point.InnerRadiusR / point.OuterRadiusR);
						Vector2 vector19 = new Vector2(Vector2.Dot(vector15, v), 0.5f);
						Vector2 vector20 = new Vector2(Vector2.Dot(vector16, v), 0.5f * point2.InnerRadiusR / point2.OuterRadiusR);
						Vector2 vector21 = new Vector2(Vector2.Dot(vector17, v), 0.5f);
						if (flatShading)
						{
							batch.QueueQuad(position + vector15, position + vector14, position2 + vector16, position2 + vector17, 0f, vector4 + vector19, vector4 + vector18, vector5 + vector20, vector5 + vector21, point.OuterColorR, point.InnerColorR, point.InnerColorR, point.OuterColorR);
						}
						else
						{
							batch.QueueQuad(position + vector15, position + vector14, position2 + vector16, position2 + vector17, 0f, vector4 + vector19, vector4 + vector18, vector5 + vector20, vector5 + vector21, point.OuterColorR, point.InnerColorR, point2.InnerColorR, point2.OuterColorR);
						}
					}
				}
			}
		}

		// Token: 0x06000689 RID: 1673 RVA: 0x000274ED File Offset: 0x000256ED
		private static Vector2 Normal1(Vector2 d)
		{
			return Vector2.Perpendicular(Vector2.Normalize(d));
		}

		// Token: 0x0600068A RID: 1674 RVA: 0x000274FC File Offset: 0x000256FC
		private static Vector2 Normal2(Vector2 d1, Vector2 d2)
		{
			d1 = Vector2.Normalize(d1);
			float num = MathUtils.Tan((3.1415927f - Vector2.Angle(d1, d2)) / 2f);
			return Vector2.Perpendicular(d1) - d1 / num;
		}

		// Token: 0x04000315 RID: 789
		private static DynamicArray<PathRenderer.Point> TmpPoints = new DynamicArray<PathRenderer.Point>();

		// Token: 0x04000316 RID: 790
		private static DynamicArray<Vector2> TmpPositions = new DynamicArray<Vector2>();

		// Token: 0x04000317 RID: 791
		private static DynamicArray<Vector2> TmpNormals = new DynamicArray<Vector2>();

		// Token: 0x02000519 RID: 1305
		public struct Point : IEquatable<PathRenderer.Point>
		{
			// Token: 0x170007A8 RID: 1960
			// (set) Token: 0x06002B9D RID: 11165 RVA: 0x00158D64 File Offset: 0x00156F64
			public float InnerRadius
			{
				set
				{
					this.InnerRadiusR = value;
					this.InnerRadiusL = value;
				}
			}

			// Token: 0x170007A9 RID: 1961
			// (set) Token: 0x06002B9E RID: 11166 RVA: 0x00158D84 File Offset: 0x00156F84
			public float OuterRadius
			{
				set
				{
					this.OuterRadiusR = value;
					this.OuterRadiusL = value;
				}
			}

			// Token: 0x170007AA RID: 1962
			// (set) Token: 0x06002B9F RID: 11167 RVA: 0x00158DA4 File Offset: 0x00156FA4
			public Color InnerColor
			{
				set
				{
					this.InnerColorR = value;
					this.InnerColorL = value;
				}
			}

			// Token: 0x170007AB RID: 1963
			// (set) Token: 0x06002BA0 RID: 11168 RVA: 0x00158DC4 File Offset: 0x00156FC4
			public Color OuterColor
			{
				set
				{
					this.OuterColorR = value;
					this.OuterColorL = value;
				}
			}

			// Token: 0x170007AC RID: 1964
			// (set) Token: 0x06002BA1 RID: 11169 RVA: 0x00158DE4 File Offset: 0x00156FE4
			public Color Color
			{
				set
				{
					this.OuterColor = value;
					this.InnerColor = value;
				}
			}

			// Token: 0x06002BA2 RID: 11170 RVA: 0x00158E04 File Offset: 0x00157004
			bool IEquatable<PathRenderer.Point>.Equals(PathRenderer.Point other)
			{
				return this.Position == other.Position && this.InnerRadiusL == other.InnerRadiusL && this.InnerRadiusR == other.InnerRadiusR && this.OuterRadiusL == other.OuterRadiusL && this.OuterRadiusR == other.OuterRadiusR && this.InnerColorL == other.InnerColorL && this.InnerColorR == other.InnerColorR && this.OuterColorL == other.OuterColorL && this.OuterColorR == other.OuterColorR && this.LengthScale == other.LengthScale && this.MiterLimit == other.MiterLimit;
			}

			// Token: 0x04001D45 RID: 7493
			public Vector2 Position;

			// Token: 0x04001D46 RID: 7494
			public float InnerRadiusL;

			// Token: 0x04001D47 RID: 7495
			public float InnerRadiusR;

			// Token: 0x04001D48 RID: 7496
			public float OuterRadiusL;

			// Token: 0x04001D49 RID: 7497
			public float OuterRadiusR;

			// Token: 0x04001D4A RID: 7498
			public Color InnerColorL;

			// Token: 0x04001D4B RID: 7499
			public Color InnerColorR;

			// Token: 0x04001D4C RID: 7500
			public Color OuterColorL;

			// Token: 0x04001D4D RID: 7501
			public Color OuterColorR;

			// Token: 0x04001D4E RID: 7502
			public float LengthScale;

			// Token: 0x04001D4F RID: 7503
			public float MiterLimit;
		}
	}
}
