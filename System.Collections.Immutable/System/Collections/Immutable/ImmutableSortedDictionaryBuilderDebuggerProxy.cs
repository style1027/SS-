using System;
using System.Collections.Generic;
using System.Diagnostics;

namespace System.Collections.Immutable
{
	// Token: 0x0200002F RID: 47
	internal class ImmutableSortedDictionaryBuilderDebuggerProxy<TKey, TValue>
	{
		// Token: 0x060002D6 RID: 726 RVA: 0x0000802A File Offset: 0x0000622A
		public ImmutableSortedDictionaryBuilderDebuggerProxy(ImmutableSortedDictionary<TKey, TValue>.Builder map)
		{
			Requires.NotNull<ImmutableSortedDictionary<TKey, TValue>.Builder>(map, "map");
			this._map = map;
		}

		// Token: 0x17000074 RID: 116
		// (get) Token: 0x060002D7 RID: 727 RVA: 0x00008044 File Offset: 0x00006244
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

		// Token: 0x0400002B RID: 43
		private readonly ImmutableSortedDictionary<TKey, TValue>.Builder _map;

		// Token: 0x0400002C RID: 44
		private KeyValuePair<TKey, TValue>[] _contents;
	}
}
