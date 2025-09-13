using System;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Xml.Serialization;

namespace OpenTK
{
	// Token: 0x0200052B RID: 1323
	[Serializable]
	public struct Vector4 : IEquatable<Vector4>
	{
		// Token: 0x06003E74 RID: 15988 RVA: 0x000A475C File Offset: 0x000A295C
		public Vector4(float value)
		{
			this.X = value;
			this.Y = value;
			this.Z = value;
			this.W = value;
		}

		// Token: 0x06003E75 RID: 15989 RVA: 0x000A477C File Offset: 0x000A297C
		public Vector4(float x, float y, float z, float w)
		{
			this.X = x;
			this.Y = y;
			this.Z = z;
			this.W = w;
		}

		// Token: 0x06003E76 RID: 15990 RVA: 0x000A479C File Offset: 0x000A299C
		public Vector4(Vector2 v)
		{
			this.X = v.X;
			this.Y = v.Y;
			this.Z = 0f;
			this.W = 0f;
		}

		// Token: 0x06003E77 RID: 15991 RVA: 0x000A47D0 File Offset: 0x000A29D0
		public Vector4(Vector3 v)
		{
			this.X = v.X;
			this.Y = v.Y;
			this.Z = v.Z;
			this.W = 0f;
		}

		// Token: 0x06003E78 RID: 15992 RVA: 0x000A4804 File Offset: 0x000A2A04
		public Vector4(Vector3 v, float w)
		{
			this.X = v.X;
			this.Y = v.Y;
			this.Z = v.Z;
			this.W = w;
		}

		// Token: 0x06003E79 RID: 15993 RVA: 0x000A4834 File Offset: 0x000A2A34
		public Vector4(Vector4 v)
		{
			this.X = v.X;
			this.Y = v.Y;
			this.Z = v.Z;
			this.W = v.W;
		}

		// Token: 0x170002D4 RID: 724
		public float this[int index]
		{
			get
			{
				if (index == 0)
				{
					return this.X;
				}
				if (index == 1)
				{
					return this.Y;
				}
				if (index == 2)
				{
					return this.Z;
				}
				if (index == 3)
				{
					return this.W;
				}
				throw new IndexOutOfRangeException("You tried to access this vector at index: " + index);
			}
			set
			{
				if (index == 0)
				{
					this.X = value;
					return;
				}
				if (index == 1)
				{
					this.Y = value;
					return;
				}
				if (index == 2)
				{
					this.Z = value;
					return;
				}
				if (index == 3)
				{
					this.W = value;
					return;
				}
				throw new IndexOutOfRangeException("You tried to set this vector at index: " + index);
			}
		}

		// Token: 0x06003E7C RID: 15996 RVA: 0x000A4910 File Offset: 0x000A2B10
		[CLSCompliant(false)]
		[Obsolete("Use static Add() method instead.")]
		public void Add(Vector4 right)
		{
			this.X += right.X;
			this.Y += right.Y;
			this.Z += right.Z;
			this.W += right.W;
		}

		// Token: 0x06003E7D RID: 15997 RVA: 0x000A4970 File Offset: 0x000A2B70
		[CLSCompliant(false)]
		[Obsolete("Use static Add() method instead.")]
		public void Add(ref Vector4 right)
		{
			this.X += right.X;
			this.Y += right.Y;
			this.Z += right.Z;
			this.W += right.W;
		}

		// Token: 0x06003E7E RID: 15998 RVA: 0x000A49CC File Offset: 0x000A2BCC
		[Obsolete("Use static Subtract() method instead.")]
		[CLSCompliant(false)]
		public void Sub(Vector4 right)
		{
			this.X -= right.X;
			this.Y -= right.Y;
			this.Z -= right.Z;
			this.W -= right.W;
		}

		// Token: 0x06003E7F RID: 15999 RVA: 0x000A4A2C File Offset: 0x000A2C2C
		[CLSCompliant(false)]
		[Obsolete("Use static Subtract() method instead.")]
		public void Sub(ref Vector4 right)
		{
			this.X -= right.X;
			this.Y -= right.Y;
			this.Z -= right.Z;
			this.W -= right.W;
		}

		// Token: 0x06003E80 RID: 16000 RVA: 0x000A4A88 File Offset: 0x000A2C88
		[Obsolete("Use static Multiply() method instead.")]
		public void Mult(float f)
		{
			this.X *= f;
			this.Y *= f;
			this.Z *= f;
			this.W *= f;
		}

		// Token: 0x06003E81 RID: 16001 RVA: 0x000A4AC4 File Offset: 0x000A2CC4
		[Obsolete("Use static Divide() method instead.")]
		public void Div(float f)
		{
			float num = 1f / f;
			this.X *= num;
			this.Y *= num;
			this.Z *= num;
			this.W *= num;
		}

		// Token: 0x170002D5 RID: 725
		// (get) Token: 0x06003E82 RID: 16002 RVA: 0x000A4B14 File Offset: 0x000A2D14
		public float Length
		{
			get
			{
				return (float)Math.Sqrt((double)(this.X * this.X + this.Y * this.Y + this.Z * this.Z + this.W * this.W));
			}
		}

		// Token: 0x170002D6 RID: 726
		// (get) Token: 0x06003E83 RID: 16003 RVA: 0x000A4B54 File Offset: 0x000A2D54
		public float LengthFast
		{
			get
			{
				return 1f / MathHelper.InverseSqrtFast(this.X * this.X + this.Y * this.Y + this.Z * this.Z + this.W * this.W);
			}
		}

		// Token: 0x170002D7 RID: 727
		// (get) Token: 0x06003E84 RID: 16004 RVA: 0x000A4BA4 File Offset: 0x000A2DA4
		public float LengthSquared
		{
			get
			{
				return this.X * this.X + this.Y * this.Y + this.Z * this.Z + this.W * this.W;
			}
		}

		// Token: 0x06003E85 RID: 16005 RVA: 0x000A4BE0 File Offset: 0x000A2DE0
		public Vector4 Normalized()
		{
			Vector4 result = this;
			result.Normalize();
			return result;
		}

		// Token: 0x06003E86 RID: 16006 RVA: 0x000A4BFC File Offset: 0x000A2DFC
		public void Normalize()
		{
			float num = 1f / this.Length;
			this.X *= num;
			this.Y *= num;
			this.Z *= num;
			this.W *= num;
		}

		// Token: 0x06003E87 RID: 16007 RVA: 0x000A4C50 File Offset: 0x000A2E50
		public void NormalizeFast()
		{
			float num = MathHelper.InverseSqrtFast(this.X * this.X + this.Y * this.Y + this.Z * this.Z + this.W * this.W);
			this.X *= num;
			this.Y *= num;
			this.Z *= num;
			this.W *= num;
		}

		// Token: 0x06003E88 RID: 16008 RVA: 0x000A4CD4 File Offset: 0x000A2ED4
		[Obsolete("Use static Multiply() method instead.")]
		public void Scale(float sx, float sy, float sz, float sw)
		{
			this.X *= sx;
			this.Y *= sy;
			this.Z *= sz;
			this.W *= sw;
		}

		// Token: 0x06003E89 RID: 16009 RVA: 0x000A4D10 File Offset: 0x000A2F10
		[Obsolete("Use static Multiply() method instead.")]
		[CLSCompliant(false)]
		public void Scale(Vector4 scale)
		{
			this.X *= scale.X;
			this.Y *= scale.Y;
			this.Z *= scale.Z;
			this.W *= scale.W;
		}

		// Token: 0x06003E8A RID: 16010 RVA: 0x000A4D70 File Offset: 0x000A2F70
		[Obsolete("Use static Multiply() method instead.")]
		[CLSCompliant(false)]
		public void Scale(ref Vector4 scale)
		{
			this.X *= scale.X;
			this.Y *= scale.Y;
			this.Z *= scale.Z;
			this.W *= scale.W;
		}

		// Token: 0x06003E8B RID: 16011 RVA: 0x000A4DCC File Offset: 0x000A2FCC
		public static Vector4 Sub(Vector4 a, Vector4 b)
		{
			a.X -= b.X;
			a.Y -= b.Y;
			a.Z -= b.Z;
			a.W -= b.W;
			return a;
		}

		// Token: 0x06003E8C RID: 16012 RVA: 0x000A4E30 File Offset: 0x000A3030
		public static void Sub(ref Vector4 a, ref Vector4 b, out Vector4 result)
		{
			result.X = a.X - b.X;
			result.Y = a.Y - b.Y;
			result.Z = a.Z - b.Z;
			result.W = a.W - b.W;
		}

		// Token: 0x06003E8D RID: 16013 RVA: 0x000A4E8C File Offset: 0x000A308C
		public static Vector4 Mult(Vector4 a, float f)
		{
			a.X *= f;
			a.Y *= f;
			a.Z *= f;
			a.W *= f;
			return a;
		}

		// Token: 0x06003E8E RID: 16014 RVA: 0x000A4ECC File Offset: 0x000A30CC
		public static void Mult(ref Vector4 a, float f, out Vector4 result)
		{
			result.X = a.X * f;
			result.Y = a.Y * f;
			result.Z = a.Z * f;
			result.W = a.W * f;
		}

		// Token: 0x06003E8F RID: 16015 RVA: 0x000A4F08 File Offset: 0x000A3108
		public static Vector4 Div(Vector4 a, float f)
		{
			float num = 1f / f;
			a.X *= num;
			a.Y *= num;
			a.Z *= num;
			a.W *= num;
			return a;
		}

		// Token: 0x06003E90 RID: 16016 RVA: 0x000A4F5C File Offset: 0x000A315C
		public static void Div(ref Vector4 a, float f, out Vector4 result)
		{
			float num = 1f / f;
			result.X = a.X * num;
			result.Y = a.Y * num;
			result.Z = a.Z * num;
			result.W = a.W * num;
		}

		// Token: 0x06003E91 RID: 16017 RVA: 0x000A4FAC File Offset: 0x000A31AC
		public static Vector4 Add(Vector4 a, Vector4 b)
		{
			Vector4.Add(ref a, ref b, out a);
			return a;
		}

		// Token: 0x06003E92 RID: 16018 RVA: 0x000A4FBC File Offset: 0x000A31BC
		public static void Add(ref Vector4 a, ref Vector4 b, out Vector4 result)
		{
			result = new Vector4(a.X + b.X, a.Y + b.Y, a.Z + b.Z, a.W + b.W);
		}

		// Token: 0x06003E93 RID: 16019 RVA: 0x000A5008 File Offset: 0x000A3208
		public static Vector4 Subtract(Vector4 a, Vector4 b)
		{
			Vector4.Subtract(ref a, ref b, out a);
			return a;
		}

		// Token: 0x06003E94 RID: 16020 RVA: 0x000A5018 File Offset: 0x000A3218
		public static void Subtract(ref Vector4 a, ref Vector4 b, out Vector4 result)
		{
			result = new Vector4(a.X - b.X, a.Y - b.Y, a.Z - b.Z, a.W - b.W);
		}

		// Token: 0x06003E95 RID: 16021 RVA: 0x000A5064 File Offset: 0x000A3264
		public static Vector4 Multiply(Vector4 vector, float scale)
		{
			Vector4.Multiply(ref vector, scale, out vector);
			return vector;
		}

		// Token: 0x06003E96 RID: 16022 RVA: 0x000A5074 File Offset: 0x000A3274
		public static void Multiply(ref Vector4 vector, float scale, out Vector4 result)
		{
			result = new Vector4(vector.X * scale, vector.Y * scale, vector.Z * scale, vector.W * scale);
		}

		// Token: 0x06003E97 RID: 16023 RVA: 0x000A50A4 File Offset: 0x000A32A4
		public static Vector4 Multiply(Vector4 vector, Vector4 scale)
		{
			Vector4.Multiply(ref vector, ref scale, out vector);
			return vector;
		}

		// Token: 0x06003E98 RID: 16024 RVA: 0x000A50B4 File Offset: 0x000A32B4
		public static void Multiply(ref Vector4 vector, ref Vector4 scale, out Vector4 result)
		{
			result = new Vector4(vector.X * scale.X, vector.Y * scale.Y, vector.Z * scale.Z, vector.W * scale.W);
		}

		// Token: 0x06003E99 RID: 16025 RVA: 0x000A5100 File Offset: 0x000A3300
		public static Vector4 Divide(Vector4 vector, float scale)
		{
			Vector4.Divide(ref vector, scale, out vector);
			return vector;
		}

		// Token: 0x06003E9A RID: 16026 RVA: 0x000A5110 File Offset: 0x000A3310
		public static void Divide(ref Vector4 vector, float scale, out Vector4 result)
		{
			Vector4.Multiply(ref vector, 1f / scale, out result);
		}

		// Token: 0x06003E9B RID: 16027 RVA: 0x000A5120 File Offset: 0x000A3320
		public static Vector4 Divide(Vector4 vector, Vector4 scale)
		{
			Vector4.Divide(ref vector, ref scale, out vector);
			return vector;
		}

		// Token: 0x06003E9C RID: 16028 RVA: 0x000A5130 File Offset: 0x000A3330
		public static void Divide(ref Vector4 vector, ref Vector4 scale, out Vector4 result)
		{
			result = new Vector4(vector.X / scale.X, vector.Y / scale.Y, vector.Z / scale.Z, vector.W / scale.W);
		}

		// Token: 0x06003E9D RID: 16029 RVA: 0x000A517C File Offset: 0x000A337C
		public static Vector4 Min(Vector4 a, Vector4 b)
		{
			a.X = ((a.X < b.X) ? a.X : b.X);
			a.Y = ((a.Y < b.Y) ? a.Y : b.Y);
			a.Z = ((a.Z < b.Z) ? a.Z : b.Z);
			a.W = ((a.W < b.W) ? a.W : b.W);
			return a;
		}

		// Token: 0x06003E9E RID: 16030 RVA: 0x000A5228 File Offset: 0x000A3428
		public static void Min(ref Vector4 a, ref Vector4 b, out Vector4 result)
		{
			result.X = ((a.X < b.X) ? a.X : b.X);
			result.Y = ((a.Y < b.Y) ? a.Y : b.Y);
			result.Z = ((a.Z < b.Z) ? a.Z : b.Z);
			result.W = ((a.W < b.W) ? a.W : b.W);
		}

		// Token: 0x06003E9F RID: 16031 RVA: 0x000A52C0 File Offset: 0x000A34C0
		public static Vector4 Max(Vector4 a, Vector4 b)
		{
			a.X = ((a.X > b.X) ? a.X : b.X);
			a.Y = ((a.Y > b.Y) ? a.Y : b.Y);
			a.Z = ((a.Z > b.Z) ? a.Z : b.Z);
			a.W = ((a.W > b.W) ? a.W : b.W);
			return a;
		}

		// Token: 0x06003EA0 RID: 16032 RVA: 0x000A536C File Offset: 0x000A356C
		public static void Max(ref Vector4 a, ref Vector4 b, out Vector4 result)
		{
			result.X = ((a.X > b.X) ? a.X : b.X);
			result.Y = ((a.Y > b.Y) ? a.Y : b.Y);
			result.Z = ((a.Z > b.Z) ? a.Z : b.Z);
			result.W = ((a.W > b.W) ? a.W : b.W);
		}

		// Token: 0x06003EA1 RID: 16033 RVA: 0x000A5404 File Offset: 0x000A3604
		public static Vector4 Clamp(Vector4 vec, Vector4 min, Vector4 max)
		{
			vec.X = ((vec.X < min.X) ? min.X : ((vec.X > max.X) ? max.X : vec.X));
			vec.Y = ((vec.Y < min.Y) ? min.Y : ((vec.Y > max.Y) ? max.Y : vec.Y));
			vec.Z = ((vec.X < min.Z) ? min.Z : ((vec.Z > max.Z) ? max.Z : vec.Z));
			vec.W = ((vec.Y < min.W) ? min.W : ((vec.W > max.W) ? max.W : vec.W));
			return vec;
		}

		// Token: 0x06003EA2 RID: 16034 RVA: 0x000A5514 File Offset: 0x000A3714
		public static void Clamp(ref Vector4 vec, ref Vector4 min, ref Vector4 max, out Vector4 result)
		{
			result.X = ((vec.X < min.X) ? min.X : ((vec.X > max.X) ? max.X : vec.X));
			result.Y = ((vec.Y < min.Y) ? min.Y : ((vec.Y > max.Y) ? max.Y : vec.Y));
			result.Z = ((vec.X < min.Z) ? min.Z : ((vec.Z > max.Z) ? max.Z : vec.Z));
			result.W = ((vec.Y < min.W) ? min.W : ((vec.W > max.W) ? max.W : vec.W));
		}

		// Token: 0x06003EA3 RID: 16035 RVA: 0x000A5604 File Offset: 0x000A3804
		public static Vector4 Normalize(Vector4 vec)
		{
			float num = 1f / vec.Length;
			vec.X *= num;
			vec.Y *= num;
			vec.Z *= num;
			vec.W *= num;
			return vec;
		}

		// Token: 0x06003EA4 RID: 16036 RVA: 0x000A565C File Offset: 0x000A385C
		public static void Normalize(ref Vector4 vec, out Vector4 result)
		{
			float num = 1f / vec.Length;
			result.X = vec.X * num;
			result.Y = vec.Y * num;
			result.Z = vec.Z * num;
			result.W = vec.W * num;
		}

		// Token: 0x06003EA5 RID: 16037 RVA: 0x000A56B0 File Offset: 0x000A38B0
		public static Vector4 NormalizeFast(Vector4 vec)
		{
			float num = MathHelper.InverseSqrtFast(vec.X * vec.X + vec.Y * vec.Y + vec.Z * vec.Z + vec.W * vec.W);
			vec.X *= num;
			vec.Y *= num;
			vec.Z *= num;
			vec.W *= num;
			return vec;
		}

		// Token: 0x06003EA6 RID: 16038 RVA: 0x000A5740 File Offset: 0x000A3940
		public static void NormalizeFast(ref Vector4 vec, out Vector4 result)
		{
			float num = MathHelper.InverseSqrtFast(vec.X * vec.X + vec.Y * vec.Y + vec.Z * vec.Z + vec.W * vec.W);
			result.X = vec.X * num;
			result.Y = vec.Y * num;
			result.Z = vec.Z * num;
			result.W = vec.W * num;
		}

		// Token: 0x06003EA7 RID: 16039 RVA: 0x000A57C4 File Offset: 0x000A39C4
		public static float Dot(Vector4 left, Vector4 right)
		{
			return left.X * right.X + left.Y * right.Y + left.Z * right.Z + left.W * right.W;
		}

		// Token: 0x06003EA8 RID: 16040 RVA: 0x000A5810 File Offset: 0x000A3A10
		public static void Dot(ref Vector4 left, ref Vector4 right, out float result)
		{
			result = left.X * right.X + left.Y * right.Y + left.Z * right.Z + left.W * right.W;
		}

		// Token: 0x06003EA9 RID: 16041 RVA: 0x000A584C File Offset: 0x000A3A4C
		public static Vector4 Lerp(Vector4 a, Vector4 b, float blend)
		{
			a.X = blend * (b.X - a.X) + a.X;
			a.Y = blend * (b.Y - a.Y) + a.Y;
			a.Z = blend * (b.Z - a.Z) + a.Z;
			a.W = blend * (b.W - a.W) + a.W;
			return a;
		}

		// Token: 0x06003EAA RID: 16042 RVA: 0x000A58DC File Offset: 0x000A3ADC
		public static void Lerp(ref Vector4 a, ref Vector4 b, float blend, out Vector4 result)
		{
			result.X = blend * (b.X - a.X) + a.X;
			result.Y = blend * (b.Y - a.Y) + a.Y;
			result.Z = blend * (b.Z - a.Z) + a.Z;
			result.W = blend * (b.W - a.W) + a.W;
		}

		// Token: 0x06003EAB RID: 16043 RVA: 0x000A595C File Offset: 0x000A3B5C
		public static Vector4 BaryCentric(Vector4 a, Vector4 b, Vector4 c, float u, float v)
		{
			return a + u * (b - a) + v * (c - a);
		}

		// Token: 0x06003EAC RID: 16044 RVA: 0x000A5984 File Offset: 0x000A3B84
		public static void BaryCentric(ref Vector4 a, ref Vector4 b, ref Vector4 c, float u, float v, out Vector4 result)
		{
			result = a;
			Vector4 vector = b;
			Vector4.Subtract(ref vector, ref a, out vector);
			Vector4.Multiply(ref vector, u, out vector);
			Vector4.Add(ref result, ref vector, out result);
			vector = c;
			Vector4.Subtract(ref vector, ref a, out vector);
			Vector4.Multiply(ref vector, v, out vector);
			Vector4.Add(ref result, ref vector, out result);
		}

		// Token: 0x06003EAD RID: 16045 RVA: 0x000A59EC File Offset: 0x000A3BEC
		public static Vector4 Transform(Vector4 vec, Matrix4 mat)
		{
			Vector4 result;
			Vector4.Transform(ref vec, ref mat, out result);
			return result;
		}

		// Token: 0x06003EAE RID: 16046 RVA: 0x000A5A08 File Offset: 0x000A3C08
		public static void Transform(ref Vector4 vec, ref Matrix4 mat, out Vector4 result)
		{
			result = new Vector4(vec.X * mat.Row0.X + vec.Y * mat.Row1.X + vec.Z * mat.Row2.X + vec.W * mat.Row3.X, vec.X * mat.Row0.Y + vec.Y * mat.Row1.Y + vec.Z * mat.Row2.Y + vec.W * mat.Row3.Y, vec.X * mat.Row0.Z + vec.Y * mat.Row1.Z + vec.Z * mat.Row2.Z + vec.W * mat.Row3.Z, vec.X * mat.Row0.W + vec.Y * mat.Row1.W + vec.Z * mat.Row2.W + vec.W * mat.Row3.W);
		}

		// Token: 0x06003EAF RID: 16047 RVA: 0x000A5B4C File Offset: 0x000A3D4C
		public static Vector4 Transform(Vector4 vec, Quaternion quat)
		{
			Vector4 result;
			Vector4.Transform(ref vec, ref quat, out result);
			return result;
		}

		// Token: 0x06003EB0 RID: 16048 RVA: 0x000A5B68 File Offset: 0x000A3D68
		public static void Transform(ref Vector4 vec, ref Quaternion quat, out Vector4 result)
		{
			Quaternion quaternion = new Quaternion(vec.X, vec.Y, vec.Z, vec.W);
			Quaternion quaternion2;
			Quaternion.Invert(ref quat, out quaternion2);
			Quaternion quaternion3;
			Quaternion.Multiply(ref quat, ref quaternion, out quaternion3);
			Quaternion.Multiply(ref quaternion3, ref quaternion2, out quaternion);
			result = new Vector4(quaternion.X, quaternion.Y, quaternion.Z, quaternion.W);
		}

		// Token: 0x170002D8 RID: 728
		// (get) Token: 0x06003EB1 RID: 16049 RVA: 0x000A5BE0 File Offset: 0x000A3DE0
		// (set) Token: 0x06003EB2 RID: 16050 RVA: 0x000A5BF4 File Offset: 0x000A3DF4
		[XmlIgnore]
		public Vector2 Xy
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

		// Token: 0x170002D9 RID: 729
		// (get) Token: 0x06003EB3 RID: 16051 RVA: 0x000A5C10 File Offset: 0x000A3E10
		// (set) Token: 0x06003EB4 RID: 16052 RVA: 0x000A5C24 File Offset: 0x000A3E24
		[XmlIgnore]
		public Vector2 Xz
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

		// Token: 0x170002DA RID: 730
		// (get) Token: 0x06003EB5 RID: 16053 RVA: 0x000A5C40 File Offset: 0x000A3E40
		// (set) Token: 0x06003EB6 RID: 16054 RVA: 0x000A5C54 File Offset: 0x000A3E54
		[XmlIgnore]
		public Vector2 Xw
		{
			get
			{
				return new Vector2(this.X, this.W);
			}
			set
			{
				this.X = value.X;
				this.W = value.Y;
			}
		}

		// Token: 0x170002DB RID: 731
		// (get) Token: 0x06003EB7 RID: 16055 RVA: 0x000A5C70 File Offset: 0x000A3E70
		// (set) Token: 0x06003EB8 RID: 16056 RVA: 0x000A5C84 File Offset: 0x000A3E84
		[XmlIgnore]
		public Vector2 Yx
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

		// Token: 0x170002DC RID: 732
		// (get) Token: 0x06003EB9 RID: 16057 RVA: 0x000A5CA0 File Offset: 0x000A3EA0
		// (set) Token: 0x06003EBA RID: 16058 RVA: 0x000A5CB4 File Offset: 0x000A3EB4
		[XmlIgnore]
		public Vector2 Yz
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

		// Token: 0x170002DD RID: 733
		// (get) Token: 0x06003EBB RID: 16059 RVA: 0x000A5CD0 File Offset: 0x000A3ED0
		// (set) Token: 0x06003EBC RID: 16060 RVA: 0x000A5CE4 File Offset: 0x000A3EE4
		[XmlIgnore]
		public Vector2 Yw
		{
			get
			{
				return new Vector2(this.Y, this.W);
			}
			set
			{
				this.Y = value.X;
				this.W = value.Y;
			}
		}

		// Token: 0x170002DE RID: 734
		// (get) Token: 0x06003EBD RID: 16061 RVA: 0x000A5D00 File Offset: 0x000A3F00
		// (set) Token: 0x06003EBE RID: 16062 RVA: 0x000A5D14 File Offset: 0x000A3F14
		[XmlIgnore]
		public Vector2 Zx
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

		// Token: 0x170002DF RID: 735
		// (get) Token: 0x06003EBF RID: 16063 RVA: 0x000A5D30 File Offset: 0x000A3F30
		// (set) Token: 0x06003EC0 RID: 16064 RVA: 0x000A5D44 File Offset: 0x000A3F44
		[XmlIgnore]
		public Vector2 Zy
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

		// Token: 0x170002E0 RID: 736
		// (get) Token: 0x06003EC1 RID: 16065 RVA: 0x000A5D60 File Offset: 0x000A3F60
		// (set) Token: 0x06003EC2 RID: 16066 RVA: 0x000A5D74 File Offset: 0x000A3F74
		[XmlIgnore]
		public Vector2 Zw
		{
			get
			{
				return new Vector2(this.Z, this.W);
			}
			set
			{
				this.Z = value.X;
				this.W = value.Y;
			}
		}

		// Token: 0x170002E1 RID: 737
		// (get) Token: 0x06003EC3 RID: 16067 RVA: 0x000A5D90 File Offset: 0x000A3F90
		// (set) Token: 0x06003EC4 RID: 16068 RVA: 0x000A5DA4 File Offset: 0x000A3FA4
		[XmlIgnore]
		public Vector2 Wx
		{
			get
			{
				return new Vector2(this.W, this.X);
			}
			set
			{
				this.W = value.X;
				this.X = value.Y;
			}
		}

		// Token: 0x170002E2 RID: 738
		// (get) Token: 0x06003EC5 RID: 16069 RVA: 0x000A5DC0 File Offset: 0x000A3FC0
		// (set) Token: 0x06003EC6 RID: 16070 RVA: 0x000A5DD4 File Offset: 0x000A3FD4
		[XmlIgnore]
		public Vector2 Wy
		{
			get
			{
				return new Vector2(this.W, this.Y);
			}
			set
			{
				this.W = value.X;
				this.Y = value.Y;
			}
		}

		// Token: 0x170002E3 RID: 739
		// (get) Token: 0x06003EC7 RID: 16071 RVA: 0x000A5DF0 File Offset: 0x000A3FF0
		// (set) Token: 0x06003EC8 RID: 16072 RVA: 0x000A5E04 File Offset: 0x000A4004
		[XmlIgnore]
		public Vector2 Wz
		{
			get
			{
				return new Vector2(this.W, this.Z);
			}
			set
			{
				this.W = value.X;
				this.Z = value.Y;
			}
		}

		// Token: 0x170002E4 RID: 740
		// (get) Token: 0x06003EC9 RID: 16073 RVA: 0x000A5E20 File Offset: 0x000A4020
		// (set) Token: 0x06003ECA RID: 16074 RVA: 0x000A5E3C File Offset: 0x000A403C
		[XmlIgnore]
		public Vector3 Xyz
		{
			get
			{
				return new Vector3(this.X, this.Y, this.Z);
			}
			set
			{
				this.X = value.X;
				this.Y = value.Y;
				this.Z = value.Z;
			}
		}

		// Token: 0x170002E5 RID: 741
		// (get) Token: 0x06003ECB RID: 16075 RVA: 0x000A5E68 File Offset: 0x000A4068
		// (set) Token: 0x06003ECC RID: 16076 RVA: 0x000A5E84 File Offset: 0x000A4084
		[XmlIgnore]
		public Vector3 Xyw
		{
			get
			{
				return new Vector3(this.X, this.Y, this.W);
			}
			set
			{
				this.X = value.X;
				this.Y = value.Y;
				this.W = value.Z;
			}
		}

		// Token: 0x170002E6 RID: 742
		// (get) Token: 0x06003ECD RID: 16077 RVA: 0x000A5EB0 File Offset: 0x000A40B0
		// (set) Token: 0x06003ECE RID: 16078 RVA: 0x000A5ECC File Offset: 0x000A40CC
		[XmlIgnore]
		public Vector3 Xzy
		{
			get
			{
				return new Vector3(this.X, this.Z, this.Y);
			}
			set
			{
				this.X = value.X;
				this.Z = value.Y;
				this.Y = value.Z;
			}
		}

		// Token: 0x170002E7 RID: 743
		// (get) Token: 0x06003ECF RID: 16079 RVA: 0x000A5EF8 File Offset: 0x000A40F8
		// (set) Token: 0x06003ED0 RID: 16080 RVA: 0x000A5F14 File Offset: 0x000A4114
		[XmlIgnore]
		public Vector3 Xzw
		{
			get
			{
				return new Vector3(this.X, this.Z, this.W);
			}
			set
			{
				this.X = value.X;
				this.Z = value.Y;
				this.W = value.Z;
			}
		}

		// Token: 0x170002E8 RID: 744
		// (get) Token: 0x06003ED1 RID: 16081 RVA: 0x000A5F40 File Offset: 0x000A4140
		// (set) Token: 0x06003ED2 RID: 16082 RVA: 0x000A5F5C File Offset: 0x000A415C
		[XmlIgnore]
		public Vector3 Xwy
		{
			get
			{
				return new Vector3(this.X, this.W, this.Y);
			}
			set
			{
				this.X = value.X;
				this.W = value.Y;
				this.Y = value.Z;
			}
		}

		// Token: 0x170002E9 RID: 745
		// (get) Token: 0x06003ED3 RID: 16083 RVA: 0x000A5F88 File Offset: 0x000A4188
		// (set) Token: 0x06003ED4 RID: 16084 RVA: 0x000A5FA4 File Offset: 0x000A41A4
		[XmlIgnore]
		public Vector3 Xwz
		{
			get
			{
				return new Vector3(this.X, this.W, this.Z);
			}
			set
			{
				this.X = value.X;
				this.W = value.Y;
				this.Z = value.Z;
			}
		}

		// Token: 0x170002EA RID: 746
		// (get) Token: 0x06003ED5 RID: 16085 RVA: 0x000A5FD0 File Offset: 0x000A41D0
		// (set) Token: 0x06003ED6 RID: 16086 RVA: 0x000A5FEC File Offset: 0x000A41EC
		[XmlIgnore]
		public Vector3 Yxz
		{
			get
			{
				return new Vector3(this.Y, this.X, this.Z);
			}
			set
			{
				this.Y = value.X;
				this.X = value.Y;
				this.Z = value.Z;
			}
		}

		// Token: 0x170002EB RID: 747
		// (get) Token: 0x06003ED7 RID: 16087 RVA: 0x000A6018 File Offset: 0x000A4218
		// (set) Token: 0x06003ED8 RID: 16088 RVA: 0x000A6034 File Offset: 0x000A4234
		[XmlIgnore]
		public Vector3 Yxw
		{
			get
			{
				return new Vector3(this.Y, this.X, this.W);
			}
			set
			{
				this.Y = value.X;
				this.X = value.Y;
				this.W = value.Z;
			}
		}

		// Token: 0x170002EC RID: 748
		// (get) Token: 0x06003ED9 RID: 16089 RVA: 0x000A6060 File Offset: 0x000A4260
		// (set) Token: 0x06003EDA RID: 16090 RVA: 0x000A607C File Offset: 0x000A427C
		[XmlIgnore]
		public Vector3 Yzx
		{
			get
			{
				return new Vector3(this.Y, this.Z, this.X);
			}
			set
			{
				this.Y = value.X;
				this.Z = value.Y;
				this.X = value.Z;
			}
		}

		// Token: 0x170002ED RID: 749
		// (get) Token: 0x06003EDB RID: 16091 RVA: 0x000A60A8 File Offset: 0x000A42A8
		// (set) Token: 0x06003EDC RID: 16092 RVA: 0x000A60C4 File Offset: 0x000A42C4
		[XmlIgnore]
		public Vector3 Yzw
		{
			get
			{
				return new Vector3(this.Y, this.Z, this.W);
			}
			set
			{
				this.Y = value.X;
				this.Z = value.Y;
				this.W = value.Z;
			}
		}

		// Token: 0x170002EE RID: 750
		// (get) Token: 0x06003EDD RID: 16093 RVA: 0x000A60F0 File Offset: 0x000A42F0
		// (set) Token: 0x06003EDE RID: 16094 RVA: 0x000A610C File Offset: 0x000A430C
		[XmlIgnore]
		public Vector3 Ywx
		{
			get
			{
				return new Vector3(this.Y, this.W, this.X);
			}
			set
			{
				this.Y = value.X;
				this.W = value.Y;
				this.X = value.Z;
			}
		}

		// Token: 0x170002EF RID: 751
		// (get) Token: 0x06003EDF RID: 16095 RVA: 0x000A6138 File Offset: 0x000A4338
		// (set) Token: 0x06003EE0 RID: 16096 RVA: 0x000A6154 File Offset: 0x000A4354
		[XmlIgnore]
		public Vector3 Ywz
		{
			get
			{
				return new Vector3(this.Y, this.W, this.Z);
			}
			set
			{
				this.Y = value.X;
				this.W = value.Y;
				this.Z = value.Z;
			}
		}

		// Token: 0x170002F0 RID: 752
		// (get) Token: 0x06003EE1 RID: 16097 RVA: 0x000A6180 File Offset: 0x000A4380
		// (set) Token: 0x06003EE2 RID: 16098 RVA: 0x000A619C File Offset: 0x000A439C
		[XmlIgnore]
		public Vector3 Zxy
		{
			get
			{
				return new Vector3(this.Z, this.X, this.Y);
			}
			set
			{
				this.Z = value.X;
				this.X = value.Y;
				this.Y = value.Z;
			}
		}

		// Token: 0x170002F1 RID: 753
		// (get) Token: 0x06003EE3 RID: 16099 RVA: 0x000A61C8 File Offset: 0x000A43C8
		// (set) Token: 0x06003EE4 RID: 16100 RVA: 0x000A61E4 File Offset: 0x000A43E4
		[XmlIgnore]
		public Vector3 Zxw
		{
			get
			{
				return new Vector3(this.Z, this.X, this.W);
			}
			set
			{
				this.Z = value.X;
				this.X = value.Y;
				this.W = value.Z;
			}
		}

		// Token: 0x170002F2 RID: 754
		// (get) Token: 0x06003EE5 RID: 16101 RVA: 0x000A6210 File Offset: 0x000A4410
		// (set) Token: 0x06003EE6 RID: 16102 RVA: 0x000A622C File Offset: 0x000A442C
		[XmlIgnore]
		public Vector3 Zyx
		{
			get
			{
				return new Vector3(this.Z, this.Y, this.X);
			}
			set
			{
				this.Z = value.X;
				this.Y = value.Y;
				this.X = value.Z;
			}
		}

		// Token: 0x170002F3 RID: 755
		// (get) Token: 0x06003EE7 RID: 16103 RVA: 0x000A6258 File Offset: 0x000A4458
		// (set) Token: 0x06003EE8 RID: 16104 RVA: 0x000A6274 File Offset: 0x000A4474
		[XmlIgnore]
		public Vector3 Zyw
		{
			get
			{
				return new Vector3(this.Z, this.Y, this.W);
			}
			set
			{
				this.Z = value.X;
				this.Y = value.Y;
				this.W = value.Z;
			}
		}

		// Token: 0x170002F4 RID: 756
		// (get) Token: 0x06003EE9 RID: 16105 RVA: 0x000A62A0 File Offset: 0x000A44A0
		// (set) Token: 0x06003EEA RID: 16106 RVA: 0x000A62BC File Offset: 0x000A44BC
		[XmlIgnore]
		public Vector3 Zwx
		{
			get
			{
				return new Vector3(this.Z, this.W, this.X);
			}
			set
			{
				this.Z = value.X;
				this.W = value.Y;
				this.X = value.Z;
			}
		}

		// Token: 0x170002F5 RID: 757
		// (get) Token: 0x06003EEB RID: 16107 RVA: 0x000A62E8 File Offset: 0x000A44E8
		// (set) Token: 0x06003EEC RID: 16108 RVA: 0x000A6304 File Offset: 0x000A4504
		[XmlIgnore]
		public Vector3 Zwy
		{
			get
			{
				return new Vector3(this.Z, this.W, this.Y);
			}
			set
			{
				this.Z = value.X;
				this.W = value.Y;
				this.Y = value.Z;
			}
		}

		// Token: 0x170002F6 RID: 758
		// (get) Token: 0x06003EED RID: 16109 RVA: 0x000A6330 File Offset: 0x000A4530
		// (set) Token: 0x06003EEE RID: 16110 RVA: 0x000A634C File Offset: 0x000A454C
		[XmlIgnore]
		public Vector3 Wxy
		{
			get
			{
				return new Vector3(this.W, this.X, this.Y);
			}
			set
			{
				this.W = value.X;
				this.X = value.Y;
				this.Y = value.Z;
			}
		}

		// Token: 0x170002F7 RID: 759
		// (get) Token: 0x06003EEF RID: 16111 RVA: 0x000A6378 File Offset: 0x000A4578
		// (set) Token: 0x06003EF0 RID: 16112 RVA: 0x000A6394 File Offset: 0x000A4594
		[XmlIgnore]
		public Vector3 Wxz
		{
			get
			{
				return new Vector3(this.W, this.X, this.Z);
			}
			set
			{
				this.W = value.X;
				this.X = value.Y;
				this.Z = value.Z;
			}
		}

		// Token: 0x170002F8 RID: 760
		// (get) Token: 0x06003EF1 RID: 16113 RVA: 0x000A63C0 File Offset: 0x000A45C0
		// (set) Token: 0x06003EF2 RID: 16114 RVA: 0x000A63DC File Offset: 0x000A45DC
		[XmlIgnore]
		public Vector3 Wyx
		{
			get
			{
				return new Vector3(this.W, this.Y, this.X);
			}
			set
			{
				this.W = value.X;
				this.Y = value.Y;
				this.X = value.Z;
			}
		}

		// Token: 0x170002F9 RID: 761
		// (get) Token: 0x06003EF3 RID: 16115 RVA: 0x000A6408 File Offset: 0x000A4608
		// (set) Token: 0x06003EF4 RID: 16116 RVA: 0x000A6424 File Offset: 0x000A4624
		[XmlIgnore]
		public Vector3 Wyz
		{
			get
			{
				return new Vector3(this.W, this.Y, this.Z);
			}
			set
			{
				this.W = value.X;
				this.Y = value.Y;
				this.Z = value.Z;
			}
		}

		// Token: 0x170002FA RID: 762
		// (get) Token: 0x06003EF5 RID: 16117 RVA: 0x000A6450 File Offset: 0x000A4650
		// (set) Token: 0x06003EF6 RID: 16118 RVA: 0x000A646C File Offset: 0x000A466C
		[XmlIgnore]
		public Vector3 Wzx
		{
			get
			{
				return new Vector3(this.W, this.Z, this.X);
			}
			set
			{
				this.W = value.X;
				this.Z = value.Y;
				this.X = value.Z;
			}
		}

		// Token: 0x170002FB RID: 763
		// (get) Token: 0x06003EF7 RID: 16119 RVA: 0x000A6498 File Offset: 0x000A4698
		// (set) Token: 0x06003EF8 RID: 16120 RVA: 0x000A64B4 File Offset: 0x000A46B4
		[XmlIgnore]
		public Vector3 Wzy
		{
			get
			{
				return new Vector3(this.W, this.Z, this.Y);
			}
			set
			{
				this.W = value.X;
				this.Z = value.Y;
				this.Y = value.Z;
			}
		}

		// Token: 0x170002FC RID: 764
		// (get) Token: 0x06003EF9 RID: 16121 RVA: 0x000A64E0 File Offset: 0x000A46E0
		// (set) Token: 0x06003EFA RID: 16122 RVA: 0x000A6500 File Offset: 0x000A4700
		[XmlIgnore]
		public Vector4 Xywz
		{
			get
			{
				return new Vector4(this.X, this.Y, this.W, this.Z);
			}
			set
			{
				this.X = value.X;
				this.Y = value.Y;
				this.W = value.Z;
				this.Z = value.W;
			}
		}

		// Token: 0x170002FD RID: 765
		// (get) Token: 0x06003EFB RID: 16123 RVA: 0x000A6538 File Offset: 0x000A4738
		// (set) Token: 0x06003EFC RID: 16124 RVA: 0x000A6558 File Offset: 0x000A4758
		[XmlIgnore]
		public Vector4 Xzyw
		{
			get
			{
				return new Vector4(this.X, this.Z, this.Y, this.W);
			}
			set
			{
				this.X = value.X;
				this.Z = value.Y;
				this.Y = value.Z;
				this.W = value.W;
			}
		}

		// Token: 0x170002FE RID: 766
		// (get) Token: 0x06003EFD RID: 16125 RVA: 0x000A6590 File Offset: 0x000A4790
		// (set) Token: 0x06003EFE RID: 16126 RVA: 0x000A65B0 File Offset: 0x000A47B0
		[XmlIgnore]
		public Vector4 Xzwy
		{
			get
			{
				return new Vector4(this.X, this.Z, this.W, this.Y);
			}
			set
			{
				this.X = value.X;
				this.Z = value.Y;
				this.W = value.Z;
				this.Y = value.W;
			}
		}

		// Token: 0x170002FF RID: 767
		// (get) Token: 0x06003EFF RID: 16127 RVA: 0x000A65E8 File Offset: 0x000A47E8
		// (set) Token: 0x06003F00 RID: 16128 RVA: 0x000A6608 File Offset: 0x000A4808
		[XmlIgnore]
		public Vector4 Xwyz
		{
			get
			{
				return new Vector4(this.X, this.W, this.Y, this.Z);
			}
			set
			{
				this.X = value.X;
				this.W = value.Y;
				this.Y = value.Z;
				this.Z = value.W;
			}
		}

		// Token: 0x17000300 RID: 768
		// (get) Token: 0x06003F01 RID: 16129 RVA: 0x000A6640 File Offset: 0x000A4840
		// (set) Token: 0x06003F02 RID: 16130 RVA: 0x000A6660 File Offset: 0x000A4860
		[XmlIgnore]
		public Vector4 Xwzy
		{
			get
			{
				return new Vector4(this.X, this.W, this.Z, this.Y);
			}
			set
			{
				this.X = value.X;
				this.W = value.Y;
				this.Z = value.Z;
				this.Y = value.W;
			}
		}

		// Token: 0x17000301 RID: 769
		// (get) Token: 0x06003F03 RID: 16131 RVA: 0x000A6698 File Offset: 0x000A4898
		// (set) Token: 0x06003F04 RID: 16132 RVA: 0x000A66B8 File Offset: 0x000A48B8
		[XmlIgnore]
		public Vector4 Yxzw
		{
			get
			{
				return new Vector4(this.Y, this.X, this.Z, this.W);
			}
			set
			{
				this.Y = value.X;
				this.X = value.Y;
				this.Z = value.Z;
				this.W = value.W;
			}
		}

		// Token: 0x17000302 RID: 770
		// (get) Token: 0x06003F05 RID: 16133 RVA: 0x000A66F0 File Offset: 0x000A48F0
		// (set) Token: 0x06003F06 RID: 16134 RVA: 0x000A6710 File Offset: 0x000A4910
		[XmlIgnore]
		public Vector4 Yxwz
		{
			get
			{
				return new Vector4(this.Y, this.X, this.W, this.Z);
			}
			set
			{
				this.Y = value.X;
				this.X = value.Y;
				this.W = value.Z;
				this.Z = value.W;
			}
		}

		// Token: 0x17000303 RID: 771
		// (get) Token: 0x06003F07 RID: 16135 RVA: 0x000A6748 File Offset: 0x000A4948
		// (set) Token: 0x06003F08 RID: 16136 RVA: 0x000A6768 File Offset: 0x000A4968
		[XmlIgnore]
		public Vector4 Yyzw
		{
			get
			{
				return new Vector4(this.Y, this.Y, this.Z, this.W);
			}
			set
			{
				this.X = value.X;
				this.Y = value.Y;
				this.Z = value.Z;
				this.W = value.W;
			}
		}

		// Token: 0x17000304 RID: 772
		// (get) Token: 0x06003F09 RID: 16137 RVA: 0x000A67A0 File Offset: 0x000A49A0
		// (set) Token: 0x06003F0A RID: 16138 RVA: 0x000A67C0 File Offset: 0x000A49C0
		[XmlIgnore]
		public Vector4 Yywz
		{
			get
			{
				return new Vector4(this.Y, this.Y, this.W, this.Z);
			}
			set
			{
				this.X = value.X;
				this.Y = value.Y;
				this.W = value.Z;
				this.Z = value.W;
			}
		}

		// Token: 0x17000305 RID: 773
		// (get) Token: 0x06003F0B RID: 16139 RVA: 0x000A67F8 File Offset: 0x000A49F8
		// (set) Token: 0x06003F0C RID: 16140 RVA: 0x000A6818 File Offset: 0x000A4A18
		[XmlIgnore]
		public Vector4 Yzxw
		{
			get
			{
				return new Vector4(this.Y, this.Z, this.X, this.W);
			}
			set
			{
				this.Y = value.X;
				this.Z = value.Y;
				this.X = value.Z;
				this.W = value.W;
			}
		}

		// Token: 0x17000306 RID: 774
		// (get) Token: 0x06003F0D RID: 16141 RVA: 0x000A6850 File Offset: 0x000A4A50
		// (set) Token: 0x06003F0E RID: 16142 RVA: 0x000A6870 File Offset: 0x000A4A70
		[XmlIgnore]
		public Vector4 Yzwx
		{
			get
			{
				return new Vector4(this.Y, this.Z, this.W, this.X);
			}
			set
			{
				this.Y = value.X;
				this.Z = value.Y;
				this.W = value.Z;
				this.X = value.W;
			}
		}

		// Token: 0x17000307 RID: 775
		// (get) Token: 0x06003F0F RID: 16143 RVA: 0x000A68A8 File Offset: 0x000A4AA8
		// (set) Token: 0x06003F10 RID: 16144 RVA: 0x000A68C8 File Offset: 0x000A4AC8
		[XmlIgnore]
		public Vector4 Ywxz
		{
			get
			{
				return new Vector4(this.Y, this.W, this.X, this.Z);
			}
			set
			{
				this.Y = value.X;
				this.W = value.Y;
				this.X = value.Z;
				this.Z = value.W;
			}
		}

		// Token: 0x17000308 RID: 776
		// (get) Token: 0x06003F11 RID: 16145 RVA: 0x000A6900 File Offset: 0x000A4B00
		// (set) Token: 0x06003F12 RID: 16146 RVA: 0x000A6920 File Offset: 0x000A4B20
		[XmlIgnore]
		public Vector4 Ywzx
		{
			get
			{
				return new Vector4(this.Y, this.W, this.Z, this.X);
			}
			set
			{
				this.Y = value.X;
				this.W = value.Y;
				this.Z = value.Z;
				this.X = value.W;
			}
		}

		// Token: 0x17000309 RID: 777
		// (get) Token: 0x06003F13 RID: 16147 RVA: 0x000A6958 File Offset: 0x000A4B58
		// (set) Token: 0x06003F14 RID: 16148 RVA: 0x000A6978 File Offset: 0x000A4B78
		[XmlIgnore]
		public Vector4 Zxyw
		{
			get
			{
				return new Vector4(this.Z, this.X, this.Y, this.W);
			}
			set
			{
				this.Z = value.X;
				this.X = value.Y;
				this.Y = value.Z;
				this.W = value.W;
			}
		}

		// Token: 0x1700030A RID: 778
		// (get) Token: 0x06003F15 RID: 16149 RVA: 0x000A69B0 File Offset: 0x000A4BB0
		// (set) Token: 0x06003F16 RID: 16150 RVA: 0x000A69D0 File Offset: 0x000A4BD0
		[XmlIgnore]
		public Vector4 Zxwy
		{
			get
			{
				return new Vector4(this.Z, this.X, this.W, this.Y);
			}
			set
			{
				this.Z = value.X;
				this.X = value.Y;
				this.W = value.Z;
				this.Y = value.W;
			}
		}

		// Token: 0x1700030B RID: 779
		// (get) Token: 0x06003F17 RID: 16151 RVA: 0x000A6A08 File Offset: 0x000A4C08
		// (set) Token: 0x06003F18 RID: 16152 RVA: 0x000A6A28 File Offset: 0x000A4C28
		[XmlIgnore]
		public Vector4 Zyxw
		{
			get
			{
				return new Vector4(this.Z, this.Y, this.X, this.W);
			}
			set
			{
				this.Z = value.X;
				this.Y = value.Y;
				this.X = value.Z;
				this.W = value.W;
			}
		}

		// Token: 0x1700030C RID: 780
		// (get) Token: 0x06003F19 RID: 16153 RVA: 0x000A6A60 File Offset: 0x000A4C60
		// (set) Token: 0x06003F1A RID: 16154 RVA: 0x000A6A80 File Offset: 0x000A4C80
		[XmlIgnore]
		public Vector4 Zywx
		{
			get
			{
				return new Vector4(this.Z, this.Y, this.W, this.X);
			}
			set
			{
				this.Z = value.X;
				this.Y = value.Y;
				this.W = value.Z;
				this.X = value.W;
			}
		}

		// Token: 0x1700030D RID: 781
		// (get) Token: 0x06003F1B RID: 16155 RVA: 0x000A6AB8 File Offset: 0x000A4CB8
		// (set) Token: 0x06003F1C RID: 16156 RVA: 0x000A6AD8 File Offset: 0x000A4CD8
		[XmlIgnore]
		public Vector4 Zwxy
		{
			get
			{
				return new Vector4(this.Z, this.W, this.X, this.Y);
			}
			set
			{
				this.Z = value.X;
				this.W = value.Y;
				this.X = value.Z;
				this.Y = value.W;
			}
		}

		// Token: 0x1700030E RID: 782
		// (get) Token: 0x06003F1D RID: 16157 RVA: 0x000A6B10 File Offset: 0x000A4D10
		// (set) Token: 0x06003F1E RID: 16158 RVA: 0x000A6B30 File Offset: 0x000A4D30
		[XmlIgnore]
		public Vector4 Zwyx
		{
			get
			{
				return new Vector4(this.Z, this.W, this.Y, this.X);
			}
			set
			{
				this.Z = value.X;
				this.W = value.Y;
				this.Y = value.Z;
				this.X = value.W;
			}
		}

		// Token: 0x1700030F RID: 783
		// (get) Token: 0x06003F1F RID: 16159 RVA: 0x000A6B68 File Offset: 0x000A4D68
		// (set) Token: 0x06003F20 RID: 16160 RVA: 0x000A6B88 File Offset: 0x000A4D88
		[XmlIgnore]
		public Vector4 Zwzy
		{
			get
			{
				return new Vector4(this.Z, this.W, this.Z, this.Y);
			}
			set
			{
				this.X = value.X;
				this.W = value.Y;
				this.Z = value.Z;
				this.Y = value.W;
			}
		}

		// Token: 0x17000310 RID: 784
		// (get) Token: 0x06003F21 RID: 16161 RVA: 0x000A6BC0 File Offset: 0x000A4DC0
		// (set) Token: 0x06003F22 RID: 16162 RVA: 0x000A6BE0 File Offset: 0x000A4DE0
		[XmlIgnore]
		public Vector4 Wxyz
		{
			get
			{
				return new Vector4(this.W, this.X, this.Y, this.Z);
			}
			set
			{
				this.W = value.X;
				this.X = value.Y;
				this.Y = value.Z;
				this.Z = value.W;
			}
		}

		// Token: 0x17000311 RID: 785
		// (get) Token: 0x06003F23 RID: 16163 RVA: 0x000A6C18 File Offset: 0x000A4E18
		// (set) Token: 0x06003F24 RID: 16164 RVA: 0x000A6C38 File Offset: 0x000A4E38
		[XmlIgnore]
		public Vector4 Wxzy
		{
			get
			{
				return new Vector4(this.W, this.X, this.Z, this.Y);
			}
			set
			{
				this.W = value.X;
				this.X = value.Y;
				this.Z = value.Z;
				this.Y = value.W;
			}
		}

		// Token: 0x17000312 RID: 786
		// (get) Token: 0x06003F25 RID: 16165 RVA: 0x000A6C70 File Offset: 0x000A4E70
		// (set) Token: 0x06003F26 RID: 16166 RVA: 0x000A6C90 File Offset: 0x000A4E90
		[XmlIgnore]
		public Vector4 Wyxz
		{
			get
			{
				return new Vector4(this.W, this.Y, this.X, this.Z);
			}
			set
			{
				this.W = value.X;
				this.Y = value.Y;
				this.X = value.Z;
				this.Z = value.W;
			}
		}

		// Token: 0x17000313 RID: 787
		// (get) Token: 0x06003F27 RID: 16167 RVA: 0x000A6CC8 File Offset: 0x000A4EC8
		// (set) Token: 0x06003F28 RID: 16168 RVA: 0x000A6CE8 File Offset: 0x000A4EE8
		[XmlIgnore]
		public Vector4 Wyzx
		{
			get
			{
				return new Vector4(this.W, this.Y, this.Z, this.X);
			}
			set
			{
				this.W = value.X;
				this.Y = value.Y;
				this.Z = value.Z;
				this.X = value.W;
			}
		}

		// Token: 0x17000314 RID: 788
		// (get) Token: 0x06003F29 RID: 16169 RVA: 0x000A6D20 File Offset: 0x000A4F20
		// (set) Token: 0x06003F2A RID: 16170 RVA: 0x000A6D40 File Offset: 0x000A4F40
		[XmlIgnore]
		public Vector4 Wzxy
		{
			get
			{
				return new Vector4(this.W, this.Z, this.X, this.Y);
			}
			set
			{
				this.W = value.X;
				this.Z = value.Y;
				this.X = value.Z;
				this.Y = value.W;
			}
		}

		// Token: 0x17000315 RID: 789
		// (get) Token: 0x06003F2B RID: 16171 RVA: 0x000A6D78 File Offset: 0x000A4F78
		// (set) Token: 0x06003F2C RID: 16172 RVA: 0x000A6D98 File Offset: 0x000A4F98
		[XmlIgnore]
		public Vector4 Wzyx
		{
			get
			{
				return new Vector4(this.W, this.Z, this.Y, this.X);
			}
			set
			{
				this.W = value.X;
				this.Z = value.Y;
				this.Y = value.Z;
				this.X = value.W;
			}
		}

		// Token: 0x17000316 RID: 790
		// (get) Token: 0x06003F2D RID: 16173 RVA: 0x000A6DD0 File Offset: 0x000A4FD0
		// (set) Token: 0x06003F2E RID: 16174 RVA: 0x000A6DF0 File Offset: 0x000A4FF0
		[XmlIgnore]
		public Vector4 Wzyw
		{
			get
			{
				return new Vector4(this.W, this.Z, this.Y, this.W);
			}
			set
			{
				this.X = value.X;
				this.Z = value.Y;
				this.Y = value.Z;
				this.W = value.W;
			}
		}

		// Token: 0x06003F2F RID: 16175 RVA: 0x000A6E28 File Offset: 0x000A5028
		public static Vector4 operator +(Vector4 left, Vector4 right)
		{
			left.X += right.X;
			left.Y += right.Y;
			left.Z += right.Z;
			left.W += right.W;
			return left;
		}

		// Token: 0x06003F30 RID: 16176 RVA: 0x000A6E8C File Offset: 0x000A508C
		public static Vector4 operator -(Vector4 left, Vector4 right)
		{
			left.X -= right.X;
			left.Y -= right.Y;
			left.Z -= right.Z;
			left.W -= right.W;
			return left;
		}

		// Token: 0x06003F31 RID: 16177 RVA: 0x000A6EF0 File Offset: 0x000A50F0
		public static Vector4 operator -(Vector4 vec)
		{
			vec.X = -vec.X;
			vec.Y = -vec.Y;
			vec.Z = -vec.Z;
			vec.W = -vec.W;
			return vec;
		}

		// Token: 0x06003F32 RID: 16178 RVA: 0x000A6F30 File Offset: 0x000A5130
		public static Vector4 operator *(Vector4 vec, float scale)
		{
			vec.X *= scale;
			vec.Y *= scale;
			vec.Z *= scale;
			vec.W *= scale;
			return vec;
		}

		// Token: 0x06003F33 RID: 16179 RVA: 0x000A6F70 File Offset: 0x000A5170
		public static Vector4 operator *(float scale, Vector4 vec)
		{
			vec.X *= scale;
			vec.Y *= scale;
			vec.Z *= scale;
			vec.W *= scale;
			return vec;
		}

		// Token: 0x06003F34 RID: 16180 RVA: 0x000A6FB0 File Offset: 0x000A51B0
		public static Vector4 operator *(Vector4 vec, Vector4 scale)
		{
			vec.X *= scale.X;
			vec.Y *= scale.Y;
			vec.Z *= scale.Z;
			vec.W *= scale.W;
			return vec;
		}

		// Token: 0x06003F35 RID: 16181 RVA: 0x000A7014 File Offset: 0x000A5214
		public static Vector4 operator /(Vector4 vec, float scale)
		{
			float num = 1f / scale;
			vec.X *= num;
			vec.Y *= num;
			vec.Z *= num;
			vec.W *= num;
			return vec;
		}

		// Token: 0x06003F36 RID: 16182 RVA: 0x000A7068 File Offset: 0x000A5268
		public static bool operator ==(Vector4 left, Vector4 right)
		{
			return left.Equals(right);
		}

		// Token: 0x06003F37 RID: 16183 RVA: 0x000A7074 File Offset: 0x000A5274
		public static bool operator !=(Vector4 left, Vector4 right)
		{
			return !left.Equals(right);
		}

		// Token: 0x06003F38 RID: 16184 RVA: 0x000A7084 File Offset: 0x000A5284
		[CLSCompliant(false)]
		public unsafe static explicit operator float*(Vector4 v)
		{
			return &v.X;
		}

		// Token: 0x06003F39 RID: 16185 RVA: 0x000A7090 File Offset: 0x000A5290
		public unsafe static explicit operator IntPtr(Vector4 v)
		{
			return (IntPtr)((void*)(&v.X));
		}

		// Token: 0x06003F3A RID: 16186 RVA: 0x000A70A0 File Offset: 0x000A52A0
		public override string ToString()
		{
			return string.Format("({0}{4} {1}{4} {2}{4} {3})", new object[]
			{
				this.X,
				this.Y,
				this.Z,
				this.W,
				Vector4.listSeparator
			});
		}

		// Token: 0x06003F3B RID: 16187 RVA: 0x000A7100 File Offset: 0x000A5300
		public override int GetHashCode()
		{
			return this.X.GetHashCode() ^ this.Y.GetHashCode() ^ this.Z.GetHashCode() ^ this.W.GetHashCode();
		}

		// Token: 0x06003F3C RID: 16188 RVA: 0x000A7134 File Offset: 0x000A5334
		public override bool Equals(object obj)
		{
			return obj is Vector4 && this.Equals((Vector4)obj);
		}

		// Token: 0x06003F3D RID: 16189 RVA: 0x000A714C File Offset: 0x000A534C
		public bool Equals(Vector4 other)
		{
			return this.X == other.X && this.Y == other.Y && this.Z == other.Z && this.W == other.W;
		}

		// Token: 0x04004DED RID: 19949
		public float X;

		// Token: 0x04004DEE RID: 19950
		public float Y;

		// Token: 0x04004DEF RID: 19951
		public float Z;

		// Token: 0x04004DF0 RID: 19952
		public float W;

		// Token: 0x04004DF1 RID: 19953
		public static readonly Vector4 UnitX = new Vector4(1f, 0f, 0f, 0f);

		// Token: 0x04004DF2 RID: 19954
		public static readonly Vector4 UnitY = new Vector4(0f, 1f, 0f, 0f);

		// Token: 0x04004DF3 RID: 19955
		public static readonly Vector4 UnitZ = new Vector4(0f, 0f, 1f, 0f);

		// Token: 0x04004DF4 RID: 19956
		public static readonly Vector4 UnitW = new Vector4(0f, 0f, 0f, 1f);

		// Token: 0x04004DF5 RID: 19957
		public static readonly Vector4 Zero = new Vector4(0f, 0f, 0f, 0f);

		// Token: 0x04004DF6 RID: 19958
		public static readonly Vector4 One = new Vector4(1f, 1f, 1f, 1f);

		// Token: 0x04004DF7 RID: 19959
		public static readonly int SizeInBytes = Marshal.SizeOf(default(Vector4));

		// Token: 0x04004DF8 RID: 19960
		private static string listSeparator = CultureInfo.CurrentCulture.TextInfo.ListSeparator;
	}
}
