using System;
using System.Buffers;
using System.Runtime.CompilerServices;

namespace MessagePack
{
	// Token: 0x02000029 RID: 41
	internal ref struct SequenceReader<[IsUnmanaged] T> where T : struct, ValueType, IEquatable<T>
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:MessagePack.SequenceReader`1" /> struct
		/// over the given <see cref="T:System.Buffers.ReadOnlySequence`1" />.
		/// </summary>
		// Token: 0x06000190 RID: 400 RVA: 0x000097C8 File Offset: 0x000079C8
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public SequenceReader(in ReadOnlySequence<T> sequence)
		{
			this.usingSequence = true;
			this.CurrentSpanIndex = 0;
			this.Consumed = 0L;
			this.sequence = sequence;
			this.memory = default(ReadOnlyMemory<T>);
			this.currentPosition = sequence.Start;
			this.length = -1L;
			ReadOnlySpan<T> span = sequence.First.Span;
			this.nextPosition = sequence.GetPosition((long)span.Length);
			this.CurrentSpan = span;
			this.moreData = (span.Length > 0);
			if (!this.moreData && !sequence.IsSingleSegment)
			{
				this.moreData = true;
				this.GetNextSpan();
			}
		}

		/// <summary>
		/// Initializes a new instance of the <see cref="T:MessagePack.SequenceReader`1" /> struct
		/// over the given <see cref="T:System.ReadOnlyMemory`1" />.
		/// </summary>
		// Token: 0x06000191 RID: 401 RVA: 0x00009870 File Offset: 0x00007A70
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public SequenceReader(ReadOnlyMemory<T> memory)
		{
			this.usingSequence = false;
			this.CurrentSpanIndex = 0;
			this.Consumed = 0L;
			this.memory = memory;
			this.CurrentSpan = memory.Span;
			this.length = (long)memory.Length;
			this.moreData = (memory.Length > 0);
			this.currentPosition = default(SequencePosition);
			this.nextPosition = default(SequencePosition);
			this.sequence = default(ReadOnlySequence<T>);
		}

		/// <summary>
		/// Gets a value indicating whether there is no more data in the <see cref="P:MessagePack.SequenceReader`1.Sequence" />.
		/// </summary>
		// Token: 0x17000033 RID: 51
		// (get) Token: 0x06000192 RID: 402 RVA: 0x000098E9 File Offset: 0x00007AE9
		public bool End
		{
			get
			{
				return !this.moreData;
			}
		}

		/// <summary>
		/// Gets the underlying <see cref="T:System.Buffers.ReadOnlySequence`1" /> for the reader.
		/// </summary>
		// Token: 0x17000034 RID: 52
		// (get) Token: 0x06000193 RID: 403 RVA: 0x000098F4 File Offset: 0x00007AF4
		public ReadOnlySequence<T> Sequence
		{
			get
			{
				if (this.sequence.IsEmpty && !this.memory.IsEmpty)
				{
					this.sequence = new ReadOnlySequence<T>(this.memory);
					this.currentPosition = this.sequence.Start;
					this.nextPosition = this.sequence.End;
				}
				return this.sequence;
			}
		}

		/// <summary>
		/// Gets the current position in the <see cref="P:MessagePack.SequenceReader`1.Sequence" />.
		/// </summary>
		// Token: 0x17000035 RID: 53
		// (get) Token: 0x06000194 RID: 404 RVA: 0x00009954 File Offset: 0x00007B54
		public SequencePosition Position
		{
			get
			{
				return this.Sequence.GetPosition((long)this.CurrentSpanIndex, this.currentPosition);
			}
		}

		/// <summary>
		/// Gets the current segment in the <see cref="P:MessagePack.SequenceReader`1.Sequence" /> as a span.
		/// </summary>
		// Token: 0x17000036 RID: 54
		// (get) Token: 0x06000195 RID: 405 RVA: 0x0000997C File Offset: 0x00007B7C
		// (set) Token: 0x06000196 RID: 406 RVA: 0x00009984 File Offset: 0x00007B84
		public ReadOnlySpan<T> CurrentSpan { readonly get; private set; }

		/// <summary>
		/// Gets the index in the <see cref="P:MessagePack.SequenceReader`1.CurrentSpan" />.
		/// </summary>
		// Token: 0x17000037 RID: 55
		// (get) Token: 0x06000197 RID: 407 RVA: 0x0000998D File Offset: 0x00007B8D
		// (set) Token: 0x06000198 RID: 408 RVA: 0x00009995 File Offset: 0x00007B95
		public int CurrentSpanIndex { readonly get; private set; }

		/// <summary>
		/// Gets the unread portion of the <see cref="P:MessagePack.SequenceReader`1.CurrentSpan" />.
		/// </summary>
		// Token: 0x17000038 RID: 56
		// (get) Token: 0x06000199 RID: 409 RVA: 0x000099A0 File Offset: 0x00007BA0
		public ReadOnlySpan<T> UnreadSpan
		{
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			get
			{
				return this.CurrentSpan.Slice(this.CurrentSpanIndex);
			}
		}

		/// <summary>
		/// Gets the total number of <typeparamref name="T" />'s processed by the reader.
		/// </summary>
		// Token: 0x17000039 RID: 57
		// (get) Token: 0x0600019A RID: 410 RVA: 0x000099C1 File Offset: 0x00007BC1
		// (set) Token: 0x0600019B RID: 411 RVA: 0x000099C9 File Offset: 0x00007BC9
		public long Consumed { readonly get; private set; }

		/// <summary>
		/// Gets remaining <typeparamref name="T" />'s in the reader's <see cref="P:MessagePack.SequenceReader`1.Sequence" />.
		/// </summary>
		// Token: 0x1700003A RID: 58
		// (get) Token: 0x0600019C RID: 412 RVA: 0x000099D2 File Offset: 0x00007BD2
		public long Remaining
		{
			get
			{
				return checked(this.Length - this.Consumed);
			}
		}

		/// <summary>
		/// Gets count of <typeparamref name="T" /> in the reader's <see cref="P:MessagePack.SequenceReader`1.Sequence" />.
		/// </summary>
		// Token: 0x1700003B RID: 59
		// (get) Token: 0x0600019D RID: 413 RVA: 0x000099E4 File Offset: 0x00007BE4
		public long Length
		{
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			get
			{
				if (this.length < 0L)
				{
					this.length = this.Sequence.Length;
				}
				return this.length;
			}
		}

		/// <summary>
		/// Peeks at the next value without advancing the reader.
		/// </summary>
		/// <param name="value">The next value or default if at the end.</param>
		/// <returns>False if at the end of the reader.</returns>
		// Token: 0x0600019E RID: 414 RVA: 0x00009A18 File Offset: 0x00007C18
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public unsafe bool TryPeek(out T value)
		{
			if (this.moreData)
			{
				value = *this.CurrentSpan[this.CurrentSpanIndex];
				return true;
			}
			value = default(T);
			return false;
		}

		/// <summary>
		/// Read the next value and advance the reader.
		/// </summary>
		/// <param name="value">The next value or default if at the end.</param>
		/// <returns>False if at the end of the reader.</returns>
		// Token: 0x0600019F RID: 415 RVA: 0x00009A58 File Offset: 0x00007C58
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public unsafe bool TryRead(out T value)
		{
			if (this.End)
			{
				value = default(T);
				return false;
			}
			value = *this.CurrentSpan[this.CurrentSpanIndex];
			int currentSpanIndex = this.CurrentSpanIndex;
			checked
			{
				this.CurrentSpanIndex = currentSpanIndex + 1;
				long consumed = this.Consumed;
				this.Consumed = consumed + 1L;
				if (this.CurrentSpanIndex >= this.CurrentSpan.Length)
				{
					if (this.usingSequence)
					{
						this.GetNextSpan();
					}
					else
					{
						this.moreData = false;
					}
				}
				return true;
			}
		}

		/// <summary>
		/// Move the reader back the specified number of items.
		/// </summary>
		// Token: 0x060001A0 RID: 416 RVA: 0x00009AE4 File Offset: 0x00007CE4
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public void Rewind(long count)
		{
			if (count < 0L)
			{
				throw new ArgumentOutOfRangeException("count");
			}
			checked
			{
				this.Consumed -= count;
				if (unchecked((long)this.CurrentSpanIndex) >= count)
				{
					this.CurrentSpanIndex -= (int)count;
					this.moreData = true;
					return;
				}
				if (this.usingSequence)
				{
					this.RetreatToPreviousSpan(this.Consumed);
					return;
				}
				throw new ArgumentOutOfRangeException("Rewind went past the start of the memory.");
			}
		}

		// Token: 0x060001A1 RID: 417 RVA: 0x00009B4F File Offset: 0x00007D4F
		[MethodImpl(MethodImplOptions.NoInlining)]
		private void RetreatToPreviousSpan(long consumed)
		{
			this.ResetReader();
			this.Advance(consumed);
		}

		// Token: 0x060001A2 RID: 418 RVA: 0x00009B60 File Offset: 0x00007D60
		private void ResetReader()
		{
			this.CurrentSpanIndex = 0;
			this.Consumed = 0L;
			this.currentPosition = this.Sequence.Start;
			this.nextPosition = this.currentPosition;
			ReadOnlyMemory<T> readOnlyMemory;
			if (!this.Sequence.TryGet(ref this.nextPosition, out readOnlyMemory, true))
			{
				this.moreData = false;
				this.CurrentSpan = default(ReadOnlySpan<T>);
				return;
			}
			this.moreData = true;
			if (readOnlyMemory.Length == 0)
			{
				this.CurrentSpan = default(ReadOnlySpan<T>);
				this.GetNextSpan();
				return;
			}
			this.CurrentSpan = readOnlyMemory.Span;
		}

		/// <summary>
		/// Get the next segment with available data, if any.
		/// </summary>
		// Token: 0x060001A3 RID: 419 RVA: 0x00009C00 File Offset: 0x00007E00
		private void GetNextSpan()
		{
			if (!this.Sequence.IsSingleSegment)
			{
				SequencePosition sequencePosition = this.nextPosition;
				ReadOnlyMemory<T> readOnlyMemory;
				while (this.Sequence.TryGet(ref this.nextPosition, out readOnlyMemory, true))
				{
					this.currentPosition = sequencePosition;
					if (readOnlyMemory.Length > 0)
					{
						this.CurrentSpan = readOnlyMemory.Span;
						this.CurrentSpanIndex = 0;
						return;
					}
					this.CurrentSpan = default(ReadOnlySpan<T>);
					this.CurrentSpanIndex = 0;
					sequencePosition = this.nextPosition;
				}
			}
			this.moreData = false;
		}

		/// <summary>
		/// Move the reader ahead the specified number of items.
		/// </summary>
		// Token: 0x060001A4 RID: 420 RVA: 0x00009C8C File Offset: 0x00007E8C
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public void Advance(long count)
		{
			checked
			{
				if ((count & -2147483648L) == 0L && this.CurrentSpan.Length - this.CurrentSpanIndex > (int)count)
				{
					this.CurrentSpanIndex += (int)count;
					this.Consumed += count;
					return;
				}
				if (this.usingSequence)
				{
					this.AdvanceToNextSpan(count);
					return;
				}
				if (this.CurrentSpan.Length - this.CurrentSpanIndex == (int)count)
				{
					this.CurrentSpanIndex += (int)count;
					this.Consumed += count;
					this.moreData = false;
					return;
				}
				throw new ArgumentOutOfRangeException("count");
			}
		}

		/// <summary>
		/// Unchecked helper to avoid unnecessary checks where you know count is valid.
		/// </summary>
		// Token: 0x060001A5 RID: 421 RVA: 0x00009D34 File Offset: 0x00007F34
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		internal void AdvanceCurrentSpan(long count)
		{
			checked
			{
				this.Consumed += count;
				this.CurrentSpanIndex += (int)count;
				if (this.usingSequence && this.CurrentSpanIndex >= this.CurrentSpan.Length)
				{
					this.GetNextSpan();
				}
			}
		}

		/// <summary>
		/// Only call this helper if you know that you are advancing in the current span
		/// with valid count and there is no need to fetch the next one.
		/// </summary>
		// Token: 0x060001A6 RID: 422 RVA: 0x00009D82 File Offset: 0x00007F82
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		internal void AdvanceWithinSpan(long count)
		{
			checked
			{
				this.Consumed += count;
				this.CurrentSpanIndex += (int)count;
			}
		}

		/// <summary>
		/// Move the reader ahead the specified number of items
		/// if there are enough elements remaining in the sequence.
		/// </summary>
		/// <returns><c>true</c> if there were enough elements to advance; otherwise <c>false</c>.</returns>
		// Token: 0x060001A7 RID: 423 RVA: 0x00009DA1 File Offset: 0x00007FA1
		internal bool TryAdvance(long count)
		{
			if (this.Remaining < count)
			{
				return false;
			}
			this.Advance(count);
			return true;
		}

		// Token: 0x060001A8 RID: 424 RVA: 0x00009DB8 File Offset: 0x00007FB8
		private void AdvanceToNextSpan(long count)
		{
			if (count < 0L)
			{
				throw new ArgumentOutOfRangeException("count");
			}
			checked
			{
				this.Consumed += count;
				while (this.moreData)
				{
					int num = this.CurrentSpan.Length - this.CurrentSpanIndex;
					if (unchecked((long)num) > count)
					{
						this.CurrentSpanIndex += (int)count;
						count = 0L;
						break;
					}
					this.CurrentSpanIndex += num;
					count -= unchecked((long)num);
					this.GetNextSpan();
					if (count == 0L)
					{
						break;
					}
				}
				if (count != 0L)
				{
					this.Consumed -= count;
					throw new ArgumentOutOfRangeException("count");
				}
			}
		}

		/// <summary>
		/// Copies data from the current <see cref="P:MessagePack.SequenceReader`1.Position" /> to the given <paramref name="destination" /> span.
		/// </summary>
		/// <param name="destination">Destination to copy to.</param>
		/// <returns>True if there is enough data to copy to the <paramref name="destination" />.</returns>
		// Token: 0x060001A9 RID: 425 RVA: 0x00009E58 File Offset: 0x00008058
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public bool TryCopyTo(Span<T> destination)
		{
			ReadOnlySpan<T> unreadSpan = this.UnreadSpan;
			if (unreadSpan.Length >= destination.Length)
			{
				unreadSpan.Slice(0, destination.Length).CopyTo(destination);
				return true;
			}
			return this.TryCopyMultisegment(destination);
		}

		// Token: 0x060001AA RID: 426 RVA: 0x00009EA0 File Offset: 0x000080A0
		internal bool TryCopyMultisegment(Span<T> destination)
		{
			if (this.Remaining < (long)destination.Length)
			{
				return false;
			}
			ReadOnlySpan<T> unreadSpan = this.UnreadSpan;
			unreadSpan.CopyTo(destination);
			int num = unreadSpan.Length;
			SequencePosition sequencePosition = this.nextPosition;
			checked
			{
				ReadOnlyMemory<T> readOnlyMemory;
				while (this.Sequence.TryGet(ref sequencePosition, out readOnlyMemory, true))
				{
					if (readOnlyMemory.Length > 0)
					{
						ReadOnlySpan<T> span = readOnlyMemory.Span;
						int num2 = Math.Min(span.Length, destination.Length - num);
						span.Slice(0, num2).CopyTo(destination.Slice(num));
						num += num2;
						if (num >= destination.Length)
						{
							break;
						}
					}
				}
				return true;
			}
		}

		/// <summary>
		/// A value indicating whether we're using <see cref="F:MessagePack.SequenceReader`1.sequence" /> (as opposed to <see cref="F:MessagePack.SequenceReader`1.memory" />.
		/// </summary>
		// Token: 0x040000BE RID: 190
		private bool usingSequence;

		/// <summary>
		/// Backing for the entire sequence when we're not using <see cref="F:MessagePack.SequenceReader`1.memory" />.
		/// </summary>
		// Token: 0x040000BF RID: 191
		private ReadOnlySequence<T> sequence;

		/// <summary>
		/// The position at the start of the <see cref="P:MessagePack.SequenceReader`1.CurrentSpan" />.
		/// </summary>
		// Token: 0x040000C0 RID: 192
		private SequencePosition currentPosition;

		/// <summary>
		/// The position at the end of the <see cref="P:MessagePack.SequenceReader`1.CurrentSpan" />.
		/// </summary>
		// Token: 0x040000C1 RID: 193
		private SequencePosition nextPosition;

		/// <summary>
		/// Backing for the entire sequence when we're not using <see cref="F:MessagePack.SequenceReader`1.sequence" />.
		/// </summary>
		// Token: 0x040000C2 RID: 194
		private ReadOnlyMemory<T> memory;

		/// <summary>
		/// A value indicating whether there is unread data remaining.
		/// </summary>
		// Token: 0x040000C3 RID: 195
		private bool moreData;

		/// <summary>
		/// The total number of elements in the sequence.
		/// </summary>
		// Token: 0x040000C4 RID: 196
		private long length;
	}
}
