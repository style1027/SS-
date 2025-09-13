using System;
using System.Collections.Generic;

namespace MessagePack.Formatters
{
	// Token: 0x020000D4 RID: 212
	public abstract class CollectionFormatterBase<TElement, TCollection> : CollectionFormatterBase<TElement, TCollection, TCollection> where TCollection : IEnumerable<TElement>
	{
		// Token: 0x060004DB RID: 1243 RVA: 0x0001982F File Offset: 0x00017A2F
		protected sealed override TCollection Complete(TCollection intermediateCollection)
		{
			return intermediateCollection;
		}
	}
}
