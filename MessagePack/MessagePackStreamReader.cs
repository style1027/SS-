using System;
using System.Buffers;
using System.Collections.Generic;
using System.IO;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using Nerdbank.Streams;

namespace MessagePack
{
	/// <summary>
	/// Reads one or more messagepack data structures from a <see cref="T:System.IO.Stream" />.
	/// </summary>
	/// <remarks>
	/// This class is *not* thread-safe. Do not call more than one member at once and be sure any call completes (including asynchronous tasks)
	/// before calling the next one.
	/// </remarks>
	// Token: 0x0200000F RID: 15
	public class MessagePackStreamReader : IDisposable
	{
		/// <summary>
		/// Reads the next messagepack array header.
		/// </summary>
		/// <param name="cancellationToken">A cancellation token.</param>
		/// <returns>
		/// A task whose result is the length of the next array from the stream.
		/// </returns>
		/// <remarks>
		/// Any extra bytes read (between the last complete message and the end of the stream) will be available via the <see cref="P:MessagePack.MessagePackStreamReader.RemainingBytes" /> property.
		/// </remarks>
		// Token: 0x060000AD RID: 173 RVA: 0x0000610C File Offset: 0x0000430C
		public ValueTask<int> ReadArrayHeaderAsync(CancellationToken cancellationToken)
		{
			MessagePackStreamReader.<ReadArrayHeaderAsync>d__0 <ReadArrayHeaderAsync>d__;
			<ReadArrayHeaderAsync>d__.<>t__builder = AsyncValueTaskMethodBuilder<int>.Create();
			<ReadArrayHeaderAsync>d__.<>4__this = this;
			<ReadArrayHeaderAsync>d__.cancellationToken = cancellationToken;
			<ReadArrayHeaderAsync>d__.<>1__state = -1;
			<ReadArrayHeaderAsync>d__.<>t__builder.Start<MessagePackStreamReader.<ReadArrayHeaderAsync>d__0>(ref <ReadArrayHeaderAsync>d__);
			return <ReadArrayHeaderAsync>d__.<>t__builder.Task;
		}

		/// <summary>
		/// Reads the next messagepack array and produces each element individually.
		/// </summary>
		/// <param name="cancellationToken">A cancellation token.</param>
		/// <returns>
		/// A task whose result is the next whole data structure from the stream, or <c>null</c> if the stream ends.
		/// The returned sequence is valid until this <see cref="T:MessagePack.MessagePackStreamReader" /> is disposed or
		/// until this method is called again, whichever comes first.
		/// </returns>
		/// <remarks>
		/// When <c>null</c> is the result of the returned task,
		/// any extra bytes read (between the last complete message and the end of the stream) will be available via the <see cref="P:MessagePack.MessagePackStreamReader.RemainingBytes" /> property.
		/// </remarks>
		// Token: 0x060000AE RID: 174 RVA: 0x00006157 File Offset: 0x00004357
		[AsyncIteratorStateMachine(typeof(MessagePackStreamReader.<ReadArrayAsync>d__1))]
		public IAsyncEnumerable<ReadOnlySequence<byte>> ReadArrayAsync([EnumeratorCancellation] CancellationToken cancellationToken)
		{
			MessagePackStreamReader.<ReadArrayAsync>d__1 <ReadArrayAsync>d__ = new MessagePackStreamReader.<ReadArrayAsync>d__1(-2);
			<ReadArrayAsync>d__.<>4__this = this;
			<ReadArrayAsync>d__.<>3__cancellationToken = cancellationToken;
			return <ReadArrayAsync>d__;
		}

		/// <summary>
		/// Reads an array header from <see cref="P:MessagePack.MessagePackStreamReader.ReadData" /> if there are enough bytes to do so.
		/// </summary>
		/// <param name="length">Receives the length of the array, if its header could be read.</param>
		/// <returns><c>true</c> if the array header was found and complete; <c>false</c> if there were insufficient bytes to read the header.</returns>
		/// <exception cref="T:MessagePack.MessagePackSerializationException">Thrown if the next msgpack structure is not an array header.</exception>
		// Token: 0x060000AF RID: 175 RVA: 0x00006170 File Offset: 0x00004370
		private bool TryReadArrayHeader(out int length)
		{
			if (this.ReadData.Length > 0L)
			{
				ReadOnlySequence<byte> readOnlySequence = this.ReadData;
				MessagePackReader messagePackReader = new MessagePackReader(ref readOnlySequence);
				if (messagePackReader.TryReadArrayHeader(out length))
				{
					this.endOfLastMessage = new SequencePosition?(messagePackReader.Position);
					return true;
				}
			}
			length = 0;
			return false;
		}

		/// <summary>
		/// Reads the next messagepack map header.
		/// </summary>
		/// <param name="cancellationToken">A cancellation token.</param>
		/// <returns>
		/// A task whose result is the size of the next map from the stream.
		/// </returns>
		/// <remarks>
		/// Any extra bytes read (between the last complete message and the end of the stream) will be available via the <see cref="P:MessagePack.MessagePackStreamReader.RemainingBytes" /> property.
		/// </remarks>
		// Token: 0x060000B0 RID: 176 RVA: 0x000061C4 File Offset: 0x000043C4
		public ValueTask<int> ReadMapHeaderAsync(CancellationToken cancellationToken)
		{
			MessagePackStreamReader.<ReadMapHeaderAsync>d__3 <ReadMapHeaderAsync>d__;
			<ReadMapHeaderAsync>d__.<>t__builder = AsyncValueTaskMethodBuilder<int>.Create();
			<ReadMapHeaderAsync>d__.<>4__this = this;
			<ReadMapHeaderAsync>d__.cancellationToken = cancellationToken;
			<ReadMapHeaderAsync>d__.<>1__state = -1;
			<ReadMapHeaderAsync>d__.<>t__builder.Start<MessagePackStreamReader.<ReadMapHeaderAsync>d__3>(ref <ReadMapHeaderAsync>d__);
			return <ReadMapHeaderAsync>d__.<>t__builder.Task;
		}

		/// <summary>
		/// Reads a map header from <see cref="P:MessagePack.MessagePackStreamReader.ReadData" /> if there are enough bytes to do so.
		/// </summary>
		/// <param name="count">Receives the size of the map, if its header could be read.</param>
		/// <returns><c>true</c> if the map header was found and complete; <c>false</c> if there were insufficient bytes to read the header.</returns>
		/// <exception cref="T:MessagePack.MessagePackSerializationException">Thrown if the next msgpack structure is not a map header.</exception>
		// Token: 0x060000B1 RID: 177 RVA: 0x00006210 File Offset: 0x00004410
		private bool TryReadMapHeader(out int count)
		{
			if (this.ReadData.Length > 0L)
			{
				ReadOnlySequence<byte> readOnlySequence = this.ReadData;
				MessagePackReader messagePackReader = new MessagePackReader(ref readOnlySequence);
				if (messagePackReader.TryReadMapHeader(out count))
				{
					this.endOfLastMessage = new SequencePosition?(messagePackReader.Position);
					return true;
				}
			}
			count = 0;
			return false;
		}

		/// <summary>
		/// Initializes a new instance of the <see cref="T:MessagePack.MessagePackStreamReader" /> class.
		/// </summary>
		/// <param name="stream">The stream to read from. This stream will be disposed of when this <see cref="T:MessagePack.MessagePackStreamReader" /> is disposed.</param>
		// Token: 0x060000B2 RID: 178 RVA: 0x00006262 File Offset: 0x00004462
		public MessagePackStreamReader(Stream stream) : this(stream, false)
		{
		}

		/// <summary>
		/// Initializes a new instance of the <see cref="T:MessagePack.MessagePackStreamReader" /> class.
		/// </summary>
		/// <param name="stream">The stream to read from.</param>
		/// <param name="leaveOpen">If true, leaves the stream open after this <see cref="T:MessagePack.MessagePackStreamReader" /> is disposed; otherwise, false.</param>
		// Token: 0x060000B3 RID: 179 RVA: 0x0000626C File Offset: 0x0000446C
		public MessagePackStreamReader(Stream stream, bool leaveOpen) : this(stream, leaveOpen, SequencePool.Shared)
		{
		}

		/// <summary>
		/// Initializes a new instance of the <see cref="T:MessagePack.MessagePackStreamReader" /> class.
		/// </summary>
		/// <param name="stream">The stream to read from.</param>
		/// <param name="leaveOpen">If true, leaves the stream open after this <see cref="T:MessagePack.MessagePackStreamReader" /> is disposed; otherwise, false.</param>
		/// <param name="sequencePool">The pool to rent a <see cref="T:Nerdbank.Streams.Sequence`1" /> object from.</param>
		// Token: 0x060000B4 RID: 180 RVA: 0x0000627B File Offset: 0x0000447B
		public MessagePackStreamReader(Stream stream, bool leaveOpen, SequencePool sequencePool)
		{
			if (sequencePool == null)
			{
				throw new ArgumentNullException("sequencePool");
			}
			if (stream == null)
			{
				throw new ArgumentNullException("stream");
			}
			this.stream = stream;
			this.leaveOpen = leaveOpen;
			this.sequenceRental = sequencePool.Rent();
		}

		/// <summary>
		/// Gets any bytes that have been read since the last complete message returned from <see cref="M:MessagePack.MessagePackStreamReader.ReadAsync(System.Threading.CancellationToken)" />.
		/// </summary>
		// Token: 0x17000012 RID: 18
		// (get) Token: 0x060000B5 RID: 181 RVA: 0x000062BC File Offset: 0x000044BC
		public ReadOnlySequence<byte> RemainingBytes
		{
			get
			{
				if (this.endOfLastMessage == null)
				{
					return this.ReadData.AsReadOnlySequence;
				}
				return this.ReadData.AsReadOnlySequence.Slice(this.endOfLastMessage.Value);
			}
		}

		/// <summary>
		/// Gets the sequence that we read data from the <see cref="F:MessagePack.MessagePackStreamReader.stream" /> into.
		/// </summary>
		// Token: 0x17000013 RID: 19
		// (get) Token: 0x060000B6 RID: 182 RVA: 0x00006300 File Offset: 0x00004500
		private Sequence<byte> ReadData
		{
			get
			{
				return this.sequenceRental.Value;
			}
		}

		/// <summary>
		/// Reads the next whole (top-level) messagepack data structure.
		/// </summary>
		/// <param name="cancellationToken">A cancellation token.</param>
		/// <returns>
		/// A task whose result is the next whole data structure from the stream, or <c>null</c> if the stream ends.
		/// The returned sequence is valid until this <see cref="T:MessagePack.MessagePackStreamReader" /> is disposed or
		/// until this method is called again, whichever comes first.
		/// </returns>
		/// <remarks>
		/// When <c>null</c> is the result of the returned task,
		/// any extra bytes read (between the last complete message and the end of the stream) will be available via the <see cref="P:MessagePack.MessagePackStreamReader.RemainingBytes" /> property.
		/// </remarks>
		// Token: 0x060000B7 RID: 183 RVA: 0x00006310 File Offset: 0x00004510
		public ValueTask<ReadOnlySequence<byte>?> ReadAsync(CancellationToken cancellationToken)
		{
			MessagePackStreamReader.<ReadAsync>d__16 <ReadAsync>d__;
			<ReadAsync>d__.<>t__builder = AsyncValueTaskMethodBuilder<ReadOnlySequence<byte>?>.Create();
			<ReadAsync>d__.<>4__this = this;
			<ReadAsync>d__.cancellationToken = cancellationToken;
			<ReadAsync>d__.<>1__state = -1;
			<ReadAsync>d__.<>t__builder.Start<MessagePackStreamReader.<ReadAsync>d__16>(ref <ReadAsync>d__);
			return <ReadAsync>d__.<>t__builder.Task;
		}

		/// <summary>
		/// Arranges for the next read operation to start by reading from the underlying <see cref="T:System.IO.Stream" />
		/// instead of any data buffered from a previous read.
		/// </summary>
		/// <remarks>
		/// This is appropriate if the underlying <see cref="T:System.IO.Stream" /> has been repositioned such that
		/// any previously buffered data is no longer applicable to what the caller wants to read.
		/// </remarks>
		// Token: 0x060000B8 RID: 184 RVA: 0x0000635B File Offset: 0x0000455B
		public void DiscardBufferedData()
		{
			this.sequenceRental.Value.Reset();
			this.endOfLastMessage = null;
		}

		/// <inheritdoc />
		// Token: 0x060000B9 RID: 185 RVA: 0x00006379 File Offset: 0x00004579
		public void Dispose()
		{
			this.Dispose(true);
			GC.SuppressFinalize(this);
		}

		/// <summary>
		/// Disposes of managed and unmanaged resources.
		/// </summary>
		/// <param name="disposing"><see langword="true" /> if this instance is being disposed; <see langword="false" /> if it is being finalized.</param>
		// Token: 0x060000BA RID: 186 RVA: 0x00006388 File Offset: 0x00004588
		protected virtual void Dispose(bool disposing)
		{
			if (disposing)
			{
				if (!this.leaveOpen)
				{
					this.stream.Dispose();
				}
				this.sequenceRental.Dispose();
				this.sequenceRental = default(SequencePool.Rental);
			}
		}

		/// <summary>
		/// Recycle memory from a previously returned message.
		/// </summary>
		// Token: 0x060000BB RID: 187 RVA: 0x000063B7 File Offset: 0x000045B7
		private void RecycleLastMessage()
		{
			if (this.endOfLastMessage != null)
			{
				this.ReadData.AdvanceTo(this.endOfLastMessage.Value);
				this.endOfLastMessage = null;
			}
		}

		/// <summary>
		/// Read more data from the stream into the <see cref="P:MessagePack.MessagePackStreamReader.ReadData" /> buffer.
		/// </summary>
		/// <param name="cancellationToken">A cancellation token.</param>
		/// <returns><c>true</c> if more data was read; <c>false</c> if the end of the stream had already been reached.</returns>
		// Token: 0x060000BC RID: 188 RVA: 0x000063E8 File Offset: 0x000045E8
		private Task<bool> TryReadMoreDataAsync(CancellationToken cancellationToken)
		{
			MessagePackStreamReader.<TryReadMoreDataAsync>d__21 <TryReadMoreDataAsync>d__;
			<TryReadMoreDataAsync>d__.<>t__builder = AsyncTaskMethodBuilder<bool>.Create();
			<TryReadMoreDataAsync>d__.<>4__this = this;
			<TryReadMoreDataAsync>d__.cancellationToken = cancellationToken;
			<TryReadMoreDataAsync>d__.<>1__state = -1;
			<TryReadMoreDataAsync>d__.<>t__builder.Start<MessagePackStreamReader.<TryReadMoreDataAsync>d__21>(ref <TryReadMoreDataAsync>d__);
			return <TryReadMoreDataAsync>d__.<>t__builder.Task;
		}

		/// <summary>
		/// Checks whether the content in <see cref="P:MessagePack.MessagePackStreamReader.ReadData" /> include a complete messagepack structure.
		/// </summary>
		/// <param name="completeMessage">Receives the sequence of the first complete data structure found, if any.</param>
		/// <returns><c>true</c> if a complete data structure was found; <c>false</c> otherwise.</returns>
		// Token: 0x060000BD RID: 189 RVA: 0x00006434 File Offset: 0x00004634
		private bool TryReadNextMessage(out ReadOnlySequence<byte> completeMessage)
		{
			if (this.ReadData.Length > 0L)
			{
				ReadOnlySequence<byte> readOnlySequence = this.ReadData;
				MessagePackReader messagePackReader = new MessagePackReader(ref readOnlySequence);
				if (messagePackReader.TrySkip())
				{
					this.endOfLastMessage = new SequencePosition?(messagePackReader.Position);
					readOnlySequence = messagePackReader.Sequence;
					completeMessage = readOnlySequence.Slice(0, messagePackReader.Position);
					return true;
				}
			}
			completeMessage = default(ReadOnlySequence<byte>);
			return false;
		}

		// Token: 0x04000031 RID: 49
		private readonly Stream stream;

		// Token: 0x04000032 RID: 50
		private readonly bool leaveOpen;

		// Token: 0x04000033 RID: 51
		private SequencePool.Rental sequenceRental;

		// Token: 0x04000034 RID: 52
		private SequencePosition? endOfLastMessage;
	}
}
