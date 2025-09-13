using System;
using System.IO;
using Hjg.Pngcs.Zlib;

namespace Hjg.Pngcs.Chunks
{
	// Token: 0x02000041 RID: 65
	internal class ChunkRaw
	{
		// Token: 0x060002C8 RID: 712 RVA: 0x00010938 File Offset: 0x0000EB38
		internal ChunkRaw(int length, byte[] idbytes, bool alloc)
		{
			this.IdBytes = new byte[4];
			this.Data = null;
			this.crcval = 0;
			this.Length = length;
			Array.Copy(idbytes, 0, this.IdBytes, 0, 4);
			if (alloc)
			{
				this.AllocData();
			}
		}

		// Token: 0x060002C9 RID: 713 RVA: 0x0001098C File Offset: 0x0000EB8C
		private int ComputeCrc()
		{
			CRC32 cRC = PngHelperInternal.GetCRC();
			cRC.Reset();
			cRC.Update(this.IdBytes, 0, 4);
			bool flag = this.Length > 0;
			if (flag)
			{
				cRC.Update(this.Data, 0, this.Length);
			}
			return (int)cRC.GetValue();
		}

		// Token: 0x060002CA RID: 714 RVA: 0x000109E4 File Offset: 0x0000EBE4
		internal void WriteChunk(Stream os)
		{
			bool flag = this.IdBytes.Length != 4;
			if (flag)
			{
				throw new PngjOutputException("bad chunkid [" + ChunkHelper.ToString(this.IdBytes) + "]");
			}
			this.crcval = this.ComputeCrc();
			PngHelperInternal.WriteInt4(os, this.Length);
			PngHelperInternal.WriteBytes(os, this.IdBytes);
			bool flag2 = this.Length > 0;
			if (flag2)
			{
				PngHelperInternal.WriteBytes(os, this.Data, 0, this.Length);
			}
			PngHelperInternal.WriteInt4(os, this.crcval);
		}

		// Token: 0x060002CB RID: 715 RVA: 0x00010A7C File Offset: 0x0000EC7C
		internal int ReadChunkData(Stream stream, bool checkCrc)
		{
			PngHelperInternal.ReadBytes(stream, this.Data, 0, this.Length);
			this.crcval = PngHelperInternal.ReadInt4(stream);
			if (checkCrc)
			{
				int num = this.ComputeCrc();
				bool flag = num != this.crcval;
				if (flag)
				{
					throw new PngjBadCrcException(string.Concat(new string[]
					{
						"crc invalid for chunk ",
						this.ToString(),
						" calc=",
						num.ToString(),
						" read=",
						this.crcval.ToString()
					}));
				}
			}
			return this.Length + 4;
		}

		// Token: 0x060002CC RID: 716 RVA: 0x00010B20 File Offset: 0x0000ED20
		internal MemoryStream GetAsByteStream()
		{
			return new MemoryStream(this.Data);
		}

		// Token: 0x060002CD RID: 717 RVA: 0x00010B40 File Offset: 0x0000ED40
		private void AllocData()
		{
			bool flag = this.Data == null || this.Data.Length < this.Length;
			if (flag)
			{
				this.Data = new byte[this.Length];
			}
		}

		// Token: 0x060002CE RID: 718 RVA: 0x00010B80 File Offset: 0x0000ED80
		public override string ToString()
		{
			return "chunkid=" + ChunkHelper.ToString(this.IdBytes) + " len=" + this.Length.ToString();
		}

		// Token: 0x0400018C RID: 396
		public readonly int Length;

		// Token: 0x0400018D RID: 397
		public readonly byte[] IdBytes;

		// Token: 0x0400018E RID: 398
		public byte[] Data;

		// Token: 0x0400018F RID: 399
		private int crcval;
	}
}
