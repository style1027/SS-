using System;
using System.Diagnostics;

namespace System.Collections.Immutable
{
	// Token: 0x0200001F RID: 31
	internal sealed class ImmutableArrayBuilderDebuggerProxy<T>
	{
		// Token: 0x0600016A RID: 362 RVA: 0x0000531D File Offset: 0x0000351D
		public ImmutableArrayBuilderDebuggerProxy(ImmutableArray<T>.Builder builder)
		{
			Requires.NotNull<ImmutableArray<T>.Builder>(builder, "builder");
			this._builder = builder;
		}

		// Token: 0x1700003A RID: 58
		// (get) Token: 0x0600016B RID: 363 RVA: 0x00005337 File Offset: 0x00003537
		[DebuggerBrowsable(DebuggerBrowsableState.RootHidden)]
		public T[] A
		{
			get
			{
				return this._builder.ToArray();
			}
		}

		// Token: 0x04000014 RID: 20
		private readonly ImmutableArray<T>.Builder _builder;
	}
}
