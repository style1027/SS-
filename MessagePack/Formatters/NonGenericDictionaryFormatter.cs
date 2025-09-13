using System;
using System.Collections;

namespace MessagePack.Formatters
{
	// Token: 0x020000E9 RID: 233
	public sealed class NonGenericDictionaryFormatter<T> : IMessagePackFormatter<T>, IMessagePackFormatter where T : class, IDictionary, new()
	{
		// Token: 0x06000533 RID: 1331 RVA: 0x0001A0F0 File Offset: 0x000182F0
		public void Serialize(ref MessagePackWriter writer, T value, MessagePackSerializerOptions options)
		{
			if (value == null)
			{
				writer.WriteNil();
				return;
			}
			IMessagePackFormatter<object> formatterWithVerify = options.Resolver.GetFormatterWithVerify<object>();
			writer.WriteMapHeader(value.Count);
			foreach (object obj in value)
			{
				DictionaryEntry dictionaryEntry = (DictionaryEntry)obj;
				writer.CancellationToken.ThrowIfCancellationRequested();
				formatterWithVerify.Serialize(ref writer, dictionaryEntry.Key, options);
				formatterWithVerify.Serialize(ref writer, dictionaryEntry.Value, options);
			}
		}

		// Token: 0x06000534 RID: 1332 RVA: 0x0001A1A0 File Offset: 0x000183A0
		public T Deserialize(ref MessagePackReader reader, MessagePackSerializerOptions options)
		{
			if (reader.TryReadNil())
			{
				return default(T);
			}
			IMessagePackFormatter<object> formatterWithVerify = options.Resolver.GetFormatterWithVerify<object>();
			int num = reader.ReadMapHeader();
			T t = CollectionHelpers<T, IEqualityComparer>.CreateHashCollection(num, options.Security.GetEqualityComparer());
			options.Security.DepthStep(ref reader);
			checked
			{
				try
				{
					for (int i = 0; i < num; i++)
					{
						reader.CancellationToken.ThrowIfCancellationRequested();
						object key = formatterWithVerify.Deserialize(ref reader, options);
						object value = formatterWithVerify.Deserialize(ref reader, options);
						t.Add(key, value);
					}
				}
				finally
				{
					int depth = reader.Depth;
					reader.Depth = depth - 1;
				}
				return t;
			}
		}
	}
}
