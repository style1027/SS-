using System;

namespace OpenTK.Input
{
	// Token: 0x02000B3E RID: 2878
	public class MouseButtonEventArgs : MouseEventArgs
	{
		// Token: 0x06005AD6 RID: 23254 RVA: 0x000F6864 File Offset: 0x000F4A64
		public MouseButtonEventArgs()
		{
		}

		// Token: 0x06005AD7 RID: 23255 RVA: 0x000F686C File Offset: 0x000F4A6C
		public MouseButtonEventArgs(int x, int y, MouseButton button, bool pressed) : base(x, y)
		{
			this.button = button;
		}

		// Token: 0x06005AD8 RID: 23256 RVA: 0x000F6880 File Offset: 0x000F4A80
		public MouseButtonEventArgs(MouseButtonEventArgs args) : this(args.X, args.Y, args.Button, args.IsPressed)
		{
		}

		// Token: 0x170004BA RID: 1210
		// (get) Token: 0x06005AD9 RID: 23257 RVA: 0x000F68A0 File Offset: 0x000F4AA0
		// (set) Token: 0x06005ADA RID: 23258 RVA: 0x000F68A8 File Offset: 0x000F4AA8
		public MouseButton Button
		{
			get
			{
				return this.button;
			}
			internal set
			{
				this.button = value;
			}
		}

		// Token: 0x170004BB RID: 1211
		// (get) Token: 0x06005ADB RID: 23259 RVA: 0x000F68B4 File Offset: 0x000F4AB4
		// (set) Token: 0x06005ADC RID: 23260 RVA: 0x000F68C8 File Offset: 0x000F4AC8
		public bool IsPressed
		{
			get
			{
				return base.GetButton(this.Button) == ButtonState.Pressed;
			}
			internal set
			{
				base.SetButton(this.Button, value ? ButtonState.Pressed : ButtonState.Released);
			}
		}

		// Token: 0x0400B6AD RID: 46765
		private MouseButton button;
	}
}
