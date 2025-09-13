using System;

namespace OpenTK.Input
{
	// Token: 0x02000B3D RID: 2877
	public class MouseMoveEventArgs : MouseEventArgs
	{
		// Token: 0x06005ACF RID: 23247 RVA: 0x000F67F8 File Offset: 0x000F49F8
		public MouseMoveEventArgs()
		{
		}

		// Token: 0x06005AD0 RID: 23248 RVA: 0x000F6800 File Offset: 0x000F4A00
		public MouseMoveEventArgs(int x, int y, int xDelta, int yDelta) : base(x, y)
		{
			this.XDelta = xDelta;
			this.YDelta = yDelta;
		}

		// Token: 0x06005AD1 RID: 23249 RVA: 0x000F681C File Offset: 0x000F4A1C
		public MouseMoveEventArgs(MouseMoveEventArgs args) : this(args.X, args.Y, args.XDelta, args.YDelta)
		{
		}

		// Token: 0x170004B8 RID: 1208
		// (get) Token: 0x06005AD2 RID: 23250 RVA: 0x000F683C File Offset: 0x000F4A3C
		// (set) Token: 0x06005AD3 RID: 23251 RVA: 0x000F6844 File Offset: 0x000F4A44
		public int XDelta
		{
			get
			{
				return this.x_delta;
			}
			internal set
			{
				this.x_delta = value;
			}
		}

		// Token: 0x170004B9 RID: 1209
		// (get) Token: 0x06005AD4 RID: 23252 RVA: 0x000F6850 File Offset: 0x000F4A50
		// (set) Token: 0x06005AD5 RID: 23253 RVA: 0x000F6858 File Offset: 0x000F4A58
		public int YDelta
		{
			get
			{
				return this.y_delta;
			}
			internal set
			{
				this.y_delta = value;
			}
		}

		// Token: 0x0400B6AB RID: 46763
		private int x_delta;

		// Token: 0x0400B6AC RID: 46764
		private int y_delta;
	}
}
