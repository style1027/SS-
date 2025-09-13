using System;

namespace Hjg.Pngcs.Chunks
{
	// Token: 0x02000052 RID: 82
	internal class PngChunkSBIT : PngChunkSingle
	{
		// Token: 0x17000099 RID: 153
		// (get) Token: 0x0600037C RID: 892 RVA: 0x000130AF File Offset: 0x000112AF
		// (set) Token: 0x0600037D RID: 893 RVA: 0x000130B7 File Offset: 0x000112B7
		public int Graysb { get; set; }

		// Token: 0x1700009A RID: 154
		// (get) Token: 0x0600037E RID: 894 RVA: 0x000130C0 File Offset: 0x000112C0
		// (set) Token: 0x0600037F RID: 895 RVA: 0x000130C8 File Offset: 0x000112C8
		public int Alphasb { get; set; }

		// Token: 0x1700009B RID: 155
		// (get) Token: 0x06000380 RID: 896 RVA: 0x000130D1 File Offset: 0x000112D1
		// (set) Token: 0x06000381 RID: 897 RVA: 0x000130D9 File Offset: 0x000112D9
		public int Redsb { get; set; }

		// Token: 0x1700009C RID: 156
		// (get) Token: 0x06000382 RID: 898 RVA: 0x000130E2 File Offset: 0x000112E2
		// (set) Token: 0x06000383 RID: 899 RVA: 0x000130EA File Offset: 0x000112EA
		public int Greensb { get; set; }

		// Token: 0x1700009D RID: 157
		// (get) Token: 0x06000384 RID: 900 RVA: 0x000130F3 File Offset: 0x000112F3
		// (set) Token: 0x06000385 RID: 901 RVA: 0x000130FB File Offset: 0x000112FB
		public int Bluesb { get; set; }

		// Token: 0x06000386 RID: 902 RVA: 0x00013104 File Offset: 0x00011304
		public PngChunkSBIT(ImageInfo info) : base("sBIT", info)
		{
		}

		// Token: 0x06000387 RID: 903 RVA: 0x00013114 File Offset: 0x00011314
		public override PngChunk.ChunkOrderingConstraint GetOrderingConstraint()
		{
			return PngChunk.ChunkOrderingConstraint.BEFORE_PLTE_AND_IDAT;
		}

		// Token: 0x06000388 RID: 904 RVA: 0x00013128 File Offset: 0x00011328
		public override void ParseFromRaw(ChunkRaw c)
		{
			bool flag = c.Length != this.GetLen();
			if (flag)
			{
				throw new PngjException("bad chunk length " + ((c != null) ? c.ToString() : null));
			}
			bool greyscale = this.ImgInfo.Greyscale;
			if (greyscale)
			{
				this.Graysb = PngHelperInternal.ReadInt1fromByte(c.Data, 0);
				bool alpha = this.ImgInfo.Alpha;
				if (alpha)
				{
					this.Alphasb = PngHelperInternal.ReadInt1fromByte(c.Data, 1);
				}
			}
			else
			{
				this.Redsb = PngHelperInternal.ReadInt1fromByte(c.Data, 0);
				this.Greensb = PngHelperInternal.ReadInt1fromByte(c.Data, 1);
				this.Bluesb = PngHelperInternal.ReadInt1fromByte(c.Data, 2);
				bool alpha2 = this.ImgInfo.Alpha;
				if (alpha2)
				{
					this.Alphasb = PngHelperInternal.ReadInt1fromByte(c.Data, 3);
				}
			}
		}

		// Token: 0x06000389 RID: 905 RVA: 0x00013210 File Offset: 0x00011410
		public override ChunkRaw CreateRawChunk()
		{
			ChunkRaw chunkRaw = base.createEmptyChunk(this.GetLen(), true);
			bool greyscale = this.ImgInfo.Greyscale;
			if (greyscale)
			{
				chunkRaw.Data[0] = (byte)this.Graysb;
				bool alpha = this.ImgInfo.Alpha;
				if (alpha)
				{
					chunkRaw.Data[1] = (byte)this.Alphasb;
				}
			}
			else
			{
				chunkRaw.Data[0] = (byte)this.Redsb;
				chunkRaw.Data[1] = (byte)this.Greensb;
				chunkRaw.Data[2] = (byte)this.Bluesb;
				bool alpha2 = this.ImgInfo.Alpha;
				if (alpha2)
				{
					chunkRaw.Data[3] = (byte)this.Alphasb;
				}
			}
			return chunkRaw;
		}

		// Token: 0x0600038A RID: 906 RVA: 0x000132C8 File Offset: 0x000114C8
		public override void CloneDataFromRead(PngChunk other)
		{
			PngChunkSBIT pngChunkSBIT = (PngChunkSBIT)other;
			this.Graysb = pngChunkSBIT.Graysb;
			this.Redsb = pngChunkSBIT.Redsb;
			this.Greensb = pngChunkSBIT.Greensb;
			this.Bluesb = pngChunkSBIT.Bluesb;
			this.Alphasb = pngChunkSBIT.Alphasb;
		}

		// Token: 0x0600038B RID: 907 RVA: 0x00013320 File Offset: 0x00011520
		private int GetLen()
		{
			int num = this.ImgInfo.Greyscale ? 1 : 3;
			bool alpha = this.ImgInfo.Alpha;
			if (alpha)
			{
				num++;
			}
			return num;
		}

		// Token: 0x040001D4 RID: 468
		public const string ID = "sBIT";
	}
}
