using System;

namespace OpenTK.Input
{
	// Token: 0x02000526 RID: 1318
	public struct MouseState : IEquatable<MouseState>
	{
		// Token: 0x170002A8 RID: 680
		public bool this[MouseButton button]
		{
			get
			{
				return this.IsButtonDown(button);
			}
			internal set
			{
				if (value)
				{
					this.EnableBit((int)button);
					return;
				}
				this.DisableBit((int)button);
			}
		}

		// Token: 0x06003DC6 RID: 15814 RVA: 0x000A20E8 File Offset: 0x000A02E8
		public bool IsButtonDown(MouseButton button)
		{
			return this.ReadBit((int)button);
		}

		// Token: 0x06003DC7 RID: 15815 RVA: 0x000A20F4 File Offset: 0x000A02F4
		public bool IsButtonUp(MouseButton button)
		{
			return !this.ReadBit((int)button);
		}

		// Token: 0x170002A9 RID: 681
		// (get) Token: 0x06003DC8 RID: 15816 RVA: 0x000A2100 File Offset: 0x000A0300
		public int Wheel
		{
			get
			{
				return (int)Math.Round((double)this.scroll.Y, MidpointRounding.AwayFromZero);
			}
		}

		// Token: 0x170002AA RID: 682
		// (get) Token: 0x06003DC9 RID: 15817 RVA: 0x000A2118 File Offset: 0x000A0318
		public float WheelPrecise
		{
			get
			{
				return this.scroll.Y;
			}
		}

		// Token: 0x170002AB RID: 683
		// (get) Token: 0x06003DCA RID: 15818 RVA: 0x000A2128 File Offset: 0x000A0328
		public MouseScroll Scroll
		{
			get
			{
				return this.scroll;
			}
		}

		// Token: 0x170002AC RID: 684
		// (get) Token: 0x06003DCB RID: 15819 RVA: 0x000A2130 File Offset: 0x000A0330
		// (set) Token: 0x06003DCC RID: 15820 RVA: 0x000A2144 File Offset: 0x000A0344
		public int X
		{
			get
			{
				return (int)Math.Round((double)this.position.X);
			}
			internal set
			{
				this.position.X = (float)value;
			}
		}

		// Token: 0x170002AD RID: 685
		// (get) Token: 0x06003DCD RID: 15821 RVA: 0x000A2154 File Offset: 0x000A0354
		// (set) Token: 0x06003DCE RID: 15822 RVA: 0x000A2168 File Offset: 0x000A0368
		public int Y
		{
			get
			{
				return (int)Math.Round((double)this.position.Y);
			}
			internal set
			{
				this.position.Y = (float)value;
			}
		}

		// Token: 0x170002AE RID: 686
		// (get) Token: 0x06003DCF RID: 15823 RVA: 0x000A2178 File Offset: 0x000A0378
		public ButtonState LeftButton
		{
			get
			{
				if (!this.IsButtonDown(MouseButton.Left))
				{
					return ButtonState.Released;
				}
				return ButtonState.Pressed;
			}
		}

		// Token: 0x170002AF RID: 687
		// (get) Token: 0x06003DD0 RID: 15824 RVA: 0x000A2188 File Offset: 0x000A0388
		public ButtonState MiddleButton
		{
			get
			{
				if (!this.IsButtonDown(MouseButton.Middle))
				{
					return ButtonState.Released;
				}
				return ButtonState.Pressed;
			}
		}

		// Token: 0x170002B0 RID: 688
		// (get) Token: 0x06003DD1 RID: 15825 RVA: 0x000A2198 File Offset: 0x000A0398
		public ButtonState RightButton
		{
			get
			{
				if (!this.IsButtonDown(MouseButton.Right))
				{
					return ButtonState.Released;
				}
				return ButtonState.Pressed;
			}
		}

		// Token: 0x170002B1 RID: 689
		// (get) Token: 0x06003DD2 RID: 15826 RVA: 0x000A21A8 File Offset: 0x000A03A8
		public ButtonState XButton1
		{
			get
			{
				if (!this.IsButtonDown(MouseButton.Button1))
				{
					return ButtonState.Released;
				}
				return ButtonState.Pressed;
			}
		}

		// Token: 0x170002B2 RID: 690
		// (get) Token: 0x06003DD3 RID: 15827 RVA: 0x000A21B8 File Offset: 0x000A03B8
		public ButtonState XButton2
		{
			get
			{
				if (!this.IsButtonDown(MouseButton.Button2))
				{
					return ButtonState.Released;
				}
				return ButtonState.Pressed;
			}
		}

		// Token: 0x170002B3 RID: 691
		// (get) Token: 0x06003DD4 RID: 15828 RVA: 0x000A21C8 File Offset: 0x000A03C8
		public int ScrollWheelValue
		{
			get
			{
				return this.Wheel;
			}
		}

		// Token: 0x170002B4 RID: 692
		// (get) Token: 0x06003DD5 RID: 15829 RVA: 0x000A21D0 File Offset: 0x000A03D0
		// (set) Token: 0x06003DD6 RID: 15830 RVA: 0x000A21D8 File Offset: 0x000A03D8
		public bool IsConnected
		{
			get
			{
				return this.is_connected;
			}
			internal set
			{
				this.is_connected = value;
			}
		}

		// Token: 0x06003DD7 RID: 15831 RVA: 0x000A21E4 File Offset: 0x000A03E4
		public static bool operator ==(MouseState left, MouseState right)
		{
			return left.Equals(right);
		}

		// Token: 0x06003DD8 RID: 15832 RVA: 0x000A21F0 File Offset: 0x000A03F0
		public static bool operator !=(MouseState left, MouseState right)
		{
			return !left.Equals(right);
		}

		// Token: 0x06003DD9 RID: 15833 RVA: 0x000A2200 File Offset: 0x000A0400
		public override bool Equals(object obj)
		{
			return obj is MouseState && this == (MouseState)obj;
		}

		// Token: 0x06003DDA RID: 15834 RVA: 0x000A2220 File Offset: 0x000A0420
		public override int GetHashCode()
		{
			return this.buttons.GetHashCode() ^ this.X.GetHashCode() ^ this.Y.GetHashCode() ^ this.scroll.GetHashCode();
		}

		// Token: 0x06003DDB RID: 15835 RVA: 0x000A2268 File Offset: 0x000A0468
		public override string ToString()
		{
			string text = Convert.ToString((int)this.buttons, 2).PadLeft(10, '0');
			return string.Format("[X={0}, Y={1}, Scroll={2}, Buttons={3}, IsConnected={4}]", new object[]
			{
				this.X,
				this.Y,
				this.Scroll,
				text,
				this.IsConnected
			});
		}

		// Token: 0x170002B5 RID: 693
		// (get) Token: 0x06003DDC RID: 15836 RVA: 0x000A22DC File Offset: 0x000A04DC
		// (set) Token: 0x06003DDD RID: 15837 RVA: 0x000A22E4 File Offset: 0x000A04E4
		internal Vector2 Position
		{
			get
			{
				return this.position;
			}
			set
			{
				this.position = value;
			}
		}

		// Token: 0x06003DDE RID: 15838 RVA: 0x000A22F0 File Offset: 0x000A04F0
		internal bool ReadBit(int offset)
		{
			MouseState.ValidateOffset(offset);
			return ((int)this.buttons & 1 << offset) != 0;
		}

		// Token: 0x06003DDF RID: 15839 RVA: 0x000A230C File Offset: 0x000A050C
		internal void EnableBit(int offset)
		{
			MouseState.ValidateOffset(offset);
			this.buttons |= (ushort)(1 << offset);
		}

		// Token: 0x06003DE0 RID: 15840 RVA: 0x000A232C File Offset: 0x000A052C
		internal void DisableBit(int offset)
		{
			MouseState.ValidateOffset(offset);
			this.buttons &= (ushort)(~(ushort)(1 << offset));
		}

		// Token: 0x06003DE1 RID: 15841 RVA: 0x000A234C File Offset: 0x000A054C
		internal void MergeBits(MouseState other)
		{
			this.buttons |= other.buttons;
			this.SetScrollRelative(other.scroll.X, other.scroll.Y);
			this.X += other.X;
			this.Y += other.Y;
			this.IsConnected |= other.IsConnected;
		}

		// Token: 0x06003DE2 RID: 15842 RVA: 0x000A23C8 File Offset: 0x000A05C8
		internal void SetIsConnected(bool value)
		{
			this.IsConnected = value;
		}

		// Token: 0x06003DE3 RID: 15843 RVA: 0x000A23D4 File Offset: 0x000A05D4
		internal void SetScrollAbsolute(float x, float y)
		{
			this.scroll.X = x;
			this.scroll.Y = y;
		}

		// Token: 0x06003DE4 RID: 15844 RVA: 0x000A23F0 File Offset: 0x000A05F0
		internal void SetScrollRelative(float x, float y)
		{
			this.scroll.X = this.scroll.X + x;
			this.scroll.Y = this.scroll.Y + y;
		}

		// Token: 0x06003DE5 RID: 15845 RVA: 0x000A2418 File Offset: 0x000A0618
		private static void ValidateOffset(int offset)
		{
			if (offset < 0 || offset >= 16)
			{
				throw new ArgumentOutOfRangeException("offset");
			}
		}

		// Token: 0x06003DE6 RID: 15846 RVA: 0x000A2430 File Offset: 0x000A0630
		public bool Equals(MouseState other)
		{
			return this.buttons == other.buttons && this.X == other.X && this.Y == other.Y && this.Scroll == other.Scroll;
		}

		// Token: 0x04004DD3 RID: 19923
		internal const int MaxButtons = 16;

		// Token: 0x04004DD4 RID: 19924
		private Vector2 position;

		// Token: 0x04004DD5 RID: 19925
		private MouseScroll scroll;

		// Token: 0x04004DD6 RID: 19926
		private ushort buttons;

		// Token: 0x04004DD7 RID: 19927
		private bool is_connected;
	}
}
