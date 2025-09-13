using System;

namespace OpenTK.Input
{
	// Token: 0x02000522 RID: 1314
	public sealed class JoystickButtonCollection
	{
		// Token: 0x06003DA6 RID: 15782 RVA: 0x000A1DDC File Offset: 0x0009FFDC
		internal JoystickButtonCollection(int numButtons)
		{
			if (numButtons < 0)
			{
				throw new ArgumentOutOfRangeException("numButtons");
			}
			this.button_state = new bool[numButtons];
		}

		// Token: 0x1700029A RID: 666
		public bool this[int index]
		{
			get
			{
				return this.button_state[index];
			}
			internal set
			{
				this.button_state[index] = value;
			}
		}

		// Token: 0x1700029B RID: 667
		public bool this[JoystickButton button]
		{
			get
			{
				return this.button_state[(int)button];
			}
			internal set
			{
				this.button_state[(int)button] = value;
			}
		}

		// Token: 0x1700029C RID: 668
		// (get) Token: 0x06003DAB RID: 15787 RVA: 0x000A1E30 File Offset: 0x000A0030
		public int Count
		{
			get
			{
				return this.button_state.Length;
			}
		}

		// Token: 0x04004DCC RID: 19916
		private bool[] button_state;
	}
}
