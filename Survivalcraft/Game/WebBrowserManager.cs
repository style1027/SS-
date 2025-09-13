using System;
using System.Diagnostics;
using Engine;

namespace Game
{
	// Token: 0x020003A9 RID: 937
	public static class WebBrowserManager
	{
		// Token: 0x06001EE4 RID: 7908 RVA: 0x0011925C File Offset: 0x0011745C
		public static void LaunchBrowser(string url)
		{
			AnalyticsManager.LogEvent("[WebBrowserManager] Launching browser", new AnalyticsParameter[]
			{
				new AnalyticsParameter("Url", url)
			});
			if (!url.Contains("://"))
			{
				url = "http://" + url;
			}
			try
			{
				Process.Start(url);
			}
			catch (Exception ex)
			{
				Log.Error(string.Format("Error launching web browser with URL \"{0}\". Reason: {1}", new object[]
				{
					url,
					ex.Message
				}));
			}
		}
	}
}
