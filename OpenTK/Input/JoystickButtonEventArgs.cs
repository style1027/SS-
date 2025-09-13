using System;

namespace OpenTK.Input
{
	// Token: 0x02000520 RID: 1312
	public class JoystickButtonEventArgs : EventArgs
	{
		// Token: 0x06003D9A RID: 15770 RVA: 0x000A1D40 File Offset: 0x0009FF40
		internal JoystickButtonEventArgs(JoystickButton button, bool pressed)
		{
			this.button = button;
			this.pressed = pressed;
		}

		// Token: 0x17000295 RID: 661
		// (get) Token: 0x06003D9B RID: 15771 RVA: 0x000A1D58 File Offset: 0x0009FF58
		// (set) Token: 0x06003D9C RID: 15772 RVA: 0x000A1D60 File Offset: 0x0009FF60
		public JoystickButton Button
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

		// Token: 0x17000296 RID: 662
		// (get) Token: 0x06003D9D RID: 15773 RVA: 0x000A1D6C File Offset: 0x0009FF6C
		// (set) Token: 0x06003D9E RID: 15774 RVA: 0x000A1D74 File Offset: 0x0009FF74
		public bool Pressed
		{
			get
			{
				return this.pressed;
			}
			internal set
			{
				this.pressed = value;
			}
		}

		// Token: 0x04004DC7 RID: 19911
		private JoystickButton button;

		// Token: 0x04004DC8 RID: 19912
		private bool pressed;
	}
}
