using System;
using System.Collections.Generic;

namespace MessagePack.Formatters
{
	// Token: 0x020000D8 RID: 216
	public sealed class QueueFormatter<T> : CollectionFormatterBase<T, Queue<T>, Queue<T>.Enumerator, Queue<T>>
	{
		// Token: 0x060004E9 RID: 1257 RVA: 0x000198B7 File Offset: 0x00017AB7
		protected override int? GetCount(Queue<T> sequence)
		{
			return new int?(sequence.Count);
		}

		// Token: 0x060004EA RID: 1258 RVA: 0x000198C4 File Offset: 0x00017AC4
		protected override void Add(Queue<T> collection, int index, T value, MessagePackSerializerOptions options)
		{
			collection.Enqueue(value);
		}

		// Token: 0x060004EB RID: 1259 RVA: 0x000198CD File Offset: 0x00017ACD
		protected override Queue<T> Create(int count, MessagePackSerializerOptions options)
		{
			return new Queue<T>(count);
		}

		// Token: 0x060004EC RID: 1260 RVA: 0x000198D5 File Offset: 0x00017AD5
		protected override Queue<T>.Enumerator GetSourceEnumerator(Queue<T> source)
		{
			return source.GetEnumerator();
		}

		// Token: 0x060004ED RID: 1261 RVA: 0x000198DD File Offset: 0x00017ADD
		protected override Queue<T> Complete(Queue<T> intermediateCollection)
		{
			return intermediateCollection;
		}
	}
}
