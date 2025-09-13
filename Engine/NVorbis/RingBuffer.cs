using System;

namespace NVorbis
{
	// Token: 0x0200000C RID: 12
	internal class RingBuffer
	{
		// Token: 0x17000028 RID: 40
		// (get) Token: 0x0600007B RID: 123 RVA: 0x0000434C File Offset: 0x0000254C
		internal int Length
		{
			get
			{
				int num = this._end - this._start;
				bool flag = num < 0;
				if (flag)
				{
					num += this._bufLen;
				}
				return num;
			}
		}

		// Token: 0x0600007C RID: 124 RVA: 0x00004380 File Offset: 0x00002580
		internal RingBuffer(int size)
		{
			this._buffer = new float[size];
			this._start = (this._end = 0);
			this._bufLen = size;
		}

		// Token: 0x0600007D RID: 125 RVA: 0x000043B8 File Offset: 0x000025B8
		internal void EnsureSize(int size)
		{
			size += this.Channels;
			bool flag = this._bufLen < size;
			if (flag)
			{
				float[] array = new float[size];
				Array.Copy(this._buffer, this._start, array, 0, this._bufLen - this._start);
				bool flag2 = this._end < this._start;
				if (flag2)
				{
					Array.Copy(this._buffer, 0, array, this._bufLen - this._start, this._end);
				}
				int length = this.Length;
				this._start = 0;
				this._end = length;
				this._buffer = array;
				this._bufLen = size;
			}
		}

		// Token: 0x0600007E RID: 126 RVA: 0x00004464 File Offset: 0x00002664
		internal void CopyTo(float[] buffer, int index, int count)
		{
			bool flag = index < 0 || index + count > buffer.Length;
			if (flag)
			{
				throw new ArgumentOutOfRangeException("index");
			}
			int start = this._start;
			this.RemoveItems(count);
			int num = (this._end - start + this._bufLen) % this._bufLen;
			bool flag2 = count > num;
			if (flag2)
			{
				throw new ArgumentOutOfRangeException("count");
			}
			int num2 = Math.Min(count, this._bufLen - start);
			Array.Copy(this._buffer, start, buffer, index, num2);
			bool flag3 = num2 < count;
			if (flag3)
			{
				Array.Copy(this._buffer, 0, buffer, index + num2, count - num2);
			}
		}

		// Token: 0x0600007F RID: 127 RVA: 0x0000450C File Offset: 0x0000270C
		internal void RemoveItems(int count)
		{
			int num = (count + this._start) % this._bufLen;
			bool flag = this._end > this._start;
			if (flag)
			{
				bool flag2 = num > this._end || num < this._start;
				if (flag2)
				{
					throw new ArgumentOutOfRangeException();
				}
			}
			else
			{
				bool flag3 = num < this._start && num > this._end;
				if (flag3)
				{
					throw new ArgumentOutOfRangeException();
				}
			}
			this._start = num;
		}

		// Token: 0x06000080 RID: 128 RVA: 0x00004588 File Offset: 0x00002788
		internal void Clear()
		{
			this._start = (this._end = 0);
		}

		// Token: 0x06000081 RID: 129 RVA: 0x000045A8 File Offset: 0x000027A8
		internal void Write(int channel, int index, int start, int switchPoint, int end, float[] pcm, float[] window)
		{
			int num;
			for (num = (index + start) * this.Channels + channel + this._start; num >= this._bufLen; num -= this._bufLen)
			{
			}
			bool flag = num < 0;
			if (flag)
			{
				start -= index;
				num = channel;
			}
			while (num < this._bufLen && start < switchPoint)
			{
				this._buffer[num] += pcm[start] * window[start];
				num += this.Channels;
				start++;
			}
			bool flag2 = num >= this._bufLen;
			if (flag2)
			{
				num -= this._bufLen;
				while (start < switchPoint)
				{
					this._buffer[num] += pcm[start] * window[start];
					num += this.Channels;
					start++;
				}
			}
			while (num < this._bufLen && start < end)
			{
				this._buffer[num] = pcm[start] * window[start];
				num += this.Channels;
				start++;
			}
			bool flag3 = num >= this._bufLen;
			if (flag3)
			{
				num -= this._bufLen;
				while (start < end)
				{
					this._buffer[num] = pcm[start] * window[start];
					num += this.Channels;
					start++;
				}
			}
			this._end = num;
		}

		// Token: 0x04000029 RID: 41
		private float[] _buffer;

		// Token: 0x0400002A RID: 42
		private int _start;

		// Token: 0x0400002B RID: 43
		private int _end;

		// Token: 0x0400002C RID: 44
		private int _bufLen;

		// Token: 0x0400002D RID: 45
		internal int Channels;
	}
}
