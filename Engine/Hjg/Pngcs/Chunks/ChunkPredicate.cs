using System;

namespace Hjg.Pngcs.Chunks
{
	// Token: 0x0200003D RID: 61
	internal interface ChunkPredicate
	{
		// Token: 0x060002C1 RID: 705
		bool Matches(PngChunk chunk);
	}
}
