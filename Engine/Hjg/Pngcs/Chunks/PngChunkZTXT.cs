using System;
using System.IO;

namespace Hjg.Pngcs.Chunks
{
	// Token: 0x0200005D RID: 93
	internal class PngChunkZTXT : PngChunkTextVar
	{
		// Token: 0x060003D6 RID: 982 RVA: 0x00014371 File Offset: 0x00012571
		public PngChunkZTXT(ImageInfo info) : base("zTXt", info)
		{
		}

		// Token: 0x060003D7 RID: 983 RVA: 0x00014384 File Offset: 0x00012584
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
			memoryStream.WriteByte(0);
			byte[] bytes = ChunkHelper.compressBytes(ChunkHelper.ToBytes(this.val), true);
			ChunkHelper.WriteBytesToStream(memoryStream, bytes);
			byte[] array = memoryStream.ToArray();
			ChunkRaw chunkRaw = base.createEmptyChunk(array.Length, false);
			chunkRaw.Data = array;
			return chunkRaw;
		}

		// Token: 0x060003D8 RID: 984 RVA: 0x00014414 File Offset: 0x00012614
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
			bool flag2 = num < 0 || num > c.Data.Length - 2;
			if (flag2)
			{
				throw new PngjException("bad zTXt chunk: no separator found");
			}
			this.key = ChunkHelper.ToString(c.Data, 0, num);
			bool flag3 = c.Data[num + 1] > 0;
			if (flag3)
			{
				throw new PngjException("bad zTXt chunk: unknown compression method");
			}
			byte[] x = ChunkHelper.compressBytes(c.Data, num + 2, c.Data.Length - num - 2, false);
			this.val = ChunkHelper.ToString(x);
		}

		// Token: 0x060003D9 RID: 985 RVA: 0x000144D4 File Offset: 0x000126D4
		public override void CloneDataFromRead(PngChunk other)
		{
			PngChunkZTXT pngChunkZTXT = (PngChunkZTXT)other;
			this.key = pngChunkZTXT.key;
			this.val = pngChunkZTXT.val;
		}

		// Token: 0x04000201 RID: 513
		public const string ID = "zTXt";
	}
}
