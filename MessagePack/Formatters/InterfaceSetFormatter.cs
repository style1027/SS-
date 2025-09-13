using System;
using System.Collections.Generic;

namespace MessagePack.Formatters
{
	// Token: 0x020000EF RID: 239
	public sealed class InterfaceSetFormatter<T> : CollectionFormatterBase<T, HashSet<T>, ISet<T>>
	{
		// Token: 0x06000549 RID: 1353 RVA: 0x0001A440 File Offset: 0x00018640
		protected override void Add(HashSet<T> collection, int index, T value, MessagePackSerializerOptions options)
		{
			collection.Add(value);
		}

		// Token: 0x0600054A RID: 1354 RVA: 0x0001A44A File Offset: 0x0001864A
		protected override ISet<T> Complete(HashSet<T> intermediateCollection)
		{
			return intermediateCollection;
		}

		// Token: 0x0600054B RID: 1355 RVA: 0x0001A44D File Offset: 0x0001864D
		protected override HashSet<T> Create(int count, MessagePackSerializerOptions options)
		{
			return new HashSet<T>(options.Security.GetEqualityComparer<T>());
		}
	}
}
