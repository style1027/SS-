using System;
using System.Collections.Generic;

namespace MessagePack.Formatters
{
	// Token: 0x020000EE RID: 238
	public sealed class InterfaceReadOnlyCollectionFormatter<T> : CollectionFormatterBase<T, T[], IReadOnlyCollection<T>>
	{
		// Token: 0x06000545 RID: 1349 RVA: 0x0001A41A File Offset: 0x0001861A
		protected override void Add(T[] collection, int index, T value, MessagePackSerializerOptions options)
		{
			collection[index] = value;
		}

		// Token: 0x06000546 RID: 1350 RVA: 0x0001A424 File Offset: 0x00018624
		protected override T[] Create(int count, MessagePackSerializerOptions options)
		{
			if (count != 0)
			{
				return new T[count];
			}
			return Array.Empty<T>();
		}

		// Token: 0x06000547 RID: 1351 RVA: 0x0001A435 File Offset: 0x00018635
		protected override IReadOnlyCollection<T> Complete(T[] intermediateCollection)
		{
			return intermediateCollection;
		}
	}
}
