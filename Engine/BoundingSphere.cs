using System;

namespace Engine
{
	// Token: 0x02000085 RID: 133
	public struct BoundingSphere : IEquatable<BoundingSphere>
	{
		// Token: 0x060004FE RID: 1278 RVA: 0x0001D0E9 File Offset: 0x0001B2E9
		public BoundingSphere(Vector3 center, float radius)
		{
			this.Center = center;
			this.Radius = radius;
		}

		// Token: 0x060004FF RID: 1279 RVA: 0x0001D0FC File Offset: 0x0001B2FC
		public override bool Equals(object obj)
		{
			bool flag = !(obj is BoundingSphere);
			return !flag && this.Equals((BoundingSphere)obj);
		}

		// Token: 0x06000500 RID: 1280 RVA: 0x0001D130 File Offset: 0x0001B330
		public override int GetHashCode()
		{
			return this.Center.GetHashCode() + this.Radius.GetHashCode();
		}

		// Token: 0x06000501 RID: 1281 RVA: 0x0001D160 File Offset: 0x0001B360
		public bool Equals(BoundingSphere other)
		{
			bool flag = this.Center == other.Center;
			return flag && this.Radius == other.Radius;
		}

		// Token: 0x06000502 RID: 1282 RVA: 0x0001D19C File Offset: 0x0001B39C
		public override string ToString()
		{
			return string.Format("{0},{1}", this.Center, this.Radius);
		}

		// Token: 0x06000503 RID: 1283 RVA: 0x0001D1D0 File Offset: 0x0001B3D0
		public static bool operator ==(BoundingSphere s1, BoundingSphere s2)
		{
			return s1.Equals(s2);
		}

		// Token: 0x06000504 RID: 1284 RVA: 0x0001D1EC File Offset: 0x0001B3EC
		public static bool operator !=(BoundingSphere s1, BoundingSphere s2)
		{
			return !s1.Equals(s2);
		}

		// Token: 0x040002F8 RID: 760
		public Vector3 Center;

		// Token: 0x040002F9 RID: 761
		public float Radius;
	}
}
