using System;
using Engine;

namespace Game
{
	// Token: 0x0200016A RID: 362
	public static class CloudServerConfig
	{
		// Token: 0x17000030 RID: 48
		// (get) Token: 0x060007B0 RID: 1968 RVA: 0x0002E9F0 File Offset: 0x0002CBF0
		// (set) Token: 0x060007B1 RID: 1969 RVA: 0x0002E9F7 File Offset: 0x0002CBF7
		public static bool IsCloudServerEnabled { get; set; } = true;

		// Token: 0x17000031 RID: 49
		// (get) Token: 0x060007B2 RID: 1970 RVA: 0x0002E9FF File Offset: 0x0002CBFF
		// (set) Token: 0x060007B3 RID: 1971 RVA: 0x0002EA06 File Offset: 0x0002CC06
		public static int RequestTimeoutMs { get; set; } = 10000;

		// Token: 0x17000032 RID: 50
		// (get) Token: 0x060007B4 RID: 1972 RVA: 0x0002EA0E File Offset: 0x0002CC0E
		// (set) Token: 0x060007B5 RID: 1973 RVA: 0x0002EA15 File Offset: 0x0002CC15
		public static int QuickTestTimeoutMs { get; set; } = 3000;

		// Token: 0x17000033 RID: 51
		// (get) Token: 0x060007B6 RID: 1974 RVA: 0x0002EA1D File Offset: 0x0002CC1D
		// (set) Token: 0x060007B7 RID: 1975 RVA: 0x0002EA24 File Offset: 0x0002CC24
		public static bool ShowCloudErrorMessages { get; set; } = false;

		// Token: 0x060007B8 RID: 1976 RVA: 0x0002EA2C File Offset: 0x0002CC2C
		public static string[] GetAllApiUrls()
		{
			return new string[]
			{
				CloudServerConfig.CloudApiBaseUrl,
				CloudServerConfig.CloudApiBackupUrls
			};
		}

		// Token: 0x060007B9 RID: 1977 RVA: 0x0002EA44 File Offset: 0x0002CC44
		public static string GetSelectedApiUrl()
		{
			return CloudServerConfig._selectedApiUrl ?? CloudServerConfig.CloudApiBaseUrl;
		}

		// Token: 0x060007BA RID: 1978 RVA: 0x0002EA54 File Offset: 0x0002CC54
		public static string GetSelectedServerUrl()
		{
			return CloudServerConfig.GetSelectedApiUrl() + "/servers";
		}

		// Token: 0x060007BB RID: 1979 RVA: 0x0002EA65 File Offset: 0x0002CC65
		public static string[] GetAllServerUrls()
		{
			return Array.ConvertAll<string, string>(CloudServerConfig.GetAllApiUrls(), (string apiUrl) => apiUrl + "/servers");
		}

		// Token: 0x060007BC RID: 1980 RVA: 0x0002EA90 File Offset: 0x0002CC90
		public static void SelectAvailableApiUrl()
		{
			if (CloudServerConfig._selectionState != 0)
			{
				return;
			}
			CloudServerConfig._selectionState = 1;
			Log.Information("开始并行选择可用的云端 API 地址...");
			string[] apiUrls = CloudServerConfig.GetAllApiUrls();
			CloudServerConfig.TestApiUrlsParallel(apiUrls);
		}

		// Token: 0x060007BD RID: 1981 RVA: 0x0002EAC4 File Offset: 0x0002CCC4
		private static void TestApiUrlsParallel(string[] urls)
		{
			if (urls.Length == 0)
			{
				CloudServerConfig._selectedApiUrl = CloudServerConfig.CloudApiBaseUrl;
				CloudServerConfig._selectionState = 2;
				Log.Warning("没有配置的 API 地址，使用默认地址: " + CloudServerConfig._selectedApiUrl);
				return;
			}
			int completedCount = 0;
			bool hasSelected = false;
			string[] urls2 = urls;
			for (int i = 0; i < urls2.Length; i++)
			{
				string url = urls2[i];
				string testUrl = url;
				Log.Verbose("并行测试 API 地址: " + testUrl);
				try
				{
					WebManager.Get(testUrl, null, null, new CancellableProgress(), delegate(byte[] data)
					{
						string[] urls4 = urls;
						lock (urls4)
						{
							if (!hasSelected)
							{
								hasSelected = true;
								CloudServerConfig._selectedApiUrl = url;
								CloudServerConfig._selectionState = 2;
								Log.Information("选择可用的云端 API 地址: " + CloudServerConfig._selectedApiUrl);
							}
						}
					}, delegate(Exception error)
					{
						Log.Verbose("API 地址测试失败: " + url + ", 错误: " + error.Message);
						string[] urls4 = urls;
						lock (urls4)
						{
							int completedCount2 = completedCount;
							completedCount = completedCount2 + 1;
							if (completedCount >= urls.Length && !hasSelected)
							{
								CloudServerConfig._selectedApiUrl = CloudServerConfig.CloudApiBaseUrl;
								CloudServerConfig._selectionState = 2;
								Log.Warning("所有云端 API 地址测试失败，使用默认地址: " + CloudServerConfig._selectedApiUrl);
							}
						}
					});
				}
				catch (Exception ex)
				{
					Log.Verbose("API 地址测试异常: " + url + ", 错误: " + ex.Message);
					string[] urls3 = urls;
					lock (urls3)
					{
						int completedCount3 = completedCount;
						completedCount = completedCount3 + 1;
						if (completedCount >= urls.Length && !hasSelected)
						{
							CloudServerConfig._selectedApiUrl = CloudServerConfig.CloudApiBaseUrl;
							CloudServerConfig._selectionState = 2;
							Log.Warning("所有云端 API 地址测试失败，使用默认地址: " + CloudServerConfig._selectedApiUrl);
						}
					}
				}
			}
		}

		// Token: 0x060007BE RID: 1982 RVA: 0x0002EC60 File Offset: 0x0002CE60
		public static bool IsApiSelectionComplete()
		{
			return CloudServerConfig._selectionState == 2;
		}

		// Token: 0x060007BF RID: 1983 RVA: 0x0002EC6A File Offset: 0x0002CE6A
		public static void ResetSelection()
		{
			CloudServerConfig._selectedApiUrl = null;
			CloudServerConfig._selectionState = 0;
		}

		// Token: 0x0400038D RID: 909
		public static string CloudApiBaseUrl = "http://sch.trk34.top:65173/api/v1";

		// Token: 0x0400038E RID: 910
		public static string CloudApiBackupUrls = "http://backup1.survivalcraft.com/api/v1";

		// Token: 0x0400038F RID: 911
		private static string _selectedApiUrl = null;

		// Token: 0x04000390 RID: 912
		private static int _selectionState = 0;
	}
}
