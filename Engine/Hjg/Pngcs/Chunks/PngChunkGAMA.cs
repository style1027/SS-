using System;

namespace Hjg.Pngcs.Chunks
{
	// Token: 0x02000047 RID: 71
	internal class PngChunkGAMA : PngChunkSingle
	{
		// Token: 0x06000314 RID: 788 RVA: 0x00011E10 File Offset: 0x00010010
		public PngChunkGAMA(ImageInfo info) : base("gAMA", info)
		{
		}

		// Token: 0x06000315 RID: 789 RVA: 0x00011E20 File Offset: 0x00010020
		public override PngChunk.ChunkOrderingConstraint GetOrderingConstraint()
		{
			return PngChunk.ChunkOrderingConstraint.BEFORE_PLTE_AND_IDAT;
		}

		// Token: 0x06000316 RID: 790 RVA: 0x00011E34 File Offset: 0x00010034
		public override ChunkRaw CreateRawChunk()
		{
			ChunkRaw chunkRaw = base.createEmptyChunk(4, true);
			PngHelperInternal.WriteInt4tobytes((int)(this.gamma * 100000.0 + 0.5), chunkRaw.Data, 0);
			return chunkRaw;
		}

		// Token: 0x06000317 RID: 791 RVA: 0x00011E78 File Offset: 0x00010078
		public override void ParseFromRaw(ChunkRaw chunk)
		{
			bool flag = chunk.Length != 4;
			if (flag)
			{
				throw new PngjException("bad chunk " + ((chunk != null) ? chunk.ToString() : null));
			}
			int num = PngHelperInternal.ReadInt4fromBytes(chunk.Data, 0);
			this.gamma = (double)num / 100000.0;
		}

		// Token: 0x06000318 RID: 792 RVA: 0x00011ED2 File Offset: 0x000100D2
		public override void CloneDataFromRead(PngChunk other)
		{
			this.gamma = ((PngChunkGAMA)other).gamma;
		}

		// Token: 0x06000319 RID: 793 RVA: 0x00011EE8 File Offset: 0x000100E8
		public double GetGamma()
		{
			return this.gamma;
		}

		// Token: 0x0600031A RID: 794 RVA: 0x00011F00 File Offset: 0x00010100
		public void SetGamma(double gamma)
		{
			this.gamma = gamma;
		}

		// Token: 0x040001B4 RID: 436
		public const string ID = "gAMA";

		// Token: 0x040001B5 RID: 437
		private double gamma;
	}
}
