using System;
using System.Collections.Immutable;
using MessagePack.Formatters;

namespace MessagePack.ImmutableCollection
{
	// Token: 0x02000075 RID: 117
	public class InterfaceImmutableQueueFormatter<T> : CollectionFormatterBase<T, ImmutableQueueBuilder<T>, IImmutableQueue<T>>
	{
		// Token: 0x06000378 RID: 888 RVA: 0x0001629A File Offset: 0x0001449A
		protected override void Add(ImmutableQueueBuilder<T> collection, int index, T value, MessagePackSerializerOptions options)
		{
			collection.Add(value);
		}

		// Token: 0x06000379 RID: 889 RVA: 0x000162A3 File Offset: 0x000144A3
		protected override IImmutableQueue<T> Complete(ImmutableQueueBuilder<T> intermediateCollection)
		{
			return intermediateCollection.Q;
		}

		// Token: 0x0600037A RID: 890 RVA: 0x000162AB File Offset: 0x000144AB
		protected override ImmutableQueueBuilder<T> Create(int count, MessagePackSerializerOptions options)
		{
			return new ImmutableQueueBuilder<T>();
		}
	}
}
