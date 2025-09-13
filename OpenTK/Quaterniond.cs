using System;
using System.ComponentModel;
using System.Xml.Serialization;

namespace OpenTK
{
	// Token: 0x0200053A RID: 1338
	[Serializable]
	public struct Quaterniond : IEquatable<Quaterniond>
	{
		// Token: 0x060042AF RID: 17071 RVA: 0x000B41CC File Offset: 0x000B23CC
		public Quaterniond(Vector3d v, double w)
		{
			this.xyz = v;
			this.w = w;
		}

		// Token: 0x060042B0 RID: 17072 RVA: 0x000B41DC File Offset: 0x000B23DC
		public Quaterniond(double x, double y, double z, double w)
		{
			this = new Quaterniond(new Vector3d(x, y, z), w);
		}

		// Token: 0x170003B9 RID: 953
		// (get) Token: 0x060042B1 RID: 17073 RVA: 0x000B41F0 File Offset: 0x000B23F0
		// (set) Token: 0x060042B2 RID: 17074 RVA: 0x000B41F8 File Offset: 0x000B23F8
		[Obsolete("Use Xyz property instead.")]
		[XmlIgnore]
		[CLSCompliant(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public Vector3d XYZ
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

		// Token: 0x170003BA RID: 954
		// (get) Token: 0x060042B3 RID: 17075 RVA: 0x000B4204 File Offset: 0x000B2404
		// (set) Token: 0x060042B4 RID: 17076 RVA: 0x000B420C File Offset: 0x000B240C
		public Vector3d Xyz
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

		// Token: 0x170003BB RID: 955
		// (get) Token: 0x060042B5 RID: 17077 RVA: 0x000B4218 File Offset: 0x000B2418
		// (set) Token: 0x060042B6 RID: 17078 RVA: 0x000B4228 File Offset: 0x000B2428
		[XmlIgnore]
		public double X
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

		// Token: 0x170003BC RID: 956
		// (get) Token: 0x060042B7 RID: 17079 RVA: 0x000B4238 File Offset: 0x000B2438
		// (set) Token: 0x060042B8 RID: 17080 RVA: 0x000B4248 File Offset: 0x000B2448
		[XmlIgnore]
		public double Y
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

		// Token: 0x170003BD RID: 957
		// (get) Token: 0x060042B9 RID: 17081 RVA: 0x000B4258 File Offset: 0x000B2458
		// (set) Token: 0x060042BA RID: 17082 RVA: 0x000B4268 File Offset: 0x000B2468
		[XmlIgnore]
		public double Z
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

		// Token: 0x170003BE RID: 958
		// (get) Token: 0x060042BB RID: 17083 RVA: 0x000B4278 File Offset: 0x000B2478
		// (set) Token: 0x060042BC RID: 17084 RVA: 0x000B4280 File Offset: 0x000B2480
		public double W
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

		// Token: 0x060042BD RID: 17085 RVA: 0x000B428C File Offset: 0x000B248C
		public void ToAxisAngle(out Vector3d axis, out double angle)
		{
			Vector4d vector4d = this.ToAxisAngle();
			axis = vector4d.Xyz;
			angle = vector4d.W;
		}

		// Token: 0x060042BE RID: 17086 RVA: 0x000B42B8 File Offset: 0x000B24B8
		public Vector4d ToAxisAngle()
		{
			Quaterniond quaterniond = this;
			if (Math.Abs(quaterniond.W) > 1.0)
			{
				quaterniond.Normalize();
			}
			Vector4d result = default(Vector4d);
			result.W = (double)(2f * (float)Math.Acos(quaterniond.W));
			float num = (float)Math.Sqrt(1.0 - quaterniond.W * quaterniond.W);
			if (num > 0.0001f)
			{
				result.Xyz = quaterniond.Xyz / (double)num;
			}
			else
			{
				result.Xyz = Vector3d.UnitX;
			}
			return result;
		}

		// Token: 0x170003BF RID: 959
		// (get) Token: 0x060042BF RID: 17087 RVA: 0x000B435C File Offset: 0x000B255C
		public double Length
		{
			get
			{
				return Math.Sqrt(this.W * this.W + this.Xyz.LengthSquared);
			}
		}

		// Token: 0x170003C0 RID: 960
		// (get) Token: 0x060042C0 RID: 17088 RVA: 0x000B438C File Offset: 0x000B258C
		public double LengthSquared
		{
			get
			{
				return this.W * this.W + this.Xyz.LengthSquared;
			}
		}

		// Token: 0x060042C1 RID: 17089 RVA: 0x000B43B8 File Offset: 0x000B25B8
		public Quaterniond Normalized()
		{
			Quaterniond result = this;
			result.Normalize();
			return result;
		}

		// Token: 0x060042C2 RID: 17090 RVA: 0x000B43D4 File Offset: 0x000B25D4
		public void Invert()
		{
			this.W = -this.W;
		}

		// Token: 0x060042C3 RID: 17091 RVA: 0x000B43E4 File Offset: 0x000B25E4
		public Quaterniond Inverted()
		{
			Quaterniond result = this;
			result.Invert();
			return result;
		}

		// Token: 0x060042C4 RID: 17092 RVA: 0x000B4400 File Offset: 0x000B2600
		public void Normalize()
		{
			double num = 1.0 / this.Length;
			this.Xyz *= num;
			this.W *= num;
		}

		// Token: 0x060042C5 RID: 17093 RVA: 0x000B4440 File Offset: 0x000B2640
		public void Conjugate()
		{
			this.Xyz = -this.Xyz;
		}

		// Token: 0x060042C6 RID: 17094 RVA: 0x000B4454 File Offset: 0x000B2654
		public static Quaterniond Add(Quaterniond left, Quaterniond right)
		{
			return new Quaterniond(left.Xyz + right.Xyz, left.W + right.W);
		}

		// Token: 0x060042C7 RID: 17095 RVA: 0x000B4480 File Offset: 0x000B2680
		public static void Add(ref Quaterniond left, ref Quaterniond right, out Quaterniond result)
		{
			result = new Quaterniond(left.Xyz + right.Xyz, left.W + right.W);
		}

		// Token: 0x060042C8 RID: 17096 RVA: 0x000B44AC File Offset: 0x000B26AC
		public static Quaterniond Sub(Quaterniond left, Quaterniond right)
		{
			return new Quaterniond(left.Xyz - right.Xyz, left.W - right.W);
		}

		// Token: 0x060042C9 RID: 17097 RVA: 0x000B44D8 File Offset: 0x000B26D8
		public static void Sub(ref Quaterniond left, ref Quaterniond right, out Quaterniond result)
		{
			result = new Quaterniond(left.Xyz - right.Xyz, left.W - right.W);
		}

		// Token: 0x060042CA RID: 17098 RVA: 0x000B4504 File Offset: 0x000B2704
		[Obsolete("Use Multiply instead.")]
		public static Quaterniond Mult(Quaterniond left, Quaterniond right)
		{
			return new Quaterniond(right.W * left.Xyz + left.W * right.Xyz + Vector3d.Cross(left.Xyz, right.Xyz), left.W * right.W - Vector3d.Dot(left.Xyz, right.Xyz));
		}

		// Token: 0x060042CB RID: 17099 RVA: 0x000B457C File Offset: 0x000B277C
		[Obsolete("Use Multiply instead.")]
		public static void Mult(ref Quaterniond left, ref Quaterniond right, out Quaterniond result)
		{
			result = new Quaterniond(right.W * left.Xyz + left.W * right.Xyz + Vector3d.Cross(left.Xyz, right.Xyz), left.W * right.W - Vector3d.Dot(left.Xyz, right.Xyz));
		}

		// Token: 0x060042CC RID: 17100 RVA: 0x000B45F0 File Offset: 0x000B27F0
		public static Quaterniond Multiply(Quaterniond left, Quaterniond right)
		{
			Quaterniond result;
			Quaterniond.Multiply(ref left, ref right, out result);
			return result;
		}

		// Token: 0x060042CD RID: 17101 RVA: 0x000B460C File Offset: 0x000B280C
		public static void Multiply(ref Quaterniond left, ref Quaterniond right, out Quaterniond result)
		{
			result = new Quaterniond(right.W * left.Xyz + left.W * right.Xyz + Vector3d.Cross(left.Xyz, right.Xyz), left.W * right.W - Vector3d.Dot(left.Xyz, right.Xyz));
		}

		// Token: 0x060042CE RID: 17102 RVA: 0x000B4680 File Offset: 0x000B2880
		public static void Multiply(ref Quaterniond quaternion, double scale, out Quaterniond result)
		{
			result = new Quaterniond(quaternion.X * scale, quaternion.Y * scale, quaternion.Z * scale, quaternion.W * scale);
		}

		// Token: 0x060042CF RID: 17103 RVA: 0x000B46B0 File Offset: 0x000B28B0
		public static Quaterniond Multiply(Quaterniond quaternion, double scale)
		{
			return new Quaterniond(quaternion.X * scale, quaternion.Y * scale, quaternion.Z * scale, quaternion.W * scale);
		}

		// Token: 0x060042D0 RID: 17104 RVA: 0x000B46DC File Offset: 0x000B28DC
		public static Quaterniond Conjugate(Quaterniond q)
		{
			return new Quaterniond(-q.Xyz, q.W);
		}

		// Token: 0x060042D1 RID: 17105 RVA: 0x000B46F8 File Offset: 0x000B28F8
		public static void Conjugate(ref Quaterniond q, out Quaterniond result)
		{
			result = new Quaterniond(-q.Xyz, q.W);
		}

		// Token: 0x060042D2 RID: 17106 RVA: 0x000B4718 File Offset: 0x000B2918
		public static Quaterniond Invert(Quaterniond q)
		{
			Quaterniond result;
			Quaterniond.Invert(ref q, out result);
			return result;
		}

		// Token: 0x060042D3 RID: 17107 RVA: 0x000B4730 File Offset: 0x000B2930
		public static void Invert(ref Quaterniond q, out Quaterniond result)
		{
			double lengthSquared = q.LengthSquared;
			if (lengthSquared != 0.0)
			{
				double num = 1.0 / lengthSquared;
				result = new Quaterniond(q.Xyz * -num, q.W * num);
				return;
			}
			result = q;
		}

		// Token: 0x060042D4 RID: 17108 RVA: 0x000B478C File Offset: 0x000B298C
		public static Quaterniond Normalize(Quaterniond q)
		{
			Quaterniond result;
			Quaterniond.Normalize(ref q, out result);
			return result;
		}

		// Token: 0x060042D5 RID: 17109 RVA: 0x000B47A4 File Offset: 0x000B29A4
		public static void Normalize(ref Quaterniond q, out Quaterniond result)
		{
			double num = 1.0 / q.Length;
			result = new Quaterniond(q.Xyz * num, q.W * num);
		}

		// Token: 0x060042D6 RID: 17110 RVA: 0x000B47E4 File Offset: 0x000B29E4
		public static Quaterniond FromAxisAngle(Vector3d axis, double angle)
		{
			if (axis.LengthSquared == 0.0)
			{
				return Quaterniond.Identity;
			}
			Quaterniond identity = Quaterniond.Identity;
			angle *= 0.5;
			axis.Normalize();
			identity.Xyz = axis * Math.Sin(angle);
			identity.W = Math.Cos(angle);
			return Quaterniond.Normalize(identity);
		}

		// Token: 0x060042D7 RID: 17111 RVA: 0x000B484C File Offset: 0x000B2A4C
		public static Quaterniond FromMatrix(Matrix3d matrix)
		{
			Quaterniond result;
			Quaterniond.FromMatrix(ref matrix, out result);
			return result;
		}

		// Token: 0x060042D8 RID: 17112 RVA: 0x000B4864 File Offset: 0x000B2A64
		public static void FromMatrix(ref Matrix3d matrix, out Quaterniond result)
		{
			double trace = matrix.Trace;
			if (trace > 0.0)
			{
				double num = Math.Sqrt(trace + 1.0) * 2.0;
				double num2 = 1.0 / num;
				result.w = num * 0.25;
				result.xyz.X = (matrix.Row2.Y - matrix.Row1.Z) * num2;
				result.xyz.Y = (matrix.Row0.Z - matrix.Row2.X) * num2;
				result.xyz.Z = (matrix.Row1.X - matrix.Row0.Y) * num2;
				return;
			}
			double x = matrix.Row0.X;
			double y = matrix.Row1.Y;
			double z = matrix.Row2.Z;
			if (x > y && x > z)
			{
				double num3 = Math.Sqrt(1.0 + x - y - z) * 2.0;
				double num4 = 1.0 / num3;
				result.w = (matrix.Row2.Y - matrix.Row1.Z) * num4;
				result.xyz.X = num3 * 0.25;
				result.xyz.Y = (matrix.Row0.Y + matrix.Row1.X) * num4;
				result.xyz.Z = (matrix.Row0.Z + matrix.Row2.X) * num4;
				return;
			}
			if (y > z)
			{
				double num5 = Math.Sqrt(1.0 + y - x - z) * 2.0;
				double num6 = 1.0 / num5;
				result.w = (matrix.Row0.Z - matrix.Row2.X) * num6;
				result.xyz.X = (matrix.Row0.Y + matrix.Row1.X) * num6;
				result.xyz.Y = num5 * 0.25;
				result.xyz.Z = (matrix.Row1.Z + matrix.Row2.Y) * num6;
				return;
			}
			double num7 = Math.Sqrt(1.0 + z - x - y) * 2.0;
			double num8 = 1.0 / num7;
			result.w = (matrix.Row1.X - matrix.Row0.Y) * num8;
			result.xyz.X = (matrix.Row0.Z + matrix.Row2.X) * num8;
			result.xyz.Y = (matrix.Row1.Z + matrix.Row2.Y) * num8;
			result.xyz.Z = num7 * 0.25;
		}

		// Token: 0x060042D9 RID: 17113 RVA: 0x000B4B80 File Offset: 0x000B2D80
		public static Quaterniond Slerp(Quaterniond q1, Quaterniond q2, double blend)
		{
			if (q1.LengthSquared == 0.0)
			{
				if (q2.LengthSquared == 0.0)
				{
					return Quaterniond.Identity;
				}
				return q2;
			}
			else
			{
				if (q2.LengthSquared == 0.0)
				{
					return q1;
				}
				double num = q1.W * q2.W + Vector3d.Dot(q1.Xyz, q2.Xyz);
				if (num >= 1.0 || num <= -1.0)
				{
					return q1;
				}
				if (num < 0.0)
				{
					q2.Xyz = -q2.Xyz;
					q2.W = -q2.W;
					num = -num;
				}
				double num5;
				double num6;
				if (num < 0.9900000095367432)
				{
					double num2 = Math.Acos(num);
					double num3 = Math.Sin(num2);
					double num4 = 1.0 / num3;
					num5 = Math.Sin(num2 * (1.0 - blend)) * num4;
					num6 = Math.Sin(num2 * blend) * num4;
				}
				else
				{
					num5 = 1.0 - blend;
					num6 = blend;
				}
				Quaterniond q3 = new Quaterniond(num5 * q1.Xyz + num6 * q2.Xyz, num5 * q1.W + num6 * q2.W);
				if (q3.LengthSquared > 0.0)
				{
					return Quaterniond.Normalize(q3);
				}
				return Quaterniond.Identity;
			}
		}

		// Token: 0x060042DA RID: 17114 RVA: 0x000B4CF4 File Offset: 0x000B2EF4
		public static Quaterniond operator +(Quaterniond left, Quaterniond right)
		{
			left.Xyz += right.Xyz;
			left.W += right.W;
			return left;
		}

		// Token: 0x060042DB RID: 17115 RVA: 0x000B4D28 File Offset: 0x000B2F28
		public static Quaterniond operator -(Quaterniond left, Quaterniond right)
		{
			left.Xyz -= right.Xyz;
			left.W -= right.W;
			return left;
		}

		// Token: 0x060042DC RID: 17116 RVA: 0x000B4D5C File Offset: 0x000B2F5C
		public static Quaterniond operator *(Quaterniond left, Quaterniond right)
		{
			Quaterniond.Multiply(ref left, ref right, out left);
			return left;
		}

		// Token: 0x060042DD RID: 17117 RVA: 0x000B4D6C File Offset: 0x000B2F6C
		public static Quaterniond operator *(Quaterniond quaternion, double scale)
		{
			Quaterniond.Multiply(ref quaternion, scale, out quaternion);
			return quaternion;
		}

		// Token: 0x060042DE RID: 17118 RVA: 0x000B4D7C File Offset: 0x000B2F7C
		public static Quaterniond operator *(double scale, Quaterniond quaternion)
		{
			return new Quaterniond(quaternion.X * scale, quaternion.Y * scale, quaternion.Z * scale, quaternion.W * scale);
		}

		// Token: 0x060042DF RID: 17119 RVA: 0x000B4DA8 File Offset: 0x000B2FA8
		public static bool operator ==(Quaterniond left, Quaterniond right)
		{
			return left.Equals(right);
		}

		// Token: 0x060042E0 RID: 17120 RVA: 0x000B4DB4 File Offset: 0x000B2FB4
		public static bool operator !=(Quaterniond left, Quaterniond right)
		{
			return !left.Equals(right);
		}

		// Token: 0x060042E1 RID: 17121 RVA: 0x000B4DC4 File Offset: 0x000B2FC4
		public override string ToString()
		{
			return string.Format("V: {0}, W: {1}", this.Xyz, this.W);
		}

		// Token: 0x060042E2 RID: 17122 RVA: 0x000B4DE8 File Offset: 0x000B2FE8
		public override bool Equals(object other)
		{
			return other is Quaterniond && this == (Quaterniond)other;
		}

		// Token: 0x060042E3 RID: 17123 RVA: 0x000B4E08 File Offset: 0x000B3008
		public override int GetHashCode()
		{
			return this.Xyz.GetHashCode() ^ this.W.GetHashCode();
		}

		// Token: 0x060042E4 RID: 17124 RVA: 0x000B4E38 File Offset: 0x000B3038
		public bool Equals(Quaterniond other)
		{
			return this.Xyz == other.Xyz && this.W == other.W;
		}

		// Token: 0x04004E54 RID: 20052
		private Vector3d xyz;

		// Token: 0x04004E55 RID: 20053
		private double w;

		// Token: 0x04004E56 RID: 20054
		public static readonly Quaterniond Identity = new Quaterniond(0.0, 0.0, 0.0, 1.0);
	}
}
