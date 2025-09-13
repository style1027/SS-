using System;
using System.IO;

namespace Hjg.Pngcs.Chunks
{
	// Token: 0x0200004C RID: 76
	internal class PngChunkIHDR : PngChunkSingle
	{
		// Token: 0x1700008F RID: 143
		// (get) Token: 0x06000337 RID: 823 RVA: 0x0001235C File Offset: 0x0001055C
		// (set) Token: 0x06000338 RID: 824 RVA: 0x00012364 File Offset: 0x00010564
		public int Cols { get; set; }

		// Token: 0x17000090 RID: 144
		// (get) Token: 0x06000339 RID: 825 RVA: 0x0001236D File Offset: 0x0001056D
		// (set) Token: 0x0600033A RID: 826 RVA: 0x00012375 File Offset: 0x00010575
		public int Rows { get; set; }

		// Token: 0x17000091 RID: 145
		// (get) Token: 0x0600033B RID: 827 RVA: 0x0001237E File Offset: 0x0001057E
		// (set) Token: 0x0600033C RID: 828 RVA: 0x00012386 File Offset: 0x00010586
		public int Bitspc { get; set; }

		// Token: 0x17000092 RID: 146
		// (get) Token: 0x0600033D RID: 829 RVA: 0x0001238F File Offset: 0x0001058F
		// (set) Token: 0x0600033E RID: 830 RVA: 0x00012397 File Offset: 0x00010597
		public int Colormodel { get; set; }

		// Token: 0x17000093 RID: 147
		// (get) Token: 0x0600033F RID: 831 RVA: 0x000123A0 File Offset: 0x000105A0
		// (set) Token: 0x06000340 RID: 832 RVA: 0x000123A8 File Offset: 0x000105A8
		public int Compmeth { get; set; }

		// Token: 0x17000094 RID: 148
		// (get) Token: 0x06000341 RID: 833 RVA: 0x000123B1 File Offset: 0x000105B1
		// (set) Token: 0x06000342 RID: 834 RVA: 0x000123B9 File Offset: 0x000105B9
		public int Filmeth { get; set; }

		// Token: 0x17000095 RID: 149
		// (get) Token: 0x06000343 RID: 835 RVA: 0x000123C2 File Offset: 0x000105C2
		// (set) Token: 0x06000344 RID: 836 RVA: 0x000123CA File Offset: 0x000105CA
		public int Interlaced { get; set; }

		// Token: 0x06000345 RID: 837 RVA: 0x000123D3 File Offset: 0x000105D3
		public PngChunkIHDR(ImageInfo info) : base("IHDR", info)
		{
		}

		// Token: 0x06000346 RID: 838 RVA: 0x000123E4 File Offset: 0x000105E4
		public override PngChunk.ChunkOrderingConstraint GetOrderingConstraint()
		{
			return PngChunk.ChunkOrderingConstraint.NA;
		}

		// Token: 0x06000347 RID: 839 RVA: 0x000123F8 File Offset: 0x000105F8
		public override ChunkRaw CreateRawChunk()
		{
			ChunkRaw chunkRaw = new ChunkRaw(13, ChunkHelper.b_IHDR, true);
			int num = 0;
			PngHelperInternal.WriteInt4tobytes(this.Cols, chunkRaw.Data, num);
			num += 4;
			PngHelperInternal.WriteInt4tobytes(this.Rows, chunkRaw.Data, num);
			num += 4;
			chunkRaw.Data[num++] = (byte)this.Bitspc;
			chunkRaw.Data[num++] = (byte)this.Colormodel;
			chunkRaw.Data[num++] = (byte)this.Compmeth;
			chunkRaw.Data[num++] = (byte)this.Filmeth;
			chunkRaw.Data[num++] = (byte)this.Interlaced;
			return chunkRaw;
		}

		// Token: 0x06000348 RID: 840 RVA: 0x000124A8 File Offset: 0x000106A8
		public override void ParseFromRaw(ChunkRaw c)
		{
			bool flag = c.Length != 13;
			if (flag)
			{
				throw new PngjException("Bad IDHR len " + c.Length.ToString());
			}
			MemoryStream asByteStream = c.GetAsByteStream();
			this.Cols = PngHelperInternal.ReadInt4(asByteStream);
			this.Rows = PngHelperInternal.ReadInt4(asByteStream);
			this.Bitspc = PngHelperInternal.ReadByte(asByteStream);
			this.Colormodel = PngHelperInternal.ReadByte(asByteStream);
			this.Compmeth = PngHelperInternal.ReadByte(asByteStream);
			this.Filmeth = PngHelperInternal.ReadByte(asByteStream);
			this.Interlaced = PngHelperInternal.ReadByte(asByteStream);
		}

		// Token: 0x06000349 RID: 841 RVA: 0x00012548 File Offset: 0x00010748
		public override void CloneDataFromRead(PngChunk other)
		{
			PngChunkIHDR pngChunkIHDR = (PngChunkIHDR)other;
			this.Cols = pngChunkIHDR.Cols;
			this.Rows = pngChunkIHDR.Rows;
			this.Bitspc = pngChunkIHDR.Bitspc;
			this.Colormodel = pngChunkIHDR.Colormodel;
			this.Compmeth = pngChunkIHDR.Compmeth;
			this.Filmeth = pngChunkIHDR.Filmeth;
			this.Interlaced = pngChunkIHDR.Interlaced;
		}

		// Token: 0x040001BD RID: 445
		public const string ID = "IHDR";
	}
}
