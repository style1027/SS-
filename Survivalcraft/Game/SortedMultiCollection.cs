using System;
using System.Collections;
using System.Collections.Generic;

namespace Game
{
	// Token: 0x0200034E RID: 846
	public class SortedMultiCollection<TKey, TValue> : IEnumerable<KeyValuePair<TKey, TValue>>, IEnumerable
	{
		// Token: 0x170003F0 RID: 1008
		// (get) Token: 0x06001C54 RID: 7252 RVA: 0x000FF2C0 File Offset: 0x000FD4C0
		public int Count
		{
			get
			{
				return this.m_count;
			}
		}

		// Token: 0x170003F1 RID: 1009
		// (get) Token: 0x06001C55 RID: 7253 RVA: 0x000FF2C8 File Offset: 0x000FD4C8
		// (set) Token: 0x06001C56 RID: 7254 RVA: 0x000FF2D4 File Offset: 0x000FD4D4
		public int Capacity
		{
			get
			{
				return this.m_array.Length;
			}
			set
			{
				value = Math.Max(Math.Max(4, this.m_count), value);
				if (value != this.m_array.Length)
				{
					KeyValuePair<TKey, TValue>[] array = new KeyValuePair<TKey, TValue>[value];
					Array.Copy(this.m_array, array, this.m_count);
					this.m_array = array;
				}
			}
		}

		// Token: 0x170003F2 RID: 1010
		public KeyValuePair<TKey, TValue> this[int i]
		{
			get
			{
				if (i < this.m_count)
				{
					return this.m_array[i];
				}
				throw new ArgumentOutOfRangeException();
			}
		}

		// Token: 0x06001C58 RID: 7256 RVA: 0x000FF33D File Offset: 0x000FD53D
		public SortedMultiCollection()
		{
			this.m_array = new KeyValuePair<TKey, TValue>[4];
			this.m_comparer = Comparer<TKey>.Default;
		}

		// Token: 0x06001C59 RID: 7257 RVA: 0x000FF35C File Offset: 0x000FD55C
		public SortedMultiCollection(IComparer<TKey> comparer)
		{
			this.m_array = new KeyValuePair<TKey, TValue>[4];
			this.m_comparer = comparer;
		}

		// Token: 0x06001C5A RID: 7258 RVA: 0x000FF377 File Offset: 0x000FD577
		public SortedMultiCollection(int capacity) : this(capacity, null)
		{
			capacity = Math.Max(capacity, 4);
			this.m_array = new KeyValuePair<TKey, TValue>[capacity];
			this.m_comparer = Comparer<TKey>.Default;
		}

		// Token: 0x06001C5B RID: 7259 RVA: 0x000FF3A1 File Offset: 0x000FD5A1
		public SortedMultiCollection(int capacity, IComparer<TKey> comparer)
		{
			capacity = Math.Max(capacity, 4);
			this.m_array = new KeyValuePair<TKey, TValue>[capacity];
			this.m_comparer = comparer;
		}

		// Token: 0x06001C5C RID: 7260 RVA: 0x000FF3C8 File Offset: 0x000FD5C8
		public void Add(TKey key, TValue value)
		{
			int num = this.Find(key);
			if (num < 0)
			{
				num = ~num;
			}
			this.EnsureCapacity(this.m_count + 1);
			Array.Copy(this.m_array, num, this.m_array, num + 1, this.m_count - num);
			this.m_array[num] = new KeyValuePair<TKey, TValue>(key, value);
			this.m_count++;
			this.m_version++;
		}

		// Token: 0x06001C5D RID: 7261 RVA: 0x000FF440 File Offset: 0x000FD640
		public void AddRange(IEnumerable<KeyValuePair<TKey, TValue>> items)
		{
			foreach (KeyValuePair<TKey, TValue> item in items)
			{
				this.Add(item.Key, item.Value);
			}
		}

		// Token: 0x06001C5E RID: 7262 RVA: 0x000FF498 File Offset: 0x000FD698
		public bool Remove(TKey key)
		{
			int num = this.Find(key);
			if (num >= 0)
			{
				Array.Copy(this.m_array, num + 1, this.m_array, num, this.m_count - num - 1);
				this.m_array[this.m_count - 1] = default(KeyValuePair<TKey, TValue>);
				this.m_count--;
				this.m_version++;
				return true;
			}
			return false;
		}

		// Token: 0x06001C5F RID: 7263 RVA: 0x000FF508 File Offset: 0x000FD708
		public void Clear()
		{
			for (int i = 0; i < this.m_count; i++)
			{
				this.m_array[i] = default(KeyValuePair<TKey, TValue>);
			}
			this.m_count = 0;
			this.m_version++;
		}

		// Token: 0x06001C60 RID: 7264 RVA: 0x000FF550 File Offset: 0x000FD750
		public bool TryGetValue(TKey key, out TValue value)
		{
			int num = this.Find(key);
			if (num >= 0)
			{
				value = this.m_array[num].Value;
				return true;
			}
			value = default(TValue);
			return false;
		}

		// Token: 0x06001C61 RID: 7265 RVA: 0x000FF58A File Offset: 0x000FD78A
		public bool ContainsKey(TKey key)
		{
			return this.Find(key) >= 0;
		}

		// Token: 0x06001C62 RID: 7266 RVA: 0x000FF599 File Offset: 0x000FD799
		public SortedMultiCollection<TKey, TValue>.Enumerator GetEnumerator()
		{
			return new SortedMultiCollection<TKey, TValue>.Enumerator(this);
		}

		// Token: 0x06001C63 RID: 7267 RVA: 0x000FF5A1 File Offset: 0x000FD7A1
		IEnumerator<KeyValuePair<TKey, TValue>> IEnumerable<KeyValuePair<!0, !1>>.GetEnumerator()
		{
			return new SortedMultiCollection<TKey, TValue>.Enumerator(this);
		}

		// Token: 0x06001C64 RID: 7268 RVA: 0x000FF5AE File Offset: 0x000FD7AE
		IEnumerator IEnumerable.GetEnumerator()
		{
			return new SortedMultiCollection<TKey, TValue>.Enumerator(this);
		}

		// Token: 0x06001C65 RID: 7269 RVA: 0x000FF5BB File Offset: 0x000FD7BB
		public void EnsureCapacity(int capacity)
		{
			if (capacity > this.Capacity)
			{
				this.Capacity = Math.Max(capacity, 2 * this.Capacity);
			}
		}

		// Token: 0x06001C66 RID: 7270 RVA: 0x000FF5DC File Offset: 0x000FD7DC
		public int Find(TKey key)
		{
			if (this.m_count > 0)
			{
				int num = 0;
				int num2 = this.m_count - 1;
				while (num <= num2)
				{
					int num3 = num + num2 >> 1;
					int num4 = this.m_comparer.Compare(this.m_array[num3].Key, key);
					if (num4 == 0)
					{
						return num3;
					}
					if (num4 < 0)
					{
						num = num3 + 1;
					}
					else
					{
						num2 = num3 - 1;
					}
				}
				return ~num;
			}
			return -1;
		}

		// Token: 0x040013C5 RID: 5061
		public const int MinCapacity = 4;

		// Token: 0x040013C6 RID: 5062
		public KeyValuePair<TKey, TValue>[] m_array;

		// Token: 0x040013C7 RID: 5063
		public int m_count;

		// Token: 0x040013C8 RID: 5064
		public int m_version;

		// Token: 0x040013C9 RID: 5065
		public IComparer<TKey> m_comparer;

		// Token: 0x020006D3 RID: 1747
		public struct Enumerator : IEnumerator<KeyValuePair<TKey, TValue>>, IDisposable, IEnumerator
		{
			// Token: 0x170007ED RID: 2029
			// (get) Token: 0x06003066 RID: 12390 RVA: 0x00166B1A File Offset: 0x00164D1A
			public KeyValuePair<TKey, TValue> Current
			{
				get
				{
					return this.m_current;
				}
			}

			// Token: 0x170007EE RID: 2030
			// (get) Token: 0x06003067 RID: 12391 RVA: 0x00166B22 File Offset: 0x00164D22
			object IEnumerator.Current
			{
				get
				{
					return this.m_current;
				}
			}

			// Token: 0x06003068 RID: 12392 RVA: 0x00166B2F File Offset: 0x00164D2F
			internal Enumerator(SortedMultiCollection<TKey, TValue> collection)
			{
				this.m_collection = collection;
				this.m_current = default(KeyValuePair<TKey, TValue>);
				this.m_index = 0;
				this.m_version = collection.m_version;
			}

			// Token: 0x06003069 RID: 12393 RVA: 0x00166B57 File Offset: 0x00164D57
			public void Dispose()
			{
			}

			// Token: 0x0600306A RID: 12394 RVA: 0x00166B5C File Offset: 0x00164D5C
			public bool MoveNext()
			{
				if (this.m_collection.m_version != this.m_version)
				{
					throw new InvalidOperationException("SortedMultiCollection was modified, enumeration cannot continue.");
				}
				if (this.m_index < this.m_collection.m_count)
				{
					this.m_current = this.m_collection.m_array[this.m_index];
					this.m_index++;
					return true;
				}
				this.m_current = default(KeyValuePair<TKey, TValue>);
				return false;
			}

			// Token: 0x0600306B RID: 12395 RVA: 0x00166BD3 File Offset: 0x00164DD3
			public void Reset()
			{
				if (this.m_collection.m_version != this.m_version)
				{
					throw new InvalidOperationException("SortedMultiCollection was modified, enumeration cannot continue.");
				}
				this.m_index = 0;
				this.m_current = default(KeyValuePair<TKey, TValue>);
			}

			// Token: 0x040022C6 RID: 8902
			public SortedMultiCollection<TKey, TValue> m_collection;

			// Token: 0x040022C7 RID: 8903
			public KeyValuePair<TKey, TValue> m_current;

			// Token: 0x040022C8 RID: 8904
			public int m_index;

			// Token: 0x040022C9 RID: 8905
			public int m_version;
		}
	}
}
