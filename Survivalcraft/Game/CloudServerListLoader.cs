using System;
using System.Collections.Generic;
using System.IO;
using Engine;
using Newtonsoft.Json;

namespace Game
{
	// Token: 0x02000169 RID: 361
	public static class CloudServerListLoader
	{
		// Token: 0x060007AD RID: 1965 RVA: 0x0002E80C File Offset: 0x0002CA0C
		public static void LoadCloudServerList(Action<List<SimpleServer>> onSuccess, Action<string> onError)
		{
			if (!CloudServerConfig.IsCloudServerEnabled)
			{
				Log.Information("云端服务器列表已禁用");
				if (onSuccess != null)
				{
					onSuccess(new List<SimpleServer>());
				}
				return;
			}
			string selectedUrl = CloudServerConfig.GetSelectedServerUrl();
			Log.Information("从云端加载服务器列表: " + selectedUrl);
			CloudServerListLoader.LoadFromUrl(selectedUrl, onSuccess, onError);
		}

		// Token: 0x060007AE RID: 1966 RVA: 0x0002E858 File Offset: 0x0002CA58
		private static void LoadFromUrl(string url, Action<List<SimpleServer>> onSuccess, Action<string> onError)
		{
			Log.Information("从云端加载服务器列表: " + url);
			try
			{
				WebManager.Get(url, null, null, new CancellableProgress(), delegate(byte[] data)
				{
					try
					{
						StreamReader streamReader = new StreamReader(new MemoryStream(data)
						{
							Position = 0L
						});
						string jsonContent = streamReader.ReadToEnd();
						Log.Information(string.Format("收到云端服务器数据: {0} 字符", jsonContent.Length));
						List<CloudServerListLoader.CloudServerInfo> cloudServers = JsonConvert.DeserializeObject<List<CloudServerListLoader.CloudServerInfo>>(jsonContent);
						if (cloudServers != null && cloudServers.Count > 0)
						{
							List<SimpleServer> servers = CloudServerListLoader.ConvertToSimpleServers(cloudServers);
							Log.Information(string.Format("成功解析 {0} 个云端服务器", servers.Count));
							Action<List<SimpleServer>> onSuccess2 = onSuccess;
							if (onSuccess2 != null)
							{
								onSuccess2(servers);
							}
						}
						else
						{
							Log.Warning("云端 API 返回空的服务器列表");
							Action<string> onError3 = onError;
							if (onError3 != null)
							{
								onError3("云端服务器列表为空");
							}
						}
					}
					catch (Exception ex2)
					{
						Log.Error("解析云端服务器数据失败: " + ex2.Message);
						Action<string> onError4 = onError;
						if (onError4 != null)
						{
							onError4("解析服务器数据失败: " + ex2.Message);
						}
					}
				}, delegate(Exception exp)
				{
					Log.Warning("从 " + url + " 加载失败: " + exp.Message);
					Action<string> onError3 = onError;
					if (onError3 == null)
					{
						return;
					}
					onError3("加载失败: " + exp.Message);
				});
			}
			catch (Exception ex)
			{
				Log.Error("请求云端服务器列表失败: " + ex.Message);
				Action<string> onError2 = onError;
				if (onError2 != null)
				{
					onError2("请求失败: " + ex.Message);
				}
			}
		}

		// Token: 0x060007AF RID: 1967 RVA: 0x0002E90C File Offset: 0x0002CB0C
		private static List<SimpleServer> ConvertToSimpleServers(List<CloudServerListLoader.CloudServerInfo> cloudServers)
		{
			List<SimpleServer> servers = new List<SimpleServer>();
			foreach (CloudServerListLoader.CloudServerInfo cloudServer in cloudServers)
			{
				try
				{
					SimpleServer server = SimpleServer.Create(cloudServer.Name, cloudServer.Address, false);
					server.IsCloudServer = true;
					servers.Add(server);
					Log.Verbose(string.Concat(new string[]
					{
						"转换云端服务器: ",
						server.Name,
						" (",
						server.Address,
						")"
					}));
				}
				catch (Exception ex)
				{
					Log.Warning("转换云端服务器失败: " + cloudServer.Name + ", 错误: " + ex.Message);
				}
			}
			return servers;
		}

		// Token: 0x0200053C RID: 1340
		public class CloudServerInfo
		{
			// Token: 0x170007AD RID: 1965
			// (get) Token: 0x06002BF2 RID: 11250 RVA: 0x00159C13 File Offset: 0x00157E13
			// (set) Token: 0x06002BF3 RID: 11251 RVA: 0x00159C1B File Offset: 0x00157E1B
			[JsonProperty("name")]
			public string Name { get; set; }

			// Token: 0x170007AE RID: 1966
			// (get) Token: 0x06002BF4 RID: 11252 RVA: 0x00159C24 File Offset: 0x00157E24
			// (set) Token: 0x06002BF5 RID: 11253 RVA: 0x00159C2C File Offset: 0x00157E2C
			[JsonProperty("address")]
			public string Address { get; set; }
		}
	}
}
