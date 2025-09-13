using System;

namespace System.Collections.Immutable
{
	// Token: 0x0200001B RID: 27
	internal interface IStrongEnumerator<T>
	{
		// Token: 0x17000025 RID: 37
		// (get) Token: 0x060000E4 RID: 228
		T Current { get; }

		// Token: 0x060000E5 RID: 229
		bool MoveNext();
	}
}
