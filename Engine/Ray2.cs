using System;

namespace Engine
{
	// Token: 0x02000099 RID: 153
	public struct Ray2 : IEquatable<Ray2>
	{
		// Token: 0x060006AD RID: 1709 RVA: 0x000252B2 File Offset: 0x000234B2
		public Ray2(Vector2 position, Vector2 direction)
		{
			this.Position = position;
			this.Direction = direction;
		}

		// Token: 0x060006AE RID: 1710 RVA: 0x000252C4 File Offset: 0x000234C4
		public override bool Equals(object obj)
		{
			bool flag = !(obj is Ray2);
			return !flag && this.Equals((Ray2)obj);
		}

		// Token: 0x060006AF RID: 1711 RVA: 0x000252F8 File Offset: 0x000234F8
		public float? Intersection(BoundingRectangle rectangle)
		{
			float num = 0f;
			bool flag = this.Direction.X == 0f;
			if (flag)
			{
				bool flag2 = this.Position.X < rectangle.Min.X || this.Position.X > rectangle.Max.X;
				if (flag2)
				{
					return null;
				}
			}
			else
			{
				float num2 = 1f / this.Direction.X;
				float num3 = (rectangle.Min.X - this.Position.X) * num2;
				float num4 = (rectangle.Max.X - this.Position.X) * num2;
				bool flag3 = num3 > num4;
				if (flag3)
				{
					float num5 = num3;
					num3 = num4;
					num4 = num5;
				}
				num = MathUtils.Max(num3, num);
				bool flag4 = num > num4;
				if (flag4)
				{
					return null;
				}
			}
			bool flag5 = this.Direction.Y == 0f;
			if (flag5)
			{
				bool flag6 = this.Position.Y < rectangle.Min.Y || this.Position.Y > rectangle.Max.Y;
				if (flag6)
				{
					return null;
				}
			}
			else
			{
				float num6 = 1f / this.Direction.Y;
				float num7 = (rectangle.Min.Y - this.Position.Y) * num6;
				float num8 = (rectangle.Max.Y - this.Position.Y) * num6;
				bool flag7 = num7 > num8;
				if (flag7)
				{
					float num9 = num7;
					num7 = num8;
					num8 = num9;
				}
				num = MathUtils.Max(num7, num);
				bool flag8 = num > num8;
				if (flag8)
				{
					return null;
				}
			}
			return new float?(num);
		}

		// Token: 0x060006B0 RID: 1712 RVA: 0x000254FC File Offset: 0x000236FC
		public float? Intersection(BoundingCircle circle)
		{
			Vector2 v = circle.Center - this.Position;
			float num = v.LengthSquared();
			float num2 = circle.Radius * circle.Radius;
			bool flag = num < num2;
			float? result;
			if (flag)
			{
				result = new float?(0f);
			}
			else
			{
				float num3 = Vector2.Dot(this.Direction, v);
				bool flag2 = num3 < 0f;
				if (flag2)
				{
					result = null;
				}
				else
				{
					float num4 = num2 + num3 * num3 - num;
					bool flag3 = num4 >= 0f;
					if (flag3)
					{
						result = new float?(num3 - MathUtils.Sqrt(num4));
					}
					else
					{
						result = null;
					}
				}
			}
			return result;
		}

		// Token: 0x060006B1 RID: 1713 RVA: 0x000255B4 File Offset: 0x000237B4
		public Vector2 Sample(float distance)
		{
			return this.Position + this.Direction * distance;
		}

		// Token: 0x060006B2 RID: 1714 RVA: 0x000255E0 File Offset: 0x000237E0
		public static Ray2 Transform(Ray2 r, Matrix m)
		{
			Ray2 result;
			Ray2.Transform(ref r, ref m, out result);
			return result;
		}

		// Token: 0x060006B3 RID: 1715 RVA: 0x000255FF File Offset: 0x000237FF
		public static void Transform(ref Ray2 r, ref Matrix m, out Ray2 result)
		{
			Vector2.Transform(ref r.Position, ref m, out result.Position);
			Vector2.TransformNormal(ref r.Direction, ref m, out result.Direction);
		}

		// Token: 0x060006B4 RID: 1716 RVA: 0x00025628 File Offset: 0x00023828
		public override int GetHashCode()
		{
			return this.Position.GetHashCode() + this.Direction.GetHashCode();
		}

		// Token: 0x060006B5 RID: 1717 RVA: 0x00025660 File Offset: 0x00023860
		public override string ToString()
		{
			return this.Position.ToString() + "," + this.Direction.ToString();
		}

		// Token: 0x060006B6 RID: 1718 RVA: 0x000256A0 File Offset: 0x000238A0
		public bool Equals(Ray2 other)
		{
			bool flag = this.Position == other.Position;
			return flag && this.Direction == other.Direction;
		}

		// Token: 0x060006B7 RID: 1719 RVA: 0x000256E0 File Offset: 0x000238E0
		public static bool operator ==(Ray2 a, Ray2 b)
		{
			return a.Equals(b);
		}

		// Token: 0x060006B8 RID: 1720 RVA: 0x000256FC File Offset: 0x000238FC
		public static bool operator !=(Ray2 a, Ray2 b)
		{
			return !a.Equals(b);
		}

		// Token: 0x0400036E RID: 878
		public Vector2 Position;

		// Token: 0x0400036F RID: 879
		public Vector2 Direction;
	}
}
