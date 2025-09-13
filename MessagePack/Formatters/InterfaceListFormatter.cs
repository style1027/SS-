using System;
using System.Collections.Generic;

namespace MessagePack.Formatters
{
	// Token: 0x020000DC RID: 220
	[Obsolete("Use InterfaceListFormatter2 instead.")]
	public sealed class InterfaceListFormatter<T> : CollectionFormatterBase<T, T[], IList<T>>
	{
		// Token: 0x060004FF RID: 1279 RVA: 0x00019995 File Offset: 0x00017B95
		protected override void Add(T[] collection, int index, T value, MessagePackSerializerOptions options)
		{
			collection[index] = value;
		}

		// Token: 0x06000500 RID: 1280 RVA: 0x0001999F File Offset: 0x00017B9F
		protected override T[] Create(int count, MessagePackSerializerOptions options)
		{
			if (count != 0)
			{
				return new T[count];
			}
			return Array.Empty<T>();
		}

		// Token: 0x06000501 RID: 1281 RVA: 0x000199B0 File Offset: 0x00017BB0
		protected override IList<T> Complete(T[] intermediateCollection)
		{
			return intermediateCollection;
		}
	}
}
