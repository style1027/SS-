using System;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;

namespace Game
{
	// Token: 0x02000149 RID: 329
	public static class GameUpdateHelper
	{
		// Token: 0x06000665 RID: 1637 RVA: 0x00025CF2 File Offset: 0x00023EF2
		public static void CheckGameUpdate()
		{
			if (SettingsManager.RejectedUpdateCount >= 3)
			{
				return;
			}
			GameUpdateHelper.CheckForUpdatesAsync();
		}

		// Token: 0x06000666 RID: 1638 RVA: 0x00025D04 File Offset: 0x00023F04
		private static Task CheckForUpdatesAsync()
		{
			GameUpdateHelper.<CheckForUpdatesAsync>d__1 <CheckForUpdatesAsync>d__;
			<CheckForUpdatesAsync>d__.<>t__builder = AsyncTaskMethodBuilder.Create();
			<CheckForUpdatesAsync>d__.<>1__state = -1;
			<CheckForUpdatesAsync>d__.<>t__builder.Start<GameUpdateHelper.<CheckForUpdatesAsync>d__1>(ref <CheckForUpdatesAsync>d__);
			return <CheckForUpdatesAsync>d__.<>t__builder.Task;
		}
	}
}
