using System;
using System.Collections.Generic;
using System.Linq;
using Engine;

namespace Game
{
	// Token: 0x0200016C RID: 364
	public class CloudServerManager
	{
		// Token: 0x060007CC RID: 1996 RVA: 0x0002EFB3 File Offset: 0x0002D1B3
		public CloudServerManager()
		{
			this.m_cacheManager = new CloudServerCacheManager();
			this.m_isInitialized = true;
			Log.Information("云端服务器管理器已初始化");
		}

		// Token: 0x17000036 RID: 54
		// (get) Token: 0x060007CD RID: 1997 RVA: 0x0002EFD7 File Offset: 0x0002D1D7
		public bool IsCloudServersLoaded
		{
			get
			{
				return this.m_cacheManager.IsCloudServersLoaded;
			}
		}

		// Token: 0x060007CE RID: 1998 RVA: 0x0002EFE4 File Offset: 0x0002D1E4
		public string GetCacheStats()
		{
			return this.m_cacheManager.GetCacheStats();
		}

		// Token: 0x060007CF RID: 1999 RVA: 0x0002EFF4 File Offset: 0x0002D1F4
		public void InitializeCloudServers(List<SimpleServer> mainServerList, Action onSuccess, Action<string> onError)
		{
			if (this.m_isInitialized)
			{
				Log.Information("开始初始化云端服务器...");
				this.m_cacheManager.LoadCloudServersToCache(delegate(List<SimpleServer> cloudServers)
				{
					try
					{
						this.m_cacheManager.MergeCloudServersToMainList(mainServerList);
						Log.Information(string.Format("云端服务器初始化完成，主列表现有 {0} 个服务器", mainServerList.Count));
						Log.Information(this.GetCacheStats());
						Action onSuccess2 = onSuccess;
						if (onSuccess2 != null)
						{
							onSuccess2();
						}
					}
					catch (Exception ex)
					{
						Log.Error("合并云端服务器失败: " + ex.Message);
						Action<string> onError3 = onError;
						if (onError3 != null)
						{
							onError3("合并失败: " + ex.Message);
						}
					}
				}, onError);
				return;
			}
			Action<string> onError2 = onError;
			if (onError2 == null)
			{
				return;
			}
			onError2("云端服务器管理器未初始化");
		}

		// Token: 0x060007D0 RID: 2000 RVA: 0x0002F068 File Offset: 0x0002D268
		public void RefreshCloudServers(List<SimpleServer> mainServerList, Action onSuccess, Action<string> onError)
		{
			if (this.m_isInitialized)
			{
				Log.Information("开始刷新云端服务器缓存...");
				this.m_cacheManager.RefreshCloudServerCache(delegate(List<SimpleServer> cloudServers)
				{
					try
					{
						this.m_cacheManager.MergeCloudServersToMainList(mainServerList);
						Log.Information(string.Format("云端服务器刷新完成，主列表现有 {0} 个服务器", mainServerList.Count));
						Log.Information(this.GetCacheStats());
						Action onSuccess2 = onSuccess;
						if (onSuccess2 != null)
						{
							onSuccess2();
						}
					}
					catch (Exception ex)
					{
						Log.Error("刷新云端服务器失败: " + ex.Message);
						Action<string> onError3 = onError;
						if (onError3 != null)
						{
							onError3("刷新失败: " + ex.Message);
						}
					}
				}, onError);
				return;
			}
			Action<string> onError2 = onError;
			if (onError2 == null)
			{
				return;
			}
			onError2("云端服务器管理器未初始化");
		}

		// Token: 0x060007D1 RID: 2001 RVA: 0x0002F0DC File Offset: 0x0002D2DC
		public bool IsCloudServer(string address)
		{
			return this.m_cacheManager.IsCloudServer(address);
		}

		// Token: 0x060007D2 RID: 2002 RVA: 0x0002F0EA File Offset: 0x0002D2EA
		public SimpleServer GetCloudServerInfo(string address)
		{
			return this.m_cacheManager.GetCloudServerInfo(address);
		}

		// Token: 0x060007D3 RID: 2003 RVA: 0x0002F0F8 File Offset: 0x0002D2F8
		public bool EnsureCloudServerInMainList(List<SimpleServer> mainServerList, string address)
		{
			if (!this.m_isInitialized || !this.IsCloudServer(address))
			{
				return false;
			}
			SimpleServer existingServer = mainServerList.FirstOrDefault((SimpleServer s) => s.HasSameAddress(address));
			if (existingServer != null)
			{
				existingServer.IsCloudServer = true;
				return true;
			}
			SimpleServer cloudServerInfo = this.GetCloudServerInfo(address);
			if (cloudServerInfo != null)
			{
				SimpleServer newCloudServer = SimpleServer.Create(cloudServerInfo.Name, cloudServerInfo.Address, false);
				newCloudServer.IsCloudServer = true;
				mainServerList.Add(newCloudServer);
				Log.Information(string.Concat(new string[]
				{
					"重新添加云端服务器到主列表: ",
					newCloudServer.Name,
					" (",
					newCloudServer.Address,
					")"
				}));
				return true;
			}
			return false;
		}

		// Token: 0x060007D4 RID: 2004 RVA: 0x0002F1B7 File Offset: 0x0002D3B7
		public void Dispose()
		{
			if (this.m_isInitialized)
			{
				CloudServerCacheManager cacheManager = this.m_cacheManager;
				if (cacheManager != null)
				{
					cacheManager.ClearCache();
				}
				Log.Information("云端服务器管理器已清理");
			}
		}

		// Token: 0x060007D5 RID: 2005 RVA: 0x0002F1DC File Offset: 0x0002D3DC
		public CloudServerStats GetStats()
		{
			return new CloudServerStats
			{
				CachedServerCount = this.m_cacheManager.CloudServerCache.Count,
				IsLoaded = this.IsCloudServersLoaded,
				IsInitialized = this.m_isInitialized
			};
		}

		// Token: 0x04000396 RID: 918
		private CloudServerCacheManager m_cacheManager;

		// Token: 0x04000397 RID: 919
		private bool m_isInitialized;
	}
}
