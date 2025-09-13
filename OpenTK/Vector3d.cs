using System;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Xml.Serialization;

namespace OpenTK
{
	// Token: 0x0200053C RID: 1340
	[Serializable]
	public struct Vector3d : IEquatable<Vector3d>
	{
		// Token: 0x06004380 RID: 17280 RVA: 0x000B68F4 File Offset: 0x000B4AF4
		public Vector3d(double value)
		{
			this.X = value;
			this.Y = value;
			this.Z = value;
		}

		// Token: 0x06004381 RID: 17281 RVA: 0x000B690C File Offset: 0x000B4B0C
		public Vector3d(double x, double y, double z)
		{
			this.X = x;
			this.Y = y;
			this.Z = z;
		}

		// Token: 0x06004382 RID: 17282 RVA: 0x000B6924 File Offset: 0x000B4B24
		public Vector3d(Vector2d v)
		{
			this.X = v.X;
			this.Y = v.Y;
			this.Z = 0.0;
		}

		// Token: 0x06004383 RID: 17283 RVA: 0x000B6950 File Offset: 0x000B4B50
		public Vector3d(Vector3d v)
		{
			this.X = v.X;
			this.Y = v.Y;
			this.Z = v.Z;
		}

		// Token: 0x06004384 RID: 17284 RVA: 0x000B697C File Offset: 0x000B4B7C
		public Vector3d(Vector4d v)
		{
			this.X = v.X;
			this.Y = v.Y;
			this.Z = v.Z;
		}

		// Token: 0x17000400 RID: 1024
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
				throw new IndexOutOfRangeException("You tried to set this vector at index: " + index);
			}
		}

		// Token: 0x06004387 RID: 17287 RVA: 0x000B6A1C File Offset: 0x000B4C1C
		[Obsolete("Use static Add() method instead.")]
		[CLSCompliant(false)]
		public void Add(Vector3d right)
		{
			this.X += right.X;
			this.Y += right.Y;
			this.Z += right.Z;
		}

		// Token: 0x06004388 RID: 17288 RVA: 0x000B6A5C File Offset: 0x000B4C5C
		[CLSCompliant(false)]
		[Obsolete("Use static Add() method instead.")]
		public void Add(ref Vector3d right)
		{
			this.X += right.X;
			this.Y += right.Y;
			this.Z += right.Z;
		}

		// Token: 0x06004389 RID: 17289 RVA: 0x000B6A98 File Offset: 0x000B4C98
		[CLSCompliant(false)]
		[Obsolete("Use static Subtract() method instead.")]
		public void Sub(Vector3d right)
		{
			this.X -= right.X;
			this.Y -= right.Y;
			this.Z -= right.Z;
		}

		// Token: 0x0600438A RID: 17290 RVA: 0x000B6AD8 File Offset: 0x000B4CD8
		[CLSCompliant(false)]
		[Obsolete("Use static Subtract() method instead.")]
		public void Sub(ref Vector3d right)
		{
			this.X -= right.X;
			this.Y -= right.Y;
			this.Z -= right.Z;
		}

		// Token: 0x0600438B RID: 17291 RVA: 0x000B6B14 File Offset: 0x000B4D14
		[Obsolete("Use static Multiply() method instead.")]
		public void Mult(double f)
		{
			this.X *= f;
			this.Y *= f;
			this.Z *= f;
		}

		// Token: 0x0600438C RID: 17292 RVA: 0x000B6B40 File Offset: 0x000B4D40
		[Obsolete("Use static Divide() method instead.")]
		public void Div(double f)
		{
			double num = 1.0 / f;
			this.X *= num;
			this.Y *= num;
			this.Z *= num;
		}

		// Token: 0x17000401 RID: 1025
		// (get) Token: 0x0600438D RID: 17293 RVA: 0x000B6B84 File Offset: 0x000B4D84
		public double Length
		{
			get
			{
				return Math.Sqrt(this.X * this.X + this.Y * this.Y + this.Z * this.Z);
			}
		}

		// Token: 0x17000402 RID: 1026
		// (get) Token: 0x0600438E RID: 17294 RVA: 0x000B6BB4 File Offset: 0x000B4DB4
		public double LengthFast
		{
			get
			{
				return 1.0 / MathHelper.InverseSqrtFast(this.X * this.X + this.Y * this.Y + this.Z * this.Z);
			}
		}

		// Token: 0x17000403 RID: 1027
		// (get) Token: 0x0600438F RID: 17295 RVA: 0x000B6BF0 File Offset: 0x000B4DF0
		public double LengthSquared
		{
			get
			{
				return this.X * this.X + this.Y * this.Y + this.Z * this.Z;
			}
		}

		// Token: 0x06004390 RID: 17296 RVA: 0x000B6C1C File Offset: 0x000B4E1C
		public Vector3d Normalized()
		{
			Vector3d result = this;
			result.Normalize();
			return result;
		}

		// Token: 0x06004391 RID: 17297 RVA: 0x000B6C38 File Offset: 0x000B4E38
		public void Normalize()
		{
			double num = 1.0 / this.Length;
			this.X *= num;
			this.Y *= num;
			this.Z *= num;
		}

		// Token: 0x06004392 RID: 17298 RVA: 0x000B6C80 File Offset: 0x000B4E80
		public void NormalizeFast()
		{
			double num = MathHelper.InverseSqrtFast(this.X * this.X + this.Y * this.Y + this.Z * this.Z);
			this.X *= num;
			this.Y *= num;
			this.Z *= num;
		}

		// Token: 0x06004393 RID: 17299 RVA: 0x000B6CE8 File Offset: 0x000B4EE8
		[Obsolete("Use static Multiply() method instead.")]
		public void Scale(double sx, double sy, double sz)
		{
			this.X *= sx;
			this.Y *= sy;
			this.Z *= sz;
		}

		// Token: 0x06004394 RID: 17300 RVA: 0x000B6D14 File Offset: 0x000B4F14
		[CLSCompliant(false)]
		[Obsolete("Use static Multiply() method instead.")]
		public void Scale(Vector3d scale)
		{
			this.X *= scale.X;
			this.Y *= scale.Y;
			this.Z *= scale.Z;
		}

		// Token: 0x06004395 RID: 17301 RVA: 0x000B6D54 File Offset: 0x000B4F54
		[CLSCompliant(false)]
		[Obsolete("Use static Multiply() method instead.")]
		public void Scale(ref Vector3d scale)
		{
			this.X *= scale.X;
			this.Y *= scale.Y;
			this.Z *= scale.Z;
		}

		// Token: 0x06004396 RID: 17302 RVA: 0x000B6D90 File Offset: 0x000B4F90
		[Obsolete("Use static Subtract() method instead.")]
		public static Vector3d Sub(Vector3d a, Vector3d b)
		{
			a.X -= b.X;
			a.Y -= b.Y;
			a.Z -= b.Z;
			return a;
		}

		// Token: 0x06004397 RID: 17303 RVA: 0x000B6DE0 File Offset: 0x000B4FE0
		[Obsolete("Use static Subtract() method instead.")]
		public static void Sub(ref Vector3d a, ref Vector3d b, out Vector3d result)
		{
			result.X = a.X - b.X;
			result.Y = a.Y - b.Y;
			result.Z = a.Z - b.Z;
		}

		// Token: 0x06004398 RID: 17304 RVA: 0x000B6E1C File Offset: 0x000B501C
		[Obsolete("Use static Multiply() method instead.")]
		public static Vector3d Mult(Vector3d a, double f)
		{
			a.X *= f;
			a.Y *= f;
			a.Z *= f;
			return a;
		}

		// Token: 0x06004399 RID: 17305 RVA: 0x000B6E4C File Offset: 0x000B504C
		[Obsolete("Use static Multiply() method instead.")]
		public static void Mult(ref Vector3d a, double f, out Vector3d result)
		{
			result.X = a.X * f;
			result.Y = a.Y * f;
			result.Z = a.Z * f;
		}

		// Token: 0x0600439A RID: 17306 RVA: 0x000B6E78 File Offset: 0x000B5078
		[Obsolete("Use static Divide() method instead.")]
		public static Vector3d Div(Vector3d a, double f)
		{
			double num = 1.0 / f;
			a.X *= num;
			a.Y *= num;
			a.Z *= num;
			return a;
		}

		// Token: 0x0600439B RID: 17307 RVA: 0x000B6EC0 File Offset: 0x000B50C0
		[Obsolete("Use static Divide() method instead.")]
		public static void Div(ref Vector3d a, double f, out Vector3d result)
		{
			double num = 1.0 / f;
			result.X = a.X * num;
			result.Y = a.Y * num;
			result.Z = a.Z * num;
		}

		// Token: 0x0600439C RID: 17308 RVA: 0x000B6F04 File Offset: 0x000B5104
		public static Vector3d Add(Vector3d a, Vector3d b)
		{
			Vector3d.Add(ref a, ref b, out a);
			return a;
		}

		// Token: 0x0600439D RID: 17309 RVA: 0x000B6F14 File Offset: 0x000B5114
		public static void Add(ref Vector3d a, ref Vector3d b, out Vector3d result)
		{
			result = new Vector3d(a.X + b.X, a.Y + b.Y, a.Z + b.Z);
		}

		// Token: 0x0600439E RID: 17310 RVA: 0x000B6F48 File Offset: 0x000B5148
		public static Vector3d Subtract(Vector3d a, Vector3d b)
		{
			Vector3d.Subtract(ref a, ref b, out a);
			return a;
		}

		// Token: 0x0600439F RID: 17311 RVA: 0x000B6F58 File Offset: 0x000B5158
		public static void Subtract(ref Vector3d a, ref Vector3d b, out Vector3d result)
		{
			result = new Vector3d(a.X - b.X, a.Y - b.Y, a.Z - b.Z);
		}

		// Token: 0x060043A0 RID: 17312 RVA: 0x000B6F8C File Offset: 0x000B518C
		public static Vector3d Multiply(Vector3d vector, double scale)
		{
			Vector3d.Multiply(ref vector, scale, out vector);
			return vector;
		}

		// Token: 0x060043A1 RID: 17313 RVA: 0x000B6F9C File Offset: 0x000B519C
		public static void Multiply(ref Vector3d vector, double scale, out Vector3d result)
		{
			result = new Vector3d(vector.X * scale, vector.Y * scale, vector.Z * scale);
		}

		// Token: 0x060043A2 RID: 17314 RVA: 0x000B6FC4 File Offset: 0x000B51C4
		public static Vector3d Multiply(Vector3d vector, Vector3d scale)
		{
			Vector3d.Multiply(ref vector, ref scale, out vector);
			return vector;
		}

		// Token: 0x060043A3 RID: 17315 RVA: 0x000B6FD4 File Offset: 0x000B51D4
		public static void Multiply(ref Vector3d vector, ref Vector3d scale, out Vector3d result)
		{
			result = new Vector3d(vector.X * scale.X, vector.Y * scale.Y, vector.Z * scale.Z);
		}

		// Token: 0x060043A4 RID: 17316 RVA: 0x000B7008 File Offset: 0x000B5208
		public static Vector3d Divide(Vector3d vector, double scale)
		{
			Vector3d.Divide(ref vector, scale, out vector);
			return vector;
		}

		// Token: 0x060043A5 RID: 17317 RVA: 0x000B7018 File Offset: 0x000B5218
		public static void Divide(ref Vector3d vector, double scale, out Vector3d result)
		{
			Vector3d.Multiply(ref vector, 1.0 / scale, out result);
		}

		// Token: 0x060043A6 RID: 17318 RVA: 0x000B702C File Offset: 0x000B522C
		public static Vector3d Divide(Vector3d vector, Vector3d scale)
		{
			Vector3d.Divide(ref vector, ref scale, out vector);
			return vector;
		}

		// Token: 0x060043A7 RID: 17319 RVA: 0x000B703C File Offset: 0x000B523C
		public static void Divide(ref Vector3d vector, ref Vector3d scale, out Vector3d result)
		{
			result = new Vector3d(vector.X / scale.X, vector.Y / scale.Y, vector.Z / scale.Z);
		}

		// Token: 0x060043A8 RID: 17320 RVA: 0x000B7070 File Offset: 0x000B5270
		public static Vector3d ComponentMin(Vector3d a, Vector3d b)
		{
			a.X = ((a.X < b.X) ? a.X : b.X);
			a.Y = ((a.Y < b.Y) ? a.Y : b.Y);
			a.Z = ((a.Z < b.Z) ? a.Z : b.Z);
			return a;
		}

		// Token: 0x060043A9 RID: 17321 RVA: 0x000B70F4 File Offset: 0x000B52F4
		public static void ComponentMin(ref Vector3d a, ref Vector3d b, out Vector3d result)
		{
			result.X = ((a.X < b.X) ? a.X : b.X);
			result.Y = ((a.Y < b.Y) ? a.Y : b.Y);
			result.Z = ((a.Z < b.Z) ? a.Z : b.Z);
		}

		// Token: 0x060043AA RID: 17322 RVA: 0x000B7168 File Offset: 0x000B5368
		public static Vector3d ComponentMax(Vector3d a, Vector3d b)
		{
			a.X = ((a.X > b.X) ? a.X : b.X);
			a.Y = ((a.Y > b.Y) ? a.Y : b.Y);
			a.Z = ((a.Z > b.Z) ? a.Z : b.Z);
			return a;
		}

		// Token: 0x060043AB RID: 17323 RVA: 0x000B71EC File Offset: 0x000B53EC
		public static void ComponentMax(ref Vector3d a, ref Vector3d b, out Vector3d result)
		{
			result.X = ((a.X > b.X) ? a.X : b.X);
			result.Y = ((a.Y > b.Y) ? a.Y : b.Y);
			result.Z = ((a.Z > b.Z) ? a.Z : b.Z);
		}

		// Token: 0x060043AC RID: 17324 RVA: 0x000B7260 File Offset: 0x000B5460
		public static Vector3d Min(Vector3d left, Vector3d right)
		{
			if (left.LengthSquared >= right.LengthSquared)
			{
				return right;
			}
			return left;
		}

		// Token: 0x060043AD RID: 17325 RVA: 0x000B7278 File Offset: 0x000B5478
		public static Vector3d Max(Vector3d left, Vector3d right)
		{
			if (left.LengthSquared < right.LengthSquared)
			{
				return right;
			}
			return left;
		}

		// Token: 0x060043AE RID: 17326 RVA: 0x000B7290 File Offset: 0x000B5490
		public static Vector3d Clamp(Vector3d vec, Vector3d min, Vector3d max)
		{
			vec.X = ((vec.X < min.X) ? min.X : ((vec.X > max.X) ? max.X : vec.X));
			vec.Y = ((vec.Y < min.Y) ? min.Y : ((vec.Y > max.Y) ? max.Y : vec.Y));
			vec.Z = ((vec.Z < min.Z) ? min.Z : ((vec.Z > max.Z) ? max.Z : vec.Z));
			return vec;
		}

		// Token: 0x060043AF RID: 17327 RVA: 0x000B7360 File Offset: 0x000B5560
		public static void Clamp(ref Vector3d vec, ref Vector3d min, ref Vector3d max, out Vector3d result)
		{
			result.X = ((vec.X < min.X) ? min.X : ((vec.X > max.X) ? max.X : vec.X));
			result.Y = ((vec.Y < min.Y) ? min.Y : ((vec.Y > max.Y) ? max.Y : vec.Y));
			result.Z = ((vec.Z < min.Z) ? min.Z : ((vec.Z > max.Z) ? max.Z : vec.Z));
		}

		// Token: 0x060043B0 RID: 17328 RVA: 0x000B7418 File Offset: 0x000B5618
		public static Vector3d Normalize(Vector3d vec)
		{
			double num = 1.0 / vec.Length;
			vec.X *= num;
			vec.Y *= num;
			vec.Z *= num;
			return vec;
		}

		// Token: 0x060043B1 RID: 17329 RVA: 0x000B7468 File Offset: 0x000B5668
		public static void Normalize(ref Vector3d vec, out Vector3d result)
		{
			double num = 1.0 / vec.Length;
			result.X = vec.X * num;
			result.Y = vec.Y * num;
			result.Z = vec.Z * num;
		}

		// Token: 0x060043B2 RID: 17330 RVA: 0x000B74B0 File Offset: 0x000B56B0
		public static Vector3d NormalizeFast(Vector3d vec)
		{
			double num = MathHelper.InverseSqrtFast(vec.X * vec.X + vec.Y * vec.Y + vec.Z * vec.Z);
			vec.X *= num;
			vec.Y *= num;
			vec.Z *= num;
			return vec;
		}

		// Token: 0x060043B3 RID: 17331 RVA: 0x000B7520 File Offset: 0x000B5720
		public static void NormalizeFast(ref Vector3d vec, out Vector3d result)
		{
			double num = MathHelper.InverseSqrtFast(vec.X * vec.X + vec.Y * vec.Y + vec.Z * vec.Z);
			result.X = vec.X * num;
			result.Y = vec.Y * num;
			result.Z = vec.Z * num;
		}

		// Token: 0x060043B4 RID: 17332 RVA: 0x000B7588 File Offset: 0x000B5788
		public static double Dot(Vector3d left, Vector3d right)
		{
			return left.X * right.X + left.Y * right.Y + left.Z * right.Z;
		}

		// Token: 0x060043B5 RID: 17333 RVA: 0x000B75BC File Offset: 0x000B57BC
		public static void Dot(ref Vector3d left, ref Vector3d right, out double result)
		{
			result = left.X * right.X + left.Y * right.Y + left.Z * right.Z;
		}

		// Token: 0x060043B6 RID: 17334 RVA: 0x000B75EC File Offset: 0x000B57EC
		public static Vector3d Cross(Vector3d left, Vector3d right)
		{
			Vector3d result;
			Vector3d.Cross(ref left, ref right, out result);
			return result;
		}

		// Token: 0x060043B7 RID: 17335 RVA: 0x000B7608 File Offset: 0x000B5808
		public static void Cross(ref Vector3d left, ref Vector3d right, out Vector3d result)
		{
			result = new Vector3d(left.Y * right.Z - left.Z * right.Y, left.Z * right.X - left.X * right.Z, left.X * right.Y - left.Y * right.X);
		}

		// Token: 0x060043B8 RID: 17336 RVA: 0x000B7674 File Offset: 0x000B5874
		public static Vector3d Lerp(Vector3d a, Vector3d b, double blend)
		{
			a.X = blend * (b.X - a.X) + a.X;
			a.Y = blend * (b.Y - a.Y) + a.Y;
			a.Z = blend * (b.Z - a.Z) + a.Z;
			return a;
		}

		// Token: 0x060043B9 RID: 17337 RVA: 0x000B76E4 File Offset: 0x000B58E4
		public static void Lerp(ref Vector3d a, ref Vector3d b, double blend, out Vector3d result)
		{
			result.X = blend * (b.X - a.X) + a.X;
			result.Y = blend * (b.Y - a.Y) + a.Y;
			result.Z = blend * (b.Z - a.Z) + a.Z;
		}

		// Token: 0x060043BA RID: 17338 RVA: 0x000B7748 File Offset: 0x000B5948
		public static Vector3d BaryCentric(Vector3d a, Vector3d b, Vector3d c, double u, double v)
		{
			return a + u * (b - a) + v * (c - a);
		}

		// Token: 0x060043BB RID: 17339 RVA: 0x000B7770 File Offset: 0x000B5970
		public static void BaryCentric(ref Vector3d a, ref Vector3d b, ref Vector3d c, double u, double v, out Vector3d result)
		{
			result = a;
			Vector3d vector3d = b;
			Vector3d.Subtract(ref vector3d, ref a, out vector3d);
			Vector3d.Multiply(ref vector3d, u, out vector3d);
			Vector3d.Add(ref result, ref vector3d, out result);
			vector3d = c;
			Vector3d.Subtract(ref vector3d, ref a, out vector3d);
			Vector3d.Multiply(ref vector3d, v, out vector3d);
			Vector3d.Add(ref result, ref vector3d, out result);
		}

		// Token: 0x060043BC RID: 17340 RVA: 0x000B77D8 File Offset: 0x000B59D8
		public static Vector3d TransformVector(Vector3d vec, Matrix4d mat)
		{
			return new Vector3d(Vector3d.Dot(vec, new Vector3d(mat.Column0)), Vector3d.Dot(vec, new Vector3d(mat.Column1)), Vector3d.Dot(vec, new Vector3d(mat.Column2)));
		}

		// Token: 0x060043BD RID: 17341 RVA: 0x000B7818 File Offset: 0x000B5A18
		public static void TransformVector(ref Vector3d vec, ref Matrix4d mat, out Vector3d result)
		{
			result.X = vec.X * mat.Row0.X + vec.Y * mat.Row1.X + vec.Z * mat.Row2.X;
			result.Y = vec.X * mat.Row0.Y + vec.Y * mat.Row1.Y + vec.Z * mat.Row2.Y;
			result.Z = vec.X * mat.Row0.Z + vec.Y * mat.Row1.Z + vec.Z * mat.Row2.Z;
		}

		// Token: 0x060043BE RID: 17342 RVA: 0x000B78E0 File Offset: 0x000B5AE0
		public static Vector3d TransformNormal(Vector3d norm, Matrix4d mat)
		{
			mat.Invert();
			return Vector3d.TransformNormalInverse(norm, mat);
		}

		// Token: 0x060043BF RID: 17343 RVA: 0x000B78F0 File Offset: 0x000B5AF0
		public static void TransformNormal(ref Vector3d norm, ref Matrix4d mat, out Vector3d result)
		{
			Matrix4d matrix4d = Matrix4d.Invert(mat);
			Vector3d.TransformNormalInverse(ref norm, ref matrix4d, out result);
		}

		// Token: 0x060043C0 RID: 17344 RVA: 0x000B7914 File Offset: 0x000B5B14
		public static Vector3d TransformNormalInverse(Vector3d norm, Matrix4d invMat)
		{
			return new Vector3d(Vector3d.Dot(norm, new Vector3d(invMat.Row0)), Vector3d.Dot(norm, new Vector3d(invMat.Row1)), Vector3d.Dot(norm, new Vector3d(invMat.Row2)));
		}

		// Token: 0x060043C1 RID: 17345 RVA: 0x000B7954 File Offset: 0x000B5B54
		public static void TransformNormalInverse(ref Vector3d norm, ref Matrix4d invMat, out Vector3d result)
		{
			result.X = norm.X * invMat.Row0.X + norm.Y * invMat.Row0.Y + norm.Z * invMat.Row0.Z;
			result.Y = norm.X * invMat.Row1.X + norm.Y * invMat.Row1.Y + norm.Z * invMat.Row1.Z;
			result.Z = norm.X * invMat.Row2.X + norm.Y * invMat.Row2.Y + norm.Z * invMat.Row2.Z;
		}

		// Token: 0x060043C2 RID: 17346 RVA: 0x000B7A1C File Offset: 0x000B5C1C
		public static Vector3d TransformPosition(Vector3d pos, Matrix4d mat)
		{
			return new Vector3d(Vector3d.Dot(pos, new Vector3d(mat.Column0)) + mat.Row3.X, Vector3d.Dot(pos, new Vector3d(mat.Column1)) + mat.Row3.Y, Vector3d.Dot(pos, new Vector3d(mat.Column2)) + mat.Row3.Z);
		}

		// Token: 0x060043C3 RID: 17347 RVA: 0x000B7A8C File Offset: 0x000B5C8C
		public static void TransformPosition(ref Vector3d pos, ref Matrix4d mat, out Vector3d result)
		{
			result.X = pos.X * mat.Row0.X + pos.Y * mat.Row1.X + pos.Z * mat.Row2.X + mat.Row3.X;
			result.Y = pos.X * mat.Row0.Y + pos.Y * mat.Row1.Y + pos.Z * mat.Row2.Y + mat.Row3.Y;
			result.Z = pos.X * mat.Row0.Z + pos.Y * mat.Row1.Z + pos.Z * mat.Row2.Z + mat.Row3.Z;
		}

		// Token: 0x060043C4 RID: 17348 RVA: 0x000B7B78 File Offset: 0x000B5D78
		public static Vector3d Transform(Vector3d vec, Matrix4d mat)
		{
			Vector3d result;
			Vector3d.Transform(ref vec, ref mat, out result);
			return result;
		}

		// Token: 0x060043C5 RID: 17349 RVA: 0x000B7B94 File Offset: 0x000B5D94
		public static void Transform(ref Vector3d vec, ref Matrix4d mat, out Vector3d result)
		{
			Vector4d vector4d = new Vector4d(vec.X, vec.Y, vec.Z, 1.0);
			Vector4d.Transform(ref vector4d, ref mat, out vector4d);
			result = vector4d.Xyz;
		}

		// Token: 0x060043C6 RID: 17350 RVA: 0x000B7BE0 File Offset: 0x000B5DE0
		public static Vector3d Transform(Vector3d vec, Quaterniond quat)
		{
			Vector3d result;
			Vector3d.Transform(ref vec, ref quat, out result);
			return result;
		}

		// Token: 0x060043C7 RID: 17351 RVA: 0x000B7BFC File Offset: 0x000B5DFC
		public static void Transform(ref Vector3d vec, ref Quaterniond quat, out Vector3d result)
		{
			Vector3d xyz = quat.Xyz;
			Vector3d vector3d;
			Vector3d.Cross(ref xyz, ref vec, out vector3d);
			Vector3d vector3d2;
			Vector3d.Multiply(ref vec, quat.W, out vector3d2);
			Vector3d.Add(ref vector3d, ref vector3d2, out vector3d);
			Vector3d.Cross(ref xyz, ref vector3d, out vector3d);
			Vector3d.Multiply(ref vector3d, 2.0, out vector3d);
			Vector3d.Add(ref vec, ref vector3d, out result);
		}

		// Token: 0x060043C8 RID: 17352 RVA: 0x000B7C5C File Offset: 0x000B5E5C
		public static Vector3d TransformPerspective(Vector3d vec, Matrix4d mat)
		{
			Vector3d result;
			Vector3d.TransformPerspective(ref vec, ref mat, out result);
			return result;
		}

		// Token: 0x060043C9 RID: 17353 RVA: 0x000B7C78 File Offset: 0x000B5E78
		public static void TransformPerspective(ref Vector3d vec, ref Matrix4d mat, out Vector3d result)
		{
			Vector4d vector4d = new Vector4d(vec, 1.0);
			Vector4d.Transform(ref vector4d, ref mat, out vector4d);
			result.X = vector4d.X / vector4d.W;
			result.Y = vector4d.Y / vector4d.W;
			result.Z = vector4d.Z / vector4d.W;
		}

		// Token: 0x060043CA RID: 17354 RVA: 0x000B7CEC File Offset: 0x000B5EEC
		public static double CalculateAngle(Vector3d first, Vector3d second)
		{
			return Math.Acos(Vector3d.Dot(first, second) / (first.Length * second.Length));
		}

		// Token: 0x060043CB RID: 17355 RVA: 0x000B7D0C File Offset: 0x000B5F0C
		public static void CalculateAngle(ref Vector3d first, ref Vector3d second, out double result)
		{
			double num;
			Vector3d.Dot(ref first, ref second, out num);
			result = Math.Acos(num / (first.Length * second.Length));
		}

		// Token: 0x17000404 RID: 1028
		// (get) Token: 0x060043CC RID: 17356 RVA: 0x000B7D38 File Offset: 0x000B5F38
		// (set) Token: 0x060043CD RID: 17357 RVA: 0x000B7D4C File Offset: 0x000B5F4C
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

		// Token: 0x17000405 RID: 1029
		// (get) Token: 0x060043CE RID: 17358 RVA: 0x000B7D68 File Offset: 0x000B5F68
		// (set) Token: 0x060043CF RID: 17359 RVA: 0x000B7D7C File Offset: 0x000B5F7C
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

		// Token: 0x17000406 RID: 1030
		// (get) Token: 0x060043D0 RID: 17360 RVA: 0x000B7D98 File Offset: 0x000B5F98
		// (set) Token: 0x060043D1 RID: 17361 RVA: 0x000B7DAC File Offset: 0x000B5FAC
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

		// Token: 0x17000407 RID: 1031
		// (get) Token: 0x060043D2 RID: 17362 RVA: 0x000B7DC8 File Offset: 0x000B5FC8
		// (set) Token: 0x060043D3 RID: 17363 RVA: 0x000B7DDC File Offset: 0x000B5FDC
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

		// Token: 0x17000408 RID: 1032
		// (get) Token: 0x060043D4 RID: 17364 RVA: 0x000B7DF8 File Offset: 0x000B5FF8
		// (set) Token: 0x060043D5 RID: 17365 RVA: 0x000B7E0C File Offset: 0x000B600C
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

		// Token: 0x17000409 RID: 1033
		// (get) Token: 0x060043D6 RID: 17366 RVA: 0x000B7E28 File Offset: 0x000B6028
		// (set) Token: 0x060043D7 RID: 17367 RVA: 0x000B7E3C File Offset: 0x000B603C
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

		// Token: 0x1700040A RID: 1034
		// (get) Token: 0x060043D8 RID: 17368 RVA: 0x000B7E58 File Offset: 0x000B6058
		// (set) Token: 0x060043D9 RID: 17369 RVA: 0x000B7E74 File Offset: 0x000B6074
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

		// Token: 0x1700040B RID: 1035
		// (get) Token: 0x060043DA RID: 17370 RVA: 0x000B7EA0 File Offset: 0x000B60A0
		// (set) Token: 0x060043DB RID: 17371 RVA: 0x000B7EBC File Offset: 0x000B60BC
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

		// Token: 0x1700040C RID: 1036
		// (get) Token: 0x060043DC RID: 17372 RVA: 0x000B7EE8 File Offset: 0x000B60E8
		// (set) Token: 0x060043DD RID: 17373 RVA: 0x000B7F04 File Offset: 0x000B6104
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

		// Token: 0x1700040D RID: 1037
		// (get) Token: 0x060043DE RID: 17374 RVA: 0x000B7F30 File Offset: 0x000B6130
		// (set) Token: 0x060043DF RID: 17375 RVA: 0x000B7F4C File Offset: 0x000B614C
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

		// Token: 0x1700040E RID: 1038
		// (get) Token: 0x060043E0 RID: 17376 RVA: 0x000B7F78 File Offset: 0x000B6178
		// (set) Token: 0x060043E1 RID: 17377 RVA: 0x000B7F94 File Offset: 0x000B6194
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

		// Token: 0x060043E2 RID: 17378 RVA: 0x000B7FC0 File Offset: 0x000B61C0
		public static Vector3d operator +(Vector3d left, Vector3d right)
		{
			left.X += right.X;
			left.Y += right.Y;
			left.Z += right.Z;
			return left;
		}

		// Token: 0x060043E3 RID: 17379 RVA: 0x000B8010 File Offset: 0x000B6210
		public static Vector3d operator -(Vector3d left, Vector3d right)
		{
			left.X -= right.X;
			left.Y -= right.Y;
			left.Z -= right.Z;
			return left;
		}

		// Token: 0x060043E4 RID: 17380 RVA: 0x000B8060 File Offset: 0x000B6260
		public static Vector3d operator -(Vector3d vec)
		{
			vec.X = -vec.X;
			vec.Y = -vec.Y;
			vec.Z = -vec.Z;
			return vec;
		}

		// Token: 0x060043E5 RID: 17381 RVA: 0x000B8090 File Offset: 0x000B6290
		public static Vector3d operator *(Vector3d vec, double scale)
		{
			vec.X *= scale;
			vec.Y *= scale;
			vec.Z *= scale;
			return vec;
		}

		// Token: 0x060043E6 RID: 17382 RVA: 0x000B80C0 File Offset: 0x000B62C0
		public static Vector3d operator *(double scale, Vector3d vec)
		{
			vec.X *= scale;
			vec.Y *= scale;
			vec.Z *= scale;
			return vec;
		}

		// Token: 0x060043E7 RID: 17383 RVA: 0x000B80F0 File Offset: 0x000B62F0
		public static Vector3d operator *(Vector3d vec, Vector3d scale)
		{
			vec.X *= scale.X;
			vec.Y *= scale.Y;
			vec.Z *= scale.Z;
			return vec;
		}

		// Token: 0x060043E8 RID: 17384 RVA: 0x000B8140 File Offset: 0x000B6340
		public static Vector3d operator /(Vector3d vec, double scale)
		{
			double num = 1.0 / scale;
			vec.X *= num;
			vec.Y *= num;
			vec.Z *= num;
			return vec;
		}

		// Token: 0x060043E9 RID: 17385 RVA: 0x000B8188 File Offset: 0x000B6388
		public static bool operator ==(Vector3d left, Vector3d right)
		{
			return left.Equals(right);
		}

		// Token: 0x060043EA RID: 17386 RVA: 0x000B8194 File Offset: 0x000B6394
		public static bool operator !=(Vector3d left, Vector3d right)
		{
			return !left.Equals(right);
		}

		// Token: 0x060043EB RID: 17387 RVA: 0x000B81A4 File Offset: 0x000B63A4
		public static explicit operator Vector3d(Vector3 v3)
		{
			return new Vector3d((double)v3.X, (double)v3.Y, (double)v3.Z);
		}

		// Token: 0x060043EC RID: 17388 RVA: 0x000B81C4 File Offset: 0x000B63C4
		public static explicit operator Vector3(Vector3d v3d)
		{
			return new Vector3((float)v3d.X, (float)v3d.Y, (float)v3d.Z);
		}

		// Token: 0x060043ED RID: 17389 RVA: 0x000B81E4 File Offset: 0x000B63E4
		public override string ToString()
		{
			return string.Format("({0}{3} {1}{3} {2})", new object[]
			{
				this.X,
				this.Y,
				this.Z,
				Vector3d.listSeparator
			});
		}

		// Token: 0x060043EE RID: 17390 RVA: 0x000B8238 File Offset: 0x000B6438
		public override int GetHashCode()
		{
			return this.X.GetHashCode() ^ this.Y.GetHashCode() ^ this.Z.GetHashCode();
		}

		// Token: 0x060043EF RID: 17391 RVA: 0x000B8260 File Offset: 0x000B6460
		public override bool Equals(object obj)
		{
			return obj is Vector3d && this.Equals((Vector3d)obj);
		}

		// Token: 0x060043F0 RID: 17392 RVA: 0x000B8278 File Offset: 0x000B6478
		public bool Equals(Vector3d other)
		{
			return this.X == other.X && this.Y == other.Y && this.Z == other.Z;
		}

		// Token: 0x04004E5D RID: 20061
		public double X;

		// Token: 0x04004E5E RID: 20062
		public double Y;

		// Token: 0x04004E5F RID: 20063
		public double Z;

		// Token: 0x04004E60 RID: 20064
		public static readonly Vector3d UnitX = new Vector3d(1.0, 0.0, 0.0);

		// Token: 0x04004E61 RID: 20065
		public static readonly Vector3d UnitY = new Vector3d(0.0, 1.0, 0.0);

		// Token: 0x04004E62 RID: 20066
		public static readonly Vector3d UnitZ = new Vector3d(0.0, 0.0, 1.0);

		// Token: 0x04004E63 RID: 20067
		public static readonly Vector3d Zero = new Vector3d(0.0, 0.0, 0.0);

		// Token: 0x04004E64 RID: 20068
		public static readonly Vector3d One = new Vector3d(1.0, 1.0, 1.0);

		// Token: 0x04004E65 RID: 20069
		public static readonly int SizeInBytes = Marshal.SizeOf(default(Vector3d));

		// Token: 0x04004E66 RID: 20070
		private static string listSeparator = CultureInfo.CurrentCulture.TextInfo.ListSeparator;
	}
}
