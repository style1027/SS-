using System;
using System.Collections.Immutable;
using MessagePack.Formatters;

namespace MessagePack.ImmutableCollection
{
	// Token: 0x02000072 RID: 114
	public class InterfaceImmutableListFormatter<T> : CollectionFormatterBase<T, ImmutableList<T>.Builder, IImmutableList<T>>
	{
		// Token: 0x0600036C RID: 876 RVA: 0x00016221 File Offset: 0x00014421
		protected override void Add(ImmutableList<T>.Builder collection, int index, T value, MessagePackSerializerOptions options)
		{
			collection.Add(value);
		}

		// Token: 0x0600036D RID: 877 RVA: 0x0001622A File Offset: 0x0001442A
		protected override IImmutableList<T> Complete(ImmutableList<T>.Builder intermediateCollection)
		{
			return intermediateCollection.ToImmutable();
		}

		// Token: 0x0600036E RID: 878 RVA: 0x00016232 File Offset: 0x00014432
		protected override ImmutableList<T>.Builder Create(int count, MessagePackSerializerOptions options)
		{
			return ImmutableList.CreateBuilder<T>();
		}
	}
}
