using System;
using OpenTK.Platform;

namespace OpenTK.Input
{
	// Token: 0x02000510 RID: 1296
	public static class Keyboard
	{
		// Token: 0x06003D29 RID: 15657 RVA: 0x000A0FCC File Offset: 0x0009F1CC
		public static KeyboardState GetState()
		{
			KeyboardState state;
			lock (Keyboard.SyncRoot)
			{
				state = Keyboard.driver.GetState();
			}
			return state;
		}

		// Token: 0x06003D2A RID: 15658 RVA: 0x000A100C File Offset: 0x0009F20C
		public static KeyboardState GetState(int index)
		{
			if (index < 0)
			{
				throw new ArgumentOutOfRangeException("index");
			}
			KeyboardState state;
			lock (Keyboard.SyncRoot)
			{
				state = Keyboard.driver.GetState(index);
			}
			return state;
		}

		// Token: 0x04004CF4 RID: 19700
		private static readonly IKeyboardDriver2 driver = Factory.Default.CreateKeyboardDriver();

		// Token: 0x04004CF5 RID: 19701
		private static readonly object SyncRoot = new object();
	}
}
