using System;

namespace System.Collections.Immutable
{
	// Token: 0x0200001A RID: 26
	internal interface IStrongEnumerable<out T, TEnumerator> where TEnumerator : struct, IStrongEnumerator<T>
	{
		// Token: 0x060000E3 RID: 227
		TEnumerator GetEnumerator();
	}
}
