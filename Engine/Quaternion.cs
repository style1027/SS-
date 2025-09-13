using System;
using System.Runtime.CompilerServices;

namespace Engine
{
	// Token: 0x02000097 RID: 151
	public struct Quaternion : IEquatable<Quaternion>
	{
		// Token: 0x06000676 RID: 1654 RVA: 0x00023C60 File Offset: 0x00021E60
		public Quaternion(float x, float y, float z, float w)
		{
			this.X = x;
			this.Y = y;
			this.Z = z;
			this.W = w;
		}

		// Token: 0x06000677 RID: 1655 RVA: 0x00023C80 File Offset: 0x00021E80
		public Quaternion(Vector3 v, float s)
		{
			this.X = v.X;
			this.Y = v.Y;
			this.Z = v.Z;
			this.W = s;
		}

		// Token: 0x06000678 RID: 1656 RVA: 0x00023CB0 File Offset: 0x00021EB0
		public static implicit operator Quaternion([TupleElementNames(new string[]
		{
			"X",
			"Y",
			"Z",
			"W"
		})] ValueTuple<float, float, float, float> v)
		{
			return new Quaternion(v.Item1, v.Item2, v.Item3, v.Item4);
		}

		// Token: 0x06000679 RID: 1657 RVA: 0x00023CE0 File Offset: 0x00021EE0
		public override bool Equals(object obj)
		{
			bool flag = !(obj is Quaternion);
			return !flag && this.Equals((Quaternion)obj);
		}

		// Token: 0x0600067A RID: 1658 RVA: 0x00023D14 File Offset: 0x00021F14
		public override int GetHashCode()
		{
			return this.X.GetHashCode() + this.Y.GetHashCode() + this.Z.GetHashCode() + this.W.GetHashCode();
		}

		// Token: 0x0600067B RID: 1659 RVA: 0x00023D58 File Offset: 0x00021F58
		public override string ToString()
		{
			return string.Concat(new string[]
			{
				this.X.ToString(),
				",",
				this.Y.ToString(),
				",",
				this.Z.ToString(),
				",",
				this.W.ToString()
			});
		}

		// Token: 0x0600067C RID: 1660 RVA: 0x00023DC8 File Offset: 0x00021FC8
		public bool Equals(Quaternion other)
		{
			bool flag = this.X == other.X && this.Y == other.Y && this.Z == other.Z;
			return flag && this.W == other.W;
		}

		// Token: 0x0600067D RID: 1661 RVA: 0x00023E20 File Offset: 0x00022020
		public static Quaternion Conjugate(Quaternion q)
		{
			return new Quaternion(0f - q.X, 0f - q.Y, 0f - q.Z, q.W);
		}

		// Token: 0x0600067E RID: 1662 RVA: 0x00023E64 File Offset: 0x00022064
		public static Quaternion CreateFromAxisAngle(Vector3 axis, float angle)
		{
			float x = angle * 0.5f;
			float num = MathUtils.Sin(x);
			float w = MathUtils.Cos(x);
			return new Quaternion
			{
				X = axis.X * num,
				Y = axis.Y * num,
				Z = axis.Z * num,
				W = w
			};
		}

		// Token: 0x0600067F RID: 1663 RVA: 0x00023ECC File Offset: 0x000220CC
		public static Quaternion CreateFromRotationMatrix(Matrix m)
		{
			float num = m.M11 + m.M22 + m.M33;
			Quaternion result = default(Quaternion);
			bool flag = num > 0f;
			Quaternion result2;
			if (flag)
			{
				float num2 = MathUtils.Sqrt(num + 1f);
				result.W = num2 * 0.5f;
				num2 = 0.5f / num2;
				result.X = (m.M23 - m.M32) * num2;
				result.Y = (m.M31 - m.M13) * num2;
				result.Z = (m.M12 - m.M21) * num2;
				result2 = result;
			}
			else
			{
				bool flag2 = m.M11 >= m.M22 && m.M11 >= m.M33;
				if (flag2)
				{
					float num3 = MathUtils.Sqrt(1f + m.M11 - m.M22 - m.M33);
					float num4 = 0.5f / num3;
					result.X = 0.5f * num3;
					result.Y = (m.M12 + m.M21) * num4;
					result.Z = (m.M13 + m.M31) * num4;
					result.W = (m.M23 - m.M32) * num4;
					result2 = result;
				}
				else
				{
					bool flag3 = m.M22 > m.M33;
					if (flag3)
					{
						float num5 = MathUtils.Sqrt(1f + m.M22 - m.M11 - m.M33);
						float num6 = 0.5f / num5;
						result.X = (m.M21 + m.M12) * num6;
						result.Y = 0.5f * num5;
						result.Z = (m.M32 + m.M23) * num6;
						result.W = (m.M31 - m.M13) * num6;
						result2 = result;
					}
					else
					{
						float num7 = MathUtils.Sqrt(1f + m.M33 - m.M11 - m.M22);
						float num8 = 0.5f / num7;
						result.X = (m.M31 + m.M13) * num8;
						result.Y = (m.M32 + m.M23) * num8;
						result.Z = 0.5f * num7;
						result.W = (m.M12 - m.M21) * num8;
						result2 = result;
					}
				}
			}
			return result2;
		}

		// Token: 0x06000680 RID: 1664 RVA: 0x00024148 File Offset: 0x00022348
		public static Quaternion CreateFromYawPitchRoll(float yaw, float pitch, float roll)
		{
			float x = roll * 0.5f;
			float x2 = pitch * 0.5f;
			float x3 = yaw * 0.5f;
			float num = MathUtils.Sin(x);
			float num2 = MathUtils.Cos(x);
			float num3 = MathUtils.Sin(x2);
			float num4 = MathUtils.Cos(x2);
			float num5 = MathUtils.Sin(x3);
			float num6 = MathUtils.Cos(x3);
			return new Quaternion(num6 * num3 * num2 + num5 * num4 * num, num5 * num4 * num2 - num6 * num3 * num, num6 * num4 * num - num5 * num3 * num2, num6 * num4 * num2 + num5 * num3 * num);
		}

		// Token: 0x06000681 RID: 1665 RVA: 0x000241E8 File Offset: 0x000223E8
		public static float Dot(Quaternion q1, Quaternion q2)
		{
			return q1.X * q2.X + q1.Y * q2.Y + q1.Z * q2.Z + q1.W * q2.W;
		}

		// Token: 0x06000682 RID: 1666 RVA: 0x00024234 File Offset: 0x00022434
		public static Quaternion Inverse(Quaternion q)
		{
			float num = q.X * q.X + q.Y * q.Y + q.Z * q.Z + q.W * q.W;
			float num2 = 1f / num;
			return new Quaternion
			{
				X = (0f - q.X) * num2,
				Y = (0f - q.Y) * num2,
				Z = (0f - q.Z) * num2,
				W = q.W * num2
			};
		}

		// Token: 0x06000683 RID: 1667 RVA: 0x000242E0 File Offset: 0x000224E0
		public float Length()
		{
			return MathUtils.Sqrt(this.LengthSquared());
		}

		// Token: 0x06000684 RID: 1668 RVA: 0x00024300 File Offset: 0x00022500
		public float LengthSquared()
		{
			return this.X * this.X + this.Y * this.Y + this.Z * this.Z + this.W * this.W;
		}

		// Token: 0x06000685 RID: 1669 RVA: 0x0002434C File Offset: 0x0002254C
		public static Quaternion Lerp(Quaternion q1, Quaternion q2, float f)
		{
			float num = 1f - f;
			Quaternion result = default(Quaternion);
			bool flag = q1.X * q2.X + q1.Y * q2.Y + q1.Z * q2.Z + q1.W * q2.W >= 0f;
			if (flag)
			{
				result.X = num * q1.X + f * q2.X;
				result.Y = num * q1.Y + f * q2.Y;
				result.Z = num * q1.Z + f * q2.Z;
				result.W = num * q1.W + f * q2.W;
			}
			else
			{
				result.X = num * q1.X - f * q2.X;
				result.Y = num * q1.Y - f * q2.Y;
				result.Z = num * q1.Z - f * q2.Z;
				result.W = num * q1.W - f * q2.W;
			}
			float num2 = 1f / result.Length();
			result.X *= num2;
			result.Y *= num2;
			result.Z *= num2;
			result.W *= num2;
			return result;
		}

		// Token: 0x06000686 RID: 1670 RVA: 0x000244BC File Offset: 0x000226BC
		public static Quaternion Slerp(Quaternion q1, Quaternion q2, float f)
		{
			float num = q1.X * q2.X + q1.Y * q2.Y + q1.Z * q2.Z + q1.W * q2.W;
			bool flag = false;
			bool flag2 = num < 0f;
			if (flag2)
			{
				flag = true;
				num = 0f - num;
			}
			bool flag3 = num > 0.999999f;
			float num2;
			float num3;
			if (flag3)
			{
				num2 = 1f - f;
				num3 = (flag ? (0f - f) : f);
			}
			else
			{
				float num4 = MathUtils.Acos(num);
				float num5 = 1f / MathUtils.Sin(num4);
				num2 = MathUtils.Sin((1f - f) * num4) * num5;
				num3 = (flag ? ((0f - MathUtils.Sin(f * num4)) * num5) : (MathUtils.Sin(f * num4) * num5));
			}
			return new Quaternion
			{
				X = num2 * q1.X + num3 * q2.X,
				Y = num2 * q1.Y + num3 * q2.Y,
				Z = num2 * q1.Z + num3 * q2.Z,
				W = num2 * q1.W + num3 * q2.W
			};
		}

		// Token: 0x06000687 RID: 1671 RVA: 0x00024608 File Offset: 0x00022808
		public static Quaternion Normalize(Quaternion q)
		{
			float num = q.Length();
			bool flag = num == 0f;
			Quaternion result;
			if (flag)
			{
				result = Quaternion.Identity;
			}
			else
			{
				result = q / num;
			}
			return result;
		}

		// Token: 0x06000688 RID: 1672 RVA: 0x00024640 File Offset: 0x00022840
		public Matrix ToMatrix()
		{
			float num = this.X * this.X;
			float num2 = this.Y * this.Y;
			float num3 = this.Z * this.Z;
			float num4 = this.X * this.Y;
			float num5 = this.Z * this.W;
			float num6 = this.X * this.Z;
			float num7 = this.Y * this.W;
			float num8 = this.Y * this.Z;
			float num9 = this.X * this.W;
			return new Matrix
			{
				M11 = 1f - 2f * (num2 + num3),
				M12 = 2f * (num4 + num5),
				M13 = 2f * (num6 - num7),
				M14 = 0f,
				M21 = 2f * (num4 - num5),
				M22 = 1f - 2f * (num3 + num),
				M23 = 2f * (num8 + num9),
				M24 = 0f,
				M31 = 2f * (num6 + num7),
				M32 = 2f * (num8 - num9),
				M33 = 1f - 2f * (num2 + num),
				M34 = 0f,
				M41 = 0f,
				M42 = 0f,
				M43 = 0f,
				M44 = 1f
			};
		}

		// Token: 0x06000689 RID: 1673 RVA: 0x000247E4 File Offset: 0x000229E4
		public Vector3 GetRightVector()
		{
			return new Vector3(1f - 2f * (this.Y * this.Y + this.Z * this.Z), 2f * (this.X * this.Y + this.Z * this.W), 2f * (this.X * this.Z - this.W * this.Y));
		}

		// Token: 0x0600068A RID: 1674 RVA: 0x00024864 File Offset: 0x00022A64
		public Vector3 GetUpVector()
		{
			return new Vector3(2f * (this.X * this.Y - this.Z * this.W), 1f - 2f * (this.X * this.X + this.Z * this.Z), 2f * (this.Y * this.Z + this.X * this.W));
		}

		// Token: 0x0600068B RID: 1675 RVA: 0x000248E4 File Offset: 0x00022AE4
		public Vector3 GetForwardVector()
		{
			return new Vector3(-2f * (this.Y * this.W + this.X * this.Z), 2f * (this.X * this.W - this.Y * this.Z), 2f * (this.X * this.X + this.Y * this.Y) - 1f);
		}

		// Token: 0x0600068C RID: 1676 RVA: 0x00024964 File Offset: 0x00022B64
		public Vector3 ToYawPitchRoll()
		{
			float num = -2f * (this.Y * this.W + this.X * this.Z);
			float x = 2f * (this.X * this.W - this.Y * this.Z);
			float num2 = 2f * (this.X * this.X + this.Y * this.Y) - 1f;
			float y = 2f * (this.X * this.Y + this.Z * this.W);
			float x2 = 1f - 2f * (this.X * this.X + this.Z * this.Z);
			float x3 = MathUtils.Atan2(0f - num, 0f - num2);
			float y2 = MathUtils.Asin(x);
			float z = MathUtils.Atan2(y, x2);
			return new Vector3(x3, y2, z);
		}

		// Token: 0x0600068D RID: 1677 RVA: 0x00024A64 File Offset: 0x00022C64
		public static bool operator ==(Quaternion q1, Quaternion q2)
		{
			return q1.Equals(q2);
		}

		// Token: 0x0600068E RID: 1678 RVA: 0x00024A80 File Offset: 0x00022C80
		public static bool operator !=(Quaternion q1, Quaternion q2)
		{
			return !q1.Equals(q2);
		}

		// Token: 0x0600068F RID: 1679 RVA: 0x00024AA0 File Offset: 0x00022CA0
		public static Quaternion operator +(Quaternion q)
		{
			return q;
		}

		// Token: 0x06000690 RID: 1680 RVA: 0x00024AB4 File Offset: 0x00022CB4
		public static Quaternion operator -(Quaternion q)
		{
			return new Quaternion(0f - q.X, 0f - q.Y, 0f - q.Z, 0f - q.W);
		}

		// Token: 0x06000691 RID: 1681 RVA: 0x00024AFC File Offset: 0x00022CFC
		public static Quaternion operator +(Quaternion q1, Quaternion q2)
		{
			return new Quaternion(q1.X + q2.X, q1.Y + q2.Y, q1.Z + q2.Z, q1.W + q2.W);
		}

		// Token: 0x06000692 RID: 1682 RVA: 0x00024B48 File Offset: 0x00022D48
		public static Quaternion operator -(Quaternion q1, Quaternion q2)
		{
			return new Quaternion(q1.X - q2.X, q1.Y - q2.Y, q1.Z - q2.Z, q1.W - q2.W);
		}

		// Token: 0x06000693 RID: 1683 RVA: 0x00024B94 File Offset: 0x00022D94
		public static Quaternion operator *(Quaternion q1, Quaternion q2)
		{
			float x = q1.X;
			float y = q1.Y;
			float z = q1.Z;
			float w = q1.W;
			float x2 = q2.X;
			float y2 = q2.Y;
			float z2 = q2.Z;
			float w2 = q2.W;
			float num = y * z2 - z * y2;
			float num2 = z * x2 - x * z2;
			float num3 = x * y2 - y * x2;
			float num4 = x * x2 + y * y2 + z * z2;
			return new Quaternion
			{
				X = x * w2 + x2 * w + num,
				Y = y * w2 + y2 * w + num2,
				Z = z * w2 + z2 * w + num3,
				W = w * w2 - num4
			};
		}

		// Token: 0x06000694 RID: 1684 RVA: 0x00024C68 File Offset: 0x00022E68
		public static Quaternion operator *(Quaternion q, float s)
		{
			return new Quaternion(q.X * s, q.Y * s, q.Z * s, q.W * s);
		}

		// Token: 0x06000695 RID: 1685 RVA: 0x00024CA0 File Offset: 0x00022EA0
		public static Quaternion operator /(Quaternion q1, Quaternion q2)
		{
			float x = q1.X;
			float y = q1.Y;
			float z = q1.Z;
			float w = q1.W;
			float num = q2.X * q2.X + q2.Y * q2.Y + q2.Z * q2.Z + q2.W * q2.W;
			float num2 = 1f / num;
			float num3 = (0f - q2.X) * num2;
			float num4 = (0f - q2.Y) * num2;
			float num5 = (0f - q2.Z) * num2;
			float num6 = q2.W * num2;
			float num7 = y * num5 - z * num4;
			float num8 = z * num3 - x * num5;
			float num9 = x * num4 - y * num3;
			float num10 = x * num3 + y * num4 + z * num5;
			return new Quaternion
			{
				X = x * num6 + num3 * w + num7,
				Y = y * num6 + num4 * w + num8,
				Z = z * num6 + num5 * w + num9,
				W = w * num6 - num10
			};
		}

		// Token: 0x06000696 RID: 1686 RVA: 0x00024DD4 File Offset: 0x00022FD4
		public static Quaternion operator /(Quaternion q, float d)
		{
			float num = 1f / d;
			return new Quaternion(q.X * num, q.Y * num, q.Z * num, q.W * num);
		}

		// Token: 0x04000364 RID: 868
		public float X;

		// Token: 0x04000365 RID: 869
		public float Y;

		// Token: 0x04000366 RID: 870
		public float Z;

		// Token: 0x04000367 RID: 871
		public float W;

		// Token: 0x04000368 RID: 872
		public static readonly Quaternion Identity = new Quaternion(0f, 0f, 0f, 1f);
	}
}
