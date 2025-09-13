using System;
using System.Collections.Generic;

namespace OpenTK
{
	// Token: 0x0200059E RID: 1438
	internal class IntPtrEqualityComparer : IEqualityComparer<IntPtr>
	{
		// Token: 0x06004604 RID: 17924 RVA: 0x000C0A28 File Offset: 0x000BEC28
		public bool Equals(IntPtr x, IntPtr y)
		{
			return x == y;
		}

		// Token: 0x06004605 RID: 17925 RVA: 0x000C0A34 File Offset: 0x000BEC34
		public int GetHashCode(IntPtr obj)
		{
			return obj.GetHashCode();
		}
	}
}
