using System;

namespace Hjg.Pngcs.Chunks
{
	// Token: 0x0200003F RID: 63
	internal class ChunkPredicateId : ChunkPredicate
	{
		// Token: 0x060002C4 RID: 708 RVA: 0x0001085E File Offset: 0x0000EA5E
		public ChunkPredicateId(string id)
		{
			this.id = id;
		}

		// Token: 0x060002C5 RID: 709 RVA: 0x00010870 File Offset: 0x0000EA70
		public bool Matches(PngChunk c)
		{
			return c.Id.Equals(this.id);
		}

		// Token: 0x04000189 RID: 393
		private readonly string id;
	}
}
