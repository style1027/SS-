using System;

namespace System.Collections.Immutable
{
	// Token: 0x0200000F RID: 15
	internal interface IBinaryTree
	{
		// Token: 0x17000012 RID: 18
		// (get) Token: 0x06000053 RID: 83
		int Height { get; }

		// Token: 0x17000013 RID: 19
		// (get) Token: 0x06000054 RID: 84
		bool IsEmpty { get; }

		// Token: 0x17000014 RID: 20
		// (get) Token: 0x06000055 RID: 85
		int Count { get; }

		// Token: 0x17000015 RID: 21
		// (get) Token: 0x06000056 RID: 86
		IBinaryTree Left { get; }

		// Token: 0x17000016 RID: 22
		// (get) Token: 0x06000057 RID: 87
		IBinaryTree Right { get; }
	}
}
