using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Sockets;
using LiteNetLib.Utils;

namespace LiteNetLib
{
	// Token: 0x0200000F RID: 15
	public sealed class NatPunchModule
	{
		// Token: 0x0600004F RID: 79 RVA: 0x00002A94 File Offset: 0x00000C94
		internal NatPunchModule(NetSocket socket)
		{
			this._socket = socket;
			this._netPacketProcessor.SubscribeReusable<NatPunchModule.NatIntroduceResponsePacket>(new Action<NatPunchModule.NatIntroduceResponsePacket>(this.OnNatIntroductionResponse));
			this._netPacketProcessor.SubscribeReusable<NatPunchModule.NatIntroduceRequestPacket, IPEndPoint>(new Action<NatPunchModule.NatIntroduceRequestPacket, IPEndPoint>(this.OnNatIntroductionRequest));
			this._netPacketProcessor.SubscribeReusable<NatPunchModule.NatPunchPacket, IPEndPoint>(new Action<NatPunchModule.NatPunchPacket, IPEndPoint>(this.OnNatPunch));
		}

		// Token: 0x06000050 RID: 80 RVA: 0x00002B34 File Offset: 0x00000D34
		internal void ProcessMessage(IPEndPoint senderEndPoint, NetPacket packet)
		{
			NetDataReader cacheReader = this._cacheReader;
			lock (cacheReader)
			{
				this._cacheReader.SetSource(packet.RawData, 1, packet.Size);
				this._netPacketProcessor.ReadAllPackets(this._cacheReader, senderEndPoint);
			}
		}

		// Token: 0x06000051 RID: 81 RVA: 0x00002B98 File Offset: 0x00000D98
		public void Init(INatPunchListener listener)
		{
			this._natPunchListener = listener;
		}

		// Token: 0x06000052 RID: 82 RVA: 0x00002BA4 File Offset: 0x00000DA4
		private void Send<T>(T packet, IPEndPoint target) where T : class, new()
		{
			SocketError errorCode = SocketError.Success;
			this._cacheWriter.Reset();
			this._cacheWriter.Put(16);
			this._netPacketProcessor.Write<T>(this._cacheWriter, packet);
			this._socket.SendTo(this._cacheWriter.Data, 0, this._cacheWriter.Length, target, ref errorCode);
		}

		// Token: 0x06000053 RID: 83 RVA: 0x00002C08 File Offset: 0x00000E08
		public void NatIntroduce(IPEndPoint hostInternal, IPEndPoint hostExternal, IPEndPoint clientInternal, IPEndPoint clientExternal, string additionalInfo)
		{
			NatPunchModule.NatIntroduceResponsePacket req = new NatPunchModule.NatIntroduceResponsePacket
			{
				Token = additionalInfo
			};
			req.Internal = hostInternal;
			req.External = hostExternal;
			this.Send<NatPunchModule.NatIntroduceResponsePacket>(req, clientExternal);
			req.Internal = clientInternal;
			req.External = clientExternal;
			this.Send<NatPunchModule.NatIntroduceResponsePacket>(req, hostExternal);
		}

		// Token: 0x06000054 RID: 84 RVA: 0x00002C5C File Offset: 0x00000E5C
		public void PollEvents()
		{
			bool flag = this._natPunchListener == null || (this._successEvents.Count == 0 && this._requestEvents.Count == 0);
			if (!flag)
			{
				Queue<NatPunchModule.SuccessEventData> successEvents = this._successEvents;
				lock (successEvents)
				{
					while (this._successEvents.Count > 0)
					{
						NatPunchModule.SuccessEventData evt = this._successEvents.Dequeue();
						this._natPunchListener.OnNatIntroductionSuccess(evt.TargetEndPoint, evt.Type, evt.Token);
					}
				}
				Queue<NatPunchModule.RequestEventData> requestEvents = this._requestEvents;
				lock (requestEvents)
				{
					while (this._requestEvents.Count > 0)
					{
						NatPunchModule.RequestEventData evt2 = this._requestEvents.Dequeue();
						this._natPunchListener.OnNatIntroductionRequest(evt2.LocalEndPoint, evt2.RemoteEndPoint, evt2.Token);
					}
				}
			}
		}

		// Token: 0x06000055 RID: 85 RVA: 0x00002D78 File Offset: 0x00000F78
		public void SendNatIntroduceRequest(string host, int port, string additionalInfo)
		{
			this.SendNatIntroduceRequest(NetUtils.MakeEndPoint(host, port), additionalInfo);
		}

		// Token: 0x06000056 RID: 86 RVA: 0x00002D8C File Offset: 0x00000F8C
		public void SendNatIntroduceRequest(IPEndPoint masterServerEndPoint, string additionalInfo)
		{
			string networkIp = NetUtils.GetLocalIp(LocalAddrType.IPv4);
			bool flag = string.IsNullOrEmpty(networkIp);
			if (flag)
			{
				networkIp = NetUtils.GetLocalIp(LocalAddrType.IPv6);
			}
			this.Send<NatPunchModule.NatIntroduceRequestPacket>(new NatPunchModule.NatIntroduceRequestPacket
			{
				Internal = NetUtils.MakeEndPoint(networkIp, this._socket.LocalPort),
				Token = additionalInfo
			}, masterServerEndPoint);
		}

		// Token: 0x06000057 RID: 87 RVA: 0x00002DE4 File Offset: 0x00000FE4
		private void OnNatIntroductionRequest(NatPunchModule.NatIntroduceRequestPacket req, IPEndPoint senderEndPoint)
		{
			Queue<NatPunchModule.RequestEventData> requestEvents = this._requestEvents;
			lock (requestEvents)
			{
				this._requestEvents.Enqueue(new NatPunchModule.RequestEventData
				{
					LocalEndPoint = req.Internal,
					RemoteEndPoint = senderEndPoint,
					Token = req.Token
				});
			}
		}

		// Token: 0x06000058 RID: 88 RVA: 0x00002E54 File Offset: 0x00001054
		private void OnNatIntroductionResponse(NatPunchModule.NatIntroduceResponsePacket req)
		{
			NetDebug.Write(NetLogLevel.Trace, "[NAT] introduction received", new object[0]);
			NatPunchModule.NatPunchPacket punchPacket = new NatPunchModule.NatPunchPacket
			{
				Token = req.Token
			};
			this.Send<NatPunchModule.NatPunchPacket>(punchPacket, req.Internal);
			NetLogLevel level = NetLogLevel.Trace;
			string str = "[NAT] internal punch sent to ";
			IPEndPoint @internal = req.Internal;
			NetDebug.Write(level, str + ((@internal != null) ? @internal.ToString() : null), new object[0]);
			SocketError errorCode = SocketError.Success;
			this._socket.Ttl = 2;
			this._socket.SendTo(new byte[]
			{
				17
			}, 0, 1, req.External, ref errorCode);
			this._socket.Ttl = 255;
			punchPacket.IsExternal = true;
			this.Send<NatPunchModule.NatPunchPacket>(punchPacket, req.External);
			NetLogLevel level2 = NetLogLevel.Trace;
			string str2 = "[NAT] external punch sent to ";
			IPEndPoint external = req.External;
			NetDebug.Write(level2, str2 + ((external != null) ? external.ToString() : null), new object[0]);
		}

		// Token: 0x06000059 RID: 89 RVA: 0x00002F40 File Offset: 0x00001140
		private void OnNatPunch(NatPunchModule.NatPunchPacket req, IPEndPoint senderEndPoint)
		{
			NetDebug.Write(NetLogLevel.Trace, "[NAT] punch received from {0} - additional info: {1}", new object[]
			{
				senderEndPoint,
				req.Token
			});
			Queue<NatPunchModule.SuccessEventData> successEvents = this._successEvents;
			lock (successEvents)
			{
				this._successEvents.Enqueue(new NatPunchModule.SuccessEventData
				{
					TargetEndPoint = senderEndPoint,
					Type = (req.IsExternal ? NatAddressType.External : NatAddressType.Internal),
					Token = req.Token
				});
			}
		}

		// Token: 0x04000030 RID: 48
		private readonly NetSocket _socket;

		// Token: 0x04000031 RID: 49
		private readonly Queue<NatPunchModule.RequestEventData> _requestEvents = new Queue<NatPunchModule.RequestEventData>();

		// Token: 0x04000032 RID: 50
		private readonly Queue<NatPunchModule.SuccessEventData> _successEvents = new Queue<NatPunchModule.SuccessEventData>();

		// Token: 0x04000033 RID: 51
		private readonly NetDataReader _cacheReader = new NetDataReader();

		// Token: 0x04000034 RID: 52
		private readonly NetDataWriter _cacheWriter = new NetDataWriter();

		// Token: 0x04000035 RID: 53
		private readonly NetPacketProcessor _netPacketProcessor = new NetPacketProcessor(256);

		// Token: 0x04000036 RID: 54
		private INatPunchListener _natPunchListener;

		// Token: 0x04000037 RID: 55
		public const int MaxTokenLength = 256;

		// Token: 0x02000047 RID: 71
		private struct RequestEventData
		{
			// Token: 0x04000152 RID: 338
			public IPEndPoint LocalEndPoint;

			// Token: 0x04000153 RID: 339
			public IPEndPoint RemoteEndPoint;

			// Token: 0x04000154 RID: 340
			public string Token;
		}

		// Token: 0x02000048 RID: 72
		private struct SuccessEventData
		{
			// Token: 0x04000155 RID: 341
			public IPEndPoint TargetEndPoint;

			// Token: 0x04000156 RID: 342
			public NatAddressType Type;

			// Token: 0x04000157 RID: 343
			public string Token;
		}

		// Token: 0x02000049 RID: 73
		private class NatIntroduceRequestPacket
		{
			// Token: 0x17000040 RID: 64
			// (get) Token: 0x0600025A RID: 602 RVA: 0x0000CC63 File Offset: 0x0000AE63
			// (set) Token: 0x0600025B RID: 603 RVA: 0x0000CC6B File Offset: 0x0000AE6B
			public IPEndPoint Internal { get; set; }

			// Token: 0x17000041 RID: 65
			// (get) Token: 0x0600025C RID: 604 RVA: 0x0000CC74 File Offset: 0x0000AE74
			// (set) Token: 0x0600025D RID: 605 RVA: 0x0000CC7C File Offset: 0x0000AE7C
			public string Token { get; set; }
		}

		// Token: 0x0200004A RID: 74
		private class NatIntroduceResponsePacket
		{
			// Token: 0x17000042 RID: 66
			// (get) Token: 0x0600025F RID: 607 RVA: 0x0000CC8E File Offset: 0x0000AE8E
			// (set) Token: 0x06000260 RID: 608 RVA: 0x0000CC96 File Offset: 0x0000AE96
			public IPEndPoint Internal { get; set; }

			// Token: 0x17000043 RID: 67
			// (get) Token: 0x06000261 RID: 609 RVA: 0x0000CC9F File Offset: 0x0000AE9F
			// (set) Token: 0x06000262 RID: 610 RVA: 0x0000CCA7 File Offset: 0x0000AEA7
			public IPEndPoint External { get; set; }

			// Token: 0x17000044 RID: 68
			// (get) Token: 0x06000263 RID: 611 RVA: 0x0000CCB0 File Offset: 0x0000AEB0
			// (set) Token: 0x06000264 RID: 612 RVA: 0x0000CCB8 File Offset: 0x0000AEB8
			public string Token { get; set; }
		}

		// Token: 0x0200004B RID: 75
		private class NatPunchPacket
		{
			// Token: 0x17000045 RID: 69
			// (get) Token: 0x06000266 RID: 614 RVA: 0x0000CCCA File Offset: 0x0000AECA
			// (set) Token: 0x06000267 RID: 615 RVA: 0x0000CCD2 File Offset: 0x0000AED2
			public string Token { get; set; }

			// Token: 0x17000046 RID: 70
			// (get) Token: 0x06000268 RID: 616 RVA: 0x0000CCDB File Offset: 0x0000AEDB
			// (set) Token: 0x06000269 RID: 617 RVA: 0x0000CCE3 File Offset: 0x0000AEE3
			public bool IsExternal { get; set; }
		}
	}
}
