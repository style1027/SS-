using System;
using System.Runtime.CompilerServices;

namespace Engine
{
	// Token: 0x020000A2 RID: 162
	public struct Vector2 : IEquatable<Vector2>
	{
		// Token: 0x170000F8 RID: 248
		// (get) Token: 0x0600072A RID: 1834 RVA: 0x000272E4 File Offset: 0x000254E4
		// (set) Token: 0x0600072B RID: 1835 RVA: 0x00027307 File Offset: 0x00025507
		public Vector2 YX
		{
			get
			{
				return new Vector2(this.Y, this.X);
			}
			set
			{
				this.Y = value.X;
				this.X = value.Y;
			}
		}

		// Token: 0x0600072C RID: 1836 RVA: 0x00027322 File Offset: 0x00025522
		public Vector2(float v)
		{
			this.X = v;
			this.Y = v;
		}

		// Token: 0x0600072D RID: 1837 RVA: 0x00027333 File Offset: 0x00025533
		public Vector2(float x, float y)
		{
			this.X = x;
			this.Y = y;
		}

		// Token: 0x0600072E RID: 1838 RVA: 0x00027344 File Offset: 0x00025544
		public Vector2(Point2 p)
		{
			this.X = (float)p.X;
			this.Y = (float)p.Y;
		}

		// Token: 0x0600072F RID: 1839 RVA: 0x00027364 File Offset: 0x00025564
		public static implicit operator Vector2([TupleElementNames(new string[]
		{
			"X",
			"Y"
		})] ValueTuple<float, float> v)
		{
			return new Vector2(v.Item1, v.Item2);
		}

		// Token: 0x06000730 RID: 1840 RVA: 0x00027388 File Offset: 0x00025588
		public override bool Equals(object obj)
		{
			bool flag = !(obj is Vector2);
			return !flag && this.Equals((Vector2)obj);
		}

		// Token: 0x06000731 RID: 1841 RVA: 0x000273BC File Offset: 0x000255BC
		public override int GetHashCode()
		{
			return this.X.GetHashCode() + this.Y.GetHashCode();
		}

		// Token: 0x06000732 RID: 1842 RVA: 0x000273E8 File Offset: 0x000255E8
		public override string ToString()
		{
			return string.Format("{0},{1}", this.X, this.Y);
		}

		// Token: 0x06000733 RID: 1843 RVA: 0x0002741C File Offset: 0x0002561C
		public bool Equals(Vector2 other)
		{
			bool flag = this.X == other.X;
			return flag && this.Y == other.Y;
		}

		// Token: 0x06000734 RID: 1844 RVA: 0x00027454 File Offset: 0x00025654
		public static Vector2 CreateFromAngle(float angle)
		{
			float y = MathUtils.Cos(angle);
			return new Vector2(0f - MathUtils.Sin(angle), y);
		}

		// Token: 0x06000735 RID: 1845 RVA: 0x00027480 File Offset: 0x00025680
		public static float Distance(Vector2 v1, Vector2 v2)
		{
			return MathUtils.Sqrt(Vector2.DistanceSquared(v1, v2));
		}

		// Token: 0x06000736 RID: 1846 RVA: 0x000274A0 File Offset: 0x000256A0
		public static float DistanceSquared(Vector2 v1, Vector2 v2)
		{
			return MathUtils.Sqr(v1.X - v2.X) + MathUtils.Sqr(v1.Y - v2.Y);
		}

		// Token: 0x06000737 RID: 1847 RVA: 0x000274D8 File Offset: 0x000256D8
		public static float Dot(Vector2 v1, Vector2 v2)
		{
			return v1.X * v2.X + v1.Y * v2.Y;
		}

		// Token: 0x06000738 RID: 1848 RVA: 0x00027508 File Offset: 0x00025708
		public static float Cross(Vector2 v1, Vector2 v2)
		{
			return v1.X * v2.Y - v1.Y * v2.X;
		}

		// Token: 0x06000739 RID: 1849 RVA: 0x00027538 File Offset: 0x00025738
		public static Vector2 Perpendicular(Vector2 v)
		{
			return new Vector2(0f - v.Y, v.X);
		}

		// Token: 0x0600073A RID: 1850 RVA: 0x00027564 File Offset: 0x00025764
		public static Vector2 Rotate(Vector2 v, float angle)
		{
			float num = MathUtils.Cos(angle);
			float num2 = MathUtils.Sin(angle);
			return new Vector2(num * v.X + num2 * v.Y, (0f - num2) * v.X + num * v.Y);
		}

		// Token: 0x0600073B RID: 1851 RVA: 0x000275B4 File Offset: 0x000257B4
		public float Length()
		{
			return MathUtils.Sqrt(this.X * this.X + this.Y * this.Y);
		}

		// Token: 0x0600073C RID: 1852 RVA: 0x000275E8 File Offset: 0x000257E8
		public float LengthSquared()
		{
			return this.X * this.X + this.Y * this.Y;
		}

		// Token: 0x0600073D RID: 1853 RVA: 0x00027618 File Offset: 0x00025818
		public static Vector2 Floor(Vector2 v)
		{
			return new Vector2(MathUtils.Floor(v.X), MathUtils.Floor(v.Y));
		}

		// Token: 0x0600073E RID: 1854 RVA: 0x00027648 File Offset: 0x00025848
		public static Vector2 Ceiling(Vector2 v)
		{
			return new Vector2(MathUtils.Ceiling(v.X), MathUtils.Ceiling(v.Y));
		}

		// Token: 0x0600073F RID: 1855 RVA: 0x00027678 File Offset: 0x00025878
		public static Vector2 Round(Vector2 v)
		{
			return new Vector2(MathUtils.Round(v.X), MathUtils.Round(v.Y));
		}

		// Token: 0x06000740 RID: 1856 RVA: 0x000276A8 File Offset: 0x000258A8
		public static Vector2 Min(Vector2 v, float f)
		{
			return new Vector2(MathUtils.Min(v.X, f), MathUtils.Min(v.Y, f));
		}

		// Token: 0x06000741 RID: 1857 RVA: 0x000276D8 File Offset: 0x000258D8
		public static Vector2 Min(Vector2 v1, Vector2 v2)
		{
			return new Vector2(MathUtils.Min(v1.X, v2.X), MathUtils.Min(v1.Y, v2.Y));
		}

		// Token: 0x06000742 RID: 1858 RVA: 0x00027714 File Offset: 0x00025914
		public static Vector2 Max(Vector2 v, float f)
		{
			return new Vector2(MathUtils.Max(v.X, f), MathUtils.Max(v.Y, f));
		}

		// Token: 0x06000743 RID: 1859 RVA: 0x00027744 File Offset: 0x00025944
		public static Vector2 Max(Vector2 v1, Vector2 v2)
		{
			return new Vector2(MathUtils.Max(v1.X, v2.X), MathUtils.Max(v1.Y, v2.Y));
		}

		// Token: 0x06000744 RID: 1860 RVA: 0x00027780 File Offset: 0x00025980
		public static Vector2 Clamp(Vector2 v, float min, float max)
		{
			return new Vector2(MathUtils.Clamp(v.X, min, max), MathUtils.Clamp(v.Y, min, max));
		}

		// Token: 0x06000745 RID: 1861 RVA: 0x000277B4 File Offset: 0x000259B4
		public static Vector2 Saturate(Vector2 v)
		{
			return new Vector2(MathUtils.Saturate(v.X), MathUtils.Saturate(v.Y));
		}

		// Token: 0x06000746 RID: 1862 RVA: 0x000277E4 File Offset: 0x000259E4
		public static Vector2 Lerp(Vector2 v1, Vector2 v2, float f)
		{
			return new Vector2(MathUtils.Lerp(v1.X, v2.X, f), MathUtils.Lerp(v1.Y, v2.Y, f));
		}

		// Token: 0x06000747 RID: 1863 RVA: 0x00027820 File Offset: 0x00025A20
		public static Vector2 CatmullRom(Vector2 v1, Vector2 v2, Vector2 v3, Vector2 v4, float f)
		{
			return new Vector2(MathUtils.CatmullRom(v1.X, v2.X, v3.X, v4.X, f), MathUtils.CatmullRom(v1.Y, v2.Y, v3.Y, v4.Y, f));
		}

		// Token: 0x06000748 RID: 1864 RVA: 0x00027878 File Offset: 0x00025A78
		public static Vector2 Normalize(Vector2 v)
		{
			float num = v.Length();
			bool flag = num <= 0f;
			Vector2 result;
			if (flag)
			{
				result = Vector2.UnitX;
			}
			else
			{
				result = v / num;
			}
			return result;
		}

		// Token: 0x06000749 RID: 1865 RVA: 0x000278B4 File Offset: 0x00025AB4
		public static Vector2 LimitLength(Vector2 v, float maxLength)
		{
			float num = v.LengthSquared();
			bool flag = num > maxLength * maxLength;
			Vector2 result;
			if (flag)
			{
				result = v * (maxLength / MathUtils.Sqrt(num));
			}
			else
			{
				result = v;
			}
			return result;
		}

		// Token: 0x0600074A RID: 1866 RVA: 0x000278EC File Offset: 0x00025AEC
		public static float Angle(Vector2 v1, Vector2 v2)
		{
			float num = MathUtils.Atan2(v1.Y, v1.X);
			float num2 = MathUtils.Atan2(v2.Y, v2.X) - num;
			bool flag = num2 > 3.1415927f;
			if (flag)
			{
				num2 -= 6.2831855f;
			}
			else
			{
				bool flag2 = num2 <= -3.1415927f;
				if (flag2)
				{
					num2 += 6.2831855f;
				}
			}
			return num2;
		}

		// Token: 0x0600074B RID: 1867 RVA: 0x00027958 File Offset: 0x00025B58
		public static Vector2 Transform(Vector2 v, Matrix m)
		{
			return new Vector2(v.X * m.M11 + v.Y * m.M21 + m.M41, v.X * m.M12 + v.Y * m.M22 + m.M42);
		}

		// Token: 0x0600074C RID: 1868 RVA: 0x000279B4 File Offset: 0x00025BB4
		public static void Transform(ref Vector2 v, ref Matrix m, out Vector2 result)
		{
			result = new Vector2(v.X * m.M11 + v.Y * m.M21 + m.M41, v.X * m.M12 + v.Y * m.M22 + m.M42);
		}

		// Token: 0x0600074D RID: 1869 RVA: 0x00027A14 File Offset: 0x00025C14
		public static Vector2 Transform(Vector2 v, Quaternion q)
		{
			float num = q.X + q.X;
			float num2 = q.Y + q.Y;
			float num3 = q.Z + q.Z;
			float num4 = q.W * num3;
			float num5 = q.X * num;
			float num6 = q.X * num2;
			float num7 = q.Y * num2;
			float num8 = q.Z * num3;
			return new Vector2(v.X * (1f - num7 - num8) + v.Y * (num6 - num4), v.X * (num6 + num4) + v.Y * (1f - num5 - num8));
		}

		// Token: 0x0600074E RID: 1870 RVA: 0x00027AC4 File Offset: 0x00025CC4
		public static void Transform(ref Vector2 v, ref Quaternion q, out Vector2 result)
		{
			float num = q.X + q.X;
			float num2 = q.Y + q.Y;
			float num3 = q.Z + q.Z;
			float num4 = q.W * num3;
			float num5 = q.X * num;
			float num6 = q.X * num2;
			float num7 = q.Y * num2;
			float num8 = q.Z * num3;
			result = new Vector2(v.X * (1f - num7 - num8) + v.Y * (num6 - num4), v.X * (num6 + num4) + v.Y * (1f - num5 - num8));
		}

		// Token: 0x0600074F RID: 1871 RVA: 0x00027B74 File Offset: 0x00025D74
		public static void Transform(Vector2[] sourceArray, int sourceIndex, ref Matrix m, Vector2[] destinationArray, int destinationIndex, int count)
		{
			for (int i = 0; i < count; i++)
			{
				Vector2 vector = sourceArray[sourceIndex + i];
				destinationArray[destinationIndex + i] = new Vector2(vector.X * m.M11 + vector.Y * m.M21 + m.M41, vector.X * m.M12 + vector.Y * m.M22 + m.M42);
			}
		}

		// Token: 0x06000750 RID: 1872 RVA: 0x00027BF4 File Offset: 0x00025DF4
		public static Vector2 TransformNormal(Vector2 v, Matrix m)
		{
			return new Vector2(v.X * m.M11 + v.Y * m.M21, v.X * m.M12 + v.Y * m.M22);
		}

		// Token: 0x06000751 RID: 1873 RVA: 0x00027C44 File Offset: 0x00025E44
		public static void TransformNormal(ref Vector2 v, ref Matrix m, out Vector2 result)
		{
			result = new Vector2(v.X * m.M11 + v.Y * m.M21, v.X * m.M12 + v.Y * m.M22);
		}

		// Token: 0x06000752 RID: 1874 RVA: 0x00027C94 File Offset: 0x00025E94
		public static void TransformNormal(Vector2[] sourceArray, int sourceIndex, ref Matrix m, Vector2[] destinationArray, int destinationIndex, int count)
		{
			for (int i = 0; i < count; i++)
			{
				Vector2 vector = sourceArray[sourceIndex + i];
				destinationArray[destinationIndex + i] = new Vector2(vector.X * m.M11 + vector.Y * m.M21, vector.X * m.M12 + vector.Y * m.M22);
			}
		}

		// Token: 0x06000753 RID: 1875 RVA: 0x00027D04 File Offset: 0x00025F04
		public static bool operator ==(Vector2 v1, Vector2 v2)
		{
			return v1.Equals(v2);
		}

		// Token: 0x06000754 RID: 1876 RVA: 0x00027D20 File Offset: 0x00025F20
		public static bool operator !=(Vector2 v1, Vector2 v2)
		{
			return !v1.Equals(v2);
		}

		// Token: 0x06000755 RID: 1877 RVA: 0x00027D40 File Offset: 0x00025F40
		public static Vector2 operator +(Vector2 v)
		{
			return v;
		}

		// Token: 0x06000756 RID: 1878 RVA: 0x00027D54 File Offset: 0x00025F54
		public static Vector2 operator -(Vector2 v)
		{
			return new Vector2(0f - v.X, 0f - v.Y);
		}

		// Token: 0x06000757 RID: 1879 RVA: 0x00027D84 File Offset: 0x00025F84
		public static Vector2 operator +(Vector2 v1, Vector2 v2)
		{
			return new Vector2(v1.X + v2.X, v1.Y + v2.Y);
		}

		// Token: 0x06000758 RID: 1880 RVA: 0x00027DB8 File Offset: 0x00025FB8
		public static Vector2 operator -(Vector2 v1, Vector2 v2)
		{
			return new Vector2(v1.X - v2.X, v1.Y - v2.Y);
		}

		// Token: 0x06000759 RID: 1881 RVA: 0x00027DEC File Offset: 0x00025FEC
		public static Vector2 operator *(Vector2 v1, Vector2 v2)
		{
			return new Vector2(v1.X * v2.X, v1.Y * v2.Y);
		}

		// Token: 0x0600075A RID: 1882 RVA: 0x00027E20 File Offset: 0x00026020
		public static Vector2 operator *(Vector2 v, float s)
		{
			return new Vector2(v.X * s, v.Y * s);
		}

		// Token: 0x0600075B RID: 1883 RVA: 0x00027E48 File Offset: 0x00026048
		public static Vector2 operator *(float s, Vector2 v)
		{
			return new Vector2(v.X * s, v.Y * s);
		}

		// Token: 0x0600075C RID: 1884 RVA: 0x00027E70 File Offset: 0x00026070
		public static Vector2 operator /(Vector2 v1, Vector2 v2)
		{
			return new Vector2(v1.X / v2.X, v1.Y / v2.Y);
		}

		// Token: 0x0600075D RID: 1885 RVA: 0x00027EA4 File Offset: 0x000260A4
		public static Vector2 operator /(Vector2 v, float d)
		{
			float num = 1f / d;
			return new Vector2(v.X * num, v.Y * num);
		}

		// Token: 0x04000386 RID: 902
		public float X;

		// Token: 0x04000387 RID: 903
		public float Y;

		// Token: 0x04000388 RID: 904
		public static readonly Vector2 Zero = new Vector2(0f);

		// Token: 0x04000389 RID: 905
		public static readonly Vector2 One = new Vector2(1f);

		// Token: 0x0400038A RID: 906
		public static readonly Vector2 UnitX = new Vector2(1f, 0f);

		// Token: 0x0400038B RID: 907
		public static readonly Vector2 UnitY = new Vector2(0f, 1f);
	}
}
