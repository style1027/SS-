using System;

namespace Hjg.Pngcs.Chunks
{
	// Token: 0x0200005C RID: 92
	internal class PngChunkUNKNOWN : PngChunkMultiple
	{
		// Token: 0x060003CE RID: 974 RVA: 0x0001429E File Offset: 0x0001249E
		public PngChunkUNKNOWN(string id, ImageInfo info) : base(id, info)
		{
		}

		// Token: 0x060003CF RID: 975 RVA: 0x000142AA File Offset: 0x000124AA
		private PngChunkUNKNOWN(PngChunkUNKNOWN c, ImageInfo info) : base(c.Id, info)
		{
			Array.Copy(c.data, 0, this.data, 0, c.data.Length);
		}

		// Token: 0x060003D0 RID: 976 RVA: 0x000142D8 File Offset: 0x000124D8
		public override PngChunk.ChunkOrderingConstraint GetOrderingConstraint()
		{
			return PngChunk.ChunkOrderingConstraint.NONE;
		}

		// Token: 0x060003D1 RID: 977 RVA: 0x000142EC File Offset: 0x000124EC
		public override ChunkRaw CreateRawChunk()
		{
			ChunkRaw chunkRaw = base.createEmptyChunk(this.data.Length, false);
			chunkRaw.Data = this.data;
			return chunkRaw;
		}

		// Token: 0x060003D2 RID: 978 RVA: 0x0001431B File Offset: 0x0001251B
		public override void ParseFromRaw(ChunkRaw c)
		{
			this.data = c.Data;
		}

		// Token: 0x060003D3 RID: 979 RVA: 0x0001432C File Offset: 0x0001252C
		public byte[] GetData()
		{
			return this.data;
		}

		// Token: 0x060003D4 RID: 980 RVA: 0x00014344 File Offset: 0x00012544
		public void SetData(byte[] data_0)
		{
			this.data = data_0;
		}

		// Token: 0x060003D5 RID: 981 RVA: 0x00014350 File Offset: 0x00012550
		public override void CloneDataFromRead(PngChunk other)
		{
			PngChunkUNKNOWN pngChunkUNKNOWN = (PngChunkUNKNOWN)other;
			this.data = pngChunkUNKNOWN.data;
		}

		// Token: 0x04000200 RID: 512
		private byte[] data;
	}
}
