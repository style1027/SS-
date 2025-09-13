using System;

namespace Hjg.Pngcs.Chunks
{
	// Token: 0x02000057 RID: 87
	internal class PngChunkSTER : PngChunkSingle
	{
		// Token: 0x170000A2 RID: 162
		// (get) Token: 0x060003A9 RID: 937 RVA: 0x000138D2 File Offset: 0x00011AD2
		// (set) Token: 0x060003AA RID: 938 RVA: 0x000138DA File Offset: 0x00011ADA
		public byte Mode { get; set; }

		// Token: 0x060003AB RID: 939 RVA: 0x000138E3 File Offset: 0x00011AE3
		public PngChunkSTER(ImageInfo info) : base("sTER", info)
		{
		}

		// Token: 0x060003AC RID: 940 RVA: 0x000138F4 File Offset: 0x00011AF4
		public override PngChunk.ChunkOrderingConstraint GetOrderingConstraint()
		{
			return PngChunk.ChunkOrderingConstraint.BEFORE_IDAT;
		}

		// Token: 0x060003AD RID: 941 RVA: 0x00013908 File Offset: 0x00011B08
		public override ChunkRaw CreateRawChunk()
		{
			ChunkRaw chunkRaw = base.createEmptyChunk(1, true);
			chunkRaw.Data[0] = this.Mode;
			return chunkRaw;
		}

		// Token: 0x060003AE RID: 942 RVA: 0x00013934 File Offset: 0x00011B34
		public override void ParseFromRaw(ChunkRaw chunk)
		{
			bool flag = chunk.Length != 1;
			if (flag)
			{
				throw new PngjException("bad chunk length " + ((chunk != null) ? chunk.ToString() : null));
			}
			this.Mode = chunk.Data[0];
		}

		// Token: 0x060003AF RID: 943 RVA: 0x00013980 File Offset: 0x00011B80
		public override void CloneDataFromRead(PngChunk other)
		{
			PngChunkSTER pngChunkSTER = (PngChunkSTER)other;
			this.Mode = pngChunkSTER.Mode;
		}

		// Token: 0x040001E4 RID: 484
		public const string ID = "sTER";
	}
}
