using System;

namespace Engine
{
	// Token: 0x02000082 RID: 130
	public struct BoundingCircle : IEquatable<BoundingCircle>
	{
		// Token: 0x060004CC RID: 1228 RVA: 0x0001BECD File Offset: 0x0001A0CD
		public BoundingCircle(float x, float y, float radius)
		{
			this.Center = new Vector2(x, y);
			this.Radius = radius;
		}

		// Token: 0x060004CD RID: 1229 RVA: 0x0001BEE4 File Offset: 0x0001A0E4
		public BoundingCircle(Vector2 center, float radius)
		{
			this.Center = center;
			this.Radius = radius;
		}

		// Token: 0x060004CE RID: 1230 RVA: 0x0001BEF8 File Offset: 0x0001A0F8
		public override bool Equals(object obj)
		{
			bool flag = !(obj is BoundingCircle);
			return !flag && this.Equals((BoundingCircle)obj);
		}

		// Token: 0x060004CF RID: 1231 RVA: 0x0001BF2C File Offset: 0x0001A12C
		public override int GetHashCode()
		{
			return this.Center.GetHashCode() + this.Radius.GetHashCode();
		}

		// Token: 0x060004D0 RID: 1232 RVA: 0x0001BF5C File Offset: 0x0001A15C
		public bool Equals(BoundingCircle other)
		{
			bool flag = this.Center == other.Center;
			return flag && this.Radius == other.Radius;
		}

		// Token: 0x060004D1 RID: 1233 RVA: 0x0001BF98 File Offset: 0x0001A198
		public override string ToString()
		{
			return string.Format("{0},{1}", this.Center, this.Radius);
		}

		// Token: 0x060004D2 RID: 1234 RVA: 0x0001BFCC File Offset: 0x0001A1CC
		public bool Contains(Vector2 p)
		{
			return Vector2.DistanceSquared(this.Center, p) <= this.Radius * this.Radius;
		}

		// Token: 0x060004D3 RID: 1235 RVA: 0x0001BFFC File Offset: 0x0001A1FC
		public static bool operator ==(BoundingCircle c1, BoundingCircle c2)
		{
			return c1.Equals(c2);
		}

		// Token: 0x060004D4 RID: 1236 RVA: 0x0001C018 File Offset: 0x0001A218
		public static bool operator !=(BoundingCircle c1, BoundingCircle c2)
		{
			return !c1.Equals(c2);
		}

		// Token: 0x040002F2 RID: 754
		public Vector2 Center;

		// Token: 0x040002F3 RID: 755
		public float Radius;
	}
}
