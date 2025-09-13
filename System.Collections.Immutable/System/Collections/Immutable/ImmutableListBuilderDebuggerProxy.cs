using System;
using System.Diagnostics;

namespace System.Collections.Immutable
{
	// Token: 0x0200002A RID: 42
	internal class ImmutableListBuilderDebuggerProxy<T>
	{
		// Token: 0x0600026B RID: 619 RVA: 0x00007352 File Offset: 0x00005552
		public ImmutableListBuilderDebuggerProxy(ImmutableList<T>.Builder builder)
		{
			Requires.NotNull<ImmutableList<T>.Builder>(builder, "builder");
			this._list = builder;
		}

		// Token: 0x1700005D RID: 93
		// (get) Token: 0x0600026C RID: 620 RVA: 0x0000736C File Offset: 0x0000556C
		[DebuggerBrowsable(DebuggerBrowsableState.RootHidden)]
		public T[] Contents
		{
			get
			{
				if (this._cachedContents == null)
				{
					this._cachedContents = this._list.ToArray(this._list.Count);
				}
				return this._cachedContents;
			}
		}

		// Token: 0x04000020 RID: 32
		private readonly ImmutableList<T>.Builder _list;

		// Token: 0x04000021 RID: 33
		private T[] _cachedContents;
	}
}
