using System;
using System.Collections.Generic;
using System.Diagnostics;

namespace System.Collections.Immutable
{
	// Token: 0x02000022 RID: 34
	internal class ImmutableDictionaryBuilderDebuggerProxy<TKey, TValue>
	{
		// Token: 0x060001CC RID: 460 RVA: 0x00006034 File Offset: 0x00004234
		public ImmutableDictionaryBuilderDebuggerProxy(ImmutableDictionary<TKey, TValue>.Builder map)
		{
			Requires.NotNull<ImmutableDictionary<TKey, TValue>.Builder>(map, "map");
			this._map = map;
		}

		// Token: 0x1700004F RID: 79
		// (get) Token: 0x060001CD RID: 461 RVA: 0x0000604E File Offset: 0x0000424E
		[DebuggerBrowsable(DebuggerBrowsableState.RootHidden)]
		public KeyValuePair<TKey, TValue>[] Contents
		{
			get
			{
				if (this._contents == null)
				{
					this._contents = this._map.ToArray(this._map.Count);
				}
				return this._contents;
			}
		}

		// Token: 0x0400001A RID: 26
		private readonly ImmutableDictionary<TKey, TValue>.Builder _map;

		// Token: 0x0400001B RID: 27
		private KeyValuePair<TKey, TValue>[] _contents;
	}
}
