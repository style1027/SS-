using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;

namespace MessagePack.Formatters
{
	// Token: 0x020000E4 RID: 228
	internal class Lookup<TKey, TElement> : ILookup<TKey, TElement>, IEnumerable<IGrouping<TKey, TElement>>, IEnumerable
	{
		// Token: 0x0600051E RID: 1310 RVA: 0x00019B6F File Offset: 0x00017D6F
		public Lookup(Dictionary<TKey, IGrouping<TKey, TElement>> groupings)
		{
			this.groupings = groupings;
		}

		// Token: 0x17000047 RID: 71
		public IEnumerable<TElement> this[TKey key]
		{
			get
			{
				return this.groupings[key];
			}
		}

		// Token: 0x17000048 RID: 72
		// (get) Token: 0x06000520 RID: 1312 RVA: 0x00019B8C File Offset: 0x00017D8C
		public int Count
		{
			get
			{
				return this.groupings.Count;
			}
		}

		// Token: 0x06000521 RID: 1313 RVA: 0x00019B99 File Offset: 0x00017D99
		public bool Contains(TKey key)
		{
			return this.groupings.ContainsKey(key);
		}

		// Token: 0x06000522 RID: 1314 RVA: 0x00019BA7 File Offset: 0x00017DA7
		public IEnumerator<IGrouping<TKey, TElement>> GetEnumerator()
		{
			return this.groupings.Values.GetEnumerator();
		}

		// Token: 0x06000523 RID: 1315 RVA: 0x00019BBE File Offset: 0x00017DBE
		IEnumerator IEnumerable.GetEnumerator()
		{
			return this.groupings.Values.GetEnumerator();
		}

		// Token: 0x040001DF RID: 479
		private readonly Dictionary<TKey, IGrouping<TKey, TElement>> groupings;
	}
}
