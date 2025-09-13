using System;
using System.Collections.Generic;

namespace MessagePack.Formatters
{
	// Token: 0x0200011A RID: 282
	public sealed class KeyValuePairFormatter<TKey, TValue> : IMessagePackFormatter<KeyValuePair<TKey, TValue>>, IMessagePackFormatter
	{
		// Token: 0x060005E9 RID: 1513 RVA: 0x0001C6B6 File Offset: 0x0001A8B6
		public void Serialize(ref MessagePackWriter writer, KeyValuePair<TKey, TValue> value, MessagePackSerializerOptions options)
		{
			writer.WriteArrayHeader(2);
			IFormatterResolver resolver = options.Resolver;
			resolver.GetFormatterWithVerify<TKey>().Serialize(ref writer, value.Key, options);
			resolver.GetFormatterWithVerify<TValue>().Serialize(ref writer, value.Value, options);
		}

		// Token: 0x060005EA RID: 1514 RVA: 0x0001C6EC File Offset: 0x0001A8EC
		public KeyValuePair<TKey, TValue> Deserialize(ref MessagePackReader reader, MessagePackSerializerOptions options)
		{
			if (reader.ReadArrayHeader() != 2)
			{
				throw new MessagePackSerializationException("Invalid KeyValuePair format.");
			}
			IFormatterResolver resolver = options.Resolver;
			options.Security.DepthStep(ref reader);
			KeyValuePair<TKey, TValue> result;
			try
			{
				TKey key = resolver.GetFormatterWithVerify<TKey>().Deserialize(ref reader, options);
				TValue value = resolver.GetFormatterWithVerify<TValue>().Deserialize(ref reader, options);
				result = new KeyValuePair<TKey, TValue>(key, value);
			}
			finally
			{
				int depth = reader.Depth;
				reader.Depth = checked(depth - 1);
			}
			return result;
		}
	}
}
