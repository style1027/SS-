using System;
using System.Collections.Generic;

namespace MessagePack.Formatters
{
	// Token: 0x020000F8 RID: 248
	public abstract class DictionaryFormatterBase<TKey, TValue, TDictionary> : DictionaryFormatterBase<TKey, TValue, TDictionary, TDictionary> where TDictionary : IDictionary<TKey, TValue>
	{
		// Token: 0x0600056D RID: 1389 RVA: 0x0001A85F File Offset: 0x00018A5F
		protected override TDictionary Complete(TDictionary intermediateCollection)
		{
			return intermediateCollection;
		}
	}
}
