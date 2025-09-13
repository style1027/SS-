using System;
using System.Collections.Generic;

namespace MessagePack.Formatters
{
	// Token: 0x020000DE RID: 222
	public sealed class InterfaceListFormatter2<T> : CollectionFormatterBase<T, List<T>, IList<T>>
	{
		// Token: 0x06000507 RID: 1287 RVA: 0x000199E1 File Offset: 0x00017BE1
		protected override void Add(List<T> collection, int index, T value, MessagePackSerializerOptions options)
		{
			collection.Add(value);
		}

		// Token: 0x06000508 RID: 1288 RVA: 0x000199EA File Offset: 0x00017BEA
		protected override List<T> Create(int count, MessagePackSerializerOptions options)
		{
			return new List<T>(count);
		}

		// Token: 0x06000509 RID: 1289 RVA: 0x000199F2 File Offset: 0x00017BF2
		protected override IList<T> Complete(List<T> intermediateCollection)
		{
			return intermediateCollection;
		}
	}
}
