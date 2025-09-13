using System;

namespace OpenTK.Input
{
	// Token: 0x02000521 RID: 1313
	public class JoystickMoveEventArgs : JoystickEventArgs
	{
		// Token: 0x06003D9F RID: 15775 RVA: 0x000A1D80 File Offset: 0x0009FF80
		public JoystickMoveEventArgs(JoystickAxis axis, float value, float delta)
		{
			this.axis = axis;
			this.value = value;
			this.delta = delta;
		}

		// Token: 0x17000297 RID: 663
		// (get) Token: 0x06003DA0 RID: 15776 RVA: 0x000A1DA0 File Offset: 0x0009FFA0
		// (set) Token: 0x06003DA1 RID: 15777 RVA: 0x000A1DA8 File Offset: 0x0009FFA8
		public JoystickAxis Axis
		{
			get
			{
				return this.axis;
			}
			internal set
			{
				this.axis = value;
			}
		}

		// Token: 0x17000298 RID: 664
		// (get) Token: 0x06003DA2 RID: 15778 RVA: 0x000A1DB4 File Offset: 0x0009FFB4
		// (set) Token: 0x06003DA3 RID: 15779 RVA: 0x000A1DBC File Offset: 0x0009FFBC
		public float Value
		{
			get
			{
				return this.value;
			}
			internal set
			{
				this.value = value;
			}
		}

		// Token: 0x17000299 RID: 665
		// (get) Token: 0x06003DA4 RID: 15780 RVA: 0x000A1DC8 File Offset: 0x0009FFC8
		// (set) Token: 0x06003DA5 RID: 15781 RVA: 0x000A1DD0 File Offset: 0x0009FFD0
		public float Delta
		{
			get
			{
				return this.delta;
			}
			internal set
			{
				this.delta = value;
			}
		}

		// Token: 0x04004DC9 RID: 19913
		private JoystickAxis axis;

		// Token: 0x04004DCA RID: 19914
		private float value;

		// Token: 0x04004DCB RID: 19915
		private float delta;
	}
}
