using System;

namespace Hjg.Pngcs.Chunks
{
	// Token: 0x0200004B RID: 75
	internal class PngChunkIEND : PngChunkSingle
	{
		// Token: 0x06000332 RID: 818 RVA: 0x00012311 File Offset: 0x00010511
		public PngChunkIEND(ImageInfo info) : base("IEND", info)
		{
		}

		// Token: 0x06000333 RID: 819 RVA: 0x00012324 File Offset: 0x00010524
		public override PngChunk.ChunkOrderingConstraint GetOrderingConstraint()
		{
			return PngChunk.ChunkOrderingConstraint.NA;
		}

		// Token: 0x06000334 RID: 820 RVA: 0x00012338 File Offset: 0x00010538
		public override ChunkRaw CreateRawChunk()
		{
			return new ChunkRaw(0, ChunkHelper.b_IEND, false);
		}

		// Token: 0x06000335 RID: 821 RVA: 0x00012356 File Offset: 0x00010556
		public override void ParseFromRaw(ChunkRaw c)
		{
		}

		// Token: 0x06000336 RID: 822 RVA: 0x00012359 File Offset: 0x00010559
		public override void CloneDataFromRead(PngChunk other)
		{
		}

		// Token: 0x040001BC RID: 444
		public const string ID = "IEND";
	}
}
