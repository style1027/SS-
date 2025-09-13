using System;

namespace LiteNetLib
{
	// Token: 0x0200001B RID: 27
	internal enum PacketProperty : byte
	{
		// Token: 0x0400009A RID: 154
		Unreliable,
		// Token: 0x0400009B RID: 155
		Channeled,
		// Token: 0x0400009C RID: 156
		Ack,
		// Token: 0x0400009D RID: 157
		Ping,
		// Token: 0x0400009E RID: 158
		Pong,
		// Token: 0x0400009F RID: 159
		ConnectRequest,
		// Token: 0x040000A0 RID: 160
		ConnectAccept,
		// Token: 0x040000A1 RID: 161
		Disconnect,
		// Token: 0x040000A2 RID: 162
		UnconnectedMessage,
		// Token: 0x040000A3 RID: 163
		MtuCheck,
		// Token: 0x040000A4 RID: 164
		MtuOk,
		// Token: 0x040000A5 RID: 165
		Broadcast,
		// Token: 0x040000A6 RID: 166
		Merged,
		// Token: 0x040000A7 RID: 167
		ShutdownOk,
		// Token: 0x040000A8 RID: 168
		PeerNotFound,
		// Token: 0x040000A9 RID: 169
		InvalidProtocol,
		// Token: 0x040000AA RID: 170
		NatMessage,
		// Token: 0x040000AB RID: 171
		Empty
	}
}
