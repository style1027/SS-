using System;

namespace Hjg.Pngcs.Chunks
{
	// Token: 0x02000058 RID: 88
	internal class PngChunkTEXT : PngChunkTextVar
	{
		// Token: 0x060003B0 RID: 944 RVA: 0x000139A2 File Offset: 0x00011BA2
		public PngChunkTEXT(ImageInfo info) : base("tEXt", info)
		{
		}

		// Token: 0x060003B1 RID: 945 RVA: 0x000139B4 File Offset: 0x00011BB4
		public override ChunkRaw CreateRawChunk()
		{
			bool flag = this.key.Length == 0;
			if (flag)
			{
				throw new PngjException("Text chunk key must be non empty");
			}
			byte[] bytes = PngHelperInternal.charsetLatin1.GetBytes(this.key);
			byte[] bytes2 = PngHelperInternal.charsetLatin1.GetBytes(this.val);
			ChunkRaw chunkRaw = base.createEmptyChunk(bytes.Length + bytes2.Length + 1, true);
			Array.Copy(bytes, 0, chunkRaw.Data, 0, bytes.Length);
			chunkRaw.Data[bytes.Length] = 0;
			Array.Copy(bytes2, 0, chunkRaw.Data, bytes.Length + 1, bytes2.Length);
			return chunkRaw;
		}

		// Token: 0x060003B2 RID: 946 RVA: 0x00013A50 File Offset: 0x00011C50
		public override void ParseFromRaw(ChunkRaw c)
		{
			int i = 0;
			while (i < c.Data.Length && c.Data[i] > 0)
			{
				i++;
			}
			this.key = PngHelperInternal.charsetLatin1.GetString(c.Data, 0, i);
			i++;
			this.val = ((i < c.Data.Length) ? PngHelperInternal.charsetLatin1.GetString(c.Data, i, c.Data.Length - i) : "");
		}

		// Token: 0x060003B3 RID: 947 RVA: 0x00013AD4 File Offset: 0x00011CD4
		public override void CloneDataFromRead(PngChunk other)
		{
			PngChunkTEXT pngChunkTEXT = (PngChunkTEXT)other;
			this.key = pngChunkTEXT.key;
			this.val = pngChunkTEXT.val;
		}

		// Token: 0x040001E6 RID: 486
		public const string ID = "tEXt";
	}
}
