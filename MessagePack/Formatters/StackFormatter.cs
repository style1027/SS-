using System;
using System.Collections.Generic;

namespace MessagePack.Formatters
{
	// Token: 0x020000D9 RID: 217
	public sealed class StackFormatter<T> : CollectionFormatterBase<T, T[], Stack<T>.Enumerator, Stack<T>>
	{
		// Token: 0x060004EF RID: 1263 RVA: 0x000198E8 File Offset: 0x00017AE8
		protected override int? GetCount(Stack<T> sequence)
		{
			return new int?(sequence.Count);
		}

		// Token: 0x060004F0 RID: 1264 RVA: 0x000198F5 File Offset: 0x00017AF5
		protected override void Add(T[] collection, int index, T value, MessagePackSerializerOptions options)
		{
			collection[checked(collection.Length - 1 - index)] = value;
		}

		// Token: 0x060004F1 RID: 1265 RVA: 0x00019905 File Offset: 0x00017B05
		protected override T[] Create(int count, MessagePackSerializerOptions options)
		{
			if (count != 0)
			{
				return new T[count];
			}
			return Array.Empty<T>();
		}

		// Token: 0x060004F2 RID: 1266 RVA: 0x00019916 File Offset: 0x00017B16
		protected override Stack<T>.Enumerator GetSourceEnumerator(Stack<T> source)
		{
			return source.GetEnumerator();
		}

		// Token: 0x060004F3 RID: 1267 RVA: 0x0001991E File Offset: 0x00017B1E
		protected override Stack<T> Complete(T[] intermediateCollection)
		{
			return new Stack<T>(intermediateCollection);
		}
	}
}
