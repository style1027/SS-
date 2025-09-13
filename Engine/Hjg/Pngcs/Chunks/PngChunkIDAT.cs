using System;

namespace Hjg.Pngcs.Chunks
{
	// Token: 0x0200004A RID: 74
	internal class PngChunkIDAT : PngChunkMultiple
	{
		// Token: 0x0600032D RID: 813 RVA: 0x000122C1 File Offset: 0x000104C1
		public PngChunkIDAT(ImageInfo i, int len, long offset) : base("IDAT", i)
		{
			base.Length = len;
			base.Offset = offset;
		}

		// Token: 0x0600032E RID: 814 RVA: 0x000122E4 File Offset: 0x000104E4
		public override PngChunk.ChunkOrderingConstraint GetOrderingConstraint()
		{
			return PngChunk.ChunkOrderingConstraint.NA;
		}

		// Token: 0x0600032F RID: 815 RVA: 0x000122F8 File Offset: 0x000104F8
		public override ChunkRaw CreateRawChunk()
		{
			return null;
		}

		// Token: 0x06000330 RID: 816 RVA: 0x0001230B File Offset: 0x0001050B
		public override void ParseFromRaw(ChunkRaw c)
		{
		}

		// Token: 0x06000331 RID: 817 RVA: 0x0001230E File Offset: 0x0001050E
		public override void CloneDataFromRead(PngChunk other)
		{
		}

		// Token: 0x040001BB RID: 443
		public const string ID = "IDAT";
	}
}
