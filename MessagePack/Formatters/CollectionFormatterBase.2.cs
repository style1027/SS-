using System;
using System.Collections.Generic;

namespace MessagePack.Formatters
{
	// Token: 0x020000D3 RID: 211
	public abstract class CollectionFormatterBase<TElement, TIntermediate, TCollection> : CollectionFormatterBase<TElement, TIntermediate, IEnumerator<TElement>, TCollection> where TCollection : IEnumerable<TElement>
	{
		// Token: 0x060004D9 RID: 1241 RVA: 0x00019818 File Offset: 0x00017A18
		protected override IEnumerator<TElement> GetSourceEnumerator(TCollection source)
		{
			return source.GetEnumerator();
		}
	}
}
