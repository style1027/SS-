using System;
using System.Diagnostics;
using System.Net;
using System.Net.Sockets;
using LiteNetLib.Utils;

namespace LiteNetLib
{
	// Token: 0x0200000B RID: 11
	public class EventBasedNetListener : INetEventListener, IDeliveryEventListener, INtpEventListener
	{
		// Token: 0x14000001 RID: 1
		// (add) Token: 0x06000021 RID: 33 RVA: 0x00002380 File Offset: 0x00000580
		// (remove) Token: 0x06000022 RID: 34 RVA: 0x000023B8 File Offset: 0x000005B8
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		public event EventBasedNetListener.OnPeerConnected PeerConnectedEvent;

		// Token: 0x14000002 RID: 2
		// (add) Token: 0x06000023 RID: 35 RVA: 0x000023F0 File Offset: 0x000005F0
		// (remove) Token: 0x06000024 RID: 36 RVA: 0x00002428 File Offset: 0x00000628
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		public event EventBasedNetListener.OnPeerDisconnected PeerDisconnectedEvent;

		// Token: 0x14000003 RID: 3
		// (add) Token: 0x06000025 RID: 37 RVA: 0x00002460 File Offset: 0x00000660
		// (remove) Token: 0x06000026 RID: 38 RVA: 0x00002498 File Offset: 0x00000698
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		public event EventBasedNetListener.OnNetworkError NetworkErrorEvent;

		// Token: 0x14000004 RID: 4
		// (add) Token: 0x06000027 RID: 39 RVA: 0x000024D0 File Offset: 0x000006D0
		// (remove) Token: 0x06000028 RID: 40 RVA: 0x00002508 File Offset: 0x00000708
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		public event EventBasedNetListener.OnNetworkReceive NetworkReceiveEvent;

		// Token: 0x14000005 RID: 5
		// (add) Token: 0x06000029 RID: 41 RVA: 0x00002540 File Offset: 0x00000740
		// (remove) Token: 0x0600002A RID: 42 RVA: 0x00002578 File Offset: 0x00000778
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		public event EventBasedNetListener.OnNetworkReceiveUnconnected NetworkReceiveUnconnectedEvent;

		// Token: 0x14000006 RID: 6
		// (add) Token: 0x0600002B RID: 43 RVA: 0x000025B0 File Offset: 0x000007B0
		// (remove) Token: 0x0600002C RID: 44 RVA: 0x000025E8 File Offset: 0x000007E8
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		public event EventBasedNetListener.OnNetworkLatencyUpdate NetworkLatencyUpdateEvent;

		// Token: 0x14000007 RID: 7
		// (add) Token: 0x0600002D RID: 45 RVA: 0x00002620 File Offset: 0x00000820
		// (remove) Token: 0x0600002E RID: 46 RVA: 0x00002658 File Offset: 0x00000858
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		public event EventBasedNetListener.OnConnectionRequest ConnectionRequestEvent;

		// Token: 0x14000008 RID: 8
		// (add) Token: 0x0600002F RID: 47 RVA: 0x00002690 File Offset: 0x00000890
		// (remove) Token: 0x06000030 RID: 48 RVA: 0x000026C8 File Offset: 0x000008C8
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		public event EventBasedNetListener.OnDeliveryEvent DeliveryEvent;

		// Token: 0x14000009 RID: 9
		// (add) Token: 0x06000031 RID: 49 RVA: 0x00002700 File Offset: 0x00000900
		// (remove) Token: 0x06000032 RID: 50 RVA: 0x00002738 File Offset: 0x00000938
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		public event EventBasedNetListener.OnNtpResponseEvent NtpResponseEvent;

		// Token: 0x06000033 RID: 51 RVA: 0x0000276D File Offset: 0x0000096D
		public void ClearPeerConnectedEvent()
		{
			this.PeerConnectedEvent = null;
		}

		// Token: 0x06000034 RID: 52 RVA: 0x00002777 File Offset: 0x00000977
		public void ClearPeerDisconnectedEvent()
		{
			this.PeerDisconnectedEvent = null;
		}

		// Token: 0x06000035 RID: 53 RVA: 0x00002781 File Offset: 0x00000981
		public void ClearNetworkErrorEvent()
		{
			this.NetworkErrorEvent = null;
		}

		// Token: 0x06000036 RID: 54 RVA: 0x0000278B File Offset: 0x0000098B
		public void ClearNetworkReceiveEvent()
		{
			this.NetworkReceiveEvent = null;
		}

		// Token: 0x06000037 RID: 55 RVA: 0x00002795 File Offset: 0x00000995
		public void ClearNetworkReceiveUnconnectedEvent()
		{
			this.NetworkReceiveUnconnectedEvent = null;
		}

		// Token: 0x06000038 RID: 56 RVA: 0x0000279F File Offset: 0x0000099F
		public void ClearNetworkLatencyUpdateEvent()
		{
			this.NetworkLatencyUpdateEvent = null;
		}

		// Token: 0x06000039 RID: 57 RVA: 0x000027A9 File Offset: 0x000009A9
		public void ClearConnectionRequestEvent()
		{
			this.ConnectionRequestEvent = null;
		}

		// Token: 0x0600003A RID: 58 RVA: 0x000027B3 File Offset: 0x000009B3
		public void ClearDeliveryEvent()
		{
			this.DeliveryEvent = null;
		}

		// Token: 0x0600003B RID: 59 RVA: 0x000027BD File Offset: 0x000009BD
		public void ClearNtpResponseEvent()
		{
			this.NtpResponseEvent = null;
		}

		// Token: 0x0600003C RID: 60 RVA: 0x000027C8 File Offset: 0x000009C8
		void INetEventListener.OnPeerConnected(NetPeer peer)
		{
			bool flag = this.PeerConnectedEvent != null;
			if (flag)
			{
				this.PeerConnectedEvent(peer);
			}
		}

		// Token: 0x0600003D RID: 61 RVA: 0x000027F0 File Offset: 0x000009F0
		void INetEventListener.OnPeerDisconnected(NetPeer peer, DisconnectInfo disconnectInfo)
		{
			bool flag = this.PeerDisconnectedEvent != null;
			if (flag)
			{
				this.PeerDisconnectedEvent(peer, disconnectInfo);
			}
		}

		// Token: 0x0600003E RID: 62 RVA: 0x0000281C File Offset: 0x00000A1C
		void INetEventListener.OnNetworkError(IPEndPoint endPoint, SocketError socketErrorCode)
		{
			bool flag = this.NetworkErrorEvent != null;
			if (flag)
			{
				this.NetworkErrorEvent(endPoint, socketErrorCode);
			}
		}

		// Token: 0x0600003F RID: 63 RVA: 0x00002848 File Offset: 0x00000A48
		void INetEventListener.OnNetworkReceive(NetPeer peer, NetPacketReader reader, DeliveryMethod deliveryMethod)
		{
			bool flag = this.NetworkReceiveEvent != null;
			if (flag)
			{
				this.NetworkReceiveEvent(peer, reader, deliveryMethod);
			}
		}

		// Token: 0x06000040 RID: 64 RVA: 0x00002874 File Offset: 0x00000A74
		void INetEventListener.OnNetworkReceiveUnconnected(IPEndPoint remoteEndPoint, NetPacketReader reader, UnconnectedMessageType messageType)
		{
			bool flag = this.NetworkReceiveUnconnectedEvent != null;
			if (flag)
			{
				this.NetworkReceiveUnconnectedEvent(remoteEndPoint, reader, messageType);
			}
		}

		// Token: 0x06000041 RID: 65 RVA: 0x000028A0 File Offset: 0x00000AA0
		void INetEventListener.OnNetworkLatencyUpdate(NetPeer peer, int latency)
		{
			bool flag = this.NetworkLatencyUpdateEvent != null;
			if (flag)
			{
				this.NetworkLatencyUpdateEvent(peer, latency);
			}
		}

		// Token: 0x06000042 RID: 66 RVA: 0x000028CC File Offset: 0x00000ACC
		void INetEventListener.OnConnectionRequest(ConnectionRequest request)
		{
			bool flag = this.ConnectionRequestEvent != null;
			if (flag)
			{
				this.ConnectionRequestEvent(request);
			}
		}

		// Token: 0x06000043 RID: 67 RVA: 0x000028F4 File Offset: 0x00000AF4
		void IDeliveryEventListener.OnMessageDelivered(NetPeer peer, object userData)
		{
			bool flag = this.DeliveryEvent != null;
			if (flag)
			{
				this.DeliveryEvent(peer, userData);
			}
		}

		// Token: 0x06000044 RID: 68 RVA: 0x00002920 File Offset: 0x00000B20
		void INtpEventListener.OnNtpResponse(NtpPacket packet)
		{
			bool flag = this.NtpResponseEvent != null;
			if (flag)
			{
				this.NtpResponseEvent(packet);
			}
		}

		// Token: 0x0200003C RID: 60
		// (Invoke) Token: 0x0600022F RID: 559
		public delegate void OnPeerConnected(NetPeer peer);

		// Token: 0x0200003D RID: 61
		// (Invoke) Token: 0x06000233 RID: 563
		public delegate void OnPeerDisconnected(NetPeer peer, DisconnectInfo disconnectInfo);

		// Token: 0x0200003E RID: 62
		// (Invoke) Token: 0x06000237 RID: 567
		public delegate void OnNetworkError(IPEndPoint endPoint, SocketError socketError);

		// Token: 0x0200003F RID: 63
		// (Invoke) Token: 0x0600023B RID: 571
		public delegate void OnNetworkReceive(NetPeer peer, NetPacketReader reader, DeliveryMethod deliveryMethod);

		// Token: 0x02000040 RID: 64
		// (Invoke) Token: 0x0600023F RID: 575
		public delegate void OnNetworkReceiveUnconnected(IPEndPoint remoteEndPoint, NetPacketReader reader, UnconnectedMessageType messageType);

		// Token: 0x02000041 RID: 65
		// (Invoke) Token: 0x06000243 RID: 579
		public delegate void OnNetworkLatencyUpdate(NetPeer peer, int latency);

		// Token: 0x02000042 RID: 66
		// (Invoke) Token: 0x06000247 RID: 583
		public delegate void OnConnectionRequest(ConnectionRequest request);

		// Token: 0x02000043 RID: 67
		// (Invoke) Token: 0x0600024B RID: 587
		public delegate void OnDeliveryEvent(NetPeer peer, object userData);

		// Token: 0x02000044 RID: 68
		// (Invoke) Token: 0x0600024F RID: 591
		public delegate void OnNtpResponseEvent(NtpPacket packet);
	}
}
