using System;
using System.Collections.Generic;

namespace MessagePack.Formatters
{
	// Token: 0x020000FE RID: 254
	public sealed class SortedDictionaryFormatter<TKey, TValue> : DictionaryFormatterBase<TKey, TValue, SortedDictionary<TKey, TValue>, SortedDictionary<TKey, TValue>.Enumerator, SortedDictionary<TKey, TValue>>
	{
		// Token: 0x06000582 RID: 1410 RVA: 0x0001A952 File Offset: 0x00018B52
		protected override void Add(SortedDictionary<TKey, TValue> collection, int index, TKey key, TValue value, MessagePackSerializerOptions options)
		{
			collection.Add(key, value);
		}

		// Token: 0x06000583 RID: 1411 RVA: 0x0001A95D File Offset: 0x00018B5D
		protected override SortedDictionary<TKey, TValue> Complete(SortedDictionary<TKey, TValue> intermediateCollection)
		{
			return intermediateCollection;
		}

		// Token: 0x06000584 RID: 1412 RVA: 0x0001A960 File Offset: 0x00018B60
		protected override SortedDictionary<TKey, TValue> Create(int count, MessagePackSerializerOptions options)
		{
			return new SortedDictionary<TKey, TValue>();
		}

		// Token: 0x06000585 RID: 1413 RVA: 0x0001A967 File Offset: 0x00018B67
		protected override SortedDictionary<TKey, TValue>.Enumerator GetSourceEnumerator(SortedDictionary<TKey, TValue> source)
		{
			return source.GetEnumerator();
		}
	}
}
