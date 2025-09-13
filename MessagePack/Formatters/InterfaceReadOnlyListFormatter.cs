using System;
using System.Collections.Generic;

namespace MessagePack.Formatters
{
	// Token: 0x020000ED RID: 237
	public sealed class InterfaceReadOnlyListFormatter<T> : CollectionFormatterBase<T, T[], IReadOnlyList<T>>
	{
		// Token: 0x06000541 RID: 1345 RVA: 0x0001A3F4 File Offset: 0x000185F4
		protected override void Add(T[] collection, int index, T value, MessagePackSerializerOptions options)
		{
			collection[index] = value;
		}

		// Token: 0x06000542 RID: 1346 RVA: 0x0001A3FE File Offset: 0x000185FE
		protected override T[] Create(int count, MessagePackSerializerOptions options)
		{
			if (count != 0)
			{
				return new T[count];
			}
			return Array.Empty<T>();
		}

		// Token: 0x06000543 RID: 1347 RVA: 0x0001A40F File Offset: 0x0001860F
		protected override IReadOnlyList<T> Complete(T[] intermediateCollection)
		{
			return intermediateCollection;
		}
	}
}
