using System;

namespace OpenTK.Graphics.OpenGL4
{
	// Token: 0x0200060A RID: 1546
	public enum ArbBufferStorage
	{
		// Token: 0x04005F8E RID: 24462
		ClientMappedBufferBarrierBit = 16384,
		// Token: 0x04005F8F RID: 24463
		MapReadBit = 1,
		// Token: 0x04005F90 RID: 24464
		MapWriteBit,
		// Token: 0x04005F91 RID: 24465
		MapPersistentBit = 64,
		// Token: 0x04005F92 RID: 24466
		MapCoherentBit = 128,
		// Token: 0x04005F93 RID: 24467
		DynamicStorageBit = 256,
		// Token: 0x04005F94 RID: 24468
		ClientStorageBit = 512,
		// Token: 0x04005F95 RID: 24469
		BufferImmutableStorage = 33311,
		// Token: 0x04005F96 RID: 24470
		BufferStorageFlags
	}
}
