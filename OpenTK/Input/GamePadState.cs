using System;

namespace OpenTK.Input
{
	// Token: 0x02000527 RID: 1319
	public struct GamePadState : IEquatable<GamePadState>
	{
		// Token: 0x170002B6 RID: 694
		// (get) Token: 0x06003DE7 RID: 15847 RVA: 0x000A2480 File Offset: 0x000A0680
		public GamePadThumbSticks ThumbSticks
		{
			get
			{
				return new GamePadThumbSticks(this.left_stick_x, this.left_stick_y, this.right_stick_x, this.right_stick_y);
			}
		}

		// Token: 0x170002B7 RID: 695
		// (get) Token: 0x06003DE8 RID: 15848 RVA: 0x000A24A0 File Offset: 0x000A06A0
		public GamePadButtons Buttons
		{
			get
			{
				return new GamePadButtons(this.buttons);
			}
		}

		// Token: 0x170002B8 RID: 696
		// (get) Token: 0x06003DE9 RID: 15849 RVA: 0x000A24B0 File Offset: 0x000A06B0
		public GamePadDPad DPad
		{
			get
			{
				return new GamePadDPad(this.buttons);
			}
		}

		// Token: 0x170002B9 RID: 697
		// (get) Token: 0x06003DEA RID: 15850 RVA: 0x000A24C0 File Offset: 0x000A06C0
		public GamePadTriggers Triggers
		{
			get
			{
				return new GamePadTriggers(this.left_trigger, this.right_trigger);
			}
		}

		// Token: 0x170002BA RID: 698
		// (get) Token: 0x06003DEB RID: 15851 RVA: 0x000A24D4 File Offset: 0x000A06D4
		public bool IsConnected
		{
			get
			{
				return this.is_connected;
			}
		}

		// Token: 0x170002BB RID: 699
		// (get) Token: 0x06003DEC RID: 15852 RVA: 0x000A24DC File Offset: 0x000A06DC
		public int PacketNumber
		{
			get
			{
				return this.packet_number;
			}
		}

		// Token: 0x06003DED RID: 15853 RVA: 0x000A24E4 File Offset: 0x000A06E4
		public override string ToString()
		{
			return string.Format("{{Sticks: {0}; Buttons: {1}; DPad: {2}; IsConnected: {3}}}", new object[]
			{
				this.ThumbSticks,
				this.Buttons,
				this.DPad,
				this.IsConnected
			});
		}

		// Token: 0x06003DEE RID: 15854 RVA: 0x000A253C File Offset: 0x000A073C
		public override int GetHashCode()
		{
			return this.ThumbSticks.GetHashCode() ^ this.Buttons.GetHashCode() ^ this.DPad.GetHashCode() ^ this.IsConnected.GetHashCode();
		}

		// Token: 0x06003DEF RID: 15855 RVA: 0x000A2598 File Offset: 0x000A0798
		public override bool Equals(object obj)
		{
			return obj is GamePadState && this.Equals((GamePadState)obj);
		}

		// Token: 0x06003DF0 RID: 15856 RVA: 0x000A25B0 File Offset: 0x000A07B0
		public bool Equals(GamePadState other)
		{
			return this.ThumbSticks == other.ThumbSticks && this.Buttons == other.Buttons && this.DPad == other.DPad && this.IsConnected == other.IsConnected;
		}

		// Token: 0x06003DF1 RID: 15857 RVA: 0x000A260C File Offset: 0x000A080C
		internal void SetAxis(GamePadAxes axis, short value)
		{
			if ((byte)(axis & GamePadAxes.LeftX) != 0)
			{
				this.left_stick_x = value;
			}
			if ((byte)(axis & GamePadAxes.LeftY) != 0)
			{
				this.left_stick_y = value;
			}
			if ((byte)(axis & GamePadAxes.RightX) != 0)
			{
				this.right_stick_x = value;
			}
			if ((byte)(axis & GamePadAxes.RightY) != 0)
			{
				this.right_stick_y = value;
			}
			if ((byte)(axis & GamePadAxes.LeftTrigger) != 0)
			{
				this.left_trigger = (byte)(value - short.MinValue >> 8);
			}
			if ((byte)(axis & GamePadAxes.RightTrigger) != 0)
			{
				this.right_trigger = (byte)(value - short.MinValue >> 8);
			}
		}

		// Token: 0x06003DF2 RID: 15858 RVA: 0x000A267C File Offset: 0x000A087C
		internal void SetButton(Buttons button, bool pressed)
		{
			if (pressed)
			{
				this.buttons |= button;
				return;
			}
			this.buttons &= ~button;
		}

		// Token: 0x06003DF3 RID: 15859 RVA: 0x000A26A0 File Offset: 0x000A08A0
		internal void SetConnected(bool connected)
		{
			this.is_connected = connected;
		}

		// Token: 0x06003DF4 RID: 15860 RVA: 0x000A26AC File Offset: 0x000A08AC
		internal void SetTriggers(byte left, byte right)
		{
			this.left_trigger = left;
			this.right_trigger = right;
		}

		// Token: 0x06003DF5 RID: 15861 RVA: 0x000A26BC File Offset: 0x000A08BC
		internal void SetPacketNumber(int number)
		{
			this.packet_number = number;
		}

		// Token: 0x06003DF6 RID: 15862 RVA: 0x000A26C8 File Offset: 0x000A08C8
		private bool IsAxisValid(GamePadAxes axis)
		{
			return axis >= (GamePadAxes)0 && axis < (GamePadAxes.LeftY | GamePadAxes.RightX);
		}

		// Token: 0x06003DF7 RID: 15863 RVA: 0x000A26E4 File Offset: 0x000A08E4
		private bool IsDPadValid(int index)
		{
			return index >= 0 && index < 2;
		}

		// Token: 0x04004DD8 RID: 19928
		private const float RangeMultiplier = 3.0517578E-05f;

		// Token: 0x04004DD9 RID: 19929
		private Buttons buttons;

		// Token: 0x04004DDA RID: 19930
		private int packet_number;

		// Token: 0x04004DDB RID: 19931
		private short left_stick_x;

		// Token: 0x04004DDC RID: 19932
		private short left_stick_y;

		// Token: 0x04004DDD RID: 19933
		private short right_stick_x;

		// Token: 0x04004DDE RID: 19934
		private short right_stick_y;

		// Token: 0x04004DDF RID: 19935
		private byte left_trigger;

		// Token: 0x04004DE0 RID: 19936
		private byte right_trigger;

		// Token: 0x04004DE1 RID: 19937
		private bool is_connected;
	}
}
