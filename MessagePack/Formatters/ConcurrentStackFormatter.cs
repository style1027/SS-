using System;
using System.Collections.Concurrent;

namespace MessagePack.Formatters
{
	// Token: 0x020000F2 RID: 242
	public sealed class ConcurrentStackFormatter<T> : CollectionFormatterBase<T, T[], ConcurrentStack<T>>
	{
		// Token: 0x06000555 RID: 1365 RVA: 0x0001A4B1 File Offset: 0x000186B1
		protected override int? GetCount(ConcurrentStack<T> sequence)
		{
			return new int?(sequence.Count);
		}

		// Token: 0x06000556 RID: 1366 RVA: 0x0001A4BE File Offset: 0x000186BE
		protected override void Add(T[] collection, int index, T value, MessagePackSerializerOptions options)
		{
			collection[checked(collection.Length - 1 - index)] = value;
		}

		// Token: 0x06000557 RID: 1367 RVA: 0x0001A4CE File Offset: 0x000186CE
		protected override T[] Create(int count, MessagePackSerializerOptions options)
		{
			if (count != 0)
			{
				return new T[count];
			}
			return Array.Empty<T>();
		}

		// Token: 0x06000558 RID: 1368 RVA: 0x0001A4DF File Offset: 0x000186DF
		protected override ConcurrentStack<T> Complete(T[] intermediateCollection)
		{
			return new ConcurrentStack<T>(intermediateCollection);
		}
	}
}
