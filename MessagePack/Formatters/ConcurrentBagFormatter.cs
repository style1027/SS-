using System;
using System.Collections.Concurrent;

namespace MessagePack.Formatters
{
	// Token: 0x020000F0 RID: 240
	public sealed class ConcurrentBagFormatter<T> : CollectionFormatterBase<T, ConcurrentBag<T>>
	{
		// Token: 0x0600054D RID: 1357 RVA: 0x0001A467 File Offset: 0x00018667
		protected override int? GetCount(ConcurrentBag<T> sequence)
		{
			return new int?(sequence.Count);
		}

		// Token: 0x0600054E RID: 1358 RVA: 0x0001A474 File Offset: 0x00018674
		protected override void Add(ConcurrentBag<T> collection, int index, T value, MessagePackSerializerOptions options)
		{
			collection.Add(value);
		}

		// Token: 0x0600054F RID: 1359 RVA: 0x0001A47D File Offset: 0x0001867D
		protected override ConcurrentBag<T> Create(int count, MessagePackSerializerOptions options)
		{
			return new ConcurrentBag<T>();
		}
	}
}
