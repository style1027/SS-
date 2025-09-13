using System;
using System.Diagnostics;
using System.Linq;

namespace Game
{
	// Token: 0x02000148 RID: 328
	public class GameRestarter
	{
		// Token: 0x14000001 RID: 1
		// (add) Token: 0x06000661 RID: 1633 RVA: 0x00025C30 File Offset: 0x00023E30
		// (remove) Token: 0x06000662 RID: 1634 RVA: 0x00025C64 File Offset: 0x00023E64
		public static event Action OnRestartAppRequested;

		// Token: 0x06000663 RID: 1635 RVA: 0x00025C98 File Offset: 0x00023E98
		public static void RestartGame()
		{
			string appPath = Process.GetCurrentProcess().MainModule.FileName;
			Process.Start(new ProcessStartInfo
			{
				FileName = appPath,
				Arguments = string.Join(" ", Environment.GetCommandLineArgs().Skip(1))
			});
			Environment.Exit(0);
		}
	}
}
