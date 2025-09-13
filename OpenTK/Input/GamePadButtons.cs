using System;

namespace OpenTK.Input
{
	// Token: 0x02000AFE RID: 2814
	public struct GamePadButtons : IEquatable<GamePadButtons>
	{
		// Token: 0x06005961 RID: 22881 RVA: 0x000F2934 File Offset: 0x000F0B34
		public GamePadButtons(Buttons state)
		{
			this.buttons = state;
		}

		// Token: 0x17000474 RID: 1140
		// (get) Token: 0x06005962 RID: 22882 RVA: 0x000F2940 File Offset: 0x000F0B40
		public ButtonState A
		{
			get
			{
				return this.GetButton(Buttons.A);
			}
		}

		// Token: 0x17000475 RID: 1141
		// (get) Token: 0x06005963 RID: 22883 RVA: 0x000F2950 File Offset: 0x000F0B50
		public ButtonState B
		{
			get
			{
				return this.GetButton(Buttons.B);
			}
		}

		// Token: 0x17000476 RID: 1142
		// (get) Token: 0x06005964 RID: 22884 RVA: 0x000F2960 File Offset: 0x000F0B60
		public ButtonState X
		{
			get
			{
				return this.GetButton(Buttons.X);
			}
		}

		// Token: 0x17000477 RID: 1143
		// (get) Token: 0x06005965 RID: 22885 RVA: 0x000F2970 File Offset: 0x000F0B70
		public ButtonState Y
		{
			get
			{
				return this.GetButton(Buttons.Y);
			}
		}

		// Token: 0x17000478 RID: 1144
		// (get) Token: 0x06005966 RID: 22886 RVA: 0x000F2980 File Offset: 0x000F0B80
		public ButtonState Back
		{
			get
			{
				return this.GetButton(Buttons.Back);
			}
		}

		// Token: 0x17000479 RID: 1145
		// (get) Token: 0x06005967 RID: 22887 RVA: 0x000F298C File Offset: 0x000F0B8C
		public ButtonState BigButton
		{
			get
			{
				return this.GetButton(Buttons.Home);
			}
		}

		// Token: 0x1700047A RID: 1146
		// (get) Token: 0x06005968 RID: 22888 RVA: 0x000F299C File Offset: 0x000F0B9C
		public ButtonState LeftShoulder
		{
			get
			{
				return this.GetButton(Buttons.LeftShoulder);
			}
		}

		// Token: 0x1700047B RID: 1147
		// (get) Token: 0x06005969 RID: 22889 RVA: 0x000F29AC File Offset: 0x000F0BAC
		public ButtonState LeftStick
		{
			get
			{
				return this.GetButton(Buttons.LeftStick);
			}
		}

		// Token: 0x1700047C RID: 1148
		// (get) Token: 0x0600596A RID: 22890 RVA: 0x000F29B8 File Offset: 0x000F0BB8
		public ButtonState RightShoulder
		{
			get
			{
				return this.GetButton(Buttons.RightShoulder);
			}
		}

		// Token: 0x1700047D RID: 1149
		// (get) Token: 0x0600596B RID: 22891 RVA: 0x000F29C8 File Offset: 0x000F0BC8
		public ButtonState RightStick
		{
			get
			{
				return this.GetButton(Buttons.RightStick);
			}
		}

		// Token: 0x1700047E RID: 1150
		// (get) Token: 0x0600596C RID: 22892 RVA: 0x000F29D8 File Offset: 0x000F0BD8
		public ButtonState Start
		{
			get
			{
				return this.GetButton(Buttons.Start);
			}
		}

		// Token: 0x0600596D RID: 22893 RVA: 0x000F29E4 File Offset: 0x000F0BE4
		public static bool operator ==(GamePadButtons left, GamePadButtons right)
		{
			return left.Equals(right);
		}

		// Token: 0x0600596E RID: 22894 RVA: 0x000F29F0 File Offset: 0x000F0BF0
		public static bool operator !=(GamePadButtons left, GamePadButtons right)
		{
			return !left.Equals(right);
		}

		// Token: 0x0600596F RID: 22895 RVA: 0x000F2A00 File Offset: 0x000F0C00
		public override string ToString()
		{
			return Convert.ToString((int)this.buttons, 2).PadLeft(10, '0');
		}

		// Token: 0x06005970 RID: 22896 RVA: 0x000F2A18 File Offset: 0x000F0C18
		public override int GetHashCode()
		{
			return this.buttons.GetHashCode();
		}

		// Token: 0x06005971 RID: 22897 RVA: 0x000F2A2C File Offset: 0x000F0C2C
		public override bool Equals(object obj)
		{
			return obj is GamePadButtons && this.Equals((GamePadButtons)obj);
		}

		// Token: 0x06005972 RID: 22898 RVA: 0x000F2A44 File Offset: 0x000F0C44
		public bool Equals(GamePadButtons other)
		{
			return this.buttons == other.buttons;
		}

		// Token: 0x06005973 RID: 22899 RVA: 0x000F2A58 File Offset: 0x000F0C58
		private ButtonState GetButton(Buttons b)
		{
			if ((this.buttons & b) == (Buttons)0)
			{
				return ButtonState.Released;
			}
			return ButtonState.Pressed;
		}

		// Token: 0x0400B49B RID: 46235
		private Buttons buttons;
	}
}
