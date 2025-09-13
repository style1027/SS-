using System;
using System.Buffers;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Reflection;
using System.Runtime.CompilerServices;

namespace Nerdbank.Streams
{
	/// <summary>
	/// Manages a sequence of elements, readily castable as a <see cref="T:System.Buffers.ReadOnlySequence`1" />.
	/// </summary>
	/// <typeparam name="T">The type of element stored by the sequence.</typeparam>
	/// <remarks>
	/// Instance members are not thread-safe.
	/// </remarks>
	// Token: 0x02000008 RID: 8
	[DebuggerDisplay("{DebuggerDisplay,nq}")]
	internal class Sequence<T> : IBufferWriter<T>, IDisposable
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:Nerdbank.Streams.Sequence`1" /> class
		/// that uses a private <see cref="T:System.Buffers.ArrayPool`1" /> for recycling arrays.
		/// </summary>
		// Token: 0x0600000C RID: 12 RVA: 0x000021A0 File Offset: 0x000003A0
		public Sequence() : this(ArrayPool<T>.Create())
		{
		}

		/// <summary>
		/// Initializes a new instance of the <see cref="T:Nerdbank.Streams.Sequence`1" /> class.
		/// </summary>
		/// <param name="memoryPool">The pool to use for recycling backing arrays.</param>
		// Token: 0x0600000D RID: 13 RVA: 0x000021AD File Offset: 0x000003AD
		public Sequence(MemoryPool<T> memoryPool)
		{
			this.segmentPool = new Stack<Sequence<T>.SequenceSegment>();
			this.AutoIncreaseMinimumSpanLength = true;
			base..ctor();
			Requires.NotNull<MemoryPool<T>>(memoryPool, "memoryPool");
			this.memoryPool = memoryPool;
		}

		/// <summary>
		/// Initializes a new instance of the <see cref="T:Nerdbank.Streams.Sequence`1" /> class.
		/// </summary>
		/// <param name="arrayPool">The pool to use for recycling backing arrays.</param>
		// Token: 0x0600000E RID: 14 RVA: 0x000021DA File Offset: 0x000003DA
		public Sequence(ArrayPool<T> arrayPool)
		{
			this.segmentPool = new Stack<Sequence<T>.SequenceSegment>();
			this.AutoIncreaseMinimumSpanLength = true;
			base..ctor();
			Requires.NotNull<ArrayPool<T>>(arrayPool, "arrayPool");
			this.arrayPool = arrayPool;
		}

		/// <summary>
		/// Gets or sets the minimum length for any array allocated as a segment in the sequence.
		/// Any non-positive value allows the pool to determine the length of the array.
		/// </summary>
		/// <value>The default value is 0.</value>
		/// <remarks>
		/// <para>
		/// Each time <see cref="M:Nerdbank.Streams.Sequence`1.GetSpan(System.Int32)" /> or <see cref="M:Nerdbank.Streams.Sequence`1.GetMemory(System.Int32)" /> is called,
		/// previously allocated memory is used if it is large enough to satisfy the length demand.
		/// If new memory must be allocated, the argument to one of these methods typically dictate
		/// the length of array to allocate. When the caller uses very small values (just enough for its immediate need)
		/// but the high level scenario can predict that a large amount of memory will be ultimately required,
		/// it can be advisable to set this property to a value such that just a few larger arrays are allocated
		/// instead of many small ones.
		/// </para>
		/// <para>
		/// The <see cref="T:System.Buffers.MemoryPool`1" /> in use may itself have a minimum array length as well,
		/// in which case the higher of the two minimums dictate the minimum array size that will be allocated.
		/// </para>
		/// <para>
		/// If <see cref="P:Nerdbank.Streams.Sequence`1.AutoIncreaseMinimumSpanLength" /> is <c>true</c>, this value may be automatically increased as the length of a sequence grows.
		/// </para>
		/// </remarks>
		// Token: 0x17000003 RID: 3
		// (get) Token: 0x0600000F RID: 15 RVA: 0x00002207 File Offset: 0x00000407
		// (set) Token: 0x06000010 RID: 16 RVA: 0x0000220F File Offset: 0x0000040F
		public int MinimumSpanLength { get; set; }

		/// <summary>
		/// Gets or sets a value indicating whether the <see cref="P:Nerdbank.Streams.Sequence`1.MinimumSpanLength" /> should be
		/// intelligently increased as the length of the sequence grows.
		/// </summary>
		/// <remarks>
		/// This can help prevent long sequences made up of many very small arrays.
		/// </remarks>
		// Token: 0x17000004 RID: 4
		// (get) Token: 0x06000011 RID: 17 RVA: 0x00002218 File Offset: 0x00000418
		// (set) Token: 0x06000012 RID: 18 RVA: 0x00002220 File Offset: 0x00000420
		public bool AutoIncreaseMinimumSpanLength { get; set; }

		/// <summary>
		/// Gets this sequence expressed as a <see cref="T:System.Buffers.ReadOnlySequence`1" />.
		/// </summary>
		/// <returns>A read only sequence representing the data in this object.</returns>
		// Token: 0x17000005 RID: 5
		// (get) Token: 0x06000013 RID: 19 RVA: 0x00002229 File Offset: 0x00000429
		public ReadOnlySequence<T> AsReadOnlySequence
		{
			get
			{
				return this;
			}
		}

		/// <summary>
		/// Gets the length of the sequence.
		/// </summary>
		// Token: 0x17000006 RID: 6
		// (get) Token: 0x06000014 RID: 20 RVA: 0x00002234 File Offset: 0x00000434
		public long Length
		{
			get
			{
				return this.AsReadOnlySequence.Length;
			}
		}

		/// <summary>
		/// Gets the value to display in a debugger datatip.
		/// </summary>
		// Token: 0x17000007 RID: 7
		// (get) Token: 0x06000015 RID: 21 RVA: 0x00002250 File Offset: 0x00000450
		private string DebuggerDisplay
		{
			get
			{
				return string.Format("Length: {0}", this.AsReadOnlySequence.Length);
			}
		}

		/// <summary>
		/// Expresses this sequence as a <see cref="T:System.Buffers.ReadOnlySequence`1" />.
		/// </summary>
		/// <param name="sequence">The sequence to convert.</param>
		// Token: 0x06000016 RID: 22 RVA: 0x0000227A File Offset: 0x0000047A
		public static implicit operator ReadOnlySequence<T>(Sequence<T> sequence)
		{
			if (sequence.first == null || sequence.last == null)
			{
				return Sequence<T>.Empty;
			}
			return new ReadOnlySequence<T>(sequence.first, sequence.first.Start, sequence.last, sequence.last.End);
		}

		/// <summary>
		/// Removes all elements from the sequence from its beginning to the specified position,
		/// considering that data to have been fully processed.
		/// </summary>
		/// <param name="position">
		/// The position of the first element that has not yet been processed.
		/// This is typically <see cref="P:System.Buffers.ReadOnlySequence`1.End" /> after reading all elements from that instance.
		/// </param>
		// Token: 0x06000017 RID: 23 RVA: 0x000022BC File Offset: 0x000004BC
		public void AdvanceTo(SequencePosition position)
		{
			Sequence<T>.SequenceSegment sequenceSegment = (Sequence<T>.SequenceSegment)position.GetObject();
			if (sequenceSegment == null)
			{
				return;
			}
			if (sequenceSegment == Sequence<T>.SequenceSegment.Empty && this.Length == 0L)
			{
				return;
			}
			int integer = position.GetInteger();
			Sequence<T>.SequenceSegment sequenceSegment2 = this.first;
			while (sequenceSegment2 != sequenceSegment && sequenceSegment2 != null)
			{
				sequenceSegment2 = sequenceSegment2.Next;
			}
			Requires.Argument(sequenceSegment2 != null, "position", "Position does not represent a valid position in this sequence.");
			Requires.Argument(integer >= sequenceSegment2.Start, "position", "Position must not be earlier than current position.");
			for (sequenceSegment2 = this.first; sequenceSegment2 != sequenceSegment; sequenceSegment2 = this.RecycleAndGetNext(sequenceSegment2))
			{
			}
			sequenceSegment.AdvanceTo(integer);
			this.first = ((sequenceSegment.Length == 0) ? this.RecycleAndGetNext(sequenceSegment) : sequenceSegment);
			if (this.first == null)
			{
				this.last = null;
			}
		}

		/// <summary>
		/// Advances the sequence to include the specified number of elements initialized into memory
		/// returned by a prior call to <see cref="M:Nerdbank.Streams.Sequence`1.GetMemory(System.Int32)" />.
		/// </summary>
		/// <param name="count">The number of elements written into memory.</param>
		// Token: 0x06000018 RID: 24 RVA: 0x0000237B File Offset: 0x0000057B
		public void Advance(int count)
		{
			Sequence<T>.SequenceSegment sequenceSegment = this.last;
			Verify.Operation(sequenceSegment != null, "Cannot advance before acquiring memory.");
			sequenceSegment.Advance(count);
			this.ConsiderMinimumSizeIncrease();
		}

		/// <summary>
		/// Gets writable memory that can be initialized and added to the sequence via a subsequent call to <see cref="M:Nerdbank.Streams.Sequence`1.Advance(System.Int32)" />.
		/// </summary>
		/// <param name="sizeHint">The size of the memory required, or 0 to just get a convenient (non-empty) buffer.</param>
		/// <returns>The requested memory.</returns>
		// Token: 0x06000019 RID: 25 RVA: 0x0000239D File Offset: 0x0000059D
		public Memory<T> GetMemory(int sizeHint)
		{
			return this.GetSegment(sizeHint).RemainingMemory;
		}

		/// <summary>
		/// Gets writable memory that can be initialized and added to the sequence via a subsequent call to <see cref="M:Nerdbank.Streams.Sequence`1.Advance(System.Int32)" />.
		/// </summary>
		/// <param name="sizeHint">The size of the memory required, or 0 to just get a convenient (non-empty) buffer.</param>
		/// <returns>The requested memory.</returns>
		// Token: 0x0600001A RID: 26 RVA: 0x000023AB File Offset: 0x000005AB
		public Span<T> GetSpan(int sizeHint)
		{
			return this.GetSegment(sizeHint).RemainingSpan;
		}

		/// <summary>
		/// Adds an existing memory location to this sequence without copying.
		/// </summary>
		/// <param name="memory">The memory to add.</param>
		/// <remarks>
		/// This *may* leave significant slack space in a previously allocated block if calls to <see cref="M:Nerdbank.Streams.Sequence`1.Append(System.ReadOnlyMemory{`0})" />
		/// follow calls to <see cref="M:Nerdbank.Streams.Sequence`1.GetMemory(System.Int32)" /> or <see cref="M:Nerdbank.Streams.Sequence`1.GetSpan(System.Int32)" />.
		/// </remarks>
		// Token: 0x0600001B RID: 27 RVA: 0x000023BC File Offset: 0x000005BC
		public void Append(ReadOnlyMemory<T> memory)
		{
			if (memory.Length > 0)
			{
				Sequence<T>.SequenceSegment sequenceSegment = (this.segmentPool.Count > 0) ? this.segmentPool.Pop() : new Sequence<T>.SequenceSegment();
				sequenceSegment.AssignForeign(memory);
				this.Append(sequenceSegment);
			}
		}

		/// <summary>
		/// Clears the entire sequence, recycles associated memory into pools,
		/// and resets this instance for reuse.
		/// This invalidates any <see cref="T:System.Buffers.ReadOnlySequence`1" /> previously produced by this instance.
		/// </summary>
		// Token: 0x0600001C RID: 28 RVA: 0x00002402 File Offset: 0x00000602
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void Dispose()
		{
			this.Reset();
		}

		/// <summary>
		/// Clears the entire sequence and recycles associated memory into pools.
		/// This invalidates any <see cref="T:System.Buffers.ReadOnlySequence`1" /> previously produced by this instance.
		/// </summary>
		// Token: 0x0600001D RID: 29 RVA: 0x0000240C File Offset: 0x0000060C
		public void Reset()
		{
			for (Sequence<T>.SequenceSegment segment = this.first; segment != null; segment = this.RecycleAndGetNext(segment))
			{
			}
			this.first = (this.last = null);
		}

		// Token: 0x0600001E RID: 30 RVA: 0x00002440 File Offset: 0x00000640
		private Sequence<T>.SequenceSegment GetSegment(int sizeHint)
		{
			Requires.Range(sizeHint >= 0, "sizeHint", null);
			int? num = null;
			if (sizeHint == 0)
			{
				if (this.last == null || this.last.WritableBytes == 0)
				{
					num = new int?(-1);
				}
			}
			else
			{
				sizeHint = Math.Max(this.MinimumSpanLength, sizeHint);
				if (this.last == null || this.last.WritableBytes < sizeHint)
				{
					num = new int?(sizeHint);
				}
			}
			if (num != null)
			{
				Sequence<T>.SequenceSegment sequenceSegment = (this.segmentPool.Count > 0) ? this.segmentPool.Pop() : new Sequence<T>.SequenceSegment();
				if (this.arrayPool != null)
				{
					sequenceSegment.Assign(this.arrayPool.Rent((num.Value == -1) ? Sequence<T>.DefaultLengthFromArrayPool : num.Value));
				}
				else
				{
					sequenceSegment.Assign(this.memoryPool.Rent(num.Value));
				}
				this.Append(sequenceSegment);
			}
			return this.last;
		}

		// Token: 0x0600001F RID: 31 RVA: 0x00002538 File Offset: 0x00000738
		private void Append(Sequence<T>.SequenceSegment segment)
		{
			if (this.last == null)
			{
				this.last = segment;
				this.first = segment;
				return;
			}
			if (this.last.Length > 0)
			{
				this.last.SetNext(segment);
			}
			else
			{
				Sequence<T>.SequenceSegment next = this.first;
				if (this.first != this.last)
				{
					while (next.Next != this.last)
					{
						next = next.Next;
					}
				}
				else
				{
					this.first = segment;
				}
				next.SetNext(segment);
				this.RecycleAndGetNext(this.last);
			}
			this.last = segment;
		}

		// Token: 0x06000020 RID: 32 RVA: 0x000025CC File Offset: 0x000007CC
		private Sequence<T>.SequenceSegment RecycleAndGetNext(Sequence<T>.SequenceSegment segment)
		{
			Sequence<T>.SequenceSegment next = segment.Next;
			segment.ResetMemory(this.arrayPool);
			this.segmentPool.Push(segment);
			return next;
		}

		// Token: 0x06000021 RID: 33 RVA: 0x000025FC File Offset: 0x000007FC
		private void ConsiderMinimumSizeIncrease()
		{
			if (this.AutoIncreaseMinimumSpanLength && this.MinimumSpanLength < 32768)
			{
				int num = Math.Min(32768, checked((int)Math.Min(2147483647L, this.Length / 2L)));
				if (this.MinimumSpanLength < num)
				{
					this.MinimumSpanLength = num;
				}
			}
		}

		// Token: 0x04000010 RID: 16
		private const int MaximumAutoGrowSize = 32768;

		// Token: 0x04000011 RID: 17
		private static readonly int DefaultLengthFromArrayPool = checked(1 + 4095 / Unsafe.SizeOf<T>());

		// Token: 0x04000012 RID: 18
		private static readonly ReadOnlySequence<T> Empty = new ReadOnlySequence<T>(Sequence<T>.SequenceSegment.Empty, 0, Sequence<T>.SequenceSegment.Empty, 0);

		// Token: 0x04000013 RID: 19
		private readonly Stack<Sequence<T>.SequenceSegment> segmentPool;

		// Token: 0x04000014 RID: 20
		private readonly MemoryPool<T> memoryPool;

		// Token: 0x04000015 RID: 21
		private readonly ArrayPool<T> arrayPool;

		// Token: 0x04000016 RID: 22
		private Sequence<T>.SequenceSegment first;

		// Token: 0x04000017 RID: 23
		private Sequence<T>.SequenceSegment last;

		// Token: 0x02000127 RID: 295
		private class SequenceSegment : ReadOnlySequenceSegment<T>
		{
			/// <summary>
			/// Gets the position within <see cref="P:System.Buffers.ReadOnlySequenceSegment`1.Memory" /> where the data starts.
			/// </summary>
			/// <remarks>This may be nonzero as a result of calling <see cref="M:Nerdbank.Streams.Sequence`1.AdvanceTo(System.SequencePosition)" />.</remarks>
			// Token: 0x17000049 RID: 73
			// (get) Token: 0x06000617 RID: 1559 RVA: 0x0001D4EA File Offset: 0x0001B6EA
			// (set) Token: 0x06000618 RID: 1560 RVA: 0x0001D4F2 File Offset: 0x0001B6F2
			internal int Start { get; private set; }

			/// <summary>
			/// Gets the position within <see cref="P:System.Buffers.ReadOnlySequenceSegment`1.Memory" /> where the data ends.
			/// </summary>
			// Token: 0x1700004A RID: 74
			// (get) Token: 0x06000619 RID: 1561 RVA: 0x0001D4FB File Offset: 0x0001B6FB
			// (set) Token: 0x0600061A RID: 1562 RVA: 0x0001D503 File Offset: 0x0001B703
			internal int End { get; private set; }

			/// <summary>
			/// Gets the tail of memory that has not yet been committed.
			/// </summary>
			// Token: 0x1700004B RID: 75
			// (get) Token: 0x0600061B RID: 1563 RVA: 0x0001D50C File Offset: 0x0001B70C
			internal Memory<T> RemainingMemory
			{
				get
				{
					return this.AvailableMemory.Slice(this.End);
				}
			}

			/// <summary>
			/// Gets the tail of memory that has not yet been committed.
			/// </summary>
			// Token: 0x1700004C RID: 76
			// (get) Token: 0x0600061C RID: 1564 RVA: 0x0001D530 File Offset: 0x0001B730
			internal Span<T> RemainingSpan
			{
				get
				{
					return this.AvailableMemory.Span.Slice(this.End);
				}
			}

			/// <summary>
			/// Gets the tracker for the underlying array for this segment, which can be used to recycle the array when we're disposed of.
			/// Will be <c>null</c> if using an array pool, in which case the memory is held by <see cref="F:Nerdbank.Streams.Sequence`1.SequenceSegment.array" />.
			/// </summary>
			// Token: 0x1700004D RID: 77
			// (get) Token: 0x0600061D RID: 1565 RVA: 0x0001D559 File Offset: 0x0001B759
			// (set) Token: 0x0600061E RID: 1566 RVA: 0x0001D561 File Offset: 0x0001B761
			internal IMemoryOwner<T> MemoryOwner { get; private set; }

			/// <summary>
			/// Gets the full memory owned by the <see cref="P:Nerdbank.Streams.Sequence`1.SequenceSegment.MemoryOwner" />.
			/// </summary>
			// Token: 0x1700004E RID: 78
			// (get) Token: 0x0600061F RID: 1567 RVA: 0x0001D56C File Offset: 0x0001B76C
			internal Memory<T> AvailableMemory
			{
				get
				{
					T[] array = this.array;
					if (array != null)
					{
						return array;
					}
					IMemoryOwner<T> memoryOwner = this.MemoryOwner;
					if (memoryOwner == null)
					{
						return default(Memory<T>);
					}
					return memoryOwner.Memory;
				}
			}

			/// <summary>
			/// Gets the number of elements that are committed in this segment.
			/// </summary>
			// Token: 0x1700004F RID: 79
			// (get) Token: 0x06000620 RID: 1568 RVA: 0x0001D5A3 File Offset: 0x0001B7A3
			internal int Length
			{
				get
				{
					return checked(this.End - this.Start);
				}
			}

			/// <summary>
			/// Gets the amount of writable bytes in this segment.
			/// It is the amount of bytes between <see cref="P:Nerdbank.Streams.Sequence`1.SequenceSegment.Length" /> and <see cref="P:Nerdbank.Streams.Sequence`1.SequenceSegment.End" />.
			/// </summary>
			// Token: 0x17000050 RID: 80
			// (get) Token: 0x06000621 RID: 1569 RVA: 0x0001D5B4 File Offset: 0x0001B7B4
			internal int WritableBytes
			{
				get
				{
					return checked(this.AvailableMemory.Length - this.End);
				}
			}

			/// <summary>
			/// Gets or sets the next segment in the singly linked list of segments.
			/// </summary>
			// Token: 0x17000051 RID: 81
			// (get) Token: 0x06000622 RID: 1570 RVA: 0x0001D5D6 File Offset: 0x0001B7D6
			// (set) Token: 0x06000623 RID: 1571 RVA: 0x0001D5E3 File Offset: 0x0001B7E3
			internal new Sequence<T>.SequenceSegment Next
			{
				get
				{
					return (Sequence<T>.SequenceSegment)base.Next;
				}
				set
				{
					base.Next = value;
				}
			}

			/// <summary>
			/// Gets a value indicating whether this segment refers to memory that came from outside and that we cannot write to nor recycle.
			/// </summary>
			// Token: 0x17000052 RID: 82
			// (get) Token: 0x06000624 RID: 1572 RVA: 0x0001D5EC File Offset: 0x0001B7EC
			internal bool IsForeignMemory
			{
				get
				{
					return this.array == null && this.MemoryOwner == null;
				}
			}

			/// <summary>
			/// Assigns this (recyclable) segment a new area in memory.
			/// </summary>
			/// <param name="memoryOwner">The memory and a means to recycle it.</param>
			// Token: 0x06000625 RID: 1573 RVA: 0x0001D601 File Offset: 0x0001B801
			internal void Assign(IMemoryOwner<T> memoryOwner)
			{
				this.MemoryOwner = memoryOwner;
				base.Memory = memoryOwner.Memory;
			}

			/// <summary>
			/// Assigns this (recyclable) segment a new area in memory.
			/// </summary>
			/// <param name="array">An array drawn from an <see cref="T:System.Buffers.ArrayPool`1" />.</param>
			// Token: 0x06000626 RID: 1574 RVA: 0x0001D61B File Offset: 0x0001B81B
			internal void Assign(T[] array)
			{
				this.array = array;
				base.Memory = array;
			}

			/// <summary>
			/// Assigns this (recyclable) segment a new area in memory.
			/// </summary>
			/// <param name="memory">A memory block obtained from outside, that we do not own and should not recycle.</param>
			// Token: 0x06000627 RID: 1575 RVA: 0x0001D630 File Offset: 0x0001B830
			internal void AssignForeign(ReadOnlyMemory<T> memory)
			{
				base.Memory = memory;
				this.End = memory.Length;
			}

			/// <summary>
			/// Clears all fields in preparation to recycle this instance.
			/// </summary>
			// Token: 0x06000628 RID: 1576 RVA: 0x0001D648 File Offset: 0x0001B848
			internal void ResetMemory(ArrayPool<T> arrayPool)
			{
				this.ClearReferences(this.Start, checked(this.End - this.Start));
				base.Memory = default(ReadOnlyMemory<T>);
				this.Next = null;
				base.RunningIndex = 0L;
				this.Start = 0;
				this.End = 0;
				if (this.array != null)
				{
					arrayPool.Return(this.array, false);
					this.array = null;
					return;
				}
				IMemoryOwner<T> memoryOwner = this.MemoryOwner;
				if (memoryOwner != null)
				{
					memoryOwner.Dispose();
				}
				this.MemoryOwner = null;
			}

			/// <summary>
			/// Adds a new segment after this one.
			/// </summary>
			/// <param name="segment">The next segment in the linked list.</param>
			// Token: 0x06000629 RID: 1577 RVA: 0x0001D6D0 File Offset: 0x0001B8D0
			internal void SetNext(Sequence<T>.SequenceSegment segment)
			{
				this.Next = segment;
				checked
				{
					segment.RunningIndex = base.RunningIndex + unchecked((long)this.Start) + unchecked((long)this.Length);
					if (!this.IsForeignMemory)
					{
						base.Memory = this.AvailableMemory.Slice(0, this.Start + this.Length);
					}
				}
			}

			/// <summary>
			/// Commits more elements as written in this segment.
			/// </summary>
			/// <param name="count">The number of elements written.</param>
			// Token: 0x0600062A RID: 1578 RVA: 0x0001D730 File Offset: 0x0001B930
			internal void Advance(int count)
			{
				checked
				{
					Requires.Range(count >= 0 && this.End + count <= base.Memory.Length, "count", null);
					this.End += count;
				}
			}

			/// <summary>
			/// Removes some elements from the start of this segment.
			/// </summary>
			/// <param name="offset">The number of elements to ignore from the start of the underlying array.</param>
			// Token: 0x0600062B RID: 1579 RVA: 0x0001D778 File Offset: 0x0001B978
			internal void AdvanceTo(int offset)
			{
				this.ClearReferences(this.Start, checked(offset - this.Start));
				this.Start = offset;
			}

			// Token: 0x0600062C RID: 1580 RVA: 0x0001D798 File Offset: 0x0001B998
			private void ClearReferences(int startIndex, int length)
			{
				if (Sequence<T>.SequenceSegment.MayContainReferences)
				{
					this.AvailableMemory.Span.Slice(startIndex, length).Clear();
				}
			}

			// Token: 0x04000218 RID: 536
			internal static readonly Sequence<T>.SequenceSegment Empty = new Sequence<T>.SequenceSegment();

			/// <summary>
			/// A value indicating whether the element may contain references (and thus must be cleared).
			/// </summary>
			// Token: 0x04000219 RID: 537
			private static readonly bool MayContainReferences = !typeof(T).GetTypeInfo().IsPrimitive;

			/// <summary>
			/// Gets the backing array, when using an <see cref="T:System.Buffers.ArrayPool`1" /> instead of a <see cref="T:System.Buffers.MemoryPool`1" />.
			/// </summary>
			// Token: 0x0400021A RID: 538
			private T[] array;
		}
	}
}
