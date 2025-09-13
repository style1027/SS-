using System;
using System.Runtime.InteropServices;

namespace OpenTK
{
	// Token: 0x02000B0B RID: 2827
	public class WindowIcon
	{
		// Token: 0x060059A7 RID: 22951 RVA: 0x000F3604 File Offset: 0x000F1804
		protected internal WindowIcon()
		{
		}

		// Token: 0x060059A8 RID: 22952 RVA: 0x000F360C File Offset: 0x000F180C
		private WindowIcon(int width, int height)
		{
			if (width < 0 || width > 256 || height < 0 || height > 256)
			{
				throw new ArgumentOutOfRangeException();
			}
			this.width = width;
			this.height = height;
		}

		// Token: 0x060059A9 RID: 22953 RVA: 0x000F3640 File Offset: 0x000F1840
		internal WindowIcon(int width, int height, byte[] data) : this(width, height)
		{
			if (data == null)
			{
				throw new ArgumentNullException();
			}
			if (data.Length < this.Width * this.Height * 4)
			{
				throw new ArgumentOutOfRangeException();
			}
			this.data = data;
		}

		// Token: 0x060059AA RID: 22954 RVA: 0x000F3674 File Offset: 0x000F1874
		internal WindowIcon(int width, int height, IntPtr data) : this(width, height)
		{
			if (data == IntPtr.Zero)
			{
				throw new ArgumentNullException();
			}
			this.data = new byte[width * height * 4];
			Marshal.Copy(data, this.data, 0, this.data.Length);
		}

		// Token: 0x17000490 RID: 1168
		// (get) Token: 0x060059AB RID: 22955 RVA: 0x000F36C4 File Offset: 0x000F18C4
		internal byte[] Data
		{
			get
			{
				return this.data;
			}
		}

		// Token: 0x17000491 RID: 1169
		// (get) Token: 0x060059AC RID: 22956 RVA: 0x000F36CC File Offset: 0x000F18CC
		internal int Width
		{
			get
			{
				return this.width;
			}
		}

		// Token: 0x17000492 RID: 1170
		// (get) Token: 0x060059AD RID: 22957 RVA: 0x000F36D4 File Offset: 0x000F18D4
		internal int Height
		{
			get
			{
				return this.height;
			}
		}

		// Token: 0x0400B4DD RID: 46301
		private byte[] data;

		// Token: 0x0400B4DE RID: 46302
		private int width;

		// Token: 0x0400B4DF RID: 46303
		private int height;
	}
}
