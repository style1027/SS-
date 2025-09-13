using System;
using System.IO;

namespace Hjg.Pngcs.Chunks
{
	// Token: 0x02000055 RID: 85
	internal class PngChunkSPLT : PngChunkMultiple
	{
		// Token: 0x1700009E RID: 158
		// (get) Token: 0x06000396 RID: 918 RVA: 0x00013457 File Offset: 0x00011657
		// (set) Token: 0x06000397 RID: 919 RVA: 0x0001345F File Offset: 0x0001165F
		public string PalName { get; set; }

		// Token: 0x1700009F RID: 159
		// (get) Token: 0x06000398 RID: 920 RVA: 0x00013468 File Offset: 0x00011668
		// (set) Token: 0x06000399 RID: 921 RVA: 0x00013470 File Offset: 0x00011670
		public int SampleDepth { get; set; }

		// Token: 0x170000A0 RID: 160
		// (get) Token: 0x0600039A RID: 922 RVA: 0x00013479 File Offset: 0x00011679
		// (set) Token: 0x0600039B RID: 923 RVA: 0x00013481 File Offset: 0x00011681
		public int[] Palette { get; set; }

		// Token: 0x0600039C RID: 924 RVA: 0x0001348A File Offset: 0x0001168A
		public PngChunkSPLT(ImageInfo info) : base("sPLT", info)
		{
			this.PalName = "";
		}

		// Token: 0x0600039D RID: 925 RVA: 0x000134A8 File Offset: 0x000116A8
		public override PngChunk.ChunkOrderingConstraint GetOrderingConstraint()
		{
			return PngChunk.ChunkOrderingConstraint.BEFORE_IDAT;
		}

		// Token: 0x0600039E RID: 926 RVA: 0x000134BC File Offset: 0x000116BC
		public override ChunkRaw CreateRawChunk()
		{
			MemoryStream memoryStream = new MemoryStream();
			ChunkHelper.WriteBytesToStream(memoryStream, ChunkHelper.ToBytes(this.PalName));
			memoryStream.WriteByte(0);
			memoryStream.WriteByte((byte)this.SampleDepth);
			int nentries = this.GetNentries();
			for (int i = 0; i < nentries; i++)
			{
				for (int j = 0; j < 4; j++)
				{
					bool flag = this.SampleDepth == 8;
					if (flag)
					{
						PngHelperInternal.WriteByte(memoryStream, (byte)this.Palette[i * 5 + j]);
					}
					else
					{
						PngHelperInternal.WriteInt2(memoryStream, this.Palette[i * 5 + j]);
					}
				}
				PngHelperInternal.WriteInt2(memoryStream, this.Palette[i * 5 + 4]);
			}
			byte[] array = memoryStream.ToArray();
			ChunkRaw chunkRaw = base.createEmptyChunk(array.Length, false);
			chunkRaw.Data = array;
			return chunkRaw;
		}

		// Token: 0x0600039F RID: 927 RVA: 0x000135A4 File Offset: 0x000117A4
		public override void ParseFromRaw(ChunkRaw c)
		{
			int num = -1;
			for (int i = 0; i < c.Data.Length; i++)
			{
				bool flag = c.Data[i] == 0;
				if (flag)
				{
					num = i;
					break;
				}
			}
			bool flag2 = num <= 0 || num > c.Data.Length - 2;
			if (flag2)
			{
				throw new PngjException("bad sPLT chunk: no separator found");
			}
			this.PalName = ChunkHelper.ToString(c.Data, 0, num);
			this.SampleDepth = PngHelperInternal.ReadInt1fromByte(c.Data, num + 1);
			num += 2;
			int num2 = (c.Data.Length - num) / ((this.SampleDepth == 8) ? 6 : 10);
			this.Palette = new int[num2 * 5];
			int num3 = 0;
			for (int j = 0; j < num2; j++)
			{
				bool flag3 = this.SampleDepth == 8;
				int num4;
				int num5;
				int num6;
				int num7;
				if (flag3)
				{
					num4 = PngHelperInternal.ReadInt1fromByte(c.Data, num++);
					num5 = PngHelperInternal.ReadInt1fromByte(c.Data, num++);
					num6 = PngHelperInternal.ReadInt1fromByte(c.Data, num++);
					num7 = PngHelperInternal.ReadInt1fromByte(c.Data, num++);
				}
				else
				{
					num4 = PngHelperInternal.ReadInt2fromBytes(c.Data, num);
					num += 2;
					num5 = PngHelperInternal.ReadInt2fromBytes(c.Data, num);
					num += 2;
					num6 = PngHelperInternal.ReadInt2fromBytes(c.Data, num);
					num += 2;
					num7 = PngHelperInternal.ReadInt2fromBytes(c.Data, num);
					num += 2;
				}
				int num8 = PngHelperInternal.ReadInt2fromBytes(c.Data, num);
				num += 2;
				this.Palette[num3++] = num4;
				this.Palette[num3++] = num5;
				this.Palette[num3++] = num6;
				this.Palette[num3++] = num7;
				this.Palette[num3++] = num8;
			}
		}

		// Token: 0x060003A0 RID: 928 RVA: 0x00013780 File Offset: 0x00011980
		public override void CloneDataFromRead(PngChunk other)
		{
			PngChunkSPLT pngChunkSPLT = (PngChunkSPLT)other;
			this.PalName = pngChunkSPLT.PalName;
			this.SampleDepth = pngChunkSPLT.SampleDepth;
			this.Palette = new int[pngChunkSPLT.Palette.Length];
			Array.Copy(pngChunkSPLT.Palette, 0, this.Palette, 0, this.Palette.Length);
		}

		// Token: 0x060003A1 RID: 929 RVA: 0x000137E0 File Offset: 0x000119E0
		public int GetNentries()
		{
			return this.Palette.Length / 5;
		}

		// Token: 0x040001DA RID: 474
		public const string ID = "sPLT";
	}
}
