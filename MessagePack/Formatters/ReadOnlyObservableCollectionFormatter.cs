using System;
using System.Collections.ObjectModel;

namespace MessagePack.Formatters
{
	// Token: 0x020000EC RID: 236
	public sealed class ReadOnlyObservableCollectionFormatter<T> : CollectionFormatterBase<T, ObservableCollection<T>, ReadOnlyObservableCollection<T>>
	{
		// Token: 0x0600053D RID: 1341 RVA: 0x0001A3D4 File Offset: 0x000185D4
		protected override void Add(ObservableCollection<T> collection, int index, T value, MessagePackSerializerOptions options)
		{
			collection.Add(value);
		}

		// Token: 0x0600053E RID: 1342 RVA: 0x0001A3DD File Offset: 0x000185DD
		protected override ObservableCollection<T> Create(int count, MessagePackSerializerOptions options)
		{
			return new ObservableCollection<T>();
		}

		// Token: 0x0600053F RID: 1343 RVA: 0x0001A3E4 File Offset: 0x000185E4
		protected override ReadOnlyObservableCollection<T> Complete(ObservableCollection<T> intermediateCollection)
		{
			return new ReadOnlyObservableCollection<T>(intermediateCollection);
		}
	}
}
