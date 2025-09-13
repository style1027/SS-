using System;
using System.Collections.Generic;

namespace MessagePack.Formatters
{
	// Token: 0x020000DF RID: 223
	public sealed class InterfaceCollectionFormatter2<T> : CollectionFormatterBase<T, List<T>, ICollection<T>>
	{
		// Token: 0x0600050B RID: 1291 RVA: 0x000199FD File Offset: 0x00017BFD
		protected override void Add(List<T> collection, int index, T value, MessagePackSerializerOptions options)
		{
			collection.Add(value);
		}

		// Token: 0x0600050C RID: 1292 RVA: 0x00019A06 File Offset: 0x00017C06
		protected override List<T> Create(int count, MessagePackSerializerOptions options)
		{
			return new List<T>(count);
		}

		// Token: 0x0600050D RID: 1293 RVA: 0x00019A0E File Offset: 0x00017C0E
		protected override ICollection<T> Complete(List<T> intermediateCollection)
		{
			return intermediateCollection;
		}
	}
}
