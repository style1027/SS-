using System;
using System.Collections;
using System.Collections.Generic;

namespace Engine
{
	// Token: 0x0200009B RID: 155
	public struct ReadOnlyList<T> : IList<T>, ICollection<T>, IEnumerable<!0>, IEnumerable
	{
		// Token: 0x170000E8 RID: 232
		// (get) Token: 0x060006C6 RID: 1734 RVA: 0x00025FDD File Offset: 0x000241DD
		public static ReadOnlyList<T> Empty
		{
			get
			{
				return ReadOnlyList<T>.m_empty;
			}
		}

		// Token: 0x170000E9 RID: 233
		public T this[int index]
		{
			get
			{
				return this.m_list[index];
			}
			set
			{
				throw new NotSupportedException("List is readonly.");
			}
		}

		// Token: 0x170000EA RID: 234
		// (get) Token: 0x060006C9 RID: 1737 RVA: 0x0002600F File Offset: 0x0002420F
		public int Count
		{
			get
			{
				return this.m_list.Count;
			}
		}

		// Token: 0x170000EB RID: 235
		// (get) Token: 0x060006CA RID: 1738 RVA: 0x0002601C File Offset: 0x0002421C
		public bool IsReadOnly
		{
			get
			{
				return true;
			}
		}

		// Token: 0x060006CB RID: 1739 RVA: 0x0002601F File Offset: 0x0002421F
		public ReadOnlyList(IList<T> list)
		{
			this.m_list = list;
		}

		// Token: 0x060006CC RID: 1740 RVA: 0x0002602C File Offset: 0x0002422C
		public ReadOnlyList<T>.Enumerator GetEnumerator()
		{
			return new ReadOnlyList<T>.Enumerator(this.m_list);
		}

		// Token: 0x060006CD RID: 1741 RVA: 0x0002604C File Offset: 0x0002424C
		public int IndexOf(T item)
		{
			return this.m_list.IndexOf(item);
		}

		// Token: 0x060006CE RID: 1742 RVA: 0x0002606C File Offset: 0x0002426C
		public T Find(Predicate<T> match)
		{
			bool flag = match == null;
			if (flag)
			{
				throw new ArgumentNullException("match", "Invalid Predicate");
			}
			for (int i = 0; i < this.Count; i++)
			{
				bool flag2 = match(this.m_list[i]);
				if (flag2)
				{
					return this.m_list[i];
				}
			}
			return default(T);
		}

		// Token: 0x060006CF RID: 1743 RVA: 0x000260E0 File Offset: 0x000242E0
		public void Insert(int index, T item)
		{
			throw new NotSupportedException("List is readonly.");
		}

		// Token: 0x060006D0 RID: 1744 RVA: 0x000260ED File Offset: 0x000242ED
		public void RemoveAt(int index)
		{
			throw new NotSupportedException("List is readonly.");
		}

		// Token: 0x060006D1 RID: 1745 RVA: 0x000260FA File Offset: 0x000242FA
		public void Add(T item)
		{
			throw new NotSupportedException("List is readonly.");
		}

		// Token: 0x060006D2 RID: 1746 RVA: 0x00026107 File Offset: 0x00024307
		public void Clear()
		{
			throw new NotSupportedException("List is readonly.");
		}

		// Token: 0x060006D3 RID: 1747 RVA: 0x00026114 File Offset: 0x00024314
		public bool Contains(T item)
		{
			return this.m_list.Contains(item);
		}

		// Token: 0x060006D4 RID: 1748 RVA: 0x00026132 File Offset: 0x00024332
		public void CopyTo(T[] array, int arrayIndex)
		{
			this.m_list.CopyTo(array, arrayIndex);
		}

		// Token: 0x060006D5 RID: 1749 RVA: 0x00026143 File Offset: 0x00024343
		public bool Remove(T item)
		{
			throw new NotSupportedException("List is readonly.");
		}

		// Token: 0x060006D6 RID: 1750 RVA: 0x00026150 File Offset: 0x00024350
		IEnumerator<T> IEnumerable<!0>.GetEnumerator()
		{
			return new ReadOnlyList<T>.Enumerator(this.m_list);
		}

		// Token: 0x060006D7 RID: 1751 RVA: 0x00026174 File Offset: 0x00024374
		IEnumerator IEnumerable.GetEnumerator()
		{
			return new ReadOnlyList<T>.Enumerator(this.m_list);
		}

		// Token: 0x04000372 RID: 882
		private IList<T> m_list;

		// Token: 0x04000373 RID: 883
		private static ReadOnlyList<T> m_empty = new ReadOnlyList<T>(new T[0]);

		// Token: 0x02000178 RID: 376
		public struct Enumerator : IEnumerator<T>, IDisposable, IEnumerator
		{
			// Token: 0x170001C8 RID: 456
			// (get) Token: 0x06000D34 RID: 3380 RVA: 0x00041210 File Offset: 0x0003F410
			public T Current
			{
				get
				{
					bool flag = this.m_index < 0 || this.m_index >= this.m_list.Count;
					if (flag)
					{
						throw new InvalidOperationException("Enumerator is not positioned on a valid element.");
					}
					return this.m_list[this.m_index];
				}
			}

			// Token: 0x170001C9 RID: 457
			// (get) Token: 0x06000D35 RID: 3381 RVA: 0x00041268 File Offset: 0x0003F468
			object IEnumerator.Current
			{
				get
				{
					bool flag = this.m_index < 0 || this.m_index >= this.m_list.Count;
					if (flag)
					{
						throw new InvalidOperationException("Enumerator is not positioned on a valid element.");
					}
					return this.m_list[this.m_index];
				}
			}

			// Token: 0x06000D36 RID: 3382 RVA: 0x000412C2 File Offset: 0x0003F4C2
			public Enumerator(IList<T> list)
			{
				this.m_list = list;
				this.m_index = -1;
			}

			// Token: 0x06000D37 RID: 3383 RVA: 0x000412D3 File Offset: 0x0003F4D3
			public void Dispose()
			{
			}

			// Token: 0x06000D38 RID: 3384 RVA: 0x000412D8 File Offset: 0x0003F4D8
			public bool MoveNext()
			{
				int num = this.m_index + 1;
				this.m_index = num;
				return num < this.m_list.Count;
			}

			// Token: 0x06000D39 RID: 3385 RVA: 0x00041308 File Offset: 0x0003F508
			public void Reset()
			{
				this.m_index = -1;
			}

			// Token: 0x0400069C RID: 1692
			private IList<T> m_list;

			// Token: 0x0400069D RID: 1693
			private int m_index;
		}
	}
}
