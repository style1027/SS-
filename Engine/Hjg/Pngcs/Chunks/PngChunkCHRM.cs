using System;

namespace Hjg.Pngcs.Chunks
{
	// Token: 0x02000046 RID: 70
	internal class PngChunkCHRM : PngChunkSingle
	{
		// Token: 0x0600030D RID: 781 RVA: 0x00011AF2 File Offset: 0x0000FCF2
		public PngChunkCHRM(ImageInfo info) : base("cHRM", info)
		{
		}

		// Token: 0x0600030E RID: 782 RVA: 0x00011B04 File Offset: 0x0000FD04
		public override PngChunk.ChunkOrderingConstraint GetOrderingConstraint()
		{
			return PngChunk.ChunkOrderingConstraint.AFTER_PLTE_BEFORE_IDAT;
		}

		// Token: 0x0600030F RID: 783 RVA: 0x00011B18 File Offset: 0x0000FD18
		public override ChunkRaw CreateRawChunk()
		{
			ChunkRaw chunkRaw = base.createEmptyChunk(32, true);
			PngHelperInternal.WriteInt4tobytes(PngHelperInternal.DoubleToInt100000(this.whitex), chunkRaw.Data, 0);
			PngHelperInternal.WriteInt4tobytes(PngHelperInternal.DoubleToInt100000(this.whitey), chunkRaw.Data, 4);
			PngHelperInternal.WriteInt4tobytes(PngHelperInternal.DoubleToInt100000(this.redx), chunkRaw.Data, 8);
			PngHelperInternal.WriteInt4tobytes(PngHelperInternal.DoubleToInt100000(this.redy), chunkRaw.Data, 12);
			PngHelperInternal.WriteInt4tobytes(PngHelperInternal.DoubleToInt100000(this.greenx), chunkRaw.Data, 16);
			PngHelperInternal.WriteInt4tobytes(PngHelperInternal.DoubleToInt100000(this.greeny), chunkRaw.Data, 20);
			PngHelperInternal.WriteInt4tobytes(PngHelperInternal.DoubleToInt100000(this.bluex), chunkRaw.Data, 24);
			PngHelperInternal.WriteInt4tobytes(PngHelperInternal.DoubleToInt100000(this.bluey), chunkRaw.Data, 28);
			return chunkRaw;
		}

		// Token: 0x06000310 RID: 784 RVA: 0x00011BFC File Offset: 0x0000FDFC
		public override void ParseFromRaw(ChunkRaw c)
		{
			bool flag = c.Length != 32;
			if (flag)
			{
				throw new PngjException("bad chunk " + ((c != null) ? c.ToString() : null));
			}
			this.whitex = PngHelperInternal.IntToDouble100000(PngHelperInternal.ReadInt4fromBytes(c.Data, 0));
			this.whitey = PngHelperInternal.IntToDouble100000(PngHelperInternal.ReadInt4fromBytes(c.Data, 4));
			this.redx = PngHelperInternal.IntToDouble100000(PngHelperInternal.ReadInt4fromBytes(c.Data, 8));
			this.redy = PngHelperInternal.IntToDouble100000(PngHelperInternal.ReadInt4fromBytes(c.Data, 12));
			this.greenx = PngHelperInternal.IntToDouble100000(PngHelperInternal.ReadInt4fromBytes(c.Data, 16));
			this.greeny = PngHelperInternal.IntToDouble100000(PngHelperInternal.ReadInt4fromBytes(c.Data, 20));
			this.bluex = PngHelperInternal.IntToDouble100000(PngHelperInternal.ReadInt4fromBytes(c.Data, 24));
			this.bluey = PngHelperInternal.IntToDouble100000(PngHelperInternal.ReadInt4fromBytes(c.Data, 28));
		}

		// Token: 0x06000311 RID: 785 RVA: 0x00011CF8 File Offset: 0x0000FEF8
		public override void CloneDataFromRead(PngChunk other)
		{
			PngChunkCHRM pngChunkCHRM = (PngChunkCHRM)other;
			this.whitex = pngChunkCHRM.whitex;
			this.whitey = pngChunkCHRM.whitex;
			this.redx = pngChunkCHRM.redx;
			this.redy = pngChunkCHRM.redy;
			this.greenx = pngChunkCHRM.greenx;
			this.greeny = pngChunkCHRM.greeny;
			this.bluex = pngChunkCHRM.bluex;
			this.bluey = pngChunkCHRM.bluey;
		}

		// Token: 0x06000312 RID: 786 RVA: 0x00011D6D File Offset: 0x0000FF6D
		public void SetChromaticities(double whitex, double whitey, double redx, double redy, double greenx, double greeny, double bluex, double bluey)
		{
			this.whitex = whitex;
			this.redx = redx;
			this.greenx = greenx;
			this.bluex = bluex;
			this.whitey = whitey;
			this.redy = redy;
			this.greeny = greeny;
			this.bluey = bluey;
		}

		// Token: 0x06000313 RID: 787 RVA: 0x00011DB0 File Offset: 0x0000FFB0
		public double[] GetChromaticities()
		{
			return new double[]
			{
				this.whitex,
				this.whitey,
				this.redx,
				this.redy,
				this.greenx,
				this.greeny,
				this.bluex,
				this.bluey
			};
		}

		// Token: 0x040001AB RID: 427
		public const string ID = "cHRM";

		// Token: 0x040001AC RID: 428
		private double whitex;

		// Token: 0x040001AD RID: 429
		private double whitey;

		// Token: 0x040001AE RID: 430
		private double redx;

		// Token: 0x040001AF RID: 431
		private double redy;

		// Token: 0x040001B0 RID: 432
		private double greenx;

		// Token: 0x040001B1 RID: 433
		private double greeny;

		// Token: 0x040001B2 RID: 434
		private double bluex;

		// Token: 0x040001B3 RID: 435
		private double bluey;
	}
}
