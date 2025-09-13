using System;

namespace Engine
{
	// Token: 0x02000092 RID: 146
	public struct Matrix : IEquatable<Matrix>
	{
		// Token: 0x170000E1 RID: 225
		// (get) Token: 0x06000605 RID: 1541 RVA: 0x00020B70 File Offset: 0x0001ED70
		// (set) Token: 0x06000606 RID: 1542 RVA: 0x00020B99 File Offset: 0x0001ED99
		public Vector3 Right
		{
			get
			{
				return new Vector3(this.M11, this.M12, this.M13);
			}
			set
			{
				this.M11 = value.X;
				this.M12 = value.Y;
				this.M13 = value.Z;
			}
		}

		// Token: 0x170000E2 RID: 226
		// (get) Token: 0x06000607 RID: 1543 RVA: 0x00020BC0 File Offset: 0x0001EDC0
		// (set) Token: 0x06000608 RID: 1544 RVA: 0x00020BE9 File Offset: 0x0001EDE9
		public Vector3 Up
		{
			get
			{
				return new Vector3(this.M21, this.M22, this.M23);
			}
			set
			{
				this.M21 = value.X;
				this.M22 = value.Y;
				this.M23 = value.Z;
			}
		}

		// Token: 0x170000E3 RID: 227
		// (get) Token: 0x06000609 RID: 1545 RVA: 0x00020C10 File Offset: 0x0001EE10
		// (set) Token: 0x0600060A RID: 1546 RVA: 0x00020C4B File Offset: 0x0001EE4B
		public Vector3 Forward
		{
			get
			{
				return new Vector3(0f - this.M31, 0f - this.M32, 0f - this.M33);
			}
			set
			{
				this.M31 = 0f - value.X;
				this.M32 = 0f - value.Y;
				this.M33 = 0f - value.Z;
			}
		}

		// Token: 0x170000E4 RID: 228
		// (get) Token: 0x0600060B RID: 1547 RVA: 0x00020C84 File Offset: 0x0001EE84
		// (set) Token: 0x0600060C RID: 1548 RVA: 0x00020CAD File Offset: 0x0001EEAD
		public Vector3 Translation
		{
			get
			{
				return new Vector3(this.M41, this.M42, this.M43);
			}
			set
			{
				this.M41 = value.X;
				this.M42 = value.Y;
				this.M43 = value.Z;
			}
		}

		// Token: 0x170000E5 RID: 229
		// (get) Token: 0x0600060D RID: 1549 RVA: 0x00020CD4 File Offset: 0x0001EED4
		// (set) Token: 0x0600060E RID: 1550 RVA: 0x00020D3E File Offset: 0x0001EF3E
		public Matrix TranslationMatrix
		{
			get
			{
				return new Matrix(1f, 0f, 0f, 0f, 0f, 1f, 0f, 0f, 0f, 0f, 1f, 0f, this.M41, this.M42, this.M43, 1f);
			}
			set
			{
				this.M41 = value.M41;
				this.M42 = value.M42;
				this.M43 = value.M43;
			}
		}

		// Token: 0x170000E6 RID: 230
		// (get) Token: 0x0600060F RID: 1551 RVA: 0x00020D68 File Offset: 0x0001EF68
		// (set) Token: 0x06000610 RID: 1552 RVA: 0x00020DD8 File Offset: 0x0001EFD8
		public Matrix OrientationMatrix
		{
			get
			{
				return new Matrix(this.M11, this.M12, this.M13, 0f, this.M21, this.M22, this.M23, 0f, this.M31, this.M32, this.M33, 0f, 0f, 0f, 0f, 1f);
			}
			set
			{
				this.M11 = value.M11;
				this.M12 = value.M12;
				this.M13 = value.M13;
				this.M21 = value.M21;
				this.M22 = value.M22;
				this.M23 = value.M23;
				this.M31 = value.M31;
				this.M32 = value.M32;
				this.M33 = value.M33;
			}
		}

		// Token: 0x06000611 RID: 1553 RVA: 0x00020E54 File Offset: 0x0001F054
		public Matrix(float m11, float m12, float m13, float m14, float m21, float m22, float m23, float m24, float m31, float m32, float m33, float m34, float m41, float m42, float m43, float m44)
		{
			this.M11 = m11;
			this.M12 = m12;
			this.M13 = m13;
			this.M14 = m14;
			this.M21 = m21;
			this.M22 = m22;
			this.M23 = m23;
			this.M24 = m24;
			this.M31 = m31;
			this.M32 = m32;
			this.M33 = m33;
			this.M34 = m34;
			this.M41 = m41;
			this.M42 = m42;
			this.M43 = m43;
			this.M44 = m44;
		}

		// Token: 0x06000612 RID: 1554 RVA: 0x00020EE0 File Offset: 0x0001F0E0
		public override bool Equals(object obj)
		{
			bool flag = !(obj is Matrix);
			return !flag && this.Equals((Matrix)obj);
		}

		// Token: 0x06000613 RID: 1555 RVA: 0x00020F14 File Offset: 0x0001F114
		public override int GetHashCode()
		{
			return this.M11.GetHashCode() + this.M12.GetHashCode() + this.M13.GetHashCode() + this.M14.GetHashCode() + this.M21.GetHashCode() + this.M22.GetHashCode() + this.M23.GetHashCode() + this.M24.GetHashCode() + this.M31.GetHashCode() + this.M32.GetHashCode() + this.M33.GetHashCode() + this.M34.GetHashCode() + this.M41.GetHashCode() + this.M42.GetHashCode() + this.M43.GetHashCode() + this.M44.GetHashCode();
		}

		// Token: 0x06000614 RID: 1556 RVA: 0x00020FE8 File Offset: 0x0001F1E8
		public override string ToString()
		{
			return string.Format("{0},{1},{2},{3}, {4},{5},{6},{7}, {8},{9},{10},{11}, {12},{13},{14},{15}", new object[]
			{
				this.M11,
				this.M12,
				this.M13,
				this.M14,
				this.M21,
				this.M22,
				this.M23,
				this.M24,
				this.M31,
				this.M32,
				this.M33,
				this.M34,
				this.M41,
				this.M42,
				this.M43,
				this.M44
			});
		}

		// Token: 0x06000615 RID: 1557 RVA: 0x000210F4 File Offset: 0x0001F2F4
		public bool Equals(Matrix other)
		{
			bool flag = this.M11 == other.M11 && this.M22 == other.M22 && this.M33 == other.M33 && this.M44 == other.M44 && this.M12 == other.M12 && this.M13 == other.M13 && this.M14 == other.M14 && this.M21 == other.M21 && this.M23 == other.M23 && this.M24 == other.M24 && this.M31 == other.M31 && this.M32 == other.M32 && this.M34 == other.M34 && this.M41 == other.M41 && this.M42 == other.M42;
			return flag && this.M43 == other.M43;
		}

		// Token: 0x06000616 RID: 1558 RVA: 0x00021204 File Offset: 0x0001F404
		public float Determinant()
		{
			float num = this.M33 * this.M44 - this.M34 * this.M43;
			float num2 = this.M32 * this.M44 - this.M34 * this.M42;
			float num3 = this.M32 * this.M43 - this.M33 * this.M42;
			float num4 = this.M31 * this.M44 - this.M34 * this.M41;
			float num5 = this.M31 * this.M43 - this.M33 * this.M41;
			float num6 = this.M31 * this.M42 - this.M32 * this.M41;
			return this.M11 * (this.M22 * num - this.M23 * num2 + this.M24 * num3) - this.M12 * (this.M21 * num - this.M23 * num4 + this.M24 * num5) + this.M13 * (this.M21 * num2 - this.M22 * num4 + this.M24 * num6) - this.M14 * (this.M21 * num3 - this.M22 * num5 + this.M23 * num6);
		}

		// Token: 0x06000617 RID: 1559 RVA: 0x00021350 File Offset: 0x0001F550
		public Vector3 ToYawPitchRoll()
		{
			Vector3 vector;
			Quaternion rotation;
			Vector3 vector2;
			this.Decompose(out vector, out rotation, out vector2);
			return rotation.ToYawPitchRoll();
		}

		// Token: 0x06000618 RID: 1560 RVA: 0x00021378 File Offset: 0x0001F578
		public bool Decompose(out Vector3 scale, out Quaternion rotation, out Vector3 translation)
		{
			translation.X = this.M41;
			translation.Y = this.M42;
			translation.Z = this.M43;
			float num = (float)((this.M11 * this.M12 * this.M13 * this.M14 >= 0f) ? 1 : -1);
			float num2 = (float)((this.M21 * this.M22 * this.M23 * this.M24 >= 0f) ? 1 : -1);
			float num3 = (float)((this.M31 * this.M32 * this.M33 * this.M34 >= 0f) ? 1 : -1);
			scale.X = num * MathUtils.Sqrt(this.M11 * this.M11 + this.M12 * this.M12 + this.M13 * this.M13);
			scale.Y = num2 * MathUtils.Sqrt(this.M21 * this.M21 + this.M22 * this.M22 + this.M23 * this.M23);
			scale.Z = num3 * MathUtils.Sqrt(this.M31 * this.M31 + this.M32 * this.M32 + this.M33 * this.M33);
			bool flag = scale.X == 0f || scale.Y == 0f || scale.Z == 0f;
			bool result;
			if (flag)
			{
				rotation = Quaternion.Identity;
				result = false;
			}
			else
			{
				rotation = Quaternion.CreateFromRotationMatrix(new Matrix(this.M11 / scale.X, this.M12 / scale.X, this.M13 / scale.X, 0f, this.M21 / scale.Y, this.M22 / scale.Y, this.M23 / scale.Y, 0f, this.M31 / scale.Z, this.M32 / scale.Z, this.M33 / scale.Z, 0f, 0f, 0f, 0f, 1f));
				result = true;
			}
			return result;
		}

		// Token: 0x06000619 RID: 1561 RVA: 0x000215B8 File Offset: 0x0001F7B8
		public static Matrix CreateFromAxisAngle(Vector3 axis, float angle)
		{
			float x = axis.X;
			float y = axis.Y;
			float z = axis.Z;
			float num = MathUtils.Sin(angle);
			float num2 = MathUtils.Cos(angle);
			float num3 = x * x;
			float num4 = y * y;
			float num5 = z * z;
			float num6 = x * y;
			float num7 = x * z;
			float num8 = y * z;
			return new Matrix
			{
				M11 = num3 + num2 * (1f - num3),
				M12 = num6 - num2 * num6 + num * z,
				M13 = num7 - num2 * num7 - num * y,
				M14 = 0f,
				M21 = num6 - num2 * num6 - num * z,
				M22 = num4 + num2 * (1f - num4),
				M23 = num8 - num2 * num8 + num * x,
				M24 = 0f,
				M31 = num7 - num2 * num7 + num * y,
				M32 = num8 - num2 * num8 - num * x,
				M33 = num5 + num2 * (1f - num5),
				M34 = 0f,
				M41 = 0f,
				M42 = 0f,
				M43 = 0f,
				M44 = 1f
			};
		}

		// Token: 0x0600061A RID: 1562 RVA: 0x00021720 File Offset: 0x0001F920
		public static Matrix CreateFromQuaternion(Quaternion quaternion)
		{
			return quaternion.ToMatrix();
		}

		// Token: 0x0600061B RID: 1563 RVA: 0x0002173C File Offset: 0x0001F93C
		public static Matrix CreateFromYawPitchRoll(float yaw, float pitch, float roll)
		{
			return Quaternion.CreateFromYawPitchRoll(yaw, pitch, roll).ToMatrix();
		}

		// Token: 0x0600061C RID: 1564 RVA: 0x00021760 File Offset: 0x0001F960
		public static Matrix CreateLookAt(Vector3 position, Vector3 target, Vector3 up)
		{
			Vector3 vector = Vector3.Normalize(position - target);
			Vector3 vector2 = Vector3.Normalize(Vector3.Cross(up, vector));
			up = Vector3.Normalize(Vector3.Cross(vector, vector2));
			return new Matrix
			{
				M11 = vector2.X,
				M12 = up.X,
				M13 = vector.X,
				M14 = 0f,
				M21 = vector2.Y,
				M22 = up.Y,
				M23 = vector.Y,
				M24 = 0f,
				M31 = vector2.Z,
				M32 = up.Z,
				M33 = vector.Z,
				M34 = 0f,
				M41 = 0f - Vector3.Dot(vector2, position),
				M42 = 0f - Vector3.Dot(up, position),
				M43 = 0f - Vector3.Dot(vector, position),
				M44 = 1f
			};
		}

		// Token: 0x0600061D RID: 1565 RVA: 0x00021884 File Offset: 0x0001FA84
		public static Matrix CreateOrthographic(float width, float height, float nearPlane, float farPlane)
		{
			Matrix result = default(Matrix);
			result.M11 = 2f / width;
			result.M12 = (result.M13 = (result.M14 = 0f));
			result.M22 = 2f / height;
			result.M21 = (result.M23 = (result.M24 = 0f));
			result.M33 = 1f / (nearPlane - farPlane);
			result.M31 = (result.M32 = (result.M34 = 0f));
			result.M41 = (result.M42 = 0f);
			result.M43 = nearPlane / (nearPlane - farPlane);
			result.M44 = 1f;
			return result;
		}

		// Token: 0x0600061E RID: 1566 RVA: 0x0002195C File Offset: 0x0001FB5C
		public static Matrix CreateOrthographicOffCenter(float left, float right, float bottom, float top, float nearPlane, float farPlane)
		{
			return new Matrix
			{
				M11 = 2f / (right - left),
				M12 = 0f,
				M13 = 0f,
				M14 = 0f,
				M21 = 0f,
				M22 = 2f / (top - bottom),
				M23 = 0f,
				M24 = 0f,
				M31 = 0f,
				M32 = 0f,
				M33 = 1f / (nearPlane - farPlane),
				M34 = 0f,
				M41 = (left + right) / (left - right),
				M42 = (top + bottom) / (bottom - top),
				M43 = nearPlane / (nearPlane - farPlane),
				M44 = 1f
			};
		}

		// Token: 0x0600061F RID: 1567 RVA: 0x00021A4C File Offset: 0x0001FC4C
		public static Matrix CreatePerspective(float width, float height, float nearPlane, float farPlane)
		{
			Matrix result = default(Matrix);
			result.M11 = 2f * nearPlane / width;
			result.M12 = (result.M13 = (result.M14 = 0f));
			result.M22 = 2f * nearPlane / height;
			result.M21 = (result.M23 = (result.M24 = 0f));
			result.M33 = farPlane / (nearPlane - farPlane);
			result.M31 = (result.M32 = 0f);
			result.M34 = -1f;
			result.M41 = (result.M42 = (result.M44 = 0f));
			result.M43 = nearPlane * farPlane / (nearPlane - farPlane);
			return result;
		}

		// Token: 0x06000620 RID: 1568 RVA: 0x00021B24 File Offset: 0x0001FD24
		public static Matrix CreatePerspectiveFieldOfView(float fieldOfViewY, float aspectRatio, float nearPlane, float farPlane)
		{
			float num = 1f / MathUtils.Tan(fieldOfViewY * 0.5f);
			Matrix result = default(Matrix);
			result.M11 = num / aspectRatio;
			result.M12 = (result.M13 = (result.M14 = 0f));
			result.M22 = num;
			result.M21 = (result.M23 = (result.M24 = 0f));
			result.M31 = (result.M32 = 0f);
			result.M33 = farPlane / (nearPlane - farPlane);
			result.M34 = -1f;
			result.M41 = (result.M42 = (result.M44 = 0f));
			result.M43 = nearPlane * farPlane / (nearPlane - farPlane);
			return result;
		}

		// Token: 0x06000621 RID: 1569 RVA: 0x00021C00 File Offset: 0x0001FE00
		public static Matrix CreatePerspectiveOffCenter(float left, float right, float bottom, float top, float nearPlane, float farPlane)
		{
			Matrix result = default(Matrix);
			result.M11 = 2f * nearPlane / (right - left);
			result.M12 = (result.M13 = (result.M14 = 0f));
			result.M22 = 2f * nearPlane / (top - bottom);
			result.M21 = (result.M23 = (result.M24 = 0f));
			result.M31 = (left + right) / (right - left);
			result.M32 = (top + bottom) / (top - bottom);
			result.M33 = farPlane / (nearPlane - farPlane);
			result.M34 = -1f;
			result.M43 = nearPlane * farPlane / (nearPlane - farPlane);
			result.M41 = (result.M42 = (result.M44 = 0f));
			return result;
		}

		// Token: 0x06000622 RID: 1570 RVA: 0x00021CEC File Offset: 0x0001FEEC
		public static Matrix CreateRotationX(float radians)
		{
			Matrix identity = Matrix.Identity;
			float num = MathUtils.Cos(radians);
			float num2 = MathUtils.Sin(radians);
			identity.M22 = num;
			identity.M23 = num2;
			identity.M32 = 0f - num2;
			identity.M33 = num;
			return identity;
		}

		// Token: 0x06000623 RID: 1571 RVA: 0x00021D3C File Offset: 0x0001FF3C
		public static Matrix CreateRotationY(float radians)
		{
			Matrix identity = Matrix.Identity;
			float num = MathUtils.Cos(radians);
			float num2 = MathUtils.Sin(radians);
			identity.M11 = num;
			identity.M13 = 0f - num2;
			identity.M31 = num2;
			identity.M33 = num;
			return identity;
		}

		// Token: 0x06000624 RID: 1572 RVA: 0x00021D8C File Offset: 0x0001FF8C
		public static Matrix CreateRotationZ(float radians)
		{
			Matrix identity = Matrix.Identity;
			float num = MathUtils.Cos(radians);
			float num2 = MathUtils.Sin(radians);
			identity.M11 = num;
			identity.M12 = num2;
			identity.M21 = 0f - num2;
			identity.M22 = num;
			return identity;
		}

		// Token: 0x06000625 RID: 1573 RVA: 0x00021DDC File Offset: 0x0001FFDC
		public static Matrix CreateScale(float scale)
		{
			return new Matrix(scale, 0f, 0f, 0f, 0f, scale, 0f, 0f, 0f, 0f, scale, 0f, 0f, 0f, 0f, 1f);
		}

		// Token: 0x06000626 RID: 1574 RVA: 0x00021E38 File Offset: 0x00020038
		public static Matrix CreateScale(float x, float y, float z)
		{
			return new Matrix(x, 0f, 0f, 0f, 0f, y, 0f, 0f, 0f, 0f, z, 0f, 0f, 0f, 0f, 1f);
		}

		// Token: 0x06000627 RID: 1575 RVA: 0x00021E94 File Offset: 0x00020094
		public static Matrix CreateScale(Vector3 scale)
		{
			return new Matrix(scale.X, 0f, 0f, 0f, 0f, scale.Y, 0f, 0f, 0f, 0f, scale.Z, 0f, 0f, 0f, 0f, 1f);
		}

		// Token: 0x06000628 RID: 1576 RVA: 0x00021F00 File Offset: 0x00020100
		public static Matrix CreateTranslation(float x, float y, float z)
		{
			return new Matrix(1f, 0f, 0f, 0f, 0f, 1f, 0f, 0f, 0f, 0f, 1f, 0f, x, y, z, 1f);
		}

		// Token: 0x06000629 RID: 1577 RVA: 0x00021F5C File Offset: 0x0002015C
		public static Matrix CreateTranslation(Vector3 position)
		{
			return new Matrix(1f, 0f, 0f, 0f, 0f, 1f, 0f, 0f, 0f, 0f, 1f, 0f, position.X, position.Y, position.Z, 1f);
		}

		// Token: 0x0600062A RID: 1578 RVA: 0x00021FC8 File Offset: 0x000201C8
		public static Matrix CreateWorld(Vector3 position, Vector3 forward, Vector3 up)
		{
			forward = Vector3.Normalize(forward);
			Vector3 vector = Vector3.Normalize(Vector3.Cross(forward, Vector3.Normalize(up)));
			up = Vector3.Normalize(Vector3.Cross(vector, forward));
			return new Matrix
			{
				Right = vector,
				Up = up,
				Forward = forward,
				Translation = position,
				M44 = 1f
			};
		}

		// Token: 0x0600062B RID: 1579 RVA: 0x0002203C File Offset: 0x0002023C
		public static Matrix CreateShadow(Vector4 lightDirection, Plane plane)
		{
			float num = plane.Normal.X * lightDirection.X + plane.Normal.Y * lightDirection.Y + plane.Normal.Z * lightDirection.Z;
			float num2 = 0f - plane.Normal.X;
			float num3 = 0f - plane.Normal.Y;
			float num4 = 0f - plane.Normal.Z;
			float num5 = 0f - plane.D;
			return new Matrix
			{
				M11 = num2 * lightDirection.X + num,
				M21 = num3 * lightDirection.X,
				M31 = num4 * lightDirection.X,
				M41 = num5 * lightDirection.X,
				M12 = num2 * lightDirection.Y,
				M22 = num3 * lightDirection.Y + num,
				M32 = num4 * lightDirection.Y,
				M42 = num5 * lightDirection.Y,
				M13 = num2 * lightDirection.Z,
				M23 = num3 * lightDirection.Z,
				M33 = num4 * lightDirection.Z + num,
				M43 = num5 * lightDirection.Z,
				M14 = num2 * lightDirection.W,
				M24 = num3 * lightDirection.W,
				M34 = num4 * lightDirection.W,
				M44 = num5 * lightDirection.W + num
			};
		}

		// Token: 0x0600062C RID: 1580 RVA: 0x000221D4 File Offset: 0x000203D4
		public static Matrix Transpose(Matrix m)
		{
			return new Matrix(m.M11, m.M21, m.M31, m.M41, m.M12, m.M22, m.M32, m.M42, m.M13, m.M23, m.M33, m.M43, m.M14, m.M24, m.M34, m.M44);
		}

		// Token: 0x0600062D RID: 1581 RVA: 0x0002224C File Offset: 0x0002044C
		public static Matrix Invert(Matrix m)
		{
			float m2 = m.M11;
			float m3 = m.M12;
			float m4 = m.M13;
			float m5 = m.M14;
			float m6 = m.M21;
			float m7 = m.M22;
			float m8 = m.M23;
			float m9 = m.M24;
			float m10 = m.M31;
			float m11 = m.M32;
			float m12 = m.M33;
			float m13 = m.M34;
			float m14 = m.M41;
			float m15 = m.M42;
			float m16 = m.M43;
			float m17 = m.M44;
			float num = m12 * m17 - m13 * m16;
			float num2 = m11 * m17 - m13 * m15;
			float num3 = m11 * m16 - m12 * m15;
			float num4 = m10 * m17 - m13 * m14;
			float num5 = m10 * m16 - m12 * m14;
			float num6 = m10 * m15 - m11 * m14;
			float num7 = m7 * num - m8 * num2 + m9 * num3;
			float num8 = 0f - (m6 * num - m8 * num4 + m9 * num5);
			float num9 = m6 * num2 - m7 * num4 + m9 * num6;
			float num10 = 0f - (m6 * num3 - m7 * num5 + m8 * num6);
			float num11 = 1f / (m2 * num7 + m3 * num8 + m4 * num9 + m5 * num10);
			Matrix result = default(Matrix);
			result.M11 = num7 * num11;
			result.M21 = num8 * num11;
			result.M31 = num9 * num11;
			result.M41 = num10 * num11;
			result.M12 = (0f - (m3 * num - m4 * num2 + m5 * num3)) * num11;
			result.M22 = (m2 * num - m4 * num4 + m5 * num5) * num11;
			result.M32 = (0f - (m2 * num2 - m3 * num4 + m5 * num6)) * num11;
			result.M42 = (m2 * num3 - m3 * num5 + m4 * num6) * num11;
			float num12 = m8 * m17 - m9 * m16;
			float num13 = m7 * m17 - m9 * m15;
			float num14 = m7 * m16 - m8 * m15;
			float num15 = m6 * m17 - m9 * m14;
			float num16 = m6 * m16 - m8 * m14;
			float num17 = m6 * m15 - m7 * m14;
			result.M13 = (m3 * num12 - m4 * num13 + m5 * num14) * num11;
			result.M23 = (0f - (m2 * num12 - m4 * num15 + m5 * num16)) * num11;
			result.M33 = (m2 * num13 - m3 * num15 + m5 * num17) * num11;
			result.M43 = (0f - (m2 * num14 - m3 * num16 + m4 * num17)) * num11;
			float num18 = m8 * m13 - m9 * m12;
			float num19 = m7 * m13 - m9 * m11;
			float num20 = m7 * m12 - m8 * m11;
			float num21 = m6 * m13 - m9 * m10;
			float num22 = m6 * m12 - m8 * m10;
			float num23 = m6 * m11 - m7 * m10;
			result.M14 = (0f - (m3 * num18 - m4 * num19 + m5 * num20)) * num11;
			result.M24 = (m2 * num18 - m4 * num21 + m5 * num22) * num11;
			result.M34 = (0f - (m2 * num19 - m3 * num21 + m5 * num23)) * num11;
			result.M44 = (m2 * num20 - m3 * num22 + m4 * num23) * num11;
			return result;
		}

		// Token: 0x0600062E RID: 1582 RVA: 0x000225B8 File Offset: 0x000207B8
		public static Matrix Lerp(Matrix m1, Matrix m2, float f)
		{
			m1.M11 += (m2.M11 - m1.M11) * f;
			m1.M12 += (m2.M12 - m1.M12) * f;
			m1.M13 += (m2.M13 - m1.M13) * f;
			m1.M14 += (m2.M14 - m1.M14) * f;
			m1.M21 += (m2.M21 - m1.M21) * f;
			m1.M22 += (m2.M22 - m1.M22) * f;
			m1.M23 += (m2.M23 - m1.M23) * f;
			m1.M24 += (m2.M24 - m1.M24) * f;
			m1.M31 += (m2.M31 - m1.M31) * f;
			m1.M32 += (m2.M32 - m1.M32) * f;
			m1.M33 += (m2.M33 - m1.M33) * f;
			m1.M34 += (m2.M34 - m1.M34) * f;
			m1.M41 += (m2.M41 - m1.M41) * f;
			m1.M42 += (m2.M42 - m1.M42) * f;
			m1.M43 += (m2.M43 - m1.M43) * f;
			m1.M44 += (m2.M44 - m1.M44) * f;
			return m1;
		}

		// Token: 0x0600062F RID: 1583 RVA: 0x0002276C File Offset: 0x0002096C
		public static void MultiplyRestricted(ref Matrix m1, ref Matrix m2, out Matrix result)
		{
			result.M11 = m1.M11 * m2.M11 + m1.M12 * m2.M21 + m1.M13 * m2.M31 + m1.M14 * m2.M41;
			result.M12 = m1.M11 * m2.M12 + m1.M12 * m2.M22 + m1.M13 * m2.M32 + m1.M14 * m2.M42;
			result.M13 = m1.M11 * m2.M13 + m1.M12 * m2.M23 + m1.M13 * m2.M33 + m1.M14 * m2.M43;
			result.M14 = m1.M11 * m2.M14 + m1.M12 * m2.M24 + m1.M13 * m2.M34 + m1.M14 * m2.M44;
			result.M21 = m1.M21 * m2.M11 + m1.M22 * m2.M21 + m1.M23 * m2.M31 + m1.M24 * m2.M41;
			result.M22 = m1.M21 * m2.M12 + m1.M22 * m2.M22 + m1.M23 * m2.M32 + m1.M24 * m2.M42;
			result.M23 = m1.M21 * m2.M13 + m1.M22 * m2.M23 + m1.M23 * m2.M33 + m1.M24 * m2.M43;
			result.M24 = m1.M21 * m2.M14 + m1.M22 * m2.M24 + m1.M23 * m2.M34 + m1.M24 * m2.M44;
			result.M31 = m1.M31 * m2.M11 + m1.M32 * m2.M21 + m1.M33 * m2.M31 + m1.M34 * m2.M41;
			result.M32 = m1.M31 * m2.M12 + m1.M32 * m2.M22 + m1.M33 * m2.M32 + m1.M34 * m2.M42;
			result.M33 = m1.M31 * m2.M13 + m1.M32 * m2.M23 + m1.M33 * m2.M33 + m1.M34 * m2.M43;
			result.M34 = m1.M31 * m2.M14 + m1.M32 * m2.M24 + m1.M33 * m2.M34 + m1.M34 * m2.M44;
			result.M41 = m1.M41 * m2.M11 + m1.M42 * m2.M21 + m1.M43 * m2.M31 + m1.M44 * m2.M41;
			result.M42 = m1.M41 * m2.M12 + m1.M42 * m2.M22 + m1.M43 * m2.M32 + m1.M44 * m2.M42;
			result.M43 = m1.M41 * m2.M13 + m1.M42 * m2.M23 + m1.M43 * m2.M33 + m1.M44 * m2.M43;
			result.M44 = m1.M41 * m2.M14 + m1.M42 * m2.M24 + m1.M43 * m2.M34 + m1.M44 * m2.M44;
		}

		// Token: 0x06000630 RID: 1584 RVA: 0x00022B4C File Offset: 0x00020D4C
		public static bool operator ==(Matrix m1, Matrix m2)
		{
			return m1.Equals(m2);
		}

		// Token: 0x06000631 RID: 1585 RVA: 0x00022B68 File Offset: 0x00020D68
		public static bool operator !=(Matrix m1, Matrix m2)
		{
			return !m1.Equals(m2);
		}

		// Token: 0x06000632 RID: 1586 RVA: 0x00022B88 File Offset: 0x00020D88
		public static Matrix operator +(Matrix m)
		{
			return m;
		}

		// Token: 0x06000633 RID: 1587 RVA: 0x00022B9C File Offset: 0x00020D9C
		public static Matrix operator -(Matrix m)
		{
			return new Matrix(0f - m.M11, 0f - m.M12, 0f - m.M13, 0f - m.M14, 0f - m.M21, 0f - m.M22, 0f - m.M23, 0f - m.M24, 0f - m.M31, 0f - m.M32, 0f - m.M33, 0f - m.M34, 0f - m.M41, 0f - m.M42, 0f - m.M43, 0f - m.M44);
		}

		// Token: 0x06000634 RID: 1588 RVA: 0x00022C74 File Offset: 0x00020E74
		public static Matrix operator +(Matrix m1, Matrix m2)
		{
			return new Matrix(m1.M11 + m2.M11, m1.M12 + m2.M12, m1.M13 + m2.M13, m1.M14 + m2.M14, m1.M21 + m2.M21, m1.M22 + m2.M22, m1.M23 + m2.M23, m1.M24 + m2.M24, m1.M31 + m2.M31, m1.M32 + m2.M32, m1.M33 + m2.M33, m1.M34 + m2.M34, m1.M41 + m2.M41, m1.M42 + m2.M42, m1.M43 + m2.M43, m1.M44 + m2.M44);
		}

		// Token: 0x06000635 RID: 1589 RVA: 0x00022D5C File Offset: 0x00020F5C
		public static Matrix operator -(Matrix m1, Matrix m2)
		{
			return new Matrix(m1.M11 - m2.M11, m1.M12 - m2.M12, m1.M13 - m2.M13, m1.M14 - m2.M14, m1.M21 - m2.M21, m1.M22 - m2.M22, m1.M23 - m2.M23, m1.M24 - m2.M24, m1.M31 - m2.M31, m1.M32 - m2.M32, m1.M33 - m2.M33, m1.M34 - m2.M34, m1.M41 - m2.M41, m1.M42 - m2.M42, m1.M43 - m2.M43, m1.M44 - m2.M44);
		}

		// Token: 0x06000636 RID: 1590 RVA: 0x00022E44 File Offset: 0x00021044
		public static Matrix operator *(Matrix m1, Matrix m2)
		{
			Matrix result;
			Matrix.MultiplyRestricted(ref m1, ref m2, out result);
			return result;
		}

		// Token: 0x06000637 RID: 1591 RVA: 0x00022E64 File Offset: 0x00021064
		public static Matrix operator *(Matrix m, float s)
		{
			return new Matrix(m.M11 * s, m.M12 * s, m.M13 * s, m.M14 * s, m.M21 * s, m.M22 * s, m.M23 * s, m.M24 * s, m.M31 * s, m.M32 * s, m.M33 * s, m.M34 * s, m.M41 * s, m.M42 * s, m.M43 * s, m.M44 * s);
		}

		// Token: 0x06000638 RID: 1592 RVA: 0x00022EFC File Offset: 0x000210FC
		public static Matrix operator *(float s, Matrix m)
		{
			return new Matrix(m.M11 * s, m.M12 * s, m.M13 * s, m.M14 * s, m.M21 * s, m.M22 * s, m.M23 * s, m.M24 * s, m.M31 * s, m.M32 * s, m.M33 * s, m.M34 * s, m.M41 * s, m.M42 * s, m.M43 * s, m.M44 * s);
		}

		// Token: 0x06000639 RID: 1593 RVA: 0x00022F94 File Offset: 0x00021194
		public static Matrix operator /(Matrix m1, Matrix m2)
		{
			return new Matrix(m1.M11 / m2.M11, m1.M12 / m2.M12, m1.M13 / m2.M13, m1.M14 / m2.M14, m1.M21 / m2.M21, m1.M22 / m2.M22, m1.M23 / m2.M23, m1.M24 / m2.M24, m1.M31 / m2.M31, m1.M32 / m2.M32, m1.M33 / m2.M33, m1.M34 / m2.M34, m1.M41 / m2.M41, m1.M42 / m2.M42, m1.M43 / m2.M43, m1.M44 / m2.M44);
		}

		// Token: 0x0600063A RID: 1594 RVA: 0x0002307C File Offset: 0x0002127C
		public static Matrix operator /(Matrix m, float d)
		{
			float num = 1f / d;
			return new Matrix(m.M11 * num, m.M12 * num, m.M13 * num, m.M14 * num, m.M21 * num, m.M22 * num, m.M23 * num, m.M24 * num, m.M31 * num, m.M32 * num, m.M33 * num, m.M34 * num, m.M41 * num, m.M42 * num, m.M43 * num, m.M44 * num);
		}

		// Token: 0x0400033D RID: 829
		public float M11;

		// Token: 0x0400033E RID: 830
		public float M21;

		// Token: 0x0400033F RID: 831
		public float M31;

		// Token: 0x04000340 RID: 832
		public float M41;

		// Token: 0x04000341 RID: 833
		public float M12;

		// Token: 0x04000342 RID: 834
		public float M22;

		// Token: 0x04000343 RID: 835
		public float M32;

		// Token: 0x04000344 RID: 836
		public float M42;

		// Token: 0x04000345 RID: 837
		public float M13;

		// Token: 0x04000346 RID: 838
		public float M23;

		// Token: 0x04000347 RID: 839
		public float M33;

		// Token: 0x04000348 RID: 840
		public float M43;

		// Token: 0x04000349 RID: 841
		public float M14;

		// Token: 0x0400034A RID: 842
		public float M24;

		// Token: 0x0400034B RID: 843
		public float M34;

		// Token: 0x0400034C RID: 844
		public float M44;

		// Token: 0x0400034D RID: 845
		public static readonly Matrix Zero = default(Matrix);

		// Token: 0x0400034E RID: 846
		public static readonly Matrix Identity = new Matrix(1f, 0f, 0f, 0f, 0f, 1f, 0f, 0f, 0f, 0f, 1f, 0f, 0f, 0f, 0f, 1f);
	}
}
