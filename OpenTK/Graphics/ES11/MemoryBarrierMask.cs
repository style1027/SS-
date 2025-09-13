using System;

namespace OpenTK.Graphics.ES11
{
	// Token: 0x02000A7B RID: 2683
	[Flags]
	public enum MemoryBarrierMask
	{
		// Token: 0x0400AF7B RID: 44923
		VertexAttribArrayBarrierBit = 1,
		// Token: 0x0400AF7C RID: 44924
		VertexAttribArrayBarrierBitExt = 1,
		// Token: 0x0400AF7D RID: 44925
		ElementArrayBarrierBit = 2,
		// Token: 0x0400AF7E RID: 44926
		ElementArrayBarrierBitExt = 2,
		// Token: 0x0400AF7F RID: 44927
		UniformBarrierBit = 4,
		// Token: 0x0400AF80 RID: 44928
		UniformBarrierBitExt = 4,
		// Token: 0x0400AF81 RID: 44929
		TextureFetchBarrierBit = 8,
		// Token: 0x0400AF82 RID: 44930
		TextureFetchBarrierBitExt = 8,
		// Token: 0x0400AF83 RID: 44931
		ShaderGlobalAccessBarrierBitNv = 16,
		// Token: 0x0400AF84 RID: 44932
		ShaderImageAccessBarrierBit = 32,
		// Token: 0x0400AF85 RID: 44933
		ShaderImageAccessBarrierBitExt = 32,
		// Token: 0x0400AF86 RID: 44934
		CommandBarrierBit = 64,
		// Token: 0x0400AF87 RID: 44935
		CommandBarrierBitExt = 64,
		// Token: 0x0400AF88 RID: 44936
		PixelBufferBarrierBit = 128,
		// Token: 0x0400AF89 RID: 44937
		PixelBufferBarrierBitExt = 128,
		// Token: 0x0400AF8A RID: 44938
		TextureUpdateBarrierBit = 256,
		// Token: 0x0400AF8B RID: 44939
		TextureUpdateBarrierBitExt = 256,
		// Token: 0x0400AF8C RID: 44940
		BufferUpdateBarrierBit = 512,
		// Token: 0x0400AF8D RID: 44941
		BufferUpdateBarrierBitExt = 512,
		// Token: 0x0400AF8E RID: 44942
		FramebufferBarrierBit = 1024,
		// Token: 0x0400AF8F RID: 44943
		FramebufferBarrierBitExt = 1024,
		// Token: 0x0400AF90 RID: 44944
		TransformFeedbackBarrierBit = 2048,
		// Token: 0x0400AF91 RID: 44945
		TransformFeedbackBarrierBitExt = 2048,
		// Token: 0x0400AF92 RID: 44946
		AtomicCounterBarrierBit = 4096,
		// Token: 0x0400AF93 RID: 44947
		AtomicCounterBarrierBitExt = 4096,
		// Token: 0x0400AF94 RID: 44948
		ShaderStorageBarrierBit = 8192,
		// Token: 0x0400AF95 RID: 44949
		ClientMappedBufferBarrierBit = 16384,
		// Token: 0x0400AF96 RID: 44950
		QueryBufferBarrierBit = 32768,
		// Token: 0x0400AF97 RID: 44951
		AllBarrierBits = -1,
		// Token: 0x0400AF98 RID: 44952
		AllBarrierBitsExt = -1
	}
}
