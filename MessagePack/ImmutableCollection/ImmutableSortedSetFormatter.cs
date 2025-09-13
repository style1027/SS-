using System;
using System.Collections.Immutable;
using MessagePack.Formatters;

namespace MessagePack.ImmutableCollection
{
	// Token: 0x0200006F RID: 111
	public class ImmutableSortedSetFormatter<T> : CollectionFormatterBase<T, ImmutableSortedSet<T>.Builder, ImmutableSortedSet<T>.Enumerator, ImmutableSortedSet<T>>
	{
		// Token: 0x0600035F RID: 863 RVA: 0x000161A7 File Offset: 0x000143A7
		protected override void Add(ImmutableSortedSet<T>.Builder collection, int index, T value, MessagePackSerializerOptions options)
		{
			collection.Add(value);
		}

		// Token: 0x06000360 RID: 864 RVA: 0x000161B1 File Offset: 0x000143B1
		protected override ImmutableSortedSet<T> Complete(ImmutableSortedSet<T>.Builder intermediateCollection)
		{
			return intermediateCollection.ToImmutable();
		}

		// Token: 0x06000361 RID: 865 RVA: 0x000161B9 File Offset: 0x000143B9
		protected override ImmutableSortedSet<T>.Builder Create(int count, MessagePackSerializerOptions options)
		{
			return ImmutableSortedSet.CreateBuilder<T>();
		}

		// Token: 0x06000362 RID: 866 RVA: 0x000161C0 File Offset: 0x000143C0
		protected override ImmutableSortedSet<T>.Enumerator GetSourceEnumerator(ImmutableSortedSet<T> source)
		{
			return source.GetEnumerator();
		}
	}
}
