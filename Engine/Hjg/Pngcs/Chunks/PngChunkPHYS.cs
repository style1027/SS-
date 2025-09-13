using System;

namespace Hjg.Pngcs.Chunks
{
	// Token: 0x02000050 RID: 80
	internal class PngChunkPHYS : PngChunkSingle
	{
		// Token: 0x17000096 RID: 150
		// (get) Token: 0x06000361 RID: 865 RVA: 0x00012AF6 File Offset: 0x00010CF6
		// (set) Token: 0x06000362 RID: 866 RVA: 0x00012AFE File Offset: 0x00010CFE
		public long PixelsxUnitX { get; set; }

		// Token: 0x17000097 RID: 151
		// (get) Token: 0x06000363 RID: 867 RVA: 0x00012B07 File Offset: 0x00010D07
		// (set) Token: 0x06000364 RID: 868 RVA: 0x00012B0F File Offset: 0x00010D0F
		public long PixelsxUnitY { get; set; }

		// Token: 0x17000098 RID: 152
		// (get) Token: 0x06000365 RID: 869 RVA: 0x00012B18 File Offset: 0x00010D18
		// (set) Token: 0x06000366 RID: 870 RVA: 0x00012B20 File Offset: 0x00010D20
		public int Units { get; set; }

		// Token: 0x06000367 RID: 871 RVA: 0x00012B29 File Offset: 0x00010D29
		public PngChunkPHYS(ImageInfo info) : base("pHYs", info)
		{
		}

		// Token: 0x06000368 RID: 872 RVA: 0x00012B3C File Offset: 0x00010D3C
		public override PngChunk.ChunkOrderingConstraint GetOrderingConstraint()
		{
			return PngChunk.ChunkOrderingConstraint.BEFORE_IDAT;
		}

		// Token: 0x06000369 RID: 873 RVA: 0x00012B50 File Offset: 0x00010D50
		public override ChunkRaw CreateRawChunk()
		{
			ChunkRaw chunkRaw = base.createEmptyChunk(9, true);
			PngHelperInternal.WriteInt4tobytes((int)this.PixelsxUnitX, chunkRaw.Data, 0);
			PngHelperInternal.WriteInt4tobytes((int)this.PixelsxUnitY, chunkRaw.Data, 4);
			chunkRaw.Data[8] = (byte)this.Units;
			return chunkRaw;
		}

		// Token: 0x0600036A RID: 874 RVA: 0x00012BA4 File Offset: 0x00010DA4
		public override void CloneDataFromRead(PngChunk other)
		{
			PngChunkPHYS pngChunkPHYS = (PngChunkPHYS)other;
			this.PixelsxUnitX = pngChunkPHYS.PixelsxUnitX;
			this.PixelsxUnitY = pngChunkPHYS.PixelsxUnitY;
			this.Units = pngChunkPHYS.Units;
		}

		// Token: 0x0600036B RID: 875 RVA: 0x00012BE0 File Offset: 0x00010DE0
		public override void ParseFromRaw(ChunkRaw chunk)
		{
			bool flag = chunk.Length != 9;
			if (flag)
			{
				throw new PngjException("bad chunk length " + ((chunk != null) ? chunk.ToString() : null));
			}
			this.PixelsxUnitX = (long)PngHelperInternal.ReadInt4fromBytes(chunk.Data, 0);
			bool flag2 = this.PixelsxUnitX < 0L;
			if (flag2)
			{
				this.PixelsxUnitX += 4294967296L;
			}
			this.PixelsxUnitY = (long)PngHelperInternal.ReadInt4fromBytes(chunk.Data, 4);
			bool flag3 = this.PixelsxUnitY < 0L;
			if (flag3)
			{
				this.PixelsxUnitY += 4294967296L;
			}
			this.Units = PngHelperInternal.ReadInt1fromByte(chunk.Data, 8);
		}

		// Token: 0x0600036C RID: 876 RVA: 0x00012CA8 File Offset: 0x00010EA8
		public double GetAsDpi()
		{
			bool flag = this.Units != 1 || this.PixelsxUnitX != this.PixelsxUnitY;
			double result;
			if (flag)
			{
				result = -1.0;
			}
			else
			{
				result = (double)this.PixelsxUnitX * 0.0254;
			}
			return result;
		}

		// Token: 0x0600036D RID: 877 RVA: 0x00012CFC File Offset: 0x00010EFC
		public double[] GetAsDpi2()
		{
			bool flag = this.Units == 1;
			double[] result;
			if (flag)
			{
				result = new double[]
				{
					(double)this.PixelsxUnitX * 0.0254,
					(double)this.PixelsxUnitY * 0.0254
				};
			}
			else
			{
				result = new double[]
				{
					-1.0,
					-1.0
				};
			}
			return result;
		}

		// Token: 0x0600036E RID: 878 RVA: 0x00012D6B File Offset: 0x00010F6B
		public void SetAsDpi(double dpi)
		{
			this.Units = 1;
			this.PixelsxUnitX = (long)(dpi / 0.0254 + 0.5);
			this.PixelsxUnitY = this.PixelsxUnitX;
		}

		// Token: 0x0600036F RID: 879 RVA: 0x00012DA0 File Offset: 0x00010FA0
		public void SetAsDpi2(double dpix, double dpiy)
		{
			this.Units = 1;
			this.PixelsxUnitX = (long)(dpix / 0.0254 + 0.5);
			this.PixelsxUnitY = (long)(dpiy / 0.0254 + 0.5);
		}

		// Token: 0x040001CD RID: 461
		public const string ID = "pHYs";
	}
}
