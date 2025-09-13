using System;

namespace Hjg.Pngcs.Chunks
{
	// Token: 0x0200005B RID: 91
	internal class PngChunkTRNS : PngChunkSingle
	{
		// Token: 0x060003C2 RID: 962 RVA: 0x00013E6A File Offset: 0x0001206A
		public PngChunkTRNS(ImageInfo info) : base("tRNS", info)
		{
		}

		// Token: 0x060003C3 RID: 963 RVA: 0x00013E7C File Offset: 0x0001207C
		public override PngChunk.ChunkOrderingConstraint GetOrderingConstraint()
		{
			return PngChunk.ChunkOrderingConstraint.AFTER_PLTE_BEFORE_IDAT;
		}

		// Token: 0x060003C4 RID: 964 RVA: 0x00013E90 File Offset: 0x00012090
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
					chunkRaw = base.createEmptyChunk(this.paletteAlpha.Length, true);
					for (int i = 0; i < chunkRaw.Length; i++)
					{
						chunkRaw.Data[i] = (byte)this.paletteAlpha[i];
					}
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

		// Token: 0x060003C5 RID: 965 RVA: 0x00013F6C File Offset: 0x0001216C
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
					int num = c.Data.Length;
					this.paletteAlpha = new int[num];
					for (int i = 0; i < num; i++)
					{
						this.paletteAlpha[i] = (int)(c.Data[i] & byte.MaxValue);
					}
				}
				else
				{
					this.red = PngHelperInternal.ReadInt2fromBytes(c.Data, 0);
					this.green = PngHelperInternal.ReadInt2fromBytes(c.Data, 2);
					this.blue = PngHelperInternal.ReadInt2fromBytes(c.Data, 4);
				}
			}
		}

		// Token: 0x060003C6 RID: 966 RVA: 0x0001402C File Offset: 0x0001222C
		public override void CloneDataFromRead(PngChunk other)
		{
			PngChunkTRNS pngChunkTRNS = (PngChunkTRNS)other;
			this.gray = pngChunkTRNS.gray;
			this.red = pngChunkTRNS.red;
			this.green = pngChunkTRNS.red;
			this.blue = pngChunkTRNS.red;
			bool flag = pngChunkTRNS.paletteAlpha != null;
			if (flag)
			{
				this.paletteAlpha = new int[pngChunkTRNS.paletteAlpha.Length];
				Array.Copy(pngChunkTRNS.paletteAlpha, 0, this.paletteAlpha, 0, this.paletteAlpha.Length);
			}
		}

		// Token: 0x060003C7 RID: 967 RVA: 0x000140B0 File Offset: 0x000122B0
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

		// Token: 0x060003C8 RID: 968 RVA: 0x00014100 File Offset: 0x00012300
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

		// Token: 0x060003C9 RID: 969 RVA: 0x00014160 File Offset: 0x00012360
		public void SetGray(int g)
		{
			bool flag = !this.ImgInfo.Greyscale;
			if (flag)
			{
				throw new PngjException("only grayscale images support this");
			}
			this.gray = g;
		}

		// Token: 0x060003CA RID: 970 RVA: 0x00014194 File Offset: 0x00012394
		public int GetGray()
		{
			bool flag = !this.ImgInfo.Greyscale;
			if (flag)
			{
				throw new PngjException("only grayscale images support this");
			}
			return this.gray;
		}

		// Token: 0x060003CB RID: 971 RVA: 0x000141CC File Offset: 0x000123CC
		public void SetPalletteAlpha(int[] palAlpha)
		{
			bool flag = !this.ImgInfo.Indexed;
			if (flag)
			{
				throw new PngjException("only indexed images support this");
			}
			this.paletteAlpha = palAlpha;
		}

		// Token: 0x060003CC RID: 972 RVA: 0x00014200 File Offset: 0x00012400
		public void setIndexEntryAsTransparent(int palAlphaIndex)
		{
			bool flag = !this.ImgInfo.Indexed;
			if (flag)
			{
				throw new PngjException("only indexed images support this");
			}
			this.paletteAlpha = new int[]
			{
				palAlphaIndex + 1
			};
			for (int i = 0; i < palAlphaIndex; i++)
			{
				this.paletteAlpha[i] = 255;
			}
			this.paletteAlpha[palAlphaIndex] = 0;
		}

		// Token: 0x060003CD RID: 973 RVA: 0x00014268 File Offset: 0x00012468
		public int[] GetPalletteAlpha()
		{
			bool flag = !this.ImgInfo.Indexed;
			if (flag)
			{
				throw new PngjException("only indexed images support this");
			}
			return this.paletteAlpha;
		}

		// Token: 0x040001FA RID: 506
		public const string ID = "tRNS";

		// Token: 0x040001FB RID: 507
		private int gray;

		// Token: 0x040001FC RID: 508
		private int red;

		// Token: 0x040001FD RID: 509
		private int green;

		// Token: 0x040001FE RID: 510
		private int blue;

		// Token: 0x040001FF RID: 511
		private int[] paletteAlpha;
	}
}
