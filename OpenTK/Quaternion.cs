using System;
using System.ComponentModel;
using System.Xml.Serialization;

namespace OpenTK
{
	// Token: 0x02000529 RID: 1321
	[Serializable]
	public struct Quaternion : IEquatable<Quaternion>
	{
		// Token: 0x06003DF8 RID: 15864 RVA: 0x000A26F0 File Offset: 0x000A08F0
		public Quaternion(Vector3 v, float w)
		{
			this.xyz = v;
			this.w = w;
		}

		// Token: 0x06003DF9 RID: 15865 RVA: 0x000A2700 File Offset: 0x000A0900
		public Quaternion(float x, float y, float z, float w)
		{
			this = new Quaternion(new Vector3(x, y, z), w);
		}

		// Token: 0x170002BC RID: 700
		// (get) Token: 0x06003DFA RID: 15866 RVA: 0x000A2714 File Offset: 0x000A0914
		// (set) Token: 0x06003DFB RID: 15867 RVA: 0x000A271C File Offset: 0x000A091C
		[XmlIgnore]
		[Obsolete("Use Xyz property instead.")]
		[CLSCompliant(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public Vector3 XYZ
		{
			get
			{
				return this.Xyz;
			}
			set
			{
				this.Xyz = value;
			}
		}

		// Token: 0x170002BD RID: 701
		// (get) Token: 0x06003DFC RID: 15868 RVA: 0x000A2728 File Offset: 0x000A0928
		// (set) Token: 0x06003DFD RID: 15869 RVA: 0x000A2730 File Offset: 0x000A0930
		[CLSCompliant(false)]
		public Vector3 Xyz
		{
			get
			{
				return this.xyz;
			}
			set
			{
				this.xyz = value;
			}
		}

		// Token: 0x170002BE RID: 702
		// (get) Token: 0x06003DFE RID: 15870 RVA: 0x000A273C File Offset: 0x000A093C
		// (set) Token: 0x06003DFF RID: 15871 RVA: 0x000A274C File Offset: 0x000A094C
		[XmlIgnore]
		public float X
		{
			get
			{
				return this.xyz.X;
			}
			set
			{
				this.xyz.X = value;
			}
		}

		// Token: 0x170002BF RID: 703
		// (get) Token: 0x06003E00 RID: 15872 RVA: 0x000A275C File Offset: 0x000A095C
		// (set) Token: 0x06003E01 RID: 15873 RVA: 0x000A276C File Offset: 0x000A096C
		[XmlIgnore]
		public float Y
		{
			get
			{
				return this.xyz.Y;
			}
			set
			{
				this.xyz.Y = value;
			}
		}

		// Token: 0x170002C0 RID: 704
		// (get) Token: 0x06003E02 RID: 15874 RVA: 0x000A277C File Offset: 0x000A097C
		// (set) Token: 0x06003E03 RID: 15875 RVA: 0x000A278C File Offset: 0x000A098C
		[XmlIgnore]
		public float Z
		{
			get
			{
				return this.xyz.Z;
			}
			set
			{
				this.xyz.Z = value;
			}
		}

		// Token: 0x170002C1 RID: 705
		// (get) Token: 0x06003E04 RID: 15876 RVA: 0x000A279C File Offset: 0x000A099C
		// (set) Token: 0x06003E05 RID: 15877 RVA: 0x000A27A4 File Offset: 0x000A09A4
		public float W
		{
			get
			{
				return this.w;
			}
			set
			{
				this.w = value;
			}
		}

		// Token: 0x06003E06 RID: 15878 RVA: 0x000A27B0 File Offset: 0x000A09B0
		public void ToAxisAngle(out Vector3 axis, out float angle)
		{
			Vector4 vector = this.ToAxisAngle();
			axis = vector.Xyz;
			angle = vector.W;
		}

		// Token: 0x06003E07 RID: 15879 RVA: 0x000A27DC File Offset: 0x000A09DC
		public Vector4 ToAxisAngle()
		{
			Quaternion quaternion = this;
			if (Math.Abs(quaternion.W) > 1f)
			{
				quaternion.Normalize();
			}
			Vector4 result = default(Vector4);
			result.W = 2f * (float)Math.Acos((double)quaternion.W);
			float num = (float)Math.Sqrt(1.0 - (double)(quaternion.W * quaternion.W));
			if (num > 0.0001f)
			{
				result.Xyz = quaternion.Xyz / num;
			}
			else
			{
				result.Xyz = Vector3.UnitX;
			}
			return result;
		}

		// Token: 0x170002C2 RID: 706
		// (get) Token: 0x06003E08 RID: 15880 RVA: 0x000A287C File Offset: 0x000A0A7C
		public float Length
		{
			get
			{
				return (float)Math.Sqrt((double)(this.W * this.W + this.Xyz.LengthSquared));
			}
		}

		// Token: 0x170002C3 RID: 707
		// (get) Token: 0x06003E09 RID: 15881 RVA: 0x000A28AC File Offset: 0x000A0AAC
		public float LengthSquared
		{
			get
			{
				return this.W * this.W + this.Xyz.LengthSquared;
			}
		}

		// Token: 0x06003E0A RID: 15882 RVA: 0x000A28D8 File Offset: 0x000A0AD8
		public Quaternion Normalized()
		{
			Quaternion result = this;
			result.Normalize();
			return result;
		}

		// Token: 0x06003E0B RID: 15883 RVA: 0x000A28F4 File Offset: 0x000A0AF4
		public void Invert()
		{
			this.W = -this.W;
		}

		// Token: 0x06003E0C RID: 15884 RVA: 0x000A2904 File Offset: 0x000A0B04
		public Quaternion Inverted()
		{
			Quaternion result = this;
			result.Invert();
			return result;
		}

		// Token: 0x06003E0D RID: 15885 RVA: 0x000A2920 File Offset: 0x000A0B20
		public void Normalize()
		{
			float num = 1f / this.Length;
			this.Xyz *= num;
			this.W *= num;
		}

		// Token: 0x06003E0E RID: 15886 RVA: 0x000A295C File Offset: 0x000A0B5C
		public void Conjugate()
		{
			this.Xyz = -this.Xyz;
		}

		// Token: 0x06003E0F RID: 15887 RVA: 0x000A2970 File Offset: 0x000A0B70
		public static Quaternion Add(Quaternion left, Quaternion right)
		{
			return new Quaternion(left.Xyz + right.Xyz, left.W + right.W);
		}

		// Token: 0x06003E10 RID: 15888 RVA: 0x000A299C File Offset: 0x000A0B9C
		public static void Add(ref Quaternion left, ref Quaternion right, out Quaternion result)
		{
			result = new Quaternion(left.Xyz + right.Xyz, left.W + right.W);
		}

		// Token: 0x06003E11 RID: 15889 RVA: 0x000A29C8 File Offset: 0x000A0BC8
		public static Quaternion Sub(Quaternion left, Quaternion right)
		{
			return new Quaternion(left.Xyz - right.Xyz, left.W - right.W);
		}

		// Token: 0x06003E12 RID: 15890 RVA: 0x000A29F4 File Offset: 0x000A0BF4
		public static void Sub(ref Quaternion left, ref Quaternion right, out Quaternion result)
		{
			result = new Quaternion(left.Xyz - right.Xyz, left.W - right.W);
		}

		// Token: 0x06003E13 RID: 15891 RVA: 0x000A2A20 File Offset: 0x000A0C20
		[Obsolete("Use Multiply instead.")]
		public static Quaternion Mult(Quaternion left, Quaternion right)
		{
			return new Quaternion(right.W * left.Xyz + left.W * right.Xyz + Vector3.Cross(left.Xyz, right.Xyz), left.W * right.W - Vector3.Dot(left.Xyz, right.Xyz));
		}

		// Token: 0x06003E14 RID: 15892 RVA: 0x000A2A98 File Offset: 0x000A0C98
		[Obsolete("Use Multiply instead.")]
		public static void Mult(ref Quaternion left, ref Quaternion right, out Quaternion result)
		{
			result = new Quaternion(right.W * left.Xyz + left.W * right.Xyz + Vector3.Cross(left.Xyz, right.Xyz), left.W * right.W - Vector3.Dot(left.Xyz, right.Xyz));
		}

		// Token: 0x06003E15 RID: 15893 RVA: 0x000A2B0C File Offset: 0x000A0D0C
		public static Quaternion Multiply(Quaternion left, Quaternion right)
		{
			Quaternion result;
			Quaternion.Multiply(ref left, ref right, out result);
			return result;
		}

		// Token: 0x06003E16 RID: 15894 RVA: 0x000A2B28 File Offset: 0x000A0D28
		public static void Multiply(ref Quaternion left, ref Quaternion right, out Quaternion result)
		{
			result = new Quaternion(right.W * left.Xyz + left.W * right.Xyz + Vector3.Cross(left.Xyz, right.Xyz), left.W * right.W - Vector3.Dot(left.Xyz, right.Xyz));
		}

		// Token: 0x06003E17 RID: 15895 RVA: 0x000A2B9C File Offset: 0x000A0D9C
		public static void Multiply(ref Quaternion quaternion, float scale, out Quaternion result)
		{
			result = new Quaternion(quaternion.X * scale, quaternion.Y * scale, quaternion.Z * scale, quaternion.W * scale);
		}

		// Token: 0x06003E18 RID: 15896 RVA: 0x000A2BCC File Offset: 0x000A0DCC
		public static Quaternion Multiply(Quaternion quaternion, float scale)
		{
			return new Quaternion(quaternion.X * scale, quaternion.Y * scale, quaternion.Z * scale, quaternion.W * scale);
		}

		// Token: 0x06003E19 RID: 15897 RVA: 0x000A2BF8 File Offset: 0x000A0DF8
		public static Quaternion Conjugate(Quaternion q)
		{
			return new Quaternion(-q.Xyz, q.W);
		}

		// Token: 0x06003E1A RID: 15898 RVA: 0x000A2C14 File Offset: 0x000A0E14
		public static void Conjugate(ref Quaternion q, out Quaternion result)
		{
			result = new Quaternion(-q.Xyz, q.W);
		}

		// Token: 0x06003E1B RID: 15899 RVA: 0x000A2C34 File Offset: 0x000A0E34
		public static Quaternion Invert(Quaternion q)
		{
			Quaternion result;
			Quaternion.Invert(ref q, out result);
			return result;
		}

		// Token: 0x06003E1C RID: 15900 RVA: 0x000A2C4C File Offset: 0x000A0E4C
		public static void Invert(ref Quaternion q, out Quaternion result)
		{
			float lengthSquared = q.LengthSquared;
			if ((double)lengthSquared != 0.0)
			{
				float num = 1f / lengthSquared;
				result = new Quaternion(q.Xyz * -num, q.W * num);
				return;
			}
			result = q;
		}

		// Token: 0x06003E1D RID: 15901 RVA: 0x000A2CA4 File Offset: 0x000A0EA4
		public static Quaternion Normalize(Quaternion q)
		{
			Quaternion result;
			Quaternion.Normalize(ref q, out result);
			return result;
		}

		// Token: 0x06003E1E RID: 15902 RVA: 0x000A2CBC File Offset: 0x000A0EBC
		public static void Normalize(ref Quaternion q, out Quaternion result)
		{
			float num = 1f / q.Length;
			result = new Quaternion(q.Xyz * num, q.W * num);
		}

		// Token: 0x06003E1F RID: 15903 RVA: 0x000A2CF8 File Offset: 0x000A0EF8
		public static Quaternion FromAxisAngle(Vector3 axis, float angle)
		{
			if (axis.LengthSquared == 0f)
			{
				return Quaternion.Identity;
			}
			Quaternion identity = Quaternion.Identity;
			angle *= 0.5f;
			axis.Normalize();
			identity.Xyz = axis * (float)Math.Sin((double)angle);
			identity.W = (float)Math.Cos((double)angle);
			return Quaternion.Normalize(identity);
		}

		// Token: 0x06003E20 RID: 15904 RVA: 0x000A2D5C File Offset: 0x000A0F5C
		public static Quaternion FromMatrix(Matrix3 matrix)
		{
			Quaternion result;
			Quaternion.FromMatrix(ref matrix, out result);
			return result;
		}

		// Token: 0x06003E21 RID: 15905 RVA: 0x000A2D74 File Offset: 0x000A0F74
		public static void FromMatrix(ref Matrix3 matrix, out Quaternion result)
		{
			float trace = matrix.Trace;
			if (trace > 0f)
			{
				float num = (float)Math.Sqrt((double)(trace + 1f)) * 2f;
				float num2 = 1f / num;
				result.w = num * 0.25f;
				result.xyz.X = (matrix.Row2.Y - matrix.Row1.Z) * num2;
				result.xyz.Y = (matrix.Row0.Z - matrix.Row2.X) * num2;
				result.xyz.Z = (matrix.Row1.X - matrix.Row0.Y) * num2;
				return;
			}
			float x = matrix.Row0.X;
			float y = matrix.Row1.Y;
			float z = matrix.Row2.Z;
			if (x > y && x > z)
			{
				float num3 = (float)Math.Sqrt((double)(1f + x - y - z)) * 2f;
				float num4 = 1f / num3;
				result.w = (matrix.Row2.Y - matrix.Row1.Z) * num4;
				result.xyz.X = num3 * 0.25f;
				result.xyz.Y = (matrix.Row0.Y + matrix.Row1.X) * num4;
				result.xyz.Z = (matrix.Row0.Z + matrix.Row2.X) * num4;
				return;
			}
			if (y > z)
			{
				float num5 = (float)Math.Sqrt((double)(1f + y - x - z)) * 2f;
				float num6 = 1f / num5;
				result.w = (matrix.Row0.Z - matrix.Row2.X) * num6;
				result.xyz.X = (matrix.Row0.Y + matrix.Row1.X) * num6;
				result.xyz.Y = num5 * 0.25f;
				result.xyz.Z = (matrix.Row1.Z + matrix.Row2.Y) * num6;
				return;
			}
			float num7 = (float)Math.Sqrt((double)(1f + z - x - y)) * 2f;
			float num8 = 1f / num7;
			result.w = (matrix.Row1.X - matrix.Row0.Y) * num8;
			result.xyz.X = (matrix.Row0.Z + matrix.Row2.X) * num8;
			result.xyz.Y = (matrix.Row1.Z + matrix.Row2.Y) * num8;
			result.xyz.Z = num7 * 0.25f;
		}

		// Token: 0x06003E22 RID: 15906 RVA: 0x000A3054 File Offset: 0x000A1254
		public static Quaternion Slerp(Quaternion q1, Quaternion q2, float blend)
		{
			if (q1.LengthSquared == 0f)
			{
				if (q2.LengthSquared == 0f)
				{
					return Quaternion.Identity;
				}
				return q2;
			}
			else
			{
				if (q2.LengthSquared == 0f)
				{
					return q1;
				}
				float num = q1.W * q2.W + Vector3.Dot(q1.Xyz, q2.Xyz);
				if (num >= 1f || num <= -1f)
				{
					return q1;
				}
				if (num < 0f)
				{
					q2.Xyz = -q2.Xyz;
					q2.W = -q2.W;
					num = -num;
				}
				float num5;
				float num6;
				if (num < 0.99f)
				{
					float num2 = (float)Math.Acos((double)num);
					float num3 = (float)Math.Sin((double)num2);
					float num4 = 1f / num3;
					num5 = (float)Math.Sin((double)(num2 * (1f - blend))) * num4;
					num6 = (float)Math.Sin((double)(num2 * blend)) * num4;
				}
				else
				{
					num5 = 1f - blend;
					num6 = blend;
				}
				Quaternion q3 = new Quaternion(num5 * q1.Xyz + num6 * q2.Xyz, num5 * q1.W + num6 * q2.W);
				if (q3.LengthSquared > 0f)
				{
					return Quaternion.Normalize(q3);
				}
				return Quaternion.Identity;
			}
		}

		// Token: 0x06003E23 RID: 15907 RVA: 0x000A31A0 File Offset: 0x000A13A0
		public static Quaternion operator +(Quaternion left, Quaternion right)
		{
			left.Xyz += right.Xyz;
			left.W += right.W;
			return left;
		}

		// Token: 0x06003E24 RID: 15908 RVA: 0x000A31D4 File Offset: 0x000A13D4
		public static Quaternion operator -(Quaternion left, Quaternion right)
		{
			left.Xyz -= right.Xyz;
			left.W -= right.W;
			return left;
		}

		// Token: 0x06003E25 RID: 15909 RVA: 0x000A3208 File Offset: 0x000A1408
		public static Quaternion operator *(Quaternion left, Quaternion right)
		{
			Quaternion.Multiply(ref left, ref right, out left);
			return left;
		}

		// Token: 0x06003E26 RID: 15910 RVA: 0x000A3218 File Offset: 0x000A1418
		public static Quaternion operator *(Quaternion quaternion, float scale)
		{
			Quaternion.Multiply(ref quaternion, scale, out quaternion);
			return quaternion;
		}

		// Token: 0x06003E27 RID: 15911 RVA: 0x000A3228 File Offset: 0x000A1428
		public static Quaternion operator *(float scale, Quaternion quaternion)
		{
			return new Quaternion(quaternion.X * scale, quaternion.Y * scale, quaternion.Z * scale, quaternion.W * scale);
		}

		// Token: 0x06003E28 RID: 15912 RVA: 0x000A3254 File Offset: 0x000A1454
		public static bool operator ==(Quaternion left, Quaternion right)
		{
			return left.Equals(right);
		}

		// Token: 0x06003E29 RID: 15913 RVA: 0x000A3260 File Offset: 0x000A1460
		public static bool operator !=(Quaternion left, Quaternion right)
		{
			return !left.Equals(right);
		}

		// Token: 0x06003E2A RID: 15914 RVA: 0x000A3270 File Offset: 0x000A1470
		public override string ToString()
		{
			return string.Format("V: {0}, W: {1}", this.Xyz, this.W);
		}

		// Token: 0x06003E2B RID: 15915 RVA: 0x000A3294 File Offset: 0x000A1494
		public override bool Equals(object other)
		{
			return other is Quaternion && this == (Quaternion)other;
		}

		// Token: 0x06003E2C RID: 15916 RVA: 0x000A32B4 File Offset: 0x000A14B4
		public override int GetHashCode()
		{
			return this.Xyz.GetHashCode() ^ this.W.GetHashCode();
		}

		// Token: 0x06003E2D RID: 15917 RVA: 0x000A32E4 File Offset: 0x000A14E4
		public bool Equals(Quaternion other)
		{
			return this.Xyz == other.Xyz && this.W == other.W;
		}

		// Token: 0x04004DE6 RID: 19942
		private Vector3 xyz;

		// Token: 0x04004DE7 RID: 19943
		private float w;

		// Token: 0x04004DE8 RID: 19944
		public static readonly Quaternion Identity = new Quaternion(0f, 0f, 0f, 1f);
	}
}
