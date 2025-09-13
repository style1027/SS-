using System;

namespace Engine
{
	// Token: 0x02000083 RID: 131
	public class BoundingFrustum : IEquatable<BoundingFrustum>
	{
		// Token: 0x170000C6 RID: 198
		// (get) Token: 0x060004D5 RID: 1237 RVA: 0x0001C035 File Offset: 0x0001A235
		public Plane Near
		{
			get
			{
				return this.m_planes[0];
			}
		}

		// Token: 0x170000C7 RID: 199
		// (get) Token: 0x060004D6 RID: 1238 RVA: 0x0001C043 File Offset: 0x0001A243
		public Plane Far
		{
			get
			{
				return this.m_planes[1];
			}
		}

		// Token: 0x170000C8 RID: 200
		// (get) Token: 0x060004D7 RID: 1239 RVA: 0x0001C051 File Offset: 0x0001A251
		public Plane Left
		{
			get
			{
				return this.m_planes[2];
			}
		}

		// Token: 0x170000C9 RID: 201
		// (get) Token: 0x060004D8 RID: 1240 RVA: 0x0001C05F File Offset: 0x0001A25F
		public Plane Right
		{
			get
			{
				return this.m_planes[3];
			}
		}

		// Token: 0x170000CA RID: 202
		// (get) Token: 0x060004D9 RID: 1241 RVA: 0x0001C06D File Offset: 0x0001A26D
		public Plane Top
		{
			get
			{
				return this.m_planes[4];
			}
		}

		// Token: 0x170000CB RID: 203
		// (get) Token: 0x060004DA RID: 1242 RVA: 0x0001C07B File Offset: 0x0001A27B
		public Plane Bottom
		{
			get
			{
				return this.m_planes[5];
			}
		}

		// Token: 0x170000CC RID: 204
		// (get) Token: 0x060004DB RID: 1243 RVA: 0x0001C08C File Offset: 0x0001A28C
		// (set) Token: 0x060004DC RID: 1244 RVA: 0x0001C0A4 File Offset: 0x0001A2A4
		public Matrix Matrix
		{
			get
			{
				return this.m_viewProjection;
			}
			set
			{
				this.m_viewProjection = value;
				this.m_planes[0].Normal.X = 0f - value.M13;
				this.m_planes[0].Normal.Y = 0f - value.M23;
				this.m_planes[0].Normal.Z = 0f - value.M33;
				this.m_planes[0].D = 0f - value.M43;
				this.m_planes[1].Normal.X = 0f - value.M14 + value.M13;
				this.m_planes[1].Normal.Y = 0f - value.M24 + value.M23;
				this.m_planes[1].Normal.Z = 0f - value.M34 + value.M33;
				this.m_planes[1].D = 0f - value.M44 + value.M43;
				this.m_planes[2].Normal.X = 0f - value.M14 - value.M11;
				this.m_planes[2].Normal.Y = 0f - value.M24 - value.M21;
				this.m_planes[2].Normal.Z = 0f - value.M34 - value.M31;
				this.m_planes[2].D = 0f - value.M44 - value.M41;
				this.m_planes[3].Normal.X = 0f - value.M14 + value.M11;
				this.m_planes[3].Normal.Y = 0f - value.M24 + value.M21;
				this.m_planes[3].Normal.Z = 0f - value.M34 + value.M31;
				this.m_planes[3].D = 0f - value.M44 + value.M41;
				this.m_planes[4].Normal.X = 0f - value.M14 + value.M12;
				this.m_planes[4].Normal.Y = 0f - value.M24 + value.M22;
				this.m_planes[4].Normal.Z = 0f - value.M34 + value.M32;
				this.m_planes[4].D = 0f - value.M44 + value.M42;
				this.m_planes[5].Normal.X = 0f - value.M14 - value.M12;
				this.m_planes[5].Normal.Y = 0f - value.M24 - value.M22;
				this.m_planes[5].Normal.Z = 0f - value.M34 - value.M32;
				this.m_planes[5].D = 0f - value.M44 - value.M42;
				for (int i = 0; i < 6; i++)
				{
					float num = this.m_planes[i].Normal.Length();
					Plane[] planes = this.m_planes;
					int num2 = i;
					planes[num2].Normal = planes[num2].Normal / num;
					Plane[] planes2 = this.m_planes;
					int num3 = i;
					planes2[num3].D = planes2[num3].D / num;
				}
			}
		}

		// Token: 0x060004DD RID: 1245 RVA: 0x0001C4B8 File Offset: 0x0001A6B8
		public BoundingFrustum(Matrix viewProjection)
		{
			this.Matrix = viewProjection;
		}

		// Token: 0x060004DE RID: 1246 RVA: 0x0001C4D8 File Offset: 0x0001A6D8
		public override bool Equals(object obj)
		{
			BoundingFrustum boundingFrustum = obj as BoundingFrustum;
			bool flag = !(boundingFrustum != null);
			return !flag && this.m_viewProjection == boundingFrustum.m_viewProjection;
		}

		// Token: 0x060004DF RID: 1247 RVA: 0x0001C518 File Offset: 0x0001A718
		public override int GetHashCode()
		{
			return this.m_viewProjection.GetHashCode();
		}

		// Token: 0x060004E0 RID: 1248 RVA: 0x0001C53C File Offset: 0x0001A73C
		public bool Equals(BoundingFrustum other)
		{
			bool flag = !(other != null);
			return !flag && this.m_viewProjection == other.m_viewProjection;
		}

		// Token: 0x060004E1 RID: 1249 RVA: 0x0001C574 File Offset: 0x0001A774
		public override string ToString()
		{
			return this.m_viewProjection.ToString();
		}

		// Token: 0x060004E2 RID: 1250 RVA: 0x0001C598 File Offset: 0x0001A798
		public Vector3[] FindCorners()
		{
			Vector3[] array = new Vector3[8];
			Ray3 ray = BoundingFrustum.ComputeIntersectionLine(this.m_planes[0], this.m_planes[2]);
			array[0] = BoundingFrustum.ComputeIntersection(this.m_planes[4], ray);
			array[3] = BoundingFrustum.ComputeIntersection(this.m_planes[5], ray);
			ray = BoundingFrustum.ComputeIntersectionLine(this.m_planes[3], this.m_planes[0]);
			array[1] = BoundingFrustum.ComputeIntersection(this.m_planes[4], ray);
			array[2] = BoundingFrustum.ComputeIntersection(this.m_planes[5], ray);
			ray = BoundingFrustum.ComputeIntersectionLine(this.m_planes[2], this.m_planes[1]);
			array[4] = BoundingFrustum.ComputeIntersection(this.m_planes[4], ray);
			array[7] = BoundingFrustum.ComputeIntersection(this.m_planes[5], ray);
			ray = BoundingFrustum.ComputeIntersectionLine(this.m_planes[1], this.m_planes[3]);
			array[5] = BoundingFrustum.ComputeIntersection(this.m_planes[4], ray);
			array[6] = BoundingFrustum.ComputeIntersection(this.m_planes[5], ray);
			return array;
		}

		// Token: 0x060004E3 RID: 1251 RVA: 0x0001C6F4 File Offset: 0x0001A8F4
		public bool Intersection(Vector3 point)
		{
			for (int i = 0; i < this.m_planes.Length; i++)
			{
				float x = this.m_planes[i].Normal.X;
				float y = this.m_planes[i].Normal.Y;
				float z = this.m_planes[i].Normal.Z;
				float d = this.m_planes[i].D;
				bool flag = x * point.X + y * point.Y + z * point.Z + d > 0f;
				if (flag)
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x060004E4 RID: 1252 RVA: 0x0001C7B4 File Offset: 0x0001A9B4
		public bool Intersection(BoundingSphere sphere)
		{
			for (int i = 0; i < this.m_planes.Length; i++)
			{
				float x = this.m_planes[i].Normal.X;
				float y = this.m_planes[i].Normal.Y;
				float z = this.m_planes[i].Normal.Z;
				float d = this.m_planes[i].D;
				bool flag = x * sphere.Center.X + y * sphere.Center.Y + z * sphere.Center.Z + d > sphere.Radius;
				if (flag)
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x060004E5 RID: 1253 RVA: 0x0001C884 File Offset: 0x0001AA84
		public bool Intersection(BoundingBox box)
		{
			for (int i = 0; i < this.m_planes.Length; i++)
			{
				float x = this.m_planes[i].Normal.X;
				float y = this.m_planes[i].Normal.Y;
				float z = this.m_planes[i].Normal.Z;
				float d = this.m_planes[i].D;
				float num = (x > 0f) ? box.Min.X : box.Max.X;
				float num2 = (y > 0f) ? box.Min.Y : box.Max.Y;
				float num3 = (z > 0f) ? box.Min.Z : box.Max.Z;
				bool flag = x * num + y * num2 + z * num3 + d > 0f;
				if (flag)
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x060004E6 RID: 1254 RVA: 0x0001C9A4 File Offset: 0x0001ABA4
		public static bool operator ==(BoundingFrustum f1, BoundingFrustum f2)
		{
			return object.Equals(f1, f2);
		}

		// Token: 0x060004E7 RID: 1255 RVA: 0x0001C9C0 File Offset: 0x0001ABC0
		public static bool operator !=(BoundingFrustum f1, BoundingFrustum f2)
		{
			return !object.Equals(f1, f2);
		}

		// Token: 0x060004E8 RID: 1256 RVA: 0x0001C9DC File Offset: 0x0001ABDC
		private static Vector3 ComputeIntersection(Plane plane, Ray3 ray)
		{
			float s = (0f - plane.D - Vector3.Dot(plane.Normal, ray.Position)) / Vector3.Dot(plane.Normal, ray.Direction);
			return ray.Position + ray.Direction * s;
		}

		// Token: 0x060004E9 RID: 1257 RVA: 0x0001CA38 File Offset: 0x0001AC38
		private static Ray3 ComputeIntersectionLine(Plane p1, Plane p2)
		{
			Ray3 result = default(Ray3);
			result.Direction = Vector3.Cross(p1.Normal, p2.Normal);
			float d = result.Direction.LengthSquared();
			result.Position = Vector3.Cross((0f - p1.D) * p2.Normal + p2.D * p1.Normal, result.Direction) / d;
			return result;
		}

		// Token: 0x040002F4 RID: 756
		private Matrix m_viewProjection;

		// Token: 0x040002F5 RID: 757
		private Plane[] m_planes = new Plane[6];
	}
}
