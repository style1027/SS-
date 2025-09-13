using System;
using System.Buffers;

namespace MessagePack.Formatters
{
	// Token: 0x020000CF RID: 207
	public sealed class ReadOnlySequenceFormatter<T> : IMessagePackFormatter<ReadOnlySequence<T>>, IMessagePackFormatter
	{
		// Token: 0x060004C8 RID: 1224 RVA: 0x00019358 File Offset: 0x00017558
		public unsafe void Serialize(ref MessagePackWriter writer, ReadOnlySequence<T> value, MessagePackSerializerOptions options)
		{
			IMessagePackFormatter<T> formatterWithVerify = options.Resolver.GetFormatterWithVerify<T>();
			checked
			{
				writer.WriteArrayHeader((int)value.Length);
				foreach (ReadOnlyMemory<T> readOnlyMemory in value)
				{
					ReadOnlySpan<T> span = readOnlyMemory.Span;
					for (int i = 0; i < span.Length; i++)
					{
						writer.CancellationToken.ThrowIfCancellationRequested();
						formatterWithVerify.Serialize(ref writer, *span[i], options);
					}
				}
			}
		}

		// Token: 0x060004C9 RID: 1225 RVA: 0x000193DD File Offset: 0x000175DD
		public ReadOnlySequence<T> Deserialize(ref MessagePackReader reader, MessagePackSerializerOptions options)
		{
			return new ReadOnlySequence<T>(options.Resolver.GetFormatterWithVerify<T[]>().Deserialize(ref reader, options));
		}
	}
}
