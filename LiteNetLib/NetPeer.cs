using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Net;
using System.Net.Sockets;
using System.Threading;
using LiteNetLib.Utils;

namespace LiteNetLib
{
	// Token: 0x02000024 RID: 36
	public class NetPeer
	{
		// Token: 0x17000012 RID: 18
		// (get) Token: 0x060000E0 RID: 224 RVA: 0x00005E80 File Offset: 0x00004080
		// (set) Token: 0x060000E1 RID: 225 RVA: 0x00005E98 File Offset: 0x00004098
		internal byte ConnectionNum
		{
			get
			{
				return this._connectNum;
			}
			private set
			{
				this._connectNum = value;
				this._mergeData.ConnectionNumber = value;
				this._pingPacket.ConnectionNumber = value;
				this._pongPacket.ConnectionNumber = value;
			}
		}

		// Token: 0x17000013 RID: 19
		// (get) Token: 0x060000E2 RID: 226 RVA: 0x00005ECC File Offset: 0x000040CC
		public ConnectionState ConnectionState
		{
			get
			{
				return this._connectionState;
			}
		}

		// Token: 0x17000014 RID: 20
		// (get) Token: 0x060000E3 RID: 227 RVA: 0x00005EE4 File Offset: 0x000040E4
		internal long ConnectTime
		{
			get
			{
				return this._connectTime;
			}
		}

		// Token: 0x17000015 RID: 21
		// (get) Token: 0x060000E4 RID: 228 RVA: 0x00005EFC File Offset: 0x000040FC
		public int Ping
		{
			get
			{
				return this._avgRtt / 2;
			}
		}

		// Token: 0x17000016 RID: 22
		// (get) Token: 0x060000E5 RID: 229 RVA: 0x00005F18 File Offset: 0x00004118
		public int Mtu
		{
			get
			{
				return this._mtu;
			}
		}

		// Token: 0x17000017 RID: 23
		// (get) Token: 0x060000E6 RID: 230 RVA: 0x00005F30 File Offset: 0x00004130
		public long RemoteTimeDelta
		{
			get
			{
				return this._remoteDelta;
			}
		}

		// Token: 0x17000018 RID: 24
		// (get) Token: 0x060000E7 RID: 231 RVA: 0x00005F48 File Offset: 0x00004148
		public DateTime RemoteUtcTime
		{
			get
			{
				return new DateTime(DateTime.UtcNow.Ticks + this._remoteDelta);
			}
		}

		// Token: 0x17000019 RID: 25
		// (get) Token: 0x060000E8 RID: 232 RVA: 0x00005F74 File Offset: 0x00004174
		public int TimeSinceLastPacket
		{
			get
			{
				return this._timeSinceLastPacket;
			}
		}

		// Token: 0x1700001A RID: 26
		// (get) Token: 0x060000E9 RID: 233 RVA: 0x00005F8C File Offset: 0x0000418C
		internal double ResendDelay
		{
			get
			{
				return this._resendDelay;
			}
		}

		// Token: 0x060000EA RID: 234 RVA: 0x00005FA4 File Offset: 0x000041A4
		internal NetPeer(NetManager netManager, IPEndPoint remoteEndPoint, int id)
		{
			this.Id = id;
			this.Statistics = new NetStatistics();
			this._packetPool = netManager.NetPacketPool;
			this.NetManager = netManager;
			bool flag = netManager.MtuOverride > 0;
			if (flag)
			{
				this.OverrideMtu(netManager.MtuOverride);
			}
			else
			{
				bool useSafeMtu = netManager.UseSafeMtu;
				if (useSafeMtu)
				{
					this.SetMtu(0);
				}
				else
				{
					this.SetMtu(1);
				}
			}
			this.EndPoint = remoteEndPoint;
			this._connectionState = ConnectionState.Connected;
			this._mergeData = new NetPacket(PacketProperty.Merged, NetConstants.MaxPacketSize);
			this._pongPacket = new NetPacket(PacketProperty.Pong, 0);
			this._pingPacket = new NetPacket(PacketProperty.Ping, 0)
			{
				Sequence = 1
			};
			this._unreliableChannel = new Queue<NetPacket>(64);
			this._holdedFragments = new Dictionary<ushort, NetPeer.IncomingFragments>();
			this._deliveredFragments = new Dictionary<ushort, ushort>();
			this._channels = new BaseChannel[(int)(netManager.ChannelsCount * 4)];
			this._channelSendQueue = new Queue<BaseChannel>((int)(netManager.ChannelsCount * 4));
		}

		// Token: 0x060000EB RID: 235 RVA: 0x000060D1 File Offset: 0x000042D1
		private void SetMtu(int mtuIdx)
		{
			this._mtuIdx = mtuIdx;
			this._mtu = NetConstants.PossibleMtu[mtuIdx] - this.NetManager.ExtraPacketSizeForLayer;
		}

		// Token: 0x060000EC RID: 236 RVA: 0x000060F4 File Offset: 0x000042F4
		private void OverrideMtu(int mtuValue)
		{
			this._mtu = mtuValue;
			this._finishMtu = true;
		}

		// Token: 0x060000ED RID: 237 RVA: 0x00006108 File Offset: 0x00004308
		public int GetPacketsCountInReliableQueue(byte channelNumber, bool ordered)
		{
			int idx = (int)(channelNumber * 4 + (ordered ? 2 : 0));
			BaseChannel channel = this._channels[idx];
			return (channel != null) ? ((ReliableChannel)channel).PacketsInQueue : 0;
		}

		// Token: 0x060000EE RID: 238 RVA: 0x00006140 File Offset: 0x00004340
		private BaseChannel CreateChannel(byte idx)
		{
			BaseChannel newChannel = this._channels[(int)idx];
			bool flag = newChannel != null;
			BaseChannel result;
			if (flag)
			{
				result = newChannel;
			}
			else
			{
				switch (idx % 4)
				{
				case 0:
					newChannel = new ReliableChannel(this, false, idx);
					break;
				case 1:
					newChannel = new SequencedChannel(this, false, idx);
					break;
				case 2:
					newChannel = new ReliableChannel(this, true, idx);
					break;
				case 3:
					newChannel = new SequencedChannel(this, true, idx);
					break;
				}
				BaseChannel prevChannel = Interlocked.CompareExchange<BaseChannel>(ref this._channels[(int)idx], newChannel, null);
				bool flag2 = prevChannel != null;
				if (flag2)
				{
					result = prevChannel;
				}
				else
				{
					result = newChannel;
				}
			}
			return result;
		}

		// Token: 0x060000EF RID: 239 RVA: 0x000061DC File Offset: 0x000043DC
		internal NetPeer(NetManager netManager, IPEndPoint remoteEndPoint, int id, byte connectNum, NetDataWriter connectData) : this(netManager, remoteEndPoint, id)
		{
			this._connectTime = DateTime.UtcNow.Ticks;
			this._connectionState = ConnectionState.Outgoing;
			this.ConnectionNum = connectNum;
			this._connectRequestPacket = NetConnectRequestPacket.Make(connectData, remoteEndPoint.Serialize(), this._connectTime);
			this._connectRequestPacket.ConnectionNumber = connectNum;
			this.NetManager.SendRaw(this._connectRequestPacket, this.EndPoint);
			NetDebug.Write(NetLogLevel.Trace, "[CC] ConnectId: {0}, ConnectNum: {1}", new object[]
			{
				this._connectTime,
				connectNum
			});
		}

		// Token: 0x060000F0 RID: 240 RVA: 0x00006280 File Offset: 0x00004480
		internal NetPeer(NetManager netManager, IPEndPoint remoteEndPoint, int id, long connectId, byte connectNum) : this(netManager, remoteEndPoint, id)
		{
			this._connectTime = connectId;
			this._connectionState = ConnectionState.Connected;
			this.ConnectionNum = connectNum;
			this._connectAcceptPacket = NetConnectAcceptPacket.Make(this._connectTime, connectNum, false);
			this.NetManager.SendRaw(this._connectAcceptPacket, this.EndPoint);
			NetDebug.Write(NetLogLevel.Trace, "[CC] ConnectId: {0}", new object[]
			{
				this._connectTime
			});
		}

		// Token: 0x060000F1 RID: 241 RVA: 0x000062FC File Offset: 0x000044FC
		internal void Reject(long connectionId, byte connectionNumber, byte[] data, int start, int length)
		{
			this._connectTime = connectionId;
			this._connectNum = connectionNumber;
			this.Shutdown(data, start, length, false);
		}

		// Token: 0x060000F2 RID: 242 RVA: 0x0000631C File Offset: 0x0000451C
		internal bool ProcessConnectAccept(NetConnectAcceptPacket packet)
		{
			bool flag = this._connectionState != ConnectionState.Outgoing;
			bool result;
			if (flag)
			{
				result = false;
			}
			else
			{
				bool flag2 = packet.ConnectionId != this._connectTime;
				if (flag2)
				{
					NetDebug.Write(NetLogLevel.Trace, "[NC] Invalid connectId: {0}", new object[]
					{
						this._connectTime
					});
					result = false;
				}
				else
				{
					this.ConnectionNum = packet.ConnectionNumber;
					NetDebug.Write(NetLogLevel.Trace, "[NC] Received connection accept", new object[0]);
					Interlocked.Exchange(ref this._timeSinceLastPacket, 0);
					this._connectionState = ConnectionState.Connected;
					result = true;
				}
			}
			return result;
		}

		// Token: 0x060000F3 RID: 243 RVA: 0x000063B0 File Offset: 0x000045B0
		public int GetMaxSinglePacketSize(DeliveryMethod options)
		{
			return this._mtu - NetPacket.GetHeaderSize((options == DeliveryMethod.Unreliable) ? PacketProperty.Unreliable : PacketProperty.Channeled);
		}

		// Token: 0x060000F4 RID: 244 RVA: 0x000063D8 File Offset: 0x000045D8
		public void SendWithDeliveryEvent(byte[] data, byte channelNumber, DeliveryMethod deliveryMethod, object userData)
		{
			bool flag = deliveryMethod != DeliveryMethod.ReliableOrdered && deliveryMethod > DeliveryMethod.ReliableUnordered;
			if (flag)
			{
				throw new ArgumentException("Delivery event will work only for ReliableOrdered/Unordered packets");
			}
			this.SendInternal(data, 0, data.Length, channelNumber, deliveryMethod, userData);
		}

		// Token: 0x060000F5 RID: 245 RVA: 0x00006410 File Offset: 0x00004610
		public void SendWithDeliveryEvent(byte[] data, int start, int length, byte channelNumber, DeliveryMethod deliveryMethod, object userData)
		{
			bool flag = deliveryMethod != DeliveryMethod.ReliableOrdered && deliveryMethod > DeliveryMethod.ReliableUnordered;
			if (flag)
			{
				throw new ArgumentException("Delivery event will work only for ReliableOrdered/Unordered packets");
			}
			this.SendInternal(data, start, length, channelNumber, deliveryMethod, userData);
		}

		// Token: 0x060000F6 RID: 246 RVA: 0x0000644C File Offset: 0x0000464C
		public void SendWithDeliveryEvent(NetDataWriter dataWriter, byte channelNumber, DeliveryMethod deliveryMethod, object userData)
		{
			bool flag = deliveryMethod != DeliveryMethod.ReliableOrdered && deliveryMethod > DeliveryMethod.ReliableUnordered;
			if (flag)
			{
				throw new ArgumentException("Delivery event will work only for ReliableOrdered/Unordered packets");
			}
			this.SendInternal(dataWriter.Data, 0, dataWriter.Length, channelNumber, deliveryMethod, userData);
		}

		// Token: 0x060000F7 RID: 247 RVA: 0x0000648C File Offset: 0x0000468C
		public void Send(byte[] data, DeliveryMethod deliveryMethod)
		{
			this.SendInternal(data, 0, data.Length, 0, deliveryMethod, null);
		}

		// Token: 0x060000F8 RID: 248 RVA: 0x0000649E File Offset: 0x0000469E
		public void Send(NetDataWriter dataWriter, DeliveryMethod deliveryMethod)
		{
			this.SendInternal(dataWriter.Data, 0, dataWriter.Length, 0, deliveryMethod, null);
		}

		// Token: 0x060000F9 RID: 249 RVA: 0x000064B8 File Offset: 0x000046B8
		public void Send(byte[] data, int start, int length, DeliveryMethod options)
		{
			this.SendInternal(data, start, length, 0, options, null);
		}

		// Token: 0x060000FA RID: 250 RVA: 0x000064C9 File Offset: 0x000046C9
		public void Send(byte[] data, byte channelNumber, DeliveryMethod deliveryMethod)
		{
			this.SendInternal(data, 0, data.Length, channelNumber, deliveryMethod, null);
		}

		// Token: 0x060000FB RID: 251 RVA: 0x000064DB File Offset: 0x000046DB
		public void Send(NetDataWriter dataWriter, byte channelNumber, DeliveryMethod deliveryMethod)
		{
			this.SendInternal(dataWriter.Data, 0, dataWriter.Length, channelNumber, deliveryMethod, null);
		}

		// Token: 0x060000FC RID: 252 RVA: 0x000064F5 File Offset: 0x000046F5
		public void Send(byte[] data, int start, int length, byte channelNumber, DeliveryMethod deliveryMethod)
		{
			this.SendInternal(data, start, length, channelNumber, deliveryMethod, null);
		}

		// Token: 0x060000FD RID: 253 RVA: 0x00006508 File Offset: 0x00004708
		private void SendInternal(byte[] data, int start, int length, byte channelNumber, DeliveryMethod deliveryMethod, object userData)
		{
			bool flag = this._connectionState != ConnectionState.Connected || (int)channelNumber >= this._channels.Length;
			if (!flag)
			{
				BaseChannel channel = null;
				bool flag2 = deliveryMethod == DeliveryMethod.Unreliable;
				PacketProperty property;
				if (flag2)
				{
					property = PacketProperty.Unreliable;
				}
				else
				{
					property = PacketProperty.Channeled;
					channel = this.CreateChannel((byte)(channelNumber * 4 + deliveryMethod));
				}
				NetDebug.Write("[RS]Packet: " + property.ToString(), new object[0]);
				int headerSize = NetPacket.GetHeaderSize(property);
				int mtu = this._mtu;
				bool flag3 = length + headerSize > mtu;
				if (flag3)
				{
					bool flag4 = deliveryMethod != DeliveryMethod.ReliableOrdered && deliveryMethod > DeliveryMethod.ReliableUnordered;
					if (flag4)
					{
						throw new TooBigPacketException("Unreliable or ReliableSequenced packet size exceeded maximum of " + (mtu - headerSize).ToString() + " bytes, Check allowed size by GetMaxSinglePacketSize()");
					}
					int packetFullSize = mtu - headerSize;
					int packetDataSize = packetFullSize - 6;
					int totalPackets = length / packetDataSize + ((length % packetDataSize == 0) ? 0 : 1);
					NetDebug.Write("FragmentSend:\n MTU: {0}\n headerSize: {1}\n packetFullSize: {2}\n packetDataSize: {3}\n totalPackets: {4}", new object[]
					{
						mtu,
						headerSize,
						packetFullSize,
						packetDataSize,
						totalPackets
					});
					bool flag5 = totalPackets > 65535;
					if (flag5)
					{
						throw new TooBigPacketException("Data was split in " + totalPackets.ToString() + " fragments, which exceeds " + ushort.MaxValue.ToString());
					}
					ushort currentFragmentId = (ushort)Interlocked.Increment(ref this._fragmentId);
					ushort partIdx = 0;
					while ((int)partIdx < totalPackets)
					{
						int sendLength = (length > packetDataSize) ? packetDataSize : length;
						NetPacket p = this._packetPool.GetPacket(headerSize + sendLength + 6);
						p.Property = property;
						p.UserData = userData;
						p.FragmentId = currentFragmentId;
						p.FragmentPart = partIdx;
						p.FragmentsTotal = (ushort)totalPackets;
						p.MarkFragmented();
						Buffer.BlockCopy(data, start + (int)partIdx * packetDataSize, p.RawData, 10, sendLength);
						channel.AddToQueue(p);
						length -= sendLength;
						partIdx += 1;
					}
				}
				else
				{
					NetPacket packet = this._packetPool.GetPacket(headerSize + length);
					packet.Property = property;
					Buffer.BlockCopy(data, start, packet.RawData, headerSize, length);
					packet.UserData = userData;
					bool flag6 = channel == null;
					if (flag6)
					{
						Queue<NetPacket> unreliableChannel = this._unreliableChannel;
						lock (unreliableChannel)
						{
							this._unreliableChannel.Enqueue(packet);
						}
					}
					else
					{
						channel.AddToQueue(packet);
					}
				}
			}
		}

		// Token: 0x060000FE RID: 254 RVA: 0x000067A4 File Offset: 0x000049A4
		public void Disconnect(byte[] data)
		{
			this.NetManager.DisconnectPeer(this, data);
		}

		// Token: 0x060000FF RID: 255 RVA: 0x000067B5 File Offset: 0x000049B5
		public void Disconnect(NetDataWriter writer)
		{
			this.NetManager.DisconnectPeer(this, writer);
		}

		// Token: 0x06000100 RID: 256 RVA: 0x000067C6 File Offset: 0x000049C6
		public void Disconnect(byte[] data, int start, int count)
		{
			this.NetManager.DisconnectPeer(this, data, start, count);
		}

		// Token: 0x06000101 RID: 257 RVA: 0x000067D9 File Offset: 0x000049D9
		public void Disconnect()
		{
			this.NetManager.DisconnectPeer(this);
		}

		// Token: 0x06000102 RID: 258 RVA: 0x000067EC File Offset: 0x000049EC
		internal DisconnectResult ProcessDisconnect(NetPacket packet)
		{
			bool flag = (this._connectionState == ConnectionState.Connected || this._connectionState == ConnectionState.Outgoing) && packet.Size >= 9 && BitConverter.ToInt64(packet.RawData, 1) == this._connectTime && packet.ConnectionNumber == this._connectNum;
			DisconnectResult result;
			if (flag)
			{
				result = ((this._connectionState == ConnectionState.Connected) ? DisconnectResult.Disconnect : DisconnectResult.Reject);
			}
			else
			{
				result = DisconnectResult.None;
			}
			return result;
		}

		// Token: 0x06000103 RID: 259 RVA: 0x00006858 File Offset: 0x00004A58
		internal void AddToReliableChannelSendQueue(BaseChannel channel)
		{
			Queue<BaseChannel> channelSendQueue = this._channelSendQueue;
			lock (channelSendQueue)
			{
				this._channelSendQueue.Enqueue(channel);
			}
		}

		// Token: 0x06000104 RID: 260 RVA: 0x000068A0 File Offset: 0x00004AA0
		internal ShutdownResult Shutdown(byte[] data, int start, int length, bool force)
		{
			object shutdownLock = this._shutdownLock;
			ShutdownResult result2;
			lock (shutdownLock)
			{
				bool flag = this._connectionState == ConnectionState.Disconnected || this._connectionState == ConnectionState.ShutdownRequested;
				if (flag)
				{
					result2 = ShutdownResult.None;
				}
				else
				{
					ShutdownResult result = (this._connectionState == ConnectionState.Connected) ? ShutdownResult.WasConnected : ShutdownResult.Success;
					if (force)
					{
						this._connectionState = ConnectionState.Disconnected;
						result2 = result;
					}
					else
					{
						Interlocked.Exchange(ref this._timeSinceLastPacket, 0);
						this._shutdownPacket = new NetPacket(PacketProperty.Disconnect, length)
						{
							ConnectionNumber = this._connectNum
						};
						FastBitConverter.GetBytes(this._shutdownPacket.RawData, 1, this._connectTime);
						bool flag2 = this._shutdownPacket.Size >= this._mtu;
						if (flag2)
						{
							NetDebug.WriteError("[Peer] Disconnect additional data size more than MTU - 8!", new object[0]);
						}
						else
						{
							bool flag3 = data != null && length > 0;
							if (flag3)
							{
								Buffer.BlockCopy(data, start, this._shutdownPacket.RawData, 9, length);
							}
						}
						this._connectionState = ConnectionState.ShutdownRequested;
						NetDebug.Write("[Peer] Send disconnect", new object[0]);
						this.NetManager.SendRaw(this._shutdownPacket, this.EndPoint);
						result2 = result;
					}
				}
			}
			return result2;
		}

		// Token: 0x06000105 RID: 261 RVA: 0x000069F8 File Offset: 0x00004BF8
		private void UpdateRoundTripTime(int roundTripTime)
		{
			this._rtt += roundTripTime;
			this._rttCount++;
			this._avgRtt = this._rtt / this._rttCount;
			this._resendDelay = 25.0 + (double)this._avgRtt * 2.1;
		}

		// Token: 0x06000106 RID: 262 RVA: 0x00006A58 File Offset: 0x00004C58
		internal void AddReliablePacket(DeliveryMethod method, NetPacket p)
		{
			bool isFragmented = p.IsFragmented;
			if (isFragmented)
			{
				NetDebug.Write("Fragment. Id: {0}, Part: {1}, Total: {2}", new object[]
				{
					p.FragmentId,
					p.FragmentPart,
					p.FragmentsTotal
				});
				ushort packetFragId = p.FragmentId;
				NetPeer.IncomingFragments incomingFragments;
				bool flag = !this._holdedFragments.TryGetValue(packetFragId, out incomingFragments);
				if (flag)
				{
					incomingFragments = new NetPeer.IncomingFragments
					{
						Fragments = new NetPacket[(int)p.FragmentsTotal],
						ChannelId = p.ChannelId
					};
					this._holdedFragments.Add(packetFragId, incomingFragments);
				}
				NetPacket[] fragments = incomingFragments.Fragments;
				bool flag2 = (int)p.FragmentPart >= fragments.Length || fragments[(int)p.FragmentPart] != null || p.ChannelId != incomingFragments.ChannelId;
				if (flag2)
				{
					this._packetPool.Recycle(p);
					NetDebug.WriteError("Invalid fragment packet", new object[0]);
				}
				else
				{
					fragments[(int)p.FragmentPart] = p;
					incomingFragments.ReceivedCount++;
					incomingFragments.TotalSize += p.Size - 10;
					bool flag3 = incomingFragments.ReceivedCount != fragments.Length;
					if (!flag3)
					{
						NetPacket resultingPacket = this._packetPool.GetPacket(incomingFragments.TotalSize);
						int pos = 0;
						for (int i = 0; i < incomingFragments.ReceivedCount; i++)
						{
							NetPacket fragment = fragments[i];
							int writtenSize = fragment.Size - 10;
							bool flag4 = pos + writtenSize > resultingPacket.RawData.Length;
							if (flag4)
							{
								this._holdedFragments.Remove(packetFragId);
								NetDebug.WriteError("Fragment error pos: {0} >= resultPacketSize: {1} , totalSize: {2}", new object[]
								{
									pos + writtenSize,
									resultingPacket.RawData.Length,
									incomingFragments.TotalSize
								});
								return;
							}
							Buffer.BlockCopy(fragment.RawData, 10, resultingPacket.RawData, pos, writtenSize);
							pos += writtenSize;
							this._packetPool.Recycle(fragment);
							fragments[i] = null;
						}
						this._holdedFragments.Remove(packetFragId);
						this.NetManager.CreateReceiveEvent(resultingPacket, method, 0, this);
					}
				}
			}
			else
			{
				this.NetManager.CreateReceiveEvent(p, method, 4, this);
			}
		}

		// Token: 0x06000107 RID: 263 RVA: 0x00006CC0 File Offset: 0x00004EC0
		private void ProcessMtuPacket(NetPacket packet)
		{
			bool flag = packet.Size < NetConstants.PossibleMtu[0];
			if (!flag)
			{
				int receivedMtu = BitConverter.ToInt32(packet.RawData, 1);
				int endMtuCheck = BitConverter.ToInt32(packet.RawData, packet.Size - 4);
				bool flag2 = receivedMtu != packet.Size || receivedMtu != endMtuCheck || receivedMtu > NetConstants.MaxPacketSize;
				if (flag2)
				{
					NetDebug.WriteError("[MTU] Broken packet. RMTU {0}, EMTU {1}, PSIZE {2}", new object[]
					{
						receivedMtu,
						endMtuCheck,
						packet.Size
					});
				}
				else
				{
					bool flag3 = packet.Property == PacketProperty.MtuCheck;
					if (flag3)
					{
						this._mtuCheckAttempts = 0;
						NetDebug.Write("[MTU] check. send back: " + receivedMtu.ToString(), new object[0]);
						packet.Property = PacketProperty.MtuOk;
						this.NetManager.SendRawAndRecycle(packet, this.EndPoint);
					}
					else
					{
						bool flag4 = receivedMtu > this._mtu && !this._finishMtu;
						if (flag4)
						{
							bool flag5 = receivedMtu != NetConstants.PossibleMtu[this._mtuIdx + 1];
							if (!flag5)
							{
								object mtuMutex = this._mtuMutex;
								lock (mtuMutex)
								{
									this.SetMtu(this._mtuIdx + 1);
								}
								bool flag6 = this._mtuIdx == NetConstants.PossibleMtu.Length - 1;
								if (flag6)
								{
									this._finishMtu = true;
								}
								NetDebug.Write("[MTU] ok. Increase to: " + this._mtu.ToString(), new object[0]);
							}
						}
					}
				}
			}
		}

		// Token: 0x06000108 RID: 264 RVA: 0x00006E68 File Offset: 0x00005068
		private void UpdateMtuLogic(int deltaTime)
		{
			bool finishMtu = this._finishMtu;
			if (!finishMtu)
			{
				this._mtuCheckTimer += deltaTime;
				bool flag = this._mtuCheckTimer < 1000;
				if (!flag)
				{
					this._mtuCheckTimer = 0;
					this._mtuCheckAttempts++;
					bool flag2 = this._mtuCheckAttempts >= 4;
					if (flag2)
					{
						this._finishMtu = true;
					}
					else
					{
						object mtuMutex = this._mtuMutex;
						lock (mtuMutex)
						{
							bool flag3 = this._mtuIdx >= NetConstants.PossibleMtu.Length - 1;
							if (!flag3)
							{
								int newMtu = NetConstants.PossibleMtu[this._mtuIdx + 1] - this.NetManager.ExtraPacketSizeForLayer;
								NetPacket p = this._packetPool.GetPacket(newMtu);
								p.Property = PacketProperty.MtuCheck;
								FastBitConverter.GetBytes(p.RawData, 1, newMtu);
								FastBitConverter.GetBytes(p.RawData, p.Size - 4, newMtu);
								bool flag4 = this.NetManager.SendRawAndRecycle(p, this.EndPoint) <= 0;
								if (flag4)
								{
									this._finishMtu = true;
								}
							}
						}
					}
				}
			}
		}

		// Token: 0x06000109 RID: 265 RVA: 0x00006FA8 File Offset: 0x000051A8
		internal ConnectRequestResult ProcessConnectRequest(NetConnectRequestPacket connRequest)
		{
			ConnectionState connectionState = this._connectionState;
			ConnectionState connectionState2 = connectionState;
			if (connectionState2 <= ConnectionState.Connected)
			{
				if (connectionState2 != ConnectionState.Outgoing)
				{
					if (connectionState2 == ConnectionState.Connected)
					{
						bool flag = connRequest.ConnectionTime == this._connectTime;
						if (flag)
						{
							this.NetManager.SendRaw(this._connectAcceptPacket, this.EndPoint);
						}
						else
						{
							bool flag2 = connRequest.ConnectionTime > this._connectTime;
							if (flag2)
							{
								return ConnectRequestResult.Reconnection;
							}
						}
					}
				}
				else
				{
					bool flag3 = connRequest.ConnectionTime < this._connectTime;
					if (flag3)
					{
						return ConnectRequestResult.P2PLose;
					}
					bool flag4 = connRequest.ConnectionTime == this._connectTime;
					if (flag4)
					{
						SocketAddress remoteBytes = this.EndPoint.Serialize();
						byte[] localBytes = connRequest.TargetAddress;
						for (int i = remoteBytes.Size - 1; i >= 0; i--)
						{
							byte rb = remoteBytes[i];
							bool flag5 = rb == localBytes[i];
							if (!flag5)
							{
								bool flag6 = rb < localBytes[i];
								if (flag6)
								{
									return ConnectRequestResult.P2PLose;
								}
							}
						}
					}
				}
			}
			else if (connectionState2 == ConnectionState.ShutdownRequested || connectionState2 == ConnectionState.Disconnected)
			{
				bool flag7 = connRequest.ConnectionTime >= this._connectTime;
				if (flag7)
				{
					return ConnectRequestResult.NewConnection;
				}
			}
			return ConnectRequestResult.None;
		}

		// Token: 0x0600010A RID: 266 RVA: 0x000070F4 File Offset: 0x000052F4
		internal void ProcessPacket(NetPacket packet)
		{
			bool flag = this._connectionState == ConnectionState.Outgoing || this._connectionState == ConnectionState.Disconnected;
			if (flag)
			{
				this._packetPool.Recycle(packet);
			}
			else
			{
				bool flag2 = packet.Property == PacketProperty.ShutdownOk;
				if (flag2)
				{
					bool flag3 = this._connectionState == ConnectionState.ShutdownRequested;
					if (flag3)
					{
						this._connectionState = ConnectionState.Disconnected;
					}
					this._packetPool.Recycle(packet);
				}
				else
				{
					bool flag4 = packet.ConnectionNumber != this._connectNum;
					if (flag4)
					{
						NetDebug.Write(NetLogLevel.Trace, "[RR]Old packet", new object[0]);
						this._packetPool.Recycle(packet);
					}
					else
					{
						Interlocked.Exchange(ref this._timeSinceLastPacket, 0);
						NetDebug.Write("[RR]PacketProperty: {0}", new object[]
						{
							packet.Property
						});
						switch (packet.Property)
						{
						case PacketProperty.Unreliable:
							this.NetManager.CreateReceiveEvent(packet, DeliveryMethod.Unreliable, 1, this);
							return;
						case PacketProperty.Channeled:
						case PacketProperty.Ack:
						{
							bool flag5 = (int)packet.ChannelId > this._channels.Length;
							if (flag5)
							{
								this._packetPool.Recycle(packet);
								return;
							}
							BaseChannel channel = this._channels[(int)packet.ChannelId] ?? ((packet.Property == PacketProperty.Ack) ? null : this.CreateChannel(packet.ChannelId));
							bool flag6 = channel != null;
							if (flag6)
							{
								bool flag7 = !channel.ProcessPacket(packet);
								if (flag7)
								{
									this._packetPool.Recycle(packet);
								}
							}
							return;
						}
						case PacketProperty.Ping:
						{
							bool flag8 = NetUtils.RelativeSequenceNumber((int)packet.Sequence, (int)this._pongPacket.Sequence) > 0;
							if (flag8)
							{
								NetDebug.Write("[PP]Ping receive, send pong", new object[0]);
								FastBitConverter.GetBytes(this._pongPacket.RawData, 3, DateTime.UtcNow.Ticks);
								this._pongPacket.Sequence = packet.Sequence;
								this.NetManager.SendRaw(this._pongPacket, this.EndPoint);
							}
							this._packetPool.Recycle(packet);
							return;
						}
						case PacketProperty.Pong:
						{
							bool flag9 = packet.Sequence == this._pingPacket.Sequence;
							if (flag9)
							{
								this._pingTimer.Stop();
								int elapsedMs = (int)this._pingTimer.ElapsedMilliseconds;
								this._remoteDelta = BitConverter.ToInt64(packet.RawData, 3) + (long)elapsedMs * 10000L / 2L - DateTime.UtcNow.Ticks;
								this.UpdateRoundTripTime(elapsedMs);
								this.NetManager.ConnectionLatencyUpdated(this, elapsedMs / 2);
								NetDebug.Write("[PP]Ping: {0} - {1} - {2}", new object[]
								{
									packet.Sequence,
									elapsedMs,
									this._remoteDelta
								});
							}
							this._packetPool.Recycle(packet);
							return;
						}
						case PacketProperty.MtuCheck:
						case PacketProperty.MtuOk:
							this.ProcessMtuPacket(packet);
							return;
						case PacketProperty.Merged:
						{
							int pos = 1;
							while (pos < packet.Size)
							{
								ushort size = BitConverter.ToUInt16(packet.RawData, pos);
								pos += 2;
								bool flag10 = packet.RawData.Length - pos < (int)size;
								if (flag10)
								{
									break;
								}
								NetPacket mergedPacket = this._packetPool.GetPacket((int)size);
								Buffer.BlockCopy(packet.RawData, pos, mergedPacket.RawData, 0, (int)size);
								mergedPacket.Size = (int)size;
								bool flag11 = !mergedPacket.Verify();
								if (flag11)
								{
									break;
								}
								pos += (int)size;
								this.ProcessPacket(mergedPacket);
							}
							this._packetPool.Recycle(packet);
							return;
						}
						}
						NetDebug.WriteError("Error! Unexpected packet type: " + packet.Property.ToString(), new object[0]);
					}
				}
			}
		}

		// Token: 0x0600010B RID: 267 RVA: 0x000074E8 File Offset: 0x000056E8
		private void SendMerged()
		{
			bool flag = this._mergeCount == 0;
			if (!flag)
			{
				bool flag2 = this._mergeCount > 1;
				int bytesSent;
				if (flag2)
				{
					NetDebug.Write("[P]Send merged: " + this._mergePos.ToString() + ", count: " + this._mergeCount.ToString(), new object[0]);
					bytesSent = this.NetManager.SendRaw(this._mergeData.RawData, 0, 1 + this._mergePos, this.EndPoint);
				}
				else
				{
					bytesSent = this.NetManager.SendRaw(this._mergeData.RawData, 3, this._mergePos - 2, this.EndPoint);
				}
				bool enableStatistics = this.NetManager.EnableStatistics;
				if (enableStatistics)
				{
					this.Statistics.IncrementPacketsSent();
					this.Statistics.AddBytesSent((long)bytesSent);
				}
				this._mergePos = 0;
				this._mergeCount = 0;
			}
		}

		// Token: 0x0600010C RID: 268 RVA: 0x000075D4 File Offset: 0x000057D4
		internal void SendUserData(NetPacket packet)
		{
			packet.ConnectionNumber = this._connectNum;
			int mergedPacketSize = 1 + packet.Size + 2;
			bool flag = mergedPacketSize + 20 >= this._mtu;
			if (flag)
			{
				NetDebug.Write(NetLogLevel.Trace, "[P]SendingPacket: " + packet.Property.ToString(), new object[0]);
				int bytesSent = this.NetManager.SendRaw(packet, this.EndPoint);
				bool enableStatistics = this.NetManager.EnableStatistics;
				if (enableStatistics)
				{
					this.Statistics.IncrementPacketsSent();
					this.Statistics.AddBytesSent((long)bytesSent);
				}
			}
			else
			{
				bool flag2 = this._mergePos + mergedPacketSize > this._mtu;
				if (flag2)
				{
					this.SendMerged();
				}
				FastBitConverter.GetBytes(this._mergeData.RawData, this._mergePos + 1, (ushort)packet.Size);
				Buffer.BlockCopy(packet.RawData, 0, this._mergeData.RawData, this._mergePos + 1 + 2, packet.Size);
				this._mergePos += packet.Size + 2;
				this._mergeCount++;
			}
		}

		// Token: 0x0600010D RID: 269 RVA: 0x00007708 File Offset: 0x00005908
		internal void Update(int deltaTime)
		{
			Interlocked.Add(ref this._timeSinceLastPacket, deltaTime);
			ConnectionState connectionState = this._connectionState;
			ConnectionState connectionState2 = connectionState;
			if (connectionState2 <= ConnectionState.Connected)
			{
				if (connectionState2 == ConnectionState.Outgoing)
				{
					this._connectTimer += deltaTime;
					bool flag = this._connectTimer > this.NetManager.ReconnectDelay;
					if (flag)
					{
						this._connectTimer = 0;
						this._connectAttempts++;
						bool flag2 = this._connectAttempts > this.NetManager.MaxConnectAttempts;
						if (flag2)
						{
							this.NetManager.DisconnectPeerForce(this, DisconnectReason.ConnectionFailed, SocketError.Success, null);
						}
						else
						{
							this.NetManager.SendRaw(this._connectRequestPacket, this.EndPoint);
						}
					}
					return;
				}
				if (connectionState2 == ConnectionState.Connected)
				{
					bool flag3 = this._timeSinceLastPacket > this.NetManager.DisconnectTimeout;
					if (flag3)
					{
						NetDebug.Write("[UPDATE] Disconnect by timeout: {0} > {1}", new object[]
						{
							this._timeSinceLastPacket,
							this.NetManager.DisconnectTimeout
						});
						this.NetManager.DisconnectPeerForce(this, DisconnectReason.Timeout, SocketError.Success, null);
						return;
					}
				}
			}
			else
			{
				if (connectionState2 == ConnectionState.ShutdownRequested)
				{
					bool flag4 = this._timeSinceLastPacket > this.NetManager.DisconnectTimeout;
					if (flag4)
					{
						this._connectionState = ConnectionState.Disconnected;
					}
					else
					{
						this._shutdownTimer += deltaTime;
						bool flag5 = this._shutdownTimer >= 300;
						if (flag5)
						{
							this._shutdownTimer = 0;
							this.NetManager.SendRaw(this._shutdownPacket, this.EndPoint);
						}
					}
					return;
				}
				if (connectionState2 == ConnectionState.Disconnected)
				{
					return;
				}
			}
			this._pingSendTimer += deltaTime;
			bool flag6 = this._pingSendTimer >= this.NetManager.PingInterval;
			if (flag6)
			{
				NetDebug.Write("[PP] Send ping...", new object[0]);
				this._pingSendTimer = 0;
				NetPacket pingPacket = this._pingPacket;
				ushort sequence = pingPacket.Sequence;
				pingPacket.Sequence = sequence + 1;
				bool isRunning = this._pingTimer.IsRunning;
				if (isRunning)
				{
					this.UpdateRoundTripTime((int)this._pingTimer.ElapsedMilliseconds);
				}
				this._pingTimer.Reset();
				this._pingTimer.Start();
				this.NetManager.SendRaw(this._pingPacket, this.EndPoint);
			}
			this._rttResetTimer += deltaTime;
			bool flag7 = this._rttResetTimer >= this.NetManager.PingInterval * 3;
			if (flag7)
			{
				this._rttResetTimer = 0;
				this._rtt = this._avgRtt;
				this._rttCount = 1;
			}
			this.UpdateMtuLogic(deltaTime);
			bool flag8 = this._channelSendQueue.Count > 0;
			if (flag8)
			{
				Queue<BaseChannel> channelSendQueue = this._channelSendQueue;
				lock (channelSendQueue)
				{
					int count = this._channelSendQueue.Count;
					while (count-- > 0)
					{
						BaseChannel channel = this._channelSendQueue.Dequeue();
						bool flag9 = channel.SendAndCheckQueue();
						if (flag9)
						{
							this._channelSendQueue.Enqueue(channel);
						}
					}
				}
			}
			bool flag10 = this._unreliableChannel.Count > 0;
			if (flag10)
			{
				Queue<NetPacket> unreliableChannel = this._unreliableChannel;
				lock (unreliableChannel)
				{
					while (this._unreliableChannel.Count > 0)
					{
						NetPacket packet = this._unreliableChannel.Dequeue();
						this.SendUserData(packet);
						this.NetManager.NetPacketPool.Recycle(packet);
					}
				}
			}
			this.SendMerged();
		}

		// Token: 0x0600010E RID: 270 RVA: 0x00007AD0 File Offset: 0x00005CD0
		internal void RecycleAndDeliver(NetPacket packet)
		{
			bool flag = packet.UserData != null;
			if (flag)
			{
				bool isFragmented = packet.IsFragmented;
				if (isFragmented)
				{
					ushort fragCount;
					this._deliveredFragments.TryGetValue(packet.FragmentId, out fragCount);
					fragCount += 1;
					bool flag2 = fragCount == packet.FragmentsTotal;
					if (flag2)
					{
						this.NetManager.MessageDelivered(this, packet.UserData);
						this._deliveredFragments.Remove(packet.FragmentId);
					}
					else
					{
						this._deliveredFragments[packet.FragmentId] = fragCount;
					}
				}
				else
				{
					this.NetManager.MessageDelivered(this, packet.UserData);
				}
				packet.UserData = null;
			}
			this._packetPool.Recycle(packet);
		}

		// Token: 0x040000D1 RID: 209
		private int _rtt;

		// Token: 0x040000D2 RID: 210
		private int _avgRtt;

		// Token: 0x040000D3 RID: 211
		private int _rttCount;

		// Token: 0x040000D4 RID: 212
		private double _resendDelay = 27.0;

		// Token: 0x040000D5 RID: 213
		private int _pingSendTimer;

		// Token: 0x040000D6 RID: 214
		private int _rttResetTimer;

		// Token: 0x040000D7 RID: 215
		private readonly Stopwatch _pingTimer = new Stopwatch();

		// Token: 0x040000D8 RID: 216
		private int _timeSinceLastPacket;

		// Token: 0x040000D9 RID: 217
		private long _remoteDelta;

		// Token: 0x040000DA RID: 218
		private readonly NetPacketPool _packetPool;

		// Token: 0x040000DB RID: 219
		private readonly object _shutdownLock = new object();

		// Token: 0x040000DC RID: 220
		internal volatile NetPeer NextPeer;

		// Token: 0x040000DD RID: 221
		internal NetPeer PrevPeer;

		// Token: 0x040000DE RID: 222
		private readonly Queue<NetPacket> _unreliableChannel;

		// Token: 0x040000DF RID: 223
		private readonly Queue<BaseChannel> _channelSendQueue;

		// Token: 0x040000E0 RID: 224
		private readonly BaseChannel[] _channels;

		// Token: 0x040000E1 RID: 225
		private int _mtu;

		// Token: 0x040000E2 RID: 226
		private int _mtuIdx;

		// Token: 0x040000E3 RID: 227
		private bool _finishMtu;

		// Token: 0x040000E4 RID: 228
		private int _mtuCheckTimer;

		// Token: 0x040000E5 RID: 229
		private int _mtuCheckAttempts;

		// Token: 0x040000E6 RID: 230
		private const int MtuCheckDelay = 1000;

		// Token: 0x040000E7 RID: 231
		private const int MaxMtuCheckAttempts = 4;

		// Token: 0x040000E8 RID: 232
		private readonly object _mtuMutex = new object();

		// Token: 0x040000E9 RID: 233
		private int _fragmentId;

		// Token: 0x040000EA RID: 234
		private readonly Dictionary<ushort, NetPeer.IncomingFragments> _holdedFragments;

		// Token: 0x040000EB RID: 235
		private readonly Dictionary<ushort, ushort> _deliveredFragments;

		// Token: 0x040000EC RID: 236
		private readonly NetPacket _mergeData;

		// Token: 0x040000ED RID: 237
		private int _mergePos;

		// Token: 0x040000EE RID: 238
		private int _mergeCount;

		// Token: 0x040000EF RID: 239
		private int _connectAttempts;

		// Token: 0x040000F0 RID: 240
		private int _connectTimer;

		// Token: 0x040000F1 RID: 241
		private long _connectTime;

		// Token: 0x040000F2 RID: 242
		private byte _connectNum;

		// Token: 0x040000F3 RID: 243
		private ConnectionState _connectionState;

		// Token: 0x040000F4 RID: 244
		private NetPacket _shutdownPacket;

		// Token: 0x040000F5 RID: 245
		private const int ShutdownDelay = 300;

		// Token: 0x040000F6 RID: 246
		private int _shutdownTimer;

		// Token: 0x040000F7 RID: 247
		private readonly NetPacket _pingPacket;

		// Token: 0x040000F8 RID: 248
		private readonly NetPacket _pongPacket;

		// Token: 0x040000F9 RID: 249
		private readonly NetPacket _connectRequestPacket;

		// Token: 0x040000FA RID: 250
		private readonly NetPacket _connectAcceptPacket;

		// Token: 0x040000FB RID: 251
		public readonly IPEndPoint EndPoint;

		// Token: 0x040000FC RID: 252
		public readonly NetManager NetManager;

		// Token: 0x040000FD RID: 253
		public readonly int Id;

		// Token: 0x040000FE RID: 254
		public object Tag;

		// Token: 0x040000FF RID: 255
		public readonly NetStatistics Statistics;

		// Token: 0x02000050 RID: 80
		private class IncomingFragments
		{
			// Token: 0x0400016E RID: 366
			public NetPacket[] Fragments;

			// Token: 0x0400016F RID: 367
			public int ReceivedCount;

			// Token: 0x04000170 RID: 368
			public int TotalSize;

			// Token: 0x04000171 RID: 369
			public byte ChannelId;
		}
	}
}
