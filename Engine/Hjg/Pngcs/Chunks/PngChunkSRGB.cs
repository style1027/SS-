using System;

namespace Hjg.Pngcs.Chunks
{
	// Token: 0x02000056 RID: 86
	internal class PngChunkSRGB : PngChunkSingle
	{
		// Token: 0x170000A1 RID: 161
		// (get) Token: 0x060003A2 RID: 930 RVA: 0x000137FC File Offset: 0x000119FC
		// (set) Token: 0x060003A3 RID: 931 RVA: 0x00013804 File Offset: 0x00011A04
		public int Intent { get; set; }

		// Token: 0x060003A4 RID: 932 RVA: 0x0001380D File Offset: 0x00011A0D
		public PngChunkSRGB(ImageInfo info) : base("sRGB", info)
		{
		}

		// Token: 0x060003A5 RID: 933 RVA: 0x00013820 File Offset: 0x00011A20
		public override PngChunk.ChunkOrderingConstraint GetOrderingConstraint()
		{
			return PngChunk.ChunkOrderingConstraint.BEFORE_PLTE_AND_IDAT;
		}

		// Token: 0x060003A6 RID: 934 RVA: 0x00013834 File Offset: 0x00011A34
		public override ChunkRaw CreateRawChunk()
		{
			ChunkRaw chunkRaw = base.createEmptyChunk(1, true);
			chunkRaw.Data[0] = (byte)this.Intent;
			return chunkRaw;
		}

		// Token: 0x060003A7 RID: 935 RVA: 0x00013860 File Offset: 0x00011A60
		public override void ParseFromRaw(ChunkRaw c)
		{
			bool flag = c.Length != 1;
			if (flag)
			{
				throw new PngjException("bad chunk length " + ((c != null) ? c.ToString() : null));
			}
			this.Intent = PngHelperInternal.ReadInt1fromByte(c.Data, 0);
		}

		// Token: 0x060003A8 RID: 936 RVA: 0x000138B0 File Offset: 0x00011AB0
		public override void CloneDataFromRead(PngChunk other)
		{
			PngChunkSRGB pngChunkSRGB = (PngChunkSRGB)other;
			this.Intent = pngChunkSRGB.Intent;
		}

		// Token: 0x040001DE RID: 478
		public const string ID = "sRGB";

		// Token: 0x040001DF RID: 479
		public const int RENDER_INTENT_Perceptual = 0;

		// Token: 0x040001E0 RID: 480
		public const int RENDER_INTENT_Relative_colorimetric = 1;

		// Token: 0x040001E1 RID: 481
		public const int RENDER_INTENT_Saturation = 2;

		// Token: 0x040001E2 RID: 482
		public const int RENDER_INTENT_Absolute_colorimetric = 3;
	}
}
