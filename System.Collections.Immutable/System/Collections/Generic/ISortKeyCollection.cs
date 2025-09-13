using System;

namespace System.Collections.Generic
{
	// Token: 0x02000041 RID: 65
	internal interface ISortKeyCollection<in TKey>
	{
		// Token: 0x17000097 RID: 151
		// (get) Token: 0x0600038F RID: 911
		IComparer<TKey> KeyComparer { get; }
	}
}
