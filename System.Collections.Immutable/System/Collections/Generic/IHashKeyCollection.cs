using System;

namespace System.Collections.Generic
{
	// Token: 0x02000040 RID: 64
	internal interface IHashKeyCollection<in TKey>
	{
		// Token: 0x17000096 RID: 150
		// (get) Token: 0x0600038E RID: 910
		IEqualityComparer<TKey> KeyComparer { get; }
	}
}
