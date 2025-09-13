using System;

namespace OpenTK.Input
{
	// Token: 0x02000B3F RID: 2879
	public class MouseWheelEventArgs : MouseEventArgs
	{
		// Token: 0x06005ADD RID: 23261 RVA: 0x000F68E0 File Offset: 0x000F4AE0
		public MouseWheelEventArgs()
		{
		}

		// Token: 0x06005ADE RID: 23262 RVA: 0x000F68E8 File Offset: 0x000F4AE8
		public MouseWheelEventArgs(int x, int y, int value, int delta) : base(x, y)
		{
			base.Mouse.SetScrollAbsolute(base.Mouse.Scroll.X, (float)value);
			this.delta = (float)delta;
		}

		// Token: 0x06005ADF RID: 23263 RVA: 0x000F692C File Offset: 0x000F4B2C
		public MouseWheelEventArgs(MouseWheelEventArgs args) : this(args.X, args.Y, args.Value, args.Delta)
		{
		}

		// Token: 0x170004BC RID: 1212
		// (get) Token: 0x06005AE0 RID: 23264 RVA: 0x000F694C File Offset: 0x000F4B4C
		public int Value
		{
			get
			{
				return (int)Math.Round((double)base.Mouse.Scroll.Y, MidpointRounding.AwayFromZero);
			}
		}

		// Token: 0x170004BD RID: 1213
		// (get) Token: 0x06005AE1 RID: 23265 RVA: 0x000F6978 File Offset: 0x000F4B78
		public int Delta
		{
			get
			{
				return (int)Math.Round((double)this.delta, MidpointRounding.AwayFromZero);
			}
		}

		// Token: 0x170004BE RID: 1214
		// (get) Token: 0x06005AE2 RID: 23266 RVA: 0x000F6988 File Offset: 0x000F4B88
		public float ValuePrecise
		{
			get
			{
				return base.Mouse.Scroll.Y;
			}
		}

		// Token: 0x170004BF RID: 1215
		// (get) Token: 0x06005AE3 RID: 23267 RVA: 0x000F69AC File Offset: 0x000F4BAC
		// (set) Token: 0x06005AE4 RID: 23268 RVA: 0x000F69B4 File Offset: 0x000F4BB4
		public float DeltaPrecise
		{
			get
			{
				return this.delta;
			}
			internal set
			{
				this.delta = value;
			}
		}

		// Token: 0x0400B6AE RID: 46766
		private float delta;
	}
}
