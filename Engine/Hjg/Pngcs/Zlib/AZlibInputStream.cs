using System;
using System.IO;

namespace Hjg.Pngcs.Zlib
{
	// Token: 0x02000032 RID: 50
	internal abstract class AZlibInputStream : Stream
	{
		// Token: 0x1700007F RID: 127
		// (get) Token: 0x06000273 RID: 627 RVA: 0x0000FA38 File Offset: 0x0000DC38
		public override bool CanRead
		{
			get
			{
				return true;
			}
		}

		// Token: 0x17000080 RID: 128
		// (get) Token: 0x06000274 RID: 628 RVA: 0x0000FA3B File Offset: 0x0000DC3B
		public override bool CanWrite
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000081 RID: 129
		// (get) Token: 0x06000275 RID: 629 RVA: 0x0000FA3E File Offset: 0x0000DC3E
		public override bool CanSeek
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000082 RID: 130
		// (get) Token: 0x06000276 RID: 630 RVA: 0x0000FA41 File Offset: 0x0000DC41
		// (set) Token: 0x06000277 RID: 631 RVA: 0x0000FA49 File Offset: 0x0000DC49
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

		// Token: 0x17000083 RID: 131
		// (get) Token: 0x06000278 RID: 632 RVA: 0x0000FA51 File Offset: 0x0000DC51
		public override long Length
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		// Token: 0x17000084 RID: 132
		// (get) Token: 0x06000279 RID: 633 RVA: 0x0000FA59 File Offset: 0x0000DC59
		public override bool CanTimeout
		{
			get
			{
				return false;
			}
		}

		// Token: 0x0600027A RID: 634 RVA: 0x0000FA5C File Offset: 0x0000DC5C
		public AZlibInputStream(Stream st, bool leaveOpen)
		{
			this.rawStream = st;
			this.leaveOpen = leaveOpen;
		}

		// Token: 0x0600027B RID: 635 RVA: 0x0000FA74 File Offset: 0x0000DC74
		public override void SetLength(long value)
		{
			throw new NotImplementedException();
		}

		// Token: 0x0600027C RID: 636 RVA: 0x0000FA7C File Offset: 0x0000DC7C
		public override long Seek(long offset, SeekOrigin origin)
		{
			throw new NotImplementedException();
		}

		// Token: 0x0600027D RID: 637 RVA: 0x0000FA84 File Offset: 0x0000DC84
		public override void Write(byte[] buffer, int offset, int count)
		{
			throw new NotImplementedException();
		}

		// Token: 0x0600027E RID: 638
		public abstract string getImplementationId();

		// Token: 0x04000146 RID: 326
		protected readonly Stream rawStream;

		// Token: 0x04000147 RID: 327
		protected readonly bool leaveOpen;
	}
}
