using System;
using System.Collections.Immutable;
using MessagePack.Formatters;

namespace MessagePack.ImmutableCollection
{
	// Token: 0x02000070 RID: 112
	public class ImmutableQueueFormatter<T> : CollectionFormatterBase<T, ImmutableQueueBuilder<T>, ImmutableQueue<T>>
	{
		// Token: 0x06000364 RID: 868 RVA: 0x000161D0 File Offset: 0x000143D0
		protected override void Add(ImmutableQueueBuilder<T> collection, int index, T value, MessagePackSerializerOptions options)
		{
			collection.Add(value);
		}

		// Token: 0x06000365 RID: 869 RVA: 0x000161D9 File Offset: 0x000143D9
		protected override ImmutableQueue<T> Complete(ImmutableQueueBuilder<T> intermediateCollection)
		{
			return intermediateCollection.Q;
		}

		// Token: 0x06000366 RID: 870 RVA: 0x000161E1 File Offset: 0x000143E1
		protected override ImmutableQueueBuilder<T> Create(int count, MessagePackSerializerOptions options)
		{
			return new ImmutableQueueBuilder<T>();
		}
	}
}
