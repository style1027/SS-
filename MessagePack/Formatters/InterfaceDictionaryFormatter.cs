using System;
using System.Collections.Generic;

namespace MessagePack.Formatters
{
	// Token: 0x020000FC RID: 252
	public sealed class InterfaceDictionaryFormatter<TKey, TValue> : DictionaryFormatterBase<TKey, TValue, Dictionary<TKey, TValue>, IDictionary<TKey, TValue>>
	{
		// Token: 0x0600057B RID: 1403 RVA: 0x0001A90E File Offset: 0x00018B0E
		protected override void Add(Dictionary<TKey, TValue> collection, int index, TKey key, TValue value, MessagePackSerializerOptions options)
		{
			collection.Add(key, value);
		}

		// Token: 0x0600057C RID: 1404 RVA: 0x0001A919 File Offset: 0x00018B19
		protected override Dictionary<TKey, TValue> Create(int count, MessagePackSerializerOptions options)
		{
			return new Dictionary<TKey, TValue>(count, options.Security.GetEqualityComparer<TKey>());
		}

		// Token: 0x0600057D RID: 1405 RVA: 0x0001A92C File Offset: 0x00018B2C
		protected override IDictionary<TKey, TValue> Complete(Dictionary<TKey, TValue> intermediateCollection)
		{
			return intermediateCollection;
		}
	}
}
