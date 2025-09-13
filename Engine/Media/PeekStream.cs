using System;
using System.IO;

namespace Engine.Media
{
	// Token: 0x02000107 RID: 263
	internal class PeekStream : Stream
	{
		// Token: 0x17000117 RID: 279
		// (get) Token: 0x060009EB RID: 2539 RVA: 0x000321FC File Offset: 0x000303FC
		public override bool CanRead
		{
			get
			{
				return true;
			}
		}

		// Token: 0x17000118 RID: 280
		// (get) Token: 0x060009EC RID: 2540 RVA: 0x000321FF File Offset: 0x000303FF
		public override bool CanWrite
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000119 RID: 281
		// (get) Token: 0x060009ED RID: 2541 RVA: 0x00032202 File Offset: 0x00030402
		public override bool CanSeek
		{
			get
			{
				return this.m_stream.CanSeek;
			}
		}

		// Token: 0x1700011A RID: 282
		// (get) Token: 0x060009EE RID: 2542 RVA: 0x0003220F File Offset: 0x0003040F
		public override long Length
		{
			get
			{
				return this.m_stream.Length;
			}
		}

		// Token: 0x1700011B RID: 283
		// (get) Token: 0x060009EF RID: 2543 RVA: 0x0003221C File Offset: 0x0003041C
		// (set) Token: 0x060009F0 RID: 2544 RVA: 0x00032248 File Offset: 0x00030448
		public override long Position
		{
			get
			{
				bool canSeek = this.CanSeek;
				if (canSeek)
				{
					return this.m_position;
				}
				throw new NotSupportedException();
			}
			set
			{
				bool canSeek = this.CanSeek;
				if (canSeek)
				{
					this.m_position = value;
					this.m_stream.Position = MathUtils.Max(this.m_position, (long)this.m_end);
					return;
				}
				throw new NotSupportedException();
			}
		}

		// Token: 0x060009F1 RID: 2545 RVA: 0x00032290 File Offset: 0x00030490
		public PeekStream(Stream stream, int peekSize)
		{
			bool flag = stream == null;
			if (flag)
			{
				throw new ArgumentNullException("stream");
			}
			bool flag2 = !stream.CanRead;
			if (flag2)
			{
				throw new ArgumentException("Stream is not readable.");
			}
			bool flag3 = peekSize < 0;
			if (flag3)
			{
				throw new ArgumentOutOfRangeException("peekSize");
			}
			this.m_stream = stream;
			this.m_buffer = new byte[peekSize];
			this.m_end = stream.Read(this.m_buffer, 0, peekSize);
		}

		// Token: 0x060009F2 RID: 2546 RVA: 0x00032310 File Offset: 0x00030510
		public MemoryStream GetInitialBytesStream()
		{
			return new MemoryStream(this.m_buffer, 0, this.m_end, false);
		}

		// Token: 0x060009F3 RID: 2547 RVA: 0x00032338 File Offset: 0x00030538
		public override long Seek(long offset, SeekOrigin origin)
		{
			switch (origin)
			{
			case SeekOrigin.Begin:
				this.Position = offset;
				break;
			case SeekOrigin.Current:
				this.Position += offset;
				break;
			case SeekOrigin.End:
				this.Position = this.Length + offset;
				break;
			default:
				throw new ArgumentException("Invalid origin.", "origin");
			}
			return this.Position;
		}

		// Token: 0x060009F4 RID: 2548 RVA: 0x000323A4 File Offset: 0x000305A4
		public override void SetLength(long value)
		{
			this.m_stream.SetLength(value);
		}

		// Token: 0x060009F5 RID: 2549 RVA: 0x000323B4 File Offset: 0x000305B4
		public override int Read(byte[] buffer, int offset, int count)
		{
			bool flag = buffer == null;
			if (flag)
			{
				throw new ArgumentNullException("buffer");
			}
			bool flag2 = offset < 0;
			if (flag2)
			{
				throw new ArgumentOutOfRangeException("offset");
			}
			bool flag3 = offset + count > buffer.Length;
			if (flag3)
			{
				throw new ArgumentOutOfRangeException("count");
			}
			int num = 0;
			bool flag4 = this.m_position < (long)this.m_end;
			if (flag4)
			{
				int num2 = MathUtils.Min(this.m_end - (int)this.m_position, count);
				Array.Copy(this.m_buffer, (int)this.m_position, buffer, offset, num2);
				this.m_position += (long)num2;
				offset += num2;
				count -= num2;
				num += num2;
			}
			bool flag5 = count > 0;
			if (flag5)
			{
				num += this.m_stream.Read(buffer, offset, count);
				this.m_position += (long)num;
			}
			return num;
		}

		// Token: 0x060009F6 RID: 2550 RVA: 0x0003249C File Offset: 0x0003069C
		public override void Write(byte[] buffer, int offset, int count)
		{
			throw new NotImplementedException();
		}

		// Token: 0x060009F7 RID: 2551 RVA: 0x000324A4 File Offset: 0x000306A4
		public override int ReadByte()
		{
			bool flag = this.m_position < (long)this.m_end;
			int result;
			if (flag)
			{
				byte[] buffer = this.m_buffer;
				long position = this.m_position;
				this.m_position = position + 1L;
				result = buffer[(int)(checked((IntPtr)position))];
			}
			else
			{
				int num = this.m_stream.ReadByte();
				bool flag2 = num >= 0;
				if (flag2)
				{
					this.m_position += 1L;
				}
				result = num;
			}
			return result;
		}

		// Token: 0x060009F8 RID: 2552 RVA: 0x00032512 File Offset: 0x00030712
		public override void Flush()
		{
			this.m_stream.Flush();
		}

		// Token: 0x060009F9 RID: 2553 RVA: 0x00032524 File Offset: 0x00030724
		protected override void Dispose(bool disposing)
		{
			if (disposing)
			{
				this.m_stream.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x040003F4 RID: 1012
		private Stream m_stream;

		// Token: 0x040003F5 RID: 1013
		private byte[] m_buffer;

		// Token: 0x040003F6 RID: 1014
		private long m_position;

		// Token: 0x040003F7 RID: 1015
		private int m_end;
	}
}
