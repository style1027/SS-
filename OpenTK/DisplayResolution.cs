using System;
using System.ComponentModel;
using System.Drawing;

namespace OpenTK
{
	// Token: 0x02000052 RID: 82
	public class DisplayResolution
	{
		// Token: 0x06000604 RID: 1540 RVA: 0x00016400 File Offset: 0x00014600
		internal DisplayResolution()
		{
		}

		// Token: 0x06000605 RID: 1541 RVA: 0x00016408 File Offset: 0x00014608
		internal DisplayResolution(int x, int y, int width, int height, int bitsPerPixel, float refreshRate)
		{
			if (width <= 0)
			{
				throw new ArgumentOutOfRangeException("width", "Must be greater than zero.");
			}
			if (height <= 0)
			{
				throw new ArgumentOutOfRangeException("height", "Must be greater than zero.");
			}
			if (bitsPerPixel <= 0)
			{
				throw new ArgumentOutOfRangeException("bitsPerPixel", "Must be greater than zero.");
			}
			if (refreshRate < 0f)
			{
				throw new ArgumentOutOfRangeException("refreshRate", "Must be greater than, or equal to zero.");
			}
			this.bounds = new Rectangle(x, y, width, height);
			this.bits_per_pixel = bitsPerPixel;
			this.refresh_rate = refreshRate;
		}

		// Token: 0x17000135 RID: 309
		// (get) Token: 0x06000606 RID: 1542 RVA: 0x00016494 File Offset: 0x00014694
		[Obsolete("This property will return invalid results if a monitor changes resolution. Use DisplayDevice.Bounds instead.")]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public Rectangle Bounds
		{
			get
			{
				return this.bounds;
			}
		}

		// Token: 0x17000136 RID: 310
		// (get) Token: 0x06000607 RID: 1543 RVA: 0x0001649C File Offset: 0x0001469C
		// (set) Token: 0x06000608 RID: 1544 RVA: 0x000164AC File Offset: 0x000146AC
		public int Width
		{
			get
			{
				return this.bounds.Width;
			}
			internal set
			{
				this.bounds.Width = value;
			}
		}

		// Token: 0x17000137 RID: 311
		// (get) Token: 0x06000609 RID: 1545 RVA: 0x000164BC File Offset: 0x000146BC
		// (set) Token: 0x0600060A RID: 1546 RVA: 0x000164CC File Offset: 0x000146CC
		public int Height
		{
			get
			{
				return this.bounds.Height;
			}
			internal set
			{
				this.bounds.Height = value;
			}
		}

		// Token: 0x17000138 RID: 312
		// (get) Token: 0x0600060B RID: 1547 RVA: 0x000164DC File Offset: 0x000146DC
		// (set) Token: 0x0600060C RID: 1548 RVA: 0x000164E4 File Offset: 0x000146E4
		public int BitsPerPixel
		{
			get
			{
				return this.bits_per_pixel;
			}
			internal set
			{
				this.bits_per_pixel = value;
			}
		}

		// Token: 0x17000139 RID: 313
		// (get) Token: 0x0600060D RID: 1549 RVA: 0x000164F0 File Offset: 0x000146F0
		// (set) Token: 0x0600060E RID: 1550 RVA: 0x000164F8 File Offset: 0x000146F8
		public float RefreshRate
		{
			get
			{
				return this.refresh_rate;
			}
			internal set
			{
				this.refresh_rate = value;
			}
		}

		// Token: 0x0600060F RID: 1551 RVA: 0x00016504 File Offset: 0x00014704
		public override string ToString()
		{
			return string.Format("{0}x{1}@{2}Hz", this.Bounds, this.bits_per_pixel, this.refresh_rate);
		}

		// Token: 0x06000610 RID: 1552 RVA: 0x00016534 File Offset: 0x00014734
		public override bool Equals(object obj)
		{
			if (obj == null)
			{
				return false;
			}
			if (base.GetType() == obj.GetType())
			{
				DisplayResolution displayResolution = (DisplayResolution)obj;
				return this.Width == displayResolution.Width && this.Height == displayResolution.Height && this.BitsPerPixel == displayResolution.BitsPerPixel && this.RefreshRate == displayResolution.RefreshRate;
			}
			return false;
		}

		// Token: 0x06000611 RID: 1553 RVA: 0x00016598 File Offset: 0x00014798
		public override int GetHashCode()
		{
			return this.Bounds.GetHashCode() ^ this.bits_per_pixel ^ this.refresh_rate.GetHashCode();
		}

		// Token: 0x06000612 RID: 1554 RVA: 0x000165CC File Offset: 0x000147CC
		public static bool operator ==(DisplayResolution left, DisplayResolution right)
		{
			return (left == null && right == null) || ((left != null || right == null) && (left == null || right != null) && left.Equals(right));
		}

		// Token: 0x06000613 RID: 1555 RVA: 0x000165EC File Offset: 0x000147EC
		public static bool operator !=(DisplayResolution left, DisplayResolution right)
		{
			return !(left == right);
		}

		// Token: 0x04000188 RID: 392
		private Rectangle bounds;

		// Token: 0x04000189 RID: 393
		private int bits_per_pixel;

		// Token: 0x0400018A RID: 394
		private float refresh_rate;
	}
}
