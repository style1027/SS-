using System;
using System.Collections.Generic;

namespace MessagePack.Formatters
{
	// Token: 0x020000D5 RID: 213
	public sealed class GenericCollectionFormatter<TElement, TCollection> : CollectionFormatterBase<TElement, TCollection> where TCollection : ICollection<TElement>, new()
	{
		// Token: 0x060004DD RID: 1245 RVA: 0x0001983A File Offset: 0x00017A3A
		protected override TCollection Create(int count, MessagePackSerializerOptions options)
		{
			return Activator.CreateInstance<TCollection>();
		}

		// Token: 0x060004DE RID: 1246 RVA: 0x00019841 File Offset: 0x00017A41
		protected override void Add(TCollection collection, int index, TElement value, MessagePackSerializerOptions options)
		{
			collection.Add(value);
		}
	}
}
