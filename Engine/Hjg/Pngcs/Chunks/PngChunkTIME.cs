using System;

namespace Hjg.Pngcs.Chunks
{
	// Token: 0x0200005A RID: 90
	internal class PngChunkTIME : PngChunkSingle
	{
		// Token: 0x060003B9 RID: 953 RVA: 0x00013B65 File Offset: 0x00011D65
		public PngChunkTIME(ImageInfo info) : base("tIME", info)
		{
		}

		// Token: 0x060003BA RID: 954 RVA: 0x00013B78 File Offset: 0x00011D78
		public override PngChunk.ChunkOrderingConstraint GetOrderingConstraint()
		{
			return PngChunk.ChunkOrderingConstraint.NONE;
		}

		// Token: 0x060003BB RID: 955 RVA: 0x00013B8C File Offset: 0x00011D8C
		public override ChunkRaw CreateRawChunk()
		{
			ChunkRaw chunkRaw = base.createEmptyChunk(7, true);
			PngHelperInternal.WriteInt2tobytes(this.year, chunkRaw.Data, 0);
			chunkRaw.Data[2] = (byte)this.mon;
			chunkRaw.Data[3] = (byte)this.day;
			chunkRaw.Data[4] = (byte)this.hour;
			chunkRaw.Data[5] = (byte)this.min;
			chunkRaw.Data[6] = (byte)this.sec;
			return chunkRaw;
		}

		// Token: 0x060003BC RID: 956 RVA: 0x00013C08 File Offset: 0x00011E08
		public override void ParseFromRaw(ChunkRaw chunk)
		{
			bool flag = chunk.Length != 7;
			if (flag)
			{
				throw new PngjException("bad chunk " + ((chunk != null) ? chunk.ToString() : null));
			}
			this.year = PngHelperInternal.ReadInt2fromBytes(chunk.Data, 0);
			this.mon = PngHelperInternal.ReadInt1fromByte(chunk.Data, 2);
			this.day = PngHelperInternal.ReadInt1fromByte(chunk.Data, 3);
			this.hour = PngHelperInternal.ReadInt1fromByte(chunk.Data, 4);
			this.min = PngHelperInternal.ReadInt1fromByte(chunk.Data, 5);
			this.sec = PngHelperInternal.ReadInt1fromByte(chunk.Data, 6);
		}

		// Token: 0x060003BD RID: 957 RVA: 0x00013CB0 File Offset: 0x00011EB0
		public override void CloneDataFromRead(PngChunk other)
		{
			PngChunkTIME pngChunkTIME = (PngChunkTIME)other;
			this.year = pngChunkTIME.year;
			this.mon = pngChunkTIME.mon;
			this.day = pngChunkTIME.day;
			this.hour = pngChunkTIME.hour;
			this.min = pngChunkTIME.min;
			this.sec = pngChunkTIME.sec;
		}

		// Token: 0x060003BE RID: 958 RVA: 0x00013D10 File Offset: 0x00011F10
		public void SetNow(int secsAgo)
		{
			DateTime now = DateTime.Now;
			this.year = now.Year;
			this.mon = now.Month;
			this.day = now.Day;
			this.hour = now.Hour;
			this.min = now.Minute;
			this.sec = now.Second;
		}

		// Token: 0x060003BF RID: 959 RVA: 0x00013D72 File Offset: 0x00011F72
		internal void SetYMDHMS(int yearx, int monx, int dayx, int hourx, int minx, int secx)
		{
			this.year = yearx;
			this.mon = monx;
			this.day = dayx;
			this.hour = hourx;
			this.min = minx;
			this.sec = secx;
		}

		// Token: 0x060003C0 RID: 960 RVA: 0x00013DA4 File Offset: 0x00011FA4
		public int[] GetYMDHMS()
		{
			return new int[]
			{
				this.year,
				this.mon,
				this.day,
				this.hour,
				this.min,
				this.sec
			};
		}

		// Token: 0x060003C1 RID: 961 RVA: 0x00013DF4 File Offset: 0x00011FF4
		public string GetAsString()
		{
			return string.Format("%04d/%02d/%02d %02d:%02d:%02d", new object[]
			{
				this.year,
				this.mon,
				this.day,
				this.hour,
				this.min,
				this.sec
			});
		}

		// Token: 0x040001F3 RID: 499
		public const string ID = "tIME";

		// Token: 0x040001F4 RID: 500
		private int year;

		// Token: 0x040001F5 RID: 501
		private int mon;

		// Token: 0x040001F6 RID: 502
		private int day;

		// Token: 0x040001F7 RID: 503
		private int hour;

		// Token: 0x040001F8 RID: 504
		private int min;

		// Token: 0x040001F9 RID: 505
		private int sec;
	}
}
