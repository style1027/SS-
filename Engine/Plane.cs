using System;

namespace Engine
{
	// Token: 0x02000094 RID: 148
	public struct Plane : IEquatable<Plane>
	{
		// Token: 0x0600063C RID: 1596 RVA: 0x0002318E File Offset: 0x0002138E
		public Plane(Vector4 v)
		{
			this = new Plane(new Vector3(v.X, v.Y, v.Z), v.W);
		}

		// Token: 0x0600063D RID: 1597 RVA: 0x000231B9 File Offset: 0x000213B9
		public Plane(Vector3 normal, float d)
		{
			this.Normal = normal;
			this.D = d;
		}

		// Token: 0x0600063E RID: 1598 RVA: 0x000231CA File Offset: 0x000213CA
		public Plane(Vector3 a, Vector3 b, Vector3 c)
		{
			this.Normal = Vector3.Normalize(Vector3.Cross(b - a, c - a));
			this.D = 0f - Vector3.Dot(this.Normal, a);
		}

		// Token: 0x0600063F RID: 1599 RVA: 0x00023203 File Offset: 0x00021403
		public Plane(float x, float y, float z, float d)
		{
			this = new Plane(new Vector3(x, y, z), d);
		}

		// Token: 0x06000640 RID: 1600 RVA: 0x0002321C File Offset: 0x0002141C
		public override bool Equals(object obj)
		{
			bool flag = !(obj is Plane);
			return !flag && this.Equals((Plane)obj);
		}

		// Token: 0x06000641 RID: 1601 RVA: 0x00023250 File Offset: 0x00021450
		public bool Equals(Plane other)
		{
			bool flag = this.Normal == other.Normal;
			return flag && this.D == other.D;
		}

		// Token: 0x06000642 RID: 1602 RVA: 0x0002328C File Offset: 0x0002148C
		public override int GetHashCode()
		{
			return this.Normal.GetHashCode() + this.D.GetHashCode();
		}

		// Token: 0x06000643 RID: 1603 RVA: 0x000232BC File Offset: 0x000214BC
		public override string ToString()
		{
			return string.Format("{0},{1},{2},{3}", new object[]
			{
				this.Normal.X,
				this.Normal.Y,
				this.Normal.Z,
				this.D
			});
		}

		// Token: 0x06000644 RID: 1604 RVA: 0x00023328 File Offset: 0x00021528
		public static Plane Normalize(Plane p)
		{
			float num = p.Normal.Length();
			bool flag = num > 0f;
			Plane result;
			if (flag)
			{
				float num2 = 1f / num;
				result = new Plane(p.Normal * num2, p.D * num2);
			}
			else
			{
				result = new Plane(Vector3.UnitX, 0f);
			}
			return result;
		}

		// Token: 0x06000645 RID: 1605 RVA: 0x00023388 File Offset: 0x00021588
		public static bool operator ==(Plane p1, Plane p2)
		{
			return p1.Equals(p2);
		}

		// Token: 0x06000646 RID: 1606 RVA: 0x000233A4 File Offset: 0x000215A4
		public static bool operator !=(Plane p1, Plane p2)
		{
			return !p1.Equals(p2);
		}

		// Token: 0x04000354 RID: 852
		public Vector3 Normal;

		// Token: 0x04000355 RID: 853
		public float D;
	}
}
