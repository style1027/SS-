using System;
using System.Net;
using Game.NetWork;

namespace Game
{
	// Token: 0x02000144 RID: 324
	public static class AutoEnterServer
	{
		// Token: 0x06000652 RID: 1618 RVA: 0x000249B8 File Offset: 0x00022BB8
		public static void EnterServer()
		{
			if (ScreensManager.CurrentScreen.GetType().FullName.Contains("MainMenuScreen"))
			{
				if (SettingsManager.WillEnterServer != string.Empty)
				{
					DialogsManager.HideAllDialogs();
					IPEndPoint ep;
					CommonLib.Resolve(SettingsManager.WillEnterServer, out ep);
					ScreensManager.SwitchScreen("GameLoading", new object[]
					{
						null,
						null,
						ep,
						SettingsManager.WillEnterServerPwd
					});
					SettingsManager.WillEnterServer = string.Empty;
					SettingsManager.WillEnterServerPwd = string.Empty;
					SettingsManager.SaveSettings();
				}
				ScreensManager.OnEnterScreen -= AutoEnterServer.EnterServer;
			}
		}
	}
}
