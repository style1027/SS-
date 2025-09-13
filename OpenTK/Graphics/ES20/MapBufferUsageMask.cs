using System;

namespace OpenTK.Graphics.ES20
{
	// Token: 0x02000980 RID: 2432
	[Flags]
	public enum MapBufferUsageMask
	{
		// Token: 0x04009FCB RID: 40907
		MapReadBit = 1,
		// Token: 0x04009FCC RID: 40908
		MapReadBitExt = 1,
		// Token: 0x04009FCD RID: 40909
		MapWriteBit = 2,
		// Token: 0x04009FCE RID: 40910
		MapWriteBitExt = 2,
		// Token: 0x04009FCF RID: 40911
		MapInvalidateRangeBit = 4,
		// Token: 0x04009FD0 RID: 40912
		MapInvalidateRangeBitExt = 4,
		// Token: 0x04009FD1 RID: 40913
		MapInvalidateBufferBit = 8,
		// Token: 0x04009FD2 RID: 40914
		MapInvalidateBufferBitExt = 8,
		// Token: 0x04009FD3 RID: 40915
		MapFlushExplicitBit = 16,
		// Token: 0x04009FD4 RID: 40916
		MapFlushExplicitBitExt = 16,
		// Token: 0x04009FD5 RID: 40917
		MapUnsynchronizedBit = 32,
		// Token: 0x04009FD6 RID: 40918
		MapUnsynchronizedBitExt = 32,
		// Token: 0x04009FD7 RID: 40919
		MapPersistentBit = 64,
		// Token: 0x04009FD8 RID: 40920
		MapCoherentBit = 128,
		// Token: 0x04009FD9 RID: 40921
		DynamicStorageBit = 256,
		// Token: 0x04009FDA RID: 40922
		ClientStorageBit = 512
	}
}
