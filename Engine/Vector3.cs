using System;
using System.Runtime.CompilerServices;

namespace Engine
{
	// Token: 0x020000A3 RID: 163
	public struct Vector3 : IEquatable<Vector3>
	{
		// Token: 0x170000F9 RID: 249
		// (get) Token: 0x0600075F RID: 1887 RVA: 0x00027F28 File Offset: 0x00026128
		// (set) Token: 0x06000760 RID: 1888 RVA: 0x00027F4B File Offset: 0x0002614B
		public Vector2 XY
		{
			get
			{
				return new Vector2(this.X, this.Y);
			}
			set
			{
				this.X = value.X;
				this.Y = value.Y;
			}
		}

		// Token: 0x170000FA RID: 250
		// (get) Token: 0x06000761 RID: 1889 RVA: 0x00027F68 File Offset: 0x00026168
		// (set) Token: 0x06000762 RID: 1890 RVA: 0x00027F8B File Offset: 0x0002618B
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

		// Token: 0x170000FB RID: 251
		// (get) Token: 0x06000763 RID: 1891 RVA: 0x00027FA8 File Offset: 0x000261A8
		// (set) Token: 0x06000764 RID: 1892 RVA: 0x00027FCB File Offset: 0x000261CB
		public Vector2 XZ
		{
			get
			{
				return new Vector2(this.X, this.Z);
			}
			set
			{
				this.X = value.X;
				this.Z = value.Y;
			}
		}

		// Token: 0x170000FC RID: 252
		// (get) Token: 0x06000765 RID: 1893 RVA: 0x00027FE8 File Offset: 0x000261E8
		// (set) Token: 0x06000766 RID: 1894 RVA: 0x0002800B File Offset: 0x0002620B
		public Vector2 ZX
		{
			get
			{
				return new Vector2(this.Z, this.X);
			}
			set
			{
				this.Z = value.X;
				this.X = value.Y;
			}
		}

		// Token: 0x170000FD RID: 253
		// (get) Token: 0x06000767 RID: 1895 RVA: 0x00028028 File Offset: 0x00026228
		// (set) Token: 0x06000768 RID: 1896 RVA: 0x0002804B File Offset: 0x0002624B
		public Vector2 YZ
		{
			get
			{
				return new Vector2(this.Y, this.Z);
			}
			set
			{
				this.Y = value.X;
				this.Z = value.Y;
			}
		}

		// Token: 0x170000FE RID: 254
		// (get) Token: 0x06000769 RID: 1897 RVA: 0x00028068 File Offset: 0x00026268
		// (set) Token: 0x0600076A RID: 1898 RVA: 0x0002808B File Offset: 0x0002628B
		public Vector2 ZY
		{
			get
			{
				return new Vector2(this.Z, this.Y);
			}
			set
			{
				this.Z = value.X;
				this.Y = value.Y;
			}
		}

		// Token: 0x0600076B RID: 1899 RVA: 0x000280A6 File Offset: 0x000262A6
		public Vector3(float v)
		{
			this.X = v;
			this.Y = v;
			this.Z = v;
		}

		// Token: 0x0600076C RID: 1900 RVA: 0x000280BE File Offset: 0x000262BE
		public Vector3(float x, float y, float z)
		{
			this.X = x;
			this.Y = y;
			this.Z = z;
		}

		// Token: 0x0600076D RID: 1901 RVA: 0x000280D6 File Offset: 0x000262D6
		public Vector3(Vector2 xy, float z)
		{
			this.X = xy.X;
			this.Y = xy.Y;
			this.Z = z;
		}

		// Token: 0x0600076E RID: 1902 RVA: 0x000280F8 File Offset: 0x000262F8
		public Vector3(Point3 p)
		{
			this.X = (float)p.X;
			this.Y = (float)p.Y;
			this.Z = (float)p.Z;
		}

		// Token: 0x0600076F RID: 1903 RVA: 0x00028122 File Offset: 0x00026322
		public Vector3(Color c)
		{
			this.X = (float)c.R / 255f;
			this.Y = (float)c.G / 255f;
			this.Z = (float)c.B / 255f;
		}

		// Token: 0x06000770 RID: 1904 RVA: 0x00028164 File Offset: 0x00026364
		public static implicit operator Vector3([TupleElementNames(new string[]
		{
			"X",
			"Y",
			"Z"
		})] ValueTuple<float, float, float> v)
		{
			return new Vector3(v.Item1, v.Item2, v.Item3);
		}

		// Token: 0x06000771 RID: 1905 RVA: 0x00028190 File Offset: 0x00026390
		public override bool Equals(object obj)
		{
			bool flag = !(obj is Vector3);
			return !flag && this.Equals((Vector3)obj);
		}

		// Token: 0x06000772 RID: 1906 RVA: 0x000281C4 File Offset: 0x000263C4
		public override int GetHashCode()
		{
			return this.X.GetHashCode() + this.Y.GetHashCode() + this.Z.GetHashCode();
		}

		// Token: 0x06000773 RID: 1907 RVA: 0x000281FC File Offset: 0x000263FC
		public override string ToString()
		{
			return string.Format("{0},{1},{2}", this.X, this.Y, this.Z);
		}

		// Token: 0x06000774 RID: 1908 RVA: 0x0002823C File Offset: 0x0002643C
		public bool Equals(Vector3 other)
		{
			bool flag = this.X == other.X && this.Y == other.Y;
			return flag && this.Z == other.Z;
		}

		// Token: 0x06000775 RID: 1909 RVA: 0x00028284 File Offset: 0x00026484
		public static float Distance(Vector3 v1, Vector3 v2)
		{
			return MathUtils.Sqrt(Vector3.DistanceSquared(v1, v2));
		}

		// Token: 0x06000776 RID: 1910 RVA: 0x000282A4 File Offset: 0x000264A4
		public static float DistanceSquared(Vector3 v1, Vector3 v2)
		{
			return MathUtils.Sqr(v1.X - v2.X) + MathUtils.Sqr(v1.Y - v2.Y) + MathUtils.Sqr(v1.Z - v2.Z);
		}

		// Token: 0x06000777 RID: 1911 RVA: 0x000282F0 File Offset: 0x000264F0
		public static float Dot(Vector3 v1, Vector3 v2)
		{
			return v1.X * v2.X + v1.Y * v2.Y + v1.Z * v2.Z;
		}

		// Token: 0x06000778 RID: 1912 RVA: 0x0002832C File Offset: 0x0002652C
		public static Vector3 Cross(Vector3 v1, Vector3 v2)
		{
			return new Vector3(v1.Y * v2.Z - v1.Z * v2.Y, v1.Z * v2.X - v1.X * v2.Z, v1.X * v2.Y - v1.Y * v2.X);
		}

		// Token: 0x06000779 RID: 1913 RVA: 0x00028394 File Offset: 0x00026594
		public float Length()
		{
			return MathUtils.Sqrt(this.LengthSquared());
		}

		// Token: 0x0600077A RID: 1914 RVA: 0x000283B4 File Offset: 0x000265B4
		public float LengthSquared()
		{
			return this.X * this.X + this.Y * this.Y + this.Z * this.Z;
		}

		// Token: 0x0600077B RID: 1915 RVA: 0x000283F0 File Offset: 0x000265F0
		public static Vector3 Floor(Vector3 v)
		{
			return new Vector3(MathUtils.Floor(v.X), MathUtils.Floor(v.Y), MathUtils.Floor(v.Z));
		}

		// Token: 0x0600077C RID: 1916 RVA: 0x00028428 File Offset: 0x00026628
		public static Vector3 Ceiling(Vector3 v)
		{
			return new Vector3(MathUtils.Ceiling(v.X), MathUtils.Ceiling(v.Y), MathUtils.Ceiling(v.Z));
		}

		// Token: 0x0600077D RID: 1917 RVA: 0x00028460 File Offset: 0x00026660
		public static Vector3 Round(Vector3 v)
		{
			return new Vector3(MathUtils.Round(v.X), MathUtils.Round(v.Y), MathUtils.Round(v.Z));
		}

		// Token: 0x0600077E RID: 1918 RVA: 0x00028498 File Offset: 0x00026698
		public static Vector3 Min(Vector3 v, float f)
		{
			return new Vector3(MathUtils.Min(v.X, f), MathUtils.Min(v.Y, f), MathUtils.Min(v.Z, f));
		}

		// Token: 0x0600077F RID: 1919 RVA: 0x000284D4 File Offset: 0x000266D4
		public static Vector3 Min(Vector3 v1, Vector3 v2)
		{
			return new Vector3(MathUtils.Min(v1.X, v2.X), MathUtils.Min(v1.Y, v2.Y), MathUtils.Min(v1.Z, v2.Z));
		}

		// Token: 0x06000780 RID: 1920 RVA: 0x00028520 File Offset: 0x00026720
		public static Vector3 Max(Vector3 v, float f)
		{
			return new Vector3(MathUtils.Max(v.X, f), MathUtils.Max(v.Y, f), MathUtils.Max(v.Z, f));
		}

		// Token: 0x06000781 RID: 1921 RVA: 0x0002855C File Offset: 0x0002675C
		public static Vector3 Max(Vector3 v1, Vector3 v2)
		{
			return new Vector3(MathUtils.Max(v1.X, v2.X), MathUtils.Max(v1.Y, v2.Y), MathUtils.Max(v1.Z, v2.Z));
		}

		// Token: 0x06000782 RID: 1922 RVA: 0x000285A8 File Offset: 0x000267A8
		public static Vector3 Clamp(Vector3 v, float min, float max)
		{
			return new Vector3(MathUtils.Clamp(v.X, min, max), MathUtils.Clamp(v.Y, min, max), MathUtils.Clamp(v.Z, min, max));
		}

		// Token: 0x06000783 RID: 1923 RVA: 0x000285E8 File Offset: 0x000267E8
		public static Vector3 Saturate(Vector3 v)
		{
			return new Vector3(MathUtils.Saturate(v.X), MathUtils.Saturate(v.Y), MathUtils.Saturate(v.Z));
		}

		// Token: 0x06000784 RID: 1924 RVA: 0x00028620 File Offset: 0x00026820
		public static Vector3 Lerp(Vector3 v1, Vector3 v2, float f)
		{
			return new Vector3(MathUtils.Lerp(v1.X, v2.X, f), MathUtils.Lerp(v1.Y, v2.Y, f), MathUtils.Lerp(v1.Z, v2.Z, f));
		}

		// Token: 0x06000785 RID: 1925 RVA: 0x00028670 File Offset: 0x00026870
		public static Vector3 CatmullRom(Vector3 v1, Vector3 v2, Vector3 v3, Vector3 v4, float f)
		{
			return new Vector3(MathUtils.CatmullRom(v1.X, v2.X, v3.X, v4.X, f), MathUtils.CatmullRom(v1.Y, v2.Y, v3.Y, v4.Y, f), MathUtils.CatmullRom(v1.Z, v2.Z, v3.Z, v4.Z, f));
		}

		// Token: 0x06000786 RID: 1926 RVA: 0x000286E4 File Offset: 0x000268E4
		public static Vector3 Normalize(Vector3 v)
		{
			float num = v.Length();
			bool flag = num <= 0f;
			Vector3 result;
			if (flag)
			{
				result = Vector3.UnitX;
			}
			else
			{
				result = v / num;
			}
			return result;
		}

		// Token: 0x06000787 RID: 1927 RVA: 0x00028720 File Offset: 0x00026920
		public static Vector3 LimitLength(Vector3 v, float maxLength)
		{
			float num = v.LengthSquared();
			bool flag = num > maxLength * maxLength;
			Vector3 result;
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

		// Token: 0x06000788 RID: 1928 RVA: 0x00028758 File Offset: 0x00026958
		public static Vector3 Transform(Vector3 v, Matrix m)
		{
			return new Vector3(v.X * m.M11 + v.Y * m.M21 + v.Z * m.M31 + m.M41, v.X * m.M12 + v.Y * m.M22 + v.Z * m.M32 + m.M42, v.X * m.M13 + v.Y * m.M23 + v.Z * m.M33 + m.M43);
		}

		// Token: 0x06000789 RID: 1929 RVA: 0x00028800 File Offset: 0x00026A00
		public static void Transform(ref Vector3 v, ref Matrix m, out Vector3 result)
		{
			result = new Vector3(v.X * m.M11 + v.Y * m.M21 + v.Z * m.M31 + m.M41, v.X * m.M12 + v.Y * m.M22 + v.Z * m.M32 + m.M42, v.X * m.M13 + v.Y * m.M23 + v.Z * m.M33 + m.M43);
		}

		// Token: 0x0600078A RID: 1930 RVA: 0x000288AC File Offset: 0x00026AAC
		public static Vector3 Transform(Vector3 v, Quaternion q)
		{
			float num = q.X + q.X;
			float num2 = q.Y + q.Y;
			float num3 = q.Z + q.Z;
			float num4 = q.W * num;
			float num5 = q.W * num2;
			float num6 = q.W * num3;
			float num7 = q.X * num;
			float num8 = q.X * num2;
			float num9 = q.X * num3;
			float num10 = q.Y * num2;
			float num11 = q.Y * num3;
			float num12 = q.Z * num3;
			return new Vector3(v.X * (1f - num10 - num12) + v.Y * (num8 - num6) + v.Z * (num9 + num5), v.X * (num8 + num6) + v.Y * (1f - num7 - num12) + v.Z * (num11 - num4), v.X * (num9 - num5) + v.Y * (num11 + num4) + v.Z * (1f - num7 - num10));
		}

		// Token: 0x0600078B RID: 1931 RVA: 0x000289CC File Offset: 0x00026BCC
		public static void Transform(ref Vector3 v, ref Quaternion q, out Vector3 result)
		{
			float num = q.X + q.X;
			float num2 = q.Y + q.Y;
			float num3 = q.Z + q.Z;
			float num4 = q.W * num;
			float num5 = q.W * num2;
			float num6 = q.W * num3;
			float num7 = q.X * num;
			float num8 = q.X * num2;
			float num9 = q.X * num3;
			float num10 = q.Y * num2;
			float num11 = q.Y * num3;
			float num12 = q.Z * num3;
			result = new Vector3(v.X * (1f - num10 - num12) + v.Y * (num8 - num6) + v.Z * (num9 + num5), v.X * (num8 + num6) + v.Y * (1f - num7 - num12) + v.Z * (num11 - num4), v.X * (num9 - num5) + v.Y * (num11 + num4) + v.Z * (1f - num7 - num10));
		}

		// Token: 0x0600078C RID: 1932 RVA: 0x00028AEC File Offset: 0x00026CEC
		public static void Transform(Vector3[] sourceArray, int sourceIndex, ref Matrix m, Vector3[] destinationArray, int destinationIndex, int count)
		{
			for (int i = 0; i < count; i++)
			{
				Vector3 vector = sourceArray[sourceIndex + i];
				destinationArray[destinationIndex + i] = new Vector3(vector.X * m.M11 + vector.Y * m.M21 + vector.Z * m.M31 + m.M41, vector.X * m.M12 + vector.Y * m.M22 + vector.Z * m.M32 + m.M42, vector.X * m.M13 + vector.Y * m.M23 + vector.Z * m.M33 + m.M43);
			}
		}

		// Token: 0x0600078D RID: 1933 RVA: 0x00028BBC File Offset: 0x00026DBC
		public static Vector3 TransformNormal(Vector3 v, Matrix m)
		{
			return new Vector3(v.X * m.M11 + v.Y * m.M21 + v.Z * m.M31, v.X * m.M12 + v.Y * m.M22 + v.Z * m.M32, v.X * m.M13 + v.Y * m.M23 + v.Z * m.M33);
		}

		// Token: 0x0600078E RID: 1934 RVA: 0x00028C50 File Offset: 0x00026E50
		public static void TransformNormal(ref Vector3 v, ref Matrix m, out Vector3 result)
		{
			result = new Vector3(v.X * m.M11 + v.Y * m.M21 + v.Z * m.M31, v.X * m.M12 + v.Y * m.M22 + v.Z * m.M32, v.X * m.M13 + v.Y * m.M23 + v.Z * m.M33);
		}

		// Token: 0x0600078F RID: 1935 RVA: 0x00028CE4 File Offset: 0x00026EE4
		public static void TransformNormal(Vector3[] sourceArray, int sourceIndex, ref Matrix m, Vector3[] destinationArray, int destinationIndex, int count)
		{
			for (int i = 0; i < count; i++)
			{
				Vector3 vector = sourceArray[sourceIndex + i];
				destinationArray[destinationIndex + i] = new Vector3(vector.X * m.M11 + vector.Y * m.M21 + vector.Z * m.M31, vector.X * m.M12 + vector.Y * m.M22 + vector.Z * m.M32, vector.X * m.M13 + vector.Y * m.M23 + vector.Z * m.M33);
			}
		}

		// Token: 0x06000790 RID: 1936 RVA: 0x00028DA0 File Offset: 0x00026FA0
		public static bool operator ==(Vector3 v1, Vector3 v2)
		{
			return v1.Equals(v2);
		}

		// Token: 0x06000791 RID: 1937 RVA: 0x00028DBC File Offset: 0x00026FBC
		public static bool operator !=(Vector3 v1, Vector3 v2)
		{
			return !v1.Equals(v2);
		}

		// Token: 0x06000792 RID: 1938 RVA: 0x00028DDC File Offset: 0x00026FDC
		public static Vector3 operator +(Vector3 v)
		{
			return v;
		}

		// Token: 0x06000793 RID: 1939 RVA: 0x00028DF0 File Offset: 0x00026FF0
		public static Vector3 operator -(Vector3 v)
		{
			return new Vector3(0f - v.X, 0f - v.Y, 0f - v.Z);
		}

		// Token: 0x06000794 RID: 1940 RVA: 0x00028E2C File Offset: 0x0002702C
		public static Vector3 operator +(Vector3 v1, Vector3 v2)
		{
			return new Vector3(v1.X + v2.X, v1.Y + v2.Y, v1.Z + v2.Z);
		}

		// Token: 0x06000795 RID: 1941 RVA: 0x00028E6C File Offset: 0x0002706C
		public static Vector3 operator -(Vector3 v1, Vector3 v2)
		{
			return new Vector3(v1.X - v2.X, v1.Y - v2.Y, v1.Z - v2.Z);
		}

		// Token: 0x06000796 RID: 1942 RVA: 0x00028EAC File Offset: 0x000270AC
		public static Vector3 operator *(Vector3 v1, Vector3 v2)
		{
			return new Vector3(v1.X * v2.X, v1.Y * v2.Y, v1.Z * v2.Z);
		}

		// Token: 0x06000797 RID: 1943 RVA: 0x00028EEC File Offset: 0x000270EC
		public static Vector3 operator *(Vector3 v, float s)
		{
			return new Vector3(v.X * s, v.Y * s, v.Z * s);
		}

		// Token: 0x06000798 RID: 1944 RVA: 0x00028F1C File Offset: 0x0002711C
		public static Vector3 operator *(float s, Vector3 v)
		{
			return new Vector3(v.X * s, v.Y * s, v.Z * s);
		}

		// Token: 0x06000799 RID: 1945 RVA: 0x00028F4C File Offset: 0x0002714C
		public static Vector3 operator /(Vector3 v1, Vector3 v2)
		{
			return new Vector3(v1.X / v2.X, v1.Y / v2.Y, v1.Z / v2.Z);
		}

		// Token: 0x0600079A RID: 1946 RVA: 0x00028F8C File Offset: 0x0002718C
		public static Vector3 operator /(Vector3 v, float d)
		{
			float num = 1f / d;
			return new Vector3(v.X * num, v.Y * num, v.Z * num);
		}

		// Token: 0x0400038C RID: 908
		public float X;

		// Token: 0x0400038D RID: 909
		public float Y;

		// Token: 0x0400038E RID: 910
		public float Z;

		// Token: 0x0400038F RID: 911
		public static readonly Vector3 Zero = new Vector3(0f);

		// Token: 0x04000390 RID: 912
		public static readonly Vector3 One = new Vector3(1f);

		// Token: 0x04000391 RID: 913
		public static readonly Vector3 UnitX = new Vector3(1f, 0f, 0f);

		// Token: 0x04000392 RID: 914
		public static readonly Vector3 UnitY = new Vector3(0f, 1f, 0f);

		// Token: 0x04000393 RID: 915
		public static readonly Vector3 UnitZ = new Vector3(0f, 0f, 1f);
	}
}
