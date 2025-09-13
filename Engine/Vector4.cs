using System;
using System.Runtime.CompilerServices;

namespace Engine
{
	// Token: 0x020000A4 RID: 164
	public struct Vector4 : IEquatable<Vector4>
	{
		// Token: 0x0600079C RID: 1948 RVA: 0x0002903A File Offset: 0x0002723A
		public Vector4(float v)
		{
			this.X = v;
			this.Y = v;
			this.Z = v;
			this.W = v;
		}

		// Token: 0x0600079D RID: 1949 RVA: 0x00029059 File Offset: 0x00027259
		public Vector4(float x, float y, float z, float w)
		{
			this.X = x;
			this.Y = y;
			this.Z = z;
			this.W = w;
		}

		// Token: 0x0600079E RID: 1950 RVA: 0x00029079 File Offset: 0x00027279
		public Vector4(Vector3 xyz, float w)
		{
			this.X = xyz.X;
			this.Y = xyz.Y;
			this.Z = xyz.Z;
			this.W = w;
		}

		// Token: 0x0600079F RID: 1951 RVA: 0x000290A8 File Offset: 0x000272A8
		public Vector4(Color c)
		{
			this.X = (float)c.R / 255f;
			this.Y = (float)c.G / 255f;
			this.Z = (float)c.B / 255f;
			this.W = (float)c.A / 255f;
		}

		// Token: 0x060007A0 RID: 1952 RVA: 0x00029108 File Offset: 0x00027308
		public static implicit operator Vector4([TupleElementNames(new string[]
		{
			"X",
			"Y",
			"Z",
			"W"
		})] ValueTuple<float, float, float, float> v)
		{
			return new Vector4(v.Item1, v.Item2, v.Item3, v.Item4);
		}

		// Token: 0x060007A1 RID: 1953 RVA: 0x00029138 File Offset: 0x00027338
		public override bool Equals(object obj)
		{
			bool flag = !(obj is Vector4);
			return !flag && this.Equals((Vector4)obj);
		}

		// Token: 0x060007A2 RID: 1954 RVA: 0x0002916C File Offset: 0x0002736C
		public override int GetHashCode()
		{
			return this.X.GetHashCode() + this.Y.GetHashCode() + this.Z.GetHashCode() + this.W.GetHashCode();
		}

		// Token: 0x060007A3 RID: 1955 RVA: 0x000291B0 File Offset: 0x000273B0
		public override string ToString()
		{
			return string.Format("{0},{1},{2},{3}", new object[]
			{
				this.X,
				this.Y,
				this.Z,
				this.W
			});
		}

		// Token: 0x060007A4 RID: 1956 RVA: 0x0002920C File Offset: 0x0002740C
		public bool Equals(Vector4 other)
		{
			bool flag = this.X == other.X && this.Y == other.Y && this.Z == other.Z;
			return flag && this.W == other.W;
		}

		// Token: 0x060007A5 RID: 1957 RVA: 0x00029264 File Offset: 0x00027464
		public static float Distance(Vector4 v1, Vector4 v2)
		{
			return MathUtils.Sqrt(Vector4.DistanceSquared(v1, v2));
		}

		// Token: 0x060007A6 RID: 1958 RVA: 0x00029284 File Offset: 0x00027484
		public static float DistanceSquared(Vector4 v1, Vector4 v2)
		{
			return MathUtils.Sqr(v1.X - v2.X) + MathUtils.Sqr(v1.Y - v2.Y) + MathUtils.Sqr(v1.Z - v2.Z) + MathUtils.Sqr(v1.W - v2.W);
		}

		// Token: 0x060007A7 RID: 1959 RVA: 0x000292E4 File Offset: 0x000274E4
		public static float Dot(Vector4 v1, Vector4 v2)
		{
			return v1.X * v2.X + v1.Y * v2.Y + v1.Z * v2.Z + v1.W * v2.W;
		}

		// Token: 0x060007A8 RID: 1960 RVA: 0x00029330 File Offset: 0x00027530
		public float Length()
		{
			return MathUtils.Sqrt(this.LengthSquared());
		}

		// Token: 0x060007A9 RID: 1961 RVA: 0x00029350 File Offset: 0x00027550
		public float LengthSquared()
		{
			return this.X * this.X + this.Y * this.Y + this.Z * this.Z;
		}

		// Token: 0x060007AA RID: 1962 RVA: 0x0002938C File Offset: 0x0002758C
		public static Vector4 Floor(Vector4 v)
		{
			return new Vector4(MathUtils.Floor(v.X), MathUtils.Floor(v.Y), MathUtils.Floor(v.Z), MathUtils.Floor(v.W));
		}

		// Token: 0x060007AB RID: 1963 RVA: 0x000293D0 File Offset: 0x000275D0
		public static Vector4 Ceiling(Vector4 v)
		{
			return new Vector4(MathUtils.Ceiling(v.X), MathUtils.Ceiling(v.Y), MathUtils.Ceiling(v.Z), MathUtils.Ceiling(v.W));
		}

		// Token: 0x060007AC RID: 1964 RVA: 0x00029414 File Offset: 0x00027614
		public static Vector4 Round(Vector4 v)
		{
			return new Vector4(MathUtils.Round(v.X), MathUtils.Round(v.Y), MathUtils.Round(v.Z), MathUtils.Round(v.W));
		}

		// Token: 0x060007AD RID: 1965 RVA: 0x00029458 File Offset: 0x00027658
		public static Vector4 Min(Vector4 v, float f)
		{
			return new Vector4(MathUtils.Min(v.X, f), MathUtils.Min(v.Y, f), MathUtils.Min(v.Z, f), MathUtils.Min(v.W, f));
		}

		// Token: 0x060007AE RID: 1966 RVA: 0x000294A0 File Offset: 0x000276A0
		public static Vector4 Min(Vector4 v1, Vector4 v2)
		{
			return new Vector4(MathUtils.Min(v1.X, v2.X), MathUtils.Min(v1.Y, v2.Y), MathUtils.Min(v1.Z, v2.Z), MathUtils.Min(v1.W, v2.W));
		}

		// Token: 0x060007AF RID: 1967 RVA: 0x000294FC File Offset: 0x000276FC
		public static Vector4 Max(Vector4 v, float f)
		{
			return new Vector4(MathUtils.Max(v.X, f), MathUtils.Max(v.Y, f), MathUtils.Max(v.Z, f), MathUtils.Max(v.W, f));
		}

		// Token: 0x060007B0 RID: 1968 RVA: 0x00029544 File Offset: 0x00027744
		public static Vector4 Max(Vector4 v1, Vector4 v2)
		{
			return new Vector4(MathUtils.Max(v1.X, v2.X), MathUtils.Max(v1.Y, v2.Y), MathUtils.Max(v1.Z, v2.Z), MathUtils.Max(v1.W, v2.W));
		}

		// Token: 0x060007B1 RID: 1969 RVA: 0x000295A0 File Offset: 0x000277A0
		public static Vector4 Clamp(Vector4 v, float min, float max)
		{
			return new Vector4(MathUtils.Clamp(v.X, min, max), MathUtils.Clamp(v.Y, min, max), MathUtils.Clamp(v.Z, min, max), MathUtils.Clamp(v.W, min, max));
		}

		// Token: 0x060007B2 RID: 1970 RVA: 0x000295EC File Offset: 0x000277EC
		public static Vector4 Saturate(Vector4 v)
		{
			return new Vector4(MathUtils.Saturate(v.X), MathUtils.Saturate(v.Y), MathUtils.Saturate(v.Z), MathUtils.Saturate(v.W));
		}

		// Token: 0x060007B3 RID: 1971 RVA: 0x00029630 File Offset: 0x00027830
		public static Vector4 Lerp(Vector4 v1, Vector4 v2, float f)
		{
			return new Vector4(MathUtils.Lerp(v1.X, v2.X, f), MathUtils.Lerp(v1.Y, v2.Y, f), MathUtils.Lerp(v1.Z, v2.Z, f), MathUtils.Lerp(v1.W, v2.W, f));
		}

		// Token: 0x060007B4 RID: 1972 RVA: 0x00029690 File Offset: 0x00027890
		public static Vector4 CatmullRom(Vector4 v1, Vector4 v2, Vector4 v3, Vector4 v4, float f)
		{
			return new Vector4(MathUtils.CatmullRom(v1.X, v2.X, v3.X, v4.X, f), MathUtils.CatmullRom(v1.Y, v2.Y, v3.Y, v4.Y, f), MathUtils.CatmullRom(v1.Z, v2.Z, v3.Z, v4.Z, f), MathUtils.CatmullRom(v1.W, v2.W, v3.W, v4.W, f));
		}

		// Token: 0x060007B5 RID: 1973 RVA: 0x00029724 File Offset: 0x00027924
		public static Vector4 Normalize(Vector4 v)
		{
			float num = v.Length();
			bool flag = num <= 0f;
			Vector4 result;
			if (flag)
			{
				result = Vector4.UnitX;
			}
			else
			{
				result = v / num;
			}
			return result;
		}

		// Token: 0x060007B6 RID: 1974 RVA: 0x00029760 File Offset: 0x00027960
		public static Vector4 LimitLength(Vector4 v, float maxLength)
		{
			float num = v.LengthSquared();
			bool flag = num > maxLength * maxLength;
			Vector4 result;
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

		// Token: 0x060007B7 RID: 1975 RVA: 0x00029798 File Offset: 0x00027998
		public static Vector4 Transform(Vector4 v, Matrix m)
		{
			return new Vector4(v.X * m.M11 + v.Y * m.M21 + v.Z * m.M31 + m.M41, v.X * m.M12 + v.Y * m.M22 + v.Z * m.M32 + m.M42, v.X * m.M13 + v.Y * m.M23 + v.Z * m.M33 + m.M43, v.X * m.M14 + v.Y * m.M24 + v.Z * m.M34 + m.M44);
		}

		// Token: 0x060007B8 RID: 1976 RVA: 0x00029870 File Offset: 0x00027A70
		public static void Transform(ref Vector4 v, ref Matrix m, out Vector4 result)
		{
			result = new Vector4(v.X * m.M11 + v.Y * m.M21 + v.Z * m.M31 + m.M41, v.X * m.M12 + v.Y * m.M22 + v.Z * m.M32 + m.M42, v.X * m.M13 + v.Y * m.M23 + v.Z * m.M33 + m.M43, v.X * m.M14 + v.Y * m.M24 + v.Z * m.M34 + m.M44);
		}

		// Token: 0x060007B9 RID: 1977 RVA: 0x0002994C File Offset: 0x00027B4C
		public static void Transform(Vector4[] sourceArray, int sourceIndex, ref Matrix m, Vector4[] destinationArray, int destinationIndex, int count)
		{
			for (int i = 0; i < count; i++)
			{
				Vector4 vector = sourceArray[sourceIndex + i];
				destinationArray[destinationIndex + i] = new Vector4(vector.X * m.M11 + vector.Y * m.M21 + vector.Z * m.M31 + m.M41, vector.X * m.M12 + vector.Y * m.M22 + vector.Z * m.M32 + m.M42, vector.X * m.M13 + vector.Y * m.M23 + vector.Z * m.M33 + m.M43, vector.X * m.M14 + vector.Y * m.M24 + vector.Z * m.M34 + m.M44);
			}
		}

		// Token: 0x060007BA RID: 1978 RVA: 0x00029A4C File Offset: 0x00027C4C
		public static bool operator ==(Vector4 v1, Vector4 v2)
		{
			return v1.Equals(v2);
		}

		// Token: 0x060007BB RID: 1979 RVA: 0x00029A68 File Offset: 0x00027C68
		public static bool operator !=(Vector4 v1, Vector4 v2)
		{
			return !v1.Equals(v2);
		}

		// Token: 0x060007BC RID: 1980 RVA: 0x00029A88 File Offset: 0x00027C88
		public static Vector4 operator +(Vector4 v)
		{
			return v;
		}

		// Token: 0x060007BD RID: 1981 RVA: 0x00029A9C File Offset: 0x00027C9C
		public static Vector4 operator -(Vector4 v)
		{
			return new Vector4(0f - v.X, 0f - v.Y, 0f - v.Z, 0f - v.W);
		}

		// Token: 0x060007BE RID: 1982 RVA: 0x00029AE4 File Offset: 0x00027CE4
		public static Vector4 operator +(Vector4 v1, Vector4 v2)
		{
			return new Vector4(v1.X + v2.X, v1.Y + v2.Y, v1.Z + v2.Z, v1.W + v2.W);
		}

		// Token: 0x060007BF RID: 1983 RVA: 0x00029B30 File Offset: 0x00027D30
		public static Vector4 operator -(Vector4 v1, Vector4 v2)
		{
			return new Vector4(v1.X - v2.X, v1.Y - v2.Y, v1.Z - v2.Z, v1.W - v2.W);
		}

		// Token: 0x060007C0 RID: 1984 RVA: 0x00029B7C File Offset: 0x00027D7C
		public static Vector4 operator *(Vector4 v1, Vector4 v2)
		{
			return new Vector4(v1.X * v2.X, v1.Y * v2.Y, v1.Z * v2.Z, v1.W * v2.W);
		}

		// Token: 0x060007C1 RID: 1985 RVA: 0x00029BC8 File Offset: 0x00027DC8
		public static Vector4 operator *(Vector4 v, float s)
		{
			return new Vector4(v.X * s, v.Y * s, v.Z * s, v.W * s);
		}

		// Token: 0x060007C2 RID: 1986 RVA: 0x00029C00 File Offset: 0x00027E00
		public static Vector4 operator *(float s, Vector4 v)
		{
			return new Vector4(v.X * s, v.Y * s, v.Z * s, v.W * s);
		}

		// Token: 0x060007C3 RID: 1987 RVA: 0x00029C38 File Offset: 0x00027E38
		public static Vector4 operator /(Vector4 v1, Vector4 v2)
		{
			return new Vector4(v1.X / v2.X, v1.Y / v2.Y, v1.Z / v2.Z, v1.W / v2.W);
		}

		// Token: 0x060007C4 RID: 1988 RVA: 0x00029C84 File Offset: 0x00027E84
		public static Vector4 operator /(Vector4 v, float d)
		{
			float num = 1f / d;
			return new Vector4(v.X * num, v.Y * num, v.Z * num, v.W * num);
		}

		// Token: 0x04000394 RID: 916
		public float X;

		// Token: 0x04000395 RID: 917
		public float Y;

		// Token: 0x04000396 RID: 918
		public float Z;

		// Token: 0x04000397 RID: 919
		public float W;

		// Token: 0x04000398 RID: 920
		public static readonly Vector4 Zero = new Vector4(0f);

		// Token: 0x04000399 RID: 921
		public static readonly Vector4 One = new Vector4(1f);

		// Token: 0x0400039A RID: 922
		public static readonly Vector4 UnitX = new Vector4(1f, 0f, 0f, 0f);

		// Token: 0x0400039B RID: 923
		public static readonly Vector4 UnitY = new Vector4(0f, 1f, 0f, 0f);

		// Token: 0x0400039C RID: 924
		public static readonly Vector4 UnitZ = new Vector4(0f, 0f, 1f, 0f);

		// Token: 0x0400039D RID: 925
		public static readonly Vector4 UnitW = new Vector4(0f, 0f, 0f, 1f);
	}
}
