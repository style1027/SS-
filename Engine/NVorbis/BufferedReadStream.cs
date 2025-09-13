using System;
using System.IO;
using System.Threading;

namespace NVorbis
{
	// Token: 0x02000002 RID: 2
	internal class BufferedReadStream : Stream
	{
		// Token: 0x17000001 RID: 1
		// (get) Token: 0x06000001 RID: 1 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x06000002 RID: 2 RVA: 0x00002058 File Offset: 0x00000258
		public bool CloseBaseStream { get; set; }

		// Token: 0x17000002 RID: 2
		// (get) Token: 0x06000003 RID: 3 RVA: 0x00002064 File Offset: 0x00000264
		// (set) Token: 0x06000004 RID: 4 RVA: 0x00002081 File Offset: 0x00000281
		public bool MinimalRead
		{
			get
			{
				return this._buffer.MinimalRead;
			}
			set
			{
				this._buffer.MinimalRead = value;
			}
		}

		// Token: 0x17000003 RID: 3
		// (get) Token: 0x06000005 RID: 5 RVA: 0x00002094 File Offset: 0x00000294
		// (set) Token: 0x06000006 RID: 6 RVA: 0x000020B1 File Offset: 0x000002B1
		public int MaxBufferSize
		{
			get
			{
				return this._buffer.MaxSize;
			}
			set
			{
				this.CheckLock();
				this._buffer.MaxSize = value;
			}
		}

		// Token: 0x17000004 RID: 4
		// (get) Token: 0x06000007 RID: 7 RVA: 0x000020C8 File Offset: 0x000002C8
		public long BufferBaseOffset
		{
			get
			{
				return this._buffer.BaseOffset;
			}
		}

		// Token: 0x17000005 RID: 5
		// (get) Token: 0x06000008 RID: 8 RVA: 0x000020D5 File Offset: 0x000002D5
		public int BufferBytesFilled
		{
			get
			{
				return this._buffer.BytesFilled;
			}
		}

		// Token: 0x17000006 RID: 6
		// (get) Token: 0x06000009 RID: 9 RVA: 0x000020E2 File Offset: 0x000002E2
		public override bool CanRead
		{
			get
			{
				return true;
			}
		}

		// Token: 0x17000007 RID: 7
		// (get) Token: 0x0600000A RID: 10 RVA: 0x000020E5 File Offset: 0x000002E5
		public override bool CanSeek
		{
			get
			{
				return true;
			}
		}

		// Token: 0x17000008 RID: 8
		// (get) Token: 0x0600000B RID: 11 RVA: 0x000020E8 File Offset: 0x000002E8
		public override bool CanWrite
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000009 RID: 9
		// (get) Token: 0x0600000C RID: 12 RVA: 0x000020EB File Offset: 0x000002EB
		public override long Length
		{
			get
			{
				return this._baseStream.Length;
			}
		}

		// Token: 0x1700000A RID: 10
		// (get) Token: 0x0600000D RID: 13 RVA: 0x000020F8 File Offset: 0x000002F8
		// (set) Token: 0x0600000E RID: 14 RVA: 0x00002110 File Offset: 0x00000310
		public override long Position
		{
			get
			{
				return this._readPosition;
			}
			set
			{
				this.Seek(value, SeekOrigin.Begin);
			}
		}

		// Token: 0x0600000F RID: 15 RVA: 0x0000211C File Offset: 0x0000031C
		public BufferedReadStream(Stream baseStream) : this(baseStream, 32768, 262144, false)
		{
		}

		// Token: 0x06000010 RID: 16 RVA: 0x00002132 File Offset: 0x00000332
		public BufferedReadStream(Stream baseStream, bool minimalRead) : this(baseStream, 32768, 262144, minimalRead)
		{
		}

		// Token: 0x06000011 RID: 17 RVA: 0x00002148 File Offset: 0x00000348
		public BufferedReadStream(Stream baseStream, int initialSize, int maxSize) : this(baseStream, initialSize, maxSize, false)
		{
		}

		// Token: 0x06000012 RID: 18 RVA: 0x00002158 File Offset: 0x00000358
		public BufferedReadStream(Stream baseStream, int initialSize, int maxBufferSize, bool minimalRead)
		{
			bool flag = baseStream == null;
			if (flag)
			{
				throw new ArgumentNullException("baseStream");
			}
			bool flag2 = !baseStream.CanRead;
			if (flag2)
			{
				throw new ArgumentException("baseStream");
			}
			bool flag3 = maxBufferSize < 1;
			if (flag3)
			{
				maxBufferSize = 1;
			}
			bool flag4 = initialSize < 1;
			if (flag4)
			{
				initialSize = 1;
			}
			bool flag5 = initialSize > maxBufferSize;
			if (flag5)
			{
				initialSize = maxBufferSize;
			}
			this._baseStream = baseStream;
			this._buffer = new StreamReadBuffer(baseStream, initialSize, maxBufferSize, minimalRead);
			this._buffer.MaxSize = maxBufferSize;
			this._buffer.MinimalRead = minimalRead;
		}

		// Token: 0x06000013 RID: 19 RVA: 0x00002200 File Offset: 0x00000400
		protected override void Dispose(bool disposing)
		{
			base.Dispose(disposing);
			if (disposing)
			{
				bool flag = this._buffer != null;
				if (flag)
				{
					this._buffer.Dispose();
					this._buffer = null;
				}
				bool closeBaseStream = this.CloseBaseStream;
				if (closeBaseStream)
				{
					this._baseStream.Flush();
					this._baseStream.Dispose();
				}
			}
		}

		// Token: 0x06000014 RID: 20 RVA: 0x00002264 File Offset: 0x00000464
		public void TakeLock()
		{
			Monitor.Enter(this._localLock);
			int num = this._lockCount + 1;
			this._lockCount = num;
			bool flag = num == 1;
			if (flag)
			{
				this._owningThreadId = Environment.CurrentManagedThreadId;
			}
		}

		// Token: 0x06000015 RID: 21 RVA: 0x000022A4 File Offset: 0x000004A4
		private void CheckLock()
		{
			bool flag = this._owningThreadId != Environment.CurrentManagedThreadId;
			if (flag)
			{
				throw new SynchronizationLockException();
			}
		}

		// Token: 0x06000016 RID: 22 RVA: 0x000022D0 File Offset: 0x000004D0
		public void ReleaseLock()
		{
			this.CheckLock();
			int num = this._lockCount - 1;
			this._lockCount = num;
			bool flag = num == 0;
			if (flag)
			{
				this._owningThreadId = int.MaxValue;
			}
			Monitor.Exit(this._localLock);
		}

		// Token: 0x06000017 RID: 23 RVA: 0x00002316 File Offset: 0x00000516
		public void Discard(int bytes)
		{
			this.CheckLock();
			this._buffer.DiscardThrough(this._buffer.BaseOffset + (long)bytes);
		}

		// Token: 0x06000018 RID: 24 RVA: 0x0000233A File Offset: 0x0000053A
		public void DiscardThrough(long offset)
		{
			this.CheckLock();
			this._buffer.DiscardThrough(offset);
		}

		// Token: 0x06000019 RID: 25 RVA: 0x00002351 File Offset: 0x00000551
		public override void Flush()
		{
		}

		// Token: 0x0600001A RID: 26 RVA: 0x00002354 File Offset: 0x00000554
		public override int ReadByte()
		{
			this.CheckLock();
			int num = this._buffer.ReadByte(this.Position);
			bool flag = num > -1;
			if (flag)
			{
				this.Seek(1L, SeekOrigin.Current);
			}
			return num;
		}

		// Token: 0x0600001B RID: 27 RVA: 0x00002394 File Offset: 0x00000594
		public override int Read(byte[] buffer, int offset, int count)
		{
			this.CheckLock();
			int num = this._buffer.Read(this.Position, buffer, offset, count);
			this.Seek((long)num, SeekOrigin.Current);
			return num;
		}

		// Token: 0x0600001C RID: 28 RVA: 0x000023D0 File Offset: 0x000005D0
		public override long Seek(long offset, SeekOrigin origin)
		{
			this.CheckLock();
			if (origin != SeekOrigin.Current)
			{
				if (origin == SeekOrigin.End)
				{
					offset += this._baseStream.Length;
				}
			}
			else
			{
				offset += this.Position;
			}
			bool flag = !this._baseStream.CanSeek;
			if (flag)
			{
				bool flag2 = offset < this._buffer.BaseOffset;
				if (flag2)
				{
					throw new InvalidOperationException("Cannot seek to before the start of the buffer!");
				}
				bool flag3 = offset >= this._buffer.BufferEndOffset;
				if (flag3)
				{
					throw new InvalidOperationException("Cannot seek to beyond the end of the buffer!  Discard some bytes.");
				}
			}
			return this._readPosition = offset;
		}

		// Token: 0x0600001D RID: 29 RVA: 0x00002479 File Offset: 0x00000679
		public override void SetLength(long value)
		{
			throw new NotSupportedException();
		}

		// Token: 0x0600001E RID: 30 RVA: 0x00002481 File Offset: 0x00000681
		public override void Write(byte[] buffer, int offset, int count)
		{
			throw new NotSupportedException();
		}

		// Token: 0x04000001 RID: 1
		private const int DEFAULT_INITIAL_SIZE = 32768;

		// Token: 0x04000002 RID: 2
		private const int DEFAULT_MAX_SIZE = 262144;

		// Token: 0x04000003 RID: 3
		private Stream _baseStream;

		// Token: 0x04000004 RID: 4
		private StreamReadBuffer _buffer;

		// Token: 0x04000005 RID: 5
		private long _readPosition;

		// Token: 0x04000006 RID: 6
		private object _localLock = new object();

		// Token: 0x04000007 RID: 7
		private int _owningThreadId;

		// Token: 0x04000008 RID: 8
		private int _lockCount;
	}
}
