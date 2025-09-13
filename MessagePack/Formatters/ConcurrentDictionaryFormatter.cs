using System;
using System.Collections.Concurrent;

namespace MessagePack.Formatters
{
	// Token: 0x02000101 RID: 257
	public sealed class ConcurrentDictionaryFormatter<TKey, TValue> : DictionaryFormatterBase<TKey, TValue, ConcurrentDictionary<TKey, TValue>>
	{
		// Token: 0x0600058F RID: 1423 RVA: 0x0001A9CE File Offset: 0x00018BCE
		protected override void Add(ConcurrentDictionary<TKey, TValue> collection, int index, TKey key, TValue value, MessagePackSerializerOptions options)
		{
			collection.TryAdd(key, value);
		}

		// Token: 0x06000590 RID: 1424 RVA: 0x0001A9DA File Offset: 0x00018BDA
		protected override ConcurrentDictionary<TKey, TValue> Create(int count, MessagePackSerializerOptions options)
		{
			return new ConcurrentDictionary<TKey, TValue>(options.Security.GetEqualityComparer<TKey>());
		}
	}
}
