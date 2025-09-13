using System;
using System.Collections.Generic;

namespace MessagePack.Formatters
{
	// Token: 0x020000FD RID: 253
	public sealed class SortedListFormatter<TKey, TValue> : DictionaryFormatterBase<TKey, TValue, SortedList<TKey, TValue>>
	{
		// Token: 0x0600057F RID: 1407 RVA: 0x0001A937 File Offset: 0x00018B37
		protected override void Add(SortedList<TKey, TValue> collection, int index, TKey key, TValue value, MessagePackSerializerOptions options)
		{
			collection.Add(key, value);
		}

		// Token: 0x06000580 RID: 1408 RVA: 0x0001A942 File Offset: 0x00018B42
		protected override SortedList<TKey, TValue> Create(int count, MessagePackSerializerOptions options)
		{
			return new SortedList<TKey, TValue>(count);
		}
	}
}
