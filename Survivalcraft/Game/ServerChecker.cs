using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Threading;
using Engine;
using Game.NetWork;
using Game.NetWork.Packages;
using LiteNetLib;

namespace Game
{
	// Token: 0x02000163 RID: 355
	public class ServerChecker
	{
		// Token: 0x14000002 RID: 2
		// (add) Token: 0x06000780 RID: 1920 RVA: 0x0002D36C File Offset: 0x0002B56C
		// (remove) Token: 0x06000781 RID: 1921 RVA: 0x0002D3A4 File Offset: 0x0002B5A4
		public event Action OnServerStatusUpdated;

		// Token: 0x06000782 RID: 1922 RVA: 0x0002D3DC File Offset: 0x0002B5DC
		public void StartServerChecking(List<SimpleServer> servers)
		{
			this.StopAllCheckTasks();
			for (int i = 0; i < servers.Count; i++)
			{
				int index = i;
				SimpleServer server = servers[index];
				Thread delayedCheckThread = new Thread(delegate()
				{
					this.CheckServerInfo(server);
				})
				{
					IsBackground = true
				};
				delayedCheckThread.Start();
				this.m_runningTasks.Add(delayedCheckThread);
			}
		}

		// Token: 0x06000783 RID: 1923 RVA: 0x0002D448 File Offset: 0x0002B648
		public void CheckServerInfo(SimpleServer server)
		{
			EventBasedNetListener listener = new EventBasedNetListener();
			NetManager net = new NetManager(listener, null)
			{
				ReuseAddress = true
			};
			try
			{
				server.State = ServerState.Checking;
				net.UnconnectedMessagesEnabled = true;
				net.Start();
				bool received = false;
				IPEndPoint endpoint;
				if (CommonLib.Resolve(server.Address, out endpoint))
				{
					Stopwatch stopwatch = Stopwatch.StartNew();
					listener.NetworkReceiveUnconnectedEvent += delegate(IPEndPoint ep, NetPacketReader reader, UnconnectedMessageType messageType)
					{
						if (ep.Address.Equals(endpoint.Address))
						{
							try
							{
								ServerInfoPackage serverInfoPackage = PackageManager.DecodePackage<ServerInfoPackage>(null, reader, null, null, ep);
								object updateLock3 = this.m_updateLock;
								lock (updateLock3)
								{
									server.State = ServerState.Online;
									server.Ping = stopwatch.ElapsedMilliseconds;
									server.PlayerCount = serverInfoPackage.m_clientCount;
									server.MaxPlayerCount = serverInfoPackage.m_maxPlayerCount;
									server.GameMode = serverInfoPackage.m_gameMode;
									server.TimeOfDay = serverInfoPackage.m_timeOfDay;
									server.Season = serverInfoPackage.Season;
									server.TimeOfSeason = serverInfoPackage.TimeOfSeason;
									server.HasPassword = serverInfoPackage.m_needPasswd;
									server.IsNeedLoginCommunity = serverInfoPackage.m_needLogin;
									server.Version = serverInfoPackage.m_version;
								}
								received = true;
								Action onServerStatusUpdated3 = this.OnServerStatusUpdated;
								if (onServerStatusUpdated3 != null)
								{
									onServerStatusUpdated3();
								}
							}
							catch (Exception ex)
							{
								Log.Error("解析服务器信息包失败: " + ex.Message);
							}
						}
					};
					NetNode.SendWriterFromPackage(net, new IPackage[]
					{
						new ServerInfoPackage(true)
					}, endpoint);
					while (stopwatch.ElapsedMilliseconds < 500L && !received)
					{
						net.PollEvents();
						Thread.Sleep(1);
					}
				}
				if (!received)
				{
					object updateLock = this.m_updateLock;
					lock (updateLock)
					{
						server.State = ServerState.Offline;
					}
					Action onServerStatusUpdated = this.OnServerStatusUpdated;
					if (onServerStatusUpdated != null)
					{
						onServerStatusUpdated();
					}
				}
			}
			catch
			{
				object updateLock2 = this.m_updateLock;
				lock (updateLock2)
				{
					server.State = ServerState.Offline;
				}
				Action onServerStatusUpdated2 = this.OnServerStatusUpdated;
				if (onServerStatusUpdated2 != null)
				{
					onServerStatusUpdated2();
				}
			}
			finally
			{
				net.Stop();
			}
		}

		// Token: 0x06000784 RID: 1924 RVA: 0x0002D60C File Offset: 0x0002B80C
		public void StopAllCheckTasks()
		{
			try
			{
				foreach (Thread task in this.m_runningTasks)
				{
					if (task != null)
					{
						bool isAlive = task.IsAlive;
					}
				}
				this.m_runningTasks.Clear();
			}
			catch (Exception ex)
			{
				Log.Error("停止检查任务失败: " + ex.Message);
			}
		}

		// Token: 0x06000785 RID: 1925 RVA: 0x0002D694 File Offset: 0x0002B894
		public void CheckSingleServerAsync(SimpleServer server)
		{
			Thread checkThread = new Thread(delegate()
			{
				this.CheckServerInfo(server);
			})
			{
				IsBackground = true
			};
			checkThread.Start();
			this.m_runningTasks.Add(checkThread);
		}

		// Token: 0x06000786 RID: 1926 RVA: 0x0002D6E0 File Offset: 0x0002B8E0
		public void DiscoverLocalServers(List<SimpleServer> servers, Action onCompleted = null)
		{
			Thread discoveryThread = new Thread(delegate()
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
					Stopwatch stopwatch = Stopwatch.StartNew();
					listener.NetworkReceiveUnconnectedEvent += delegate(IPEndPoint ep, NetPacketReader reader, UnconnectedMessageType messageType)
					{
						if (ep.Address.AddressFamily != AddressFamily.InterNetwork)
						{
							return;
						}
						try
						{
							ServerInfoPackage serverInfoPackage = PackageManager.DecodePackage<ServerInfoPackage>(null, reader, null, null, ep);
							string serverAddress = string.Format("{0}:{1}", ep.Address, ep.Port);
							SimpleServer existingServer = servers.FirstOrDefault((SimpleServer s) => s.HasSameAddress(serverAddress));
							if (existingServer == null)
							{
								SimpleServer localServer = new SimpleServer
								{
									Name = string.Format("本地房间 {0}", ep.Address),
									Address = serverAddress,
									State = ServerState.Online,
									IsLocalDiscovered = true,
									Ping = stopwatch.ElapsedMilliseconds,
									PlayerCount = serverInfoPackage.m_clientCount,
									MaxPlayerCount = serverInfoPackage.m_maxPlayerCount,
									GameMode = serverInfoPackage.m_gameMode,
									TimeOfDay = serverInfoPackage.m_timeOfDay,
									Season = serverInfoPackage.Season,
									TimeOfSeason = serverInfoPackage.TimeOfSeason,
									HasPassword = serverInfoPackage.m_needPasswd,
									IsNeedLoginCommunity = serverInfoPackage.m_needLogin,
									Version = serverInfoPackage.m_version
								};
								object updateLock = this.m_updateLock;
								lock (updateLock)
								{
									servers.Add(localServer);
								}
								Log.Information("发现本地服务器: " + serverAddress);
							}
							else if (!existingServer.IsLocalDiscovered)
							{
								object updateLock2 = this.m_updateLock;
								lock (updateLock2)
								{
									existingServer.IsLocalDiscovered = true;
									existingServer.State = ServerState.Online;
									existingServer.Ping = stopwatch.ElapsedMilliseconds;
									existingServer.PlayerCount = serverInfoPackage.m_clientCount;
									existingServer.MaxPlayerCount = serverInfoPackage.m_maxPlayerCount;
									existingServer.GameMode = serverInfoPackage.m_gameMode;
									existingServer.TimeOfDay = serverInfoPackage.m_timeOfDay;
									existingServer.Season = serverInfoPackage.Season;
									existingServer.TimeOfSeason = serverInfoPackage.TimeOfSeason;
									existingServer.HasPassword = serverInfoPackage.m_needPasswd;
									existingServer.IsNeedLoginCommunity = serverInfoPackage.m_needLogin;
									existingServer.Version = serverInfoPackage.m_version;
								}
								Log.Information("更新服务器为本地发现: " + serverAddress);
							}
							received = true;
							Action onServerStatusUpdated = this.OnServerStatusUpdated;
							if (onServerStatusUpdated != null)
							{
								onServerStatusUpdated();
							}
						}
						catch (Exception ex2)
						{
							Log.Error("处理本地服务器发现失败: " + ex2.Message);
						}
					};
					NetNode.SendWriterFromPackage(net, new IPackage[]
					{
						new ServerInfoPackage(true)
					}, null);
					while (stopwatch.ElapsedMilliseconds < 500L)
					{
						net.PollEvents();
						Thread.Sleep(1);
					}
					Log.Information(string.Format("本地服务器发现完成，耗时: {0}ms", stopwatch.ElapsedMilliseconds));
				}
				catch (Exception ex)
				{
					Log.Error("本地服务器发现失败: " + ex.Message);
				}
				finally
				{
					net.Stop();
					Action onCompleted2 = onCompleted;
					if (onCompleted2 != null)
					{
						onCompleted2();
					}
				}
			})
			{
				IsBackground = true
			};
			discoveryThread.Start();
			this.m_runningTasks.Add(discoveryThread);
		}

		// Token: 0x06000787 RID: 1927 RVA: 0x0002D733 File Offset: 0x0002B933
		public void Dispose()
		{
			this.StopAllCheckTasks();
		}

		// Token: 0x04000385 RID: 901
		private List<Thread> m_runningTasks = new List<Thread>();

		// Token: 0x04000386 RID: 902
		private readonly object m_updateLock = new object();
	}
}
