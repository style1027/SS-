using System;
using System.Collections.Immutable;
using MessagePack.Formatters;

namespace MessagePack.ImmutableCollection
{
	// Token: 0x02000074 RID: 116
	public class InterfaceImmutableSetFormatter<T> : CollectionFormatterBase<T, ImmutableHashSet<T>.Builder, IImmutableSet<T>>
	{
		// Token: 0x06000374 RID: 884 RVA: 0x0001626E File Offset: 0x0001446E
		protected override void Add(ImmutableHashSet<T>.Builder collection, int index, T value, MessagePackSerializerOptions options)
		{
			collection.Add(value);
		}

		// Token: 0x06000375 RID: 885 RVA: 0x00016278 File Offset: 0x00014478
		protected override IImmutableSet<T> Complete(ImmutableHashSet<T>.Builder intermediateCollection)
		{
			return intermediateCollection.ToImmutable();
		}

		// Token: 0x06000376 RID: 886 RVA: 0x00016280 File Offset: 0x00014480
		protected override ImmutableHashSet<T>.Builder Create(int count, MessagePackSerializerOptions options)
		{
			return ImmutableHashSet.CreateBuilder<T>(options.Security.GetEqualityComparer<T>());
		}
	}
}
