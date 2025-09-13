using System;
using System.Collections.Generic;
using System.Linq;
using Engine;

namespace Game
{
	// Token: 0x0200016B RID: 363
	public class CloudServerCacheManager
	{
		// Token: 0x17000034 RID: 52
		// (get) Token: 0x060007C1 RID: 1985 RVA: 0x0002ECC5 File Offset: 0x0002CEC5
		public List<SimpleServer> CloudServerCache
		{
			get
			{
				return this.m_cloudServerCache;
			}
		}

		// Token: 0x17000035 RID: 53
		// (get) Token: 0x060007C2 RID: 1986 RVA: 0x0002ECCD File Offset: 0x0002CECD
		public bool IsCloudServersLoaded
		{
			get
			{
				return this.m_isCloudServersLoaded;
			}
		}

		// Token: 0x060007C3 RID: 1987 RVA: 0x0002ECD8 File Offset: 0x0002CED8
		public void LoadCloudServersToCache(Action<List<SimpleServer>> onSuccess, Action<string> onError)
		{
			if (!this.m_isCloudServersLoaded)
			{
				Log.Information("开始加载云端服务器到缓存...");
				CloudServerListLoader.LoadCloudServerList(delegate(List<SimpleServer> cloudServers)
				{
					try
					{
						this.m_cloudServerCache.Clear();
						this.m_cloudServerCache.AddRange(cloudServers);
						this.m_isCloudServersLoaded = true;
						Log.Information(string.Format("云端服务器缓存加载完成，缓存 {0} 个服务器", this.m_cloudServerCache.Count));
						Action<List<SimpleServer>> onSuccess3 = onSuccess;
						if (onSuccess3 != null)
						{
							onSuccess3(this.GetCloudServersFromCache());
						}
					}
					catch (Exception ex)
					{
						Log.Error("处理云端服务器缓存失败: " + ex.Message);
						Action<string> onError2 = onError;
						if (onError2 != null)
						{
							onError2("处理缓存失败: " + ex.Message);
						}
					}
				}, delegate(string errorMessage)
				{
					Log.Warning("加载云端服务器到缓存失败: " + errorMessage);
					Action<string> onError2 = onError;
					if (onError2 == null)
					{
						return;
					}
					onError2(errorMessage);
				});
				return;
			}
			Log.Information("云端服务器缓存已存在，直接返回缓存数据");
			Action<List<SimpleServer>> onSuccess2 = onSuccess;
			if (onSuccess2 == null)
			{
				return;
			}
			onSuccess2(this.GetCloudServersFromCache());
		}

		// Token: 0x060007C4 RID: 1988 RVA: 0x0002ED50 File Offset: 0x0002CF50
		public List<SimpleServer> GetCloudServersFromCache()
		{
			List<SimpleServer> cloudServers = new List<SimpleServer>();
			foreach (SimpleServer cachedServer in this.m_cloudServerCache)
			{
				SimpleServer serverCopy = SimpleServer.Create(cachedServer.Name, cachedServer.Address, false);
				serverCopy.IsCloudServer = true;
				cloudServers.Add(serverCopy);
			}
			Log.Verbose(string.Format("从缓存返回 {0} 个云端服务器", cloudServers.Count));
			return cloudServers;
		}

		// Token: 0x060007C5 RID: 1989 RVA: 0x0002EDE0 File Offset: 0x0002CFE0
		public bool IsCloudServer(string address)
		{
			return this.m_cloudServerCache.Any((SimpleServer s) => s.HasSameAddress(address));
		}

		// Token: 0x060007C6 RID: 1990 RVA: 0x0002EE14 File Offset: 0x0002D014
		public SimpleServer GetCloudServerInfo(string address)
		{
			return this.m_cloudServerCache.FirstOrDefault((SimpleServer s) => s.HasSameAddress(address));
		}

		// Token: 0x060007C7 RID: 1991 RVA: 0x0002EE45 File Offset: 0x0002D045
		public void RefreshCloudServerCache(Action<List<SimpleServer>> onSuccess, Action<string> onError)
		{
			Log.Information("重新加载云端服务器缓存...");
			this.m_isCloudServersLoaded = false;
			this.LoadCloudServersToCache(onSuccess, onError);
		}

		// Token: 0x060007C8 RID: 1992 RVA: 0x0002EE60 File Offset: 0x0002D060
		public void ClearCache()
		{
			this.m_cloudServerCache.Clear();
			this.m_isCloudServersLoaded = false;
			Log.Information("云端服务器缓存已清空");
		}

		// Token: 0x060007C9 RID: 1993 RVA: 0x0002EE7E File Offset: 0x0002D07E
		public string GetCacheStats()
		{
			return string.Format("云端服务器缓存: {0} 个服务器, 已加载: {1}", this.m_cloudServerCache.Count, this.m_isCloudServersLoaded);
		}

		// Token: 0x060007CA RID: 1994 RVA: 0x0002EEA8 File Offset: 0x0002D0A8
		public void MergeCloudServersToMainList(List<SimpleServer> mainServerList)
		{
			if (!this.m_isCloudServersLoaded)
			{
				Log.Warning("云端服务器缓存未加载，无法合并");
				return;
			}
			int addedCount = 0;
			int updatedCount = 0;
			using (List<SimpleServer>.Enumerator enumerator = this.m_cloudServerCache.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					SimpleServer cloudServer = enumerator.Current;
					SimpleServer existingServer = mainServerList.FirstOrDefault((SimpleServer s) => s.HasSameAddress(cloudServer.Address));
					if (existingServer != null)
					{
						existingServer.Name = cloudServer.Name;
						existingServer.IsCloudServer = true;
						updatedCount++;
					}
					else
					{
						SimpleServer newCloudServer = SimpleServer.Create(cloudServer.Name, cloudServer.Address, false);
						newCloudServer.IsCloudServer = true;
						mainServerList.Add(newCloudServer);
						addedCount++;
					}
				}
			}
			Log.Information(string.Format("云端服务器合并完成: 新增 {0} 个，更新 {1} 个", addedCount, updatedCount));
		}

		// Token: 0x04000394 RID: 916
		private List<SimpleServer> m_cloudServerCache = new List<SimpleServer>();

		// Token: 0x04000395 RID: 917
		private bool m_isCloudServersLoaded;
	}
}
