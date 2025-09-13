using System;

namespace OpenTK.Input
{
	// Token: 0x02000519 RID: 1305
	public sealed class KeyboardDevice : IInputDevice
	{
		// Token: 0x06003D5C RID: 15708 RVA: 0x000A15A4 File Offset: 0x0009F7A4
		internal KeyboardDevice()
		{
		}

		// Token: 0x17000284 RID: 644
		public bool this[Key key]
		{
			get
			{
				return this.state[key];
			}
		}

		// Token: 0x17000285 RID: 645
		[CLSCompliant(false)]
		public bool this[uint scancode]
		{
			get
			{
				return scancode < 131U && this.state[(Key)scancode];
			}
		}

		// Token: 0x17000286 RID: 646
		// (get) Token: 0x06003D5F RID: 15711 RVA: 0x000A1628 File Offset: 0x0009F828
		// (set) Token: 0x06003D60 RID: 15712 RVA: 0x000A1630 File Offset: 0x0009F830
		public int NumberOfKeys
		{
			get
			{
				return this.numKeys;
			}
			internal set
			{
				this.numKeys = value;
			}
		}

		// Token: 0x17000287 RID: 647
		// (get) Token: 0x06003D61 RID: 15713 RVA: 0x000A163C File Offset: 0x0009F83C
		// (set) Token: 0x06003D62 RID: 15714 RVA: 0x000A1644 File Offset: 0x0009F844
		public int NumberOfFunctionKeys
		{
			get
			{
				return this.numFKeys;
			}
			internal set
			{
				this.numFKeys = value;
			}
		}

		// Token: 0x17000288 RID: 648
		// (get) Token: 0x06003D63 RID: 15715 RVA: 0x000A1650 File Offset: 0x0009F850
		// (set) Token: 0x06003D64 RID: 15716 RVA: 0x000A1658 File Offset: 0x0009F858
		public int NumberOfLeds
		{
			get
			{
				return this.numLeds;
			}
			internal set
			{
				this.numLeds = value;
			}
		}

		// Token: 0x17000289 RID: 649
		// (get) Token: 0x06003D65 RID: 15717 RVA: 0x000A1664 File Offset: 0x0009F864
		// (set) Token: 0x06003D66 RID: 15718 RVA: 0x000A166C File Offset: 0x0009F86C
		public IntPtr DeviceID
		{
			get
			{
				return this.devID;
			}
			internal set
			{
				this.devID = value;
			}
		}

		// Token: 0x1700028A RID: 650
		// (get) Token: 0x06003D67 RID: 15719 RVA: 0x000A1678 File Offset: 0x0009F878
		// (set) Token: 0x06003D68 RID: 15720 RVA: 0x000A1680 File Offset: 0x0009F880
		public bool KeyRepeat
		{
			get
			{
				return this.repeat;
			}
			set
			{
				this.repeat = value;
			}
		}

		// Token: 0x1400004B RID: 75
		// (add) Token: 0x06003D69 RID: 15721 RVA: 0x000A168C File Offset: 0x0009F88C
		// (remove) Token: 0x06003D6A RID: 15722 RVA: 0x000A16C4 File Offset: 0x0009F8C4
		public event EventHandler<KeyboardKeyEventArgs> KeyDown = delegate(object param0, KeyboardKeyEventArgs param1)
		{
		};

		// Token: 0x1400004C RID: 76
		// (add) Token: 0x06003D6B RID: 15723 RVA: 0x000A16FC File Offset: 0x0009F8FC
		// (remove) Token: 0x06003D6C RID: 15724 RVA: 0x000A1734 File Offset: 0x0009F934
		public event EventHandler<KeyboardKeyEventArgs> KeyUp = delegate(object param0, KeyboardKeyEventArgs param1)
		{
		};

		// Token: 0x1700028B RID: 651
		// (get) Token: 0x06003D6D RID: 15725 RVA: 0x000A176C File Offset: 0x0009F96C
		// (set) Token: 0x06003D6E RID: 15726 RVA: 0x000A1774 File Offset: 0x0009F974
		public string Description
		{
			get
			{
				return this.description;
			}
			internal set
			{
				this.description = value;
			}
		}

		// Token: 0x1700028C RID: 652
		// (get) Token: 0x06003D6F RID: 15727 RVA: 0x000A1780 File Offset: 0x0009F980
		public InputDeviceType DeviceType
		{
			get
			{
				return InputDeviceType.Keyboard;
			}
		}

		// Token: 0x06003D70 RID: 15728 RVA: 0x000A1784 File Offset: 0x0009F984
		public override int GetHashCode()
		{
			return this.numKeys ^ this.numFKeys ^ this.numLeds ^ this.devID.GetHashCode() ^ this.description.GetHashCode();
		}

		// Token: 0x06003D71 RID: 15729 RVA: 0x000A17B8 File Offset: 0x0009F9B8
		public override string ToString()
		{
			return string.Format("ID: {0} ({1}). Keys: {2}, Function keys: {3}, Leds: {4}", new object[]
			{
				this.DeviceID,
				this.Description,
				this.NumberOfKeys,
				this.NumberOfFunctionKeys,
				this.NumberOfLeds
			});
		}

		// Token: 0x06003D72 RID: 15730 RVA: 0x000A1818 File Offset: 0x0009FA18
		internal void HandleKeyDown(object sender, KeyboardKeyEventArgs e)
		{
			this.state = e.Keyboard;
			this.KeyDown(this, e);
		}

		// Token: 0x06003D73 RID: 15731 RVA: 0x000A1834 File Offset: 0x0009FA34
		internal void HandleKeyUp(object sender, KeyboardKeyEventArgs e)
		{
			this.state = e.Keyboard;
			this.KeyUp(this, e);
		}

		// Token: 0x04004D9C RID: 19868
		private string description;

		// Token: 0x04004D9D RID: 19869
		private int numKeys;

		// Token: 0x04004D9E RID: 19870
		private int numFKeys;

		// Token: 0x04004D9F RID: 19871
		private int numLeds;

		// Token: 0x04004DA0 RID: 19872
		private IntPtr devID;

		// Token: 0x04004DA1 RID: 19873
		private bool repeat;

		// Token: 0x04004DA2 RID: 19874
		private KeyboardState state;
	}
}
