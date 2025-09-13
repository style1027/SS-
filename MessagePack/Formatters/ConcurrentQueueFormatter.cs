using System;
using System.Collections.Concurrent;

namespace MessagePack.Formatters
{
	// Token: 0x020000F1 RID: 241
	public sealed class ConcurrentQueueFormatter<T> : CollectionFormatterBase<T, ConcurrentQueue<T>>
	{
		// Token: 0x06000551 RID: 1361 RVA: 0x0001A48C File Offset: 0x0001868C
		protected override int? GetCount(ConcurrentQueue<T> sequence)
		{
			return new int?(sequence.Count);
		}

		// Token: 0x06000552 RID: 1362 RVA: 0x0001A499 File Offset: 0x00018699
		protected override void Add(ConcurrentQueue<T> collection, int index, T value, MessagePackSerializerOptions options)
		{
			collection.Enqueue(value);
		}

		// Token: 0x06000553 RID: 1363 RVA: 0x0001A4A2 File Offset: 0x000186A2
		protected override ConcurrentQueue<T> Create(int count, MessagePackSerializerOptions options)
		{
			return new ConcurrentQueue<T>();
		}
	}
}
