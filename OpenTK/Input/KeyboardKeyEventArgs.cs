using System;

namespace OpenTK.Input
{
	// Token: 0x02000524 RID: 1316
	public class KeyboardKeyEventArgs : EventArgs
	{
		// Token: 0x06003DB2 RID: 15794 RVA: 0x000A1E9C File Offset: 0x000A009C
		public KeyboardKeyEventArgs()
		{
		}

		// Token: 0x06003DB3 RID: 15795 RVA: 0x000A1EA4 File Offset: 0x000A00A4
		public KeyboardKeyEventArgs(KeyboardKeyEventArgs args)
		{
			this.Key = args.Key;
		}

		// Token: 0x170002A0 RID: 672
		// (get) Token: 0x06003DB4 RID: 15796 RVA: 0x000A1EB8 File Offset: 0x000A00B8
		// (set) Token: 0x06003DB5 RID: 15797 RVA: 0x000A1EC0 File Offset: 0x000A00C0
		public Key Key
		{
			get
			{
				return this.key;
			}
			internal set
			{
				this.key = value;
			}
		}

		// Token: 0x170002A1 RID: 673
		// (get) Token: 0x06003DB6 RID: 15798 RVA: 0x000A1ECC File Offset: 0x000A00CC
		[CLSCompliant(false)]
		public uint ScanCode
		{
			get
			{
				return (uint)this.Key;
			}
		}

		// Token: 0x170002A2 RID: 674
		// (get) Token: 0x06003DB7 RID: 15799 RVA: 0x000A1ED4 File Offset: 0x000A00D4
		public bool Alt
		{
			get
			{
				return this.state[Key.AltLeft] || this.state[Key.AltRight];
			}
		}

		// Token: 0x170002A3 RID: 675
		// (get) Token: 0x06003DB8 RID: 15800 RVA: 0x000A1EF4 File Offset: 0x000A00F4
		public bool Control
		{
			get
			{
				return this.state[Key.ControlLeft] || this.state[Key.ControlRight];
			}
		}

		// Token: 0x170002A4 RID: 676
		// (get) Token: 0x06003DB9 RID: 15801 RVA: 0x000A1F14 File Offset: 0x000A0114
		public bool Shift
		{
			get
			{
				return this.state[Key.ShiftLeft] || this.state[Key.ShiftRight];
			}
		}

		// Token: 0x170002A5 RID: 677
		// (get) Token: 0x06003DBA RID: 15802 RVA: 0x000A1F34 File Offset: 0x000A0134
		public KeyModifiers Modifiers
		{
			get
			{
				KeyModifiers keyModifiers = (KeyModifiers)0;
				keyModifiers |= (this.Alt ? KeyModifiers.Alt : ((KeyModifiers)0));
				keyModifiers |= (this.Control ? KeyModifiers.Control : ((KeyModifiers)0));
				return keyModifiers | (this.Shift ? KeyModifiers.Shift : ((KeyModifiers)0));
			}
		}

		// Token: 0x170002A6 RID: 678
		// (get) Token: 0x06003DBB RID: 15803 RVA: 0x000A1F74 File Offset: 0x000A0174
		// (set) Token: 0x06003DBC RID: 15804 RVA: 0x000A1F7C File Offset: 0x000A017C
		public KeyboardState Keyboard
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

		// Token: 0x170002A7 RID: 679
		// (get) Token: 0x06003DBD RID: 15805 RVA: 0x000A1F88 File Offset: 0x000A0188
		// (set) Token: 0x06003DBE RID: 15806 RVA: 0x000A1F90 File Offset: 0x000A0190
		public bool IsRepeat
		{
			get
			{
				return this.repeat;
			}
			internal set
			{
				this.repeat = value;
			}
		}

		// Token: 0x04004DCE RID: 19918
		private Key key;

		// Token: 0x04004DCF RID: 19919
		private bool repeat;

		// Token: 0x04004DD0 RID: 19920
		private KeyboardState state;
	}
}
