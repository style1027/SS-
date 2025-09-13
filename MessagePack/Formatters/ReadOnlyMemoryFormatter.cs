using System;

namespace MessagePack.Formatters
{
	// Token: 0x020000CE RID: 206
	public sealed class ReadOnlyMemoryFormatter<T> : IMessagePackFormatter<ReadOnlyMemory<T>>, IMessagePackFormatter
	{
		// Token: 0x060004C5 RID: 1221 RVA: 0x000192D4 File Offset: 0x000174D4
		public unsafe void Serialize(ref MessagePackWriter writer, ReadOnlyMemory<T> value, MessagePackSerializerOptions options)
		{
			IMessagePackFormatter<T> formatterWithVerify = options.Resolver.GetFormatterWithVerify<T>();
			ReadOnlySpan<T> span = value.Span;
			writer.WriteArrayHeader(span.Length);
			checked
			{
				for (int i = 0; i < span.Length; i++)
				{
					writer.CancellationToken.ThrowIfCancellationRequested();
					formatterWithVerify.Serialize(ref writer, *span[i], options);
				}
			}
		}

		// Token: 0x060004C6 RID: 1222 RVA: 0x00019337 File Offset: 0x00017537
		public ReadOnlyMemory<T> Deserialize(ref MessagePackReader reader, MessagePackSerializerOptions options)
		{
			return options.Resolver.GetFormatterWithVerify<T[]>().Deserialize(ref reader, options);
		}
	}
}
