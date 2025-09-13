using System;

namespace LiteNetLib
{
	// Token: 0x02000020 RID: 32
	[Flags]
	public enum ConnectionState : byte
	{
		// Token: 0x040000BF RID: 191
		Outgoing = 2,
		// Token: 0x040000C0 RID: 192
		Connected = 4,
		// Token: 0x040000C1 RID: 193
		ShutdownRequested = 8,
		// Token: 0x040000C2 RID: 194
		Disconnected = 16,
		// Token: 0x040000C3 RID: 195
		Any = 14
	}
}
