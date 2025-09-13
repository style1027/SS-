using System;
using System.IO;

namespace Hjg.Pngcs.Zlib
{
	// Token: 0x02000033 RID: 51
	internal abstract class AZlibOutputStream : Stream
	{
		// Token: 0x17000085 RID: 133
		// (get) Token: 0x0600027F RID: 639 RVA: 0x0000FA8C File Offset: 0x0000DC8C
		public override bool CanSeek
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000086 RID: 134
		// (get) Token: 0x06000280 RID: 640 RVA: 0x0000FA8F File Offset: 0x0000DC8F
		// (set) Token: 0x06000281 RID: 641 RVA: 0x0000FA97 File Offset: 0x0000DC97
		public override long Position
		{
			get
			{
				throw new NotImplementedException();
			}
			set
			{
				throw new NotImplementedException();
			}
		}

		// Token: 0x17000087 RID: 135
		// (get) Token: 0x06000282 RID: 642 RVA: 0x0000FA9F File Offset: 0x0000DC9F
		public override long Length
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		// Token: 0x17000088 RID: 136
		// (get) Token: 0x06000283 RID: 643 RVA: 0x0000FAA7 File Offset: 0x0000DCA7
		public override bool CanRead
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000089 RID: 137
		// (get) Token: 0x06000284 RID: 644 RVA: 0x0000FAAA File Offset: 0x0000DCAA
		public override bool CanWrite
		{
			get
			{
				return true;
			}
		}

		// Token: 0x1700008A RID: 138
		// (get) Token: 0x06000285 RID: 645 RVA: 0x0000FAAD File Offset: 0x0000DCAD
		public override bool CanTimeout
		{
			get
			{
				return false;
			}
		}

		// Token: 0x06000286 RID: 646 RVA: 0x0000FAB0 File Offset: 0x0000DCB0
		public AZlibOutputStream(Stream st, int compressLevel, EDeflateCompressStrategy strat, bool leaveOpen)
		{
			this.rawStream = st;
			this.leaveOpen = leaveOpen;
			this.strategy = strat;
			this.compressLevel = compressLevel;
		}

		// Token: 0x06000287 RID: 647 RVA: 0x0000FAD7 File Offset: 0x0000DCD7
		public override void SetLength(long value)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06000288 RID: 648 RVA: 0x0000FADF File Offset: 0x0000DCDF
		public override long Seek(long offset, SeekOrigin origin)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06000289 RID: 649 RVA: 0x0000FAE7 File Offset: 0x0000DCE7
		public override int Read(byte[] buffer, int offset, int count)
		{
			throw new NotImplementedException();
		}

		// Token: 0x0600028A RID: 650
		public abstract string getImplementationId();

		// Token: 0x04000148 RID: 328
		protected readonly Stream rawStream;

		// Token: 0x04000149 RID: 329
		protected readonly bool leaveOpen;

		// Token: 0x0400014A RID: 330
		protected int compressLevel;

		// Token: 0x0400014B RID: 331
		protected EDeflateCompressStrategy strategy;
	}
}
