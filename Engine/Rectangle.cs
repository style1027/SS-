using System;
using System.Runtime.CompilerServices;

namespace Engine
{
	// Token: 0x0200009C RID: 156
	public struct Rectangle : IEquatable<Rectangle>
	{
		// Token: 0x170000EC RID: 236
		// (get) Token: 0x060006D9 RID: 1753 RVA: 0x000261A8 File Offset: 0x000243A8
		// (set) Token: 0x060006DA RID: 1754 RVA: 0x000261CB File Offset: 0x000243CB
		public Point2 Location
		{
			get
			{
				return new Point2(this.Left, this.Top);
			}
			set
			{
				this.Left = value.X;
				this.Top = value.Y;
			}
		}

		// Token: 0x170000ED RID: 237
		// (get) Token: 0x060006DB RID: 1755 RVA: 0x000261E8 File Offset: 0x000243E8
		// (set) Token: 0x060006DC RID: 1756 RVA: 0x0002620B File Offset: 0x0002440B
		public Point2 Size
		{
			get
			{
				return new Point2(this.Width, this.Height);
			}
			set
			{
				this.Width = value.X;
				this.Height = value.Y;
			}
		}

		// Token: 0x170000EE RID: 238
		// (get) Token: 0x060006DD RID: 1757 RVA: 0x00026226 File Offset: 0x00024426
		public int Right
		{
			get
			{
				return this.Left + this.Width;
			}
		}

		// Token: 0x170000EF RID: 239
		// (get) Token: 0x060006DE RID: 1758 RVA: 0x00026235 File Offset: 0x00024435
		public int Bottom
		{
			get
			{
				return this.Top + this.Height;
			}
		}

		// Token: 0x060006DF RID: 1759 RVA: 0x00026244 File Offset: 0x00024444
		public Rectangle(int left, int top, int width, int height)
		{
			this.Left = left;
			this.Top = top;
			this.Width = width;
			this.Height = height;
		}

		// Token: 0x060006E0 RID: 1760 RVA: 0x00026264 File Offset: 0x00024464
		public static implicit operator Rectangle([TupleElementNames(new string[]
		{
			"Left",
			"Top",
			"Width",
			"Height"
		})] ValueTuple<int, int, int, int> v)
		{
			return new Rectangle(v.Item1, v.Item2, v.Item3, v.Item4);
		}

		// Token: 0x060006E1 RID: 1761 RVA: 0x00026294 File Offset: 0x00024494
		public bool Equals(Rectangle other)
		{
			bool flag = this.Left == other.Left && this.Top == other.Top && this.Width == other.Width;
			return flag && this.Height == other.Height;
		}

		// Token: 0x060006E2 RID: 1762 RVA: 0x000262EC File Offset: 0x000244EC
		public override bool Equals(object obj)
		{
			bool flag = !(obj is Rectangle);
			return !flag && this.Equals((Rectangle)obj);
		}

		// Token: 0x060006E3 RID: 1763 RVA: 0x00026320 File Offset: 0x00024520
		public override int GetHashCode()
		{
			return this.Left + this.Top + this.Width + this.Height;
		}

		// Token: 0x060006E4 RID: 1764 RVA: 0x00026350 File Offset: 0x00024550
		public override string ToString()
		{
			return string.Format("{0},{1},{2},{3}", new object[]
			{
				this.Left,
				this.Top,
				this.Width,
				this.Height
			});
		}

		// Token: 0x060006E5 RID: 1765 RVA: 0x000263AC File Offset: 0x000245AC
		public bool Contains(Point2 p)
		{
			bool flag = p.X >= this.Left && p.X < this.Left + this.Width && p.Y >= this.Top;
			return flag && p.Y < this.Top + this.Height;
		}

		// Token: 0x060006E6 RID: 1766 RVA: 0x00026414 File Offset: 0x00024614
		public bool Intersection(Rectangle r)
		{
			int num = MathUtils.Max(this.Left, r.Left);
			int num2 = MathUtils.Max(this.Top, r.Top);
			int num3 = MathUtils.Min(this.Left + this.Width, r.Left + r.Width);
			int num4 = MathUtils.Min(this.Top + this.Height, r.Top + r.Height);
			bool flag = num3 > num;
			return flag && num4 > num2;
		}

		// Token: 0x060006E7 RID: 1767 RVA: 0x000264A0 File Offset: 0x000246A0
		public static Rectangle Intersection(Rectangle r1, Rectangle r2)
		{
			int num = MathUtils.Max(r1.Left, r2.Left);
			int num2 = MathUtils.Max(r1.Top, r2.Top);
			int num3 = MathUtils.Min(r1.Left + r1.Width, r2.Left + r2.Width);
			int num4 = MathUtils.Min(r1.Top + r1.Height, r2.Top + r2.Height);
			bool flag = num3 <= num || num4 <= num2;
			Rectangle result;
			if (flag)
			{
				result = Rectangle.Empty;
			}
			else
			{
				result = new Rectangle(num, num2, num3 - num, num4 - num2);
			}
			return result;
		}

		// Token: 0x060006E8 RID: 1768 RVA: 0x00026544 File Offset: 0x00024744
		public static Rectangle Union(Rectangle r1, Rectangle r2)
		{
			int num = MathUtils.Min(r1.Left, r2.Left);
			int num2 = MathUtils.Min(r1.Top, r2.Top);
			int num3 = MathUtils.Max(r1.Left + r1.Width, r2.Left + r2.Width);
			int num4 = MathUtils.Max(r1.Top + r1.Height, r2.Top + r2.Height);
			return new Rectangle(num, num2, num3 - num, num4 - num2);
		}

		// Token: 0x060006E9 RID: 1769 RVA: 0x000265CC File Offset: 0x000247CC
		public static bool operator ==(Rectangle r1, Rectangle r2)
		{
			return r1.Equals(r2);
		}

		// Token: 0x060006EA RID: 1770 RVA: 0x000265E8 File Offset: 0x000247E8
		public static bool operator !=(Rectangle r1, Rectangle r2)
		{
			return !r1.Equals(r2);
		}

		// Token: 0x04000374 RID: 884
		public int Left;

		// Token: 0x04000375 RID: 885
		public int Top;

		// Token: 0x04000376 RID: 886
		public int Width;

		// Token: 0x04000377 RID: 887
		public int Height;

		// Token: 0x04000378 RID: 888
		public static Rectangle Empty;
	}
}
