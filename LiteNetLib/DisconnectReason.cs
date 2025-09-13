using System;

namespace LiteNetLib
{
	// Token: 0x02000006 RID: 6
	public enum DisconnectReason
	{
		// Token: 0x04000014 RID: 20
		ConnectionFailed,
		// Token: 0x04000015 RID: 21
		Timeout,
		// Token: 0x04000016 RID: 22
		HostUnreachable,
		// Token: 0x04000017 RID: 23
		NetworkUnreachable,
		// Token: 0x04000018 RID: 24
		RemoteConnectionClose,
		// Token: 0x04000019 RID: 25
		DisconnectPeerCalled,
		// Token: 0x0400001A RID: 26
		ConnectionRejected,
		// Token: 0x0400001B RID: 27
		InvalidProtocol,
		// Token: 0x0400001C RID: 28
		UnknownHost,
		// Token: 0x0400001D RID: 29
		Reconnect,
		// Token: 0x0400001E RID: 30
		PeerToPeerConnection
	}
}
