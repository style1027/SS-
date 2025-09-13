using System;
using System.Drawing;

namespace OpenTK.Platform.Windows
{
	// Token: 0x0200009F RID: 159
	internal struct Win32Rectangle
	{
		// Token: 0x17000175 RID: 373
		// (get) Token: 0x0600083F RID: 2111 RVA: 0x0001AC0C File Offset: 0x00018E0C
		internal int Width
		{
			get
			{
				return this.right - this.left;
			}
		}

		// Token: 0x17000176 RID: 374
		// (get) Token: 0x06000840 RID: 2112 RVA: 0x0001AC1C File Offset: 0x00018E1C
		internal int Height
		{
			get
			{
				return this.bottom - this.top;
			}
		}

		// Token: 0x06000841 RID: 2113 RVA: 0x0001AC2C File Offset: 0x00018E2C
		public override string ToString()
		{
			return string.Format("({0},{1})-({2},{3})", new object[]
			{
				this.left,
				this.top,
				this.right,
				this.bottom
			});
		}

		// Token: 0x06000842 RID: 2114 RVA: 0x0001AC84 File Offset: 0x00018E84
		internal Rectangle ToRectangle()
		{
			return Rectangle.FromLTRB(this.left, this.top, this.right, this.bottom);
		}

		// Token: 0x06000843 RID: 2115 RVA: 0x0001ACA4 File Offset: 0x00018EA4
		internal static Win32Rectangle From(Rectangle value)
		{
			return new Win32Rectangle
			{
				left = value.Left,
				right = value.Right,
				top = value.Top,
				bottom = value.Bottom
			};
		}

		// Token: 0x06000844 RID: 2116 RVA: 0x0001ACF4 File Offset: 0x00018EF4
		internal static Win32Rectangle From(Size value)
		{
			return new Win32Rectangle
			{
				left = 0,
				right = value.Width,
				top = 0,
				bottom = value.Height
			};
		}

		// Token: 0x040003D3 RID: 979
		internal int left;

		// Token: 0x040003D4 RID: 980
		internal int top;

		// Token: 0x040003D5 RID: 981
		internal int right;

		// Token: 0x040003D6 RID: 982
		internal int bottom;
	}
}
