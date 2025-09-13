using System;
using System.Runtime.CompilerServices;

namespace Engine
{
	// Token: 0x02000086 RID: 134
	public struct Box : IEquatable<Box>
	{
		// Token: 0x170000CD RID: 205
		// (get) Token: 0x06000505 RID: 1285 RVA: 0x0001D20C File Offset: 0x0001B40C
		// (set) Token: 0x06000506 RID: 1286 RVA: 0x0001D235 File Offset: 0x0001B435
		public Point3 Location
		{
			get
			{
				return new Point3(this.Left, this.Top, this.Near);
			}
			set
			{
				this.Left = value.X;
				this.Top = value.Y;
				this.Near = value.Z;
			}
		}

		// Token: 0x170000CE RID: 206
		// (get) Token: 0x06000507 RID: 1287 RVA: 0x0001D25C File Offset: 0x0001B45C
		// (set) Token: 0x06000508 RID: 1288 RVA: 0x0001D285 File Offset: 0x0001B485
		public Point3 Size
		{
			get
			{
				return new Point3(this.Width, this.Height, this.Depth);
			}
			set
			{
				this.Width = value.X;
				this.Height = value.Y;
				this.Depth = value.Z;
			}
		}

		// Token: 0x170000CF RID: 207
		// (get) Token: 0x06000509 RID: 1289 RVA: 0x0001D2AC File Offset: 0x0001B4AC
		public int Right
		{
			get
			{
				return this.Left + this.Width;
			}
		}

		// Token: 0x170000D0 RID: 208
		// (get) Token: 0x0600050A RID: 1290 RVA: 0x0001D2BB File Offset: 0x0001B4BB
		public int Bottom
		{
			get
			{
				return this.Top + this.Height;
			}
		}

		// Token: 0x170000D1 RID: 209
		// (get) Token: 0x0600050B RID: 1291 RVA: 0x0001D2CA File Offset: 0x0001B4CA
		public int Far
		{
			get
			{
				return this.Near + this.Depth;
			}
		}

		// Token: 0x0600050C RID: 1292 RVA: 0x0001D2D9 File Offset: 0x0001B4D9
		public Box(int left, int top, int near, int width, int height, int depth)
		{
			this.Left = left;
			this.Top = top;
			this.Near = near;
			this.Width = width;
			this.Height = height;
			this.Depth = depth;
		}

		// Token: 0x0600050D RID: 1293 RVA: 0x0001D30C File Offset: 0x0001B50C
		public static implicit operator Box([TupleElementNames(new string[]
		{
			"Left",
			"Top",
			"Near",
			"Width",
			"Height",
			"Depth"
		})] ValueTuple<int, int, int, int, int, int> v)
		{
			return new Box(v.Item1, v.Item2, v.Item3, v.Item4, v.Item5, v.Item6);
		}

		// Token: 0x0600050E RID: 1294 RVA: 0x0001D348 File Offset: 0x0001B548
		public bool Equals(Box other)
		{
			bool flag = this.Left == other.Left && this.Top == other.Top && this.Near == other.Near && this.Width == other.Width && this.Height == other.Height;
			return flag && this.Depth == other.Depth;
		}

		// Token: 0x0600050F RID: 1295 RVA: 0x0001D3BC File Offset: 0x0001B5BC
		public override bool Equals(object obj)
		{
			bool flag = !(obj is Box);
			return !flag && this.Equals((Box)obj);
		}

		// Token: 0x06000510 RID: 1296 RVA: 0x0001D3F0 File Offset: 0x0001B5F0
		public override int GetHashCode()
		{
			return this.Left + this.Top + this.Near + this.Width + this.Height + this.Depth;
		}

		// Token: 0x06000511 RID: 1297 RVA: 0x0001D42C File Offset: 0x0001B62C
		public override string ToString()
		{
			return string.Format("{0},{1},{2},{3},{4},{5}", new object[]
			{
				this.Left,
				this.Top,
				this.Near,
				this.Width,
				this.Height,
				this.Depth
			});
		}

		// Token: 0x06000512 RID: 1298 RVA: 0x0001D4A4 File Offset: 0x0001B6A4
		public bool Contains(Point3 p)
		{
			bool flag = p.X >= this.Left && p.X < this.Left + this.Width && p.Y >= this.Top && p.Y < this.Top + this.Height && p.Z >= this.Near;
			return flag && p.Z < this.Near + this.Depth;
		}

		// Token: 0x06000513 RID: 1299 RVA: 0x0001D530 File Offset: 0x0001B730
		public static Box Intersection(Box b1, Box b2)
		{
			int num = MathUtils.Max(b1.Left, b2.Left);
			int num2 = MathUtils.Max(b1.Top, b2.Top);
			int num3 = MathUtils.Min(b1.Near, b2.Near);
			int num4 = MathUtils.Min(b1.Left + b1.Width, b2.Left + b2.Width);
			int num5 = MathUtils.Min(b1.Top + b1.Height, b2.Top + b2.Height);
			int num6 = MathUtils.Min(b1.Near + b1.Depth, b2.Near + b2.Depth);
			bool flag = num4 <= num || num5 <= num2 || num6 <= num3;
			Box result;
			if (flag)
			{
				result = Box.Empty;
			}
			else
			{
				result = new Box(num, num2, num3, num4 - num, num5 - num2, num6 - num3);
			}
			return result;
		}

		// Token: 0x06000514 RID: 1300 RVA: 0x0001D614 File Offset: 0x0001B814
		public static Box Union(Box b1, Box b2)
		{
			int num = MathUtils.Min(b1.Left, b2.Left);
			int num2 = MathUtils.Min(b1.Top, b2.Top);
			int num3 = MathUtils.Min(b1.Near, b2.Near);
			int num4 = MathUtils.Max(b1.Left + b1.Width, b2.Left + b2.Width);
			int num5 = MathUtils.Max(b1.Top + b1.Height, b2.Top + b2.Height);
			int num6 = MathUtils.Max(b1.Near + b1.Depth, b2.Near + b2.Depth);
			return new Box(num, num2, num3, num4 - num, num5 - num2, num6 - num3);
		}

		// Token: 0x06000515 RID: 1301 RVA: 0x0001D6D4 File Offset: 0x0001B8D4
		public static bool operator ==(Box b1, Box b2)
		{
			return b1.Equals(b2);
		}

		// Token: 0x06000516 RID: 1302 RVA: 0x0001D6F0 File Offset: 0x0001B8F0
		public static bool operator !=(Box b1, Box b2)
		{
			return !b1.Equals(b2);
		}

		// Token: 0x040002FA RID: 762
		public int Left;

		// Token: 0x040002FB RID: 763
		public int Top;

		// Token: 0x040002FC RID: 764
		public int Near;

		// Token: 0x040002FD RID: 765
		public int Width;

		// Token: 0x040002FE RID: 766
		public int Height;

		// Token: 0x040002FF RID: 767
		public int Depth;

		// Token: 0x04000300 RID: 768
		public static Box Empty;
	}
}
