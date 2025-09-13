using System;
using System.Collections.Immutable;
using MessagePack.Formatters;

namespace MessagePack.ImmutableCollection
{
	// Token: 0x0200006E RID: 110
	public class ImmutableSortedDictionaryFormatter<TKey, TValue> : DictionaryFormatterBase<TKey, TValue, ImmutableSortedDictionary<TKey, TValue>.Builder, ImmutableSortedDictionary<TKey, TValue>.Enumerator, ImmutableSortedDictionary<TKey, TValue>>
	{
		// Token: 0x0600035A RID: 858 RVA: 0x0001617D File Offset: 0x0001437D
		protected override void Add(ImmutableSortedDictionary<TKey, TValue>.Builder collection, int index, TKey key, TValue value, MessagePackSerializerOptions options)
		{
			collection.Add(key, value);
		}

		// Token: 0x0600035B RID: 859 RVA: 0x00016188 File Offset: 0x00014388
		protected override ImmutableSortedDictionary<TKey, TValue> Complete(ImmutableSortedDictionary<TKey, TValue>.Builder intermediateCollection)
		{
			return intermediateCollection.ToImmutable();
		}

		// Token: 0x0600035C RID: 860 RVA: 0x00016190 File Offset: 0x00014390
		protected override ImmutableSortedDictionary<TKey, TValue>.Builder Create(int count, MessagePackSerializerOptions options)
		{
			return ImmutableSortedDictionary.CreateBuilder<TKey, TValue>();
		}

		// Token: 0x0600035D RID: 861 RVA: 0x00016197 File Offset: 0x00014397
		protected override ImmutableSortedDictionary<TKey, TValue>.Enumerator GetSourceEnumerator(ImmutableSortedDictionary<TKey, TValue> source)
		{
			return source.GetEnumerator();
		}
	}
}
