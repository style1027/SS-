using System;

namespace System.Collections.Immutable
{
	// Token: 0x02000036 RID: 54
	internal sealed class KeysCollectionAccessor<TKey, TValue> : KeysOrValuesCollectionAccessor<TKey, TValue, TKey>
	{
		// Token: 0x06000355 RID: 853 RVA: 0x00008F8A File Offset: 0x0000718A
		internal KeysCollectionAccessor(IImmutableDictionary<TKey, TValue> dictionary) : base(dictionary, dictionary.Keys)
		{
		}

		// Token: 0x06000356 RID: 854 RVA: 0x00008F99 File Offset: 0x00007199
		public override bool Contains(TKey item)
		{
			return base.Dictionary.ContainsKey(item);
		}
	}
}
