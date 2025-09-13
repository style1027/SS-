using System;
using System.Collections.Generic;

namespace MessagePack.Formatters
{
	// Token: 0x020000E0 RID: 224
	public sealed class InterfaceEnumerableFormatter<T> : CollectionFormatterBase<T, T[], IEnumerable<T>>
	{
		// Token: 0x0600050F RID: 1295 RVA: 0x00019A19 File Offset: 0x00017C19
		protected override void Add(T[] collection, int index, T value, MessagePackSerializerOptions options)
		{
			collection[index] = value;
		}

		// Token: 0x06000510 RID: 1296 RVA: 0x00019A23 File Offset: 0x00017C23
		protected override T[] Create(int count, MessagePackSerializerOptions options)
		{
			if (count != 0)
			{
				return new T[count];
			}
			return Array.Empty<T>();
		}

		// Token: 0x06000511 RID: 1297 RVA: 0x00019A34 File Offset: 0x00017C34
		protected override IEnumerable<T> Complete(T[] intermediateCollection)
		{
			return intermediateCollection;
		}
	}
}
