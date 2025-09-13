using System;

namespace Hjg.Pngcs.Chunks
{
	// Token: 0x02000040 RID: 64
	internal class ChunkPredicateId2 : ChunkPredicate
	{
		// Token: 0x060002C6 RID: 710 RVA: 0x00010893 File Offset: 0x0000EA93
		public ChunkPredicateId2(string id, string inner)
		{
			this.id = id;
			this.innerid = inner;
		}

		// Token: 0x060002C7 RID: 711 RVA: 0x000108AC File Offset: 0x0000EAAC
		public bool Matches(PngChunk c)
		{
			bool flag = !c.Id.Equals(this.id);
			bool result;
			if (flag)
			{
				result = false;
			}
			else
			{
				bool flag2 = c is PngChunkTextVar && !((PngChunkTextVar)c).GetKey().Equals(this.innerid);
				if (flag2)
				{
					result = false;
				}
				else
				{
					bool flag3 = c is PngChunkSPLT && !((PngChunkSPLT)c).PalName.Equals(this.innerid);
					result = !flag3;
				}
			}
			return result;
		}

		// Token: 0x0400018A RID: 394
		private readonly string id;

		// Token: 0x0400018B RID: 395
		private readonly string innerid;
	}
}
