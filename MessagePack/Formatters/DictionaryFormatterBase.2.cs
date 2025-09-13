using System;
using System.Collections.Generic;

namespace MessagePack.Formatters
{
	// Token: 0x020000F7 RID: 247
	public abstract class DictionaryFormatterBase<TKey, TValue, TIntermediate, TDictionary> : DictionaryFormatterBase<TKey, TValue, TIntermediate, IEnumerator<KeyValuePair<TKey, TValue>>, TDictionary> where TDictionary : IEnumerable<KeyValuePair<TKey, TValue>>
	{
		// Token: 0x0600056B RID: 1387 RVA: 0x0001A848 File Offset: 0x00018A48
		protected override IEnumerator<KeyValuePair<TKey, TValue>> GetSourceEnumerator(TDictionary source)
		{
			return source.GetEnumerator();
		}
	}
}
