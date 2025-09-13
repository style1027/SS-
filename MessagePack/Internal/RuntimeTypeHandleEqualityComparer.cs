using System;
using System.Collections.Generic;

namespace MessagePack.Internal
{
	// Token: 0x0200005B RID: 91
	public class RuntimeTypeHandleEqualityComparer : IEqualityComparer<RuntimeTypeHandle>
	{
		// Token: 0x060002EE RID: 750 RVA: 0x00011726 File Offset: 0x0000F926
		private RuntimeTypeHandleEqualityComparer()
		{
		}

		// Token: 0x060002EF RID: 751 RVA: 0x0001172E File Offset: 0x0000F92E
		public bool Equals(RuntimeTypeHandle x, RuntimeTypeHandle y)
		{
			return x.Equals(y);
		}

		// Token: 0x060002F0 RID: 752 RVA: 0x00011738 File Offset: 0x0000F938
		public int GetHashCode(RuntimeTypeHandle obj)
		{
			return obj.GetHashCode();
		}

		// Token: 0x04000171 RID: 369
		public static readonly IEqualityComparer<RuntimeTypeHandle> Default = new RuntimeTypeHandleEqualityComparer();
	}
}
