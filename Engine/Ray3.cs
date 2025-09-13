using System;

namespace Engine
{
	// Token: 0x0200009A RID: 154
	public struct Ray3 : IEquatable<Ray3>
	{
		// Token: 0x060006B9 RID: 1721 RVA: 0x00025719 File Offset: 0x00023919
		public Ray3(Vector3 position, Vector3 direction)
		{
			this.Position = position;
			this.Direction = direction;
		}

		// Token: 0x060006BA RID: 1722 RVA: 0x0002572C File Offset: 0x0002392C
		public override bool Equals(object obj)
		{
			bool flag = !(obj is Ray3);
			return !flag && this.Equals((Ray3)obj);
		}

		// Token: 0x060006BB RID: 1723 RVA: 0x00025760 File Offset: 0x00023960
		public override int GetHashCode()
		{
			return this.Position.GetHashCode() + this.Direction.GetHashCode();
		}

		// Token: 0x060006BC RID: 1724 RVA: 0x00025798 File Offset: 0x00023998
		public override string ToString()
		{
			return this.Position.ToString() + "," + this.Direction.ToString();
		}

		// Token: 0x060006BD RID: 1725 RVA: 0x000257D8 File Offset: 0x000239D8
		public bool Equals(Ray3 other)
		{
			bool flag = this.Position == other.Position;
			return flag && this.Direction == other.Direction;
		}

		// Token: 0x060006BE RID: 1726 RVA: 0x00025818 File Offset: 0x00023A18
		public float? Intersection(BoundingBox box)
		{
			bool flag = this.Position.X >= box.Min.X && this.Position.X <= box.Max.X && this.Position.Y >= box.Min.Y && this.Position.Y <= box.Max.Y && this.Position.Z >= box.Min.Z && this.Position.Z <= box.Max.Z;
			float? result;
			if (flag)
			{
				result = new float?(0f);
			}
			else
			{
				Vector3 vector = new Vector3(-1f);
				bool flag2 = this.Direction.X != 0f;
				if (flag2)
				{
					bool flag3 = this.Position.X < box.Min.X;
					if (flag3)
					{
						vector.X = (box.Min.X - this.Position.X) / this.Direction.X;
					}
					else
					{
						bool flag4 = this.Position.X > box.Max.X;
						if (flag4)
						{
							vector.X = (box.Max.X - this.Position.X) / this.Direction.X;
						}
					}
				}
				bool flag5 = this.Direction.Y != 0f;
				if (flag5)
				{
					bool flag6 = this.Position.Y < box.Min.Y;
					if (flag6)
					{
						vector.Y = (box.Min.Y - this.Position.Y) / this.Direction.Y;
					}
					else
					{
						bool flag7 = this.Position.Y > box.Max.Y;
						if (flag7)
						{
							vector.Y = (box.Max.Y - this.Position.Y) / this.Direction.Y;
						}
					}
				}
				bool flag8 = this.Direction.Z != 0f;
				if (flag8)
				{
					bool flag9 = this.Position.Z < box.Min.Z;
					if (flag9)
					{
						vector.Z = (box.Min.Z - this.Position.Z) / this.Direction.Z;
					}
					else
					{
						bool flag10 = this.Position.Z > box.Max.Z;
						if (flag10)
						{
							vector.Z = (box.Max.Z - this.Position.Z) / this.Direction.Z;
						}
					}
				}
				bool flag11 = vector.X > vector.Y && vector.X > vector.Z;
				if (flag11)
				{
					bool flag12 = vector.X < 0f;
					if (flag12)
					{
						result = null;
					}
					else
					{
						float num = this.Position.Z + vector.X * this.Direction.Z;
						bool flag13 = num < box.Min.Z || num > box.Max.Z;
						if (flag13)
						{
							result = null;
						}
						else
						{
							num = this.Position.Y + vector.X * this.Direction.Y;
							bool flag14 = num < box.Min.Y || num > box.Max.Y;
							if (flag14)
							{
								result = null;
							}
							else
							{
								result = new float?(vector.X);
							}
						}
					}
				}
				else
				{
					bool flag15 = vector.Y > vector.X && vector.Y > vector.Z;
					if (flag15)
					{
						bool flag16 = vector.Y < 0f;
						if (flag16)
						{
							result = null;
						}
						else
						{
							float num2 = this.Position.Z + vector.Y * this.Direction.Z;
							bool flag17 = num2 < box.Min.Z || num2 > box.Max.Z;
							if (flag17)
							{
								result = null;
							}
							else
							{
								num2 = this.Position.X + vector.Y * this.Direction.X;
								bool flag18 = num2 < box.Min.X || num2 > box.Max.X;
								if (flag18)
								{
									result = null;
								}
								else
								{
									result = new float?(vector.Y);
								}
							}
						}
					}
					else
					{
						bool flag19 = vector.Z < 0f;
						if (flag19)
						{
							result = null;
						}
						else
						{
							float num3 = this.Position.X + vector.Z * this.Direction.X;
							bool flag20 = num3 < box.Min.X || num3 > box.Max.X;
							if (flag20)
							{
								result = null;
							}
							else
							{
								num3 = this.Position.Y + vector.Z * this.Direction.Y;
								bool flag21 = num3 < box.Min.Y || num3 > box.Max.Y;
								if (flag21)
								{
									result = null;
								}
								else
								{
									result = new float?(vector.Z);
								}
							}
						}
					}
				}
			}
			return result;
		}

		// Token: 0x060006BF RID: 1727 RVA: 0x00025E14 File Offset: 0x00024014
		public float? Intersection(BoundingSphere sphere)
		{
			Vector3 v = sphere.Center - this.Position;
			float num = v.LengthSquared();
			float num2 = sphere.Radius * sphere.Radius;
			bool flag = num < num2;
			float? result;
			if (flag)
			{
				result = new float?(0f);
			}
			else
			{
				float num3 = Vector3.Dot(this.Direction, v);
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

		// Token: 0x060006C0 RID: 1728 RVA: 0x00025ECC File Offset: 0x000240CC
		public float? Intersection(Plane plane)
		{
			float num = Vector3.Dot(this.Direction, plane.Normal);
			bool flag = num == 0f;
			float? result;
			if (flag)
			{
				result = null;
			}
			else
			{
				result = new float?((0f - (Vector3.Dot(this.Position, plane.Normal) + plane.D)) / num);
			}
			return result;
		}

		// Token: 0x060006C1 RID: 1729 RVA: 0x00025F30 File Offset: 0x00024130
		public Vector3 Sample(float distance)
		{
			return this.Position + this.Direction * distance;
		}

		// Token: 0x060006C2 RID: 1730 RVA: 0x00025F5C File Offset: 0x0002415C
		public static Ray3 Transform(Ray3 r, Matrix m)
		{
			Ray3 result;
			Ray3.Transform(ref r, ref m, out result);
			return result;
		}

		// Token: 0x060006C3 RID: 1731 RVA: 0x00025F7B File Offset: 0x0002417B
		public static void Transform(ref Ray3 r, ref Matrix m, out Ray3 result)
		{
			Vector3.Transform(ref r.Position, ref m, out result.Position);
			Vector3.TransformNormal(ref r.Direction, ref m, out result.Direction);
		}

		// Token: 0x060006C4 RID: 1732 RVA: 0x00025FA4 File Offset: 0x000241A4
		public static bool operator ==(Ray3 a, Ray3 b)
		{
			return a.Equals(b);
		}

		// Token: 0x060006C5 RID: 1733 RVA: 0x00025FC0 File Offset: 0x000241C0
		public static bool operator !=(Ray3 a, Ray3 b)
		{
			return !a.Equals(b);
		}

		// Token: 0x04000370 RID: 880
		public Vector3 Position;

		// Token: 0x04000371 RID: 881
		public Vector3 Direction;
	}
}
