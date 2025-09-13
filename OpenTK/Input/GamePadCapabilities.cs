using System;

namespace OpenTK.Input
{
	// Token: 0x02000AFB RID: 2811
	public struct GamePadCapabilities : IEquatable<GamePadCapabilities>
	{
		// Token: 0x0600592C RID: 22828 RVA: 0x000F249C File Offset: 0x000F069C
		internal GamePadCapabilities(GamePadType type, GamePadAxes axes, Buttons buttons, bool is_connected)
		{
			this = default(GamePadCapabilities);
			this.gamepad_type = (byte)type;
			this.axes = axes;
			this.buttons = buttons;
			this.is_connected = is_connected;
		}

		// Token: 0x17000452 RID: 1106
		// (get) Token: 0x0600592D RID: 22829 RVA: 0x000F24C4 File Offset: 0x000F06C4
		public GamePadType GamePadType
		{
			get
			{
				return (GamePadType)this.gamepad_type;
			}
		}

		// Token: 0x17000453 RID: 1107
		// (get) Token: 0x0600592E RID: 22830 RVA: 0x000F24CC File Offset: 0x000F06CC
		public bool HasDPadUpButton
		{
			get
			{
				return (this.buttons & Buttons.DPadUp) != (Buttons)0;
			}
		}

		// Token: 0x17000454 RID: 1108
		// (get) Token: 0x0600592F RID: 22831 RVA: 0x000F24DC File Offset: 0x000F06DC
		public bool HasDPadDownButton
		{
			get
			{
				return (this.buttons & Buttons.DPadDown) != (Buttons)0;
			}
		}

		// Token: 0x17000455 RID: 1109
		// (get) Token: 0x06005930 RID: 22832 RVA: 0x000F24EC File Offset: 0x000F06EC
		public bool HasDPadLeftButton
		{
			get
			{
				return (this.buttons & Buttons.DPadLeft) != (Buttons)0;
			}
		}

		// Token: 0x17000456 RID: 1110
		// (get) Token: 0x06005931 RID: 22833 RVA: 0x000F24FC File Offset: 0x000F06FC
		public bool HasDPadRightButton
		{
			get
			{
				return (this.buttons & Buttons.DPadRight) != (Buttons)0;
			}
		}

		// Token: 0x17000457 RID: 1111
		// (get) Token: 0x06005932 RID: 22834 RVA: 0x000F250C File Offset: 0x000F070C
		public bool HasAButton
		{
			get
			{
				return (this.buttons & Buttons.A) != (Buttons)0;
			}
		}

		// Token: 0x17000458 RID: 1112
		// (get) Token: 0x06005933 RID: 22835 RVA: 0x000F2520 File Offset: 0x000F0720
		public bool HasBButton
		{
			get
			{
				return (this.buttons & Buttons.B) != (Buttons)0;
			}
		}

		// Token: 0x17000459 RID: 1113
		// (get) Token: 0x06005934 RID: 22836 RVA: 0x000F2534 File Offset: 0x000F0734
		public bool HasXButton
		{
			get
			{
				return (this.buttons & Buttons.X) != (Buttons)0;
			}
		}

		// Token: 0x1700045A RID: 1114
		// (get) Token: 0x06005935 RID: 22837 RVA: 0x000F2548 File Offset: 0x000F0748
		public bool HasYButton
		{
			get
			{
				return (this.buttons & Buttons.Y) != (Buttons)0;
			}
		}

		// Token: 0x1700045B RID: 1115
		// (get) Token: 0x06005936 RID: 22838 RVA: 0x000F255C File Offset: 0x000F075C
		public bool HasLeftStickButton
		{
			get
			{
				return (this.buttons & Buttons.LeftStick) != (Buttons)0;
			}
		}

		// Token: 0x1700045C RID: 1116
		// (get) Token: 0x06005937 RID: 22839 RVA: 0x000F2570 File Offset: 0x000F0770
		public bool HasRightStickButton
		{
			get
			{
				return (this.buttons & Buttons.RightStick) != (Buttons)0;
			}
		}

		// Token: 0x1700045D RID: 1117
		// (get) Token: 0x06005938 RID: 22840 RVA: 0x000F2584 File Offset: 0x000F0784
		public bool HasLeftShoulderButton
		{
			get
			{
				return (this.buttons & Buttons.LeftShoulder) != (Buttons)0;
			}
		}

		// Token: 0x1700045E RID: 1118
		// (get) Token: 0x06005939 RID: 22841 RVA: 0x000F2598 File Offset: 0x000F0798
		public bool HasRightShoulderButton
		{
			get
			{
				return (this.buttons & Buttons.RightShoulder) != (Buttons)0;
			}
		}

		// Token: 0x1700045F RID: 1119
		// (get) Token: 0x0600593A RID: 22842 RVA: 0x000F25AC File Offset: 0x000F07AC
		public bool HasBackButton
		{
			get
			{
				return (this.buttons & Buttons.Back) != (Buttons)0;
			}
		}

		// Token: 0x17000460 RID: 1120
		// (get) Token: 0x0600593B RID: 22843 RVA: 0x000F25C0 File Offset: 0x000F07C0
		public bool HasBigButton
		{
			get
			{
				return (this.buttons & Buttons.Home) != (Buttons)0;
			}
		}

		// Token: 0x17000461 RID: 1121
		// (get) Token: 0x0600593C RID: 22844 RVA: 0x000F25D4 File Offset: 0x000F07D4
		public bool HasStartButton
		{
			get
			{
				return (this.buttons & Buttons.Start) != (Buttons)0;
			}
		}

		// Token: 0x17000462 RID: 1122
		// (get) Token: 0x0600593D RID: 22845 RVA: 0x000F25E8 File Offset: 0x000F07E8
		public bool HasLeftXThumbStick
		{
			get
			{
				return (byte)(this.axes & GamePadAxes.LeftX) != 0;
			}
		}

		// Token: 0x17000463 RID: 1123
		// (get) Token: 0x0600593E RID: 22846 RVA: 0x000F25FC File Offset: 0x000F07FC
		public bool HasLeftYThumbStick
		{
			get
			{
				return (byte)(this.axes & GamePadAxes.LeftY) != 0;
			}
		}

		// Token: 0x17000464 RID: 1124
		// (get) Token: 0x0600593F RID: 22847 RVA: 0x000F2610 File Offset: 0x000F0810
		public bool HasRightXThumbStick
		{
			get
			{
				return (byte)(this.axes & GamePadAxes.RightX) != 0;
			}
		}

		// Token: 0x17000465 RID: 1125
		// (get) Token: 0x06005940 RID: 22848 RVA: 0x000F2624 File Offset: 0x000F0824
		public bool HasRightYThumbStick
		{
			get
			{
				return (byte)(this.axes & GamePadAxes.RightY) != 0;
			}
		}

		// Token: 0x17000466 RID: 1126
		// (get) Token: 0x06005941 RID: 22849 RVA: 0x000F2638 File Offset: 0x000F0838
		public bool HasLeftTrigger
		{
			get
			{
				return (byte)(this.axes & GamePadAxes.LeftTrigger) != 0;
			}
		}

		// Token: 0x17000467 RID: 1127
		// (get) Token: 0x06005942 RID: 22850 RVA: 0x000F264C File Offset: 0x000F084C
		public bool HasRightTrigger
		{
			get
			{
				return (byte)(this.axes & GamePadAxes.RightTrigger) != 0;
			}
		}

		// Token: 0x17000468 RID: 1128
		// (get) Token: 0x06005943 RID: 22851 RVA: 0x000F2660 File Offset: 0x000F0860
		public bool HasLeftVibrationMotor
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000469 RID: 1129
		// (get) Token: 0x06005944 RID: 22852 RVA: 0x000F2664 File Offset: 0x000F0864
		public bool HasRightVibrationMotor
		{
			get
			{
				return false;
			}
		}

		// Token: 0x1700046A RID: 1130
		// (get) Token: 0x06005945 RID: 22853 RVA: 0x000F2668 File Offset: 0x000F0868
		public bool HasVoiceSupport
		{
			get
			{
				return false;
			}
		}

		// Token: 0x1700046B RID: 1131
		// (get) Token: 0x06005946 RID: 22854 RVA: 0x000F266C File Offset: 0x000F086C
		public bool IsConnected
		{
			get
			{
				return this.is_connected;
			}
		}

		// Token: 0x06005947 RID: 22855 RVA: 0x000F2674 File Offset: 0x000F0874
		public static bool operator ==(GamePadCapabilities left, GamePadCapabilities right)
		{
			return left.Equals(right);
		}

		// Token: 0x06005948 RID: 22856 RVA: 0x000F2680 File Offset: 0x000F0880
		public static bool operator !=(GamePadCapabilities left, GamePadCapabilities right)
		{
			return !left.Equals(right);
		}

		// Token: 0x06005949 RID: 22857 RVA: 0x000F2690 File Offset: 0x000F0890
		public override string ToString()
		{
			return string.Format("{{Type: {0}; Axes: {1}; Buttons: {2}; Connected: {3}}}", new object[]
			{
				this.GamePadType,
				Convert.ToString((int)this.axes, 2),
				Convert.ToString((int)this.buttons, 2),
				this.IsConnected
			});
		}

		// Token: 0x0600594A RID: 22858 RVA: 0x000F26EC File Offset: 0x000F08EC
		public override int GetHashCode()
		{
			return this.buttons.GetHashCode() ^ this.is_connected.GetHashCode() ^ this.gamepad_type.GetHashCode();
		}

		// Token: 0x0600594B RID: 22859 RVA: 0x000F2718 File Offset: 0x000F0918
		public override bool Equals(object obj)
		{
			return obj is GamePadCapabilities && this.Equals((GamePadCapabilities)obj);
		}

		// Token: 0x0600594C RID: 22860 RVA: 0x000F2730 File Offset: 0x000F0930
		public bool Equals(GamePadCapabilities other)
		{
			return this.buttons == other.buttons && this.is_connected == other.is_connected && this.gamepad_type == other.gamepad_type;
		}

		// Token: 0x0400B491 RID: 46225
		private Buttons buttons;

		// Token: 0x0400B492 RID: 46226
		private GamePadAxes axes;

		// Token: 0x0400B493 RID: 46227
		private byte gamepad_type;

		// Token: 0x0400B494 RID: 46228
		private bool is_connected;
	}
}
