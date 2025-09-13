using System;
using System.Net;
using System.Net.Sockets;

namespace LiteNetLib
{
	// Token: 0x02000019 RID: 25
	internal sealed class NetEvent
	{
		// Token: 0x06000069 RID: 105 RVA: 0x00003197 File Offset: 0x00001397
		public NetEvent(NetManager manager)
		{
			this.DataReader = new NetPacketReader(manager, this);
		}

		// Token: 0x0400005B RID: 91
		public NetEvent Next;

		// Token: 0x0400005C RID: 92
		public NetEvent.EType Type;

		// Token: 0x0400005D RID: 93
		public NetPeer Peer;

		// Token: 0x0400005E RID: 94
		public IPEndPoint RemoteEndPoint;

		// Token: 0x0400005F RID: 95
		public object UserData;

		// Token: 0x04000060 RID: 96
		public int Latency;

		// Token: 0x04000061 RID: 97
		public SocketError ErrorCode;

		// Token: 0x04000062 RID: 98
		public DisconnectReason DisconnectReason;

		// Token: 0x04000063 RID: 99
		public ConnectionRequest ConnectionRequest;

		// Token: 0x04000064 RID: 100
		public DeliveryMethod DeliveryMethod;

		// Token: 0x04000065 RID: 101
		public readonly NetPacketReader DataReader;

		// Token: 0x0200004C RID: 76
		public enum EType
		{
			// Token: 0x04000160 RID: 352
			Connect,
			// Token: 0x04000161 RID: 353
			Disconnect,
			// Token: 0x04000162 RID: 354
			Receive,
			// Token: 0x04000163 RID: 355
			ReceiveUnconnected,
			// Token: 0x04000164 RID: 356
			Error,
			// Token: 0x04000165 RID: 357
			ConnectionLatencyUpdated,
			// Token: 0x04000166 RID: 358
			Broadcast,
			// Token: 0x04000167 RID: 359
			ConnectionRequest,
			// Token: 0x04000168 RID: 360
			MessageDelivered
		}
	}
}
