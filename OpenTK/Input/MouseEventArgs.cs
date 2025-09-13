using System;
using System.Drawing;

namespace OpenTK.Input
{
	// Token: 0x02000B3C RID: 2876
	public class MouseEventArgs : EventArgs
	{
		// Token: 0x06005AC2 RID: 23234 RVA: 0x000F66B4 File Offset: 0x000F48B4
		public MouseEventArgs()
		{
			this.state.SetIsConnected(true);
		}

		// Token: 0x06005AC3 RID: 23235 RVA: 0x000F66C8 File Offset: 0x000F48C8
		public MouseEventArgs(int x, int y) : this()
		{
			this.state.X = x;
			this.state.Y = y;
		}

		// Token: 0x06005AC4 RID: 23236 RVA: 0x000F66E8 File Offset: 0x000F48E8
		public MouseEventArgs(MouseEventArgs args) : this(args.X, args.Y)
		{
		}

		// Token: 0x06005AC5 RID: 23237 RVA: 0x000F66FC File Offset: 0x000F48FC
		internal void SetButton(MouseButton button, ButtonState state)
		{
			if (button < MouseButton.Left || button > MouseButton.LastButton)
			{
				throw new ArgumentOutOfRangeException();
			}
			switch (state)
			{
			case ButtonState.Released:
				this.state.DisableBit((int)button);
				return;
			case ButtonState.Pressed:
				this.state.EnableBit((int)button);
				return;
			default:
				return;
			}
		}

		// Token: 0x06005AC6 RID: 23238 RVA: 0x000F6744 File Offset: 0x000F4944
		internal ButtonState GetButton(MouseButton button)
		{
			if (button < MouseButton.Left || button > MouseButton.LastButton)
			{
				throw new ArgumentOutOfRangeException();
			}
			if (!this.state.ReadBit((int)button))
			{
				return ButtonState.Released;
			}
			return ButtonState.Pressed;
		}

		// Token: 0x170004B4 RID: 1204
		// (get) Token: 0x06005AC7 RID: 23239 RVA: 0x000F6768 File Offset: 0x000F4968
		// (set) Token: 0x06005AC8 RID: 23240 RVA: 0x000F6778 File Offset: 0x000F4978
		public int X
		{
			get
			{
				return this.state.X;
			}
			internal set
			{
				this.state.X = value;
			}
		}

		// Token: 0x170004B5 RID: 1205
		// (get) Token: 0x06005AC9 RID: 23241 RVA: 0x000F6788 File Offset: 0x000F4988
		// (set) Token: 0x06005ACA RID: 23242 RVA: 0x000F6798 File Offset: 0x000F4998
		public int Y
		{
			get
			{
				return this.state.Y;
			}
			internal set
			{
				this.state.Y = value;
			}
		}

		// Token: 0x170004B6 RID: 1206
		// (get) Token: 0x06005ACB RID: 23243 RVA: 0x000F67A8 File Offset: 0x000F49A8
		// (set) Token: 0x06005ACC RID: 23244 RVA: 0x000F67C8 File Offset: 0x000F49C8
		public Point Position
		{
			get
			{
				return new Point(this.state.X, this.state.Y);
			}
			set
			{
				this.X = value.X;
				this.Y = value.Y;
			}
		}

		// Token: 0x170004B7 RID: 1207
		// (get) Token: 0x06005ACD RID: 23245 RVA: 0x000F67E4 File Offset: 0x000F49E4
		// (set) Token: 0x06005ACE RID: 23246 RVA: 0x000F67EC File Offset: 0x000F49EC
		public MouseState Mouse
		{
			get
			{
				return this.state;
			}
			internal set
			{
				this.state = value;
			}
		}

		// Token: 0x0400B6AA RID: 46762
		private MouseState state;
	}
}
