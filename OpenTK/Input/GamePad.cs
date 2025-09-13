using System;
using OpenTK.Platform;

namespace OpenTK.Input
{
	// Token: 0x02000511 RID: 1297
	public sealed class GamePad
	{
		// Token: 0x06003D2C RID: 15660 RVA: 0x000A1078 File Offset: 0x0009F278
		private GamePad()
		{
		}

		// Token: 0x06003D2D RID: 15661 RVA: 0x000A1080 File Offset: 0x0009F280
		public static GamePadCapabilities GetCapabilities(int index)
		{
			if (index < 0)
			{
				throw new IndexOutOfRangeException();
			}
			return GamePad.driver.GetCapabilities(index);
		}

		// Token: 0x06003D2E RID: 15662 RVA: 0x000A1098 File Offset: 0x0009F298
		public static GamePadState GetState(int index)
		{
			return GamePad.driver.GetState(index);
		}

		// Token: 0x06003D2F RID: 15663 RVA: 0x000A10A8 File Offset: 0x0009F2A8
		public static bool SetVibration(int index, float left, float right)
		{
			return GamePad.driver.SetVibration(index, left, right);
		}

		// Token: 0x04004CF6 RID: 19702
		internal const int MaxAxisCount = 10;

		// Token: 0x04004CF7 RID: 19703
		internal const int MaxDPadCount = 2;

		// Token: 0x04004CF8 RID: 19704
		private static readonly IGamePadDriver driver = Factory.Default.CreateGamePadDriver();
	}
}
