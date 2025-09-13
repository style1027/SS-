using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;

namespace MessagePack.Formatters
{
	// Token: 0x020000E3 RID: 227
	internal class Grouping<TKey, TElement> : IGrouping<TKey, TElement>, IEnumerable<TElement>, IEnumerable
	{
		// Token: 0x0600051A RID: 1306 RVA: 0x00019B37 File Offset: 0x00017D37
		public Grouping(TKey key, IEnumerable<TElement> elements)
		{
			this.key = key;
			this.elements = elements;
		}

		// Token: 0x17000046 RID: 70
		// (get) Token: 0x0600051B RID: 1307 RVA: 0x00019B4D File Offset: 0x00017D4D
		public TKey Key
		{
			get
			{
				return this.key;
			}
		}

		// Token: 0x0600051C RID: 1308 RVA: 0x00019B55 File Offset: 0x00017D55
		public IEnumerator<TElement> GetEnumerator()
		{
			return this.elements.GetEnumerator();
		}

		// Token: 0x0600051D RID: 1309 RVA: 0x00019B62 File Offset: 0x00017D62
		IEnumerator IEnumerable.GetEnumerator()
		{
			return this.elements.GetEnumerator();
		}

		// Token: 0x040001DD RID: 477
		private readonly TKey key;

		// Token: 0x040001DE RID: 478
		private readonly IEnumerable<TElement> elements;
	}
}
