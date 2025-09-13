using System;

namespace Game
{
	// Token: 0x0200026A RID: 618
	public static class AnalyticsManager
	{
		// Token: 0x170002C2 RID: 706
		// (get) Token: 0x0600164C RID: 5708 RVA: 0x000D3194 File Offset: 0x000D1394
		public static string AnalyticsVersion
		{
			get
			{
				return string.Empty;
			}
		}

		// Token: 0x0600164D RID: 5709 RVA: 0x000D319B File Offset: 0x000D139B
		public static void Initialize()
		{
		}

		// Token: 0x0600164E RID: 5710 RVA: 0x000D319D File Offset: 0x000D139D
		public static void LogError(string message, Exception error)
		{
		}

		// Token: 0x0600164F RID: 5711 RVA: 0x000D319F File Offset: 0x000D139F
		public static void LogEvent(string eventName, params AnalyticsParameter[] parameters)
		{
		}
	}
}
