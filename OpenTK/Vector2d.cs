using System;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Xml.Serialization;

namespace OpenTK
{
	// Token: 0x02000530 RID: 1328
	[Serializable]
	public struct Vector2d : IEquatable<Vector2d>
	{
		// Token: 0x06004041 RID: 16449 RVA: 0x000ABDD8 File Offset: 0x000A9FD8
		public Vector2d(double value)
		{
			this.X = value;
			this.Y = value;
		}

		// Token: 0x06004042 RID: 16450 RVA: 0x000ABDE8 File Offset: 0x000A9FE8
		public Vector2d(double x, double y)
		{
			this.X = x;
			this.Y = y;
		}

		// Token: 0x1700033F RID: 831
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
				throw new IndexOutOfRangeException("You tried to set this vector at index: " + index);
			}
		}

		// Token: 0x06004045 RID: 16453 RVA: 0x000ABE54 File Offset: 0x000AA054
		[Obsolete("Use static Add() method instead.")]
		[CLSCompliant(false)]
		public void Add(Vector2d right)
		{
			this.X += right.X;
			this.Y += right.Y;
		}

		// Token: 0x06004046 RID: 16454 RVA: 0x000ABE80 File Offset: 0x000AA080
		[CLSCompliant(false)]
		[Obsolete("Use static Add() method instead.")]
		public void Add(ref Vector2d right)
		{
			this.X += right.X;
			this.Y += right.Y;
		}

		// Token: 0x06004047 RID: 16455 RVA: 0x000ABEA8 File Offset: 0x000AA0A8
		[Obsolete("Use static Subtract() method instead.")]
		[CLSCompliant(false)]
		public void Sub(Vector2d right)
		{
			this.X -= right.X;
			this.Y -= right.Y;
		}

		// Token: 0x06004048 RID: 16456 RVA: 0x000ABED4 File Offset: 0x000AA0D4
		[Obsolete("Use static Subtract() method instead.")]
		[CLSCompliant(false)]
		public void Sub(ref Vector2d right)
		{
			this.X -= right.X;
			this.Y -= right.Y;
		}

		// Token: 0x06004049 RID: 16457 RVA: 0x000ABEFC File Offset: 0x000AA0FC
		[Obsolete("Use static Multiply() method instead.")]
		public void Mult(double f)
		{
			this.X *= f;
			this.Y *= f;
		}

		// Token: 0x0600404A RID: 16458 RVA: 0x000ABF1C File Offset: 0x000AA11C
		[Obsolete("Use static Divide() method instead.")]
		public void Div(double f)
		{
			double num = 1.0 / f;
			this.X *= num;
			this.Y *= num;
		}

		// Token: 0x17000340 RID: 832
		// (get) Token: 0x0600404B RID: 16459 RVA: 0x000ABF54 File Offset: 0x000AA154
		public double Length
		{
			get
			{
				return Math.Sqrt(this.X * this.X + this.Y * this.Y);
			}
		}

		// Token: 0x17000341 RID: 833
		// (get) Token: 0x0600404C RID: 16460 RVA: 0x000ABF78 File Offset: 0x000AA178
		public double LengthSquared
		{
			get
			{
				return this.X * this.X + this.Y * this.Y;
			}
		}

		// Token: 0x17000342 RID: 834
		// (get) Token: 0x0600404D RID: 16461 RVA: 0x000ABF98 File Offset: 0x000AA198
		public Vector2d PerpendicularRight
		{
			get
			{
				return new Vector2d(this.Y, -this.X);
			}
		}

		// Token: 0x17000343 RID: 835
		// (get) Token: 0x0600404E RID: 16462 RVA: 0x000ABFAC File Offset: 0x000AA1AC
		public Vector2d PerpendicularLeft
		{
			get
			{
				return new Vector2d(-this.Y, this.X);
			}
		}

		// Token: 0x0600404F RID: 16463 RVA: 0x000ABFC0 File Offset: 0x000AA1C0
		public Vector2d Normalized()
		{
			Vector2d result = this;
			result.Normalize();
			return result;
		}

		// Token: 0x06004050 RID: 16464 RVA: 0x000ABFDC File Offset: 0x000AA1DC
		public void Normalize()
		{
			double num = 1.0 / this.Length;
			this.X *= num;
			this.Y *= num;
		}

		// Token: 0x06004051 RID: 16465 RVA: 0x000AC018 File Offset: 0x000AA218
		[Obsolete("Use static Multiply() method instead.")]
		public void Scale(double sx, double sy)
		{
			this.X *= sx;
			this.Y *= sy;
		}

		// Token: 0x06004052 RID: 16466 RVA: 0x000AC038 File Offset: 0x000AA238
		[CLSCompliant(false)]
		[Obsolete("Use static Multiply() method instead.")]
		public void Scale(Vector2d scale)
		{
			this.X *= scale.X;
			this.Y *= scale.Y;
		}

		// Token: 0x06004053 RID: 16467 RVA: 0x000AC064 File Offset: 0x000AA264
		[Obsolete("Use static Multiply() method instead.")]
		[CLSCompliant(false)]
		public void Scale(ref Vector2d scale)
		{
			this.X *= scale.X;
			this.Y *= scale.Y;
		}

		// Token: 0x06004054 RID: 16468 RVA: 0x000AC08C File Offset: 0x000AA28C
		[Obsolete("Use static Subtract() method instead.")]
		public static Vector2d Sub(Vector2d a, Vector2d b)
		{
			a.X -= b.X;
			a.Y -= b.Y;
			return a;
		}

		// Token: 0x06004055 RID: 16469 RVA: 0x000AC0BC File Offset: 0x000AA2BC
		[Obsolete("Use static Subtract() method instead.")]
		public static void Sub(ref Vector2d a, ref Vector2d b, out Vector2d result)
		{
			result.X = a.X - b.X;
			result.Y = a.Y - b.Y;
		}

		// Token: 0x06004056 RID: 16470 RVA: 0x000AC0E4 File Offset: 0x000AA2E4
		[Obsolete("Use static Multiply() method instead.")]
		public static Vector2d Mult(Vector2d a, double d)
		{
			a.X *= d;
			a.Y *= d;
			return a;
		}

		// Token: 0x06004057 RID: 16471 RVA: 0x000AC108 File Offset: 0x000AA308
		[Obsolete("Use static Multiply() method instead.")]
		public static void Mult(ref Vector2d a, double d, out Vector2d result)
		{
			result.X = a.X * d;
			result.Y = a.Y * d;
		}

		// Token: 0x06004058 RID: 16472 RVA: 0x000AC128 File Offset: 0x000AA328
		[Obsolete("Use static Divide() method instead.")]
		public static Vector2d Div(Vector2d a, double d)
		{
			double num = 1.0 / d;
			a.X *= num;
			a.Y *= num;
			return a;
		}

		// Token: 0x06004059 RID: 16473 RVA: 0x000AC160 File Offset: 0x000AA360
		[Obsolete("Use static Divide() method instead.")]
		public static void Div(ref Vector2d a, double d, out Vector2d result)
		{
			double num = 1.0 / d;
			result.X = a.X * num;
			result.Y = a.Y * num;
		}

		// Token: 0x0600405A RID: 16474 RVA: 0x000AC198 File Offset: 0x000AA398
		public static Vector2d Add(Vector2d a, Vector2d b)
		{
			Vector2d.Add(ref a, ref b, out a);
			return a;
		}

		// Token: 0x0600405B RID: 16475 RVA: 0x000AC1A8 File Offset: 0x000AA3A8
		public static void Add(ref Vector2d a, ref Vector2d b, out Vector2d result)
		{
			result = new Vector2d(a.X + b.X, a.Y + b.Y);
		}

		// Token: 0x0600405C RID: 16476 RVA: 0x000AC1D0 File Offset: 0x000AA3D0
		public static Vector2d Subtract(Vector2d a, Vector2d b)
		{
			Vector2d.Subtract(ref a, ref b, out a);
			return a;
		}

		// Token: 0x0600405D RID: 16477 RVA: 0x000AC1E0 File Offset: 0x000AA3E0
		public static void Subtract(ref Vector2d a, ref Vector2d b, out Vector2d result)
		{
			result = new Vector2d(a.X - b.X, a.Y - b.Y);
		}

		// Token: 0x0600405E RID: 16478 RVA: 0x000AC208 File Offset: 0x000AA408
		public static Vector2d Multiply(Vector2d vector, double scale)
		{
			Vector2d.Multiply(ref vector, scale, out vector);
			return vector;
		}

		// Token: 0x0600405F RID: 16479 RVA: 0x000AC218 File Offset: 0x000AA418
		public static void Multiply(ref Vector2d vector, double scale, out Vector2d result)
		{
			result = new Vector2d(vector.X * scale, vector.Y * scale);
		}

		// Token: 0x06004060 RID: 16480 RVA: 0x000AC238 File Offset: 0x000AA438
		public static Vector2d Multiply(Vector2d vector, Vector2d scale)
		{
			Vector2d.Multiply(ref vector, ref scale, out vector);
			return vector;
		}

		// Token: 0x06004061 RID: 16481 RVA: 0x000AC248 File Offset: 0x000AA448
		public static void Multiply(ref Vector2d vector, ref Vector2d scale, out Vector2d result)
		{
			result = new Vector2d(vector.X * scale.X, vector.Y * scale.Y);
		}

		// Token: 0x06004062 RID: 16482 RVA: 0x000AC270 File Offset: 0x000AA470
		public static Vector2d Divide(Vector2d vector, double scale)
		{
			Vector2d.Divide(ref vector, scale, out vector);
			return vector;
		}

		// Token: 0x06004063 RID: 16483 RVA: 0x000AC280 File Offset: 0x000AA480
		public static void Divide(ref Vector2d vector, double scale, out Vector2d result)
		{
			Vector2d.Multiply(ref vector, 1.0 / scale, out result);
		}

		// Token: 0x06004064 RID: 16484 RVA: 0x000AC294 File Offset: 0x000AA494
		public static Vector2d Divide(Vector2d vector, Vector2d scale)
		{
			Vector2d.Divide(ref vector, ref scale, out vector);
			return vector;
		}

		// Token: 0x06004065 RID: 16485 RVA: 0x000AC2A4 File Offset: 0x000AA4A4
		public static void Divide(ref Vector2d vector, ref Vector2d scale, out Vector2d result)
		{
			result = new Vector2d(vector.X / scale.X, vector.Y / scale.Y);
		}

		// Token: 0x06004066 RID: 16486 RVA: 0x000AC2CC File Offset: 0x000AA4CC
		public static Vector2d Min(Vector2d a, Vector2d b)
		{
			a.X = ((a.X < b.X) ? a.X : b.X);
			a.Y = ((a.Y < b.Y) ? a.Y : b.Y);
			return a;
		}

		// Token: 0x06004067 RID: 16487 RVA: 0x000AC328 File Offset: 0x000AA528
		public static void Min(ref Vector2d a, ref Vector2d b, out Vector2d result)
		{
			result.X = ((a.X < b.X) ? a.X : b.X);
			result.Y = ((a.Y < b.Y) ? a.Y : b.Y);
		}

		// Token: 0x06004068 RID: 16488 RVA: 0x000AC37C File Offset: 0x000AA57C
		public static Vector2d Max(Vector2d a, Vector2d b)
		{
			a.X = ((a.X > b.X) ? a.X : b.X);
			a.Y = ((a.Y > b.Y) ? a.Y : b.Y);
			return a;
		}

		// Token: 0x06004069 RID: 16489 RVA: 0x000AC3D8 File Offset: 0x000AA5D8
		public static void Max(ref Vector2d a, ref Vector2d b, out Vector2d result)
		{
			result.X = ((a.X > b.X) ? a.X : b.X);
			result.Y = ((a.Y > b.Y) ? a.Y : b.Y);
		}

		// Token: 0x0600406A RID: 16490 RVA: 0x000AC42C File Offset: 0x000AA62C
		public static Vector2d Clamp(Vector2d vec, Vector2d min, Vector2d max)
		{
			vec.X = ((vec.X < min.X) ? min.X : ((vec.X > max.X) ? max.X : vec.X));
			vec.Y = ((vec.Y < min.Y) ? min.Y : ((vec.Y > max.Y) ? max.Y : vec.Y));
			return vec;
		}

		// Token: 0x0600406B RID: 16491 RVA: 0x000AC4BC File Offset: 0x000AA6BC
		public static void Clamp(ref Vector2d vec, ref Vector2d min, ref Vector2d max, out Vector2d result)
		{
			result.X = ((vec.X < min.X) ? min.X : ((vec.X > max.X) ? max.X : vec.X));
			result.Y = ((vec.Y < min.Y) ? min.Y : ((vec.Y > max.Y) ? max.Y : vec.Y));
		}

		// Token: 0x0600406C RID: 16492 RVA: 0x000AC53C File Offset: 0x000AA73C
		public static Vector2d Normalize(Vector2d vec)
		{
			double num = 1.0 / vec.Length;
			vec.X *= num;
			vec.Y *= num;
			return vec;
		}

		// Token: 0x0600406D RID: 16493 RVA: 0x000AC57C File Offset: 0x000AA77C
		public static void Normalize(ref Vector2d vec, out Vector2d result)
		{
			double num = 1.0 / vec.Length;
			result.X = vec.X * num;
			result.Y = vec.Y * num;
		}

		// Token: 0x0600406E RID: 16494 RVA: 0x000AC5B8 File Offset: 0x000AA7B8
		public static Vector2d NormalizeFast(Vector2d vec)
		{
			double num = MathHelper.InverseSqrtFast(vec.X * vec.X + vec.Y * vec.Y);
			vec.X *= num;
			vec.Y *= num;
			return vec;
		}

		// Token: 0x0600406F RID: 16495 RVA: 0x000AC60C File Offset: 0x000AA80C
		public static void NormalizeFast(ref Vector2d vec, out Vector2d result)
		{
			double num = MathHelper.InverseSqrtFast(vec.X * vec.X + vec.Y * vec.Y);
			result.X = vec.X * num;
			result.Y = vec.Y * num;
		}

		// Token: 0x06004070 RID: 16496 RVA: 0x000AC658 File Offset: 0x000AA858
		public static double Dot(Vector2d left, Vector2d right)
		{
			return left.X * right.X + left.Y * right.Y;
		}

		// Token: 0x06004071 RID: 16497 RVA: 0x000AC67C File Offset: 0x000AA87C
		public static void Dot(ref Vector2d left, ref Vector2d right, out double result)
		{
			result = left.X * right.X + left.Y * right.Y;
		}

		// Token: 0x06004072 RID: 16498 RVA: 0x000AC69C File Offset: 0x000AA89C
		public static Vector2d Lerp(Vector2d a, Vector2d b, double blend)
		{
			a.X = blend * (b.X - a.X) + a.X;
			a.Y = blend * (b.Y - a.Y) + a.Y;
			return a;
		}

		// Token: 0x06004073 RID: 16499 RVA: 0x000AC6EC File Offset: 0x000AA8EC
		public static void Lerp(ref Vector2d a, ref Vector2d b, double blend, out Vector2d result)
		{
			result.X = blend * (b.X - a.X) + a.X;
			result.Y = blend * (b.Y - a.Y) + a.Y;
		}

		// Token: 0x06004074 RID: 16500 RVA: 0x000AC728 File Offset: 0x000AA928
		public static Vector2d BaryCentric(Vector2d a, Vector2d b, Vector2d c, double u, double v)
		{
			return a + u * (b - a) + v * (c - a);
		}

		// Token: 0x06004075 RID: 16501 RVA: 0x000AC750 File Offset: 0x000AA950
		public static void BaryCentric(ref Vector2d a, ref Vector2d b, ref Vector2d c, double u, double v, out Vector2d result)
		{
			result = a;
			Vector2d vector2d = b;
			Vector2d.Subtract(ref vector2d, ref a, out vector2d);
			Vector2d.Multiply(ref vector2d, u, out vector2d);
			Vector2d.Add(ref result, ref vector2d, out result);
			vector2d = c;
			Vector2d.Subtract(ref vector2d, ref a, out vector2d);
			Vector2d.Multiply(ref vector2d, v, out vector2d);
			Vector2d.Add(ref result, ref vector2d, out result);
		}

		// Token: 0x06004076 RID: 16502 RVA: 0x000AC7B8 File Offset: 0x000AA9B8
		public static Vector2d Transform(Vector2d vec, Quaterniond quat)
		{
			Vector2d result;
			Vector2d.Transform(ref vec, ref quat, out result);
			return result;
		}

		// Token: 0x06004077 RID: 16503 RVA: 0x000AC7D4 File Offset: 0x000AA9D4
		public static void Transform(ref Vector2d vec, ref Quaterniond quat, out Vector2d result)
		{
			Quaterniond quaterniond = new Quaterniond(vec.X, vec.Y, 0.0, 0.0);
			Quaterniond quaterniond2;
			Quaterniond.Invert(ref quat, out quaterniond2);
			Quaterniond quaterniond3;
			Quaterniond.Multiply(ref quat, ref quaterniond, out quaterniond3);
			Quaterniond.Multiply(ref quaterniond3, ref quaterniond2, out quaterniond);
			result = new Vector2d(quaterniond.X, quaterniond.Y);
		}

		// Token: 0x17000344 RID: 836
		// (get) Token: 0x06004078 RID: 16504 RVA: 0x000AC844 File Offset: 0x000AAA44
		// (set) Token: 0x06004079 RID: 16505 RVA: 0x000AC858 File Offset: 0x000AAA58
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

		// Token: 0x0600407A RID: 16506 RVA: 0x000AC874 File Offset: 0x000AAA74
		public static Vector2d operator +(Vector2d left, Vector2d right)
		{
			left.X += right.X;
			left.Y += right.Y;
			return left;
		}

		// Token: 0x0600407B RID: 16507 RVA: 0x000AC8A4 File Offset: 0x000AAAA4
		public static Vector2d operator -(Vector2d left, Vector2d right)
		{
			left.X -= right.X;
			left.Y -= right.Y;
			return left;
		}

		// Token: 0x0600407C RID: 16508 RVA: 0x000AC8D4 File Offset: 0x000AAAD4
		public static Vector2d operator -(Vector2d vec)
		{
			vec.X = -vec.X;
			vec.Y = -vec.Y;
			return vec;
		}

		// Token: 0x0600407D RID: 16509 RVA: 0x000AC8F8 File Offset: 0x000AAAF8
		public static Vector2d operator *(Vector2d vec, double f)
		{
			vec.X *= f;
			vec.Y *= f;
			return vec;
		}

		// Token: 0x0600407E RID: 16510 RVA: 0x000AC91C File Offset: 0x000AAB1C
		public static Vector2d operator *(double f, Vector2d vec)
		{
			vec.X *= f;
			vec.Y *= f;
			return vec;
		}

		// Token: 0x0600407F RID: 16511 RVA: 0x000AC940 File Offset: 0x000AAB40
		public static Vector2d operator *(Vector2d vec, Vector2d scale)
		{
			vec.X *= scale.X;
			vec.Y *= scale.Y;
			return vec;
		}

		// Token: 0x06004080 RID: 16512 RVA: 0x000AC970 File Offset: 0x000AAB70
		public static Vector2d operator /(Vector2d vec, double f)
		{
			double num = 1.0 / f;
			vec.X *= num;
			vec.Y *= num;
			return vec;
		}

		// Token: 0x06004081 RID: 16513 RVA: 0x000AC9A8 File Offset: 0x000AABA8
		public static bool operator ==(Vector2d left, Vector2d right)
		{
			return left.Equals(right);
		}

		// Token: 0x06004082 RID: 16514 RVA: 0x000AC9B4 File Offset: 0x000AABB4
		public static bool operator !=(Vector2d left, Vector2d right)
		{
			return !left.Equals(right);
		}

		// Token: 0x06004083 RID: 16515 RVA: 0x000AC9C4 File Offset: 0x000AABC4
		public static explicit operator Vector2d(Vector2 v2)
		{
			return new Vector2d((double)v2.X, (double)v2.Y);
		}

		// Token: 0x06004084 RID: 16516 RVA: 0x000AC9DC File Offset: 0x000AABDC
		public static explicit operator Vector2(Vector2d v2d)
		{
			return new Vector2((float)v2d.X, (float)v2d.Y);
		}

		// Token: 0x06004085 RID: 16517 RVA: 0x000AC9F4 File Offset: 0x000AABF4
		public override string ToString()
		{
			return string.Format("({0}{2} {1})", this.X, this.Y, Vector2d.listSeparator);
		}

		// Token: 0x06004086 RID: 16518 RVA: 0x000ACA1C File Offset: 0x000AAC1C
		public override int GetHashCode()
		{
			return this.X.GetHashCode() ^ this.Y.GetHashCode();
		}

		// Token: 0x06004087 RID: 16519 RVA: 0x000ACA38 File Offset: 0x000AAC38
		public override bool Equals(object obj)
		{
			return obj is Vector2d && this.Equals((Vector2d)obj);
		}

		// Token: 0x06004088 RID: 16520 RVA: 0x000ACA50 File Offset: 0x000AAC50
		public bool Equals(Vector2d other)
		{
			return this.X == other.X && this.Y == other.Y;
		}

		// Token: 0x04004E10 RID: 19984
		public double X;

		// Token: 0x04004E11 RID: 19985
		public double Y;

		// Token: 0x04004E12 RID: 19986
		public static readonly Vector2d UnitX = new Vector2d(1.0, 0.0);

		// Token: 0x04004E13 RID: 19987
		public static readonly Vector2d UnitY = new Vector2d(0.0, 1.0);

		// Token: 0x04004E14 RID: 19988
		public static readonly Vector2d Zero = new Vector2d(0.0, 0.0);

		// Token: 0x04004E15 RID: 19989
		public static readonly Vector2d One = new Vector2d(1.0, 1.0);

		// Token: 0x04004E16 RID: 19990
		public static readonly int SizeInBytes = Marshal.SizeOf(default(Vector2d));

		// Token: 0x04004E17 RID: 19991
		private static string listSeparator = CultureInfo.CurrentCulture.TextInfo.ListSeparator;
	}
}
