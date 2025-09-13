using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Net;
using System.Net.Sockets;
using System.Threading;
using LiteNetLib.Layers;
using LiteNetLib.Utils;

namespace LiteNetLib
{
	// Token: 0x0200001A RID: 26
	public class NetManager : IEnumerable<NetPeer>, IEnumerable
	{
		// Token: 0x17000003 RID: 3
		// (get) Token: 0x0600006A RID: 106 RVA: 0x000031B0 File Offset: 0x000013B0
		public bool IsRunning
		{
			get
			{
				return this._socket.IsRunning;
			}
		}

		// Token: 0x17000004 RID: 4
		// (get) Token: 0x0600006B RID: 107 RVA: 0x000031D0 File Offset: 0x000013D0
		public int LocalPort
		{
			get
			{
				return this._socket.LocalPort;
			}
		}

		// Token: 0x17000005 RID: 5
		// (get) Token: 0x0600006C RID: 108 RVA: 0x000031F0 File Offset: 0x000013F0
		public NetPeer FirstPeer
		{
			get
			{
				return this._headPeer;
			}
		}

		// Token: 0x17000006 RID: 6
		// (get) Token: 0x0600006D RID: 109 RVA: 0x0000320C File Offset: 0x0000140C
		// (set) Token: 0x0600006E RID: 110 RVA: 0x00003224 File Offset: 0x00001424
		public byte ChannelsCount
		{
			get
			{
				return this._channelsCount;
			}
			set
			{
				bool flag = value < 1 || value > 64;
				if (flag)
				{
					throw new ArgumentException("Channels count must be between 1 and 64");
				}
				this._channelsCount = value;
			}
		}

		// Token: 0x17000007 RID: 7
		// (get) Token: 0x0600006F RID: 111 RVA: 0x00003254 File Offset: 0x00001454
		public List<NetPeer> ConnectedPeerList
		{
			get
			{
				this.GetPeersNonAlloc(this._connectedPeerListCache, ConnectionState.Connected);
				return this._connectedPeerListCache;
			}
		}

		// Token: 0x06000070 RID: 112 RVA: 0x0000327C File Offset: 0x0000147C
		public NetPeer GetPeerById(int id)
		{
			return this._peersArray[id];
		}

		// Token: 0x17000008 RID: 8
		// (get) Token: 0x06000071 RID: 113 RVA: 0x00003298 File Offset: 0x00001498
		public int ConnectedPeersCount
		{
			get
			{
				return this._connectedPeersCount;
			}
		}

		// Token: 0x17000009 RID: 9
		// (get) Token: 0x06000072 RID: 114 RVA: 0x000032B4 File Offset: 0x000014B4
		public int ExtraPacketSizeForLayer
		{
			get
			{
				return (this._extraPacketLayer != null) ? this._extraPacketLayer.ExtraPacketSizeForLayer : 0;
			}
		}

		// Token: 0x06000073 RID: 115 RVA: 0x000032DC File Offset: 0x000014DC
		private bool TryGetPeer(IPEndPoint endPoint, out NetPeer peer)
		{
			this._peersLock.EnterReadLock();
			bool result = this._peersDict.TryGetValue(endPoint, out peer);
			this._peersLock.ExitReadLock();
			return result;
		}

		// Token: 0x06000074 RID: 116 RVA: 0x00003318 File Offset: 0x00001518
		private void AddPeer(NetPeer peer)
		{
			this._peersLock.EnterWriteLock();
			bool flag = this._headPeer != null;
			if (flag)
			{
				peer.NextPeer = this._headPeer;
				this._headPeer.PrevPeer = peer;
			}
			this._headPeer = peer;
			this._peersDict.Add(peer.EndPoint, peer);
			bool flag2 = peer.Id >= this._peersArray.Length;
			if (flag2)
			{
				int newSize = this._peersArray.Length * 2;
				while (peer.Id >= newSize)
				{
					newSize *= 2;
				}
				Array.Resize<NetPeer>(ref this._peersArray, newSize);
			}
			this._peersArray[peer.Id] = peer;
			this._peersLock.ExitWriteLock();
		}

		// Token: 0x06000075 RID: 117 RVA: 0x000033DE File Offset: 0x000015DE
		private void RemovePeer(NetPeer peer)
		{
			this._peersLock.EnterWriteLock();
			this.RemovePeerInternal(peer);
			this._peersLock.ExitWriteLock();
		}

		// Token: 0x06000076 RID: 118 RVA: 0x00003404 File Offset: 0x00001604
		private void RemovePeerInternal(NetPeer peer)
		{
			bool flag = !this._peersDict.Remove(peer.EndPoint);
			if (!flag)
			{
				bool flag2 = peer == this._headPeer;
				if (flag2)
				{
					this._headPeer = peer.NextPeer;
				}
				bool flag3 = peer.PrevPeer != null;
				if (flag3)
				{
					peer.PrevPeer.NextPeer = peer.NextPeer;
				}
				bool flag4 = peer.NextPeer != null;
				if (flag4)
				{
					peer.NextPeer.PrevPeer = peer.PrevPeer;
				}
				peer.PrevPeer = null;
				this._peersArray[peer.Id] = null;
				Queue<int> peerIds = this._peerIds;
				lock (peerIds)
				{
					this._peerIds.Enqueue(peer.Id);
				}
			}
		}

		// Token: 0x06000077 RID: 119 RVA: 0x000034E4 File Offset: 0x000016E4
		public NetManager(INetEventListener listener, PacketLayerBase extraPacketLayer = null)
		{
			this._socket = new NetSocket(this);
			this._netEventListener = listener;
			this._deliveryEventListener = (listener as IDeliveryEventListener);
			this._ntpEventListener = (listener as INtpEventListener);
			this._netEventsQueue = new Queue<NetEvent>();
			this.NetPacketPool = new NetPacketPool();
			this.NatPunchModule = new NatPunchModule(this._socket);
			this.Statistics = new NetStatistics();
			this._connectedPeerListCache = new List<NetPeer>();
			this._peersDict = new Dictionary<IPEndPoint, NetPeer>(new NetManager.IPEndPointComparer());
			this._requestsDict = new Dictionary<IPEndPoint, ConnectionRequest>(new NetManager.IPEndPointComparer());
			this._ntpRequests = new Dictionary<IPEndPoint, NtpRequest>(new NetManager.IPEndPointComparer());
			this._peersLock = new ReaderWriterLockSlim(LockRecursionPolicy.NoRecursion);
			this._peerIds = new Queue<int>();
			this._peersArray = new NetPeer[32];
			this._extraPacketLayer = extraPacketLayer;
		}

		// Token: 0x06000078 RID: 120 RVA: 0x0000369C File Offset: 0x0000189C
		internal void ConnectionLatencyUpdated(NetPeer fromPeer, int latency)
		{
			this.CreateEvent(NetEvent.EType.ConnectionLatencyUpdated, fromPeer, null, SocketError.Success, latency, DisconnectReason.ConnectionFailed, null, DeliveryMethod.Unreliable, null, null);
		}

		// Token: 0x06000079 RID: 121 RVA: 0x000036BC File Offset: 0x000018BC
		internal void MessageDelivered(NetPeer fromPeer, object userData)
		{
			bool flag = this._deliveryEventListener != null;
			if (flag)
			{
				this.CreateEvent(NetEvent.EType.MessageDelivered, fromPeer, null, SocketError.Success, 0, DisconnectReason.ConnectionFailed, null, DeliveryMethod.Unreliable, null, userData);
			}
		}

		// Token: 0x0600007A RID: 122 RVA: 0x000036E8 File Offset: 0x000018E8
		internal int SendRawAndRecycle(NetPacket packet, IPEndPoint remoteEndPoint)
		{
			int result = this.SendRaw(packet.RawData, 0, packet.Size, remoteEndPoint);
			this.NetPacketPool.Recycle(packet);
			return result;
		}

		// Token: 0x0600007B RID: 123 RVA: 0x00003720 File Offset: 0x00001920
		internal int SendRaw(NetPacket packet, IPEndPoint remoteEndPoint)
		{
			return this.SendRaw(packet.RawData, 0, packet.Size, remoteEndPoint);
		}

		// Token: 0x0600007C RID: 124 RVA: 0x00003748 File Offset: 0x00001948
		internal int SendRaw(byte[] message, int start, int length, IPEndPoint remoteEndPoint)
		{
			bool flag = !this._socket.IsRunning;
			int result2;
			if (flag)
			{
				result2 = 0;
			}
			else
			{
				SocketError errorCode = SocketError.Success;
				bool flag2 = this._extraPacketLayer != null;
				int result;
				if (flag2)
				{
					NetPacket expandedPacket = this.NetPacketPool.GetPacket(length + this._extraPacketLayer.ExtraPacketSizeForLayer);
					Buffer.BlockCopy(message, start, expandedPacket.RawData, 0, length);
					int newStart = 0;
					this._extraPacketLayer.ProcessOutBoundPacket(remoteEndPoint, ref expandedPacket.RawData, ref newStart, ref length);
					result = this._socket.SendTo(expandedPacket.RawData, newStart, length, remoteEndPoint, ref errorCode);
					this.NetPacketPool.Recycle(expandedPacket);
				}
				else
				{
					result = this._socket.SendTo(message, start, length, remoteEndPoint, ref errorCode);
				}
				SocketError socketError = errorCode;
				SocketError socketError2 = socketError;
				if (socketError2 != SocketError.MessageSize)
				{
					if (socketError2 != SocketError.NetworkUnreachable && socketError2 != SocketError.HostUnreachable)
					{
						bool flag3 = result <= 0;
						if (flag3)
						{
							result2 = 0;
						}
						else
						{
							bool enableStatistics = this.EnableStatistics;
							if (enableStatistics)
							{
								this.Statistics.IncrementPacketsSent();
								this.Statistics.AddBytesSent((long)length);
							}
							result2 = result;
						}
					}
					else
					{
						NetPeer fromPeer;
						bool flag4 = this.DisconnectOnUnreachable && this.TryGetPeer(remoteEndPoint, out fromPeer);
						if (flag4)
						{
							this.DisconnectPeerForce(fromPeer, (errorCode == SocketError.HostUnreachable) ? DisconnectReason.HostUnreachable : DisconnectReason.NetworkUnreachable, errorCode, null);
						}
						this.CreateEvent(NetEvent.EType.Error, null, remoteEndPoint, errorCode, 0, DisconnectReason.ConnectionFailed, null, DeliveryMethod.Unreliable, null, null);
						result2 = -1;
					}
				}
				else
				{
					NetDebug.Write(NetLogLevel.Trace, "[SRD] 10040, datalen: {0}", new object[]
					{
						length
					});
					result2 = -1;
				}
			}
			return result2;
		}

		// Token: 0x0600007D RID: 125 RVA: 0x000038DC File Offset: 0x00001ADC
		internal void DisconnectPeerForce(NetPeer peer, DisconnectReason reason, SocketError socketErrorCode, NetPacket eventData)
		{
			this.DisconnectPeer(peer, reason, socketErrorCode, true, null, 0, 0, eventData);
		}

		// Token: 0x0600007E RID: 126 RVA: 0x000038FC File Offset: 0x00001AFC
		private void DisconnectPeer(NetPeer peer, DisconnectReason reason, SocketError socketErrorCode, bool force, byte[] data, int start, int count, NetPacket eventData)
		{
			ShutdownResult shutdownResult = peer.Shutdown(data, start, count, force);
			bool flag = shutdownResult == ShutdownResult.None;
			if (!flag)
			{
				bool flag2 = shutdownResult == ShutdownResult.WasConnected;
				if (flag2)
				{
					Interlocked.Decrement(ref this._connectedPeersCount);
				}
				Thread.MemoryBarrier();
				this.CreateEvent(NetEvent.EType.Disconnect, peer, null, socketErrorCode, 0, reason, null, DeliveryMethod.Unreliable, eventData, null);
			}
		}

		// Token: 0x0600007F RID: 127 RVA: 0x00003950 File Offset: 0x00001B50
		private void CreateEvent(NetEvent.EType type, NetPeer peer = null, IPEndPoint remoteEndPoint = null, SocketError errorCode = SocketError.Success, int latency = 0, DisconnectReason disconnectReason = DisconnectReason.ConnectionFailed, ConnectionRequest connectionRequest = null, DeliveryMethod deliveryMethod = DeliveryMethod.Unreliable, NetPacket readerSource = null, object userData = null)
		{
			bool unsyncEvent = this.UnsyncedEvents;
			bool flag = type == NetEvent.EType.Connect;
			if (flag)
			{
				Interlocked.Increment(ref this._connectedPeersCount);
			}
			else
			{
				bool flag2 = type == NetEvent.EType.MessageDelivered;
				if (flag2)
				{
					unsyncEvent = this.UnsyncedDeliveryEvent;
				}
			}
			object eventLock = this._eventLock;
			NetEvent evt;
			lock (eventLock)
			{
				evt = this._netEventPoolHead;
				bool flag3 = evt == null;
				if (flag3)
				{
					evt = new NetEvent(this);
				}
				else
				{
					this._netEventPoolHead = evt.Next;
				}
			}
			evt.Type = type;
			evt.DataReader.SetSource(readerSource, (readerSource == null) ? 0 : readerSource.GetHeaderSize());
			evt.Peer = peer;
			evt.RemoteEndPoint = remoteEndPoint;
			evt.Latency = latency;
			evt.ErrorCode = errorCode;
			evt.DisconnectReason = disconnectReason;
			evt.ConnectionRequest = connectionRequest;
			evt.DeliveryMethod = deliveryMethod;
			evt.UserData = userData;
			bool flag4 = unsyncEvent || this._manualMode;
			if (flag4)
			{
				this.ProcessEvent(evt);
			}
			else
			{
				Queue<NetEvent> netEventsQueue = this._netEventsQueue;
				lock (netEventsQueue)
				{
					this._netEventsQueue.Enqueue(evt);
				}
			}
		}

		// Token: 0x06000080 RID: 128 RVA: 0x00003A94 File Offset: 0x00001C94
		private void ProcessEvent(NetEvent evt)
		{
			NetDebug.Write("[NM] Processing event: " + evt.Type.ToString(), new object[0]);
			bool emptyData = evt.DataReader.IsNull;
			switch (evt.Type)
			{
			case NetEvent.EType.Connect:
				this._netEventListener.OnPeerConnected(evt.Peer);
				break;
			case NetEvent.EType.Disconnect:
			{
				DisconnectInfo info = new DisconnectInfo
				{
					Reason = evt.DisconnectReason,
					AdditionalData = evt.DataReader,
					SocketErrorCode = evt.ErrorCode
				};
				this._netEventListener.OnPeerDisconnected(evt.Peer, info);
				break;
			}
			case NetEvent.EType.Receive:
				this._netEventListener.OnNetworkReceive(evt.Peer, evt.DataReader, evt.DeliveryMethod);
				break;
			case NetEvent.EType.ReceiveUnconnected:
				this._netEventListener.OnNetworkReceiveUnconnected(evt.RemoteEndPoint, evt.DataReader, UnconnectedMessageType.BasicMessage);
				break;
			case NetEvent.EType.Error:
				this._netEventListener.OnNetworkError(evt.RemoteEndPoint, evt.ErrorCode);
				break;
			case NetEvent.EType.ConnectionLatencyUpdated:
				this._netEventListener.OnNetworkLatencyUpdate(evt.Peer, evt.Latency);
				break;
			case NetEvent.EType.Broadcast:
				this._netEventListener.OnNetworkReceiveUnconnected(evt.RemoteEndPoint, evt.DataReader, UnconnectedMessageType.Broadcast);
				break;
			case NetEvent.EType.ConnectionRequest:
				this._netEventListener.OnConnectionRequest(evt.ConnectionRequest);
				break;
			case NetEvent.EType.MessageDelivered:
				this._deliveryEventListener.OnMessageDelivered(evt.Peer, evt.UserData);
				break;
			}
			bool flag = emptyData;
			if (flag)
			{
				this.RecycleEvent(evt);
			}
			else
			{
				bool autoRecycle = this.AutoRecycle;
				if (autoRecycle)
				{
					evt.DataReader.RecycleInternal();
				}
			}
		}

		// Token: 0x06000081 RID: 129 RVA: 0x00003C54 File Offset: 0x00001E54
		internal void RecycleEvent(NetEvent evt)
		{
			evt.Peer = null;
			evt.ErrorCode = SocketError.Success;
			evt.RemoteEndPoint = null;
			evt.ConnectionRequest = null;
			object eventLock = this._eventLock;
			lock (eventLock)
			{
				evt.Next = this._netEventPoolHead;
				this._netEventPoolHead = evt;
			}
		}

		// Token: 0x06000082 RID: 130 RVA: 0x00003CBC File Offset: 0x00001EBC
		private void UpdateLogic()
		{
			List<NetPeer> peersToRemove = new List<NetPeer>();
			Stopwatch stopwatch = new Stopwatch();
			stopwatch.Start();
			while (this._socket.IsRunning)
			{
				this.ProcessDelayedPackets();
				int elapsed = (int)stopwatch.ElapsedMilliseconds;
				elapsed = ((elapsed <= 0) ? 1 : elapsed);
				stopwatch.Reset();
				stopwatch.Start();
				for (NetPeer netPeer = this._headPeer; netPeer != null; netPeer = netPeer.NextPeer)
				{
					bool flag = netPeer.ConnectionState == ConnectionState.Disconnected && netPeer.TimeSinceLastPacket > this.DisconnectTimeout;
					if (flag)
					{
						peersToRemove.Add(netPeer);
					}
					else
					{
						netPeer.Update(elapsed);
					}
				}
				bool flag2 = peersToRemove.Count > 0;
				if (flag2)
				{
					this._peersLock.EnterWriteLock();
					for (int i = 0; i < peersToRemove.Count; i++)
					{
						this.RemovePeerInternal(peersToRemove[i]);
					}
					this._peersLock.ExitWriteLock();
					peersToRemove.Clear();
				}
				this.ProcessNtpRequests(elapsed);
				int sleepTime = this.UpdateTime - (int)stopwatch.ElapsedMilliseconds;
				bool flag3 = sleepTime > 0;
				if (flag3)
				{
					this._updateTriggerEvent.WaitOne(sleepTime);
				}
			}
			stopwatch.Stop();
		}

		// Token: 0x06000083 RID: 131 RVA: 0x00003E10 File Offset: 0x00002010
		[Conditional("DEBUG")]
		private void ProcessDelayedPackets()
		{
			bool simulateLatency = this.SimulateLatency;
			if (simulateLatency)
			{
				DateTime time = DateTime.UtcNow;
				List<NetManager.IncomingData> pingSimulationList = this._pingSimulationList;
				lock (pingSimulationList)
				{
					for (int i = 0; i < this._pingSimulationList.Count; i++)
					{
						NetManager.IncomingData incomingData = this._pingSimulationList[i];
						bool flag = incomingData.TimeWhenGet <= time;
						if (flag)
						{
							this.DataReceived(incomingData.Data, incomingData.EndPoint);
							this._pingSimulationList.RemoveAt(i);
							i--;
						}
					}
				}
			}
		}

		// Token: 0x06000084 RID: 132 RVA: 0x00003EC4 File Offset: 0x000020C4
		private void ProcessNtpRequests(int elapsedMilliseconds)
		{
			List<IPEndPoint> requestsToRemove = null;
			foreach (KeyValuePair<IPEndPoint, NtpRequest> ntpRequest in this._ntpRequests)
			{
				ntpRequest.Value.Send(this._socket, elapsedMilliseconds);
				bool needToKill = ntpRequest.Value.NeedToKill;
				if (needToKill)
				{
					bool flag = requestsToRemove == null;
					if (flag)
					{
						requestsToRemove = new List<IPEndPoint>();
					}
					requestsToRemove.Add(ntpRequest.Key);
				}
			}
			bool flag2 = requestsToRemove != null;
			if (flag2)
			{
				foreach (IPEndPoint ipEndPoint in requestsToRemove)
				{
					this._ntpRequests.Remove(ipEndPoint);
				}
			}
		}

		// Token: 0x06000085 RID: 133 RVA: 0x00003FB4 File Offset: 0x000021B4
		public void ManualUpdate(int elapsedMilliseconds)
		{
			bool flag = !this._manualMode;
			if (!flag)
			{
				for (NetPeer netPeer = this._headPeer; netPeer != null; netPeer = netPeer.NextPeer)
				{
					bool flag2 = netPeer.ConnectionState == ConnectionState.Disconnected && netPeer.TimeSinceLastPacket > this.DisconnectTimeout;
					if (flag2)
					{
						this.RemovePeerInternal(netPeer);
					}
					else
					{
						netPeer.Update(elapsedMilliseconds);
					}
				}
				this.ProcessNtpRequests(elapsedMilliseconds);
			}
		}

		// Token: 0x06000086 RID: 134 RVA: 0x0000402C File Offset: 0x0000222C
		public void ManualReceive()
		{
			bool flag = !this._manualMode;
			if (!flag)
			{
				this._socket.ManualReceive();
				this.ProcessDelayedPackets();
			}
		}

		// Token: 0x06000087 RID: 135 RVA: 0x0000405C File Offset: 0x0000225C
		internal void OnMessageReceived(NetPacket packet, SocketError errorCode, IPEndPoint remoteEndPoint)
		{
			bool flag = errorCode > SocketError.Success;
			if (flag)
			{
				this.CreateEvent(NetEvent.EType.Error, null, null, errorCode, 0, DisconnectReason.ConnectionFailed, null, DeliveryMethod.Unreliable, null, null);
				NetDebug.WriteError("[NM] Receive error: {0}", new object[]
				{
					errorCode
				});
			}
			else
			{
				bool flag2 = this.SimulatePacketLoss && this._randomGenerator.NextDouble() * 100.0 < (double)this.SimulationPacketLossChance;
				if (!flag2)
				{
					bool simulateLatency = this.SimulateLatency;
					if (simulateLatency)
					{
						int latency = this._randomGenerator.Next(this.SimulationMinLatency, this.SimulationMaxLatency);
						bool flag3 = latency > 5;
						if (flag3)
						{
							List<NetManager.IncomingData> pingSimulationList = this._pingSimulationList;
							lock (pingSimulationList)
							{
								this._pingSimulationList.Add(new NetManager.IncomingData
								{
									Data = packet,
									EndPoint = remoteEndPoint,
									TimeWhenGet = DateTime.UtcNow.AddMilliseconds((double)latency)
								});
							}
							return;
						}
					}
					try
					{
						this.DataReceived(packet, remoteEndPoint);
					}
					catch (Exception e)
					{
						string str = "[NM] SocketReceiveThread error: ";
						Exception ex = e;
						NetDebug.WriteError(str + ((ex != null) ? ex.ToString() : null), new object[0]);
					}
				}
			}
		}

		// Token: 0x06000088 RID: 136 RVA: 0x000041B8 File Offset: 0x000023B8
		internal NetPeer OnConnectionSolved(ConnectionRequest request, byte[] rejectData, int start, int length)
		{
			NetPeer netPeer = null;
			bool flag = request.Result == ConnectionRequestResult.RejectForce;
			if (flag)
			{
				NetDebug.Write(NetLogLevel.Trace, "[NM] Peer connect reject force.", new object[0]);
				bool flag2 = rejectData != null && length > 0;
				if (flag2)
				{
					NetPacket shutdownPacket = this.NetPacketPool.GetWithProperty(PacketProperty.Disconnect, length);
					shutdownPacket.ConnectionNumber = request.ConnectionNumber;
					FastBitConverter.GetBytes(shutdownPacket.RawData, 1, request.ConnectionTime);
					bool flag3 = shutdownPacket.Size >= NetConstants.PossibleMtu[0];
					if (flag3)
					{
						NetDebug.WriteError("[Peer] Disconnect additional data size more than MTU!", new object[0]);
					}
					else
					{
						Buffer.BlockCopy(rejectData, start, shutdownPacket.RawData, 9, length);
					}
					this.SendRawAndRecycle(shutdownPacket, request.RemoteEndPoint);
				}
			}
			else
			{
				this._peersLock.EnterUpgradeableReadLock();
				bool flag4 = this._peersDict.TryGetValue(request.RemoteEndPoint, out netPeer);
				if (flag4)
				{
					this._peersLock.ExitUpgradeableReadLock();
				}
				else
				{
					bool flag5 = request.Result == ConnectionRequestResult.Reject;
					if (flag5)
					{
						netPeer = new NetPeer(this, request.RemoteEndPoint, this.GetNextPeerId());
						netPeer.Reject(request.ConnectionTime, request.ConnectionNumber, rejectData, start, length);
						this.AddPeer(netPeer);
						this._peersLock.ExitUpgradeableReadLock();
						NetDebug.Write(NetLogLevel.Trace, "[NM] Peer connect reject.", new object[0]);
					}
					else
					{
						netPeer = new NetPeer(this, request.RemoteEndPoint, this.GetNextPeerId(), request.ConnectionTime, request.ConnectionNumber);
						this.AddPeer(netPeer);
						this._peersLock.ExitUpgradeableReadLock();
						this.CreateEvent(NetEvent.EType.Connect, netPeer, null, SocketError.Success, 0, DisconnectReason.ConnectionFailed, null, DeliveryMethod.Unreliable, null, null);
						NetDebug.Write(NetLogLevel.Trace, "[NM] Received peer connection Id: {0}, EP: {1}", new object[]
						{
							netPeer.ConnectTime,
							netPeer.EndPoint
						});
					}
				}
			}
			Dictionary<IPEndPoint, ConnectionRequest> requestsDict = this._requestsDict;
			lock (requestsDict)
			{
				this._requestsDict.Remove(request.RemoteEndPoint);
			}
			return netPeer;
		}

		// Token: 0x06000089 RID: 137 RVA: 0x000043CC File Offset: 0x000025CC
		private int GetNextPeerId()
		{
			Queue<int> peerIds = this._peerIds;
			int result;
			lock (peerIds)
			{
				int num;
				if (this._peerIds.Count != 0)
				{
					num = this._peerIds.Dequeue();
				}
				else
				{
					int lastPeerId = this._lastPeerId;
					this._lastPeerId = lastPeerId + 1;
					num = lastPeerId;
				}
				result = num;
			}
			return result;
		}

		// Token: 0x0600008A RID: 138 RVA: 0x00004430 File Offset: 0x00002630
		private void ProcessConnectRequest(IPEndPoint remoteEndPoint, NetPeer netPeer, NetConnectRequestPacket connRequest)
		{
			byte connectionNumber = connRequest.ConnectionNumber;
			bool flag = netPeer != null;
			if (flag)
			{
				ConnectRequestResult processResult = netPeer.ProcessConnectRequest(connRequest);
				NetDebug.Write("ConnectRequest LastId: {0}, NewId: {1}, EP: {2}, Result: {3}", new object[]
				{
					netPeer.ConnectTime,
					connRequest.ConnectionTime,
					remoteEndPoint,
					processResult
				});
				switch (processResult)
				{
				case ConnectRequestResult.P2PLose:
					this.DisconnectPeerForce(netPeer, DisconnectReason.PeerToPeerConnection, SocketError.Success, null);
					this.RemovePeer(netPeer);
					break;
				case ConnectRequestResult.Reconnection:
					this.DisconnectPeerForce(netPeer, DisconnectReason.Reconnect, SocketError.Success, null);
					this.RemovePeer(netPeer);
					break;
				case ConnectRequestResult.NewConnection:
					this.RemovePeer(netPeer);
					break;
				default:
					return;
				}
				bool flag2 = processResult != ConnectRequestResult.P2PLose;
				if (flag2)
				{
					connectionNumber = (netPeer.ConnectionNum + 1) % 4;
				}
			}
			else
			{
				NetDebug.Write("ConnectRequest Id: {0}, EP: {1}", new object[]
				{
					connRequest.ConnectionTime,
					remoteEndPoint
				});
			}
			Dictionary<IPEndPoint, ConnectionRequest> requestsDict = this._requestsDict;
			ConnectionRequest req;
			lock (requestsDict)
			{
				bool flag3 = this._requestsDict.TryGetValue(remoteEndPoint, out req);
				if (flag3)
				{
					req.UpdateRequest(connRequest);
					return;
				}
				req = new ConnectionRequest(connRequest.ConnectionTime, connectionNumber, connRequest.Data, remoteEndPoint, this);
				this._requestsDict.Add(remoteEndPoint, req);
			}
			NetDebug.Write("[NM] Creating request event: " + connRequest.ConnectionTime.ToString(), new object[0]);
			this.CreateEvent(NetEvent.EType.ConnectionRequest, null, null, SocketError.Success, 0, DisconnectReason.ConnectionFailed, req, DeliveryMethod.Unreliable, null, null);
		}

		// Token: 0x0600008B RID: 139 RVA: 0x000045D4 File Offset: 0x000027D4
		private void DataReceived(NetPacket packet, IPEndPoint remoteEndPoint)
		{
			bool enableStatistics = this.EnableStatistics;
			if (enableStatistics)
			{
				this.Statistics.IncrementPacketsReceived();
				this.Statistics.AddBytesReceived((long)packet.Size);
			}
			bool flag = this._ntpRequests.Count > 0;
			if (flag)
			{
				NtpRequest request;
				bool flag2 = this._ntpRequests.TryGetValue(remoteEndPoint, out request);
				if (flag2)
				{
					bool flag3 = packet.Size < 48;
					if (flag3)
					{
						NetDebug.Write(NetLogLevel.Trace, "NTP response too short: {}", new object[]
						{
							packet.Size
						});
						return;
					}
					byte[] copiedData = new byte[packet.Size];
					Buffer.BlockCopy(packet.RawData, 0, copiedData, 0, packet.Size);
					NtpPacket ntpPacket = NtpPacket.FromServerResponse(copiedData, DateTime.UtcNow);
					try
					{
						ntpPacket.ValidateReply();
					}
					catch (InvalidOperationException ex)
					{
						NetDebug.Write(NetLogLevel.Trace, "NTP response error: {}", new object[]
						{
							ex.Message
						});
						ntpPacket = null;
					}
					bool flag4 = ntpPacket != null;
					if (flag4)
					{
						this._ntpRequests.Remove(remoteEndPoint);
						bool flag5 = this._ntpEventListener != null;
						if (flag5)
						{
							this._ntpEventListener.OnNtpResponse(ntpPacket);
						}
					}
					return;
				}
			}
			bool flag6 = this._extraPacketLayer != null;
			if (flag6)
			{
				int start = 0;
				this._extraPacketLayer.ProcessInboundPacket(remoteEndPoint, ref packet.RawData, ref start, ref packet.Size);
				bool flag7 = packet.Size == 0;
				if (flag7)
				{
					return;
				}
			}
			bool flag8 = !packet.Verify();
			if (flag8)
			{
				NetDebug.WriteError("[NM] DataReceived: bad! IP:" + ((remoteEndPoint != null) ? remoteEndPoint.ToString() : null), new object[0]);
				this.NetPacketPool.Recycle(packet);
			}
			else
			{
				PacketProperty property = packet.Property;
				PacketProperty packetProperty = property;
				if (packetProperty <= PacketProperty.UnconnectedMessage)
				{
					if (packetProperty != PacketProperty.ConnectRequest)
					{
						if (packetProperty == PacketProperty.UnconnectedMessage)
						{
							bool flag9 = !this.UnconnectedMessagesEnabled;
							if (flag9)
							{
								return;
							}
							this.CreateEvent(NetEvent.EType.ReceiveUnconnected, null, remoteEndPoint, SocketError.Success, 0, DisconnectReason.ConnectionFailed, null, DeliveryMethod.Unreliable, packet, null);
							return;
						}
					}
					else
					{
						bool flag10 = NetConnectRequestPacket.GetProtocolId(packet) != 11;
						if (flag10)
						{
							this.SendRawAndRecycle(this.NetPacketPool.GetWithProperty(PacketProperty.InvalidProtocol), remoteEndPoint);
							return;
						}
					}
				}
				else if (packetProperty != PacketProperty.Broadcast)
				{
					if (packetProperty == PacketProperty.NatMessage)
					{
						bool natPunchEnabled = this.NatPunchEnabled;
						if (natPunchEnabled)
						{
							this.NatPunchModule.ProcessMessage(remoteEndPoint, packet);
						}
						return;
					}
				}
				else
				{
					bool flag11 = !this.BroadcastReceiveEnabled;
					if (flag11)
					{
						return;
					}
					this.CreateEvent(NetEvent.EType.Broadcast, null, remoteEndPoint, SocketError.Success, 0, DisconnectReason.ConnectionFailed, null, DeliveryMethod.Unreliable, packet, null);
					return;
				}
				this._peersLock.EnterReadLock();
				NetPeer netPeer;
				bool peerFound = this._peersDict.TryGetValue(remoteEndPoint, out netPeer);
				this._peersLock.ExitReadLock();
				PacketProperty property2 = packet.Property;
				PacketProperty packetProperty2 = property2;
				switch (packetProperty2)
				{
				case PacketProperty.ConnectRequest:
				{
					NetConnectRequestPacket connRequest = NetConnectRequestPacket.FromData(packet);
					bool flag12 = connRequest != null;
					if (flag12)
					{
						this.ProcessConnectRequest(remoteEndPoint, netPeer, connRequest);
					}
					break;
				}
				case PacketProperty.ConnectAccept:
				{
					bool flag13 = !peerFound;
					if (!flag13)
					{
						NetConnectAcceptPacket connAccept = NetConnectAcceptPacket.FromData(packet);
						bool flag14 = connAccept != null && netPeer.ProcessConnectAccept(connAccept);
						if (flag14)
						{
							this.CreateEvent(NetEvent.EType.Connect, netPeer, null, SocketError.Success, 0, DisconnectReason.ConnectionFailed, null, DeliveryMethod.Unreliable, null, null);
						}
					}
					break;
				}
				case PacketProperty.Disconnect:
				{
					bool flag15 = peerFound;
					if (flag15)
					{
						DisconnectResult disconnectResult = netPeer.ProcessDisconnect(packet);
						bool flag16 = disconnectResult == DisconnectResult.None;
						if (flag16)
						{
							this.NetPacketPool.Recycle(packet);
							break;
						}
						this.DisconnectPeerForce(netPeer, (disconnectResult == DisconnectResult.Disconnect) ? DisconnectReason.RemoteConnectionClose : DisconnectReason.ConnectionRejected, SocketError.Success, packet);
					}
					else
					{
						this.NetPacketPool.Recycle(packet);
					}
					this.SendRawAndRecycle(this.NetPacketPool.GetWithProperty(PacketProperty.ShutdownOk), remoteEndPoint);
					break;
				}
				default:
					if (packetProperty2 != PacketProperty.PeerNotFound)
					{
						if (packetProperty2 != PacketProperty.InvalidProtocol)
						{
							bool flag17 = peerFound;
							if (flag17)
							{
								netPeer.ProcessPacket(packet);
							}
							else
							{
								this.SendRawAndRecycle(this.NetPacketPool.GetWithProperty(PacketProperty.PeerNotFound), remoteEndPoint);
							}
						}
						else
						{
							bool flag18 = peerFound && netPeer.ConnectionState == ConnectionState.Outgoing;
							if (flag18)
							{
								this.DisconnectPeerForce(netPeer, DisconnectReason.InvalidProtocol, SocketError.Success, null);
							}
						}
					}
					else
					{
						bool flag19 = peerFound;
						if (flag19)
						{
							bool flag20 = netPeer.ConnectionState != ConnectionState.Connected;
							if (!flag20)
							{
								bool flag21 = packet.Size == 1;
								if (flag21)
								{
									NetPacket p = this.NetPacketPool.GetWithProperty(PacketProperty.PeerNotFound, 9);
									p.RawData[1] = 0;
									FastBitConverter.GetBytes(p.RawData, 2, netPeer.ConnectTime);
									this.SendRawAndRecycle(p, remoteEndPoint);
									NetDebug.Write("PeerNotFound sending connectTime: {0}", new object[]
									{
										netPeer.ConnectTime
									});
								}
								else
								{
									bool flag22 = packet.Size == 10 && packet.RawData[1] == 1 && BitConverter.ToInt64(packet.RawData, 2) == netPeer.ConnectTime;
									if (flag22)
									{
										NetDebug.Write("PeerNotFound received our connectTime: {0}", new object[]
										{
											netPeer.ConnectTime
										});
										this.DisconnectPeerForce(netPeer, DisconnectReason.RemoteConnectionClose, SocketError.Success, null);
									}
								}
							}
						}
						else
						{
							bool flag23 = packet.Size == 10 && packet.RawData[1] == 0;
							if (flag23)
							{
								packet.RawData[1] = 1;
								this.SendRawAndRecycle(packet, remoteEndPoint);
							}
						}
					}
					break;
				}
			}
		}

		// Token: 0x0600008C RID: 140 RVA: 0x00004B20 File Offset: 0x00002D20
		internal void CreateReceiveEvent(NetPacket packet, DeliveryMethod method, int headerSize, NetPeer fromPeer)
		{
			object eventLock = this._eventLock;
			NetEvent evt;
			lock (eventLock)
			{
				evt = this._netEventPoolHead;
				bool flag = evt == null;
				if (flag)
				{
					evt = new NetEvent(this);
				}
				else
				{
					this._netEventPoolHead = evt.Next;
				}
			}
			evt.Type = NetEvent.EType.Receive;
			evt.DataReader.SetSource(packet, headerSize);
			evt.Peer = fromPeer;
			evt.DeliveryMethod = method;
			bool flag2 = this.UnsyncedEvents || this.UnsyncedReceiveEvent || this._manualMode;
			if (flag2)
			{
				this.ProcessEvent(evt);
			}
			else
			{
				Queue<NetEvent> netEventsQueue = this._netEventsQueue;
				lock (netEventsQueue)
				{
					this._netEventsQueue.Enqueue(evt);
				}
			}
		}

		// Token: 0x0600008D RID: 141 RVA: 0x00004C00 File Offset: 0x00002E00
		public void SendToAll(NetDataWriter writer, DeliveryMethod options)
		{
			this.SendToAll(writer.Data, 0, writer.Length, options);
		}

		// Token: 0x0600008E RID: 142 RVA: 0x00004C18 File Offset: 0x00002E18
		public void SendToAll(byte[] data, DeliveryMethod options)
		{
			this.SendToAll(data, 0, data.Length, options);
		}

		// Token: 0x0600008F RID: 143 RVA: 0x00004C28 File Offset: 0x00002E28
		public void SendToAll(byte[] data, int start, int length, DeliveryMethod options)
		{
			this.SendToAll(data, start, length, 0, options);
		}

		// Token: 0x06000090 RID: 144 RVA: 0x00004C38 File Offset: 0x00002E38
		public void SendToAll(NetDataWriter writer, byte channelNumber, DeliveryMethod options)
		{
			this.SendToAll(writer.Data, 0, writer.Length, channelNumber, options);
		}

		// Token: 0x06000091 RID: 145 RVA: 0x00004C51 File Offset: 0x00002E51
		public void SendToAll(byte[] data, byte channelNumber, DeliveryMethod options)
		{
			this.SendToAll(data, 0, data.Length, channelNumber, options);
		}

		// Token: 0x06000092 RID: 146 RVA: 0x00004C64 File Offset: 0x00002E64
		public void SendToAll(byte[] data, int start, int length, byte channelNumber, DeliveryMethod options)
		{
			try
			{
				this._peersLock.EnterReadLock();
				for (NetPeer netPeer = this._headPeer; netPeer != null; netPeer = netPeer.NextPeer)
				{
					netPeer.Send(data, start, length, channelNumber, options);
				}
			}
			finally
			{
				this._peersLock.ExitReadLock();
			}
		}

		// Token: 0x06000093 RID: 147 RVA: 0x00004CCC File Offset: 0x00002ECC
		public void SendToAll(NetDataWriter writer, DeliveryMethod options, NetPeer excludePeer)
		{
			this.SendToAll(writer.Data, 0, writer.Length, 0, options, excludePeer);
		}

		// Token: 0x06000094 RID: 148 RVA: 0x00004CE6 File Offset: 0x00002EE6
		public void SendToAll(byte[] data, DeliveryMethod options, NetPeer excludePeer)
		{
			this.SendToAll(data, 0, data.Length, 0, options, excludePeer);
		}

		// Token: 0x06000095 RID: 149 RVA: 0x00004CF8 File Offset: 0x00002EF8
		public void SendToAll(byte[] data, int start, int length, DeliveryMethod options, NetPeer excludePeer)
		{
			this.SendToAll(data, start, length, 0, options, excludePeer);
		}

		// Token: 0x06000096 RID: 150 RVA: 0x00004D0A File Offset: 0x00002F0A
		public void SendToAll(NetDataWriter writer, byte channelNumber, DeliveryMethod options, NetPeer excludePeer)
		{
			this.SendToAll(writer.Data, 0, writer.Length, channelNumber, options, excludePeer);
		}

		// Token: 0x06000097 RID: 151 RVA: 0x00004D25 File Offset: 0x00002F25
		public void SendToAll(byte[] data, byte channelNumber, DeliveryMethod options, NetPeer excludePeer)
		{
			this.SendToAll(data, 0, data.Length, channelNumber, options, excludePeer);
		}

		// Token: 0x06000098 RID: 152 RVA: 0x00004D38 File Offset: 0x00002F38
		public void SendToAll(byte[] data, int start, int length, byte channelNumber, DeliveryMethod options, NetPeer excludePeer)
		{
			try
			{
				this._peersLock.EnterReadLock();
				for (NetPeer netPeer = this._headPeer; netPeer != null; netPeer = netPeer.NextPeer)
				{
					bool flag = netPeer != excludePeer;
					if (flag)
					{
						netPeer.Send(data, start, length, channelNumber, options);
					}
				}
			}
			finally
			{
				this._peersLock.ExitReadLock();
			}
		}

		// Token: 0x06000099 RID: 153 RVA: 0x00004DB0 File Offset: 0x00002FB0
		public bool Start()
		{
			return this.Start(0);
		}

		// Token: 0x0600009A RID: 154 RVA: 0x00004DCC File Offset: 0x00002FCC
		public bool Start(IPAddress addressIPv4, IPAddress addressIPv6, int port)
		{
			this._manualMode = false;
			bool flag = !this._socket.Bind(addressIPv4, addressIPv6, port, this.ReuseAddress, this.IPv6Enabled, false);
			bool result;
			if (flag)
			{
				result = false;
			}
			else
			{
				this._logicThread = new Thread(new ThreadStart(this.UpdateLogic))
				{
					Name = "LogicThread",
					IsBackground = true
				};
				this._logicThread.Start();
				result = true;
			}
			return result;
		}

		// Token: 0x0600009B RID: 155 RVA: 0x00004E44 File Offset: 0x00003044
		public bool Start(string addressIPv4, string addressIPv6, int port)
		{
			IPAddress ipv4 = NetUtils.ResolveAddress(addressIPv4);
			IPAddress ipv5 = NetUtils.ResolveAddress(addressIPv6);
			return this.Start(ipv4, ipv5, port);
		}

		// Token: 0x0600009C RID: 156 RVA: 0x00004E70 File Offset: 0x00003070
		public bool Start(int port)
		{
			return this.Start(IPAddress.Any, IPAddress.IPv6Any, port);
		}

		// Token: 0x0600009D RID: 157 RVA: 0x00004E94 File Offset: 0x00003094
		public bool StartInManualMode(IPAddress addressIPv4, IPAddress addressIPv6, int port)
		{
			this._manualMode = true;
			bool flag = !this._socket.Bind(addressIPv4, addressIPv6, port, this.ReuseAddress, this.IPv6Enabled, true);
			return !flag;
		}

		// Token: 0x0600009E RID: 158 RVA: 0x00004ED4 File Offset: 0x000030D4
		public bool StartInManualMode(string addressIPv4, string addressIPv6, int port)
		{
			IPAddress ipv4 = NetUtils.ResolveAddress(addressIPv4);
			IPAddress ipv5 = NetUtils.ResolveAddress(addressIPv6);
			return this.StartInManualMode(ipv4, ipv5, port);
		}

		// Token: 0x0600009F RID: 159 RVA: 0x00004F00 File Offset: 0x00003100
		public bool StartInManualMode(int port)
		{
			return this.StartInManualMode(IPAddress.Any, IPAddress.IPv6Any, port);
		}

		// Token: 0x060000A0 RID: 160 RVA: 0x00004F24 File Offset: 0x00003124
		public bool SendUnconnectedMessage(byte[] message, IPEndPoint remoteEndPoint)
		{
			return this.SendUnconnectedMessage(message, 0, message.Length, remoteEndPoint);
		}

		// Token: 0x060000A1 RID: 161 RVA: 0x00004F44 File Offset: 0x00003144
		public bool SendUnconnectedMessage(NetDataWriter writer, IPEndPoint remoteEndPoint)
		{
			return this.SendUnconnectedMessage(writer.Data, 0, writer.Length, remoteEndPoint);
		}

		// Token: 0x060000A2 RID: 162 RVA: 0x00004F6C File Offset: 0x0000316C
		public bool SendUnconnectedMessage(byte[] message, int start, int length, IPEndPoint remoteEndPoint)
		{
			NetPacket packet = this.NetPacketPool.GetWithData(PacketProperty.UnconnectedMessage, message, start, length);
			return this.SendRawAndRecycle(packet, remoteEndPoint) > 0;
		}

		// Token: 0x060000A3 RID: 163 RVA: 0x00004F9C File Offset: 0x0000319C
		public bool SendBroadcast(NetDataWriter writer, int port)
		{
			return this.SendBroadcast(writer.Data, 0, writer.Length, port);
		}

		// Token: 0x060000A4 RID: 164 RVA: 0x00004FC4 File Offset: 0x000031C4
		public bool SendBroadcast(byte[] data, int port)
		{
			return this.SendBroadcast(data, 0, data.Length, port);
		}

		// Token: 0x060000A5 RID: 165 RVA: 0x00004FE4 File Offset: 0x000031E4
		public bool SendBroadcast(byte[] data, int start, int length, int port)
		{
			bool flag = this._extraPacketLayer != null;
			NetPacket packet;
			if (flag)
			{
				int headerSize = NetPacket.GetHeaderSize(PacketProperty.Broadcast);
				packet = this.NetPacketPool.GetPacket(headerSize + length + this._extraPacketLayer.ExtraPacketSizeForLayer);
				packet.Property = PacketProperty.Broadcast;
				Buffer.BlockCopy(data, start, packet.RawData, headerSize, length);
				int checksumComputeStart = 0;
				int preCrcLength = length + headerSize;
				this._extraPacketLayer.ProcessOutBoundPacket(null, ref packet.RawData, ref checksumComputeStart, ref preCrcLength);
			}
			else
			{
				packet = this.NetPacketPool.GetWithData(PacketProperty.Broadcast, data, start, length);
			}
			bool result = this._socket.SendBroadcast(packet.RawData, 0, packet.Size, port);
			this.NetPacketPool.Recycle(packet);
			return result;
		}

		// Token: 0x060000A6 RID: 166 RVA: 0x000050A0 File Offset: 0x000032A0
		public void TriggerUpdate()
		{
			this._updateTriggerEvent.Set();
		}

		// Token: 0x060000A7 RID: 167 RVA: 0x000050B0 File Offset: 0x000032B0
		public void PollEvents()
		{
			bool unsyncedEvents = this.UnsyncedEvents;
			if (!unsyncedEvents)
			{
				Queue<NetEvent> netEventsQueue = this._netEventsQueue;
				int eventsCount;
				lock (netEventsQueue)
				{
					eventsCount = this._netEventsQueue.Count;
				}
				for (int i = 0; i < eventsCount; i++)
				{
					Queue<NetEvent> netEventsQueue2 = this._netEventsQueue;
					NetEvent evt;
					lock (netEventsQueue2)
					{
						evt = this._netEventsQueue.Dequeue();
					}
					this.ProcessEvent(evt);
				}
			}
		}

		// Token: 0x060000A8 RID: 168 RVA: 0x00005150 File Offset: 0x00003350
		public NetPeer Connect(string address, int port, string key)
		{
			return this.Connect(address, port, NetDataWriter.FromString(key));
		}

		// Token: 0x060000A9 RID: 169 RVA: 0x00005170 File Offset: 0x00003370
		public NetPeer Connect(string address, int port, NetDataWriter connectionData)
		{
			IPEndPoint ep;
			try
			{
				ep = NetUtils.MakeEndPoint(address, port);
			}
			catch
			{
				this.CreateEvent(NetEvent.EType.Disconnect, null, null, SocketError.Success, 0, DisconnectReason.UnknownHost, null, DeliveryMethod.Unreliable, null, null);
				return null;
			}
			return this.Connect(ep, connectionData);
		}

		// Token: 0x060000AA RID: 170 RVA: 0x000051C0 File Offset: 0x000033C0
		public NetPeer Connect(IPEndPoint target, string key)
		{
			return this.Connect(target, NetDataWriter.FromString(key));
		}

		// Token: 0x060000AB RID: 171 RVA: 0x000051E0 File Offset: 0x000033E0
		public NetPeer Connect(IPEndPoint target, NetDataWriter connectionData)
		{
			bool flag = !this._socket.IsRunning;
			if (flag)
			{
				throw new InvalidOperationException("Client is not running");
			}
			byte connectionNumber = 0;
			Dictionary<IPEndPoint, ConnectionRequest> requestsDict = this._requestsDict;
			lock (requestsDict)
			{
				bool flag2 = this._requestsDict.ContainsKey(target);
				if (flag2)
				{
					return null;
				}
			}
			this._peersLock.EnterUpgradeableReadLock();
			NetPeer peer;
			bool flag3 = this._peersDict.TryGetValue(target, out peer);
			if (flag3)
			{
				ConnectionState connectionState = peer.ConnectionState;
				ConnectionState connectionState2 = connectionState;
				if (connectionState2 == ConnectionState.Outgoing || connectionState2 == ConnectionState.Connected)
				{
					this._peersLock.ExitUpgradeableReadLock();
					return peer;
				}
				connectionNumber = (peer.ConnectionNum + 1) % 4;
				this.RemovePeer(peer);
			}
			peer = new NetPeer(this, target, this.GetNextPeerId(), connectionNumber, connectionData);
			this.AddPeer(peer);
			this._peersLock.ExitUpgradeableReadLock();
			return peer;
		}

		// Token: 0x060000AC RID: 172 RVA: 0x000052E0 File Offset: 0x000034E0
		public void Stop()
		{
			this.Stop(true);
		}

		// Token: 0x060000AD RID: 173 RVA: 0x000052EC File Offset: 0x000034EC
		public void Stop(bool sendDisconnectMessages)
		{
			bool flag = !this._socket.IsRunning;
			if (!flag)
			{
				NetDebug.Write("[NM] Stop", new object[0]);
				for (NetPeer netPeer = this._headPeer; netPeer != null; netPeer = netPeer.NextPeer)
				{
					netPeer.Shutdown(null, 0, 0, !sendDisconnectMessages);
				}
				this._socket.Close(false);
				this._updateTriggerEvent.Set();
				bool flag2 = !this._manualMode;
				if (flag2)
				{
					this._logicThread.Join();
					this._logicThread = null;
				}
				this._peersLock.EnterWriteLock();
				this._headPeer = null;
				this._peersDict.Clear();
				this._peersArray = new NetPeer[32];
				this._peersLock.ExitWriteLock();
				Queue<int> peerIds = this._peerIds;
				lock (peerIds)
				{
					this._peerIds.Clear();
				}
				List<NetManager.IncomingData> pingSimulationList = this._pingSimulationList;
				lock (pingSimulationList)
				{
					this._pingSimulationList.Clear();
				}
				this._connectedPeersCount = 0;
				Queue<NetEvent> netEventsQueue = this._netEventsQueue;
				lock (netEventsQueue)
				{
					this._netEventsQueue.Clear();
				}
			}
		}

		// Token: 0x060000AE RID: 174 RVA: 0x0000546C File Offset: 0x0000366C
		public int GetPeersCount(ConnectionState peerState)
		{
			int count = 0;
			this._peersLock.EnterReadLock();
			for (NetPeer netPeer = this._headPeer; netPeer != null; netPeer = netPeer.NextPeer)
			{
				bool flag = (netPeer.ConnectionState & peerState) > (ConnectionState)0;
				if (flag)
				{
					count++;
				}
			}
			this._peersLock.ExitReadLock();
			return count;
		}

		// Token: 0x060000AF RID: 175 RVA: 0x000054CC File Offset: 0x000036CC
		public void GetPeersNonAlloc(List<NetPeer> peers, ConnectionState peerState)
		{
			peers.Clear();
			this._peersLock.EnterReadLock();
			for (NetPeer netPeer = this._headPeer; netPeer != null; netPeer = netPeer.NextPeer)
			{
				bool flag = (netPeer.ConnectionState & peerState) > (ConnectionState)0;
				if (flag)
				{
					peers.Add(netPeer);
				}
			}
			this._peersLock.ExitReadLock();
		}

		// Token: 0x060000B0 RID: 176 RVA: 0x0000552E File Offset: 0x0000372E
		public void DisconnectAll()
		{
			this.DisconnectAll(null, 0, 0);
		}

		// Token: 0x060000B1 RID: 177 RVA: 0x0000553C File Offset: 0x0000373C
		public void DisconnectAll(byte[] data, int start, int count)
		{
			this._peersLock.EnterReadLock();
			for (NetPeer netPeer = this._headPeer; netPeer != null; netPeer = netPeer.NextPeer)
			{
				this.DisconnectPeer(netPeer, DisconnectReason.DisconnectPeerCalled, SocketError.Success, false, data, start, count, null);
			}
			this._peersLock.ExitReadLock();
		}

		// Token: 0x060000B2 RID: 178 RVA: 0x0000558F File Offset: 0x0000378F
		public void DisconnectPeerForce(NetPeer peer)
		{
			this.DisconnectPeerForce(peer, DisconnectReason.DisconnectPeerCalled, SocketError.Success, null);
		}

		// Token: 0x060000B3 RID: 179 RVA: 0x0000559D File Offset: 0x0000379D
		public void DisconnectPeer(NetPeer peer)
		{
			this.DisconnectPeer(peer, null, 0, 0);
		}

		// Token: 0x060000B4 RID: 180 RVA: 0x000055AB File Offset: 0x000037AB
		public void DisconnectPeer(NetPeer peer, byte[] data)
		{
			this.DisconnectPeer(peer, data, 0, data.Length);
		}

		// Token: 0x060000B5 RID: 181 RVA: 0x000055BB File Offset: 0x000037BB
		public void DisconnectPeer(NetPeer peer, NetDataWriter writer)
		{
			this.DisconnectPeer(peer, writer.Data, 0, writer.Length);
		}

		// Token: 0x060000B6 RID: 182 RVA: 0x000055D4 File Offset: 0x000037D4
		public void DisconnectPeer(NetPeer peer, byte[] data, int start, int count)
		{
			this.DisconnectPeer(peer, DisconnectReason.DisconnectPeerCalled, SocketError.Success, false, data, start, count, null);
		}

		// Token: 0x060000B7 RID: 183 RVA: 0x000055F2 File Offset: 0x000037F2
		public void CreateNtpRequest(IPEndPoint endPoint)
		{
			this._ntpRequests.Add(endPoint, new NtpRequest(endPoint));
		}

		// Token: 0x060000B8 RID: 184 RVA: 0x00005608 File Offset: 0x00003808
		public void CreateNtpRequest(string ntpServerAddress, int port)
		{
			IPEndPoint endPoint = NetUtils.MakeEndPoint(ntpServerAddress, port);
			this._ntpRequests.Add(endPoint, new NtpRequest(endPoint));
		}

		// Token: 0x060000B9 RID: 185 RVA: 0x00005634 File Offset: 0x00003834
		public void CreateNtpRequest(string ntpServerAddress)
		{
			IPEndPoint endPoint = NetUtils.MakeEndPoint(ntpServerAddress, 123);
			this._ntpRequests.Add(endPoint, new NtpRequest(endPoint));
		}

		// Token: 0x060000BA RID: 186 RVA: 0x00005660 File Offset: 0x00003860
		public NetManager.NetPeerEnumerator GetEnumerator()
		{
			return new NetManager.NetPeerEnumerator(this._headPeer);
		}

		// Token: 0x060000BB RID: 187 RVA: 0x00005680 File Offset: 0x00003880
		IEnumerator<NetPeer> IEnumerable<NetPeer>.GetEnumerator()
		{
			return new NetManager.NetPeerEnumerator(this._headPeer);
		}

		// Token: 0x060000BC RID: 188 RVA: 0x000056A4 File Offset: 0x000038A4
		IEnumerator IEnumerable.GetEnumerator()
		{
			return new NetManager.NetPeerEnumerator(this._headPeer);
		}

		// Token: 0x04000066 RID: 102
		private readonly List<NetManager.IncomingData> _pingSimulationList = new List<NetManager.IncomingData>();

		// Token: 0x04000067 RID: 103
		private readonly Random _randomGenerator = new Random();

		// Token: 0x04000068 RID: 104
		private const int MinLatencyThreshold = 5;

		// Token: 0x04000069 RID: 105
		private readonly NetSocket _socket;

		// Token: 0x0400006A RID: 106
		private Thread _logicThread;

		// Token: 0x0400006B RID: 107
		private bool _manualMode;

		// Token: 0x0400006C RID: 108
		private readonly AutoResetEvent _updateTriggerEvent = new AutoResetEvent(true);

		// Token: 0x0400006D RID: 109
		private readonly Queue<NetEvent> _netEventsQueue;

		// Token: 0x0400006E RID: 110
		private NetEvent _netEventPoolHead;

		// Token: 0x0400006F RID: 111
		private readonly INetEventListener _netEventListener;

		// Token: 0x04000070 RID: 112
		private readonly IDeliveryEventListener _deliveryEventListener;

		// Token: 0x04000071 RID: 113
		private readonly INtpEventListener _ntpEventListener;

		// Token: 0x04000072 RID: 114
		private readonly Dictionary<IPEndPoint, NetPeer> _peersDict;

		// Token: 0x04000073 RID: 115
		private readonly Dictionary<IPEndPoint, ConnectionRequest> _requestsDict;

		// Token: 0x04000074 RID: 116
		private readonly Dictionary<IPEndPoint, NtpRequest> _ntpRequests;

		// Token: 0x04000075 RID: 117
		private readonly ReaderWriterLockSlim _peersLock;

		// Token: 0x04000076 RID: 118
		private volatile NetPeer _headPeer;

		// Token: 0x04000077 RID: 119
		private volatile int _connectedPeersCount;

		// Token: 0x04000078 RID: 120
		private readonly List<NetPeer> _connectedPeerListCache;

		// Token: 0x04000079 RID: 121
		private NetPeer[] _peersArray;

		// Token: 0x0400007A RID: 122
		private readonly PacketLayerBase _extraPacketLayer;

		// Token: 0x0400007B RID: 123
		private int _lastPeerId;

		// Token: 0x0400007C RID: 124
		private readonly Queue<int> _peerIds;

		// Token: 0x0400007D RID: 125
		private byte _channelsCount = 1;

		// Token: 0x0400007E RID: 126
		private readonly object _eventLock = new object();

		// Token: 0x0400007F RID: 127
		internal readonly NetPacketPool NetPacketPool;

		// Token: 0x04000080 RID: 128
		public bool UnconnectedMessagesEnabled = false;

		// Token: 0x04000081 RID: 129
		public bool NatPunchEnabled = false;

		// Token: 0x04000082 RID: 130
		public int UpdateTime = 15;

		// Token: 0x04000083 RID: 131
		public int PingInterval = 1000;

		// Token: 0x04000084 RID: 132
		public int DisconnectTimeout = 5000;

		// Token: 0x04000085 RID: 133
		public bool SimulatePacketLoss = false;

		// Token: 0x04000086 RID: 134
		public bool SimulateLatency = false;

		// Token: 0x04000087 RID: 135
		public int SimulationPacketLossChance = 10;

		// Token: 0x04000088 RID: 136
		public int SimulationMinLatency = 30;

		// Token: 0x04000089 RID: 137
		public int SimulationMaxLatency = 100;

		// Token: 0x0400008A RID: 138
		public bool UnsyncedEvents = false;

		// Token: 0x0400008B RID: 139
		public bool UnsyncedReceiveEvent = false;

		// Token: 0x0400008C RID: 140
		public bool UnsyncedDeliveryEvent = false;

		// Token: 0x0400008D RID: 141
		public bool BroadcastReceiveEnabled = false;

		// Token: 0x0400008E RID: 142
		public int ReconnectDelay = 500;

		// Token: 0x0400008F RID: 143
		public int MaxConnectAttempts = 10;

		// Token: 0x04000090 RID: 144
		public bool ReuseAddress = false;

		// Token: 0x04000091 RID: 145
		public readonly NetStatistics Statistics;

		// Token: 0x04000092 RID: 146
		public bool EnableStatistics = false;

		// Token: 0x04000093 RID: 147
		public readonly NatPunchModule NatPunchModule;

		// Token: 0x04000094 RID: 148
		public bool AutoRecycle;

		// Token: 0x04000095 RID: 149
		public IPv6Mode IPv6Enabled = IPv6Mode.SeparateSocket;

		// Token: 0x04000096 RID: 150
		public int MtuOverride = 0;

		// Token: 0x04000097 RID: 151
		public bool UseSafeMtu = false;

		// Token: 0x04000098 RID: 152
		public bool DisconnectOnUnreachable = false;

		// Token: 0x0200004D RID: 77
		private class IPEndPointComparer : IEqualityComparer<IPEndPoint>
		{
			// Token: 0x0600026B RID: 619 RVA: 0x0000CCF8 File Offset: 0x0000AEF8
			public bool Equals(IPEndPoint x, IPEndPoint y)
			{
				return x.Address.Equals(y.Address) && x.Port == y.Port;
			}

			// Token: 0x0600026C RID: 620 RVA: 0x0000CD30 File Offset: 0x0000AF30
			public int GetHashCode(IPEndPoint obj)
			{
				return obj.GetHashCode();
			}
		}

		// Token: 0x0200004E RID: 78
		public struct NetPeerEnumerator : IEnumerator<NetPeer>, IDisposable, IEnumerator
		{
			// Token: 0x0600026E RID: 622 RVA: 0x0000CD51 File Offset: 0x0000AF51
			public NetPeerEnumerator(NetPeer p)
			{
				this._initialPeer = p;
				this._p = null;
			}

			// Token: 0x0600026F RID: 623 RVA: 0x0000CD62 File Offset: 0x0000AF62
			public void Dispose()
			{
			}

			// Token: 0x06000270 RID: 624 RVA: 0x0000CD68 File Offset: 0x0000AF68
			public bool MoveNext()
			{
				this._p = ((this._p == null) ? this._initialPeer : this._p.NextPeer);
				return this._p != null;
			}

			// Token: 0x06000271 RID: 625 RVA: 0x0000CDA6 File Offset: 0x0000AFA6
			public void Reset()
			{
				throw new NotSupportedException();
			}

			// Token: 0x17000047 RID: 71
			// (get) Token: 0x06000272 RID: 626 RVA: 0x0000CDB0 File Offset: 0x0000AFB0
			public NetPeer Current
			{
				get
				{
					return this._p;
				}
			}

			// Token: 0x17000048 RID: 72
			// (get) Token: 0x06000273 RID: 627 RVA: 0x0000CDC8 File Offset: 0x0000AFC8
			object IEnumerator.Current
			{
				get
				{
					return this._p;
				}
			}

			// Token: 0x04000169 RID: 361
			private readonly NetPeer _initialPeer;

			// Token: 0x0400016A RID: 362
			private NetPeer _p;
		}

		// Token: 0x0200004F RID: 79
		private struct IncomingData
		{
			// Token: 0x0400016B RID: 363
			public NetPacket Data;

			// Token: 0x0400016C RID: 364
			public IPEndPoint EndPoint;

			// Token: 0x0400016D RID: 365
			public DateTime TimeWhenGet;
		}
	}
}
