using System;
using System.Runtime.CompilerServices;

namespace Engine
{
	// Token: 0x02000096 RID: 150
	public struct Point3 : IEquatable<Point3>
	{
		// Token: 0x0600065E RID: 1630 RVA: 0x0002378E File Offset: 0x0002198E
		public Point3(int v)
		{
			this.X = v;
			this.Y = v;
			this.Z = v;
		}

		// Token: 0x0600065F RID: 1631 RVA: 0x000237A6 File Offset: 0x000219A6
		public Point3(int x, int y, int z)
		{
			this.X = x;
			this.Y = y;
			this.Z = z;
		}

		// Token: 0x06000660 RID: 1632 RVA: 0x000237BE File Offset: 0x000219BE
		public Point3(Vector3 v)
		{
			this.X = (int)v.X;
			this.Y = (int)v.Y;
			this.Z = (int)v.Z;
		}

		// Token: 0x06000661 RID: 1633 RVA: 0x000237E8 File Offset: 0x000219E8
		public static implicit operator Point3([TupleElementNames(new string[]
		{
			"X",
			"Y",
			"Z"
		})] ValueTuple<int, int, int> v)
		{
			return new Point3(v.Item1, v.Item2, v.Item3);
		}

		// Token: 0x06000662 RID: 1634 RVA: 0x00023814 File Offset: 0x00021A14
		public override int GetHashCode()
		{
			return this.X + this.Y + this.Z;
		}

		// Token: 0x06000663 RID: 1635 RVA: 0x0002383C File Offset: 0x00021A3C
		public override bool Equals(object obj)
		{
			bool flag = !(obj is Point3);
			return !flag && this.Equals((Point3)obj);
		}

		// Token: 0x06000664 RID: 1636 RVA: 0x00023870 File Offset: 0x00021A70
		public bool Equals(Point3 other)
		{
			bool flag = other.X == this.X && other.Y == this.Y;
			return flag && other.Z == this.Z;
		}

		// Token: 0x06000665 RID: 1637 RVA: 0x000238B8 File Offset: 0x00021AB8
		public override string ToString()
		{
			return string.Format("{0},{1},{2}", this.X, this.Y, this.Z);
		}

		// Token: 0x06000666 RID: 1638 RVA: 0x000238F8 File Offset: 0x00021AF8
		public static Point3 Min(Point3 p, int v)
		{
			return new Point3(MathUtils.Min(p.X, v), MathUtils.Min(p.Y, v), MathUtils.Min(p.Z, v));
		}

		// Token: 0x06000667 RID: 1639 RVA: 0x00023934 File Offset: 0x00021B34
		public static Point3 Min(Point3 p1, Point3 p2)
		{
			return new Point3(MathUtils.Min(p1.X, p2.X), MathUtils.Min(p1.Y, p2.Y), MathUtils.Min(p1.Z, p2.Z));
		}

		// Token: 0x06000668 RID: 1640 RVA: 0x00023980 File Offset: 0x00021B80
		public static Point3 Max(Point3 p, int v)
		{
			return new Point3(MathUtils.Max(p.X, v), MathUtils.Max(p.Y, v), MathUtils.Max(p.Z, v));
		}

		// Token: 0x06000669 RID: 1641 RVA: 0x000239BC File Offset: 0x00021BBC
		public static Point3 Max(Point3 p1, Point3 p2)
		{
			return new Point3(MathUtils.Max(p1.X, p2.X), MathUtils.Max(p1.Y, p2.Y), MathUtils.Max(p1.Z, p2.Z));
		}

		// Token: 0x0600066A RID: 1642 RVA: 0x00023A08 File Offset: 0x00021C08
		public static bool operator ==(Point3 p1, Point3 p2)
		{
			return p1.Equals(p2);
		}

		// Token: 0x0600066B RID: 1643 RVA: 0x00023A24 File Offset: 0x00021C24
		public static bool operator !=(Point3 p1, Point3 p2)
		{
			return !p1.Equals(p2);
		}

		// Token: 0x0600066C RID: 1644 RVA: 0x00023A44 File Offset: 0x00021C44
		public static Point3 operator +(Point3 p)
		{
			return p;
		}

		// Token: 0x0600066D RID: 1645 RVA: 0x00023A58 File Offset: 0x00021C58
		public static Point3 operator -(Point3 p)
		{
			return new Point3(-p.X, -p.Y, -p.Z);
		}

		// Token: 0x0600066E RID: 1646 RVA: 0x00023A84 File Offset: 0x00021C84
		public static Point3 operator +(Point3 p1, Point3 p2)
		{
			return new Point3(p1.X + p2.X, p1.Y + p2.Y, p1.Z + p2.Z);
		}

		// Token: 0x0600066F RID: 1647 RVA: 0x00023AC4 File Offset: 0x00021CC4
		public static Point3 operator -(Point3 p1, Point3 p2)
		{
			return new Point3(p1.X - p2.X, p1.Y - p2.Y, p1.Z - p2.Z);
		}

		// Token: 0x06000670 RID: 1648 RVA: 0x00023B04 File Offset: 0x00021D04
		public static Point3 operator *(int n, Point3 p)
		{
			return new Point3(p.X * n, p.Y * n, p.Z * n);
		}

		// Token: 0x06000671 RID: 1649 RVA: 0x00023B34 File Offset: 0x00021D34
		public static Point3 operator *(Point3 p, int n)
		{
			return new Point3(p.X * n, p.Y * n, p.Z * n);
		}

		// Token: 0x06000672 RID: 1650 RVA: 0x00023B64 File Offset: 0x00021D64
		public static Point3 operator *(Point3 p1, Point3 p2)
		{
			return new Point3(p1.X * p2.X, p1.Y * p2.Y, p1.Z * p2.Z);
		}

		// Token: 0x06000673 RID: 1651 RVA: 0x00023BA4 File Offset: 0x00021DA4
		public static Point3 operator /(Point3 p, int n)
		{
			return new Point3(p.X / n, p.Y / n, p.Z / n);
		}

		// Token: 0x06000674 RID: 1652 RVA: 0x00023BD4 File Offset: 0x00021DD4
		public static Point3 operator /(Point3 p1, Point3 p2)
		{
			return new Point3(p1.X / p2.X, p1.Y / p2.Y, p1.Z / p2.Z);
		}

		// Token: 0x0400035C RID: 860
		public int X;

		// Token: 0x0400035D RID: 861
		public int Y;

		// Token: 0x0400035E RID: 862
		public int Z;

		// Token: 0x0400035F RID: 863
		public static readonly Point3 Zero = default(Point3);

		// Token: 0x04000360 RID: 864
		public static readonly Point3 One = new Point3(1, 1, 1);

		// Token: 0x04000361 RID: 865
		public static readonly Point3 UnitX = new Point3(1, 0, 0);

		// Token: 0x04000362 RID: 866
		public static readonly Point3 UnitY = new Point3(0, 1, 0);

		// Token: 0x04000363 RID: 867
		public static readonly Point3 UnitZ = new Point3(0, 0, 1);
	}
}
