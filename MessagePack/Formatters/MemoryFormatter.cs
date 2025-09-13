using System;

namespace MessagePack.Formatters
{
	// Token: 0x020000CD RID: 205
	public sealed class MemoryFormatter<T> : IMessagePackFormatter<Memory<T>>, IMessagePackFormatter
	{
		// Token: 0x060004C2 RID: 1218 RVA: 0x00019299 File Offset: 0x00017499
		public void Serialize(ref MessagePackWriter writer, Memory<T> value, MessagePackSerializerOptions options)
		{
			options.Resolver.GetFormatterWithVerify<ReadOnlyMemory<T>>().Serialize(ref writer, value, options);
		}

		// Token: 0x060004C3 RID: 1219 RVA: 0x000192B3 File Offset: 0x000174B3
		public Memory<T> Deserialize(ref MessagePackReader reader, MessagePackSerializerOptions options)
		{
			return options.Resolver.GetFormatterWithVerify<T[]>().Deserialize(ref reader, options);
		}
	}
}
