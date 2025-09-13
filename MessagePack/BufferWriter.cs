using System;
using System.Buffers;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace MessagePack
{
	/// <summary>
	/// A fast access struct that wraps <see cref="T:System.Buffers.IBufferWriter`1" />.
	/// </summary>
	// Token: 0x02000010 RID: 16
	internal ref struct BufferWriter
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:MessagePack.BufferWriter" /> struct.
		/// </summary>
		/// <param name="output">The <see cref="T:System.Buffers.IBufferWriter`1" /> to be wrapped.</param>
		// Token: 0x060000BE RID: 190 RVA: 0x000064A8 File Offset: 0x000046A8
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public BufferWriter(IBufferWriter<byte> output)
		{
			this._buffered = 0;
			this._bytesCommitted = 0L;
			if (output == null)
			{
				throw new ArgumentNullException("output");
			}
			this._output = output;
			this._sequencePool = null;
			this._rental = default(SequencePool.Rental);
			Memory<byte> memoryCheckResult = this._output.GetMemoryCheckResult(0);
			MemoryMarshal.TryGetArray<byte>(memoryCheckResult, out this._segment);
			this._span = memoryCheckResult.Span;
		}

		/// <summary>
		/// Initializes a new instance of the <see cref="T:MessagePack.BufferWriter" /> struct.
		/// </summary>
		/// <param name="sequencePool">The pool from which to draw an <see cref="T:System.Buffers.IBufferWriter`1" /> if required..</param>
		/// <param name="array">An array to start with so we can avoid accessing the <paramref name="sequencePool" /> if possible.</param>
		// Token: 0x060000BF RID: 191 RVA: 0x0000651C File Offset: 0x0000471C
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		internal BufferWriter(SequencePool sequencePool, byte[] array)
		{
			this._buffered = 0;
			this._bytesCommitted = 0L;
			if (sequencePool == null)
			{
				throw new ArgumentNullException("sequencePool");
			}
			this._sequencePool = sequencePool;
			this._rental = default(SequencePool.Rental);
			this._output = null;
			this._segment = new ArraySegment<byte>(array);
			this._span = this._segment.AsSpan<byte>();
		}

		/// <summary>
		/// Gets the result of the last call to <see cref="M:System.Buffers.IBufferWriter`1.GetSpan(System.Int32)" />.
		/// </summary>
		// Token: 0x17000014 RID: 20
		// (get) Token: 0x060000C0 RID: 192 RVA: 0x0000657E File Offset: 0x0000477E
		public Span<byte> Span
		{
			get
			{
				return this._span;
			}
		}

		/// <summary>
		/// Gets the total number of bytes written with this writer.
		/// </summary>
		// Token: 0x17000015 RID: 21
		// (get) Token: 0x060000C1 RID: 193 RVA: 0x00006586 File Offset: 0x00004786
		public long BytesCommitted
		{
			get
			{
				return this._bytesCommitted;
			}
		}

		/// <summary>
		/// Gets the <see cref="T:System.Buffers.IBufferWriter`1" /> underlying this instance.
		/// </summary>
		// Token: 0x17000016 RID: 22
		// (get) Token: 0x060000C2 RID: 194 RVA: 0x0000658E File Offset: 0x0000478E
		internal IBufferWriter<byte> UnderlyingWriter
		{
			get
			{
				return this._output;
			}
		}

		// Token: 0x17000017 RID: 23
		// (get) Token: 0x060000C3 RID: 195 RVA: 0x00006596 File Offset: 0x00004796
		internal SequencePool.Rental SequenceRental
		{
			get
			{
				return this._rental;
			}
		}

		// Token: 0x060000C4 RID: 196 RVA: 0x0000659E File Offset: 0x0000479E
		public Span<byte> GetSpan(int sizeHint)
		{
			this.Ensure(sizeHint);
			return this.Span;
		}

		// Token: 0x060000C5 RID: 197 RVA: 0x000065B0 File Offset: 0x000047B0
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public ref byte GetPointer(int sizeHint)
		{
			this.Ensure(sizeHint);
			if (this._segment.Array != null)
			{
				return ref this._segment.Array[checked(this._segment.Offset + this._buffered)];
			}
			return this._span.GetPinnableReference();
		}

		/// <summary>
		/// Calls <see cref="M:System.Buffers.IBufferWriter`1.Advance(System.Int32)" /> on the underlying writer
		/// with the number of uncommitted bytes.
		/// </summary>
		// Token: 0x060000C6 RID: 198 RVA: 0x00006600 File Offset: 0x00004800
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public void Commit()
		{
			int buffered = this._buffered;
			checked
			{
				if (buffered > 0)
				{
					this.MigrateToSequence();
					this._bytesCommitted += unchecked((long)buffered);
					this._buffered = 0;
					this._output.Advance(buffered);
					this._span = default(Span<byte>);
				}
			}
		}

		/// <summary>
		/// Used to indicate that part of the buffer has been written to.
		/// </summary>
		/// <param name="count">The number of bytes written to.</param>
		// Token: 0x060000C7 RID: 199 RVA: 0x0000664C File Offset: 0x0000484C
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public void Advance(int count)
		{
			checked
			{
				this._buffered += count;
				this._span = this._span.Slice(count);
			}
		}

		/// <summary>
		/// Copies the caller's buffer into this writer and calls <see cref="M:MessagePack.BufferWriter.Advance(System.Int32)" /> with the length of the source buffer.
		/// </summary>
		/// <param name="source">The buffer to copy in.</param>
		// Token: 0x060000C8 RID: 200 RVA: 0x0000666E File Offset: 0x0000486E
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public void Write(ReadOnlySpan<byte> source)
		{
			if (this._span.Length >= source.Length)
			{
				source.CopyTo(this._span);
				this.Advance(source.Length);
				return;
			}
			this.WriteMultiBuffer(source);
		}

		/// <summary>
		/// Acquires a new buffer if necessary to ensure that some given number of bytes can be written to a single buffer.
		/// </summary>
		/// <param name="count">The number of bytes that must be allocated in a single buffer.</param>
		// Token: 0x060000C9 RID: 201 RVA: 0x000066A6 File Offset: 0x000048A6
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public void Ensure(int count = 1)
		{
			if (this._span.Length < count)
			{
				this.EnsureMore(count);
			}
		}

		/// <summary>
		/// Gets the span to the bytes written if they were never committed to the underlying buffer writer.
		/// </summary>
		/// <param name="span"></param>
		/// <returns></returns>
		// Token: 0x060000CA RID: 202 RVA: 0x000066BD File Offset: 0x000048BD
		internal bool TryGetUncommittedSpan(out ReadOnlySpan<byte> span)
		{
			if (this._sequencePool != null)
			{
				span = this._segment.AsSpan(0, this._buffered);
				return true;
			}
			span = default(ReadOnlySpan<byte>);
			return false;
		}

		/// <summary>
		/// Gets a fresh span to write to, with an optional minimum size.
		/// </summary>
		/// <param name="count">The minimum size for the next requested buffer.</param>
		// Token: 0x060000CB RID: 203 RVA: 0x000066F0 File Offset: 0x000048F0
		[MethodImpl(MethodImplOptions.NoInlining)]
		private void EnsureMore(int count = 0)
		{
			if (this._buffered > 0)
			{
				this.Commit();
			}
			else
			{
				this.MigrateToSequence();
			}
			Memory<byte> memoryCheckResult = this._output.GetMemoryCheckResult(count);
			MemoryMarshal.TryGetArray<byte>(memoryCheckResult, out this._segment);
			this._span = memoryCheckResult.Span;
		}

		/// <summary>
		/// Copies the caller's buffer into this writer, potentially across multiple buffers from the underlying writer.
		/// </summary>
		/// <param name="source">The buffer to copy into this writer.</param>
		// Token: 0x060000CC RID: 204 RVA: 0x00006740 File Offset: 0x00004940
		private void WriteMultiBuffer(ReadOnlySpan<byte> source)
		{
			int num = 0;
			int i = source.Length;
			checked
			{
				while (i > 0)
				{
					if (this._span.Length == 0)
					{
						this.EnsureMore(0);
					}
					int num2 = Math.Min(i, this._span.Length);
					source.Slice(num, num2).CopyTo(this._span);
					num += num2;
					i -= num2;
					this.Advance(num2);
				}
			}
		}

		// Token: 0x060000CD RID: 205 RVA: 0x000067AC File Offset: 0x000049AC
		private void MigrateToSequence()
		{
			if (this._sequencePool != null)
			{
				this._rental = this._sequencePool.Rent();
				this._output = this._rental.Value;
				Span<byte> span = this._output.GetSpan(this._buffered);
				this._segment.AsSpan(0, this._buffered).CopyTo(span);
				this._sequencePool = null;
			}
		}

		/// <summary>
		/// The underlying <see cref="T:System.Buffers.IBufferWriter`1" />.
		/// </summary>
		// Token: 0x04000035 RID: 53
		private IBufferWriter<byte> _output;

		/// <summary>
		/// The result of the last call to <see cref="M:System.Buffers.IBufferWriter`1.GetSpan(System.Int32)" />, less any bytes already "consumed" with <see cref="M:MessagePack.BufferWriter.Advance(System.Int32)" />.
		/// Backing field for the <see cref="P:MessagePack.BufferWriter.Span" /> property.
		/// </summary>
		// Token: 0x04000036 RID: 54
		private Span<byte> _span;

		/// <summary>
		/// The result of the last call to <see cref="M:System.Buffers.IBufferWriter`1.GetMemory(System.Int32)" />, less any bytes already "consumed" with <see cref="M:MessagePack.BufferWriter.Advance(System.Int32)" />.
		/// </summary>
		// Token: 0x04000037 RID: 55
		private ArraySegment<byte> _segment;

		/// <summary>
		/// The number of uncommitted bytes (all the calls to <see cref="M:MessagePack.BufferWriter.Advance(System.Int32)" /> since the last call to <see cref="M:MessagePack.BufferWriter.Commit" />).
		/// </summary>
		// Token: 0x04000038 RID: 56
		private int _buffered;

		/// <summary>
		/// The total number of bytes written with this writer.
		/// Backing field for the <see cref="P:MessagePack.BufferWriter.BytesCommitted" /> property.
		/// </summary>
		// Token: 0x04000039 RID: 57
		private long _bytesCommitted;

		// Token: 0x0400003A RID: 58
		private SequencePool _sequencePool;

		// Token: 0x0400003B RID: 59
		private SequencePool.Rental _rental;
	}
}
