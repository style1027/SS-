using System;
using System.Collections.Generic;

namespace System.Collections.Immutable
{
	// Token: 0x0200000C RID: 12
	internal static class AllocFreeConcurrentStack
	{
		// Token: 0x04000007 RID: 7
		[ThreadStatic]
		internal static Dictionary<Type, object> t_stacks;
	}
}
