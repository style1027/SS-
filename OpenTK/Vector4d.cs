using System;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Xml.Serialization;

namespace OpenTK
{
	// Token: 0x02000536 RID: 1334
	[Serializable]
	public struct Vector4d : IEquatable<Vector4d>
	{
		// Token: 0x0600417C RID: 16764 RVA: 0x000B03AC File Offset: 0x000AE5AC
		public Vector4d(double value)
		{
			this.X = value;
			this.Y = value;
			this.Z = value;
			this.W = value;
		}

		// Token: 0x0600417D RID: 16765 RVA: 0x000B03CC File Offset: 0x000AE5CC
		public Vector4d(double x, double y, double z, double w)
		{
			this.X = x;
			this.Y = y;
			this.Z = z;
			this.W = w;
		}

		// Token: 0x0600417E RID: 16766 RVA: 0x000B03EC File Offset: 0x000AE5EC
		public Vector4d(Vector2d v)
		{
			this.X = v.X;
			this.Y = v.Y;
			this.Z = 0.0;
			this.W = 0.0;
		}

		// Token: 0x0600417F RID: 16767 RVA: 0x000B0428 File Offset: 0x000AE628
		public Vector4d(Vector3d v)
		{
			this.X = v.X;
			this.Y = v.Y;
			this.Z = v.Z;
			this.W = 0.0;
		}

		// Token: 0x06004180 RID: 16768 RVA: 0x000B0460 File Offset: 0x000AE660
		public Vector4d(Vector3d v, double w)
		{
			this.X = v.X;
			this.Y = v.Y;
			this.Z = v.Z;
			this.W = w;
		}

		// Token: 0x06004181 RID: 16769 RVA: 0x000B0490 File Offset: 0x000AE690
		public Vector4d(Vector4d v)
		{
			this.X = v.X;
			this.Y = v.Y;
			this.Z = v.Z;
			this.W = v.W;
		}

		// Token: 0x1700036F RID: 879
		public double this[int index]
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

		// Token: 0x06004184 RID: 16772 RVA: 0x000B056C File Offset: 0x000AE76C
		[CLSCompliant(false)]
		[Obsolete("Use static Add() method instead.")]
		public void Add(Vector4d right)
		{
			this.X += right.X;
			this.Y += right.Y;
			this.Z += right.Z;
			this.W += right.W;
		}

		// Token: 0x06004185 RID: 16773 RVA: 0x000B05CC File Offset: 0x000AE7CC
		[CLSCompliant(false)]
		[Obsolete("Use static Add() method instead.")]
		public void Add(ref Vector4d right)
		{
			this.X += right.X;
			this.Y += right.Y;
			this.Z += right.Z;
			this.W += right.W;
		}

		// Token: 0x06004186 RID: 16774 RVA: 0x000B0628 File Offset: 0x000AE828
		[Obsolete("Use static Subtract() method instead.")]
		[CLSCompliant(false)]
		public void Sub(Vector4d right)
		{
			this.X -= right.X;
			this.Y -= right.Y;
			this.Z -= right.Z;
			this.W -= right.W;
		}

		// Token: 0x06004187 RID: 16775 RVA: 0x000B0688 File Offset: 0x000AE888
		[Obsolete("Use static Subtract() method instead.")]
		[CLSCompliant(false)]
		public void Sub(ref Vector4d right)
		{
			this.X -= right.X;
			this.Y -= right.Y;
			this.Z -= right.Z;
			this.W -= right.W;
		}

		// Token: 0x06004188 RID: 16776 RVA: 0x000B06E4 File Offset: 0x000AE8E4
		[Obsolete("Use static Multiply() method instead.")]
		public void Mult(double f)
		{
			this.X *= f;
			this.Y *= f;
			this.Z *= f;
			this.W *= f;
		}

		// Token: 0x06004189 RID: 16777 RVA: 0x000B0720 File Offset: 0x000AE920
		[Obsolete("Use static Divide() method instead.")]
		public void Div(double f)
		{
			double num = 1.0 / f;
			this.X *= num;
			this.Y *= num;
			this.Z *= num;
			this.W *= num;
		}

		// Token: 0x17000370 RID: 880
		// (get) Token: 0x0600418A RID: 16778 RVA: 0x000B0774 File Offset: 0x000AE974
		public double Length
		{
			get
			{
				return Math.Sqrt(this.X * this.X + this.Y * this.Y + this.Z * this.Z + this.W * this.W);
			}
		}

		// Token: 0x17000371 RID: 881
		// (get) Token: 0x0600418B RID: 16779 RVA: 0x000B07B4 File Offset: 0x000AE9B4
		public double LengthFast
		{
			get
			{
				return 1.0 / MathHelper.InverseSqrtFast(this.X * this.X + this.Y * this.Y + this.Z * this.Z + this.W * this.W);
			}
		}

		// Token: 0x17000372 RID: 882
		// (get) Token: 0x0600418C RID: 16780 RVA: 0x000B0808 File Offset: 0x000AEA08
		public double LengthSquared
		{
			get
			{
				return this.X * this.X + this.Y * this.Y + this.Z * this.Z + this.W * this.W;
			}
		}

		// Token: 0x0600418D RID: 16781 RVA: 0x000B0844 File Offset: 0x000AEA44
		public Vector4d Normalized()
		{
			Vector4d result = this;
			result.Normalize();
			return result;
		}

		// Token: 0x0600418E RID: 16782 RVA: 0x000B0860 File Offset: 0x000AEA60
		public void Normalize()
		{
			double num = 1.0 / this.Length;
			this.X *= num;
			this.Y *= num;
			this.Z *= num;
			this.W *= num;
		}

		// Token: 0x0600418F RID: 16783 RVA: 0x000B08B8 File Offset: 0x000AEAB8
		public void NormalizeFast()
		{
			double num = MathHelper.InverseSqrtFast(this.X * this.X + this.Y * this.Y + this.Z * this.Z + this.W * this.W);
			this.X *= num;
			this.Y *= num;
			this.Z *= num;
			this.W *= num;
		}

		// Token: 0x06004190 RID: 16784 RVA: 0x000B093C File Offset: 0x000AEB3C
		[Obsolete("Use static Multiply() method instead.")]
		public void Scale(double sx, double sy, double sz, double sw)
		{
			this.X *= sx;
			this.Y *= sy;
			this.Z *= sz;
			this.W *= sw;
		}

		// Token: 0x06004191 RID: 16785 RVA: 0x000B0978 File Offset: 0x000AEB78
		[CLSCompliant(false)]
		[Obsolete("Use static Multiply() method instead.")]
		public void Scale(Vector4d scale)
		{
			this.X *= scale.X;
			this.Y *= scale.Y;
			this.Z *= scale.Z;
			this.W *= scale.W;
		}

		// Token: 0x06004192 RID: 16786 RVA: 0x000B09D8 File Offset: 0x000AEBD8
		[CLSCompliant(false)]
		[Obsolete("Use static Multiply() method instead.")]
		public void Scale(ref Vector4d scale)
		{
			this.X *= scale.X;
			this.Y *= scale.Y;
			this.Z *= scale.Z;
			this.W *= scale.W;
		}

		// Token: 0x06004193 RID: 16787 RVA: 0x000B0A34 File Offset: 0x000AEC34
		[Obsolete("Use static Subtract() method instead.")]
		public static Vector4d Sub(Vector4d a, Vector4d b)
		{
			a.X -= b.X;
			a.Y -= b.Y;
			a.Z -= b.Z;
			a.W -= b.W;
			return a;
		}

		// Token: 0x06004194 RID: 16788 RVA: 0x000B0A98 File Offset: 0x000AEC98
		[Obsolete("Use static Subtract() method instead.")]
		public static void Sub(ref Vector4d a, ref Vector4d b, out Vector4d result)
		{
			result.X = a.X - b.X;
			result.Y = a.Y - b.Y;
			result.Z = a.Z - b.Z;
			result.W = a.W - b.W;
		}

		// Token: 0x06004195 RID: 16789 RVA: 0x000B0AF4 File Offset: 0x000AECF4
		[Obsolete("Use static Multiply() method instead.")]
		public static Vector4d Mult(Vector4d a, double f)
		{
			a.X *= f;
			a.Y *= f;
			a.Z *= f;
			a.W *= f;
			return a;
		}

		// Token: 0x06004196 RID: 16790 RVA: 0x000B0B34 File Offset: 0x000AED34
		[Obsolete("Use static Multiply() method instead.")]
		public static void Mult(ref Vector4d a, double f, out Vector4d result)
		{
			result.X = a.X * f;
			result.Y = a.Y * f;
			result.Z = a.Z * f;
			result.W = a.W * f;
		}

		// Token: 0x06004197 RID: 16791 RVA: 0x000B0B70 File Offset: 0x000AED70
		[Obsolete("Use static Divide() method instead.")]
		public static Vector4d Div(Vector4d a, double f)
		{
			double num = 1.0 / f;
			a.X *= num;
			a.Y *= num;
			a.Z *= num;
			a.W *= num;
			return a;
		}

		// Token: 0x06004198 RID: 16792 RVA: 0x000B0BC8 File Offset: 0x000AEDC8
		[Obsolete("Use static Divide() method instead.")]
		public static void Div(ref Vector4d a, double f, out Vector4d result)
		{
			double num = 1.0 / f;
			result.X = a.X * num;
			result.Y = a.Y * num;
			result.Z = a.Z * num;
			result.W = a.W * num;
		}

		// Token: 0x06004199 RID: 16793 RVA: 0x000B0C1C File Offset: 0x000AEE1C
		public static Vector4d Add(Vector4d a, Vector4d b)
		{
			Vector4d.Add(ref a, ref b, out a);
			return a;
		}

		// Token: 0x0600419A RID: 16794 RVA: 0x000B0C2C File Offset: 0x000AEE2C
		public static void Add(ref Vector4d a, ref Vector4d b, out Vector4d result)
		{
			result = new Vector4d(a.X + b.X, a.Y + b.Y, a.Z + b.Z, a.W + b.W);
		}

		// Token: 0x0600419B RID: 16795 RVA: 0x000B0C78 File Offset: 0x000AEE78
		public static Vector4d Subtract(Vector4d a, Vector4d b)
		{
			Vector4d.Subtract(ref a, ref b, out a);
			return a;
		}

		// Token: 0x0600419C RID: 16796 RVA: 0x000B0C88 File Offset: 0x000AEE88
		public static void Subtract(ref Vector4d a, ref Vector4d b, out Vector4d result)
		{
			result = new Vector4d(a.X - b.X, a.Y - b.Y, a.Z - b.Z, a.W - b.W);
		}

		// Token: 0x0600419D RID: 16797 RVA: 0x000B0CD4 File Offset: 0x000AEED4
		public static Vector4d Multiply(Vector4d vector, double scale)
		{
			Vector4d.Multiply(ref vector, scale, out vector);
			return vector;
		}

		// Token: 0x0600419E RID: 16798 RVA: 0x000B0CE4 File Offset: 0x000AEEE4
		public static void Multiply(ref Vector4d vector, double scale, out Vector4d result)
		{
			result = new Vector4d(vector.X * scale, vector.Y * scale, vector.Z * scale, vector.W * scale);
		}

		// Token: 0x0600419F RID: 16799 RVA: 0x000B0D14 File Offset: 0x000AEF14
		public static Vector4d Multiply(Vector4d vector, Vector4d scale)
		{
			Vector4d.Multiply(ref vector, ref scale, out vector);
			return vector;
		}

		// Token: 0x060041A0 RID: 16800 RVA: 0x000B0D24 File Offset: 0x000AEF24
		public static void Multiply(ref Vector4d vector, ref Vector4d scale, out Vector4d result)
		{
			result = new Vector4d(vector.X * scale.X, vector.Y * scale.Y, vector.Z * scale.Z, vector.W * scale.W);
		}

		// Token: 0x060041A1 RID: 16801 RVA: 0x000B0D70 File Offset: 0x000AEF70
		public static Vector4d Divide(Vector4d vector, double scale)
		{
			Vector4d.Divide(ref vector, scale, out vector);
			return vector;
		}

		// Token: 0x060041A2 RID: 16802 RVA: 0x000B0D80 File Offset: 0x000AEF80
		public static void Divide(ref Vector4d vector, double scale, out Vector4d result)
		{
			Vector4d.Multiply(ref vector, 1.0 / scale, out result);
		}

		// Token: 0x060041A3 RID: 16803 RVA: 0x000B0D94 File Offset: 0x000AEF94
		public static Vector4d Divide(Vector4d vector, Vector4d scale)
		{
			Vector4d.Divide(ref vector, ref scale, out vector);
			return vector;
		}

		// Token: 0x060041A4 RID: 16804 RVA: 0x000B0DA4 File Offset: 0x000AEFA4
		public static void Divide(ref Vector4d vector, ref Vector4d scale, out Vector4d result)
		{
			result = new Vector4d(vector.X / scale.X, vector.Y / scale.Y, vector.Z / scale.Z, vector.W / scale.W);
		}

		// Token: 0x060041A5 RID: 16805 RVA: 0x000B0DF0 File Offset: 0x000AEFF0
		public static Vector4d Min(Vector4d a, Vector4d b)
		{
			a.X = ((a.X < b.X) ? a.X : b.X);
			a.Y = ((a.Y < b.Y) ? a.Y : b.Y);
			a.Z = ((a.Z < b.Z) ? a.Z : b.Z);
			a.W = ((a.W < b.W) ? a.W : b.W);
			return a;
		}

		// Token: 0x060041A6 RID: 16806 RVA: 0x000B0E9C File Offset: 0x000AF09C
		public static void Min(ref Vector4d a, ref Vector4d b, out Vector4d result)
		{
			result.X = ((a.X < b.X) ? a.X : b.X);
			result.Y = ((a.Y < b.Y) ? a.Y : b.Y);
			result.Z = ((a.Z < b.Z) ? a.Z : b.Z);
			result.W = ((a.W < b.W) ? a.W : b.W);
		}

		// Token: 0x060041A7 RID: 16807 RVA: 0x000B0F34 File Offset: 0x000AF134
		public static Vector4d Max(Vector4d a, Vector4d b)
		{
			a.X = ((a.X > b.X) ? a.X : b.X);
			a.Y = ((a.Y > b.Y) ? a.Y : b.Y);
			a.Z = ((a.Z > b.Z) ? a.Z : b.Z);
			a.W = ((a.W > b.W) ? a.W : b.W);
			return a;
		}

		// Token: 0x060041A8 RID: 16808 RVA: 0x000B0FE0 File Offset: 0x000AF1E0
		public static void Max(ref Vector4d a, ref Vector4d b, out Vector4d result)
		{
			result.X = ((a.X > b.X) ? a.X : b.X);
			result.Y = ((a.Y > b.Y) ? a.Y : b.Y);
			result.Z = ((a.Z > b.Z) ? a.Z : b.Z);
			result.W = ((a.W > b.W) ? a.W : b.W);
		}

		// Token: 0x060041A9 RID: 16809 RVA: 0x000B1078 File Offset: 0x000AF278
		public static Vector4d Clamp(Vector4d vec, Vector4d min, Vector4d max)
		{
			vec.X = ((vec.X < min.X) ? min.X : ((vec.X > max.X) ? max.X : vec.X));
			vec.Y = ((vec.Y < min.Y) ? min.Y : ((vec.Y > max.Y) ? max.Y : vec.Y));
			vec.Z = ((vec.X < min.Z) ? min.Z : ((vec.Z > max.Z) ? max.Z : vec.Z));
			vec.W = ((vec.Y < min.W) ? min.W : ((vec.W > max.W) ? max.W : vec.W));
			return vec;
		}

		// Token: 0x060041AA RID: 16810 RVA: 0x000B1188 File Offset: 0x000AF388
		public static void Clamp(ref Vector4d vec, ref Vector4d min, ref Vector4d max, out Vector4d result)
		{
			result.X = ((vec.X < min.X) ? min.X : ((vec.X > max.X) ? max.X : vec.X));
			result.Y = ((vec.Y < min.Y) ? min.Y : ((vec.Y > max.Y) ? max.Y : vec.Y));
			result.Z = ((vec.X < min.Z) ? min.Z : ((vec.Z > max.Z) ? max.Z : vec.Z));
			result.W = ((vec.Y < min.W) ? min.W : ((vec.W > max.W) ? max.W : vec.W));
		}

		// Token: 0x060041AB RID: 16811 RVA: 0x000B1278 File Offset: 0x000AF478
		public static Vector4d Normalize(Vector4d vec)
		{
			double num = 1.0 / vec.Length;
			vec.X *= num;
			vec.Y *= num;
			vec.Z *= num;
			vec.W *= num;
			return vec;
		}

		// Token: 0x060041AC RID: 16812 RVA: 0x000B12D4 File Offset: 0x000AF4D4
		public static void Normalize(ref Vector4d vec, out Vector4d result)
		{
			double num = 1.0 / vec.Length;
			result.X = vec.X * num;
			result.Y = vec.Y * num;
			result.Z = vec.Z * num;
			result.W = vec.W * num;
		}

		// Token: 0x060041AD RID: 16813 RVA: 0x000B132C File Offset: 0x000AF52C
		public static Vector4d NormalizeFast(Vector4d vec)
		{
			double num = MathHelper.InverseSqrtFast(vec.X * vec.X + vec.Y * vec.Y + vec.Z * vec.Z + vec.W * vec.W);
			vec.X *= num;
			vec.Y *= num;
			vec.Z *= num;
			vec.W *= num;
			return vec;
		}

		// Token: 0x060041AE RID: 16814 RVA: 0x000B13BC File Offset: 0x000AF5BC
		public static void NormalizeFast(ref Vector4d vec, out Vector4d result)
		{
			double num = MathHelper.InverseSqrtFast(vec.X * vec.X + vec.Y * vec.Y + vec.Z * vec.Z + vec.W * vec.W);
			result.X = vec.X * num;
			result.Y = vec.Y * num;
			result.Z = vec.Z * num;
			result.W = vec.W * num;
		}

		// Token: 0x060041AF RID: 16815 RVA: 0x000B1440 File Offset: 0x000AF640
		public static double Dot(Vector4d left, Vector4d right)
		{
			return left.X * right.X + left.Y * right.Y + left.Z * right.Z + left.W * right.W;
		}

		// Token: 0x060041B0 RID: 16816 RVA: 0x000B148C File Offset: 0x000AF68C
		public static void Dot(ref Vector4d left, ref Vector4d right, out double result)
		{
			result = left.X * right.X + left.Y * right.Y + left.Z * right.Z + left.W * right.W;
		}

		// Token: 0x060041B1 RID: 16817 RVA: 0x000B14C8 File Offset: 0x000AF6C8
		public static Vector4d Lerp(Vector4d a, Vector4d b, double blend)
		{
			a.X = blend * (b.X - a.X) + a.X;
			a.Y = blend * (b.Y - a.Y) + a.Y;
			a.Z = blend * (b.Z - a.Z) + a.Z;
			a.W = blend * (b.W - a.W) + a.W;
			return a;
		}

		// Token: 0x060041B2 RID: 16818 RVA: 0x000B1558 File Offset: 0x000AF758
		public static void Lerp(ref Vector4d a, ref Vector4d b, double blend, out Vector4d result)
		{
			result.X = blend * (b.X - a.X) + a.X;
			result.Y = blend * (b.Y - a.Y) + a.Y;
			result.Z = blend * (b.Z - a.Z) + a.Z;
			result.W = blend * (b.W - a.W) + a.W;
		}

		// Token: 0x060041B3 RID: 16819 RVA: 0x000B15D8 File Offset: 0x000AF7D8
		public static Vector4d BaryCentric(Vector4d a, Vector4d b, Vector4d c, double u, double v)
		{
			return a + u * (b - a) + v * (c - a);
		}

		// Token: 0x060041B4 RID: 16820 RVA: 0x000B1600 File Offset: 0x000AF800
		public static void BaryCentric(ref Vector4d a, ref Vector4d b, ref Vector4d c, double u, double v, out Vector4d result)
		{
			result = a;
			Vector4d vector4d = b;
			Vector4d.Subtract(ref vector4d, ref a, out vector4d);
			Vector4d.Multiply(ref vector4d, u, out vector4d);
			Vector4d.Add(ref result, ref vector4d, out result);
			vector4d = c;
			Vector4d.Subtract(ref vector4d, ref a, out vector4d);
			Vector4d.Multiply(ref vector4d, v, out vector4d);
			Vector4d.Add(ref result, ref vector4d, out result);
		}

		// Token: 0x060041B5 RID: 16821 RVA: 0x000B1668 File Offset: 0x000AF868
		public static Vector4d Transform(Vector4d vec, Matrix4d mat)
		{
			Vector4d result;
			Vector4d.Transform(ref vec, ref mat, out result);
			return result;
		}

		// Token: 0x060041B6 RID: 16822 RVA: 0x000B1684 File Offset: 0x000AF884
		public static void Transform(ref Vector4d vec, ref Matrix4d mat, out Vector4d result)
		{
			result = new Vector4d(vec.X * mat.Row0.X + vec.Y * mat.Row1.X + vec.Z * mat.Row2.X + vec.W * mat.Row3.X, vec.X * mat.Row0.Y + vec.Y * mat.Row1.Y + vec.Z * mat.Row2.Y + vec.W * mat.Row3.Y, vec.X * mat.Row0.Z + vec.Y * mat.Row1.Z + vec.Z * mat.Row2.Z + vec.W * mat.Row3.Z, vec.X * mat.Row0.W + vec.Y * mat.Row1.W + vec.Z * mat.Row2.W + vec.W * mat.Row3.W);
		}

		// Token: 0x060041B7 RID: 16823 RVA: 0x000B17C8 File Offset: 0x000AF9C8
		public static Vector4d Transform(Vector4d vec, Quaterniond quat)
		{
			Vector4d result;
			Vector4d.Transform(ref vec, ref quat, out result);
			return result;
		}

		// Token: 0x060041B8 RID: 16824 RVA: 0x000B17E4 File Offset: 0x000AF9E4
		public static void Transform(ref Vector4d vec, ref Quaterniond quat, out Vector4d result)
		{
			Quaterniond quaterniond = new Quaterniond(vec.X, vec.Y, vec.Z, vec.W);
			Quaterniond quaterniond2;
			Quaterniond.Invert(ref quat, out quaterniond2);
			Quaterniond quaterniond3;
			Quaterniond.Multiply(ref quat, ref quaterniond, out quaterniond3);
			Quaterniond.Multiply(ref quaterniond3, ref quaterniond2, out quaterniond);
			result = new Vector4d(quaterniond.X, quaterniond.Y, quaterniond.Z, quaterniond.W);
		}

		// Token: 0x17000373 RID: 883
		// (get) Token: 0x060041B9 RID: 16825 RVA: 0x000B185C File Offset: 0x000AFA5C
		// (set) Token: 0x060041BA RID: 16826 RVA: 0x000B1870 File Offset: 0x000AFA70
		[XmlIgnore]
		public Vector2d Xy
		{
			get
			{
				return new Vector2d(this.X, this.Y);
			}
			set
			{
				this.X = value.X;
				this.Y = value.Y;
			}
		}

		// Token: 0x17000374 RID: 884
		// (get) Token: 0x060041BB RID: 16827 RVA: 0x000B188C File Offset: 0x000AFA8C
		// (set) Token: 0x060041BC RID: 16828 RVA: 0x000B18A0 File Offset: 0x000AFAA0
		[XmlIgnore]
		public Vector2d Xz
		{
			get
			{
				return new Vector2d(this.X, this.Z);
			}
			set
			{
				this.X = value.X;
				this.Z = value.Y;
			}
		}

		// Token: 0x17000375 RID: 885
		// (get) Token: 0x060041BD RID: 16829 RVA: 0x000B18BC File Offset: 0x000AFABC
		// (set) Token: 0x060041BE RID: 16830 RVA: 0x000B18D0 File Offset: 0x000AFAD0
		[XmlIgnore]
		public Vector2d Xw
		{
			get
			{
				return new Vector2d(this.X, this.W);
			}
			set
			{
				this.X = value.X;
				this.W = value.Y;
			}
		}

		// Token: 0x17000376 RID: 886
		// (get) Token: 0x060041BF RID: 16831 RVA: 0x000B18EC File Offset: 0x000AFAEC
		// (set) Token: 0x060041C0 RID: 16832 RVA: 0x000B1900 File Offset: 0x000AFB00
		[XmlIgnore]
		public Vector2d Yx
		{
			get
			{
				return new Vector2d(this.Y, this.X);
			}
			set
			{
				this.Y = value.X;
				this.X = value.Y;
			}
		}

		// Token: 0x17000377 RID: 887
		// (get) Token: 0x060041C1 RID: 16833 RVA: 0x000B191C File Offset: 0x000AFB1C
		// (set) Token: 0x060041C2 RID: 16834 RVA: 0x000B1930 File Offset: 0x000AFB30
		[XmlIgnore]
		public Vector2d Yz
		{
			get
			{
				return new Vector2d(this.Y, this.Z);
			}
			set
			{
				this.Y = value.X;
				this.Z = value.Y;
			}
		}

		// Token: 0x17000378 RID: 888
		// (get) Token: 0x060041C3 RID: 16835 RVA: 0x000B194C File Offset: 0x000AFB4C
		// (set) Token: 0x060041C4 RID: 16836 RVA: 0x000B1960 File Offset: 0x000AFB60
		[XmlIgnore]
		public Vector2d Yw
		{
			get
			{
				return new Vector2d(this.Y, this.W);
			}
			set
			{
				this.Y = value.X;
				this.W = value.Y;
			}
		}

		// Token: 0x17000379 RID: 889
		// (get) Token: 0x060041C5 RID: 16837 RVA: 0x000B197C File Offset: 0x000AFB7C
		// (set) Token: 0x060041C6 RID: 16838 RVA: 0x000B1990 File Offset: 0x000AFB90
		[XmlIgnore]
		public Vector2d Zx
		{
			get
			{
				return new Vector2d(this.Z, this.X);
			}
			set
			{
				this.Z = value.X;
				this.X = value.Y;
			}
		}

		// Token: 0x1700037A RID: 890
		// (get) Token: 0x060041C7 RID: 16839 RVA: 0x000B19AC File Offset: 0x000AFBAC
		// (set) Token: 0x060041C8 RID: 16840 RVA: 0x000B19C0 File Offset: 0x000AFBC0
		[XmlIgnore]
		public Vector2d Zy
		{
			get
			{
				return new Vector2d(this.Z, this.Y);
			}
			set
			{
				this.Z = value.X;
				this.Y = value.Y;
			}
		}

		// Token: 0x1700037B RID: 891
		// (get) Token: 0x060041C9 RID: 16841 RVA: 0x000B19DC File Offset: 0x000AFBDC
		// (set) Token: 0x060041CA RID: 16842 RVA: 0x000B19F0 File Offset: 0x000AFBF0
		[XmlIgnore]
		public Vector2d Zw
		{
			get
			{
				return new Vector2d(this.Z, this.W);
			}
			set
			{
				this.Z = value.X;
				this.W = value.Y;
			}
		}

		// Token: 0x1700037C RID: 892
		// (get) Token: 0x060041CB RID: 16843 RVA: 0x000B1A0C File Offset: 0x000AFC0C
		// (set) Token: 0x060041CC RID: 16844 RVA: 0x000B1A20 File Offset: 0x000AFC20
		[XmlIgnore]
		public Vector2d Wx
		{
			get
			{
				return new Vector2d(this.W, this.X);
			}
			set
			{
				this.W = value.X;
				this.X = value.Y;
			}
		}

		// Token: 0x1700037D RID: 893
		// (get) Token: 0x060041CD RID: 16845 RVA: 0x000B1A3C File Offset: 0x000AFC3C
		// (set) Token: 0x060041CE RID: 16846 RVA: 0x000B1A50 File Offset: 0x000AFC50
		[XmlIgnore]
		public Vector2d Wy
		{
			get
			{
				return new Vector2d(this.W, this.Y);
			}
			set
			{
				this.W = value.X;
				this.Y = value.Y;
			}
		}

		// Token: 0x1700037E RID: 894
		// (get) Token: 0x060041CF RID: 16847 RVA: 0x000B1A6C File Offset: 0x000AFC6C
		// (set) Token: 0x060041D0 RID: 16848 RVA: 0x000B1A80 File Offset: 0x000AFC80
		[XmlIgnore]
		public Vector2d Wz
		{
			get
			{
				return new Vector2d(this.W, this.Z);
			}
			set
			{
				this.W = value.X;
				this.Z = value.Y;
			}
		}

		// Token: 0x1700037F RID: 895
		// (get) Token: 0x060041D1 RID: 16849 RVA: 0x000B1A9C File Offset: 0x000AFC9C
		// (set) Token: 0x060041D2 RID: 16850 RVA: 0x000B1AB8 File Offset: 0x000AFCB8
		[XmlIgnore]
		public Vector3d Xyz
		{
			get
			{
				return new Vector3d(this.X, this.Y, this.Z);
			}
			set
			{
				this.X = value.X;
				this.Y = value.Y;
				this.Z = value.Z;
			}
		}

		// Token: 0x17000380 RID: 896
		// (get) Token: 0x060041D3 RID: 16851 RVA: 0x000B1AE4 File Offset: 0x000AFCE4
		// (set) Token: 0x060041D4 RID: 16852 RVA: 0x000B1B00 File Offset: 0x000AFD00
		[XmlIgnore]
		public Vector3d Xyw
		{
			get
			{
				return new Vector3d(this.X, this.Y, this.W);
			}
			set
			{
				this.X = value.X;
				this.Y = value.Y;
				this.W = value.Z;
			}
		}

		// Token: 0x17000381 RID: 897
		// (get) Token: 0x060041D5 RID: 16853 RVA: 0x000B1B2C File Offset: 0x000AFD2C
		// (set) Token: 0x060041D6 RID: 16854 RVA: 0x000B1B48 File Offset: 0x000AFD48
		[XmlIgnore]
		public Vector3d Xzy
		{
			get
			{
				return new Vector3d(this.X, this.Z, this.Y);
			}
			set
			{
				this.X = value.X;
				this.Z = value.Y;
				this.Y = value.Z;
			}
		}

		// Token: 0x17000382 RID: 898
		// (get) Token: 0x060041D7 RID: 16855 RVA: 0x000B1B74 File Offset: 0x000AFD74
		// (set) Token: 0x060041D8 RID: 16856 RVA: 0x000B1B90 File Offset: 0x000AFD90
		[XmlIgnore]
		public Vector3d Xzw
		{
			get
			{
				return new Vector3d(this.X, this.Z, this.W);
			}
			set
			{
				this.X = value.X;
				this.Z = value.Y;
				this.W = value.Z;
			}
		}

		// Token: 0x17000383 RID: 899
		// (get) Token: 0x060041D9 RID: 16857 RVA: 0x000B1BBC File Offset: 0x000AFDBC
		// (set) Token: 0x060041DA RID: 16858 RVA: 0x000B1BD8 File Offset: 0x000AFDD8
		[XmlIgnore]
		public Vector3d Xwy
		{
			get
			{
				return new Vector3d(this.X, this.W, this.Y);
			}
			set
			{
				this.X = value.X;
				this.W = value.Y;
				this.Y = value.Z;
			}
		}

		// Token: 0x17000384 RID: 900
		// (get) Token: 0x060041DB RID: 16859 RVA: 0x000B1C04 File Offset: 0x000AFE04
		// (set) Token: 0x060041DC RID: 16860 RVA: 0x000B1C20 File Offset: 0x000AFE20
		[XmlIgnore]
		public Vector3d Xwz
		{
			get
			{
				return new Vector3d(this.X, this.W, this.Z);
			}
			set
			{
				this.X = value.X;
				this.W = value.Y;
				this.Z = value.Z;
			}
		}

		// Token: 0x17000385 RID: 901
		// (get) Token: 0x060041DD RID: 16861 RVA: 0x000B1C4C File Offset: 0x000AFE4C
		// (set) Token: 0x060041DE RID: 16862 RVA: 0x000B1C68 File Offset: 0x000AFE68
		[XmlIgnore]
		public Vector3d Yxz
		{
			get
			{
				return new Vector3d(this.Y, this.X, this.Z);
			}
			set
			{
				this.Y = value.X;
				this.X = value.Y;
				this.Z = value.Z;
			}
		}

		// Token: 0x17000386 RID: 902
		// (get) Token: 0x060041DF RID: 16863 RVA: 0x000B1C94 File Offset: 0x000AFE94
		// (set) Token: 0x060041E0 RID: 16864 RVA: 0x000B1CB0 File Offset: 0x000AFEB0
		[XmlIgnore]
		public Vector3d Yxw
		{
			get
			{
				return new Vector3d(this.Y, this.X, this.W);
			}
			set
			{
				this.Y = value.X;
				this.X = value.Y;
				this.W = value.Z;
			}
		}

		// Token: 0x17000387 RID: 903
		// (get) Token: 0x060041E1 RID: 16865 RVA: 0x000B1CDC File Offset: 0x000AFEDC
		// (set) Token: 0x060041E2 RID: 16866 RVA: 0x000B1CF8 File Offset: 0x000AFEF8
		[XmlIgnore]
		public Vector3d Yzx
		{
			get
			{
				return new Vector3d(this.Y, this.Z, this.X);
			}
			set
			{
				this.Y = value.X;
				this.Z = value.Y;
				this.X = value.Z;
			}
		}

		// Token: 0x17000388 RID: 904
		// (get) Token: 0x060041E3 RID: 16867 RVA: 0x000B1D24 File Offset: 0x000AFF24
		// (set) Token: 0x060041E4 RID: 16868 RVA: 0x000B1D40 File Offset: 0x000AFF40
		[XmlIgnore]
		public Vector3d Yzw
		{
			get
			{
				return new Vector3d(this.Y, this.Z, this.W);
			}
			set
			{
				this.Y = value.X;
				this.Z = value.Y;
				this.W = value.Z;
			}
		}

		// Token: 0x17000389 RID: 905
		// (get) Token: 0x060041E5 RID: 16869 RVA: 0x000B1D6C File Offset: 0x000AFF6C
		// (set) Token: 0x060041E6 RID: 16870 RVA: 0x000B1D88 File Offset: 0x000AFF88
		[XmlIgnore]
		public Vector3d Ywx
		{
			get
			{
				return new Vector3d(this.Y, this.W, this.X);
			}
			set
			{
				this.Y = value.X;
				this.W = value.Y;
				this.X = value.Z;
			}
		}

		// Token: 0x1700038A RID: 906
		// (get) Token: 0x060041E7 RID: 16871 RVA: 0x000B1DB4 File Offset: 0x000AFFB4
		// (set) Token: 0x060041E8 RID: 16872 RVA: 0x000B1DD0 File Offset: 0x000AFFD0
		[XmlIgnore]
		public Vector3d Ywz
		{
			get
			{
				return new Vector3d(this.Y, this.W, this.Z);
			}
			set
			{
				this.Y = value.X;
				this.W = value.Y;
				this.Z = value.Z;
			}
		}

		// Token: 0x1700038B RID: 907
		// (get) Token: 0x060041E9 RID: 16873 RVA: 0x000B1DFC File Offset: 0x000AFFFC
		// (set) Token: 0x060041EA RID: 16874 RVA: 0x000B1E18 File Offset: 0x000B0018
		[XmlIgnore]
		public Vector3d Zxy
		{
			get
			{
				return new Vector3d(this.Z, this.X, this.Y);
			}
			set
			{
				this.Z = value.X;
				this.X = value.Y;
				this.Y = value.Z;
			}
		}

		// Token: 0x1700038C RID: 908
		// (get) Token: 0x060041EB RID: 16875 RVA: 0x000B1E44 File Offset: 0x000B0044
		// (set) Token: 0x060041EC RID: 16876 RVA: 0x000B1E60 File Offset: 0x000B0060
		[XmlIgnore]
		public Vector3d Zxw
		{
			get
			{
				return new Vector3d(this.Z, this.X, this.W);
			}
			set
			{
				this.Z = value.X;
				this.X = value.Y;
				this.W = value.Z;
			}
		}

		// Token: 0x1700038D RID: 909
		// (get) Token: 0x060041ED RID: 16877 RVA: 0x000B1E8C File Offset: 0x000B008C
		// (set) Token: 0x060041EE RID: 16878 RVA: 0x000B1EA8 File Offset: 0x000B00A8
		[XmlIgnore]
		public Vector3d Zyx
		{
			get
			{
				return new Vector3d(this.Z, this.Y, this.X);
			}
			set
			{
				this.Z = value.X;
				this.Y = value.Y;
				this.X = value.Z;
			}
		}

		// Token: 0x1700038E RID: 910
		// (get) Token: 0x060041EF RID: 16879 RVA: 0x000B1ED4 File Offset: 0x000B00D4
		// (set) Token: 0x060041F0 RID: 16880 RVA: 0x000B1EF0 File Offset: 0x000B00F0
		[XmlIgnore]
		public Vector3d Zyw
		{
			get
			{
				return new Vector3d(this.Z, this.Y, this.W);
			}
			set
			{
				this.Z = value.X;
				this.Y = value.Y;
				this.W = value.Z;
			}
		}

		// Token: 0x1700038F RID: 911
		// (get) Token: 0x060041F1 RID: 16881 RVA: 0x000B1F1C File Offset: 0x000B011C
		// (set) Token: 0x060041F2 RID: 16882 RVA: 0x000B1F38 File Offset: 0x000B0138
		[XmlIgnore]
		public Vector3d Zwx
		{
			get
			{
				return new Vector3d(this.Z, this.W, this.X);
			}
			set
			{
				this.Z = value.X;
				this.W = value.Y;
				this.X = value.Z;
			}
		}

		// Token: 0x17000390 RID: 912
		// (get) Token: 0x060041F3 RID: 16883 RVA: 0x000B1F64 File Offset: 0x000B0164
		// (set) Token: 0x060041F4 RID: 16884 RVA: 0x000B1F80 File Offset: 0x000B0180
		[XmlIgnore]
		public Vector3d Zwy
		{
			get
			{
				return new Vector3d(this.Z, this.W, this.Y);
			}
			set
			{
				this.Z = value.X;
				this.W = value.Y;
				this.Y = value.Z;
			}
		}

		// Token: 0x17000391 RID: 913
		// (get) Token: 0x060041F5 RID: 16885 RVA: 0x000B1FAC File Offset: 0x000B01AC
		// (set) Token: 0x060041F6 RID: 16886 RVA: 0x000B1FC8 File Offset: 0x000B01C8
		[XmlIgnore]
		public Vector3d Wxy
		{
			get
			{
				return new Vector3d(this.W, this.X, this.Y);
			}
			set
			{
				this.W = value.X;
				this.X = value.Y;
				this.Y = value.Z;
			}
		}

		// Token: 0x17000392 RID: 914
		// (get) Token: 0x060041F7 RID: 16887 RVA: 0x000B1FF4 File Offset: 0x000B01F4
		// (set) Token: 0x060041F8 RID: 16888 RVA: 0x000B2010 File Offset: 0x000B0210
		[XmlIgnore]
		public Vector3d Wxz
		{
			get
			{
				return new Vector3d(this.W, this.X, this.Z);
			}
			set
			{
				this.W = value.X;
				this.X = value.Y;
				this.Z = value.Z;
			}
		}

		// Token: 0x17000393 RID: 915
		// (get) Token: 0x060041F9 RID: 16889 RVA: 0x000B203C File Offset: 0x000B023C
		// (set) Token: 0x060041FA RID: 16890 RVA: 0x000B2058 File Offset: 0x000B0258
		[XmlIgnore]
		public Vector3d Wyx
		{
			get
			{
				return new Vector3d(this.W, this.Y, this.X);
			}
			set
			{
				this.W = value.X;
				this.Y = value.Y;
				this.X = value.Z;
			}
		}

		// Token: 0x17000394 RID: 916
		// (get) Token: 0x060041FB RID: 16891 RVA: 0x000B2084 File Offset: 0x000B0284
		// (set) Token: 0x060041FC RID: 16892 RVA: 0x000B20A0 File Offset: 0x000B02A0
		[XmlIgnore]
		public Vector3d Wyz
		{
			get
			{
				return new Vector3d(this.W, this.Y, this.Z);
			}
			set
			{
				this.W = value.X;
				this.Y = value.Y;
				this.Z = value.Z;
			}
		}

		// Token: 0x17000395 RID: 917
		// (get) Token: 0x060041FD RID: 16893 RVA: 0x000B20CC File Offset: 0x000B02CC
		// (set) Token: 0x060041FE RID: 16894 RVA: 0x000B20E8 File Offset: 0x000B02E8
		[XmlIgnore]
		public Vector3d Wzx
		{
			get
			{
				return new Vector3d(this.W, this.Z, this.X);
			}
			set
			{
				this.W = value.X;
				this.Z = value.Y;
				this.X = value.Z;
			}
		}

		// Token: 0x17000396 RID: 918
		// (get) Token: 0x060041FF RID: 16895 RVA: 0x000B2114 File Offset: 0x000B0314
		// (set) Token: 0x06004200 RID: 16896 RVA: 0x000B2130 File Offset: 0x000B0330
		[XmlIgnore]
		public Vector3d Wzy
		{
			get
			{
				return new Vector3d(this.W, this.Z, this.Y);
			}
			set
			{
				this.W = value.X;
				this.Z = value.Y;
				this.Y = value.Z;
			}
		}

		// Token: 0x17000397 RID: 919
		// (get) Token: 0x06004201 RID: 16897 RVA: 0x000B215C File Offset: 0x000B035C
		// (set) Token: 0x06004202 RID: 16898 RVA: 0x000B217C File Offset: 0x000B037C
		[XmlIgnore]
		public Vector4d Xywz
		{
			get
			{
				return new Vector4d(this.X, this.Y, this.W, this.Z);
			}
			set
			{
				this.X = value.X;
				this.Y = value.Y;
				this.W = value.Z;
				this.Z = value.W;
			}
		}

		// Token: 0x17000398 RID: 920
		// (get) Token: 0x06004203 RID: 16899 RVA: 0x000B21B4 File Offset: 0x000B03B4
		// (set) Token: 0x06004204 RID: 16900 RVA: 0x000B21D4 File Offset: 0x000B03D4
		[XmlIgnore]
		public Vector4d Xzyw
		{
			get
			{
				return new Vector4d(this.X, this.Z, this.Y, this.W);
			}
			set
			{
				this.X = value.X;
				this.Z = value.Y;
				this.Y = value.Z;
				this.W = value.W;
			}
		}

		// Token: 0x17000399 RID: 921
		// (get) Token: 0x06004205 RID: 16901 RVA: 0x000B220C File Offset: 0x000B040C
		// (set) Token: 0x06004206 RID: 16902 RVA: 0x000B222C File Offset: 0x000B042C
		[XmlIgnore]
		public Vector4d Xzwy
		{
			get
			{
				return new Vector4d(this.X, this.Z, this.W, this.Y);
			}
			set
			{
				this.X = value.X;
				this.Z = value.Y;
				this.W = value.Z;
				this.Y = value.W;
			}
		}

		// Token: 0x1700039A RID: 922
		// (get) Token: 0x06004207 RID: 16903 RVA: 0x000B2264 File Offset: 0x000B0464
		// (set) Token: 0x06004208 RID: 16904 RVA: 0x000B2284 File Offset: 0x000B0484
		[XmlIgnore]
		public Vector4d Xwyz
		{
			get
			{
				return new Vector4d(this.X, this.W, this.Y, this.Z);
			}
			set
			{
				this.X = value.X;
				this.W = value.Y;
				this.Y = value.Z;
				this.Z = value.W;
			}
		}

		// Token: 0x1700039B RID: 923
		// (get) Token: 0x06004209 RID: 16905 RVA: 0x000B22BC File Offset: 0x000B04BC
		// (set) Token: 0x0600420A RID: 16906 RVA: 0x000B22DC File Offset: 0x000B04DC
		[XmlIgnore]
		public Vector4d Xwzy
		{
			get
			{
				return new Vector4d(this.X, this.W, this.Z, this.Y);
			}
			set
			{
				this.X = value.X;
				this.W = value.Y;
				this.Z = value.Z;
				this.Y = value.W;
			}
		}

		// Token: 0x1700039C RID: 924
		// (get) Token: 0x0600420B RID: 16907 RVA: 0x000B2314 File Offset: 0x000B0514
		// (set) Token: 0x0600420C RID: 16908 RVA: 0x000B2334 File Offset: 0x000B0534
		[XmlIgnore]
		public Vector4d Yxzw
		{
			get
			{
				return new Vector4d(this.Y, this.X, this.Z, this.W);
			}
			set
			{
				this.Y = value.X;
				this.X = value.Y;
				this.Z = value.Z;
				this.W = value.W;
			}
		}

		// Token: 0x1700039D RID: 925
		// (get) Token: 0x0600420D RID: 16909 RVA: 0x000B236C File Offset: 0x000B056C
		// (set) Token: 0x0600420E RID: 16910 RVA: 0x000B238C File Offset: 0x000B058C
		[XmlIgnore]
		public Vector4d Yxwz
		{
			get
			{
				return new Vector4d(this.Y, this.X, this.W, this.Z);
			}
			set
			{
				this.Y = value.X;
				this.X = value.Y;
				this.W = value.Z;
				this.Z = value.W;
			}
		}

		// Token: 0x1700039E RID: 926
		// (get) Token: 0x0600420F RID: 16911 RVA: 0x000B23C4 File Offset: 0x000B05C4
		// (set) Token: 0x06004210 RID: 16912 RVA: 0x000B23E4 File Offset: 0x000B05E4
		[XmlIgnore]
		public Vector4d Yyzw
		{
			get
			{
				return new Vector4d(this.Y, this.Y, this.Z, this.W);
			}
			set
			{
				this.X = value.X;
				this.Y = value.Y;
				this.Z = value.Z;
				this.W = value.W;
			}
		}

		// Token: 0x1700039F RID: 927
		// (get) Token: 0x06004211 RID: 16913 RVA: 0x000B241C File Offset: 0x000B061C
		// (set) Token: 0x06004212 RID: 16914 RVA: 0x000B243C File Offset: 0x000B063C
		[XmlIgnore]
		public Vector4d Yywz
		{
			get
			{
				return new Vector4d(this.Y, this.Y, this.W, this.Z);
			}
			set
			{
				this.X = value.X;
				this.Y = value.Y;
				this.W = value.Z;
				this.Z = value.W;
			}
		}

		// Token: 0x170003A0 RID: 928
		// (get) Token: 0x06004213 RID: 16915 RVA: 0x000B2474 File Offset: 0x000B0674
		// (set) Token: 0x06004214 RID: 16916 RVA: 0x000B2494 File Offset: 0x000B0694
		[XmlIgnore]
		public Vector4d Yzxw
		{
			get
			{
				return new Vector4d(this.Y, this.Z, this.X, this.W);
			}
			set
			{
				this.Y = value.X;
				this.Z = value.Y;
				this.X = value.Z;
				this.W = value.W;
			}
		}

		// Token: 0x170003A1 RID: 929
		// (get) Token: 0x06004215 RID: 16917 RVA: 0x000B24CC File Offset: 0x000B06CC
		// (set) Token: 0x06004216 RID: 16918 RVA: 0x000B24EC File Offset: 0x000B06EC
		[XmlIgnore]
		public Vector4d Yzwx
		{
			get
			{
				return new Vector4d(this.Y, this.Z, this.W, this.X);
			}
			set
			{
				this.Y = value.X;
				this.Z = value.Y;
				this.W = value.Z;
				this.X = value.W;
			}
		}

		// Token: 0x170003A2 RID: 930
		// (get) Token: 0x06004217 RID: 16919 RVA: 0x000B2524 File Offset: 0x000B0724
		// (set) Token: 0x06004218 RID: 16920 RVA: 0x000B2544 File Offset: 0x000B0744
		[XmlIgnore]
		public Vector4d Ywxz
		{
			get
			{
				return new Vector4d(this.Y, this.W, this.X, this.Z);
			}
			set
			{
				this.Y = value.X;
				this.W = value.Y;
				this.X = value.Z;
				this.Z = value.W;
			}
		}

		// Token: 0x170003A3 RID: 931
		// (get) Token: 0x06004219 RID: 16921 RVA: 0x000B257C File Offset: 0x000B077C
		// (set) Token: 0x0600421A RID: 16922 RVA: 0x000B259C File Offset: 0x000B079C
		[XmlIgnore]
		public Vector4d Ywzx
		{
			get
			{
				return new Vector4d(this.Y, this.W, this.Z, this.X);
			}
			set
			{
				this.Y = value.X;
				this.W = value.Y;
				this.Z = value.Z;
				this.X = value.W;
			}
		}

		// Token: 0x170003A4 RID: 932
		// (get) Token: 0x0600421B RID: 16923 RVA: 0x000B25D4 File Offset: 0x000B07D4
		// (set) Token: 0x0600421C RID: 16924 RVA: 0x000B25F4 File Offset: 0x000B07F4
		[XmlIgnore]
		public Vector4d Zxyw
		{
			get
			{
				return new Vector4d(this.Z, this.X, this.Y, this.W);
			}
			set
			{
				this.Z = value.X;
				this.X = value.Y;
				this.Y = value.Z;
				this.W = value.W;
			}
		}

		// Token: 0x170003A5 RID: 933
		// (get) Token: 0x0600421D RID: 16925 RVA: 0x000B262C File Offset: 0x000B082C
		// (set) Token: 0x0600421E RID: 16926 RVA: 0x000B264C File Offset: 0x000B084C
		[XmlIgnore]
		public Vector4d Zxwy
		{
			get
			{
				return new Vector4d(this.Z, this.X, this.W, this.Y);
			}
			set
			{
				this.Z = value.X;
				this.X = value.Y;
				this.W = value.Z;
				this.Y = value.W;
			}
		}

		// Token: 0x170003A6 RID: 934
		// (get) Token: 0x0600421F RID: 16927 RVA: 0x000B2684 File Offset: 0x000B0884
		// (set) Token: 0x06004220 RID: 16928 RVA: 0x000B26A4 File Offset: 0x000B08A4
		[XmlIgnore]
		public Vector4d Zyxw
		{
			get
			{
				return new Vector4d(this.Z, this.Y, this.X, this.W);
			}
			set
			{
				this.Z = value.X;
				this.Y = value.Y;
				this.X = value.Z;
				this.W = value.W;
			}
		}

		// Token: 0x170003A7 RID: 935
		// (get) Token: 0x06004221 RID: 16929 RVA: 0x000B26DC File Offset: 0x000B08DC
		// (set) Token: 0x06004222 RID: 16930 RVA: 0x000B26FC File Offset: 0x000B08FC
		[XmlIgnore]
		public Vector4d Zywx
		{
			get
			{
				return new Vector4d(this.Z, this.Y, this.W, this.X);
			}
			set
			{
				this.Z = value.X;
				this.Y = value.Y;
				this.W = value.Z;
				this.X = value.W;
			}
		}

		// Token: 0x170003A8 RID: 936
		// (get) Token: 0x06004223 RID: 16931 RVA: 0x000B2734 File Offset: 0x000B0934
		// (set) Token: 0x06004224 RID: 16932 RVA: 0x000B2754 File Offset: 0x000B0954
		[XmlIgnore]
		public Vector4d Zwxy
		{
			get
			{
				return new Vector4d(this.Z, this.W, this.X, this.Y);
			}
			set
			{
				this.Z = value.X;
				this.W = value.Y;
				this.X = value.Z;
				this.Y = value.W;
			}
		}

		// Token: 0x170003A9 RID: 937
		// (get) Token: 0x06004225 RID: 16933 RVA: 0x000B278C File Offset: 0x000B098C
		// (set) Token: 0x06004226 RID: 16934 RVA: 0x000B27AC File Offset: 0x000B09AC
		[XmlIgnore]
		public Vector4d Zwyx
		{
			get
			{
				return new Vector4d(this.Z, this.W, this.Y, this.X);
			}
			set
			{
				this.Z = value.X;
				this.W = value.Y;
				this.Y = value.Z;
				this.X = value.W;
			}
		}

		// Token: 0x170003AA RID: 938
		// (get) Token: 0x06004227 RID: 16935 RVA: 0x000B27E4 File Offset: 0x000B09E4
		// (set) Token: 0x06004228 RID: 16936 RVA: 0x000B2804 File Offset: 0x000B0A04
		[XmlIgnore]
		public Vector4d Zwzy
		{
			get
			{
				return new Vector4d(this.Z, this.W, this.Z, this.Y);
			}
			set
			{
				this.X = value.X;
				this.W = value.Y;
				this.Z = value.Z;
				this.Y = value.W;
			}
		}

		// Token: 0x170003AB RID: 939
		// (get) Token: 0x06004229 RID: 16937 RVA: 0x000B283C File Offset: 0x000B0A3C
		// (set) Token: 0x0600422A RID: 16938 RVA: 0x000B285C File Offset: 0x000B0A5C
		[XmlIgnore]
		public Vector4d Wxyz
		{
			get
			{
				return new Vector4d(this.W, this.X, this.Y, this.Z);
			}
			set
			{
				this.W = value.X;
				this.X = value.Y;
				this.Y = value.Z;
				this.Z = value.W;
			}
		}

		// Token: 0x170003AC RID: 940
		// (get) Token: 0x0600422B RID: 16939 RVA: 0x000B2894 File Offset: 0x000B0A94
		// (set) Token: 0x0600422C RID: 16940 RVA: 0x000B28B4 File Offset: 0x000B0AB4
		[XmlIgnore]
		public Vector4d Wxzy
		{
			get
			{
				return new Vector4d(this.W, this.X, this.Z, this.Y);
			}
			set
			{
				this.W = value.X;
				this.X = value.Y;
				this.Z = value.Z;
				this.Y = value.W;
			}
		}

		// Token: 0x170003AD RID: 941
		// (get) Token: 0x0600422D RID: 16941 RVA: 0x000B28EC File Offset: 0x000B0AEC
		// (set) Token: 0x0600422E RID: 16942 RVA: 0x000B290C File Offset: 0x000B0B0C
		[XmlIgnore]
		public Vector4d Wyxz
		{
			get
			{
				return new Vector4d(this.W, this.Y, this.X, this.Z);
			}
			set
			{
				this.W = value.X;
				this.Y = value.Y;
				this.X = value.Z;
				this.Z = value.W;
			}
		}

		// Token: 0x170003AE RID: 942
		// (get) Token: 0x0600422F RID: 16943 RVA: 0x000B2944 File Offset: 0x000B0B44
		// (set) Token: 0x06004230 RID: 16944 RVA: 0x000B2964 File Offset: 0x000B0B64
		[XmlIgnore]
		public Vector4d Wyzx
		{
			get
			{
				return new Vector4d(this.W, this.Y, this.Z, this.X);
			}
			set
			{
				this.W = value.X;
				this.Y = value.Y;
				this.Z = value.Z;
				this.X = value.W;
			}
		}

		// Token: 0x170003AF RID: 943
		// (get) Token: 0x06004231 RID: 16945 RVA: 0x000B299C File Offset: 0x000B0B9C
		// (set) Token: 0x06004232 RID: 16946 RVA: 0x000B29BC File Offset: 0x000B0BBC
		[XmlIgnore]
		public Vector4d Wzxy
		{
			get
			{
				return new Vector4d(this.W, this.Z, this.X, this.Y);
			}
			set
			{
				this.W = value.X;
				this.Z = value.Y;
				this.X = value.Z;
				this.Y = value.W;
			}
		}

		// Token: 0x170003B0 RID: 944
		// (get) Token: 0x06004233 RID: 16947 RVA: 0x000B29F4 File Offset: 0x000B0BF4
		// (set) Token: 0x06004234 RID: 16948 RVA: 0x000B2A14 File Offset: 0x000B0C14
		[XmlIgnore]
		public Vector4d Wzyx
		{
			get
			{
				return new Vector4d(this.W, this.Z, this.Y, this.X);
			}
			set
			{
				this.W = value.X;
				this.Z = value.Y;
				this.Y = value.Z;
				this.X = value.W;
			}
		}

		// Token: 0x170003B1 RID: 945
		// (get) Token: 0x06004235 RID: 16949 RVA: 0x000B2A4C File Offset: 0x000B0C4C
		// (set) Token: 0x06004236 RID: 16950 RVA: 0x000B2A6C File Offset: 0x000B0C6C
		[XmlIgnore]
		public Vector4d Wzyw
		{
			get
			{
				return new Vector4d(this.W, this.Z, this.Y, this.W);
			}
			set
			{
				this.X = value.X;
				this.Z = value.Y;
				this.Y = value.Z;
				this.W = value.W;
			}
		}

		// Token: 0x06004237 RID: 16951 RVA: 0x000B2AA4 File Offset: 0x000B0CA4
		public static Vector4d operator +(Vector4d left, Vector4d right)
		{
			left.X += right.X;
			left.Y += right.Y;
			left.Z += right.Z;
			left.W += right.W;
			return left;
		}

		// Token: 0x06004238 RID: 16952 RVA: 0x000B2B08 File Offset: 0x000B0D08
		public static Vector4d operator -(Vector4d left, Vector4d right)
		{
			left.X -= right.X;
			left.Y -= right.Y;
			left.Z -= right.Z;
			left.W -= right.W;
			return left;
		}

		// Token: 0x06004239 RID: 16953 RVA: 0x000B2B6C File Offset: 0x000B0D6C
		public static Vector4d operator -(Vector4d vec)
		{
			vec.X = -vec.X;
			vec.Y = -vec.Y;
			vec.Z = -vec.Z;
			vec.W = -vec.W;
			return vec;
		}

		// Token: 0x0600423A RID: 16954 RVA: 0x000B2BAC File Offset: 0x000B0DAC
		public static Vector4d operator *(Vector4d vec, double scale)
		{
			vec.X *= scale;
			vec.Y *= scale;
			vec.Z *= scale;
			vec.W *= scale;
			return vec;
		}

		// Token: 0x0600423B RID: 16955 RVA: 0x000B2BEC File Offset: 0x000B0DEC
		public static Vector4d operator *(double scale, Vector4d vec)
		{
			vec.X *= scale;
			vec.Y *= scale;
			vec.Z *= scale;
			vec.W *= scale;
			return vec;
		}

		// Token: 0x0600423C RID: 16956 RVA: 0x000B2C2C File Offset: 0x000B0E2C
		public static Vector4d operator *(Vector4d vec, Vector4d scale)
		{
			vec.X *= scale.X;
			vec.Y *= scale.Y;
			vec.Z *= scale.Z;
			vec.W *= scale.W;
			return vec;
		}

		// Token: 0x0600423D RID: 16957 RVA: 0x000B2C90 File Offset: 0x000B0E90
		public static Vector4d operator /(Vector4d vec, double scale)
		{
			double num = 1.0 / scale;
			vec.X *= num;
			vec.Y *= num;
			vec.Z *= num;
			vec.W *= num;
			return vec;
		}

		// Token: 0x0600423E RID: 16958 RVA: 0x000B2CE8 File Offset: 0x000B0EE8
		public static bool operator ==(Vector4d left, Vector4d right)
		{
			return left.Equals(right);
		}

		// Token: 0x0600423F RID: 16959 RVA: 0x000B2CF4 File Offset: 0x000B0EF4
		public static bool operator !=(Vector4d left, Vector4d right)
		{
			return !left.Equals(right);
		}

		// Token: 0x06004240 RID: 16960 RVA: 0x000B2D04 File Offset: 0x000B0F04
		[CLSCompliant(false)]
		public unsafe static explicit operator double*(Vector4d v)
		{
			return &v.X;
		}

		// Token: 0x06004241 RID: 16961 RVA: 0x000B2D10 File Offset: 0x000B0F10
		public unsafe static explicit operator IntPtr(Vector4d v)
		{
			return (IntPtr)((void*)(&v.X));
		}

		// Token: 0x06004242 RID: 16962 RVA: 0x000B2D20 File Offset: 0x000B0F20
		public static explicit operator Vector4d(Vector4 v4)
		{
			return new Vector4d((double)v4.X, (double)v4.Y, (double)v4.Z, (double)v4.W);
		}

		// Token: 0x06004243 RID: 16963 RVA: 0x000B2D48 File Offset: 0x000B0F48
		public static explicit operator Vector4(Vector4d v4d)
		{
			return new Vector4((float)v4d.X, (float)v4d.Y, (float)v4d.Z, (float)v4d.W);
		}

		// Token: 0x06004244 RID: 16964 RVA: 0x000B2D70 File Offset: 0x000B0F70
		public override string ToString()
		{
			return string.Format("({0}{4} {1}{4} {2}{4} {3})", new object[]
			{
				this.X,
				this.Y,
				this.Z,
				this.W,
				Vector4d.listSeparator
			});
		}

		// Token: 0x06004245 RID: 16965 RVA: 0x000B2DD0 File Offset: 0x000B0FD0
		public override int GetHashCode()
		{
			return this.X.GetHashCode() ^ this.Y.GetHashCode() ^ this.Z.GetHashCode() ^ this.W.GetHashCode();
		}

		// Token: 0x06004246 RID: 16966 RVA: 0x000B2E04 File Offset: 0x000B1004
		public override bool Equals(object obj)
		{
			return obj is Vector4d && this.Equals((Vector4d)obj);
		}

		// Token: 0x06004247 RID: 16967 RVA: 0x000B2E1C File Offset: 0x000B101C
		public bool Equals(Vector4d other)
		{
			return this.X == other.X && this.Y == other.Y && this.Z == other.Z && this.W == other.W;
		}

		// Token: 0x04004E32 RID: 20018
		public double X;

		// Token: 0x04004E33 RID: 20019
		public double Y;

		// Token: 0x04004E34 RID: 20020
		public double Z;

		// Token: 0x04004E35 RID: 20021
		public double W;

		// Token: 0x04004E36 RID: 20022
		public static readonly Vector4d UnitX = new Vector4d(1.0, 0.0, 0.0, 0.0);

		// Token: 0x04004E37 RID: 20023
		public static readonly Vector4d UnitY = new Vector4d(0.0, 1.0, 0.0, 0.0);

		// Token: 0x04004E38 RID: 20024
		public static readonly Vector4d UnitZ = new Vector4d(0.0, 0.0, 1.0, 0.0);

		// Token: 0x04004E39 RID: 20025
		public static readonly Vector4d UnitW = new Vector4d(0.0, 0.0, 0.0, 1.0);

		// Token: 0x04004E3A RID: 20026
		public static readonly Vector4d Zero = new Vector4d(0.0, 0.0, 0.0, 0.0);

		// Token: 0x04004E3B RID: 20027
		public static readonly Vector4d One = new Vector4d(1.0, 1.0, 1.0, 1.0);

		// Token: 0x04004E3C RID: 20028
		public static readonly int SizeInBytes = Marshal.SizeOf(default(Vector4d));

		// Token: 0x04004E3D RID: 20029
		private static string listSeparator = CultureInfo.CurrentCulture.TextInfo.ListSeparator;
	}
}
