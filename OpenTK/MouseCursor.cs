using System;

namespace OpenTK
{
	// Token: 0x02000B0C RID: 2828
	public sealed class MouseCursor : WindowIcon
	{
		// Token: 0x060059AE RID: 22958 RVA: 0x000F36DC File Offset: 0x000F18DC
		private MouseCursor()
		{
		}

		// Token: 0x060059AF RID: 22959 RVA: 0x000F36E4 File Offset: 0x000F18E4
		public MouseCursor(int hotx, int hoty, int width, int height, byte[] data) : base(width, height, data)
		{
			if (hotx < 0 || hotx >= base.Width || hoty < 0 || hoty >= base.Height)
			{
				throw new ArgumentOutOfRangeException();
			}
			this.x = hotx;
			this.y = hoty;
		}

		// Token: 0x060059B0 RID: 22960 RVA: 0x000F3720 File Offset: 0x000F1920
		public MouseCursor(int hotx, int hoty, int width, int height, IntPtr data) : base(width, height, data)
		{
			if (hotx < 0 || hotx >= base.Width || hoty < 0 || hoty >= base.Height)
			{
				throw new ArgumentOutOfRangeException();
			}
			this.x = hotx;
			this.y = hoty;
		}

		// Token: 0x17000493 RID: 1171
		// (get) Token: 0x060059B1 RID: 22961 RVA: 0x000F375C File Offset: 0x000F195C
		internal int X
		{
			get
			{
				return this.x;
			}
		}

		// Token: 0x17000494 RID: 1172
		// (get) Token: 0x060059B2 RID: 22962 RVA: 0x000F3764 File Offset: 0x000F1964
		internal int Y
		{
			get
			{
				return this.y;
			}
		}

		// Token: 0x17000495 RID: 1173
		// (get) Token: 0x060059B3 RID: 22963 RVA: 0x000F376C File Offset: 0x000F196C
		public static MouseCursor Default
		{
			get
			{
				return MouseCursor.default_cursor;
			}
		}

		// Token: 0x17000496 RID: 1174
		// (get) Token: 0x060059B4 RID: 22964 RVA: 0x000F3774 File Offset: 0x000F1974
		public static MouseCursor Empty
		{
			get
			{
				return MouseCursor.empty_cursor;
			}
		}

		// Token: 0x0400B4E0 RID: 46304
		private static readonly MouseCursor default_cursor = new MouseCursor();

		// Token: 0x0400B4E1 RID: 46305
		private static readonly MouseCursor empty_cursor = new MouseCursor(0, 0, 16, 16, new byte[1024]);

		// Token: 0x0400B4E2 RID: 46306
		private int x;

		// Token: 0x0400B4E3 RID: 46307
		private int y;
	}
}
