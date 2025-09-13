using System;
using System.Collections.Immutable;
using MessagePack.Formatters;

namespace MessagePack.ImmutableCollection
{
	// Token: 0x0200006B RID: 107
	public class ImmutableListFormatter<T> : CollectionFormatterBase<T, ImmutableList<T>.Builder, ImmutableList<T>.Enumerator, ImmutableList<T>>
	{
		// Token: 0x0600034B RID: 843 RVA: 0x000160EC File Offset: 0x000142EC
		protected override void Add(ImmutableList<T>.Builder collection, int index, T value, MessagePackSerializerOptions options)
		{
			collection.Add(value);
		}

		// Token: 0x0600034C RID: 844 RVA: 0x000160F5 File Offset: 0x000142F5
		protected override ImmutableList<T> Complete(ImmutableList<T>.Builder intermediateCollection)
		{
			return intermediateCollection.ToImmutable();
		}

		// Token: 0x0600034D RID: 845 RVA: 0x000160FD File Offset: 0x000142FD
		protected override ImmutableList<T>.Builder Create(int count, MessagePackSerializerOptions options)
		{
			return ImmutableList.CreateBuilder<T>();
		}

		// Token: 0x0600034E RID: 846 RVA: 0x00016104 File Offset: 0x00014304
		protected override ImmutableList<T>.Enumerator GetSourceEnumerator(ImmutableList<T> source)
		{
			return source.GetEnumerator();
		}
	}
}
