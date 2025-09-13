using System;
using System.Buffers;
using System.IO;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;

namespace MessagePack
{
	// Token: 0x0200002B RID: 43
	internal static class StreamPolyfillExtensions
	{
		/// <summary>
		/// Reads from the stream into a memory buffer.
		/// </summary>
		/// <param name="stream">The stream to read from.</param>
		/// <param name="buffer">The buffer to read directly into.</param>
		/// <returns>The number of bytes actually read.</returns>
		// Token: 0x060001B9 RID: 441 RVA: 0x0000A154 File Offset: 0x00008354
		internal static int Read(this Stream stream, Span<byte> buffer)
		{
			if (stream == null)
			{
				throw new ArgumentNullException("stream");
			}
			byte[] array = ArrayPool<byte>.Shared.Rent(buffer.Length);
			int result;
			try
			{
				int num = stream.Read(array, 0, buffer.Length);
				new Span<byte>(array, 0, num).CopyTo(buffer);
				result = num;
			}
			finally
			{
				ArrayPool<byte>.Shared.Return(array, false);
			}
			return result;
		}

		/// <summary>
		/// Reads from the stream into a memory buffer.
		/// </summary>
		/// <param name="stream">The stream to read from.</param>
		/// <param name="buffer">The buffer to read directly into.</param>
		/// <param name="cancellationToken">A cancellation token.</param>
		/// <returns>The number of bytes actually read.</returns>
		/// <devremarks>
		/// This method shamelessly copied from the .NET Core 2.1 Stream class: https://github.com/dotnet/coreclr/blob/a113b1c803783c9d64f1f0e946ff9a853e3bc140/src/System.Private.CoreLib/shared/System/IO/Stream.cs#L366-L391.
		/// </devremarks>
		// Token: 0x060001BA RID: 442 RVA: 0x0000A1C4 File Offset: 0x000083C4
		internal static ValueTask<int> ReadAsync(this Stream stream, Memory<byte> buffer, CancellationToken cancellationToken = default(CancellationToken))
		{
			if (stream == null)
			{
				throw new ArgumentNullException("stream");
			}
			ArraySegment<byte> arraySegment;
			if (MemoryMarshal.TryGetArray<byte>(buffer, out arraySegment))
			{
				return new ValueTask<int>(stream.ReadAsync(arraySegment.Array, arraySegment.Offset, arraySegment.Count, cancellationToken));
			}
			byte[] array = ArrayPool<byte>.Shared.Rent(buffer.Length);
			return StreamPolyfillExtensions.<ReadAsync>g__FinishReadAsync|1_0(stream.ReadAsync(array, 0, buffer.Length, cancellationToken), array, buffer);
		}

		/// <summary>
		/// Writes a span to the stream.
		/// </summary>
		/// <param name="stream">The stream to write to.</param>
		/// <param name="buffer">The buffer to write.</param>
		// Token: 0x060001BB RID: 443 RVA: 0x0000A23C File Offset: 0x0000843C
		internal static void Write(this Stream stream, ReadOnlySpan<byte> buffer)
		{
			if (stream == null)
			{
				throw new ArgumentNullException("stream");
			}
			byte[] array = ArrayPool<byte>.Shared.Rent(buffer.Length);
			try
			{
				buffer.CopyTo(array);
				stream.Write(array, 0, buffer.Length);
			}
			finally
			{
				ArrayPool<byte>.Shared.Return(array, false);
			}
		}

		/// <summary>
		/// Writes a span to the stream.
		/// </summary>
		/// <param name="stream">The stream to write to.</param>
		/// <param name="buffer">The buffer to write.</param>
		/// <param name="cancellationToken">A cancellation token.</param>
		// Token: 0x060001BC RID: 444 RVA: 0x0000A2A4 File Offset: 0x000084A4
		internal static ValueTask WriteAsync(this Stream stream, ReadOnlyMemory<byte> buffer, CancellationToken cancellationToken)
		{
			StreamPolyfillExtensions.<WriteAsync>d__3 <WriteAsync>d__;
			<WriteAsync>d__.<>t__builder = AsyncValueTaskMethodBuilder.Create();
			<WriteAsync>d__.stream = stream;
			<WriteAsync>d__.buffer = buffer;
			<WriteAsync>d__.cancellationToken = cancellationToken;
			<WriteAsync>d__.<>1__state = -1;
			<WriteAsync>d__.<>t__builder.Start<StreamPolyfillExtensions.<WriteAsync>d__3>(ref <WriteAsync>d__);
			return <WriteAsync>d__.<>t__builder.Task;
		}

		// Token: 0x060001BD RID: 445 RVA: 0x0000A2F8 File Offset: 0x000084F8
		[CompilerGenerated]
		internal static ValueTask<int> <ReadAsync>g__FinishReadAsync|1_0(Task<int> readTask, byte[] localBuffer, Memory<byte> localDestination)
		{
			StreamPolyfillExtensions.<<ReadAsync>g__FinishReadAsync|1_0>d <<ReadAsync>g__FinishReadAsync|1_0>d;
			<<ReadAsync>g__FinishReadAsync|1_0>d.<>t__builder = AsyncValueTaskMethodBuilder<int>.Create();
			<<ReadAsync>g__FinishReadAsync|1_0>d.readTask = readTask;
			<<ReadAsync>g__FinishReadAsync|1_0>d.localBuffer = localBuffer;
			<<ReadAsync>g__FinishReadAsync|1_0>d.localDestination = localDestination;
			<<ReadAsync>g__FinishReadAsync|1_0>d.<>1__state = -1;
			<<ReadAsync>g__FinishReadAsync|1_0>d.<>t__builder.Start<StreamPolyfillExtensions.<<ReadAsync>g__FinishReadAsync|1_0>d>(ref <<ReadAsync>g__FinishReadAsync|1_0>d);
			return <<ReadAsync>g__FinishReadAsync|1_0>d.<>t__builder.Task;
		}
	}
}
