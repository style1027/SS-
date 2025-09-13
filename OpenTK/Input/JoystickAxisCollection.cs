using System;

namespace OpenTK.Input
{
	// Token: 0x02000523 RID: 1315
	public sealed class JoystickAxisCollection
	{
		// Token: 0x06003DAC RID: 15788 RVA: 0x000A1E3C File Offset: 0x000A003C
		internal JoystickAxisCollection(int numAxes)
		{
			if (numAxes < 0)
			{
				throw new ArgumentOutOfRangeException("numAxes");
			}
			this.axis_state = new float[numAxes];
		}

		// Token: 0x1700029D RID: 669
		public float this[int index]
		{
			get
			{
				return this.axis_state[index];
			}
			internal set
			{
				this.axis_state[index] = value;
			}
		}

		// Token: 0x1700029E RID: 670
		public float this[JoystickAxis axis]
		{
			get
			{
				return this.axis_state[(int)axis];
			}
			internal set
			{
				this.axis_state[(int)axis] = value;
			}
		}

		// Token: 0x1700029F RID: 671
		// (get) Token: 0x06003DB1 RID: 15793 RVA: 0x000A1E90 File Offset: 0x000A0090
		public int Count
		{
			get
			{
				return this.axis_state.Length;
			}
		}

		// Token: 0x04004DCD RID: 19917
		private float[] axis_state;
	}
}
