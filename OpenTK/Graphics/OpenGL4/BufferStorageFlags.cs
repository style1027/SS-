using System;

namespace OpenTK.Graphics.OpenGL4
{
	// Token: 0x02000684 RID: 1668
	public enum BufferStorageFlags
	{
		// Token: 0x04006413 RID: 25619
		MapReadBit = 1,
		// Token: 0x04006414 RID: 25620
		MapWriteBit,
		// Token: 0x04006415 RID: 25621
		MapPersistentBit = 64,
		// Token: 0x04006416 RID: 25622
		MapCoherentBit = 128,
		// Token: 0x04006417 RID: 25623
		DynamicStorageBit = 256,
		// Token: 0x04006418 RID: 25624
		ClientStorageBit = 512
	}
}
