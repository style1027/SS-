using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;

namespace MessagePack.Formatters
{
	// Token: 0x020000FF RID: 255
	public sealed class ReadOnlyDictionaryFormatter<TKey, TValue> : DictionaryFormatterBase<TKey, TValue, Dictionary<TKey, TValue>, ReadOnlyDictionary<TKey, TValue>>
	{
		// Token: 0x06000587 RID: 1415 RVA: 0x0001A977 File Offset: 0x00018B77
		protected override void Add(Dictionary<TKey, TValue> collection, int index, TKey key, TValue value, MessagePackSerializerOptions options)
		{
			collection.Add(key, value);
		}

		// Token: 0x06000588 RID: 1416 RVA: 0x0001A982 File Offset: 0x00018B82
		protected override ReadOnlyDictionary<TKey, TValue> Complete(Dictionary<TKey, TValue> intermediateCollection)
		{
			return new ReadOnlyDictionary<TKey, TValue>(intermediateCollection);
		}

		// Token: 0x06000589 RID: 1417 RVA: 0x0001A98A File Offset: 0x00018B8A
		protected override Dictionary<TKey, TValue> Create(int count, MessagePackSerializerOptions options)
		{
			return new Dictionary<TKey, TValue>(count, options.Security.GetEqualityComparer<TKey>());
		}
	}
}
