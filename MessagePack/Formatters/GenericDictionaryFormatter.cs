using System;
using System.Collections.Generic;

namespace MessagePack.Formatters
{
	// Token: 0x020000FA RID: 250
	public sealed class GenericDictionaryFormatter<TKey, TValue, TDictionary> : DictionaryFormatterBase<TKey, TValue, TDictionary> where TDictionary : IDictionary<TKey, TValue>, new()
	{
		// Token: 0x06000574 RID: 1396 RVA: 0x0001A89B File Offset: 0x00018A9B
		protected override void Add(TDictionary collection, int index, TKey key, TValue value, MessagePackSerializerOptions options)
		{
			collection.Add(key, value);
		}

		// Token: 0x06000575 RID: 1397 RVA: 0x0001A8AD File Offset: 0x00018AAD
		protected override TDictionary Create(int count, MessagePackSerializerOptions options)
		{
			return CollectionHelpers<TDictionary, IEqualityComparer<TKey>>.CreateHashCollection(count, options.Security.GetEqualityComparer<TKey>());
		}
	}
}
