using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Threading;
using System.Xml.Linq;
using Engine;
using Game.NetWork;
using Game.NetWork.ModFileService;
using Game.NetWork.Packages;
using LiteNetLib;

namespace Game
{
	// Token: 0x02000193 RID: 403
	public class NetPlayScreen : Screen
	{
		// Token: 0x06000A55 RID: 2645 RVA: 0x000690B4 File Offset: 0x000672B4
		private string GetSeasonText(Season season, float timeOfSeason)
		{
			string seasonName;
			switch (season)
			{
			case Season.Summer:
				seasonName = ((timeOfSeason < 0.33f) ? "立夏" : ((timeOfSeason < 0.67f) ? "盛夏" : "末夏"));
				break;
			case Season.Autumn:
				seasonName = ((timeOfSeason < 0.33f) ? "初秋" : ((timeOfSeason < 0.67f) ? "桂秋" : "深秋"));
				break;
			case Season.Winter:
				seasonName = ((timeOfSeason < 0.33f) ? "开冬" : ((timeOfSeason < 0.67f) ? "仲冬" : "腊冬"));
				break;
			case Season.Spring:
				seasonName = ((timeOfSeason < 0.33f) ? "新春" : ((timeOfSeason < 0.67f) ? "春半" : "暮春"));
				break;
			default:
				seasonName = "未知";
				break;
			}
			return LanguageControl.Get(new string[]
			{
				"SubsystemSeasons",
				seasonName
			});
		}

		// Token: 0x06000A56 RID: 2646 RVA: 0x00069194 File Offset: 0x00067394
		public NetPlayScreen()
		{
			XElement node = ContentManager.Get<XElement>("Screens/NetPlayScreen", null);
			base.LoadContents(this, node);
			this.m_worldsListWidget = this.Children.Find<ListPanelWidget>("WorldsList", true);
			this.m_filter0Button = this.Children.Find<ButtonWidget>("TabPage", true);
			this.m_filter0Button.Text = LanguageControl.Get("NetPlayScreen", 1);
			this.m_filter0Button.Size = new Vector2(200f, 60f);
			this.m_filter1Button = new BevelledButtonWidget
			{
				Style = ContentManager.Get<XElement>("Styles/ButtonStyle_160x60", null)
			};
			this.m_filter1Button.Text = LanguageControl.Get("NetPlayScreen", 2);
			this.m_filter1Button.Size = new Vector2(200f, 60f);
			this.m_filter0Button.ParentWidget.AddChildren(this.m_filter1Button);
			this.m_filter2Button = new BevelledButtonWidget
			{
				Style = ContentManager.Get<XElement>("Styles/ButtonStyle_160x60", null)
			};
			this.m_filter2Button.Text = LanguageControl.Get("NetPlayScreen", 3);
			this.m_filter2Button.Size = new Vector2(200f, 60f);
			this.m_filter0Button.ParentWidget.AddChildren(this.m_filter2Button);
			this.m_filter3Button = new BevelledButtonWidget
			{
				Style = ContentManager.Get<XElement>("Styles/ButtonStyle_160x60", null)
			};
			this.m_filter3Button.Text = LanguageControl.Get("NetPlayScreen", 4);
			this.m_filter3Button.Size = new Vector2(200f, 60f);
			this.m_filter0Button.ParentWidget.AddChildren(this.m_filter3Button);
			this.m_addButton = this.Children.Find<ButtonWidget>("Play", true);
			this.m_addButton.Text = LanguageControl.Get("NetPlayScreen", 7);
			this.m_addButton.Size = new Vector2(220f, 60f);
			this.m_removeButton = this.Children.Find<ButtonWidget>("NewWorld", true);
			this.m_removeButton.Text = LanguageControl.Get("NetPlayScreen", 8);
			this.m_removeButton.Size = new Vector2(220f, 60f);
			this.m_collectButton = new BevelledButtonWidget
			{
				Style = ContentManager.Get<XElement>("Styles/ButtonStyle_160x60", null)
			};
			this.m_collectButton.Text = LanguageControl.Get("NetPlayScreen", 9);
			this.m_collectButton.Size = new Vector2(160f, 60f);
			this.m_addButton.ParentWidget.AddChildren(this.m_collectButton);
			this.m_refreshButton = new BevelledButtonWidget
			{
				Style = ContentManager.Get<XElement>("Styles/ButtonStyle_160x60", null)
			};
			this.m_refreshButton.Text = LanguageControl.Get("NetPlayScreen", 10);
			this.m_refreshButton.Size = new Vector2(160f, 60f);
			this.m_addButton.ParentWidget.RemoveChildren(this.Children.Find<ButtonWidget>("Properties", true));
			this.m_addButton.ParentWidget.AddChildren(this.m_refreshButton);
			this.m_topBarLabel = this.Children.Find<LabelWidget>("TopBar.Label", true);
			ListPanelWidget worldsListWidget = this.m_worldsListWidget;
			worldsListWidget.ItemWidgetFactory = (Func<object, Widget>)Delegate.Combine(worldsListWidget.ItemWidgetFactory, new Func<object, Widget>(delegate(object obj)
			{
				NetPlayScreen.Connect connect = (NetPlayScreen.Connect)obj;
				StackPanelWidget stackPanelWidget = new StackPanelWidget
				{
					Direction = LayoutDirection.Vertical
				};
				LabelWidget labelWidget = new LabelWidget
				{
					Name = "line1"
				};
				LabelWidget labelWidget2 = new LabelWidget
				{
					Name = "line2"
				};
				string needLogin = connect.IsNeedLoginCommunity ? (" | " + LanguageControl.Get("NetPlayScreen", 16)) : "";
				string timeOfDay = " | " + SubsystemTimeOfDay.GetTimeOfDayText(connect.TimeOfDay);
				string validTime = (!string.IsNullOrEmpty(connect.ValidTime)) ? (" | 展示到期时间:" + connect.ValidTime) : "";
				string seasonText = this.GetSeasonText(connect.season, connect.timeOfSeason);
				switch (connect.state)
				{
				case NetPlayScreen.ConnectState.Unavaliable:
					labelWidget.Text = string.Format("{0} {1}", connect, LanguageControl.Get("NetPlayScreen", 15));
					labelWidget.Color = Color.LightRed;
					break;
				case NetPlayScreen.ConnectState.Checking:
					labelWidget.Text = string.Format("{0} （检查连接中...）", connect);
					labelWidget.Color = Color.White;
					break;
				case NetPlayScreen.ConnectState.Avaliable:
					labelWidget.Text = string.Format("{0} ({1:0} ms)", connect, connect.usedTime / 2L);
					labelWidget.Color = Color.LightGreen;
					labelWidget2.Text = string.Format("{0} | {1} {2}/{3} | {4}: {5}{6} | {7}: {8}{9}{10}", new object[]
					{
						connect.version,
						LanguageControl.Get("NetPlayScreen", 13),
						connect.playerCount,
						connect.maxCount,
						LanguageControl.Get("NetPlayScreen", 14),
						LanguageControl.Get(new string[]
						{
							"GameMode",
							connect.gameMode.ToString()
						}),
						timeOfDay,
						LanguageControl.Get("NetPlayScreen", 13),
						seasonText,
						needLogin,
						validTime
					});
					break;
				}
				stackPanelWidget.Children.Add(labelWidget);
				stackPanelWidget.Children.Add(labelWidget2);
				return stackPanelWidget;
			}));
			this.m_worldsListWidget.ScrollPosition = 0f;
			this.m_worldsListWidget.ScrollSpeed = 0f;
			ListPanelWidget worldsListWidget2 = this.m_worldsListWidget;
			worldsListWidget2.ItemClicked = (Action<object>)Delegate.Combine(worldsListWidget2.ItemClicked, new Action<object>(this.OnItemClick));
			Program.HandleUri += delegate(Program.HandleUriItem uri)
			{
				if (uri.m_uri.Host == "online")
				{
					string ip = uri.m_uri.AbsolutePath.Substring(1);
					NetPlayScreen.Connect connect = new NetPlayScreen.Connect();
					string[] arr = ip.Split(new char[]
					{
						'/'
					}, StringSplitOptions.None);
					if (arr.Length != 0)
					{
						switch (arr.Length)
						{
						case 1:
							connect.ip = arr[0];
							connect.savedPassword = string.Empty;
							connect.name = "scheme_" + DateTime.Now.Ticks.ToString();
							break;
						case 2:
							connect.ip = arr[0];
							connect.savedPassword = arr[1];
							connect.name = "scheme_" + DateTime.Now.Ticks.ToString();
							break;
						case 3:
							connect.ip = arr[0];
							connect.savedPassword = arr[1];
							connect.name = arr[2];
							break;
						}
						Time.QueueTimeDelayedExecution(Time.RealTime + 1.0, delegate
						{
							Log.Information("连接到服务器:" + connect.ip + "/" + connect.savedPassword);
							this.ConnectTo(connect, connect.savedPassword);
						});
					}
					else
					{
						DialogsManager.Alert("提示", "不能识别的连接", null);
					}
					uri.IsHandle = true;
				}
			};
		}

		// Token: 0x06000A57 RID: 2647 RVA: 0x00069558 File Offset: 0x00067758
		public void AddConnectToListWidget(NetPlayScreen.Connect connect)
		{
			if (connect != null && !this.m_worldsListWidget.Items.Contains(connect))
			{
				this.m_worldsListWidget.AddItem(connect);
			}
		}

		// Token: 0x06000A58 RID: 2648 RVA: 0x0006958C File Offset: 0x0006778C
		public void RemoveConnectToListWidget(NetPlayScreen.Connect connect)
		{
			if (connect != null && this.m_worldsListWidget.Items.Contains(connect))
			{
				this.m_worldsListWidget.RemoveItem(connect);
			}
		}

		// Token: 0x06000A59 RID: 2649 RVA: 0x000695C0 File Offset: 0x000677C0
		public bool CheckConnectExists(NetPlayScreen.Connect connect, out NetPlayScreen.Connect found)
		{
			found = null;
			if (this.m_filterType == NetPlayScreen.FilterType.Collect)
			{
				found = ModsManager.CollectConnects.Find((NetPlayScreen.Connect x) => x.Equals(connect));
			}
			if (this.m_filterType == NetPlayScreen.FilterType.Local)
			{
				found = ModsManager.SaveConnects.Find((NetPlayScreen.Connect x) => x.Equals(connect));
			}
			if (this.m_filterType == NetPlayScreen.FilterType.Community || this.m_filterType == NetPlayScreen.FilterType.CommunityOther)
			{
				found = ModsManager.OnlineConnects.Find((NetPlayScreen.Connect x) => x.Equals(connect));
			}
			return found != null;
		}

		// Token: 0x06000A5A RID: 2650 RVA: 0x00069650 File Offset: 0x00067850
		public bool CheckSaveConnectExists(NetPlayScreen.Connect connect, out NetPlayScreen.Connect found)
		{
			found = ModsManager.SaveConnects.Find((NetPlayScreen.Connect x) => x.Equals(connect));
			return found != null;
		}

		// Token: 0x06000A5B RID: 2651 RVA: 0x00069688 File Offset: 0x00067888
		public bool CheckCollectConnectExists(NetPlayScreen.Connect connect, out NetPlayScreen.Connect found)
		{
			found = ModsManager.CollectConnects.Find((NetPlayScreen.Connect x) => x.Equals(connect));
			return found != null;
		}

		// Token: 0x06000A5C RID: 2652 RVA: 0x000696C0 File Offset: 0x000678C0
		public bool CheckOnlineConnectExists(NetPlayScreen.Connect connect, out NetPlayScreen.Connect found)
		{
			found = ModsManager.OnlineConnects.Find((NetPlayScreen.Connect x) => x.Equals(connect));
			return found != null;
		}

		// Token: 0x06000A5D RID: 2653 RVA: 0x000696F8 File Offset: 0x000678F8
		public void OnItemClick(object item)
		{
			if (item != null && this.m_worldsListWidget.SelectedItem == item)
			{
				NetPlayScreen.Connect connect = (NetPlayScreen.Connect)item;
				if (connect.IsNeedLoginCommunity && string.IsNullOrEmpty(SettingsManager.CommunityAccessUser))
				{
					DialogsManager.Confirm("请登录社区后再进行操作", delegate(MessageDialogButton btn)
					{
						if (btn == MessageDialogButton.Button1)
						{
							DialogsManager.ShowDialog(null, new LoginDialog());
						}
					}, null);
					return;
				}
				if (connect.HasPassword)
				{
					string pwdx = string.Empty;
					NetPlayScreen.Connect found;
					if (this.CheckConnectExists(connect, out found))
					{
						found.savedPassword = connect.savedPassword;
						pwdx = found.savedPassword;
					}
					DialogsManager.ShowDialog(this, new TextBoxDialog("请输入房间密码", pwdx, 16, delegate(string pwd)
					{
						if (!string.IsNullOrEmpty(pwd))
						{
							this.ConnectTo(connect, pwd);
							return;
						}
						DialogsManager.HideAllDialogs();
					}));
					return;
				}
				this.ConnectTo(connect, null);
			}
		}

		// Token: 0x06000A5E RID: 2654 RVA: 0x000697E4 File Offset: 0x000679E4
		public void ConnectTo(NetPlayScreen.Connect connect, string passwd = null)
		{
			NetPlayScreen.Connect temp;
			if (!this.CheckSaveConnectExists(connect, out temp))
			{
				ModsManager.SaveConnects.Add(connect);
			}
			NetPlayScreen.Connect found;
			if (!this.CheckConnectExists(connect, out found))
			{
				found = connect;
			}
			else
			{
				found.savedPassword = passwd;
				found.name = connect.name;
				found.ip = connect.ip;
			}
			IPEndPoint ep;
			if (!CommonLib.Resolve(found.ip, out ep))
			{
				DialogsManager.Alert("连接服务器失败", null);
				return;
			}
			if (!string.IsNullOrEmpty(connect.modServerAddress))
			{
				ModFileClient.DownloadModAndJoinServer(connect.modServerAddress, ep, passwd);
				return;
			}
			DialogsManager.HideAllDialogs();
			ScreensManager.SwitchScreen("GameLoading", new object[]
			{
				null,
				null,
				ep,
				passwd
			});
		}

		// Token: 0x06000A5F RID: 2655 RVA: 0x00069888 File Offset: 0x00067A88
		public void UpdateList()
		{
			try
			{
				this.m_worldsListWidget.ClearItems();
				if (this.m_filterType == NetPlayScreen.FilterType.Collect)
				{
					this.UpdateCollectList();
				}
				else if (this.m_filterType == NetPlayScreen.FilterType.Local)
				{
					this.UpdateLocalList();
				}
				else if (this.m_filterType == NetPlayScreen.FilterType.Community || this.m_filterType == NetPlayScreen.FilterType.CommunityOther)
				{
					this.UpdateCommunityList();
				}
			}
			catch (Exception e)
			{
				Log.Error("UpdateNetList:" + e.Message);
			}
		}

		// Token: 0x06000A60 RID: 2656 RVA: 0x00069904 File Offset: 0x00067B04
		private bool CheckingConnects(List<NetPlayScreen.Connect> connects)
		{
			foreach (NetPlayScreen.Connect c in connects)
			{
				if (c != null && c.state == NetPlayScreen.ConnectState.Checking)
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x06000A61 RID: 2657 RVA: 0x00069960 File Offset: 0x00067B60
		private void UpdateCollectList()
		{
			if (!this.CheckingConnects(ModsManager.CollectConnects))
			{
				return;
			}
			ModsManager.CollectConnects.Sort((NetPlayScreen.Connect c1, NetPlayScreen.Connect c2) => c2.state - c1.state);
			for (int i = 0; i < ModsManager.CollectConnects.Count; i++)
			{
				this.AddConnectToListWidget(ModsManager.CollectConnects[i]);
			}
			this.m_isLoadingList = false;
		}

		// Token: 0x06000A62 RID: 2658 RVA: 0x000699D4 File Offset: 0x00067BD4
		private void UpdateLocalList()
		{
			if (!this.CheckingConnects(ModsManager.SaveConnects))
			{
				return;
			}
			ModsManager.SaveConnects.Sort((NetPlayScreen.Connect c1, NetPlayScreen.Connect c2) => c2.state - c1.state);
			for (int i = 0; i < ModsManager.SaveConnects.Count; i++)
			{
				this.AddConnectToListWidget(ModsManager.SaveConnects[i]);
			}
			this.m_isLoadingList = false;
		}

		// Token: 0x06000A63 RID: 2659 RVA: 0x00069A48 File Offset: 0x00067C48
		private void UpdateCommunityList()
		{
			if (!this.CheckingConnects(ModsManager.OnlineConnects))
			{
				return;
			}
			ModsManager.OnlineConnects.Sort((NetPlayScreen.Connect c1, NetPlayScreen.Connect c2) => c2.state - c1.state);
			for (int i = 0; i < ModsManager.OnlineConnects.Count; i++)
			{
				if (this.m_filterType == NetPlayScreen.FilterType.Community && ModsManager.OnlineConnects[i].fromCommunity)
				{
					this.AddConnectToListWidget(ModsManager.OnlineConnects[i]);
				}
				if (this.m_filterType == NetPlayScreen.FilterType.CommunityOther && ModsManager.OnlineConnects[i].fromCommunityOther)
				{
					this.AddConnectToListWidget(ModsManager.OnlineConnects[i]);
				}
			}
			this.m_isLoadingList = false;
		}

		// Token: 0x06000A64 RID: 2660 RVA: 0x00069B00 File Offset: 0x00067D00
		private static void DiscoverLocalServers(Action end)
		{
			EventBasedNetListener listener = new EventBasedNetListener();
			NetManager net = new NetManager(listener, null)
			{
				ReuseAddress = true
			};
			bool received = false;
			try
			{
				net.UnconnectedMessagesEnabled = true;
				net.Start();
				Stopwatch s = Stopwatch.StartNew();
				listener.NetworkReceiveUnconnectedEvent += delegate(IPEndPoint ep, NetPacketReader r, UnconnectedMessageType ty)
				{
					if (ep.Address.AddressFamily != AddressFamily.InterNetwork)
					{
						return;
					}
					ServerInfoPackage serverInfoPackage = PackageManager.DecodePackage<ServerInfoPackage>(null, r, null, null, ep);
					serverInfoPackage.Ping = (int)s.ElapsedMilliseconds;
					serverInfoPackage.From.IsLocalRemote = true;
					serverInfoPackage.Handle(null, null, false);
					received = true;
				};
				NetNode.SendWriterFromPackage(net, new IPackage[]
				{
					new ServerInfoPackage(true)
				}, null);
				while (s.ElapsedMilliseconds < 2000L && !received)
				{
					net.PollEvents();
					Thread.Sleep(1);
				}
			}
			catch (Exception e)
			{
				Log.Error(e);
			}
			finally
			{
				net.Stop();
				if (end != null)
				{
					end();
				}
			}
		}

		// Token: 0x06000A65 RID: 2661 RVA: 0x00069BD4 File Offset: 0x00067DD4
		private static void CheckConnect(NetPlayScreen.Connect c)
		{
			EventBasedNetListener listener = new EventBasedNetListener();
			NetManager net = new NetManager(listener, null)
			{
				ReuseAddress = true
			};
			try
			{
				net.UnconnectedMessagesEnabled = true;
				net.Start();
				bool received = false;
				c.state = NetPlayScreen.ConnectState.Checking;
				IPEndPoint cep;
				if (CommonLib.Resolve(c.ip, out cep))
				{
					NetPlayScreen.IpToDNS[cep.Address.ToString() + ":" + cep.Port.ToString()] = c.ip;
					Stopwatch s = Stopwatch.StartNew();
					listener.NetworkReceiveUnconnectedEvent += delegate(IPEndPoint ep, NetPacketReader r, UnconnectedMessageType ty)
					{
						if (ep.Address.Equals(cep.Address))
						{
							ServerInfoPackage serverInfoPackage = PackageManager.DecodePackage<ServerInfoPackage>(null, r, null, null, ep);
							serverInfoPackage.Ping = (int)s.ElapsedMilliseconds;
							serverInfoPackage.Handle(null, null, false);
							received = true;
						}
					};
					NetNode.SendWriterFromPackage(net, new IPackage[]
					{
						new ServerInfoPackage(true)
					}, cep);
					while (s.ElapsedMilliseconds < 500L && !received)
					{
						net.PollEvents();
						Thread.Sleep(1);
					}
				}
				if (c.state == NetPlayScreen.ConnectState.Checking)
				{
					c.state = NetPlayScreen.ConnectState.Unavaliable;
				}
			}
			catch (Exception e)
			{
				Log.Error(e);
				c.state = NetPlayScreen.ConnectState.Unavaliable;
			}
			finally
			{
				net.Stop();
			}
		}

		// Token: 0x06000A66 RID: 2662 RVA: 0x00069D14 File Offset: 0x00067F14
		private void AddIntoCheckList(NetPlayScreen.Connect connect)
		{
			Thread thread = new Thread(delegate()
			{
				NetPlayScreen.CheckConnect(connect);
			})
			{
				IsBackground = true
			};
			thread.Start();
			this.runningTasks.Add(thread);
		}

		// Token: 0x06000A67 RID: 2663 RVA: 0x00069D5C File Offset: 0x00067F5C
		private void RefreshConnects()
		{
			this.runningTasks.Clear();
			this.m_worldsListWidget.ClearItems();
			if (this.m_filterType == NetPlayScreen.FilterType.Collect)
			{
				int count = ModsManager.CollectConnects.Count;
				for (int i = 0; i < count; i++)
				{
					if (i < ModsManager.CollectConnects.Count)
					{
						NetPlayScreen.Connect c = ModsManager.CollectConnects[i];
						c.state = NetPlayScreen.ConnectState.Checking;
						c.fromCollect = true;
						this.AddIntoCheckList(c);
					}
				}
				this.UpdateList();
			}
			if (this.m_filterType == NetPlayScreen.FilterType.Local)
			{
				this.lookingForServer = true;
				Thread thread = new Thread(delegate()
				{
					NetPlayScreen.DiscoverLocalServers(delegate
					{
						this.lookingForServer = false;
					});
				})
				{
					IsBackground = true
				};
				thread.Start();
				this.runningTasks.Add(thread);
				int count2 = ModsManager.SaveConnects.Count;
				for (int j = 0; j < count2; j++)
				{
					if (j < ModsManager.SaveConnects.Count)
					{
						NetPlayScreen.Connect c2 = ModsManager.SaveConnects[j];
						c2.state = NetPlayScreen.ConnectState.Checking;
						c2.fromLocal = true;
						this.AddIntoCheckList(c2);
					}
				}
				this.UpdateList();
			}
			if (this.m_filterType == NetPlayScreen.FilterType.Community || this.m_filterType == NetPlayScreen.FilterType.CommunityOther)
			{
				ModsManager.OnlineConnects.Clear();
				this.LoadExternalServerList("https://m.schub.top/com/serverlist?version=x25.01.17");
				this.LoadExternalServerList("http://schelper.trk34.top:34340/com/serverlist?version=x25.01.17");
			}
		}

		// Token: 0x06000A68 RID: 2664 RVA: 0x00069E99 File Offset: 0x00068099
		public void LoadExternalServerList(string url)
		{
			WebManager.Get(url, null, null, new CancellableProgress(), delegate(byte[] data)
			{
				StreamReader streamReader = new StreamReader(new MemoryStream(data)
				{
					Position = 0L
				});
				NetPlayScreen.ServerList connects = ModsManager.DeserializeJson<NetPlayScreen.ServerList>(streamReader.ReadToEnd());
				this.ProcessConnectList(connects);
			}, delegate(Exception exp)
			{
			});
		}

		// Token: 0x06000A69 RID: 2665 RVA: 0x00069ED4 File Offset: 0x000680D4
		public void ProcessConnectList(NetPlayScreen.ServerList connects)
		{
			foreach (NetPlayScreen.Connect c in connects.list)
			{
				NetPlayScreen.DNSToName[c.ip] = c.name;
				NetPlayScreen.Connect found;
				if (!this.CheckOnlineConnectExists(c, out found))
				{
					found = c;
					found.fromCommunity = (c.level == 1L);
					found.fromCommunityOther = (c.level == 0L);
					found.state = NetPlayScreen.ConnectState.Checking;
					ModsManager.OnlineConnects.Add(found);
					this.AddIntoCheckList(found);
				}
				else
				{
					found.name = c.name;
					found.fromCommunity = (c.level == 1L);
					found.fromCommunityOther = (c.level == 0L);
					found.state = NetPlayScreen.ConnectState.Checking;
					found.ValidTime = c.ValidTime;
					this.AddIntoCheckList(found);
				}
			}
			this.UpdateList();
		}

		// Token: 0x06000A6A RID: 2666 RVA: 0x00069FD0 File Offset: 0x000681D0
		public override void Enter(object[] parameters)
		{
			this.m_filterType = NetPlayScreen.FilterType.Community;
			this.RefreshConnects();
		}

		// Token: 0x06000A6B RID: 2667 RVA: 0x00069FDF File Offset: 0x000681DF
		public override void Leave()
		{
			this.runningTasks.Clear();
		}

		// Token: 0x06000A6C RID: 2668 RVA: 0x00069FEC File Offset: 0x000681EC
		public override void Update()
		{
			try
			{
				for (int i = this.runningTasks.Count - 1; i >= 0; i--)
				{
					if (this.runningTasks[i].ThreadState == System.Threading.ThreadState.Stopped)
					{
						this.runningTasks.RemoveAt(i);
						this.UpdateList();
						break;
					}
				}
				this.m_addButton.IsEnabled = (this.m_filterType == NetPlayScreen.FilterType.Collect || this.m_filterType == NetPlayScreen.FilterType.Local);
				this.m_removeButton.IsEnabled = (this.m_worldsListWidget.SelectedItem != null && (this.m_filterType == NetPlayScreen.FilterType.Collect || this.m_filterType == NetPlayScreen.FilterType.Local));
				this.m_topBarLabel.Text = string.Concat(new string[]
				{
					LanguageControl.Get("NetPlayScreen", 5),
					"(",
					this.m_worldsListWidget.Items.Count.ToString(),
					")",
					this.lookingForServer ? LanguageControl.Get("NetPlayScreen", 6) : ""
				});
				if (Time.PeriodicEvent(0.10000000149011612, 0.0))
				{
					this.m_refreshTime += 0.1f;
				}
				this.m_refreshButton.IsEnabled = (this.m_refreshTime > 1f);
				this.m_refreshButton.Color = (this.m_refreshButton.IsEnabled ? Color.Green : Color.LightGray);
				this.m_filter0Button.Color = ((this.m_filterType == NetPlayScreen.FilterType.Community) ? Color.Green : Color.White);
				this.m_filter1Button.Color = ((this.m_filterType == NetPlayScreen.FilterType.CommunityOther) ? Color.Green : Color.White);
				this.m_filter2Button.Color = ((this.m_filterType == NetPlayScreen.FilterType.Collect) ? Color.Green : Color.White);
				this.m_filter3Button.Color = ((this.m_filterType == NetPlayScreen.FilterType.Local) ? Color.Green : Color.White);
				string loadingText = LanguageControl.Get("NetPlayScreen", 17);
				this.m_filter0Button.Text = ((this.m_filterType == NetPlayScreen.FilterType.Community) ? loadingText : LanguageControl.Get("NetPlayScreen", 1));
				this.m_filter1Button.Text = ((this.m_filterType == NetPlayScreen.FilterType.CommunityOther) ? loadingText : LanguageControl.Get("NetPlayScreen", 2));
				this.m_filter2Button.Text = ((this.m_filterType == NetPlayScreen.FilterType.Collect) ? loadingText : LanguageControl.Get("NetPlayScreen", 3));
				this.m_filter3Button.Text = ((this.m_filterType == NetPlayScreen.FilterType.Local) ? loadingText : LanguageControl.Get("NetPlayScreen", 4));
				if (!this.m_isLoadingList)
				{
					this.m_filter0Button.Text = ((this.m_filterType == NetPlayScreen.FilterType.Community) ? LanguageControl.Get("NetPlayScreen", 1) : this.m_filter0Button.Text);
					this.m_filter1Button.Text = ((this.m_filterType == NetPlayScreen.FilterType.CommunityOther) ? LanguageControl.Get("NetPlayScreen", 2) : this.m_filter1Button.Text);
					this.m_filter2Button.Text = ((this.m_filterType == NetPlayScreen.FilterType.Collect) ? LanguageControl.Get("NetPlayScreen", 3) : this.m_filter2Button.Text);
					this.m_filter3Button.Text = ((this.m_filterType == NetPlayScreen.FilterType.Local) ? LanguageControl.Get("NetPlayScreen", 4) : this.m_filter3Button.Text);
				}
				if (this.m_addButton.IsClicked)
				{
					DialogsManager.ShowDialog(null, new AddServerDialog(delegate(string name, string ip)
					{
						NetPlayScreen.Connect connect = new NetPlayScreen.Connect
						{
							name = name,
							ip = ip
						};
						if (this.m_filterType == NetPlayScreen.FilterType.Collect)
						{
							NetPlayScreen.Connect found4;
							if (this.CheckCollectConnectExists(connect, out found4))
							{
								ModsManager.CollectConnects.Remove(found4);
							}
							ModsManager.CollectConnects.Add(connect);
						}
						else
						{
							NetPlayScreen.Connect found5;
							if (this.CheckSaveConnectExists(connect, out found5))
							{
								ModsManager.SaveConnects.Remove(found5);
							}
							ModsManager.SaveConnects.Add(connect);
						}
						this.AddIntoCheckList(connect);
						this.UpdateList();
					}));
				}
				if (this.m_removeButton.IsClicked && this.m_worldsListWidget.SelectedItem != null)
				{
					NetPlayScreen.Connect c = (NetPlayScreen.Connect)this.m_worldsListWidget.SelectedItem;
					NetPlayScreen.Connect found;
					if (this.m_filterType == NetPlayScreen.FilterType.Collect && this.CheckCollectConnectExists(c, out found))
					{
						ModsManager.CollectConnects.Remove(found);
					}
					NetPlayScreen.Connect found2;
					if (this.m_filterType == NetPlayScreen.FilterType.Local && this.CheckSaveConnectExists(c, out found2))
					{
						ModsManager.SaveConnects.Remove(found2);
					}
					this.UpdateList();
				}
				if (this.m_collectButton.IsClicked && this.m_worldsListWidget.SelectedItem != null && this.m_filterType != NetPlayScreen.FilterType.Collect)
				{
					NetPlayScreen.Connect c2 = (NetPlayScreen.Connect)this.m_worldsListWidget.SelectedItem;
					NetPlayScreen.Connect found3;
					if (this.CheckCollectConnectExists(c2, out found3))
					{
						ModsManager.CollectConnects.Remove(found3);
					}
					ModsManager.CollectConnects.Add(c2);
					DialogsManager.ShowDialog(this, new MessageDialog(LanguageControl.Get("NetPlayScreen", 11), "[" + c2.name + "]" + LanguageControl.Get("NetPlayScreen", 12), LanguageControl.Get(new string[]
					{
						"Usual",
						"ok"
					}), null, null));
				}
				if (this.m_refreshButton.IsClicked && this.m_refreshTime > 1f)
				{
					this.m_isLoadingList = true;
					this.m_refreshTime = 0f;
					this.RefreshConnects();
				}
				if (this.m_filter0Button.IsClicked && this.m_filterType != NetPlayScreen.FilterType.Community)
				{
					this.m_isLoadingList = true;
					this.m_filterType = NetPlayScreen.FilterType.Community;
					this.RefreshConnects();
				}
				if (this.m_filter1Button.IsClicked && this.m_filterType != NetPlayScreen.FilterType.CommunityOther)
				{
					this.m_isLoadingList = true;
					this.m_filterType = NetPlayScreen.FilterType.CommunityOther;
					this.RefreshConnects();
				}
				if (this.m_filter2Button.IsClicked && this.m_filterType != NetPlayScreen.FilterType.Collect)
				{
					this.m_isLoadingList = true;
					this.m_filterType = NetPlayScreen.FilterType.Collect;
					this.RefreshConnects();
				}
				if (this.m_filter3Button.IsClicked && this.m_filterType != NetPlayScreen.FilterType.Local)
				{
					this.m_isLoadingList = true;
					this.m_filterType = NetPlayScreen.FilterType.Local;
					this.RefreshConnects();
				}
				if (base.Input.Back || base.Input.Cancel || this.Children.Find<ButtonWidget>("TopBar.Back", true).IsClicked)
				{
					ScreensManager.SwitchScreen("MainMenu", Array.Empty<object>());
					this.m_worldsListWidget.SelectedItem = null;
				}
			}
			catch (Exception e)
			{
				Log.Warning(e.Message);
			}
		}

		// Token: 0x0400063A RID: 1594
		public static string fName = "NetPlayScreen";

		// Token: 0x0400063B RID: 1595
		public ListPanelWidget m_worldsListWidget;

		// Token: 0x0400063C RID: 1596
		public static Dictionary<string, string> IpToDNS = new Dictionary<string, string>();

		// Token: 0x0400063D RID: 1597
		public static Dictionary<string, string> DNSToName = new Dictionary<string, string>();

		// Token: 0x0400063E RID: 1598
		public List<Thread> runningTasks = new List<Thread>();

		// Token: 0x0400063F RID: 1599
		public bool lookingForServer;

		// Token: 0x04000640 RID: 1600
		public NetPlayScreen.FilterType m_filterType;

		// Token: 0x04000641 RID: 1601
		public ButtonWidget m_filter0Button;

		// Token: 0x04000642 RID: 1602
		public ButtonWidget m_filter1Button;

		// Token: 0x04000643 RID: 1603
		public ButtonWidget m_filter2Button;

		// Token: 0x04000644 RID: 1604
		public ButtonWidget m_filter3Button;

		// Token: 0x04000645 RID: 1605
		public ButtonWidget m_collectButton;

		// Token: 0x04000646 RID: 1606
		public ButtonWidget m_addButton;

		// Token: 0x04000647 RID: 1607
		public ButtonWidget m_removeButton;

		// Token: 0x04000648 RID: 1608
		public ButtonWidget m_refreshButton;

		// Token: 0x04000649 RID: 1609
		public LabelWidget m_topBarLabel;

		// Token: 0x0400064A RID: 1610
		public float m_refreshTime;

		// Token: 0x0400064B RID: 1611
		public bool m_isLoadingList;

		// Token: 0x02000598 RID: 1432
		public enum ConnectState
		{
			// Token: 0x04001EC9 RID: 7881
			Unavaliable,
			// Token: 0x04001ECA RID: 7882
			Checking,
			// Token: 0x04001ECB RID: 7883
			Avaliable
		}

		// Token: 0x02000599 RID: 1433
		public enum FilterType
		{
			// Token: 0x04001ECD RID: 7885
			Collect,
			// Token: 0x04001ECE RID: 7886
			Local,
			// Token: 0x04001ECF RID: 7887
			Community,
			// Token: 0x04001ED0 RID: 7888
			CommunityOther
		}

		// Token: 0x0200059A RID: 1434
		public class ServerList
		{
			// Token: 0x04001ED1 RID: 7889
			public List<NetPlayScreen.Connect> list;
		}

		// Token: 0x0200059B RID: 1435
		public class Connect
		{
			// Token: 0x06002D4D RID: 11597 RVA: 0x0015F1AE File Offset: 0x0015D3AE
			public override int GetHashCode()
			{
				return this.ip.GetHashCode();
			}

			// Token: 0x06002D4E RID: 11598 RVA: 0x0015F1BC File Offset: 0x0015D3BC
			public override bool Equals(object obj)
			{
				NetPlayScreen.Connect connect = (NetPlayScreen.Connect)obj;
				return connect != null && connect.ip == this.ip;
			}

			// Token: 0x06002D4F RID: 11599 RVA: 0x0015F1E6 File Offset: 0x0015D3E6
			public override string ToString()
			{
				return this.name ?? "";
			}

			// Token: 0x04001ED2 RID: 7890
			public string name;

			// Token: 0x04001ED3 RID: 7891
			public string ip;

			// Token: 0x04001ED4 RID: 7892
			public string version;

			// Token: 0x04001ED5 RID: 7893
			public ushort playerCount;

			// Token: 0x04001ED6 RID: 7894
			public NetPlayScreen.ConnectState state;

			// Token: 0x04001ED7 RID: 7895
			public float TimeOfDay;

			// Token: 0x04001ED8 RID: 7896
			public string ValidTime;

			// Token: 0x04001ED9 RID: 7897
			public long usedTime;

			// Token: 0x04001EDA RID: 7898
			public GameMode gameMode;

			// Token: 0x04001EDB RID: 7899
			public bool HasPassword;

			// Token: 0x04001EDC RID: 7900
			public ushort maxCount;

			// Token: 0x04001EDD RID: 7901
			public bool IsNeedLoginCommunity;

			// Token: 0x04001EDE RID: 7902
			public string savedPassword = string.Empty;

			// Token: 0x04001EDF RID: 7903
			public bool fromBroadcast;

			// Token: 0x04001EE0 RID: 7904
			public bool fromCollect;

			// Token: 0x04001EE1 RID: 7905
			public bool fromLocal;

			// Token: 0x04001EE2 RID: 7906
			public bool fromCommunity;

			// Token: 0x04001EE3 RID: 7907
			public bool fromCommunityOther;

			// Token: 0x04001EE4 RID: 7908
			public long level;

			// Token: 0x04001EE5 RID: 7909
			public string modServerAddress;

			// Token: 0x04001EE6 RID: 7910
			public Season season;

			// Token: 0x04001EE7 RID: 7911
			public float timeOfSeason;
		}
	}
}
