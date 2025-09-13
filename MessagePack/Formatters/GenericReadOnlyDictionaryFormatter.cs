using System;
using System.Collections.Generic;

namespace MessagePack.Formatters
{
	// Token: 0x020000FB RID: 251
	public sealed class GenericReadOnlyDictionaryFormatter<TKey, TValue, TDictionary> : DictionaryFormatterBase<TKey, TValue, Dictionary<TKey, TValue>, TDictionary> where TDictionary : IReadOnlyDictionary<TKey, TValue>
	{
		// Token: 0x06000577 RID: 1399 RVA: 0x0001A8C8 File Offset: 0x00018AC8
		protected override void Add(Dictionary<TKey, TValue> collection, int index, TKey key, TValue value, MessagePackSerializerOptions options)
		{
			collection.Add(key, value);
		}

		// Token: 0x06000578 RID: 1400 RVA: 0x0001A8D3 File Offset: 0x00018AD3
		protected override Dictionary<TKey, TValue> Create(int count, MessagePackSerializerOptions options)
		{
			return new Dictionary<TKey, TValue>(count, options.Security.GetEqualityComparer<TKey>());
		}

		// Token: 0x06000579 RID: 1401 RVA: 0x0001A8E6 File Offset: 0x00018AE6
		protected override TDictionary Complete(Dictionary<TKey, TValue> intermediateCollection)
		{
			return (TDictionary)((object)Activator.CreateInstance(typeof(TDictionary), new object[]
			{
				intermediateCollection
			}));
		}
	}
}
