using System;
using System.IO;
using System.IO.Compression;

namespace Hjg.Pngcs.Zlib
{
	// Token: 0x02000038 RID: 56
	internal class ZlibOutputStreamMs : AZlibOutputStream
	{
		// Token: 0x0600029A RID: 666 RVA: 0x0000FF03 File Offset: 0x0000E103
		public ZlibOutputStreamMs(Stream st, int compressLevel, EDeflateCompressStrategy strat, bool leaveOpen) : base(st, compressLevel, strat, leaveOpen)
		{
		}

		// Token: 0x0600029B RID: 667 RVA: 0x0000FF20 File Offset: 0x0000E120
		public override void WriteByte(byte value)
		{
			bool flag = !this.initdone;
			if (flag)
			{
				this.doInit();
			}
			bool flag2 = this.deflateStream == null;
			if (flag2)
			{
				this.initStream();
			}
			base.WriteByte(value);
			this.adler32.Update(value);
		}

		// Token: 0x0600029C RID: 668 RVA: 0x0000FF70 File Offset: 0x0000E170
		public override void Write(byte[] array, int offset, int count)
		{
			bool flag = count != 0;
			if (flag)
			{
				bool flag2 = !this.initdone;
				if (flag2)
				{
					this.doInit();
				}
				bool flag3 = this.deflateStream == null;
				if (flag3)
				{
					this.initStream();
				}
				this.deflateStream.Write(array, offset, count);
				this.adler32.Update(array, offset, count);
			}
		}

		// Token: 0x0600029D RID: 669 RVA: 0x0000FFD4 File Offset: 0x0000E1D4
		protected override void Dispose(bool disposing)
		{
			bool flag = !this.initdone;
			if (flag)
			{
				this.doInit();
			}
			bool flag2 = !this.closed;
			if (flag2)
			{
				this.closed = true;
				bool flag3 = this.deflateStream != null;
				if (flag3)
				{
					this.deflateStream.Dispose();
				}
				else
				{
					this.rawStream.WriteByte(3);
					this.rawStream.WriteByte(0);
				}
				uint value = this.adler32.GetValue();
				this.rawStream.WriteByte((byte)(value >> 24 & 255U));
				this.rawStream.WriteByte((byte)(value >> 16 & 255U));
				this.rawStream.WriteByte((byte)(value >> 8 & 255U));
				this.rawStream.WriteByte((byte)(value & 255U));
				bool flag4 = !this.leaveOpen;
				if (flag4)
				{
					this.rawStream.Dispose();
				}
			}
		}

		// Token: 0x0600029E RID: 670 RVA: 0x000100CC File Offset: 0x0000E2CC
		private void initStream()
		{
			bool flag = this.deflateStream == null;
			if (flag)
			{
				CompressionLevel compressionLevel = CompressionLevel.Optimal;
				bool flag2 = this.compressLevel >= 1 && this.compressLevel <= 5;
				if (flag2)
				{
					compressionLevel = CompressionLevel.Fastest;
				}
				else
				{
					bool flag3 = this.compressLevel == 0;
					if (flag3)
					{
						compressionLevel = CompressionLevel.NoCompression;
					}
				}
				this.deflateStream = new DeflateStream(this.rawStream, compressionLevel, true);
			}
		}

		// Token: 0x0600029F RID: 671 RVA: 0x00010134 File Offset: 0x0000E334
		private void doInit()
		{
			bool flag = !this.initdone;
			if (flag)
			{
				this.initdone = true;
				int num = 120;
				int num2 = 218;
				bool flag2 = this.compressLevel >= 5 && this.compressLevel <= 6;
				if (flag2)
				{
					num2 = 156;
				}
				else
				{
					bool flag3 = this.compressLevel >= 3 && this.compressLevel <= 4;
					if (flag3)
					{
						num2 = 94;
					}
					else
					{
						bool flag4 = this.compressLevel <= 2;
						if (flag4)
						{
							num2 = 1;
						}
					}
				}
				num2 -= (num * 256 + num2) % 31;
				bool flag5 = num2 < 0;
				if (flag5)
				{
					num2 += 31;
				}
				this.rawStream.WriteByte((byte)num);
				this.rawStream.WriteByte((byte)num2);
			}
		}

		// Token: 0x060002A0 RID: 672 RVA: 0x00010204 File Offset: 0x0000E404
		public override void Flush()
		{
			bool flag = this.deflateStream != null;
			if (flag)
			{
				this.deflateStream.Flush();
			}
		}

		// Token: 0x060002A1 RID: 673 RVA: 0x00010230 File Offset: 0x0000E430
		public override string getImplementationId()
		{
			return "Zlib deflater: .Net CLR 4.5";
		}

		// Token: 0x04000160 RID: 352
		private DeflateStream deflateStream;

		// Token: 0x04000161 RID: 353
		private Adler32 adler32 = new Adler32();

		// Token: 0x04000162 RID: 354
		private bool initdone;

		// Token: 0x04000163 RID: 355
		private bool closed;
	}
}
