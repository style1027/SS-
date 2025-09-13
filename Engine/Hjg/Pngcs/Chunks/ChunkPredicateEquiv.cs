using System;

namespace Hjg.Pngcs.Chunks
{
	// Token: 0x0200003E RID: 62
	internal class ChunkPredicateEquiv : ChunkPredicate
	{
		// Token: 0x060002C2 RID: 706 RVA: 0x0001082E File Offset: 0x0000EA2E
		public ChunkPredicateEquiv(PngChunk chunk)
		{
			this.chunk = chunk;
		}

		// Token: 0x060002C3 RID: 707 RVA: 0x00010840 File Offset: 0x0000EA40
		public bool Matches(PngChunk c)
		{
			return ChunkHelper.Equivalent(c, this.chunk);
		}

		// Token: 0x04000188 RID: 392
		private readonly PngChunk chunk;
	}
}
