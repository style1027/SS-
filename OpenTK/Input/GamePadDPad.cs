using System;

namespace OpenTK.Input
{
	// Token: 0x02000AFC RID: 2812
	public struct GamePadDPad : IEquatable<GamePadDPad>
	{
		// Token: 0x0600594D RID: 22861 RVA: 0x000F2764 File Offset: 0x000F0964
		internal GamePadDPad(Buttons state)
		{
			this.buttons = (GamePadDPad.DPadButtons)(state & (Buttons.DPadUp | Buttons.DPadDown | Buttons.DPadLeft | Buttons.DPadRight));
		}

		// Token: 0x1700046C RID: 1132
		// (get) Token: 0x0600594E RID: 22862 RVA: 0x000F2774 File Offset: 0x000F0974
		public ButtonState Up
		{
			get
			{
				if (!this.IsUp)
				{
					return ButtonState.Released;
				}
				return ButtonState.Pressed;
			}
		}

		// Token: 0x1700046D RID: 1133
		// (get) Token: 0x0600594F RID: 22863 RVA: 0x000F2784 File Offset: 0x000F0984
		public ButtonState Down
		{
			get
			{
				if (!this.IsDown)
				{
					return ButtonState.Released;
				}
				return ButtonState.Pressed;
			}
		}

		// Token: 0x1700046E RID: 1134
		// (get) Token: 0x06005950 RID: 22864 RVA: 0x000F2794 File Offset: 0x000F0994
		public ButtonState Left
		{
			get
			{
				if (!this.IsLeft)
				{
					return ButtonState.Released;
				}
				return ButtonState.Pressed;
			}
		}

		// Token: 0x1700046F RID: 1135
		// (get) Token: 0x06005951 RID: 22865 RVA: 0x000F27A4 File Offset: 0x000F09A4
		public ButtonState Right
		{
			get
			{
				if (!this.IsRight)
				{
					return ButtonState.Released;
				}
				return ButtonState.Pressed;
			}
		}

		// Token: 0x17000470 RID: 1136
		// (get) Token: 0x06005952 RID: 22866 RVA: 0x000F27B4 File Offset: 0x000F09B4
		// (set) Token: 0x06005953 RID: 22867 RVA: 0x000F27C8 File Offset: 0x000F09C8
		public bool IsUp
		{
			get
			{
				return (byte)(this.buttons & GamePadDPad.DPadButtons.Up) != 0;
			}
			internal set
			{
				this.SetButton(GamePadDPad.DPadButtons.Up, value);
			}
		}

		// Token: 0x17000471 RID: 1137
		// (get) Token: 0x06005954 RID: 22868 RVA: 0x000F27D4 File Offset: 0x000F09D4
		// (set) Token: 0x06005955 RID: 22869 RVA: 0x000F27E8 File Offset: 0x000F09E8
		public bool IsDown
		{
			get
			{
				return (byte)(this.buttons & GamePadDPad.DPadButtons.Down) != 0;
			}
			internal set
			{
				this.SetButton(GamePadDPad.DPadButtons.Down, value);
			}
		}

		// Token: 0x17000472 RID: 1138
		// (get) Token: 0x06005956 RID: 22870 RVA: 0x000F27F4 File Offset: 0x000F09F4
		// (set) Token: 0x06005957 RID: 22871 RVA: 0x000F2808 File Offset: 0x000F0A08
		public bool IsLeft
		{
			get
			{
				return (byte)(this.buttons & GamePadDPad.DPadButtons.Left) != 0;
			}
			internal set
			{
				this.SetButton(GamePadDPad.DPadButtons.Left, value);
			}
		}

		// Token: 0x17000473 RID: 1139
		// (get) Token: 0x06005958 RID: 22872 RVA: 0x000F2814 File Offset: 0x000F0A14
		// (set) Token: 0x06005959 RID: 22873 RVA: 0x000F2828 File Offset: 0x000F0A28
		public bool IsRight
		{
			get
			{
				return (byte)(this.buttons & GamePadDPad.DPadButtons.Right) != 0;
			}
			internal set
			{
				this.SetButton(GamePadDPad.DPadButtons.Right, value);
			}
		}

		// Token: 0x0600595A RID: 22874 RVA: 0x000F2834 File Offset: 0x000F0A34
		public static bool operator ==(GamePadDPad left, GamePadDPad right)
		{
			return left.Equals(right);
		}

		// Token: 0x0600595B RID: 22875 RVA: 0x000F2840 File Offset: 0x000F0A40
		public static bool operator !=(GamePadDPad left, GamePadDPad right)
		{
			return !left.Equals(right);
		}

		// Token: 0x0600595C RID: 22876 RVA: 0x000F2850 File Offset: 0x000F0A50
		public override string ToString()
		{
			return string.Format("{{{0}{1}{2}{3}}}", new object[]
			{
				this.IsUp ? "U" : string.Empty,
				this.IsLeft ? "L" : string.Empty,
				this.IsDown ? "D" : string.Empty,
				this.IsRight ? "R" : string.Empty
			});
		}

		// Token: 0x0600595D RID: 22877 RVA: 0x000F28CC File Offset: 0x000F0ACC
		public override int GetHashCode()
		{
			return this.buttons.GetHashCode();
		}

		// Token: 0x0600595E RID: 22878 RVA: 0x000F28E0 File Offset: 0x000F0AE0
		public override bool Equals(object obj)
		{
			return obj is GamePadDPad && this.Equals((GamePadDPad)obj);
		}

		// Token: 0x0600595F RID: 22879 RVA: 0x000F28F8 File Offset: 0x000F0AF8
		private void SetButton(GamePadDPad.DPadButtons button, bool value)
		{
			if (value)
			{
				this.buttons |= button;
				return;
			}
			this.buttons &= ~button;
		}

		// Token: 0x06005960 RID: 22880 RVA: 0x000F2920 File Offset: 0x000F0B20
		public bool Equals(GamePadDPad other)
		{
			return this.buttons == other.buttons;
		}

		// Token: 0x0400B495 RID: 46229
		private GamePadDPad.DPadButtons buttons;

		// Token: 0x02000AFD RID: 2813
		[Flags]
		private enum DPadButtons : byte
		{
			// Token: 0x0400B497 RID: 46231
			Up = 1,
			// Token: 0x0400B498 RID: 46232
			Down = 2,
			// Token: 0x0400B499 RID: 46233
			Left = 4,
			// Token: 0x0400B49A RID: 46234
			Right = 8
		}
	}
}
