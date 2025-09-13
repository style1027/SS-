using System;
using System.Collections.Immutable;
using MessagePack.Formatters;

namespace MessagePack.ImmutableCollection
{
	// Token: 0x0200006C RID: 108
	public class ImmutableDictionaryFormatter<TKey, TValue> : DictionaryFormatterBase<TKey, TValue, ImmutableDictionary<TKey, TValue>.Builder, ImmutableDictionary<TKey, TValue>.Enumerator, ImmutableDictionary<TKey, TValue>>
	{
		// Token: 0x06000350 RID: 848 RVA: 0x00016114 File Offset: 0x00014314
		protected override void Add(ImmutableDictionary<TKey, TValue>.Builder collection, int index, TKey key, TValue value, MessagePackSerializerOptions options)
		{
			collection.Add(key, value);
		}

		// Token: 0x06000351 RID: 849 RVA: 0x0001611F File Offset: 0x0001431F
		protected override ImmutableDictionary<TKey, TValue> Complete(ImmutableDictionary<TKey, TValue>.Builder intermediateCollection)
		{
			return intermediateCollection.ToImmutable();
		}

		// Token: 0x06000352 RID: 850 RVA: 0x00016127 File Offset: 0x00014327
		protected override ImmutableDictionary<TKey, TValue>.Builder Create(int count, MessagePackSerializerOptions options)
		{
			return ImmutableDictionary.CreateBuilder<TKey, TValue>(options.Security.GetEqualityComparer<TKey>());
		}

		// Token: 0x06000353 RID: 851 RVA: 0x00016139 File Offset: 0x00014339
		protected override ImmutableDictionary<TKey, TValue>.Enumerator GetSourceEnumerator(ImmutableDictionary<TKey, TValue> source)
		{
			return source.GetEnumerator();
		}
	}
}
