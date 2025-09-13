using System;

namespace MessagePack.Formatters
{
	// Token: 0x020000D0 RID: 208
	public sealed class ArraySegmentFormatter<T> : IMessagePackFormatter<ArraySegment<T>>, IMessagePackFormatter
	{
		// Token: 0x060004CB RID: 1227 RVA: 0x000193FE File Offset: 0x000175FE
		public void Serialize(ref MessagePackWriter writer, ArraySegment<T> value, MessagePackSerializerOptions options)
		{
			if (value.Array == null)
			{
				writer.WriteNil();
				return;
			}
			options.Resolver.GetFormatterWithVerify<Memory<T>>().Serialize(ref writer, value, options);
		}

		// Token: 0x060004CC RID: 1228 RVA: 0x00019428 File Offset: 0x00017628
		public ArraySegment<T> Deserialize(ref MessagePackReader reader, MessagePackSerializerOptions options)
		{
			if (reader.TryReadNil())
			{
				return default(ArraySegment<T>);
			}
			return new ArraySegment<T>(options.Resolver.GetFormatterWithVerify<T[]>().Deserialize(ref reader, options));
		}
	}
}
