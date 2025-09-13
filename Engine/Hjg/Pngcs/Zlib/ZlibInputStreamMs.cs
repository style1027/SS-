using System;
using System.IO;
using System.IO.Compression;

namespace Hjg.Pngcs.Zlib
{
	// Token: 0x02000037 RID: 55
	internal class ZlibInputStreamMs : AZlibInputStream
	{
		// Token: 0x06000293 RID: 659 RVA: 0x0000FC52 File Offset: 0x0000DE52
		public ZlibInputStreamMs(Stream st, bool leaveOpen) : base(st, leaveOpen)
		{
		}

		// Token: 0x06000294 RID: 660 RVA: 0x0000FC60 File Offset: 0x0000DE60
		public override int Read(byte[] array, int offset, int count)
		{
			bool flag = !this.initdone;
			if (flag)
			{
				this.doInit();
			}
			bool flag2 = this.deflateStream == null && count > 0;
			if (flag2)
			{
				this.initStream();
			}
			int num = this.deflateStream.Read(array, offset, count);
			bool flag3 = num < 1 && this.crcread == null;
			if (flag3)
			{
				this.crcread = new byte[4];
				for (int i = 0; i < 4; i++)
				{
					this.crcread[i] = (byte)this.rawStream.ReadByte();
				}
			}
			return num;
		}

		// Token: 0x06000295 RID: 661 RVA: 0x0000FD08 File Offset: 0x0000DF08
		protected override void Dispose(bool disposing)
		{
			bool flag = !this.initdone;
			if (flag)
			{
				this.doInit();
			}
			bool flag2 = this.closed;
			if (!flag2)
			{
				this.closed = true;
				bool flag3 = this.deflateStream != null;
				if (flag3)
				{
					this.deflateStream.Dispose();
				}
				bool flag4 = this.crcread == null;
				if (flag4)
				{
					this.crcread = new byte[4];
					for (int i = 0; i < 4; i++)
					{
						this.crcread[i] = (byte)this.rawStream.ReadByte();
					}
				}
				bool flag5 = !this.leaveOpen;
				if (flag5)
				{
					this.rawStream.Dispose();
				}
			}
		}

		// Token: 0x06000296 RID: 662 RVA: 0x0000FDC4 File Offset: 0x0000DFC4
		private void initStream()
		{
			bool flag = this.deflateStream == null;
			if (flag)
			{
				this.deflateStream = new DeflateStream(this.rawStream, CompressionMode.Decompress, true);
			}
		}

		// Token: 0x06000297 RID: 663 RVA: 0x0000FDF4 File Offset: 0x0000DFF4
		private void doInit()
		{
			bool flag = this.initdone;
			if (!flag)
			{
				this.initdone = true;
				int num = this.rawStream.ReadByte();
				int num2 = this.rawStream.ReadByte();
				bool flag2 = num == -1 || num2 == -1;
				if (!flag2)
				{
					bool flag3 = (num & 15) != 8;
					if (flag3)
					{
						throw new Exception("Bad compression method for ZLIB header: cmf=" + num.ToString());
					}
					this.fdict = ((num2 & 32) != 0);
					bool flag4 = this.fdict;
					if (flag4)
					{
						this.dictid = new byte[4];
						for (int i = 0; i < 4; i++)
						{
							this.dictid[i] = (byte)this.rawStream.ReadByte();
						}
					}
				}
			}
		}

		// Token: 0x06000298 RID: 664 RVA: 0x0000FEC0 File Offset: 0x0000E0C0
		public override void Flush()
		{
			bool flag = this.deflateStream != null;
			if (flag)
			{
				this.deflateStream.Flush();
			}
		}

		// Token: 0x06000299 RID: 665 RVA: 0x0000FEEC File Offset: 0x0000E0EC
		public override string getImplementationId()
		{
			return "Zlib inflater: .Net CLR 4.5";
		}

		// Token: 0x0400015A RID: 346
		private DeflateStream deflateStream;

		// Token: 0x0400015B RID: 347
		private bool initdone;

		// Token: 0x0400015C RID: 348
		private bool closed;

		// Token: 0x0400015D RID: 349
		private bool fdict;

		// Token: 0x0400015E RID: 350
		private byte[] dictid;

		// Token: 0x0400015F RID: 351
		private byte[] crcread;
	}
}
