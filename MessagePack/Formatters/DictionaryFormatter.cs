using System;
using System.Collections.Generic;

namespace MessagePack.Formatters
{
	// Token: 0x020000F9 RID: 249
	public sealed class DictionaryFormatter<TKey, TValue> : DictionaryFormatterBase<TKey, TValue, Dictionary<TKey, TValue>, Dictionary<TKey, TValue>.Enumerator, Dictionary<TKey, TValue>>
	{
		// Token: 0x0600056F RID: 1391 RVA: 0x0001A86A File Offset: 0x00018A6A
		protected override void Add(Dictionary<TKey, TValue> collection, int index, TKey key, TValue value, MessagePackSerializerOptions options)
		{
			collection.Add(key, value);
		}

		// Token: 0x06000570 RID: 1392 RVA: 0x0001A875 File Offset: 0x00018A75
		protected override Dictionary<TKey, TValue> Complete(Dictionary<TKey, TValue> intermediateCollection)
		{
			return intermediateCollection;
		}

		// Token: 0x06000571 RID: 1393 RVA: 0x0001A878 File Offset: 0x00018A78
		protected override Dictionary<TKey, TValue> Create(int count, MessagePackSerializerOptions options)
		{
			return new Dictionary<TKey, TValue>(count, options.Security.GetEqualityComparer<TKey>());
		}

		// Token: 0x06000572 RID: 1394 RVA: 0x0001A88B File Offset: 0x00018A8B
		protected override Dictionary<TKey, TValue>.Enumerator GetSourceEnumerator(Dictionary<TKey, TValue> source)
		{
			return source.GetEnumerator();
		}
	}
}
