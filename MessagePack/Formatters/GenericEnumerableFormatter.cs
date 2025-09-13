using System;
using System.Collections.Generic;

namespace MessagePack.Formatters
{
	// Token: 0x020000D6 RID: 214
	public sealed class GenericEnumerableFormatter<TElement, TCollection> : CollectionFormatterBase<TElement, TElement[], TCollection> where TCollection : IEnumerable<TElement>
	{
		// Token: 0x060004E0 RID: 1248 RVA: 0x00019859 File Offset: 0x00017A59
		protected override TElement[] Create(int count, MessagePackSerializerOptions options)
		{
			return new TElement[count];
		}

		// Token: 0x060004E1 RID: 1249 RVA: 0x00019861 File Offset: 0x00017A61
		protected override void Add(TElement[] collection, int index, TElement value, MessagePackSerializerOptions options)
		{
			collection[index] = value;
		}

		// Token: 0x060004E2 RID: 1250 RVA: 0x0001986B File Offset: 0x00017A6B
		protected override TCollection Complete(TElement[] intermediateCollection)
		{
			return (TCollection)((object)Activator.CreateInstance(typeof(TCollection), new object[]
			{
				intermediateCollection
			}));
		}
	}
}
