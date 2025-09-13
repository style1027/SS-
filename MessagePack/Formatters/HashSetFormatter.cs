using System;
using System.Collections.Generic;

namespace MessagePack.Formatters
{
	// Token: 0x020000DA RID: 218
	public sealed class HashSetFormatter<T> : CollectionFormatterBase<T, HashSet<T>, HashSet<T>.Enumerator, HashSet<T>>
	{
		// Token: 0x060004F5 RID: 1269 RVA: 0x0001992E File Offset: 0x00017B2E
		protected override int? GetCount(HashSet<T> sequence)
		{
			return new int?(sequence.Count);
		}

		// Token: 0x060004F6 RID: 1270 RVA: 0x0001993B File Offset: 0x00017B3B
		protected override void Add(HashSet<T> collection, int index, T value, MessagePackSerializerOptions options)
		{
			collection.Add(value);
		}

		// Token: 0x060004F7 RID: 1271 RVA: 0x00019945 File Offset: 0x00017B45
		protected override HashSet<T> Complete(HashSet<T> intermediateCollection)
		{
			return intermediateCollection;
		}

		// Token: 0x060004F8 RID: 1272 RVA: 0x00019948 File Offset: 0x00017B48
		protected override HashSet<T> Create(int count, MessagePackSerializerOptions options)
		{
			return new HashSet<T>(options.Security.GetEqualityComparer<T>());
		}

		// Token: 0x060004F9 RID: 1273 RVA: 0x0001995A File Offset: 0x00017B5A
		protected override HashSet<T>.Enumerator GetSourceEnumerator(HashSet<T> source)
		{
			return source.GetEnumerator();
		}
	}
}
