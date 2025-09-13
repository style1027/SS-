using System;
using System.Collections.Generic;
using System.IO;
using Hjg.Pngcs.Chunks;
using Hjg.Pngcs.Zlib;

namespace Hjg.Pngcs
{
	// Token: 0x02000026 RID: 38
	internal class PngIDatChunkInputStream : Stream
	{
		// Token: 0x1700006D RID: 109
		// (get) Token: 0x060001CF RID: 463 RVA: 0x0000C6E9 File Offset: 0x0000A8E9
		// (set) Token: 0x060001D0 RID: 464 RVA: 0x0000C6F1 File Offset: 0x0000A8F1
		public override long Position { get; set; }

		// Token: 0x1700006E RID: 110
		// (get) Token: 0x060001D1 RID: 465 RVA: 0x0000C6FA File Offset: 0x0000A8FA
		public override long Length
		{
			get
			{
				return 0L;
			}
		}

		// Token: 0x1700006F RID: 111
		// (get) Token: 0x060001D2 RID: 466 RVA: 0x0000C6FE File Offset: 0x0000A8FE
		public override bool CanWrite
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000070 RID: 112
		// (get) Token: 0x060001D3 RID: 467 RVA: 0x0000C701 File Offset: 0x0000A901
		public override bool CanRead
		{
			get
			{
				return true;
			}
		}

		// Token: 0x17000071 RID: 113
		// (get) Token: 0x060001D4 RID: 468 RVA: 0x0000C704 File Offset: 0x0000A904
		public override bool CanSeek
		{
			get
			{
				return false;
			}
		}

		// Token: 0x060001D5 RID: 469 RVA: 0x0000C707 File Offset: 0x0000A907
		public override void Write(byte[] buffer, int offset, int count)
		{
		}

		// Token: 0x060001D6 RID: 470 RVA: 0x0000C70A File Offset: 0x0000A90A
		public override void SetLength(long value)
		{
		}

		// Token: 0x060001D7 RID: 471 RVA: 0x0000C710 File Offset: 0x0000A910
		public override long Seek(long offset, SeekOrigin origin)
		{
			return -1L;
		}

		// Token: 0x060001D8 RID: 472 RVA: 0x0000C724 File Offset: 0x0000A924
		public override void Flush()
		{
		}

		// Token: 0x060001D9 RID: 473 RVA: 0x0000C728 File Offset: 0x0000A928
		public PngIDatChunkInputStream(Stream iStream, int lenFirstChunk, long offset_0)
		{
			this.idLastChunk = new byte[4];
			this.toReadThisChunk = 0;
			this.ended = false;
			this.foundChunksInfo = new List<PngIDatChunkInputStream.IdatChunkInfo>();
			this.offset = offset_0;
			this.checkCrc = true;
			this.inputStream = iStream;
			this.crcEngine = new CRC32();
			this.lenLastChunk = lenFirstChunk;
			this.toReadThisChunk = lenFirstChunk;
			Array.Copy(ChunkHelper.b_IDAT, 0, this.idLastChunk, 0, 4);
			this.crcEngine.Update(this.idLastChunk, 0, 4);
			this.foundChunksInfo.Add(new PngIDatChunkInputStream.IdatChunkInfo(this.lenLastChunk, offset_0 - 8L));
			bool flag = this.lenLastChunk == 0;
			if (flag)
			{
				this.EndChunkGoForNext();
			}
		}

		// Token: 0x060001DA RID: 474 RVA: 0x0000C7E9 File Offset: 0x0000A9E9
		protected override void Dispose(bool disposing)
		{
			base.Dispose(disposing);
		}

		// Token: 0x060001DB RID: 475 RVA: 0x0000C7F4 File Offset: 0x0000A9F4
		private void EndChunkGoForNext()
		{
			for (;;)
			{
				int num = PngHelperInternal.ReadInt4(this.inputStream);
				this.offset += 4L;
				bool flag = this.checkCrc;
				if (flag)
				{
					int value = (int)this.crcEngine.GetValue();
					bool flag2 = this.lenLastChunk > 0 && num != value;
					if (flag2)
					{
						break;
					}
					this.crcEngine.Reset();
				}
				this.lenLastChunk = PngHelperInternal.ReadInt4(this.inputStream);
				bool flag3 = this.lenLastChunk < 0;
				if (flag3)
				{
					goto Block_4;
				}
				this.toReadThisChunk = this.lenLastChunk;
				PngHelperInternal.ReadBytes(this.inputStream, this.idLastChunk, 0, 4);
				this.offset += 8L;
				this.ended = !PngCsUtils.arraysEqual4(this.idLastChunk, ChunkHelper.b_IDAT);
				bool flag4 = !this.ended;
				if (flag4)
				{
					this.foundChunksInfo.Add(new PngIDatChunkInputStream.IdatChunkInfo(this.lenLastChunk, this.offset - 8L));
					bool flag5 = this.checkCrc;
					if (flag5)
					{
						this.crcEngine.Update(this.idLastChunk, 0, 4);
					}
				}
				bool flag6 = this.lenLastChunk != 0 || this.ended;
				if (flag6)
				{
					return;
				}
			}
			throw new PngjBadCrcException("error reading idat; offset: " + this.offset.ToString());
			Block_4:
			throw new PngjInputException("invalid len for chunk: " + this.lenLastChunk.ToString());
		}

		// Token: 0x060001DC RID: 476 RVA: 0x0000C97C File Offset: 0x0000AB7C
		public void ForceChunkEnd()
		{
			bool flag = !this.ended;
			if (flag)
			{
				byte[] array = new byte[this.toReadThisChunk];
				PngHelperInternal.ReadBytes(this.inputStream, array, 0, this.toReadThisChunk);
				bool flag2 = this.checkCrc;
				if (flag2)
				{
					this.crcEngine.Update(array, 0, this.toReadThisChunk);
				}
				this.EndChunkGoForNext();
			}
		}

		// Token: 0x060001DD RID: 477 RVA: 0x0000C9E0 File Offset: 0x0000ABE0
		public override int Read(byte[] b, int off, int len_0)
		{
			bool flag = this.ended;
			int result;
			if (flag)
			{
				result = -1;
			}
			else
			{
				bool flag2 = this.toReadThisChunk == 0;
				if (flag2)
				{
					throw new Exception("this should not happen");
				}
				int num = this.inputStream.Read(b, off, (len_0 >= this.toReadThisChunk) ? this.toReadThisChunk : len_0);
				bool flag3 = num == -1;
				if (flag3)
				{
					num = -2;
				}
				bool flag4 = num > 0;
				if (flag4)
				{
					bool flag5 = this.checkCrc;
					if (flag5)
					{
						this.crcEngine.Update(b, off, num);
					}
					this.offset += (long)num;
					this.toReadThisChunk -= num;
				}
				bool flag6 = num >= 0 && this.toReadThisChunk == 0;
				if (flag6)
				{
					this.EndChunkGoForNext();
				}
				result = num;
			}
			return result;
		}

		// Token: 0x060001DE RID: 478 RVA: 0x0000CAB4 File Offset: 0x0000ACB4
		public int Read(byte[] b)
		{
			return this.Read(b, 0, b.Length);
		}

		// Token: 0x060001DF RID: 479 RVA: 0x0000CAD4 File Offset: 0x0000ACD4
		public override int ReadByte()
		{
			byte[] array = new byte[1];
			bool flag = this.Read(array, 0, 1) >= 0;
			int result;
			if (flag)
			{
				result = (int)array[0];
			}
			else
			{
				result = -1;
			}
			return result;
		}

		// Token: 0x060001E0 RID: 480 RVA: 0x0000CB08 File Offset: 0x0000AD08
		public int GetLenLastChunk()
		{
			return this.lenLastChunk;
		}

		// Token: 0x060001E1 RID: 481 RVA: 0x0000CB20 File Offset: 0x0000AD20
		public byte[] GetIdLastChunk()
		{
			return this.idLastChunk;
		}

		// Token: 0x060001E2 RID: 482 RVA: 0x0000CB38 File Offset: 0x0000AD38
		public long GetOffset()
		{
			return this.offset;
		}

		// Token: 0x060001E3 RID: 483 RVA: 0x0000CB50 File Offset: 0x0000AD50
		public bool IsEnded()
		{
			return this.ended;
		}

		// Token: 0x060001E4 RID: 484 RVA: 0x0000CB68 File Offset: 0x0000AD68
		internal void DisableCrcCheck()
		{
			this.checkCrc = false;
		}

		// Token: 0x040000FE RID: 254
		private readonly Stream inputStream;

		// Token: 0x040000FF RID: 255
		private readonly CRC32 crcEngine;

		// Token: 0x04000100 RID: 256
		private bool checkCrc;

		// Token: 0x04000101 RID: 257
		private int lenLastChunk;

		// Token: 0x04000102 RID: 258
		private byte[] idLastChunk;

		// Token: 0x04000103 RID: 259
		private int toReadThisChunk;

		// Token: 0x04000104 RID: 260
		private bool ended;

		// Token: 0x04000105 RID: 261
		private long offset;

		// Token: 0x04000106 RID: 262
		public IList<PngIDatChunkInputStream.IdatChunkInfo> foundChunksInfo;

		// Token: 0x0200016B RID: 363
		public class IdatChunkInfo
		{
			// Token: 0x06000D16 RID: 3350 RVA: 0x000410E0 File Offset: 0x0003F2E0
			public IdatChunkInfo(int len_0, long offset_1)
			{
				this.len = len_0;
				this.offset = offset_1;
			}

			// Token: 0x04000673 RID: 1651
			public readonly int len;

			// Token: 0x04000674 RID: 1652
			public readonly long offset;
		}
	}
}
