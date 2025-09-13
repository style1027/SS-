using System;
using System.Collections.Immutable;
using MessagePack.Formatters;

namespace MessagePack.ImmutableCollection
{
	// Token: 0x02000071 RID: 113
	public class ImmutableStackFormatter<T> : CollectionFormatterBase<T, T[], ImmutableStack<T>>
	{
		// Token: 0x06000368 RID: 872 RVA: 0x000161F0 File Offset: 0x000143F0
		protected override void Add(T[] collection, int index, T value, MessagePackSerializerOptions options)
		{
			collection[checked(collection.Length - 1 - index)] = value;
		}

		// Token: 0x06000369 RID: 873 RVA: 0x00016200 File Offset: 0x00014400
		protected override ImmutableStack<T> Complete(T[] intermediateCollection)
		{
			return ImmutableStack.CreateRange<T>(intermediateCollection);
		}

		// Token: 0x0600036A RID: 874 RVA: 0x00016208 File Offset: 0x00014408
		protected override T[] Create(int count, MessagePackSerializerOptions options)
		{
			if (count != 0)
			{
				return new T[count];
			}
			return Array.Empty<T>();
		}
	}
}
