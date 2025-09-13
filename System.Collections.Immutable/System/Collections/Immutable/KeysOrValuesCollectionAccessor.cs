using System;
using System.Collections.Generic;
using System.Diagnostics;

namespace System.Collections.Immutable
{
	// Token: 0x02000035 RID: 53
	internal abstract class KeysOrValuesCollectionAccessor<TKey, TValue, T> : ICollection<T>, IEnumerable<!2>, IEnumerable, ICollection
	{
		// Token: 0x06000347 RID: 839 RVA: 0x00008DFD File Offset: 0x00006FFD
		protected KeysOrValuesCollectionAccessor(IImmutableDictionary<TKey, TValue> dictionary, IEnumerable<T> keysOrValues)
		{
			Requires.NotNull<IImmutableDictionary<TKey, TValue>>(dictionary, "dictionary");
			Requires.NotNull<IEnumerable<T>>(keysOrValues, "keysOrValues");
			this._dictionary = dictionary;
			this._keysOrValues = keysOrValues;
		}

		// Token: 0x17000086 RID: 134
		// (get) Token: 0x06000348 RID: 840 RVA: 0x00008E29 File Offset: 0x00007029
		public bool IsReadOnly
		{
			get
			{
				return true;
			}
		}

		// Token: 0x17000087 RID: 135
		// (get) Token: 0x06000349 RID: 841 RVA: 0x00008E2C File Offset: 0x0000702C
		public int Count
		{
			get
			{
				return this._dictionary.Count;
			}
		}

		// Token: 0x17000088 RID: 136
		// (get) Token: 0x0600034A RID: 842 RVA: 0x00008E39 File Offset: 0x00007039
		protected IImmutableDictionary<TKey, TValue> Dictionary
		{
			get
			{
				return this._dictionary;
			}
		}

		// Token: 0x0600034B RID: 843 RVA: 0x00008E41 File Offset: 0x00007041
		public void Add(T item)
		{
			throw new NotSupportedException();
		}

		// Token: 0x0600034C RID: 844 RVA: 0x00008E48 File Offset: 0x00007048
		public void Clear()
		{
			throw new NotSupportedException();
		}

		// Token: 0x0600034D RID: 845
		public abstract bool Contains(T item);

		// Token: 0x0600034E RID: 846 RVA: 0x00008E50 File Offset: 0x00007050
		public void CopyTo(T[] array, int arrayIndex)
		{
			Requires.NotNull<T[]>(array, "array");
			Requires.Range(arrayIndex >= 0, "arrayIndex", null);
			Requires.Range(array.Length >= arrayIndex + this.Count, "arrayIndex", null);
			foreach (T t in this)
			{
				array[arrayIndex++] = t;
			}
		}

		// Token: 0x0600034F RID: 847 RVA: 0x00008ED8 File Offset: 0x000070D8
		public bool Remove(T item)
		{
			throw new NotSupportedException();
		}

		// Token: 0x06000350 RID: 848 RVA: 0x00008EDF File Offset: 0x000070DF
		public IEnumerator<T> GetEnumerator()
		{
			return this._keysOrValues.GetEnumerator();
		}

		// Token: 0x06000351 RID: 849 RVA: 0x00008EEC File Offset: 0x000070EC
		IEnumerator IEnumerable.GetEnumerator()
		{
			return this.GetEnumerator();
		}

		// Token: 0x06000352 RID: 850 RVA: 0x00008EF4 File Offset: 0x000070F4
		void ICollection.CopyTo(Array array, int arrayIndex)
		{
			Requires.NotNull<Array>(array, "array");
			Requires.Range(arrayIndex >= 0, "arrayIndex", null);
			Requires.Range(array.Length >= arrayIndex + this.Count, "arrayIndex", null);
			foreach (T t in this)
			{
				array.SetValue(t, arrayIndex++);
			}
		}

		// Token: 0x17000089 RID: 137
		// (get) Token: 0x06000353 RID: 851 RVA: 0x00008F84 File Offset: 0x00007184
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		bool ICollection.IsSynchronized
		{
			get
			{
				return true;
			}
		}

		// Token: 0x1700008A RID: 138
		// (get) Token: 0x06000354 RID: 852 RVA: 0x00008F87 File Offset: 0x00007187
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		object ICollection.SyncRoot
		{
			get
			{
				return this;
			}
		}

		// Token: 0x04000035 RID: 53
		private readonly IImmutableDictionary<TKey, TValue> _dictionary;

		// Token: 0x04000036 RID: 54
		private readonly IEnumerable<T> _keysOrValues;
	}
}
