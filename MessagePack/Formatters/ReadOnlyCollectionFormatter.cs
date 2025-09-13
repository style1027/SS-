using System;
using System.Collections.ObjectModel;

namespace MessagePack.Formatters
{
	// Token: 0x020000DB RID: 219
	public sealed class ReadOnlyCollectionFormatter<T> : CollectionFormatterBase<T, T[], ReadOnlyCollection<T>>
	{
		// Token: 0x060004FB RID: 1275 RVA: 0x0001996A File Offset: 0x00017B6A
		protected override void Add(T[] collection, int index, T value, MessagePackSerializerOptions options)
		{
			collection[index] = value;
		}

		// Token: 0x060004FC RID: 1276 RVA: 0x00019974 File Offset: 0x00017B74
		protected override ReadOnlyCollection<T> Complete(T[] intermediateCollection)
		{
			return new ReadOnlyCollection<T>(intermediateCollection);
		}

		// Token: 0x060004FD RID: 1277 RVA: 0x0001997C File Offset: 0x00017B7C
		protected override T[] Create(int count, MessagePackSerializerOptions options)
		{
			if (count != 0)
			{
				return new T[count];
			}
			return Array.Empty<T>();
		}
	}
}
