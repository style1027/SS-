using System;
using System.Collections.ObjectModel;

namespace MessagePack.Formatters
{
	// Token: 0x020000EB RID: 235
	public sealed class ObservableCollectionFormatter<T> : CollectionFormatterBase<T, ObservableCollection<T>>
	{
		// Token: 0x0600053A RID: 1338 RVA: 0x0001A3BC File Offset: 0x000185BC
		protected override void Add(ObservableCollection<T> collection, int index, T value, MessagePackSerializerOptions options)
		{
			collection.Add(value);
		}

		// Token: 0x0600053B RID: 1339 RVA: 0x0001A3C5 File Offset: 0x000185C5
		protected override ObservableCollection<T> Create(int count, MessagePackSerializerOptions options)
		{
			return new ObservableCollection<T>();
		}
	}
}
