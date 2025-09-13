using System;
using System.Collections.Generic;

namespace Engine
{
	// Token: 0x0200008C RID: 140
	public static class DynamicArrayExtensions
	{
		// Token: 0x06000580 RID: 1408 RVA: 0x0001F728 File Offset: 0x0001D928
		public static DynamicArray<T> ToDynamicArray<T>(this IEnumerable<T> source)
		{
			return new DynamicArray<T>(source);
		}
	}
}
