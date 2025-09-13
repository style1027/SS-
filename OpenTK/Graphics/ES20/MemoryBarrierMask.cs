using System;

namespace OpenTK.Graphics.ES20
{
	// Token: 0x02000986 RID: 2438
	[Flags]
	public enum MemoryBarrierMask
	{
		// Token: 0x0400A006 RID: 40966
		VertexAttribArrayBarrierBit = 1,
		// Token: 0x0400A007 RID: 40967
		VertexAttribArrayBarrierBitExt = 1,
		// Token: 0x0400A008 RID: 40968
		ElementArrayBarrierBit = 2,
		// Token: 0x0400A009 RID: 40969
		ElementArrayBarrierBitExt = 2,
		// Token: 0x0400A00A RID: 40970
		UniformBarrierBit = 4,
		// Token: 0x0400A00B RID: 40971
		UniformBarrierBitExt = 4,
		// Token: 0x0400A00C RID: 40972
		TextureFetchBarrierBit = 8,
		// Token: 0x0400A00D RID: 40973
		TextureFetchBarrierBitExt = 8,
		// Token: 0x0400A00E RID: 40974
		ShaderGlobalAccessBarrierBitNv = 16,
		// Token: 0x0400A00F RID: 40975
		ShaderImageAccessBarrierBit = 32,
		// Token: 0x0400A010 RID: 40976
		ShaderImageAccessBarrierBitExt = 32,
		// Token: 0x0400A011 RID: 40977
		CommandBarrierBit = 64,
		// Token: 0x0400A012 RID: 40978
		CommandBarrierBitExt = 64,
		// Token: 0x0400A013 RID: 40979
		PixelBufferBarrierBit = 128,
		// Token: 0x0400A014 RID: 40980
		PixelBufferBarrierBitExt = 128,
		// Token: 0x0400A015 RID: 40981
		TextureUpdateBarrierBit = 256,
		// Token: 0x0400A016 RID: 40982
		TextureUpdateBarrierBitExt = 256,
		// Token: 0x0400A017 RID: 40983
		BufferUpdateBarrierBit = 512,
		// Token: 0x0400A018 RID: 40984
		BufferUpdateBarrierBitExt = 512,
		// Token: 0x0400A019 RID: 40985
		FramebufferBarrierBit = 1024,
		// Token: 0x0400A01A RID: 40986
		FramebufferBarrierBitExt = 1024,
		// Token: 0x0400A01B RID: 40987
		TransformFeedbackBarrierBit = 2048,
		// Token: 0x0400A01C RID: 40988
		TransformFeedbackBarrierBitExt = 2048,
		// Token: 0x0400A01D RID: 40989
		AtomicCounterBarrierBit = 4096,
		// Token: 0x0400A01E RID: 40990
		AtomicCounterBarrierBitExt = 4096,
		// Token: 0x0400A01F RID: 40991
		ShaderStorageBarrierBit = 8192,
		// Token: 0x0400A020 RID: 40992
		ClientMappedBufferBarrierBit = 16384,
		// Token: 0x0400A021 RID: 40993
		QueryBufferBarrierBit = 32768,
		// Token: 0x0400A022 RID: 40994
		AllBarrierBits = -1,
		// Token: 0x0400A023 RID: 40995
		AllBarrierBitsExt = -1
	}
}
