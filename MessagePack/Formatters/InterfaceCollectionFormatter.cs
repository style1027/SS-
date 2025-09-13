using System;
using System.Collections.Generic;

namespace MessagePack.Formatters
{
	// Token: 0x020000DD RID: 221
	[Obsolete("Use InterfaceCollectionFormatter2 instead.")]
	public sealed class InterfaceCollectionFormatter<T> : CollectionFormatterBase<T, T[], ICollection<T>>
	{
		// Token: 0x06000503 RID: 1283 RVA: 0x000199BB File Offset: 0x00017BBB
		protected override void Add(T[] collection, int index, T value, MessagePackSerializerOptions options)
		{
			collection[index] = value;
		}

		// Token: 0x06000504 RID: 1284 RVA: 0x000199C5 File Offset: 0x00017BC5
		protected override T[] Create(int count, MessagePackSerializerOptions options)
		{
			if (count != 0)
			{
				return new T[count];
			}
			return Array.Empty<T>();
		}

		// Token: 0x06000505 RID: 1285 RVA: 0x000199D6 File Offset: 0x00017BD6
		protected override ICollection<T> Complete(T[] intermediateCollection)
		{
			return intermediateCollection;
		}
	}
}
