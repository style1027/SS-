using System;

namespace Hjg.Pngcs.Chunks
{
	// Token: 0x02000054 RID: 84
	internal class PngChunkSkipped : PngChunk
	{
		// Token: 0x06000390 RID: 912 RVA: 0x000133F1 File Offset: 0x000115F1
		internal PngChunkSkipped(string id, ImageInfo imgInfo, int clen) : base(id, imgInfo)
		{
			base.Length = clen;
		}

		// Token: 0x06000391 RID: 913 RVA: 0x00013408 File Offset: 0x00011608
		public sealed override bool AllowsMultiple()
		{
			return true;
		}

		// Token: 0x06000392 RID: 914 RVA: 0x0001341B File Offset: 0x0001161B
		public sealed override ChunkRaw CreateRawChunk()
		{
			throw new PngjException("Non supported for a skipped chunk");
		}

		// Token: 0x06000393 RID: 915 RVA: 0x00013428 File Offset: 0x00011628
		public sealed override void ParseFromRaw(ChunkRaw c)
		{
			throw new PngjException("Non supported for a skipped chunk");
		}

		// Token: 0x06000394 RID: 916 RVA: 0x00013435 File Offset: 0x00011635
		public sealed override void CloneDataFromRead(PngChunk other)
		{
			throw new PngjException("Non supported for a skipped chunk");
		}

		// Token: 0x06000395 RID: 917 RVA: 0x00013444 File Offset: 0x00011644
		public override PngChunk.ChunkOrderingConstraint GetOrderingConstraint()
		{
			return PngChunk.ChunkOrderingConstraint.NONE;
		}
	}
}
