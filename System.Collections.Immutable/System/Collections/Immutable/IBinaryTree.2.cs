using System;

namespace System.Collections.Immutable
{
	// Token: 0x02000010 RID: 16
	internal interface IBinaryTree<out T> : IBinaryTree
	{
		// Token: 0x17000017 RID: 23
		// (get) Token: 0x06000058 RID: 88
		T Value { get; }

		// Token: 0x17000018 RID: 24
		// (get) Token: 0x06000059 RID: 89
		IBinaryTree<T> Left { get; }

		// Token: 0x17000019 RID: 25
		// (get) Token: 0x0600005A RID: 90
		IBinaryTree<T> Right { get; }
	}
}
