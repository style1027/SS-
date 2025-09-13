using System;
using System.Collections.Generic;
using System.Linq;

namespace MessagePack.Formatters
{
	// Token: 0x020000E2 RID: 226
	public sealed class InterfaceLookupFormatter<TKey, TElement> : CollectionFormatterBase<IGrouping<TKey, TElement>, Dictionary<TKey, IGrouping<TKey, TElement>>, ILookup<TKey, TElement>>
	{
		// Token: 0x06000516 RID: 1302 RVA: 0x00019B10 File Offset: 0x00017D10
		protected override void Add(Dictionary<TKey, IGrouping<TKey, TElement>> collection, int index, IGrouping<TKey, TElement> value, MessagePackSerializerOptions options)
		{
			collection.Add(value.Key, value);
		}

		// Token: 0x06000517 RID: 1303 RVA: 0x00019B1F File Offset: 0x00017D1F
		protected override ILookup<TKey, TElement> Complete(Dictionary<TKey, IGrouping<TKey, TElement>> intermediateCollection)
		{
			return new Lookup<TKey, TElement>(intermediateCollection);
		}

		// Token: 0x06000518 RID: 1304 RVA: 0x00019B27 File Offset: 0x00017D27
		protected override Dictionary<TKey, IGrouping<TKey, TElement>> Create(int count, MessagePackSerializerOptions options)
		{
			return new Dictionary<TKey, IGrouping<TKey, TElement>>(count);
		}
	}
}
