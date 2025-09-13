using System;
using System.Diagnostics;

namespace System.Collections.Immutable
{
	// Token: 0x02000032 RID: 50
	internal class ImmutableSortedSetBuilderDebuggerProxy<T>
	{
		// Token: 0x0600032E RID: 814 RVA: 0x00008BC3 File Offset: 0x00006DC3
		public ImmutableSortedSetBuilderDebuggerProxy(ImmutableSortedSet<T>.Builder builder)
		{
			Requires.NotNull<ImmutableSortedSet<T>.Builder>(builder, "builder");
			this._set = builder;
		}

		// Token: 0x17000083 RID: 131
		// (get) Token: 0x0600032F RID: 815 RVA: 0x00008BDD File Offset: 0x00006DDD
		[DebuggerBrowsable(DebuggerBrowsableState.RootHidden)]
		public T[] Contents
		{
			get
			{
				return this._set.ToArray(this._set.Count);
			}
		}

		// Token: 0x04000031 RID: 49
		private readonly ImmutableSortedSet<T>.Builder _set;
	}
}
