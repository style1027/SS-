using System;
using System.Runtime.CompilerServices;

namespace Engine
{
	// Token: 0x02000095 RID: 149
	public struct Point2 : IEquatable<Point2>
	{
		// Token: 0x06000647 RID: 1607 RVA: 0x000233C1 File Offset: 0x000215C1
		public Point2(int v)
		{
			this.X = v;
			this.Y = v;
		}

		// Token: 0x06000648 RID: 1608 RVA: 0x000233D2 File Offset: 0x000215D2
		public Point2(int x, int y)
		{
			this.X = x;
			this.Y = y;
		}

		// Token: 0x06000649 RID: 1609 RVA: 0x000233E4 File Offset: 0x000215E4
		public static implicit operator Point2([TupleElementNames(new string[]
		{
			"X",
			"Y"
		})] ValueTuple<int, int> v)
		{
			return new Point2(v.Item1, v.Item2);
		}

		// Token: 0x0600064A RID: 1610 RVA: 0x00023408 File Offset: 0x00021608
		public override int GetHashCode()
		{
			return this.X + this.Y;
		}

		// Token: 0x0600064B RID: 1611 RVA: 0x00023428 File Offset: 0x00021628
		public override bool Equals(object obj)
		{
			bool flag = !(obj is Point2);
			return !flag && this.Equals((Point2)obj);
		}

		// Token: 0x0600064C RID: 1612 RVA: 0x0002345C File Offset: 0x0002165C
		public bool Equals(Point2 other)
		{
			bool flag = other.X == this.X;
			return flag && other.Y == this.Y;
		}

		// Token: 0x0600064D RID: 1613 RVA: 0x00023494 File Offset: 0x00021694
		public override string ToString()
		{
			return string.Format("{0},{1}", this.X, this.Y);
		}

		// Token: 0x0600064E RID: 1614 RVA: 0x000234C8 File Offset: 0x000216C8
		public static Point2 Min(Point2 p, int v)
		{
			return new Point2(MathUtils.Min(p.X, v), MathUtils.Min(p.Y, v));
		}

		// Token: 0x0600064F RID: 1615 RVA: 0x000234F8 File Offset: 0x000216F8
		public static Point2 Min(Point2 p1, Point2 p2)
		{
			return new Point2(MathUtils.Min(p1.X, p2.X), MathUtils.Min(p1.Y, p2.Y));
		}

		// Token: 0x06000650 RID: 1616 RVA: 0x00023534 File Offset: 0x00021734
		public static Point2 Max(Point2 p, int v)
		{
			return new Point2(MathUtils.Max(p.X, v), MathUtils.Max(p.Y, v));
		}

		// Token: 0x06000651 RID: 1617 RVA: 0x00023564 File Offset: 0x00021764
		public static Point2 Max(Point2 p1, Point2 p2)
		{
			return new Point2(MathUtils.Max(p1.X, p2.X), MathUtils.Max(p1.Y, p2.Y));
		}

		// Token: 0x06000652 RID: 1618 RVA: 0x000235A0 File Offset: 0x000217A0
		public static bool operator ==(Point2 p1, Point2 p2)
		{
			return p1.Equals(p2);
		}

		// Token: 0x06000653 RID: 1619 RVA: 0x000235BC File Offset: 0x000217BC
		public static bool operator !=(Point2 p1, Point2 p2)
		{
			return !p1.Equals(p2);
		}

		// Token: 0x06000654 RID: 1620 RVA: 0x000235DC File Offset: 0x000217DC
		public static Point2 operator +(Point2 p)
		{
			return p;
		}

		// Token: 0x06000655 RID: 1621 RVA: 0x000235F0 File Offset: 0x000217F0
		public static Point2 operator -(Point2 p)
		{
			return new Point2(-p.X, -p.Y);
		}

		// Token: 0x06000656 RID: 1622 RVA: 0x00023618 File Offset: 0x00021818
		public static Point2 operator +(Point2 p1, Point2 p2)
		{
			return new Point2(p1.X + p2.X, p1.Y + p2.Y);
		}

		// Token: 0x06000657 RID: 1623 RVA: 0x0002364C File Offset: 0x0002184C
		public static Point2 operator -(Point2 p1, Point2 p2)
		{
			return new Point2(p1.X - p2.X, p1.Y - p2.Y);
		}

		// Token: 0x06000658 RID: 1624 RVA: 0x00023680 File Offset: 0x00021880
		public static Point2 operator *(int n, Point2 p)
		{
			return new Point2(p.X * n, p.Y * n);
		}

		// Token: 0x06000659 RID: 1625 RVA: 0x000236A8 File Offset: 0x000218A8
		public static Point2 operator *(Point2 p, int n)
		{
			return new Point2(p.X * n, p.Y * n);
		}

		// Token: 0x0600065A RID: 1626 RVA: 0x000236D0 File Offset: 0x000218D0
		public static Point2 operator *(Point2 p1, Point2 p2)
		{
			return new Point2(p1.X * p2.X, p1.Y * p2.Y);
		}

		// Token: 0x0600065B RID: 1627 RVA: 0x00023704 File Offset: 0x00021904
		public static Point2 operator /(Point2 p, int n)
		{
			return new Point2(p.X / n, p.Y / n);
		}

		// Token: 0x0600065C RID: 1628 RVA: 0x0002372C File Offset: 0x0002192C
		public static Point2 operator /(Point2 p1, Point2 p2)
		{
			return new Point2(p1.X / p2.X, p1.Y / p2.Y);
		}

		// Token: 0x04000356 RID: 854
		public int X;

		// Token: 0x04000357 RID: 855
		public int Y;

		// Token: 0x04000358 RID: 856
		public static readonly Point2 Zero = default(Point2);

		// Token: 0x04000359 RID: 857
		public static readonly Point2 One = new Point2(1, 1);

		// Token: 0x0400035A RID: 858
		public static readonly Point2 UnitX = new Point2(1, 0);

		// Token: 0x0400035B RID: 859
		public static readonly Point2 UnitY = new Point2(0, 1);
	}
}
