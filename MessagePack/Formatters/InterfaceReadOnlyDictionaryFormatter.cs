using System;
using System.Collections.Generic;

namespace MessagePack.Formatters
{
	// Token: 0x02000100 RID: 256
	public sealed class InterfaceReadOnlyDictionaryFormatter<TKey, TValue> : DictionaryFormatterBase<TKey, TValue, Dictionary<TKey, TValue>, IReadOnlyDictionary<TKey, TValue>>
	{
		// Token: 0x0600058B RID: 1419 RVA: 0x0001A9A5 File Offset: 0x00018BA5
		protected override void Add(Dictionary<TKey, TValue> collection, int index, TKey key, TValue value, MessagePackSerializerOptions options)
		{
			collection.Add(key, value);
		}

		// Token: 0x0600058C RID: 1420 RVA: 0x0001A9B0 File Offset: 0x00018BB0
		protected override IReadOnlyDictionary<TKey, TValue> Complete(Dictionary<TKey, TValue> intermediateCollection)
		{
			return intermediateCollection;
		}

		// Token: 0x0600058D RID: 1421 RVA: 0x0001A9B3 File Offset: 0x00018BB3
		protected override Dictionary<TKey, TValue> Create(int count, MessagePackSerializerOptions options)
		{
			return new Dictionary<TKey, TValue>(count, options.Security.GetEqualityComparer<TKey>());
		}
	}
}
