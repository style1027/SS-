using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using Engine;
using Game.NetWork.ModFileService;
using Game.NetWork.Packages;
using Game.Server;
using LiteNetLib;
using LiteNetLib.Utils;

namespace Game.NetWork
{
	// Token: 0x02000468 RID: 1128
	public class NetNode
	{
		// Token: 0x17000661 RID: 1633
		// (get) Token: 0x0600269A RID: 9882 RVA: 0x00145431 File Offset: 0x00143631
		// (set) Token: 0x0600269B RID: 9883 RVA: 0x00145439 File Offset: 0x00143639
		public Client Self { get; set; }

		// Token: 0x17000662 RID: 1634
		// (get) Token: 0x0600269C RID: 9884 RVA: 0x00145442 File Offset: 0x00143642
		// (set) Token: 0x0600269D RID: 9885 RVA: 0x0014544A File Offset: 0x0014364A
		public Client Server { get; set; }

		// Token: 0x17000663 RID: 1635
		// (get) Token: 0x0600269E RID: 9886 RVA: 0x00145453 File Offset: 0x00143653
		// (set) Token: 0x0600269F RID: 9887 RVA: 0x0014545B File Offset: 0x0014365B
		public string Error { get; private set; }

		// Token: 0x17000664 RID: 1636
		// (get) Token: 0x060026A0 RID: 9888 RVA: 0x00145464 File Offset: 0x00143664
		// (set) Token: 0x060026A1 RID: 9889 RVA: 0x0014546C File Offset: 0x0014366C
		public NetNode.Stage CurrentStage { get; set; }

		// Token: 0x17000665 RID: 1637
		// (get) Token: 0x060026A2 RID: 9890 RVA: 0x00145475 File Offset: 0x00143675
		public bool IsConnected
		{
			get
			{
				return this.CurrentStage == NetNode.Stage.Connected;
			}
		}

		// Token: 0x17000666 RID: 1638
		// (get) Token: 0x060026A3 RID: 9891 RVA: 0x00145480 File Offset: 0x00143680
		public bool IsServer
		{
			get
			{
				return this.CurrentStage == NetNode.Stage.Connected && this.Self == this.Server;
			}
		}

		// Token: 0x17000667 RID: 1639
		// (get) Token: 0x060026A4 RID: 9892 RVA: 0x0014549E File Offset: 0x0014369E
		public int ClientCount
		{
			get
			{
				return this.Peers.Count<Client>();
			}
		}

		// Token: 0x17000668 RID: 1640
		// (get) Token: 0x060026A5 RID: 9893 RVA: 0x001454AB File Offset: 0x001436AB
		private Client pendingClient
		{
			get
			{
				NetPeer netPeer = this.pendingPeer;
				return (Client)((netPeer != null) ? netPeer.Tag : null);
			}
		}

		// Token: 0x17000669 RID: 1641
		// (get) Token: 0x060026A6 RID: 9894 RVA: 0x001454C4 File Offset: 0x001436C4
		public IEnumerable<Client> Peers
		{
			get
			{
				return from c in this.Clients.Values
				where c != this.Self
				select c;
			}
		}

		// Token: 0x14000031 RID: 49
		// (add) Token: 0x060026A7 RID: 9895 RVA: 0x001454E4 File Offset: 0x001436E4
		// (remove) Token: 0x060026A8 RID: 9896 RVA: 0x0014551C File Offset: 0x0014371C
		public event Action<NetNode, IEnumerable<IPackage>> OnRecieve;

		// Token: 0x060026A9 RID: 9897 RVA: 0x00145554 File Offset: 0x00143754
		public NetNode()
		{
			this.listener = new EventBasedNetListener();
			this.netManager = new NetManager(this.listener, null)
			{
				MaxConnectAttempts = 6,
				DisconnectTimeout = 10000,
				UnconnectedMessagesEnabled = true,
				UseSafeMtu = true,
				UpdateTime = 25,
				ReuseAddress = true
			};
			EventBasedNetListener broadcastListener = new EventBasedNetListener();
			broadcastListener.NetworkReceiveUnconnectedEvent += this.HanldeBroadcastUnconnectedEvent;
			this.broadcastNetManager = new NetManager(broadcastListener, null);
			this.broadcastNetManager.UnconnectedMessagesEnabled = true;
			this.broadcastNetManager.BroadcastReceiveEnabled = true;
		}

		// Token: 0x060026AA RID: 9898 RVA: 0x00145630 File Offset: 0x00143830
		public void QueuePackage(IPackage package)
		{
			List<IPackage> pendingPackages = this.PendingPackages;
			lock (pendingPackages)
			{
				this.PendingPackages.Add(package);
			}
		}

		// Token: 0x060026AB RID: 9899 RVA: 0x00145678 File Offset: 0x00143878
		private byte FindUnusedIndex()
		{
			for (byte i = 0; i < 255; i += 1)
			{
				if (!this.Clients.ContainsKey((int)i))
				{
					return i;
				}
			}
			throw new Exception("服务器连接人数已满");
		}

		// Token: 0x060026AC RID: 9900 RVA: 0x001456B0 File Offset: 0x001438B0
		public Client CreateClient(NetPeer peer, Guid tokenId, Guid guid, string dataId, string nickname)
		{
			if (!this.IsServer)
			{
				throw new InvalidOperationException("creating client as non-server");
			}
			foreach (Client p in this.Peers)
			{
				if (p.GUID == guid)
				{
					this.RemoveClient(p, "账号从其它设备登录");
				}
			}
			Client c = new Client(peer, this.FindUnusedIndex(), tokenId, guid, ProjectNet.project, dataId, nickname);
			peer.Tag = c;
			return c;
		}

		// Token: 0x060026AD RID: 9901 RVA: 0x00145744 File Offset: 0x00143944
		public void AddClient(Client c)
		{
			if (CommonLib.WorkType != WorkType.Server)
			{
				this.Clients[(int)c.ID] = c;
				return;
			}
			List<int> toRemove = new List<int>();
			foreach (KeyValuePair<int, Client> pair in this.Clients)
			{
				if (pair.Value.GUID == c.GUID)
				{
					toRemove.Add(pair.Key);
				}
			}
			foreach (int i in toRemove)
			{
				this.RemoveClient(this.Clients[i], "玩家从其他地方登录");
			}
			if (this.Clients.ContainsKey((int)c.ID))
			{
				this.RemoveClient(this.Clients[(int)c.ID], "检测到重复的ClientID，请重新连接");
				return;
			}
			this.Clients[(int)c.ID] = c;
		}

		// Token: 0x060026AE RID: 9902 RVA: 0x00145868 File Offset: 0x00143A68
		public void RemoveClient(Client c, string reason = null)
		{
			if (this.ClientsToRemove.ContainsKey(c))
			{
				if (string.IsNullOrEmpty(reason))
				{
					Dictionary<Client, string> clientsToRemove = this.ClientsToRemove;
					clientsToRemove[c] = clientsToRemove[c] + "\n" + reason;
					return;
				}
			}
			else
			{
				this.ClientsToRemove[c] = (reason ?? string.Empty);
			}
		}

		// Token: 0x060026AF RID: 9903 RVA: 0x001458C4 File Offset: 0x00143AC4
		public void RemoveClientImmediate(Client c, string reason = null)
		{
			if (c == this.Self)
			{
				this.Stop(null);
				return;
			}
			if (c.Peer != null && c.Peer.ConnectionState != ConnectionState.Disconnected)
			{
				if (string.IsNullOrEmpty(reason))
				{
					c.Peer.Disconnect();
				}
				else
				{
					c.Peer.Disconnect(NetDataWriter.FromString(reason));
				}
			}
			if (c == this.Server)
			{
				this.Stop(null);
				this.CurrentStage = NetNode.Stage.NotConnected;
				return;
			}
			if (this.Clients.ContainsKey((int)c.ID))
			{
				if (this.IsServer)
				{
					this.QueuePackage(new ClientPackage(c.ID));
				}
				c.State = ClientState.NotConnected;
				Action<Client> onClientStateChanged = this.OnClientStateChanged;
				if (onClientStateChanged != null)
				{
					onClientStateChanged(c);
				}
				this.Clients.Remove((int)c.ID);
			}
		}

		// Token: 0x060026B0 RID: 9904 RVA: 0x00145998 File Offset: 0x00143B98
		public void RemoveAllClients(string reason = null)
		{
			List<Client> cs = new List<Client>(this.Clients.Values);
			foreach (Client c in cs)
			{
				if (!(c == this.Self))
				{
					if (c.Peer != null && c.Peer.ConnectionState != ConnectionState.Disconnected)
					{
						if (reason != null)
						{
							c.Peer.Disconnect(NetDataWriter.FromString(reason));
						}
						else
						{
							c.Peer.Disconnect();
						}
					}
					this.Clients.Remove((int)c.ID);
					c.State = ClientState.NotConnected;
				}
			}
		}

		// Token: 0x060026B1 RID: 9905 RVA: 0x00145A50 File Offset: 0x00143C50
		public Client GetClientByID(byte id)
		{
			if (this.Clients.ContainsKey((int)id))
			{
				return this.Clients[(int)id];
			}
			return null;
		}

		// Token: 0x060026B2 RID: 9906 RVA: 0x00145A70 File Offset: 0x00143C70
		public Client GetClientByGUID(Guid? guid)
		{
			return this.Clients.Values.FirstOrDefault((Client c) => c.GUID == guid);
		}

		// Token: 0x060026B3 RID: 9907 RVA: 0x00145AA6 File Offset: 0x00143CA6
		public void HanldeUnconnectedEvent(IPEndPoint ip, NetPacketReader reader, UnconnectedMessageType messageType)
		{
			this.UnconnectedReceiveEvent(ip, reader, false);
		}

		// Token: 0x060026B4 RID: 9908 RVA: 0x00145AB1 File Offset: 0x00143CB1
		public void HanldeBroadcastUnconnectedEvent(IPEndPoint ip, NetPacketReader reader, UnconnectedMessageType messageType)
		{
			this.UnconnectedReceiveEvent(ip, reader, true);
		}

		// Token: 0x060026B5 RID: 9909 RVA: 0x00145ABC File Offset: 0x00143CBC
		private void PeerDisconnectedEvent(NetPeer peer, DisconnectInfo disconnectInfo)
		{
			Log.Information(string.Format("{0}连接关闭: ", peer.EndPoint) + disconnectInfo.Reason.ToString());
			string str;
			if (disconnectInfo.AdditionalData != null && disconnectInfo.AdditionalData.TryGetString(out str))
			{
				Log.Information("----Additional message----");
				Log.Information(str);
				Log.Information("----End of message----");
			}
			else
			{
				str = disconnectInfo.Reason.ToString();
			}
			if (CommonLib.WorkType == WorkType.Client)
			{
				this.Stop(str);
				return;
			}
			Client client = peer.Tag as Client;
			if (client != null)
			{
				client.State = ClientState.NotConnected;
				this.RemoveClientImmediate(client, null);
				Action<Client> onClientStateChanged = this.OnClientStateChanged;
				if (onClientStateChanged != null)
				{
					onClientStateChanged(client);
				}
				if (peer == this.pendingPeer)
				{
					this.pendingPeer = null;
					this.agreeOnPendingPeer.Clear();
					return;
				}
				this.agreeOnPendingPeer.Remove(client.ID);
				this.DeliveryEvent(null, null);
			}
		}

		// Token: 0x060026B6 RID: 9910 RVA: 0x00145BB8 File Offset: 0x00143DB8
		private void UnconnectedReceiveEvent(IPEndPoint remoteEndPoint, NetPacketReader reader, bool fromBroadcast)
		{
			if (this.CurrentStage == NetNode.Stage.NotConnected)
			{
				return;
			}
			List<IPackage> list = PackageManager.DecodePackages(this, reader, null, null, remoteEndPoint);
			try
			{
				foreach (IPackage c in list)
				{
					c.From.IsLocalRemote = fromBroadcast;
					try
					{
						c.Handle(null, this, this.IsServer);
					}
					catch (Exception e)
					{
						Log.Error(string.Format("[{0}]{1}", c.GetType().Name, e.Message));
					}
				}
			}
			catch
			{
			}
			finally
			{
				reader.Recycle();
			}
		}

		// Token: 0x060026B7 RID: 9911 RVA: 0x00145C84 File Offset: 0x00143E84
		public void AddPendingHanldePackage(IPackage package)
		{
			this.PendingHanldePackages.Add(package);
		}

		// Token: 0x060026B8 RID: 9912 RVA: 0x00145C94 File Offset: 0x00143E94
		private void NetworkReceiveEvent(NetPeer peer, NetPacketReader reader, DeliveryMethod deliveryMethod)
		{
			if (this.CurrentStage == NetNode.Stage.NotConnected)
			{
				return;
			}
			Client fromClient = peer.Tag as Client;
			List<IPackage> list = PackageManager.DecodePackages(this, reader, peer, null, null);
			list.InsertRange(0, this.PendingHanldePackages);
			this.PendingHanldePackages.Clear();
			try
			{
				if (this.OnRecieve == null)
				{
					this.PendingHanldePackages.AddRange(list);
				}
				else
				{
					Action<NetNode, IEnumerable<IPackage>> onRecieve = this.OnRecieve;
					if (onRecieve != null)
					{
						onRecieve(this, list);
					}
				}
			}
			catch (Exception e)
			{
				Log.Error(e);
				this.RemoveClient(fromClient, "Error On RecieveEvent:\n" + e.ToString());
			}
			finally
			{
				reader.Recycle();
			}
		}

		// Token: 0x060026B9 RID: 9913 RVA: 0x00145D48 File Offset: 0x00143F48
		public void HandleConnectionReject(IPEndPoint sender, NetDataReader reader, UnconnectedMessageType type)
		{
			try
			{
				ConnectionRejectPackage rejectPackage = PackageManager.DecodePackage<ConnectionRejectPackage>(this, reader, null, null, sender);
				rejectPackage.Handle(null, this, this.IsServer);
			}
			catch
			{
			}
		}

		// Token: 0x060026BA RID: 9914 RVA: 0x00145D84 File Offset: 0x00143F84
		private void ConnectionRequestEvent(ConnectionRequest request)
		{
			string str = "接收到连接请求 ";
			IPEndPoint remoteEndPoint = request.RemoteEndPoint;
			Log.Information(str + ((remoteEndPoint != null) ? remoteEndPoint.ToString() : null));
			if (BanEventManager.IsBanIp(request.RemoteEndPoint.Address.ToString(), this, request))
			{
				return;
			}
			if (ProjectNet.project == null)
			{
				this.SendWriterFromPackage(new ConnectionRejectPackage("请等待服务器启动完成后加入"), request, true);
				return;
			}
			if (this.pendingClient != null)
			{
				Log.Information(string.Format("Too Many Request And Reject Current Request:{0}", request.RemoteEndPoint));
				Log.Information(string.Format("Current Pending Client:{0}", this.pendingClient));
				this.SendWriterFromPackage(new ConnectionRejectPackage(string.Format("当前服务器连接请求太多，请稍候再试，等待客户端回应数{0}", this.agreeOnPendingPeer.Count)), request, true);
				return;
			}
			try
			{
				ConnectionRequestPackage requestPackage = PackageManager.DecodePackage<ConnectionRequestPackage>(this, request.Data, null, request, null);
				requestPackage.Handle(ProjectNet.project, this, true);
			}
			catch (Exception e)
			{
				this.SendWriterFromPackage(new ConnectionRejectPackage("错误的连接请求数据包:" + e.Message), request, true);
				Log.Information("ConnectionRequestEvent Error:" + e.StackTrace);
			}
		}

		// Token: 0x060026BB RID: 9915 RVA: 0x00145EAC File Offset: 0x001440AC
		public void StartLocal()
		{
			this.Clients.Clear();
			this.Self = new Client(new Guid(SettingsManager.OnlineAccessToken), ProjectNet.project);
			this.AddClient(this.Self);
		}

		// Token: 0x060026BC RID: 9916 RVA: 0x00145EE0 File Offset: 0x001440E0
		public bool StartServer(int port, int? broadcastPort)
		{
			if (this.netManager.IsRunning)
			{
				this.StopImmediate();
				throw new InvalidOperationException("已经开启服务器");
			}
			try
			{
				this.isStopping = false;
				this.StartLocal();
				bool flag = this.netManager.Start(port);
				if (broadcastPort != null)
				{
					flag &= this.broadcastNetManager.Start(broadcastPort.Value);
				}
				if (flag)
				{
					if (SettingsManager.StartModServer && !string.IsNullOrEmpty(SettingsManager.ModServerAddress))
					{
						ModFileServer.StartServer(SettingsManager.ModServerAddress);
						Log.Information("模组服务器已开启");
					}
					if (!string.IsNullOrEmpty(SettingsManager.ModServerAddress))
					{
						Log.Information("模组服务器已被指定为: " + SettingsManager.ModServerAddress);
					}
					Log.Information(string.Format("开启服务器成功，端口 {0}", this.netManager.LocalPort));
					Window.Frame += this.Update;
					Window.Closed += this.StopImmediate;
					this.listener.ConnectionRequestEvent += this.ConnectionRequestEvent;
					this.listener.NetworkReceiveUnconnectedEvent += this.HanldeUnconnectedEvent;
					this.listener.NetworkReceiveEvent += this.NetworkReceiveEvent;
					this.listener.PeerDisconnectedEvent += this.PeerDisconnectedEvent;
					this.listener.DeliveryEvent += this.DeliveryEvent;
					this.CurrentStage = NetNode.Stage.Connected;
					this.Server = this.Self;
					CommonLib.WorkType = WorkType.Server;
				}
				else
				{
					this.CurrentStage = NetNode.Stage.NotConnected;
					this.Stop(null);
				}
			}
			catch (Exception e)
			{
				Log.Error(e.Message);
			}
			return this.CurrentStage == NetNode.Stage.Connected;
		}

		// Token: 0x060026BD RID: 9917 RVA: 0x001460A4 File Offset: 0x001442A4
		public void ConnectServer(IPEndPoint ep, string passwd = "")
		{
			try
			{
				this.isStopping = false;
				Log.Information(string.Format("connecting to server at {0}", ep.Address));
				this.Clients.Clear();
				this.netManager.Start();
				this.TokenId = Guid.NewGuid();
				this.SendWriterFromPackage(new ConnectionRequestPackage(this.TokenId, "x25.01.17", SettingsManager.CommunityAccessUser, SettingsManager.OnlineAccessToken, passwd, ModsManager.ModList), ep, false);
				this.listener.NetworkReceiveUnconnectedEvent -= new EventBasedNetListener.OnNetworkReceiveUnconnected(this.HandleConnectionReject);
				this.listener.NetworkReceiveEvent += this.NetworkReceiveEvent;
				this.listener.ConnectionRequestEvent += this.ConnectionRequestEvent;
				this.listener.NetworkReceiveUnconnectedEvent += this.HanldeUnconnectedEvent;
				this.listener.PeerDisconnectedEvent += this.PeerDisconnectedEvent;
				this.listener.NetworkErrorEvent += delegate(IPEndPoint obj, SocketError arg)
				{
					Log.Information("连接错误" + arg.ToString());
					this.Stop(arg.ToString());
				};
				this.CurrentStage = NetNode.Stage.WaitForClientList;
				CommonLib.WorkType = WorkType.Client;
				Window.Frame += this.Update;
				Window.Closed += this.StopImmediate;
			}
			catch
			{
				this.CurrentStage = NetNode.Stage.NotConnected;
			}
		}

		// Token: 0x060026BE RID: 9918 RVA: 0x001461F8 File Offset: 0x001443F8
		public void DeliveryEvent(NetPeer peer, object userData)
		{
			NetPeer netPeer = userData as NetPeer;
			if (netPeer != null)
			{
				Client client = netPeer.Tag as Client;
				if (client != null)
				{
					this.agreeOnPendingPeer.Remove(client.ID);
				}
			}
			if (this.agreeOnPendingPeer.Count == 0 && this.pendingClient != null)
			{
				this.AddClient(this.pendingClient);
				this.QueuePackage(new ClientPackage(this.Clients.Values)
				{
					To = this.pendingClient
				});
				this.pendingPeer = null;
			}
		}

		// Token: 0x060026BF RID: 9919 RVA: 0x00146280 File Offset: 0x00144480
		public void Stop(string error = null)
		{
			this.isStopping = true;
			this.Error = error;
		}

		// Token: 0x060026C0 RID: 9920 RVA: 0x00146290 File Offset: 0x00144490
		public void StopImmediate()
		{
			try
			{
				if (this.pendingPeer != null)
				{
					this.pendingPeer = null;
				}
				this.agreeOnPendingPeer.Clear();
				this.PendingPackages.Clear();
				if (this.broadcastNetManager.IsRunning)
				{
					this.broadcastNetManager.Stop();
				}
				if (CommonLib.WorkType == WorkType.Server)
				{
					this.RemoveAllClients("服务器主动关闭");
				}
				if (this.netManager.IsRunning)
				{
					this.netManager.Stop(true);
				}
			}
			catch (Exception e)
			{
				Log.Error(e);
			}
			finally
			{
				Window.Closed -= this.StopImmediate;
				Window.Frame -= this.Update;
				this.listener.ClearConnectionRequestEvent();
				this.listener.ClearNetworkReceiveUnconnectedEvent();
				this.listener.ClearNetworkReceiveEvent();
				this.listener.ClearPeerDisconnectedEvent();
				this.listener.ClearDeliveryEvent();
				this.listener.ClearPeerConnectedEvent();
				this.OnRecieve = null;
				this.OnClientStateChanged = null;
				this.CurrentStage = NetNode.Stage.NotConnected;
				CommonLib.WorkType = WorkType.Local;
				if (this.Error != null)
				{
					DialogsManager.Confirm(this.Error, delegate(MessageDialogButton btn)
					{
						ScreensManager.SwitchScreen("MainMenu", Array.Empty<object>());
					}, null);
				}
			}
		}

		// Token: 0x060026C1 RID: 9921 RVA: 0x001463E8 File Offset: 0x001445E8
		public void TurnOnPackageHanlde(ProjectNet projectNet)
		{
			CommonLib.Net.OnRecieve += delegate(NetNode node, IEnumerable<IPackage> list)
			{
				foreach (IPackage c in list)
				{
					try
					{
						c.Handle(projectNet, node, this.IsServer);
					}
					catch (Exception e)
					{
						Log.Error(string.Format("[{0}]{1}", c.GetType().Name, e.Message));
					}
				}
			};
		}

		// Token: 0x060026C2 RID: 9922 RVA: 0x0014641F File Offset: 0x0014461F
		public void SendWriterFromPackage(IPackage package, IPEndPoint endPoint, bool isSend = true)
		{
			this.SendWriterFromPackages(new IPackage[]
			{
				package
			}, null, null, endPoint, isSend);
		}

		// Token: 0x060026C3 RID: 9923 RVA: 0x00146435 File Offset: 0x00144635
		public void SendWriterFromPackage(IPackage package, NetPeer netPeer, bool useDeliveryEvent = false)
		{
			this.SendWriterFromPackages(new IPackage[]
			{
				package
			}, netPeer, null, null, useDeliveryEvent);
		}

		// Token: 0x060026C4 RID: 9924 RVA: 0x0014644B File Offset: 0x0014464B
		public void SendWriterFromPackage(IPackage package, ConnectionRequest request, bool reject)
		{
			if (reject)
			{
				request.Reject();
			}
			this.SendWriterFromPackages(new IPackage[]
			{
				package
			}, null, request, null, false);
		}

		// Token: 0x060026C5 RID: 9925 RVA: 0x0014646C File Offset: 0x0014466C
		public void SendWriterFromPackages(IEnumerable<IPackage> packages, NetPeer netPeer = null, ConnectionRequest request = null, IPEndPoint iPEndPoint = null, bool useDeliveryEvent = false)
		{
			PackageStreamWriter writer = new PackageStreamWriter();
			writer.IsServer = this.IsServer;
			writer.Project = ProjectNet.project;
			foreach (IPackage package in packages)
			{
				writer.Write(136);
				writer.Write(package.ID);
				package.WriteData(writer);
			}
			int size;
			NetDataWriter w = CommonLib.GetWriter(writer, out size);
			if (netPeer != null)
			{
				if (!useDeliveryEvent)
				{
					netPeer.Send(w, DeliveryMethod.ReliableOrdered);
					return;
				}
				netPeer.SendWithDeliveryEvent(w, 0, DeliveryMethod.ReliableOrdered, netPeer);
				return;
			}
			else
			{
				if (request != null)
				{
					this.netManager.SendUnconnectedMessage(w, request.RemoteEndPoint);
					return;
				}
				if (iPEndPoint != null)
				{
					if (!useDeliveryEvent)
					{
						this.netManager.Connect(iPEndPoint, w);
						return;
					}
					this.netManager.SendUnconnectedMessage(w, iPEndPoint);
				}
				return;
			}
		}

		// Token: 0x060026C6 RID: 9926 RVA: 0x00146550 File Offset: 0x00144750
		public static int SendWriterFromPackage(NetManager netManager, IEnumerable<IPackage> packages, IPEndPoint endPoint)
		{
			PackageStreamWriter writer = new PackageStreamWriter();
			writer.IsServer = false;
			writer.Project = ProjectNet.project;
			foreach (IPackage packet in packages)
			{
				writer.Write(136);
				writer.Write(packet.ID);
				packet.WriteData(writer);
			}
			int size;
			NetDataWriter w = CommonLib.GetWriter(writer, out size);
			if (endPoint != null)
			{
				netManager.SendUnconnectedMessage(w, endPoint);
			}
			else
			{
				netManager.SendBroadcast(w, SettingsManager.BroadcastPort);
			}
			return size;
		}

		// Token: 0x060026C7 RID: 9927 RVA: 0x001465F0 File Offset: 0x001447F0
		public void Update()
		{
			SubsystemInventories.flushSyncItems();
			foreach (KeyValuePair<Client, string> pair in this.ClientsToRemove)
			{
				this.RemoveClientImmediate(pair.Key, pair.Value);
			}
			this.ClientsToRemove.Clear();
			if (this.PendingPackages.Count > 0 && Time.PeriodicEvent(0.05, 0.0))
			{
				List<IPackage> pendingPackages = this.PendingPackages;
				lock (pendingPackages)
				{
					if (CommonLib.WorkType == WorkType.Client)
					{
						if (this.Clients.Count > 0)
						{
							Client c = this.Clients[0];
							PackageStreamWriter writer = new PackageStreamWriter();
							writer.IsServer = this.IsServer;
							writer.Project = ProjectNet.project;
							bool hasWrite = false;
							int count = 0;
							foreach (IPackage packet in this.PendingPackages)
							{
								if ((!(packet.To != null) || !(packet.To != c)) && (!(packet.Except != null) || !(packet.Except == c)))
								{
									writer.Write(136);
									writer.Write(packet.ID);
									packet.WriteData(writer);
									hasWrite = true;
									count++;
								}
							}
							if (hasWrite)
							{
								int size;
								c.Peer.Send(CommonLib.GetWriter(writer, out size), DeliveryMethod.ReliableOrdered);
								this.sec_length += (long)size;
							}
						}
					}
					else
					{
						foreach (Client c2 in this.Clients.Values)
						{
							if (c2.IsConnected)
							{
								PackageStreamWriter writer2 = new PackageStreamWriter();
								writer2.IsServer = this.IsServer;
								writer2.Project = ProjectNet.project;
								bool hasWrite2 = false;
								int count2 = 0;
								foreach (IPackage packet2 in this.PendingPackages)
								{
									if ((!(packet2.To != null) || !(packet2.To != c2)) && (!(packet2.Except != null) || !(packet2.Except == c2)) && (c2.State >= packet2.MinNeedState || CommonLib.WorkType == WorkType.Client))
									{
										writer2.Write(136);
										writer2.Write(packet2.ID);
										packet2.WriteData(writer2);
										hasWrite2 = true;
										count2++;
									}
								}
								if (hasWrite2)
								{
									int size2;
									c2.Peer.Send(CommonLib.GetWriter(writer2, out size2), DeliveryMethod.ReliableOrdered);
									this.sec_length += (long)size2;
								}
							}
						}
					}
					this.PendingPackages.Clear();
				}
			}
			if (this.isStopping)
			{
				this.StopImmediate();
				return;
			}
			this.netManager.PollEvents();
			if (this.broadcastNetManager.IsRunning)
			{
				this.broadcastNetManager.PollEvents();
			}
		}

		// Token: 0x040019BB RID: 6587
		public readonly EventBasedNetListener listener;

		// Token: 0x040019BC RID: 6588
		public readonly NetManager netManager;

		// Token: 0x040019C1 RID: 6593
		private long m_lastConnectTime;

		// Token: 0x040019C2 RID: 6594
		private const byte verifyByte = 136;

		// Token: 0x040019C3 RID: 6595
		public Dictionary<int, Client> Clients = new Dictionary<int, Client>();

		// Token: 0x040019C4 RID: 6596
		public NetPeer pendingPeer;

		// Token: 0x040019C5 RID: 6597
		public HashSet<byte> agreeOnPendingPeer = new HashSet<byte>();

		// Token: 0x040019C6 RID: 6598
		private List<IPackage> PendingPackages = new List<IPackage>();

		// Token: 0x040019C7 RID: 6599
		private List<IPackage> PendingHanldePackages = new List<IPackage>();

		// Token: 0x040019C9 RID: 6601
		public Action<Client> OnClientStateChanged;

		// Token: 0x040019CA RID: 6602
		public Guid TokenId;

		// Token: 0x040019CB RID: 6603
		private readonly NetManager broadcastNetManager;

		// Token: 0x040019CC RID: 6604
		private Dictionary<Client, string> ClientsToRemove = new Dictionary<Client, string>();

		// Token: 0x040019CD RID: 6605
		private bool isStopping;

		// Token: 0x040019CE RID: 6606
		private long sec_length;

		// Token: 0x040019CF RID: 6607
		private long sec_length_total;

		// Token: 0x040019D0 RID: 6608
		private long sec_total;

		// Token: 0x040019D1 RID: 6609
		public bool AllowHanlde = true;

		// Token: 0x02000752 RID: 1874
		public enum Stage
		{
			// Token: 0x0400247C RID: 9340
			NotConnected,
			// Token: 0x0400247D RID: 9341
			WaitForClientList,
			// Token: 0x0400247E RID: 9342
			Connected
		}
	}
}
