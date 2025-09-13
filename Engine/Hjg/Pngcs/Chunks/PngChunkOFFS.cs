using System;

namespace Hjg.Pngcs.Chunks
{
	// Token: 0x0200004F RID: 79
	internal class PngChunkOFFS : PngChunkSingle
	{
		// Token: 0x06000356 RID: 854 RVA: 0x00012917 File Offset: 0x00010B17
		public PngChunkOFFS(ImageInfo info) : base("oFFs", info)
		{
		}

		// Token: 0x06000357 RID: 855 RVA: 0x00012928 File Offset: 0x00010B28
		public override PngChunk.ChunkOrderingConstraint GetOrderingConstraint()
		{
			return PngChunk.ChunkOrderingConstraint.BEFORE_IDAT;
		}

		// Token: 0x06000358 RID: 856 RVA: 0x0001293C File Offset: 0x00010B3C
		public override ChunkRaw CreateRawChunk()
		{
			ChunkRaw chunkRaw = base.createEmptyChunk(9, true);
			PngHelperInternal.WriteInt4tobytes((int)this.posX, chunkRaw.Data, 0);
			PngHelperInternal.WriteInt4tobytes((int)this.posY, chunkRaw.Data, 4);
			chunkRaw.Data[8] = (byte)this.units;
			return chunkRaw;
		}

		// Token: 0x06000359 RID: 857 RVA: 0x00012990 File Offset: 0x00010B90
		public override void ParseFromRaw(ChunkRaw chunk)
		{
			bool flag = chunk.Length != 9;
			if (flag)
			{
				throw new PngjException("bad chunk length " + ((chunk != null) ? chunk.ToString() : null));
			}
			this.posX = (long)PngHelperInternal.ReadInt4fromBytes(chunk.Data, 0);
			bool flag2 = this.posX < 0L;
			if (flag2)
			{
				this.posX += 4294967296L;
			}
			this.posY = (long)PngHelperInternal.ReadInt4fromBytes(chunk.Data, 4);
			bool flag3 = this.posY < 0L;
			if (flag3)
			{
				this.posY += 4294967296L;
			}
			this.units = PngHelperInternal.ReadInt1fromByte(chunk.Data, 8);
		}

		// Token: 0x0600035A RID: 858 RVA: 0x00012A50 File Offset: 0x00010C50
		public override void CloneDataFromRead(PngChunk other)
		{
			PngChunkOFFS pngChunkOFFS = (PngChunkOFFS)other;
			this.posX = pngChunkOFFS.posX;
			this.posY = pngChunkOFFS.posY;
			this.units = pngChunkOFFS.units;
		}

		// Token: 0x0600035B RID: 859 RVA: 0x00012A8C File Offset: 0x00010C8C
		public int GetUnits()
		{
			return this.units;
		}

		// Token: 0x0600035C RID: 860 RVA: 0x00012AA4 File Offset: 0x00010CA4
		public void SetUnits(int units)
		{
			this.units = units;
		}

		// Token: 0x0600035D RID: 861 RVA: 0x00012AB0 File Offset: 0x00010CB0
		public long GetPosX()
		{
			return this.posX;
		}

		// Token: 0x0600035E RID: 862 RVA: 0x00012AC8 File Offset: 0x00010CC8
		public void SetPosX(long posX)
		{
			this.posX = posX;
		}

		// Token: 0x0600035F RID: 863 RVA: 0x00012AD4 File Offset: 0x00010CD4
		public long GetPosY()
		{
			return this.posY;
		}

		// Token: 0x06000360 RID: 864 RVA: 0x00012AEC File Offset: 0x00010CEC
		public void SetPosY(long posY)
		{
			this.posY = posY;
		}

		// Token: 0x040001C9 RID: 457
		public const string ID = "oFFs";

		// Token: 0x040001CA RID: 458
		private long posX;

		// Token: 0x040001CB RID: 459
		private long posY;

		// Token: 0x040001CC RID: 460
		private int units;
	}
}
