using System;

namespace Hjg.Pngcs.Chunks
{
	// Token: 0x02000048 RID: 72
	internal class PngChunkHIST : PngChunkSingle
	{
		// Token: 0x0600031B RID: 795 RVA: 0x00011F0A File Offset: 0x0001010A
		public PngChunkHIST(ImageInfo info) : base(PngChunkHIST.ID, info)
		{
		}

		// Token: 0x0600031C RID: 796 RVA: 0x00011F28 File Offset: 0x00010128
		public override PngChunk.ChunkOrderingConstraint GetOrderingConstraint()
		{
			return PngChunk.ChunkOrderingConstraint.AFTER_PLTE_BEFORE_IDAT;
		}

		// Token: 0x0600031D RID: 797 RVA: 0x00011F3C File Offset: 0x0001013C
		public override ChunkRaw CreateRawChunk()
		{
			bool flag = !this.ImgInfo.Indexed;
			if (flag)
			{
				throw new PngjException("only indexed images accept a HIST chunk");
			}
			ChunkRaw chunkRaw = base.createEmptyChunk(this.hist.Length * 2, true);
			for (int i = 0; i < this.hist.Length; i++)
			{
				PngHelperInternal.WriteInt2tobytes(this.hist[i], chunkRaw.Data, i * 2);
			}
			return chunkRaw;
		}

		// Token: 0x0600031E RID: 798 RVA: 0x00011FB4 File Offset: 0x000101B4
		public override void ParseFromRaw(ChunkRaw c)
		{
			bool flag = !this.ImgInfo.Indexed;
			if (flag)
			{
				throw new PngjException("only indexed images accept a HIST chunk");
			}
			int num = c.Data.Length / 2;
			this.hist = new int[num];
			for (int i = 0; i < this.hist.Length; i++)
			{
				this.hist[i] = PngHelperInternal.ReadInt2fromBytes(c.Data, i * 2);
			}
		}

		// Token: 0x0600031F RID: 799 RVA: 0x00012028 File Offset: 0x00010228
		public override void CloneDataFromRead(PngChunk other)
		{
			PngChunkHIST pngChunkHIST = (PngChunkHIST)other;
			this.hist = new int[pngChunkHIST.hist.Length];
			Array.Copy(pngChunkHIST.hist, 0, this.hist, 0, pngChunkHIST.hist.Length);
		}

		// Token: 0x06000320 RID: 800 RVA: 0x0001206C File Offset: 0x0001026C
		public int[] GetHist()
		{
			return this.hist;
		}

		// Token: 0x06000321 RID: 801 RVA: 0x00012084 File Offset: 0x00010284
		public void SetHist(int[] hist)
		{
			this.hist = hist;
		}

		// Token: 0x040001B6 RID: 438
		public static readonly string ID = "hIST";

		// Token: 0x040001B7 RID: 439
		private int[] hist = new int[0];
	}
}
