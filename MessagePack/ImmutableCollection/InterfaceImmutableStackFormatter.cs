using System;
using System.Collections.Immutable;
using MessagePack.Formatters;

namespace MessagePack.ImmutableCollection
{
	// Token: 0x02000076 RID: 118
	public class InterfaceImmutableStackFormatter<T> : CollectionFormatterBase<T, T[], IImmutableStack<T>>
	{
		// Token: 0x0600037C RID: 892 RVA: 0x000162BA File Offset: 0x000144BA
		protected override void Add(T[] collection, int index, T value, MessagePackSerializerOptions options)
		{
			collection[checked(collection.Length - 1 - index)] = value;
		}

		// Token: 0x0600037D RID: 893 RVA: 0x000162CA File Offset: 0x000144CA
		protected override IImmutableStack<T> Complete(T[] intermediateCollection)
		{
			return ImmutableStack.CreateRange<T>(intermediateCollection);
		}

		// Token: 0x0600037E RID: 894 RVA: 0x000162D2 File Offset: 0x000144D2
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
