using System;
using System.Collections.Generic;

namespace System.Collections.Immutable
{
	// Token: 0x0200001C RID: 28
	internal interface IOrderedCollection<out T> : IEnumerable<T>, IEnumerable
	{
		// Token: 0x17000026 RID: 38
		// (get) Token: 0x060000E6 RID: 230
		int Count { get; }

		// Token: 0x17000027 RID: 39
		T this[int index]
		{
			get;
		}
	}
}
