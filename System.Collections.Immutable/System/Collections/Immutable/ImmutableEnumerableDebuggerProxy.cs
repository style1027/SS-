using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;

namespace System.Collections.Immutable
{
	// Token: 0x02000024 RID: 36
	internal class ImmutableEnumerableDebuggerProxy<T>
	{
		// Token: 0x060001CF RID: 463 RVA: 0x00006083 File Offset: 0x00004283
		public ImmutableEnumerableDebuggerProxy(IEnumerable<T> enumerable)
		{
			Requires.NotNull<IEnumerable<T>>(enumerable, "enumerable");
			this._enumerable = enumerable;
		}

		// Token: 0x17000050 RID: 80
		// (get) Token: 0x060001D0 RID: 464 RVA: 0x000060A0 File Offset: 0x000042A0
		[DebuggerBrowsable(DebuggerBrowsableState.RootHidden)]
		public T[] Contents
		{
			get
			{
				T[] result;
				if ((result = this._cachedContents) == null)
				{
					result = (this._cachedContents = this._enumerable.ToArray<T>());
				}
				return result;
			}
		}

		// Token: 0x0400001C RID: 28
		private readonly IEnumerable<T> _enumerable;

		// Token: 0x0400001D RID: 29
		private T[] _cachedContents;
	}
}
