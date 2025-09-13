using System;
using System.Net.Sockets;

namespace LiteNetLib
{
	// Token: 0x02000007 RID: 7
	public struct DisconnectInfo
	{
		// Token: 0x0400001F RID: 31
		public DisconnectReason Reason;

		// Token: 0x04000020 RID: 32
		public SocketError SocketErrorCode;

		// Token: 0x04000021 RID: 33
		public NetPacketReader AdditionalData;
	}
}
