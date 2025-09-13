using System;
using System.Net;
using System.Net.Sockets;

namespace LiteNetLib
{
	// Token: 0x02000008 RID: 8
	public interface INetEventListener
	{
		// Token: 0x06000018 RID: 24
		void OnPeerConnected(NetPeer peer);

		// Token: 0x06000019 RID: 25
		void OnPeerDisconnected(NetPeer peer, DisconnectInfo disconnectInfo);

		// Token: 0x0600001A RID: 26
		void OnNetworkError(IPEndPoint endPoint, SocketError socketError);

		// Token: 0x0600001B RID: 27
		void OnNetworkReceive(NetPeer peer, NetPacketReader reader, DeliveryMethod deliveryMethod);

		// Token: 0x0600001C RID: 28
		void OnNetworkReceiveUnconnected(IPEndPoint remoteEndPoint, NetPacketReader reader, UnconnectedMessageType messageType);

		// Token: 0x0600001D RID: 29
		void OnNetworkLatencyUpdate(NetPeer peer, int latency);

		// Token: 0x0600001E RID: 30
		void OnConnectionRequest(ConnectionRequest request);
	}
}
