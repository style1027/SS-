using System;

namespace LiteNetLib
{
	// Token: 0x02000010 RID: 16
	public enum DeliveryMethod : byte
	{
		// Token: 0x04000039 RID: 57
		Unreliable = 4,
		// Token: 0x0400003A RID: 58
		ReliableUnordered = 0,
		// Token: 0x0400003B RID: 59
		Sequenced,
		// Token: 0x0400003C RID: 60
		ReliableOrdered,
		// Token: 0x0400003D RID: 61
		ReliableSequenced
	}
}
