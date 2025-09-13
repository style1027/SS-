using System;
using System.Collections.Generic;
using System.Linq;
using Engine;

namespace Game
{
	// Token: 0x02000164 RID: 356
	public class FavoriteServerManager
	{
		// Token: 0x06000789 RID: 1929 RVA: 0x0002D75C File Offset: 0x0002B95C
		public static void SaveFavoriteServers(List<SimpleServer> servers)
		{
			try
			{
				List<SimpleServer> favoriteServers = (from s in servers
				where s.IsFavorite
				select s).ToList<SimpleServer>();
				List<string> favoriteData = new List<string>();
				foreach (SimpleServer server in favoriteServers)
				{
					string serverJson = string.Concat(new string[]
					{
						"{\"name\":\"",
						server.Name.Replace("\"", "\\\""),
						"\",\"address\":\"",
						server.Address,
						"\"}"
					});
					favoriteData.Add(serverJson);
				}
				string favoriteServersJson = "[" + string.Join(",", favoriteData) + "]";
				ModsManager.SetConfig("NewNetPlayScreen_FavoriteServers", favoriteServersJson);
				Log.Information(string.Format("已保存 {0} 个收藏服务器", favoriteServers.Count));
			}
			catch (Exception ex)
			{
				Log.Error("保存收藏服务器失败: " + ex.Message);
			}
		}

		// Token: 0x0600078A RID: 1930 RVA: 0x0002D890 File Offset: 0x0002BA90
		public static List<SimpleServer> LoadFavoriteServers()
		{
			List<SimpleServer> favoriteServers = new List<SimpleServer>();
			try
			{
				string favoriteServersJson;
				if (ModsManager.Configs.TryGetValue("NewNetPlayScreen_FavoriteServers", out favoriteServersJson) && !string.IsNullOrEmpty(favoriteServersJson))
				{
					List<Tuple<string, string>> favoriteConfigs = ServerConfigParser.ParseFavoriteServersJson(favoriteServersJson);
					foreach (Tuple<string, string> config in favoriteConfigs)
					{
						if (config != null)
						{
							SimpleServer server = SimpleServer.Create(config.Item1, config.Item2, true);
							favoriteServers.Add(server);
							Log.Information(string.Concat(new string[]
							{
								"加载收藏服务器: ",
								server.Name,
								" (",
								server.Address,
								")"
							}));
						}
					}
					Log.Information(string.Format("已加载 {0} 个收藏服务器", favoriteConfigs.Count));
				}
			}
			catch (Exception ex)
			{
				Log.Error("加载收藏服务器失败: " + ex.Message);
			}
			return favoriteServers;
		}

		// Token: 0x0600078B RID: 1931 RVA: 0x0002D9A8 File Offset: 0x0002BBA8
		public static bool AddToFavorites(List<SimpleServer> servers, string name, string address)
		{
			bool result;
			try
			{
				Log.Information(string.Concat(new string[]
				{
					"添加收藏服务器: ",
					name,
					" (",
					address,
					")"
				}));
				SimpleServer existingServer = servers.FirstOrDefault((SimpleServer s) => s.HasSameAddress(address));
				if (existingServer != null)
				{
					if (!existingServer.IsFavorite)
					{
						existingServer.IsFavorite = true;
						existingServer.Name = name;
						FavoriteServerManager.SaveFavoriteServers(servers);
						Log.Information("服务器 " + address + " 已添加到收藏");
						result = true;
					}
					else
					{
						Log.Warning("服务器地址 " + address + " 已在收藏列表中");
						result = false;
					}
				}
				else
				{
					SimpleServer newServer = SimpleServer.Create(name, address, true);
					servers.Insert(0, newServer);
					FavoriteServerManager.SaveFavoriteServers(servers);
					Log.Information("成功添加收藏服务器: " + name);
					result = true;
				}
			}
			catch (Exception ex)
			{
				Log.Error("添加收藏服务器失败: " + ex.Message);
				result = false;
			}
			return result;
		}

		// Token: 0x0600078C RID: 1932 RVA: 0x0002DAC4 File Offset: 0x0002BCC4
		public static bool RemoveFromFavorites(List<SimpleServer> servers, SimpleServer server)
		{
			bool result;
			try
			{
				Log.Information(string.Concat(new string[]
				{
					"移除收藏服务器: ",
					server.Name,
					" (",
					server.Address,
					")"
				}));
				server.IsFavorite = false;
				bool shouldRemoveCompletely;
				if (server.IsCloudServer)
				{
					Log.Information("云端服务器取消收藏，保留在列表中: " + server.Name);
					shouldRemoveCompletely = false;
				}
				else if (server.IsLocalDiscovered)
				{
					Log.Information("本地发现服务器取消收藏，保留在列表中: " + server.Name);
					shouldRemoveCompletely = false;
				}
				else
				{
					Log.Information("用户添加的服务器取消收藏，完全移除: " + server.Name);
					shouldRemoveCompletely = true;
				}
				if (shouldRemoveCompletely)
				{
					servers.Remove(server);
				}
				FavoriteServerManager.SaveFavoriteServers(servers);
				Log.Information("已移除收藏服务器: " + server.Name);
				result = true;
			}
			catch (Exception ex)
			{
				Log.Error("移除收藏服务器失败: " + ex.Message);
				result = false;
			}
			return result;
		}

		// Token: 0x0600078D RID: 1933 RVA: 0x0002DBC4 File Offset: 0x0002BDC4
		public static int GetFavoriteCount(List<SimpleServer> servers)
		{
			return servers.Count((SimpleServer s) => s.IsFavorite);
		}

		// Token: 0x0600078E RID: 1934 RVA: 0x0002DBEB File Offset: 0x0002BDEB
		public static List<SimpleServer> GetFavoriteServers(List<SimpleServer> servers)
		{
			return (from s in servers
			where s.IsFavorite
			select s).ToList<SimpleServer>();
		}

		// Token: 0x0600078F RID: 1935 RVA: 0x0002DC18 File Offset: 0x0002BE18
		public static bool IsFavorite(List<SimpleServer> servers, string address)
		{
			return servers.Any((SimpleServer s) => s.HasSameAddress(address) && s.IsFavorite);
		}

		// Token: 0x06000790 RID: 1936 RVA: 0x0002DC44 File Offset: 0x0002BE44
		public static void ClearAllFavorites(List<SimpleServer> servers)
		{
			try
			{
				List<SimpleServer> favoriteServers = (from s in servers
				where s.IsFavorite
				select s).ToList<SimpleServer>();
				List<SimpleServer> serversToRemove = new List<SimpleServer>();
				foreach (SimpleServer server in favoriteServers)
				{
					server.IsFavorite = false;
					if (!server.IsCloudServer && !server.IsLocalDiscovered)
					{
						serversToRemove.Add(server);
					}
				}
				foreach (SimpleServer server2 in serversToRemove)
				{
					servers.Remove(server2);
				}
				FavoriteServerManager.SaveFavoriteServers(servers);
				Log.Information(string.Format("已清除所有收藏服务器，移除 {0} 个用户添加的服务器", serversToRemove.Count));
			}
			catch (Exception ex)
			{
				Log.Error("清除收藏服务器失败: " + ex.Message);
			}
		}

		// Token: 0x04000388 RID: 904
		private const string FAVORITE_SERVERS_CONFIG_KEY = "NewNetPlayScreen_FavoriteServers";
	}
}
