using System;
using System.Diagnostics;

namespace System.Collections.Immutable
{
	// Token: 0x02000038 RID: 56
	[DebuggerDisplay("{Value,nq}")]
	internal struct RefAsValueType<T>
	{
		// Token: 0x06000359 RID: 857 RVA: 0x00008FF8 File Offset: 0x000071F8
		internal RefAsValueType(T value)
		{
			this.Value = value;
		}

		// Token: 0x04000037 RID: 55
		internal T Value;
	}
}
