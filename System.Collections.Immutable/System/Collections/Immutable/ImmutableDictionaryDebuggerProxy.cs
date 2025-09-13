using System;
using System.Collections.Generic;

namespace System.Collections.Immutable
{
	// Token: 0x02000023 RID: 35
	internal class ImmutableDictionaryDebuggerProxy<TKey, TValue> : ImmutableEnumerableDebuggerProxy<KeyValuePair<TKey, TValue>>
	{
		// Token: 0x060001CE RID: 462 RVA: 0x0000607A File Offset: 0x0000427A
		public ImmutableDictionaryDebuggerProxy(IImmutableDictionary<TKey, TValue> dictionary) : base(dictionary)
		{
		}
	}
}
