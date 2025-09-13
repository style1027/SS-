using System;
using System.IO;

namespace Hjg.Pngcs.Chunks
{
	// Token: 0x0200004D RID: 77
	internal class PngChunkITXT : PngChunkTextVar
	{
		// Token: 0x0600034A RID: 842 RVA: 0x000125B8 File Offset: 0x000107B8
		public PngChunkITXT(ImageInfo info) : base("iTXt", info)
		{
		}

		// Token: 0x0600034B RID: 843 RVA: 0x000125E0 File Offset: 0x000107E0
		public override ChunkRaw CreateRawChunk()
		{
			bool flag = this.key.Length == 0;
			if (flag)
			{
				throw new PngjException("Text chunk key must be non empty");
			}
			MemoryStream memoryStream = new MemoryStream();
			ChunkHelper.WriteBytesToStream(memoryStream, ChunkHelper.ToBytes(this.key));
			memoryStream.WriteByte(0);
			memoryStream.WriteByte(this.compressed ? 1 : 0);
			memoryStream.WriteByte(0);
			ChunkHelper.WriteBytesToStream(memoryStream, ChunkHelper.ToBytes(this.langTag));
			memoryStream.WriteByte(0);
			ChunkHelper.WriteBytesToStream(memoryStream, ChunkHelper.ToBytesUTF8(this.translatedTag));
			memoryStream.WriteByte(0);
			byte[] array = ChunkHelper.ToBytesUTF8(this.val);
			bool flag2 = this.compressed;
			if (flag2)
			{
				array = ChunkHelper.compressBytes(array, true);
			}
			ChunkHelper.WriteBytesToStream(memoryStream, array);
			byte[] array2 = memoryStream.ToArray();
			ChunkRaw chunkRaw = base.createEmptyChunk(array2.Length, false);
			chunkRaw.Data = array2;
			return chunkRaw;
		}

		// Token: 0x0600034C RID: 844 RVA: 0x000126C8 File Offset: 0x000108C8
		public override void ParseFromRaw(ChunkRaw c)
		{
			int num = 0;
			int[] array = new int[3];
			for (int i = 0; i < c.Data.Length; i++)
			{
				bool flag = c.Data[i] == 0;
				if (flag)
				{
					array[num] = i;
					num++;
					bool flag2 = num == 1;
					if (flag2)
					{
						i += 2;
					}
					bool flag3 = num == 3;
					if (flag3)
					{
						break;
					}
				}
			}
			bool flag4 = num != 3;
			if (flag4)
			{
				throw new PngjException("Bad formed PngChunkITXT chunk");
			}
			this.key = ChunkHelper.ToString(c.Data, 0, array[0]);
			int num2 = array[0] + 1;
			this.compressed = (c.Data[num2] != 0);
			num2++;
			bool flag5 = this.compressed && c.Data[num2] > 0;
			if (flag5)
			{
				throw new PngjException("Bad formed PngChunkITXT chunk - bad compression method ");
			}
			this.langTag = ChunkHelper.ToString(c.Data, num2, array[1] - num2);
			this.translatedTag = ChunkHelper.ToStringUTF8(c.Data, array[1] + 1, array[2] - array[1] - 1);
			num2 = array[2] + 1;
			bool flag6 = this.compressed;
			if (flag6)
			{
				byte[] x = ChunkHelper.compressBytes(c.Data, num2, c.Data.Length - num2, false);
				this.val = ChunkHelper.ToStringUTF8(x);
			}
			else
			{
				this.val = ChunkHelper.ToStringUTF8(c.Data, num2, c.Data.Length - num2);
			}
		}

		// Token: 0x0600034D RID: 845 RVA: 0x00012838 File Offset: 0x00010A38
		public override void CloneDataFromRead(PngChunk other)
		{
			PngChunkITXT pngChunkITXT = (PngChunkITXT)other;
			this.key = pngChunkITXT.key;
			this.val = pngChunkITXT.val;
			this.compressed = pngChunkITXT.compressed;
			this.langTag = pngChunkITXT.langTag;
			this.translatedTag = pngChunkITXT.translatedTag;
		}

		// Token: 0x0600034E RID: 846 RVA: 0x0001288C File Offset: 0x00010A8C
		public bool IsCompressed()
		{
			return this.compressed;
		}

		// Token: 0x0600034F RID: 847 RVA: 0x000128A4 File Offset: 0x00010AA4
		public void SetCompressed(bool compressed)
		{
			this.compressed = compressed;
		}

		// Token: 0x06000350 RID: 848 RVA: 0x000128B0 File Offset: 0x00010AB0
		public string GetLangtag()
		{
			return this.langTag;
		}

		// Token: 0x06000351 RID: 849 RVA: 0x000128C8 File Offset: 0x00010AC8
		public void SetLangtag(string langtag)
		{
			this.langTag = langtag;
		}

		// Token: 0x06000352 RID: 850 RVA: 0x000128D4 File Offset: 0x00010AD4
		public string GetTranslatedTag()
		{
			return this.translatedTag;
		}

		// Token: 0x06000353 RID: 851 RVA: 0x000128EC File Offset: 0x00010AEC
		public void SetTranslatedTag(string translatedTag)
		{
			this.translatedTag = translatedTag;
		}

		// Token: 0x040001C5 RID: 453
		public const string ID = "iTXt";

		// Token: 0x040001C6 RID: 454
		private bool compressed;

		// Token: 0x040001C7 RID: 455
		private string langTag = "";

		// Token: 0x040001C8 RID: 456
		private string translatedTag = "";
	}
}
