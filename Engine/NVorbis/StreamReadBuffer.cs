using System;
using System.Collections.Generic;
using System.IO;

namespace NVorbis
{
	// Token: 0x0200000D RID: 13
	internal class StreamReadBuffer : IDisposable
	{
		// Token: 0x17000029 RID: 41
		// (get) Token: 0x06000082 RID: 130 RVA: 0x00004718 File Offset: 0x00002918
		// (set) Token: 0x06000083 RID: 131 RVA: 0x00004730 File Offset: 0x00002930
		public bool MinimalRead
		{
			get
			{
				return this._minimalRead;
			}
			set
			{
				this._minimalRead = value;
			}
		}

		// Token: 0x1700002A RID: 42
		// (get) Token: 0x06000084 RID: 132 RVA: 0x0000473C File Offset: 0x0000293C
		// (set) Token: 0x06000085 RID: 133 RVA: 0x00004754 File Offset: 0x00002954
		public int MaxSize
		{
			get
			{
				return this._maxSize;
			}
			set
			{
				bool flag = value < 1;
				if (flag)
				{
					throw new ArgumentOutOfRangeException("Must be greater than zero.");
				}
				int num = 1 << (int)Math.Ceiling(Math.Log((double)value, 2.0));
				bool flag2 = num < this._end;
				if (flag2)
				{
					bool flag3 = num < this._end - this._discardCount;
					if (flag3)
					{
						throw new ArgumentOutOfRangeException("Must be greater than or equal to the number of bytes currently buffered.");
					}
					this.CommitDiscard();
					byte[] array = new byte[num];
					Buffer.BlockCopy(this._data, 0, array, 0, this._end);
					this._data = array;
				}
				this._maxSize = num;
			}
		}

		// Token: 0x1700002B RID: 43
		// (get) Token: 0x06000086 RID: 134 RVA: 0x000047F4 File Offset: 0x000029F4
		public long BaseOffset
		{
			get
			{
				return this._baseOffset + (long)this._discardCount;
			}
		}

		// Token: 0x1700002C RID: 44
		// (get) Token: 0x06000087 RID: 135 RVA: 0x00004804 File Offset: 0x00002A04
		public int BytesFilled
		{
			get
			{
				return this._end - this._discardCount;
			}
		}

		// Token: 0x1700002D RID: 45
		// (get) Token: 0x06000088 RID: 136 RVA: 0x00004813 File Offset: 0x00002A13
		public int Length
		{
			get
			{
				return this._data.Length;
			}
		}

		// Token: 0x1700002E RID: 46
		// (get) Token: 0x06000089 RID: 137 RVA: 0x00004820 File Offset: 0x00002A20
		internal long BufferEndOffset
		{
			get
			{
				bool flag = this._end - this._discardCount > 0;
				long result;
				if (flag)
				{
					result = this._baseOffset + (long)this._discardCount + (long)this._maxSize;
				}
				else
				{
					result = this._wrapper.Source.Length;
				}
				return result;
			}
		}

		// Token: 0x0600008A RID: 138 RVA: 0x00004870 File Offset: 0x00002A70
		internal StreamReadBuffer(Stream source, int initialSize, int maxSize, bool minimalRead)
		{
			StreamReadBuffer.StreamWrapper value;
			bool flag = !StreamReadBuffer._lockObjects.TryGetValue(source, out value);
			if (flag)
			{
				StreamReadBuffer._lockObjects.Add(source, new StreamReadBuffer.StreamWrapper
				{
					Source = source
				});
				value = StreamReadBuffer._lockObjects[source];
				bool canSeek = source.CanSeek;
				if (canSeek)
				{
					value.EofOffset = source.Length;
				}
			}
			else
			{
				value.RefCount++;
			}
			initialSize = 2 << (int)Math.Log((double)(initialSize - 1), 2.0);
			maxSize = 1 << (int)Math.Log((double)maxSize, 2.0);
			this._wrapper = value;
			this._data = new byte[initialSize];
			this._maxSize = maxSize;
			this._minimalRead = minimalRead;
			this._savedBuffers = new List<StreamReadBuffer.SavedBuffer>();
		}

		// Token: 0x0600008B RID: 139 RVA: 0x00004948 File Offset: 0x00002B48
		public void Dispose()
		{
			StreamReadBuffer.StreamWrapper wrapper = this._wrapper;
			int num = wrapper.RefCount - 1;
			wrapper.RefCount = num;
			bool flag = num == 0;
			if (flag)
			{
				StreamReadBuffer._lockObjects.Remove(this._wrapper.Source);
			}
		}

		// Token: 0x0600008C RID: 140 RVA: 0x0000498C File Offset: 0x00002B8C
		public int Read(long offset, byte[] buffer, int index, int count)
		{
			bool flag = offset < 0L;
			if (flag)
			{
				throw new ArgumentOutOfRangeException("offset");
			}
			bool flag2 = buffer == null;
			if (flag2)
			{
				throw new ArgumentNullException("buffer");
			}
			bool flag3 = index < 0 || index + count > buffer.Length;
			if (flag3)
			{
				throw new ArgumentOutOfRangeException("index");
			}
			bool flag4 = count < 0;
			if (flag4)
			{
				throw new ArgumentOutOfRangeException("count");
			}
			bool flag5 = offset >= this._wrapper.EofOffset;
			int result;
			if (flag5)
			{
				result = 0;
			}
			else
			{
				int srcOffset = this.EnsureAvailable(offset, ref count, false);
				Buffer.BlockCopy(this._data, srcOffset, buffer, index, count);
				result = count;
			}
			return result;
		}

		// Token: 0x0600008D RID: 141 RVA: 0x00004A3C File Offset: 0x00002C3C
		internal int ReadByte(long offset)
		{
			bool flag = offset < 0L;
			if (flag)
			{
				throw new ArgumentOutOfRangeException("offset");
			}
			bool flag2 = offset >= this._wrapper.EofOffset;
			int result;
			if (flag2)
			{
				result = -1;
			}
			else
			{
				int count = 1;
				int num = this.EnsureAvailable(offset, ref count, false);
				bool flag3 = count == 1;
				if (flag3)
				{
					result = (int)this._data[num];
				}
				else
				{
					result = -1;
				}
			}
			return result;
		}

		// Token: 0x0600008E RID: 142 RVA: 0x00004AA8 File Offset: 0x00002CA8
		private int EnsureAvailable(long offset, ref int count, bool isRecursion)
		{
			bool flag = offset >= this._baseOffset && offset + (long)count < this._baseOffset + (long)this._end;
			int result;
			if (flag)
			{
				result = (int)(offset - this._baseOffset);
			}
			else
			{
				bool flag2 = count > this._maxSize;
				if (flag2)
				{
					throw new InvalidOperationException("Not enough room in the buffer!  Increase the maximum size and try again.");
				}
				this._versionCounter += 1L;
				bool flag3 = !isRecursion;
				if (flag3)
				{
					for (int i = 0; i < this._savedBuffers.Count; i++)
					{
						long num = this._savedBuffers[i].BaseOffset - offset;
						bool flag4 = (num < 0L && (long)this._savedBuffers[i].End + num > 0L) || (num > 0L && (long)count - num > 0L);
						if (flag4)
						{
							this.SwapBuffers(this._savedBuffers[i]);
							return this.EnsureAvailable(offset, ref count, true);
						}
					}
				}
				while (this._savedBuffers.Count > 0 && this._savedBuffers[0].VersionSaved + 25L < this._versionCounter)
				{
					this._savedBuffers[0].Buffer = null;
					this._savedBuffers.RemoveAt(0);
				}
				bool flag5 = offset < this._baseOffset && !this._wrapper.Source.CanSeek;
				if (flag5)
				{
					throw new InvalidOperationException("Cannot seek before buffer on forward-only streams!");
				}
				int readStart;
				int readEnd;
				this.CalcBuffer(offset, count, out readStart, out readEnd);
				count = this.FillBuffer(offset, count, readStart, readEnd);
				result = (int)(offset - this._baseOffset);
			}
			return result;
		}

		// Token: 0x0600008F RID: 143 RVA: 0x00004C70 File Offset: 0x00002E70
		private void SaveBuffer()
		{
			this._savedBuffers.Add(new StreamReadBuffer.SavedBuffer
			{
				Buffer = this._data,
				BaseOffset = this._baseOffset,
				End = this._end,
				DiscardCount = this._discardCount,
				VersionSaved = this._versionCounter
			});
			this._data = null;
			this._end = 0;
			this._discardCount = 0;
		}

		// Token: 0x06000090 RID: 144 RVA: 0x00004CE0 File Offset: 0x00002EE0
		private void CreateNewBuffer(long offset, int count)
		{
			this.SaveBuffer();
			this._data = new byte[Math.Min(2 << (int)Math.Log((double)(count - 1), 2.0), this._maxSize)];
			this._baseOffset = offset;
		}

		// Token: 0x06000091 RID: 145 RVA: 0x00004D20 File Offset: 0x00002F20
		private void SwapBuffers(StreamReadBuffer.SavedBuffer savedBuffer)
		{
			this._savedBuffers.Remove(savedBuffer);
			this.SaveBuffer();
			this._data = savedBuffer.Buffer;
			this._baseOffset = savedBuffer.BaseOffset;
			this._end = savedBuffer.End;
			this._discardCount = savedBuffer.DiscardCount;
		}

		// Token: 0x06000092 RID: 146 RVA: 0x00004D74 File Offset: 0x00002F74
		private void CalcBuffer(long offset, int count, out int readStart, out int readEnd)
		{
			readStart = 0;
			readEnd = 0;
			bool flag = offset < this._baseOffset;
			if (flag)
			{
				bool flag2 = offset + (long)this._maxSize <= this._baseOffset;
				if (flag2)
				{
					bool flag3 = this._baseOffset - (offset + (long)this._maxSize) > (long)this._maxSize;
					if (flag3)
					{
						this.CreateNewBuffer(offset, count);
					}
					else
					{
						this.EnsureBufferSize(count, false, 0);
					}
					this._baseOffset = offset;
					readEnd = count;
				}
				else
				{
					readEnd = (int)(offset - this._baseOffset);
					this.EnsureBufferSize(Math.Min((int)(offset + (long)this._maxSize - this._baseOffset), this._end) - readEnd, true, readEnd);
					readEnd = (int)(offset - this._baseOffset) - readEnd;
				}
			}
			else
			{
				bool flag4 = offset >= this._baseOffset + (long)this._maxSize;
				if (flag4)
				{
					bool flag5 = offset - (this._baseOffset + (long)this._maxSize) > (long)this._maxSize;
					if (flag5)
					{
						this.CreateNewBuffer(offset, count);
					}
					else
					{
						this.EnsureBufferSize(count, false, 0);
					}
					this._baseOffset = offset;
					readEnd = count;
				}
				else
				{
					readEnd = (int)(offset + (long)count - this._baseOffset);
					int num = Math.Max(readEnd - this._maxSize, 0);
					this.EnsureBufferSize(readEnd - num, true, num);
					readStart = this._end;
					readEnd = (int)(offset + (long)count - this._baseOffset);
				}
			}
		}

		// Token: 0x06000093 RID: 147 RVA: 0x00004EF0 File Offset: 0x000030F0
		private void EnsureBufferSize(int reqSize, bool copyContents, int copyOffset)
		{
			byte[] array = this._data;
			bool flag = reqSize > this._data.Length;
			if (flag)
			{
				bool flag2 = reqSize > this._maxSize;
				if (flag2)
				{
					bool flag3 = !this._wrapper.Source.CanSeek && reqSize - this._discardCount > this._maxSize;
					if (flag3)
					{
						throw new InvalidOperationException("Not enough room in the buffer!  Increase the maximum size and try again.");
					}
					int num = reqSize - this._maxSize;
					copyOffset += num;
					reqSize = this._maxSize;
				}
				else
				{
					int num2;
					for (num2 = this._data.Length; num2 < reqSize; num2 *= 2)
					{
					}
					reqSize = num2;
				}
				bool flag4 = reqSize > this._data.Length;
				if (flag4)
				{
					array = new byte[reqSize];
				}
			}
			if (copyContents)
			{
				bool flag5 = (copyOffset > 0 && copyOffset < this._end) || (copyOffset == 0 && array != this._data);
				if (flag5)
				{
					Buffer.BlockCopy(this._data, copyOffset, array, 0, this._end - copyOffset);
					bool flag6 = (this._discardCount -= copyOffset) < 0;
					if (flag6)
					{
						this._discardCount = 0;
					}
				}
				else
				{
					bool flag7 = copyOffset < 0 && -copyOffset < this._end;
					if (flag7)
					{
						bool flag8 = array != this._data || this._end <= -copyOffset;
						if (flag8)
						{
							Buffer.BlockCopy(this._data, 0, array, -copyOffset, Math.Max(this._end, Math.Min(this._end, this._data.Length + copyOffset)));
						}
						else
						{
							this._end = copyOffset;
						}
						this._discardCount = 0;
					}
					else
					{
						this._end = copyOffset;
						this._discardCount = 0;
					}
				}
				this._baseOffset += (long)copyOffset;
				this._end -= copyOffset;
				bool flag9 = this._end > array.Length;
				if (flag9)
				{
					this._end = array.Length;
				}
			}
			else
			{
				this._discardCount = 0;
				this._end = 0;
			}
			this._data = array;
		}

		// Token: 0x06000094 RID: 148 RVA: 0x00005110 File Offset: 0x00003310
		private int FillBuffer(long offset, int count, int readStart, int readEnd)
		{
			long readOffset = this._baseOffset + (long)readStart;
			int readCount = readEnd - readStart;
			object lockObject = this._wrapper.LockObject;
			int result;
			lock (lockObject)
			{
				readCount = this.PrepareStreamForRead(readCount, readOffset);
				this.ReadStream(readStart, readCount, readOffset);
				bool flag2 = this._end >= readStart + readCount;
				if (flag2)
				{
					bool minimalRead = this._minimalRead;
					if (minimalRead)
					{
						result = count;
					}
					else
					{
						bool flag3 = this._end >= this._data.Length;
						if (flag3)
						{
							result = count;
						}
						else
						{
							readCount = this._data.Length - this._end;
							readCount = this.PrepareStreamForRead(readCount, this._baseOffset + (long)this._end);
							this._end += this._wrapper.Source.Read(this._data, this._end, readCount);
							result = count;
						}
					}
				}
				else
				{
					count = Math.Max(0, (int)(this._baseOffset + (long)this._end - offset));
					result = count;
				}
			}
			return result;
		}

		// Token: 0x06000095 RID: 149 RVA: 0x00005234 File Offset: 0x00003434
		private int PrepareStreamForRead(int readCount, long readOffset)
		{
			bool flag = readCount > 0 && this._wrapper.Source.Position != readOffset;
			if (flag)
			{
				bool flag2 = readOffset < this._wrapper.EofOffset;
				if (flag2)
				{
					bool canSeek = this._wrapper.Source.CanSeek;
					if (canSeek)
					{
						this._wrapper.Source.Position = readOffset;
					}
					else
					{
						long num = readOffset - this._wrapper.Source.Position;
						bool flag3 = num < 0L;
						if (flag3)
						{
							readCount = 0;
						}
						else
						{
							while ((num -= 1L) >= 0L)
							{
								bool flag4 = this._wrapper.Source.ReadByte() == -1;
								if (flag4)
								{
									this._wrapper.EofOffset = this._wrapper.Source.Position;
									readCount = 0;
									break;
								}
							}
						}
					}
				}
				else
				{
					readCount = 0;
				}
			}
			return readCount;
		}

		// Token: 0x06000096 RID: 150 RVA: 0x00005334 File Offset: 0x00003534
		private void ReadStream(int readStart, int readCount, long readOffset)
		{
			while (readCount > 0 && readOffset < this._wrapper.EofOffset)
			{
				int num = this._wrapper.Source.Read(this._data, readStart, readCount);
				bool flag = num == 0;
				if (flag)
				{
					break;
				}
				readStart += num;
				readOffset += (long)num;
				readCount -= num;
			}
			bool flag2 = readStart > this._end;
			if (flag2)
			{
				this._end = readStart;
			}
		}

		// Token: 0x06000097 RID: 151 RVA: 0x000053AC File Offset: 0x000035AC
		public void DiscardThrough(long offset)
		{
			int val = (int)(offset - this._baseOffset);
			this._discardCount = Math.Max(val, this._discardCount);
			bool flag = this._discardCount >= this._data.Length;
			if (flag)
			{
				this.CommitDiscard();
			}
		}

		// Token: 0x06000098 RID: 152 RVA: 0x000053F8 File Offset: 0x000035F8
		private void CommitDiscard()
		{
			bool flag = this._discardCount >= this._data.Length || this._discardCount >= this._end;
			if (flag)
			{
				this._baseOffset += (long)this._discardCount;
				this._end = 0;
			}
			else
			{
				Buffer.BlockCopy(this._data, this._discardCount, this._data, 0, this._end - this._discardCount);
				this._baseOffset += (long)this._discardCount;
				this._end -= this._discardCount;
			}
			this._discardCount = 0;
		}

		// Token: 0x0400002E RID: 46
		private static Dictionary<Stream, StreamReadBuffer.StreamWrapper> _lockObjects = new Dictionary<Stream, StreamReadBuffer.StreamWrapper>();

		// Token: 0x0400002F RID: 47
		private StreamReadBuffer.StreamWrapper _wrapper;

		// Token: 0x04000030 RID: 48
		private int _maxSize;

		// Token: 0x04000031 RID: 49
		private byte[] _data;

		// Token: 0x04000032 RID: 50
		private long _baseOffset;

		// Token: 0x04000033 RID: 51
		private int _end;

		// Token: 0x04000034 RID: 52
		private int _discardCount;

		// Token: 0x04000035 RID: 53
		private bool _minimalRead;

		// Token: 0x04000036 RID: 54
		private long _versionCounter;

		// Token: 0x04000037 RID: 55
		private List<StreamReadBuffer.SavedBuffer> _savedBuffers;

		// Token: 0x0200015A RID: 346
		private class StreamWrapper
		{
			// Token: 0x04000625 RID: 1573
			internal Stream Source;

			// Token: 0x04000626 RID: 1574
			internal object LockObject = new object();

			// Token: 0x04000627 RID: 1575
			internal long EofOffset = long.MaxValue;

			// Token: 0x04000628 RID: 1576
			internal int RefCount = 1;
		}

		// Token: 0x0200015B RID: 347
		private class SavedBuffer
		{
			// Token: 0x04000629 RID: 1577
			public byte[] Buffer;

			// Token: 0x0400062A RID: 1578
			public long BaseOffset;

			// Token: 0x0400062B RID: 1579
			public int End;

			// Token: 0x0400062C RID: 1580
			public int DiscardCount;

			// Token: 0x0400062D RID: 1581
			public long VersionSaved;
		}
	}
}
