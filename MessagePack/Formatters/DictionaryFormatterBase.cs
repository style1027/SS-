using System;
using System.Collections.Generic;

namespace MessagePack.Formatters
{
	// Token: 0x020000F6 RID: 246
	public abstract class DictionaryFormatterBase<TKey, TValue, TIntermediate, TEnumerator, TDictionary> : IMessagePackFormatter<TDictionary>, IMessagePackFormatter where TEnumerator : IEnumerator<KeyValuePair<TKey, TValue>> where TDictionary : IEnumerable<KeyValuePair<TKey, TValue>>
	{
		// Token: 0x06000564 RID: 1380 RVA: 0x0001A694 File Offset: 0x00018894
		public void Serialize(ref MessagePackWriter writer, TDictionary value, MessagePackSerializerOptions options)
		{
			if (value == null)
			{
				writer.WriteNil();
				return;
			}
			IFormatterResolver resolver = options.Resolver;
			IMessagePackFormatter<TKey> formatterWithVerify = resolver.GetFormatterWithVerify<TKey>();
			IMessagePackFormatter<TValue> formatterWithVerify2 = resolver.GetFormatterWithVerify<TValue>();
			ICollection<KeyValuePair<TKey, TValue>> collection = value as ICollection<KeyValuePair<TKey, TValue>>;
			int count;
			if (collection != null)
			{
				count = collection.Count;
			}
			else
			{
				IReadOnlyCollection<KeyValuePair<TKey, TValue>> readOnlyCollection = value as IReadOnlyCollection<KeyValuePair<TKey, TValue>>;
				if (readOnlyCollection == null)
				{
					throw new MessagePackSerializationException("DictionaryFormatterBase's TDictionary supports only ICollection<KVP> or IReadOnlyCollection<KVP>");
				}
				count = readOnlyCollection.Count;
			}
			writer.WriteMapHeader(count);
			TEnumerator sourceEnumerator = this.GetSourceEnumerator(value);
			try
			{
				while (sourceEnumerator.MoveNext())
				{
					writer.CancellationToken.ThrowIfCancellationRequested();
					KeyValuePair<TKey, TValue> keyValuePair = sourceEnumerator.Current;
					formatterWithVerify.Serialize(ref writer, keyValuePair.Key, options);
					formatterWithVerify2.Serialize(ref writer, keyValuePair.Value, options);
				}
			}
			finally
			{
				sourceEnumerator.Dispose();
			}
		}

		// Token: 0x06000565 RID: 1381 RVA: 0x0001A780 File Offset: 0x00018980
		public TDictionary Deserialize(ref MessagePackReader reader, MessagePackSerializerOptions options)
		{
			if (reader.TryReadNil())
			{
				return default(TDictionary);
			}
			IFormatterResolver resolver = options.Resolver;
			IMessagePackFormatter<TKey> formatterWithVerify = resolver.GetFormatterWithVerify<TKey>();
			IMessagePackFormatter<TValue> formatterWithVerify2 = resolver.GetFormatterWithVerify<TValue>();
			int num = reader.ReadMapHeader();
			TIntermediate tintermediate = this.Create(num, options);
			options.Security.DepthStep(ref reader);
			checked
			{
				try
				{
					for (int i = 0; i < num; i++)
					{
						reader.CancellationToken.ThrowIfCancellationRequested();
						TKey key = formatterWithVerify.Deserialize(ref reader, options);
						TValue value = formatterWithVerify2.Deserialize(ref reader, options);
						this.Add(tintermediate, i, key, value, options);
					}
				}
				finally
				{
					int depth = reader.Depth;
					reader.Depth = depth - 1;
				}
				return this.Complete(tintermediate);
			}
		}

		// Token: 0x06000566 RID: 1382
		protected abstract TEnumerator GetSourceEnumerator(TDictionary source);

		// Token: 0x06000567 RID: 1383
		protected abstract TIntermediate Create(int count, MessagePackSerializerOptions options);

		// Token: 0x06000568 RID: 1384
		protected abstract void Add(TIntermediate collection, int index, TKey key, TValue value, MessagePackSerializerOptions options);

		// Token: 0x06000569 RID: 1385
		protected abstract TDictionary Complete(TIntermediate intermediateCollection);
	}
}
