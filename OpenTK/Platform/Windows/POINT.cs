using System;
using System.Drawing;

namespace OpenTK.Platform.Windows
{
	// Token: 0x020000D1 RID: 209
	internal struct POINT
	{
		// Token: 0x0600084D RID: 2125 RVA: 0x0001AE28 File Offset: 0x00019028
		internal POINT(int x, int y)
		{
			this.X = x;
			this.Y = y;
		}

		// Token: 0x0600084E RID: 2126 RVA: 0x0001AE38 File Offset: 0x00019038
		internal Point ToPoint()
		{
			return new Point(this.X, this.Y);
		}

		// Token: 0x0600084F RID: 2127 RVA: 0x0001AE4C File Offset: 0x0001904C
		public override string ToString()
		{
			return string.Concat(new string[]
			{
				"Point {",
				this.X.ToString(),
				", ",
				this.Y.ToString(),
				")"
			});
		}

		// Token: 0x040006DE RID: 1758
		internal int X;

		// Token: 0x040006DF RID: 1759
		internal int Y;
	}
}
