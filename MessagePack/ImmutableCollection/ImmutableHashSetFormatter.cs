using System;
using System.Collections.Immutable;
using MessagePack.Formatters;

namespace MessagePack.ImmutableCollection
{
	// Token: 0x0200006D RID: 109
	public class ImmutableHashSetFormatter<T> : CollectionFormatterBase<T, ImmutableHashSet<T>.Builder, ImmutableHashSet<T>.Enumerator, ImmutableHashSet<T>>
	{
		// Token: 0x06000355 RID: 853 RVA: 0x00016149 File Offset: 0x00014349
		protected override void Add(ImmutableHashSet<T>.Builder collection, int index, T value, MessagePackSerializerOptions options)
		{
			collection.Add(value);
		}

		// Token: 0x06000356 RID: 854 RVA: 0x00016153 File Offset: 0x00014353
		protected override ImmutableHashSet<T> Complete(ImmutableHashSet<T>.Builder intermediateCollection)
		{
			return intermediateCollection.ToImmutable();
		}

		// Token: 0x06000357 RID: 855 RVA: 0x0001615B File Offset: 0x0001435B
		protected override ImmutableHashSet<T>.Builder Create(int count, MessagePackSerializerOptions options)
		{
			return ImmutableHashSet.CreateBuilder<T>(options.Security.GetEqualityComparer<T>());
		}

		// Token: 0x06000358 RID: 856 RVA: 0x0001616D File Offset: 0x0001436D
		protected override ImmutableHashSet<T>.Enumerator GetSourceEnumerator(ImmutableHashSet<T> source)
		{
			return source.GetEnumerator();
		}
	}
}
