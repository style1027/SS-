using System;

namespace Hjg.Pngcs.Chunks
{
	// Token: 0x02000051 RID: 81
	internal class PngChunkPLTE : PngChunkSingle
	{
		// Token: 0x06000370 RID: 880 RVA: 0x00012DF0 File Offset: 0x00010FF0
		public PngChunkPLTE(ImageInfo info) : base("PLTE", info)
		{
			this.nentries = 0;
		}

		// Token: 0x06000371 RID: 881 RVA: 0x00012E08 File Offset: 0x00011008
		public override PngChunk.ChunkOrderingConstraint GetOrderingConstraint()
		{
			return PngChunk.ChunkOrderingConstraint.NA;
		}

		// Token: 0x06000372 RID: 882 RVA: 0x00012E1C File Offset: 0x0001101C
		public override ChunkRaw CreateRawChunk()
		{
			int len = 3 * this.nentries;
			int[] array = new int[3];
			ChunkRaw chunkRaw = base.createEmptyChunk(len, true);
			int i = 0;
			int num = 0;
			while (i < this.nentries)
			{
				this.GetEntryRgb(i, array);
				chunkRaw.Data[num++] = (byte)array[0];
				chunkRaw.Data[num++] = (byte)array[1];
				chunkRaw.Data[num++] = (byte)array[2];
				i++;
			}
			return chunkRaw;
		}

		// Token: 0x06000373 RID: 883 RVA: 0x00012EA8 File Offset: 0x000110A8
		public override void ParseFromRaw(ChunkRaw chunk)
		{
			this.SetNentries(chunk.Length / 3);
			int i = 0;
			int num = 0;
			while (i < this.nentries)
			{
				this.SetEntry(i, (int)(chunk.Data[num++] & byte.MaxValue), (int)(chunk.Data[num++] & byte.MaxValue), (int)(chunk.Data[num++] & byte.MaxValue));
				i++;
			}
		}

		// Token: 0x06000374 RID: 884 RVA: 0x00012F1C File Offset: 0x0001111C
		public override void CloneDataFromRead(PngChunk other)
		{
			PngChunkPLTE pngChunkPLTE = (PngChunkPLTE)other;
			this.SetNentries(pngChunkPLTE.GetNentries());
			Array.Copy(pngChunkPLTE.entries, 0, this.entries, 0, this.nentries);
		}

		// Token: 0x06000375 RID: 885 RVA: 0x00012F58 File Offset: 0x00011158
		public void SetNentries(int nentries)
		{
			this.nentries = nentries;
			bool flag = nentries < 1 || nentries > 256;
			if (flag)
			{
				throw new PngjException("invalid pallette - nentries=" + nentries.ToString());
			}
			bool flag2 = this.entries == null || this.entries.Length != nentries;
			if (flag2)
			{
				this.entries = new int[nentries];
			}
		}

		// Token: 0x06000376 RID: 886 RVA: 0x00012FC4 File Offset: 0x000111C4
		public int GetNentries()
		{
			return this.nentries;
		}

		// Token: 0x06000377 RID: 887 RVA: 0x00012FDC File Offset: 0x000111DC
		public void SetEntry(int n, int r, int g, int b)
		{
			this.entries[n] = (r << 16 | g << 8 | b);
		}

		// Token: 0x06000378 RID: 888 RVA: 0x00012FF4 File Offset: 0x000111F4
		public int GetEntry(int n)
		{
			return this.entries[n];
		}

		// Token: 0x06000379 RID: 889 RVA: 0x00013010 File Offset: 0x00011210
		public void GetEntryRgb(int index, int[] rgb, int offset)
		{
			int num = this.entries[index];
			rgb[offset] = (num & 16711680) >> 16;
			rgb[offset + 1] = (num & 65280) >> 8;
			rgb[offset + 2] = (num & 255);
		}

		// Token: 0x0600037A RID: 890 RVA: 0x0001304E File Offset: 0x0001124E
		public void GetEntryRgb(int n, int[] rgb)
		{
			this.GetEntryRgb(n, rgb, 0);
		}

		// Token: 0x0600037B RID: 891 RVA: 0x0001305C File Offset: 0x0001125C
		public int MinBitDepth()
		{
			bool flag = this.nentries <= 2;
			int result;
			if (flag)
			{
				result = 1;
			}
			else
			{
				bool flag2 = this.nentries <= 4;
				if (flag2)
				{
					result = 2;
				}
				else
				{
					bool flag3 = this.nentries <= 16;
					if (flag3)
					{
						result = 4;
					}
					else
					{
						result = 8;
					}
				}
			}
			return result;
		}

		// Token: 0x040001D1 RID: 465
		public const string ID = "PLTE";

		// Token: 0x040001D2 RID: 466
		private int nentries;

		// Token: 0x040001D3 RID: 467
		private int[] entries;
	}
}
