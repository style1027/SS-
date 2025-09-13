using System;
using System.Collections.Generic;

namespace MessagePack.Formatters
{
	// Token: 0x020000D7 RID: 215
	public sealed class LinkedListFormatter<T> : CollectionFormatterBase<T, LinkedList<T>, LinkedList<T>.Enumerator, LinkedList<T>>
	{
		// Token: 0x060004E4 RID: 1252 RVA: 0x00019893 File Offset: 0x00017A93
		protected override void Add(LinkedList<T> collection, int index, T value, MessagePackSerializerOptions options)
		{
			collection.AddLast(value);
		}

		// Token: 0x060004E5 RID: 1253 RVA: 0x0001989D File Offset: 0x00017A9D
		protected override LinkedList<T> Complete(LinkedList<T> intermediateCollection)
		{
			return intermediateCollection;
		}

		// Token: 0x060004E6 RID: 1254 RVA: 0x000198A0 File Offset: 0x00017AA0
		protected override LinkedList<T> Create(int count, MessagePackSerializerOptions options)
		{
			return new LinkedList<T>();
		}

		// Token: 0x060004E7 RID: 1255 RVA: 0x000198A7 File Offset: 0x00017AA7
		protected override LinkedList<T>.Enumerator GetSourceEnumerator(LinkedList<T> source)
		{
			return source.GetEnumerator();
		}
	}
}
