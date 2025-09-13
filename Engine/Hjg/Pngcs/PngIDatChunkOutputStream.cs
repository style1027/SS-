using System;
using System.IO;
using Hjg.Pngcs.Chunks;

namespace Hjg.Pngcs
{
	// Token: 0x02000027 RID: 39
	internal class PngIDatChunkOutputStream : ProgressiveOutputStream
	{
		// Token: 0x060001E5 RID: 485 RVA: 0x0000CB72 File Offset: 0x0000AD72
		public PngIDatChunkOutputStream(Stream outputStream_0) : this(outputStream_0, 32768)
		{
		}

		// Token: 0x060001E6 RID: 486 RVA: 0x0000CB82 File Offset: 0x0000AD82
		public PngIDatChunkOutputStream(Stream outputStream_0, int size) : base((size > 8) ? size : 32768)
		{
			this.outputStream = outputStream_0;
		}

		// Token: 0x060001E7 RID: 487 RVA: 0x0000CBA0 File Offset: 0x0000ADA0
		protected override void FlushBuffer(byte[] b, int len)
		{
			new ChunkRaw(len, ChunkHelper.b_IDAT, false)
			{
				Data = b
			}.WriteChunk(this.outputStream);
		}

		// Token: 0x060001E8 RID: 488 RVA: 0x0000CBCF File Offset: 0x0000ADCF
		public override void Close()
		{
			this.Flush();
		}

		// Token: 0x04000108 RID: 264
		private const int SIZE_DEFAULT = 32768;

		// Token: 0x04000109 RID: 265
		private readonly Stream outputStream;
	}
}
