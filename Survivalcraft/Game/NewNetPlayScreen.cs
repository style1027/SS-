using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Xml.Linq;
using Engine;
using Game.NetWork;

namespace Game
{
	// Token: 0x02000160 RID: 352
	public class NewNetPlayScreen : Screen
	{
		// Token: 0x06000736 RID: 1846 RVA: 0x0002C2FC File Offset: 0x0002A4FC
		public NewNetPlayScreen()
		{
			XElement node = ContentManager.Get<XElement>("Screens/NewNetPlayScreen", null);
			base.LoadContents(this, node);
			this.m_serversListWidget = this.Children.Find<ListPanelWidget>("ServersList", true);
			this.m_createRoomButton = this.Children.Find<BevelledButtonWidget>("CreateRoom", true);
			this.m_favoriteToggleButton = this.Children.Find<BevelledButtonWidget>("FavoriteToggle", true);
			this.m_addRoomButton = this.Children.Find<BevelledButtonWidget>("AddRoom", true);
			this.m_refreshButton = this.Children.Find<BevelledButtonWidget>("Refresh", true);
			this.m_serverChecker = new ServerChecker();
			this.m_serverChecker.OnServerStatusUpdated += this.OnServerStatusUpdated;
			this.m_serversListWidget.ItemWidgetFactory = new Func<object, Widget>(this.CreateServerWidget);
			this.m_serversListWidget.ItemClicked = new Action<object>(this.OnServerClicked);
			this.m_serverListManager = new ServerListManager(this.m_serversListWidget);
			this.m_cloudServerManager = new CloudServerManager();
			this.m_lastManualRefreshTime = DateTime.MinValue;
		}

		// Token: 0x06000737 RID: 1847 RVA: 0x0002C424 File Offset: 0x0002A624
		private void InitializeServerList()
		{
			this.m_servers.Clear();
			this.m_cloudServersLoaded = false;
			this.m_serverChecker.StopAllCheckTasks();
			List<SimpleServer> favoriteServers = FavoriteServerManager.LoadFavoriteServers();
			this.m_servers.AddRange(favoriteServers);
			this.LoadCloudServerList();
			Log.Information(string.Format("已加载 {0} 个收藏服务器", favoriteServers.Count));
			this.StartBatchUpdateMode();
			if (favoriteServers.Count > 0)
			{
				this.m_serverChecker.StartServerChecking(favoriteServers);
			}
			this.StartLocalDiscovery();
		}

		// Token: 0x06000738 RID: 1848 RVA: 0x0002C4A4 File Offset: 0x0002A6A4
		private void RefreshServerStatus()
		{
			this.m_serverChecker.StopAllCheckTasks();
			Log.Information(string.Format("刷新 {0} 个服务器的状态", this.m_servers.Count));
			this.StartBatchUpdateMode();
			if (this.m_servers.Count > 0)
			{
				this.m_serverChecker.StartServerChecking(this.m_servers);
			}
			this.StartLocalDiscovery();
		}

		// Token: 0x06000739 RID: 1849 RVA: 0x0002C508 File Offset: 0x0002A708
		private void LoadCloudServerList()
		{
			if (this.m_cloudServersLoaded)
			{
				Log.Information("云端服务器列表已加载，跳过重复加载");
				return;
			}
			Log.Information("开始从云端加载服务器列表...");
			this.m_cloudServerManager.InitializeCloudServers(this.m_servers, delegate
			{
				this.m_cloudServersLoaded = true;
				Log.Information(string.Format("云端服务器列表加载完成，总计 {0} 个服务器", this.m_servers.Count));
				if (this.m_servers.Count > 0)
				{
					this.m_serverChecker.StartServerChecking(this.m_servers);
				}
				this.UpdateServersList();
			}, delegate(string errorMessage)
			{
				Log.Warning("加载云端服务器列表失败: " + errorMessage);
				Log.Information("将仅显示收藏服务器和本地发现的服务器");
				this.UpdateServersList();
			});
		}

		// Token: 0x0600073A RID: 1850 RVA: 0x0002C55C File Offset: 0x0002A75C
		private Widget CreateServerWidget(object item)
		{
			SimpleServer server = (SimpleServer)item;
			StackPanelWidget stackPanel = new StackPanelWidget
			{
				Direction = LayoutDirection.Horizontal,
				HorizontalAlignment = WidgetAlignment.Stretch,
				VerticalAlignment = WidgetAlignment.Center,
				Margin = new Vector2(5f, 0f)
			};
			string displayName = ServerDisplayHelper.TruncateServerName(server.Name);
			LabelWidget nameLabel = new LabelWidget
			{
				Text = displayName,
				Color = Color.White,
				HorizontalAlignment = WidgetAlignment.Near,
				VerticalAlignment = WidgetAlignment.Center,
				Margin = new Vector2(5f, 0f),
				Size = new Vector2(170f, 25f)
			};
			string serverInfo = ServerDisplayHelper.FormatServerInfo(server, this.m_isNarrowScreen);
			LabelWidget infoLabel = new LabelWidget
			{
				Text = serverInfo,
				Color = Color.Gray,
				HorizontalAlignment = WidgetAlignment.Near,
				VerticalAlignment = WidgetAlignment.Center,
				Margin = new Vector2(5f, 0f)
			};
			string statusText = ServerDisplayHelper.GetStatusText(server, this.m_isNarrowScreen);
			Color statusColor = ServerDisplayHelper.GetStatusColor(server);
			LabelWidget statusLabel = new LabelWidget
			{
				Text = statusText,
				Color = statusColor,
				HorizontalAlignment = WidgetAlignment.Far,
				VerticalAlignment = WidgetAlignment.Center,
				Margin = new Vector2(5f, 0f),
				Size = new Vector2(80f, 0f)
			};
			stackPanel.Children.Add(nameLabel);
			stackPanel.Children.Add(new CanvasWidget
			{
				Size = new Vector2(15f, 0f)
			});
			stackPanel.Children.Add(infoLabel);
			stackPanel.Children.Add(new CanvasWidget
			{
				Size = new Vector2(float.PositiveInfinity, 0f)
			});
			stackPanel.Children.Add(statusLabel);
			return stackPanel;
		}

		// Token: 0x0600073B RID: 1851 RVA: 0x0002C720 File Offset: 0x0002A920
		private void OnServerClicked(object item)
		{
			SimpleServer server = (SimpleServer)item;
			if (server != null && this.m_serversListWidget.SelectedItem == item)
			{
				this.ConnectToServer(server);
			}
		}

		// Token: 0x0600073C RID: 1852 RVA: 0x0002C74C File Offset: 0x0002A94C
		private void CheckIsNarrowScreen()
		{
			this.m_isNarrowScreen = false;
		}

		// Token: 0x0600073D RID: 1853 RVA: 0x0002C755 File Offset: 0x0002A955
		private int GetServerSortPriority(SimpleServer server)
		{
			if (server.IsFavorite)
			{
				if (server.State == ServerState.Online)
				{
					return 1;
				}
				return 2;
			}
			else if (server.IsLocalDiscovered)
			{
				if (server.State == ServerState.Online)
				{
					return 3;
				}
				return 4;
			}
			else
			{
				if (server.State == ServerState.Online)
				{
					return 5;
				}
				return 6;
			}
		}

		// Token: 0x0600073E RID: 1854 RVA: 0x0002C790 File Offset: 0x0002A990
		private void UpdateServersList()
		{
			try
			{
				object updateLock = this.m_updateLock;
				lock (updateLock)
				{
					this.PerformServerListUpdate();
				}
			}
			catch (Exception ex)
			{
				Log.Error("更新服务器列表失败: " + ex.Message);
			}
		}

		// Token: 0x0600073F RID: 1855 RVA: 0x0002C7F8 File Offset: 0x0002A9F8
		private void PerformServerListUpdate()
		{
			this.CheckIsNarrowScreen();
			List<SimpleServer> displayServers = (from s in this.m_servers
			where s.State == ServerState.Online || s.State == ServerState.Offline
			orderby this.GetServerSortPriority(s)
			select s).ToList<SimpleServer>();
			this.m_serverListManager.UpdateServerListSmart(displayServers);
		}

		// Token: 0x06000740 RID: 1856 RVA: 0x0002C858 File Offset: 0x0002AA58
		public override void Update()
		{
			base.Update();
			if (this.m_createRoomButton.IsClicked)
			{
				this.OnCreateRoomClicked();
			}
			if (this.m_favoriteToggleButton.IsClicked)
			{
				this.OnFavoriteToggleClicked();
			}
			if (this.m_addRoomButton.IsClicked)
			{
				this.OnAddRoomClicked();
			}
			if (this.m_refreshButton.IsClicked)
			{
				this.OnRefreshClicked();
			}
			if (base.Input.Back || base.Input.Cancel || this.Children.Find<ButtonWidget>("TopBar.Back", true).IsClicked)
			{
				this.OnExitClicked();
			}
			if (this.m_batchUpdateMode)
			{
				this.CheckBatchUpdateCompletion();
			}
			this.UpdateFavoriteToggleButton();
		}

		// Token: 0x06000741 RID: 1857 RVA: 0x0002C908 File Offset: 0x0002AB08
		private void UpdateFavoriteToggleButton()
		{
			SimpleServer selectedServer = this.m_serversListWidget.SelectedItem as SimpleServer;
			if (selectedServer != null)
			{
				this.m_favoriteToggleButton.IsVisible = true;
				if (selectedServer.IsFavorite)
				{
					this.m_favoriteToggleButton.Text = "取消收藏";
					BevelledRectangleWidget rectangle = this.m_favoriteToggleButton.Children.Find<BevelledRectangleWidget>("BevelledButton.Rectangle", false);
					if (rectangle != null)
					{
						rectangle.CenterColor = new Color(250, 50, 35);
						rectangle.BevelColor = new Color(250, 50, 35);
					}
				}
				else
				{
					this.m_favoriteToggleButton.Text = "收藏";
					BevelledRectangleWidget rectangle2 = this.m_favoriteToggleButton.Children.Find<BevelledRectangleWidget>("BevelledButton.Rectangle", false);
					if (rectangle2 != null)
					{
						rectangle2.CenterColor = new Color(255, 215, 0);
						rectangle2.BevelColor = new Color(255, 215, 0);
					}
				}
				this.m_favoriteToggleButton.IsEnabled = true;
				return;
			}
			this.m_favoriteToggleButton.IsVisible = false;
		}

		// Token: 0x06000742 RID: 1858 RVA: 0x0002CA08 File Offset: 0x0002AC08
		private void OnCreateRoomClicked()
		{
			CreateRoomDialog createRoomDialog = new CreateRoomDialog();
			DialogsManager.ShowDialog(null, createRoomDialog);
		}

		// Token: 0x06000743 RID: 1859 RVA: 0x0002CA24 File Offset: 0x0002AC24
		private void OnFavoriteToggleClicked()
		{
			this.UpdateServersList();
			SimpleServer selectedServer = this.m_serversListWidget.SelectedItem as SimpleServer;
			if (selectedServer != null)
			{
				if (selectedServer.IsFavorite)
				{
					this.RemoveFavoriteServerDirect(selectedServer);
					return;
				}
				this.AddToFavoritesDirect(selectedServer);
			}
		}

		// Token: 0x06000744 RID: 1860 RVA: 0x0002CA62 File Offset: 0x0002AC62
		private void OnAddRoomClicked()
		{
			this.ShowAddRoomDialog();
		}

		// Token: 0x06000745 RID: 1861 RVA: 0x0002CA6C File Offset: 0x0002AC6C
		private void ShowAddRoomDialog()
		{
			SearchAndAddDialog searchAndAddDialog = new SearchAndAddDialog(this.m_servers, delegate(string address)
			{
				this.AddCustomServer(address, address);
			}, delegate(SimpleServer server)
			{
				this.ConnectToServer(server);
			});
			DialogsManager.ShowDialog(null, searchAndAddDialog);
		}

		// Token: 0x06000746 RID: 1862 RVA: 0x0002CAA4 File Offset: 0x0002ACA4
		private void OnServerStatusUpdated()
		{
			Log.Verbose(string.Format("服务器状态更新事件触发，批量更新模式: {0}", this.m_batchUpdateMode));
			if (!this.m_batchUpdateMode)
			{
				Log.Verbose("执行服务器列表更新");
				this.UpdateServersList();
				return;
			}
			Log.Verbose("批量更新模式中，跳过UI更新");
		}

		// Token: 0x06000747 RID: 1863 RVA: 0x0002CAF2 File Offset: 0x0002ACF2
		private void StartBatchUpdateMode()
		{
			this.m_batchUpdateMode = true;
			this.m_localDiscoveryCompleted = false;
			this.m_batchUpdateStartTime = DateTime.Now;
			Log.Information(string.Format("启动批量更新模式，等待服务器检查完成（初始: {0} 个）", this.m_servers.Count));
		}

		// Token: 0x06000748 RID: 1864 RVA: 0x0002CB30 File Offset: 0x0002AD30
		private void EndBatchUpdateMode()
		{
			this.m_batchUpdateMode = false;
			this.UpdateServersList();
			Log.Information("批量更新模式结束，服务器列表已显示");
		}

		// Token: 0x06000749 RID: 1865 RVA: 0x0002CB4B File Offset: 0x0002AD4B
		private void MarkLocalDiscoveryCompleted()
		{
			this.m_localDiscoveryCompleted = true;
			Log.Information("本地房间发现完成");
		}

		// Token: 0x0600074A RID: 1866 RVA: 0x0002CB60 File Offset: 0x0002AD60
		private void CheckBatchUpdateCompletion()
		{
			int totalServers = this.m_servers.Count;
			int completedServers = this.m_servers.Count((SimpleServer s) => s.State == ServerState.Online || s.State == ServerState.Offline);
			bool allServersCompleted = totalServers > 0 && completedServers >= totalServers;
			bool localDiscoveryDone = this.m_localDiscoveryCompleted;
			bool isTimeout = (DateTime.Now - this.m_batchUpdateStartTime).TotalSeconds > 1.0;
			if ((allServersCompleted && localDiscoveryDone) || isTimeout)
			{
				if (isTimeout)
				{
					Log.Warning(string.Format("批量更新超时，强制显示结果 (服务器: {0}/{1}, 本地发现: {2})", completedServers, totalServers, localDiscoveryDone));
				}
				else
				{
					Log.Information(string.Format("批量更新完成，显示 {0} 个服务器结果 (本地发现: {1})", completedServers, localDiscoveryDone));
				}
				this.EndBatchUpdateMode();
				return;
			}
			Log.Verbose(string.Format("批量更新进度: 服务器 {0}/{1}, 本地发现: {2}", completedServers, totalServers, localDiscoveryDone));
		}

		// Token: 0x0600074B RID: 1867 RVA: 0x0002CC54 File Offset: 0x0002AE54
		private void StartLocalDiscovery()
		{
			if (this.m_isDiscoveringLocal)
			{
				return;
			}
			this.m_isDiscoveringLocal = true;
			Log.Information("开始本地房间发现...");
			this.m_serverChecker.DiscoverLocalServers(this.m_servers, delegate
			{
				this.m_isDiscoveringLocal = false;
				this.MarkLocalDiscoveryCompleted();
			});
		}

		// Token: 0x0600074C RID: 1868 RVA: 0x0002CC90 File Offset: 0x0002AE90
		private void OnRefreshClicked()
		{
			double elapsedSeconds = (DateTime.Now - this.m_lastManualRefreshTime).TotalSeconds;
			if (elapsedSeconds < 1.0)
			{
				Log.Information(string.Format("手动刷新被限制，距离上次刷新仅 {0:F1}秒，需要等待 {1:F1}秒", elapsedSeconds, 1.0 - elapsedSeconds));
				return;
			}
			this.m_lastManualRefreshTime = DateTime.Now;
			Log.Information("执行手动刷新服务器状态");
			this.m_serverListManager.ClearServerList();
			this.RefreshServerStatus();
		}

		// Token: 0x0600074D RID: 1869 RVA: 0x0002CD0E File Offset: 0x0002AF0E
		private void OnExitClicked()
		{
			ScreensManager.SwitchScreen("MainMenu", Array.Empty<object>());
		}

		// Token: 0x0600074E RID: 1870 RVA: 0x0002CD20 File Offset: 0x0002AF20
		private void AddCustomServer(string name, string address)
		{
			try
			{
				if (FavoriteServerManager.AddToFavorites(this.m_servers, name, address))
				{
					SimpleServer newServer = this.m_servers.FirstOrDefault((SimpleServer s) => s.HasSameAddress(address));
					if (newServer != null)
					{
						this.m_serverChecker.CheckSingleServerAsync(newServer);
					}
					this.UpdateServersList();
					DialogsManager.ShowDialog(null, new MessageDialog("提示", "服务器 " + address + " 已添加到收藏", "确定", null, null));
				}
				else
				{
					DialogsManager.ShowDialog(null, new MessageDialog("提示", "服务器地址 " + address + " 已在收藏列表中", "确定", null, null));
				}
			}
			catch (Exception ex)
			{
				Log.Error("添加服务器失败: " + ex.Message);
				DialogsManager.ShowDialog(null, new MessageDialog("错误", "添加服务器失败", "确定", null, null));
			}
		}

		// Token: 0x0600074F RID: 1871 RVA: 0x0002CE1C File Offset: 0x0002B01C
		private void ConnectToServer(SimpleServer server)
		{
			try
			{
				if (server.State != ServerState.Online)
				{
					DialogsManager.ShowDialog(null, new MessageDialog("提示", "服务器不在线，无法连接", "确定", null, null));
				}
				else
				{
					Log.Information(string.Concat(new string[]
					{
						"尝试连接到服务器: ",
						server.Name,
						" (",
						server.Address,
						")"
					}));
					IPEndPoint endpoint;
					if (CommonLib.Resolve(server.Address, out endpoint))
					{
						DialogsManager.HideAllDialogs();
						string password = server.HasPassword ? "" : null;
						ScreensManager.SwitchScreen("GameLoading", new object[]
						{
							null,
							null,
							endpoint,
							password
						});
					}
					else
					{
						DialogsManager.ShowDialog(null, new MessageDialog("错误", "无法解析服务器地址", "确定", null, null));
					}
				}
			}
			catch (Exception ex)
			{
				Log.Error("连接服务器失败: " + ex.Message);
				DialogsManager.ShowDialog(null, new MessageDialog("错误", "连接服务器失败", "确定", null, null));
			}
		}

		// Token: 0x06000750 RID: 1872 RVA: 0x0002CF30 File Offset: 0x0002B130
		public override void Enter(object[] parameters)
		{
			this.InitializeServerList();
		}

		// Token: 0x06000751 RID: 1873 RVA: 0x0002CF38 File Offset: 0x0002B138
		private void AddToFavoritesDirect(SimpleServer server)
		{
			try
			{
				if (FavoriteServerManager.AddToFavorites(this.m_servers, server.Name, server.Address))
				{
					Log.Information("服务器 " + server.Name + " 已添加到收藏");
					this.UpdateServersList();
					SimpleServer updatedServer = this.m_servers.FirstOrDefault((SimpleServer s) => s.HasSameAddress(server.Address));
					if (updatedServer != null)
					{
						this.m_serversListWidget.SelectedItem = updatedServer;
					}
				}
			}
			catch (Exception ex)
			{
				Log.Error("添加收藏失败: " + ex.Message);
				DialogsManager.ShowDialog(null, new MessageDialog("错误", "添加收藏失败", "确定", null, null));
			}
		}

		// Token: 0x06000752 RID: 1874 RVA: 0x0002D008 File Offset: 0x0002B208
		private void RemoveFavoriteServerDirect(SimpleServer server)
		{
			try
			{
				if (FavoriteServerManager.RemoveFromFavorites(this.m_servers, server))
				{
					Log.Information("服务器 " + server.Name + " 已移除收藏");
					this.UpdateServersList();
					SimpleServer updatedServer = this.m_servers.FirstOrDefault((SimpleServer s) => s.HasSameAddress(server.Address));
					if (updatedServer != null)
					{
						this.m_serversListWidget.SelectedItem = updatedServer;
					}
				}
			}
			catch (Exception ex)
			{
				Log.Error("移除收藏失败: " + ex.Message);
				DialogsManager.ShowDialog(null, new MessageDialog("错误", "移除收藏失败", "确定", null, null));
			}
		}

		// Token: 0x06000753 RID: 1875 RVA: 0x0002D0C8 File Offset: 0x0002B2C8
		public override void Leave()
		{
			ServerChecker serverChecker = this.m_serverChecker;
			if (serverChecker != null)
			{
				serverChecker.Dispose();
			}
			CloudServerManager cloudServerManager = this.m_cloudServerManager;
			if (cloudServerManager != null)
			{
				cloudServerManager.Dispose();
			}
			this.m_servers.Clear();
			base.Leave();
		}

		// Token: 0x0400035E RID: 862
		private ListPanelWidget m_serversListWidget;

		// Token: 0x0400035F RID: 863
		private BevelledButtonWidget m_createRoomButton;

		// Token: 0x04000360 RID: 864
		private BevelledButtonWidget m_favoriteToggleButton;

		// Token: 0x04000361 RID: 865
		private BevelledButtonWidget m_addRoomButton;

		// Token: 0x04000362 RID: 866
		private BevelledButtonWidget m_refreshButton;

		// Token: 0x04000363 RID: 867
		private List<SimpleServer> m_servers = new List<SimpleServer>();

		// Token: 0x04000364 RID: 868
		private ServerChecker m_serverChecker;

		// Token: 0x04000365 RID: 869
		private bool m_isDiscoveringLocal;

		// Token: 0x04000366 RID: 870
		private bool m_isNarrowScreen;

		// Token: 0x04000367 RID: 871
		private readonly object m_updateLock = new object();

		// Token: 0x04000368 RID: 872
		private volatile bool m_batchUpdateMode;

		// Token: 0x04000369 RID: 873
		private volatile bool m_localDiscoveryCompleted;

		// Token: 0x0400036A RID: 874
		private DateTime m_batchUpdateStartTime;

		// Token: 0x0400036B RID: 875
		private bool m_cloudServersLoaded;

		// Token: 0x0400036C RID: 876
		private DateTime m_lastManualRefreshTime;

		// Token: 0x0400036D RID: 877
		private const double MANUAL_REFRESH_INTERVAL_SECONDS = 1.0;

		// Token: 0x0400036E RID: 878
		private ServerListManager m_serverListManager;

		// Token: 0x0400036F RID: 879
		private CloudServerManager m_cloudServerManager;
	}
}
