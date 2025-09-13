using System;

namespace Hjg.Pngcs.Chunks
{
	// Token: 0x02000045 RID: 69
	internal class PngChunkBKGD : PngChunkSingle
	{
		// Token: 0x06000302 RID: 770 RVA: 0x000117AE File Offset: 0x0000F9AE
		public PngChunkBKGD(ImageInfo info) : base("bKGD", info)
		{
		}

		// Token: 0x06000303 RID: 771 RVA: 0x000117C0 File Offset: 0x0000F9C0
		public override PngChunk.ChunkOrderingConstraint GetOrderingConstraint()
		{
			return PngChunk.ChunkOrderingConstraint.AFTER_PLTE_BEFORE_IDAT;
		}

		// Token: 0x06000304 RID: 772 RVA: 0x000117D4 File Offset: 0x0000F9D4
		public override ChunkRaw CreateRawChunk()
		{
			bool greyscale = this.ImgInfo.Greyscale;
			ChunkRaw chunkRaw;
			if (greyscale)
			{
				chunkRaw = base.createEmptyChunk(2, true);
				PngHelperInternal.WriteInt2tobytes(this.gray, chunkRaw.Data, 0);
			}
			else
			{
				bool indexed = this.ImgInfo.Indexed;
				if (indexed)
				{
					chunkRaw = base.createEmptyChunk(1, true);
					chunkRaw.Data[0] = (byte)this.paletteIndex;
				}
				else
				{
					chunkRaw = base.createEmptyChunk(6, true);
					PngHelperInternal.WriteInt2tobytes(this.red, chunkRaw.Data, 0);
					PngHelperInternal.WriteInt2tobytes(this.green, chunkRaw.Data, 0);
					PngHelperInternal.WriteInt2tobytes(this.blue, chunkRaw.Data, 0);
				}
			}
			return chunkRaw;
		}

		// Token: 0x06000305 RID: 773 RVA: 0x00011888 File Offset: 0x0000FA88
		public override void ParseFromRaw(ChunkRaw c)
		{
			bool greyscale = this.ImgInfo.Greyscale;
			if (greyscale)
			{
				this.gray = PngHelperInternal.ReadInt2fromBytes(c.Data, 0);
			}
			else
			{
				bool indexed = this.ImgInfo.Indexed;
				if (indexed)
				{
					this.paletteIndex = (int)(c.Data[0] & byte.MaxValue);
				}
				else
				{
					this.red = PngHelperInternal.ReadInt2fromBytes(c.Data, 0);
					this.green = PngHelperInternal.ReadInt2fromBytes(c.Data, 2);
					this.blue = PngHelperInternal.ReadInt2fromBytes(c.Data, 4);
				}
			}
		}

		// Token: 0x06000306 RID: 774 RVA: 0x00011918 File Offset: 0x0000FB18
		public override void CloneDataFromRead(PngChunk other)
		{
			PngChunkBKGD pngChunkBKGD = (PngChunkBKGD)other;
			this.gray = pngChunkBKGD.gray;
			this.red = pngChunkBKGD.red;
			this.green = pngChunkBKGD.red;
			this.blue = pngChunkBKGD.red;
			this.paletteIndex = pngChunkBKGD.paletteIndex;
		}

		// Token: 0x06000307 RID: 775 RVA: 0x0001196C File Offset: 0x0000FB6C
		public void SetGray(int gray)
		{
			bool flag = !this.ImgInfo.Greyscale;
			if (flag)
			{
				throw new PngjException("only gray images support this");
			}
			this.gray = gray;
		}

		// Token: 0x06000308 RID: 776 RVA: 0x000119A0 File Offset: 0x0000FBA0
		public int GetGray()
		{
			bool flag = !this.ImgInfo.Greyscale;
			if (flag)
			{
				throw new PngjException("only gray images support this");
			}
			return this.gray;
		}

		// Token: 0x06000309 RID: 777 RVA: 0x000119D8 File Offset: 0x0000FBD8
		public void SetPaletteIndex(int index)
		{
			bool flag = !this.ImgInfo.Indexed;
			if (flag)
			{
				throw new PngjException("only indexed (pallete) images support this");
			}
			this.paletteIndex = index;
		}

		// Token: 0x0600030A RID: 778 RVA: 0x00011A0C File Offset: 0x0000FC0C
		public int GetPaletteIndex()
		{
			bool flag = !this.ImgInfo.Indexed;
			if (flag)
			{
				throw new PngjException("only indexed (pallete) images support this");
			}
			return this.paletteIndex;
		}

		// Token: 0x0600030B RID: 779 RVA: 0x00011A44 File Offset: 0x0000FC44
		public void SetRGB(int r, int g, int b)
		{
			bool flag = this.ImgInfo.Greyscale || this.ImgInfo.Indexed;
			if (flag)
			{
				throw new PngjException("only rgb or rgba images support this");
			}
			this.red = r;
			this.green = g;
			this.blue = b;
		}

		// Token: 0x0600030C RID: 780 RVA: 0x00011A94 File Offset: 0x0000FC94
		public int[] GetRGB()
		{
			bool flag = this.ImgInfo.Greyscale || this.ImgInfo.Indexed;
			if (flag)
			{
				throw new PngjException("only rgb or rgba images support this");
			}
			return new int[]
			{
				this.red,
				this.green,
				this.blue
			};
		}

		// Token: 0x040001A5 RID: 421
		public const string ID = "bKGD";

		// Token: 0x040001A6 RID: 422
		private int gray;

		// Token: 0x040001A7 RID: 423
		private int red;

		// Token: 0x040001A8 RID: 424
		private int green;

		// Token: 0x040001A9 RID: 425
		private int blue;

		// Token: 0x040001AA RID: 426
		private int paletteIndex;
	}
}
