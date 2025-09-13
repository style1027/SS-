using System;
using System.Buffers;

namespace MessagePack
{
	/// <summary>
	/// Internal utilities and extension methods for various external types.
	/// </summary>
	// Token: 0x0200002E RID: 46
	internal static class Utilities
	{
		// Token: 0x060001C0 RID: 448 RVA: 0x0000A390 File Offset: 0x00008590
		internal static byte[] GetWriterBytes<TArg>(TArg arg, Utilities.GetWriterBytesAction<TArg> action, SequencePool pool)
		{
			byte[] result;
			using (SequencePool.Rental rental = pool.Rent())
			{
				MessagePackWriter messagePackWriter = new MessagePackWriter(rental.Value);
				action(ref messagePackWriter, arg);
				messagePackWriter.Flush();
				ReadOnlySequence<byte> asReadOnlySequence = rental.Value.AsReadOnlySequence;
				result = asReadOnlySequence.ToArray<byte>();
			}
			return result;
		}

		// Token: 0x060001C1 RID: 449 RVA: 0x0000A3F8 File Offset: 0x000085F8
		internal static Memory<T> GetMemoryCheckResult<T>(this IBufferWriter<T> bufferWriter, int size = 0)
		{
			Memory<T> memory = bufferWriter.GetMemory(size);
			if (memory.IsEmpty)
			{
				throw new InvalidOperationException("The underlying IBufferWriter<byte>.GetMemory(int) method returned an empty memory block, which is not allowed. This is a bug in " + bufferWriter.GetType().FullName);
			}
			return memory;
		}

		/// <summary>
		/// A value indicating whether we're running on mono.
		/// </summary>
		// Token: 0x040000D6 RID: 214
		internal static readonly bool IsMono = Type.GetType("Mono.Runtime") != null;

		// Token: 0x02000143 RID: 323
		// (Invoke) Token: 0x0600068E RID: 1678
		internal delegate void GetWriterBytesAction<TArg>(ref MessagePackWriter writer, TArg argument);
	}
}
