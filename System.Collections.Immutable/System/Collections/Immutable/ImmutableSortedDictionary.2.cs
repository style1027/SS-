using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Threading;

namespace System.Collections.Immutable
{
	/// <summary>Represents an immutable sorted dictionary.
	/// NuGet package: System.Collections.Immutable (about immutable collections and how to install)</summary>
	/// <typeparam name="TKey">The type of the key contained in the dictionary.</typeparam>
	/// <typeparam name="TValue">The type of the value contained in the dictionary.</typeparam>
	// Token: 0x0200002E RID: 46
	[DebuggerDisplay("Count = {Count}")]
	[DebuggerTypeProxy(typeof(ImmutableDictionaryDebuggerProxy<, >))]
	public sealed class ImmutableSortedDictionary<TKey, TValue> : IImmutableDictionary<!0, !1>, IReadOnlyDictionary<TKey, TValue>, IReadOnlyCollection<KeyValuePair<TKey, TValue>>, IEnumerable<KeyValuePair<!0, !1>>, IEnumerable, ISortKeyCollection<TKey>, IDictionary<!0, !1>, ICollection<KeyValuePair<!0, !1>>, IDictionary, ICollection
	{
		// Token: 0x06000293 RID: 659 RVA: 0x000077C1 File Offset: 0x000059C1
		internal ImmutableSortedDictionary(IComparer<TKey> keyComparer = null, IEqualityComparer<TValue> valueComparer = null)
		{
			this._keyComparer = (keyComparer ?? Comparer<TKey>.Default);
			this._valueComparer = (valueComparer ?? EqualityComparer<TValue>.Default);
			this._root = ImmutableSortedDictionary<TKey, TValue>.Node.EmptyNode;
		}

		// Token: 0x06000294 RID: 660 RVA: 0x000077F4 File Offset: 0x000059F4
		private ImmutableSortedDictionary(ImmutableSortedDictionary<TKey, TValue>.Node root, int count, IComparer<TKey> keyComparer, IEqualityComparer<TValue> valueComparer)
		{
			Requires.NotNull<ImmutableSortedDictionary<TKey, TValue>.Node>(root, "root");
			Requires.Range(count >= 0, "count", null);
			Requires.NotNull<IComparer<TKey>>(keyComparer, "keyComparer");
			Requires.NotNull<IEqualityComparer<TValue>>(valueComparer, "valueComparer");
			root.Freeze();
			this._root = root;
			this._count = count;
			this._keyComparer = keyComparer;
			this._valueComparer = valueComparer;
		}

		/// <summary>Retrieves an empty immutable sorted dictionary that has the same ordering and key/value comparison rules as this dictionary instance.</summary>
		/// <returns>An empty dictionary with equivalent ordering and key/value comparison rules.</returns>
		// Token: 0x06000295 RID: 661 RVA: 0x0000785E File Offset: 0x00005A5E
		public ImmutableSortedDictionary<TKey, TValue> Clear()
		{
			if (!this._root.IsEmpty)
			{
				return ImmutableSortedDictionary<TKey, TValue>.Empty.WithComparers(this._keyComparer, this._valueComparer);
			}
			return this;
		}

		/// <summary>Gets the value comparer used to determine whether values are equal.</summary>
		/// <returns>The value comparer used to determine whether values are equal.</returns>
		// Token: 0x17000061 RID: 97
		// (get) Token: 0x06000296 RID: 662 RVA: 0x00007885 File Offset: 0x00005A85
		public IEqualityComparer<TValue> ValueComparer
		{
			get
			{
				return this._valueComparer;
			}
		}

		/// <summary>Gets a value that indicates whether this instance of the immutable sorted dictionary is empty.</summary>
		/// <returns>
		///   <see langword="true" /> if this instance is empty; otherwise, <see langword="false" />.</returns>
		// Token: 0x17000062 RID: 98
		// (get) Token: 0x06000297 RID: 663 RVA: 0x0000788D File Offset: 0x00005A8D
		public bool IsEmpty
		{
			get
			{
				return this._root.IsEmpty;
			}
		}

		/// <summary>Gets the number of key/value pairs in the immutable sorted dictionary.</summary>
		/// <returns>The number of key/value pairs in the dictionary.</returns>
		// Token: 0x17000063 RID: 99
		// (get) Token: 0x06000298 RID: 664 RVA: 0x0000789A File Offset: 0x00005A9A
		public int Count
		{
			get
			{
				return this._count;
			}
		}

		/// <summary>Gets the keys in the immutable sorted dictionary.</summary>
		/// <returns>The keys in the immutable dictionary.</returns>
		// Token: 0x17000064 RID: 100
		// (get) Token: 0x06000299 RID: 665 RVA: 0x000078A2 File Offset: 0x00005AA2
		public IEnumerable<TKey> Keys
		{
			get
			{
				return this._root.Keys;
			}
		}

		/// <summary>Gets the values in the immutable sorted dictionary.</summary>
		/// <returns>The values in the dictionary.</returns>
		// Token: 0x17000065 RID: 101
		// (get) Token: 0x0600029A RID: 666 RVA: 0x000078AF File Offset: 0x00005AAF
		public IEnumerable<TValue> Values
		{
			get
			{
				return this._root.Values;
			}
		}

		// Token: 0x0600029B RID: 667 RVA: 0x000078BC File Offset: 0x00005ABC
		IImmutableDictionary<TKey, TValue> IImmutableDictionary<!0, !1>.Clear()
		{
			return this.Clear();
		}

		// Token: 0x17000066 RID: 102
		// (get) Token: 0x0600029C RID: 668 RVA: 0x000078C4 File Offset: 0x00005AC4
		ICollection<TKey> IDictionary<!0, !1>.Keys
		{
			get
			{
				return new KeysCollectionAccessor<TKey, TValue>(this);
			}
		}

		// Token: 0x17000067 RID: 103
		// (get) Token: 0x0600029D RID: 669 RVA: 0x000078CC File Offset: 0x00005ACC
		ICollection<TValue> IDictionary<!0, !1>.Values
		{
			get
			{
				return new ValuesCollectionAccessor<TKey, TValue>(this);
			}
		}

		// Token: 0x17000068 RID: 104
		// (get) Token: 0x0600029E RID: 670 RVA: 0x000078D4 File Offset: 0x00005AD4
		bool ICollection<KeyValuePair<!0, !1>>.IsReadOnly
		{
			get
			{
				return true;
			}
		}

		/// <summary>Gets the key comparer for the immutable sorted dictionary.</summary>
		/// <returns>The key comparer for the dictionary.</returns>
		// Token: 0x17000069 RID: 105
		// (get) Token: 0x0600029F RID: 671 RVA: 0x000078D7 File Offset: 0x00005AD7
		public IComparer<TKey> KeyComparer
		{
			get
			{
				return this._keyComparer;
			}
		}

		// Token: 0x1700006A RID: 106
		// (get) Token: 0x060002A0 RID: 672 RVA: 0x000078DF File Offset: 0x00005ADF
		internal ImmutableSortedDictionary<TKey, TValue>.Node Root
		{
			get
			{
				return this._root;
			}
		}

		/// <summary>Gets the <paramref name="TValue" /> associated with the specified key.</summary>
		/// <param name="key">The key to retrieve the value for.</param>
		/// <returns>The value associated with the specified key. If no results are found, the operation throws an exception.</returns>
		// Token: 0x1700006B RID: 107
		public TValue this[TKey key]
		{
			get
			{
				Requires.NotNullAllowStructs<TKey>(key, "key");
				TValue result;
				if (this.TryGetValue(key, out result))
				{
					return result;
				}
				throw new KeyNotFoundException(SR.Format(SR.Arg_KeyNotFoundWithKey, key.ToString()));
			}
		}

		/// <summary>Returns a read-only reference to the value associated with the provided <paramref name="key" />.</summary>
		/// <param name="key" />
		/// <exception cref="T:System.Collections.Generic.KeyNotFoundException">The <paramref name="key" /> is not present.</exception>
		// Token: 0x060002A2 RID: 674 RVA: 0x00007929 File Offset: 0x00005B29
		public ref readonly TValue ValueRef(TKey key)
		{
			Requires.NotNullAllowStructs<TKey>(key, "key");
			return this._root.ValueRef(key, this._keyComparer);
		}

		// Token: 0x1700006C RID: 108
		TValue IDictionary<!0, !1>.this[TKey key]
		{
			get
			{
				return this[key];
			}
			set
			{
				throw new NotSupportedException();
			}
		}

		/// <summary>Creates an immutable sorted dictionary with the same contents as this dictionary that can be efficiently mutated across multiple operations by using standard mutable interfaces.</summary>
		/// <returns>A collection with the same contents as this dictionary.</returns>
		// Token: 0x060002A5 RID: 677 RVA: 0x00007958 File Offset: 0x00005B58
		public ImmutableSortedDictionary<TKey, TValue>.Builder ToBuilder()
		{
			return new ImmutableSortedDictionary<TKey, TValue>.Builder(this);
		}

		/// <summary>Adds an element with the specified key and value to the immutable sorted dictionary.</summary>
		/// <param name="key">The key of the entry to add.</param>
		/// <param name="value">The value of entry to add.</param>
		/// <returns>A new immutable sorted dictionary that contains the additional key/value pair.</returns>
		/// <exception cref="T:System.ArgumentException">The given key already exists in the dictionary but has a different value.</exception>
		// Token: 0x060002A6 RID: 678 RVA: 0x00007960 File Offset: 0x00005B60
		public ImmutableSortedDictionary<TKey, TValue> Add(TKey key, TValue value)
		{
			Requires.NotNullAllowStructs<TKey>(key, "key");
			bool flag;
			ImmutableSortedDictionary<TKey, TValue>.Node root = this._root.Add(key, value, this._keyComparer, this._valueComparer, out flag);
			return this.Wrap(root, this._count + 1);
		}

		/// <summary>Sets the specified key and value in the immutable sorted dictionary, possibly overwriting an existing value for the given key.</summary>
		/// <param name="key">The key of the entry to add.</param>
		/// <param name="value">The key value to set.</param>
		/// <returns>A new immutable sorted dictionary that contains the specified key/value pair.</returns>
		// Token: 0x060002A7 RID: 679 RVA: 0x000079A4 File Offset: 0x00005BA4
		public ImmutableSortedDictionary<TKey, TValue> SetItem(TKey key, TValue value)
		{
			Requires.NotNullAllowStructs<TKey>(key, "key");
			bool flag;
			bool flag2;
			ImmutableSortedDictionary<TKey, TValue>.Node root = this._root.SetItem(key, value, this._keyComparer, this._valueComparer, out flag, out flag2);
			return this.Wrap(root, flag ? this._count : (this._count + 1));
		}

		/// <summary>Sets the specified key/value pairs in the immutable sorted dictionary, possibly overwriting existing values for the keys.</summary>
		/// <param name="items">The key/value pairs to set in the dictionary. If any of the keys already exist in the dictionary, this method will overwrite their previous values.</param>
		/// <returns>An immutable dictionary that contains the specified key/value pairs.</returns>
		// Token: 0x060002A8 RID: 680 RVA: 0x000079F4 File Offset: 0x00005BF4
		public ImmutableSortedDictionary<TKey, TValue> SetItems(IEnumerable<KeyValuePair<TKey, TValue>> items)
		{
			Requires.NotNull<IEnumerable<KeyValuePair<TKey, TValue>>>(items, "items");
			return this.AddRange(items, true, false);
		}

		/// <summary>Adds the specific key/value pairs to the immutable sorted dictionary.</summary>
		/// <param name="items">The key/value pairs to add.</param>
		/// <returns>A new immutable dictionary that contains the additional key/value pairs.</returns>
		/// <exception cref="T:System.ArgumentException">One of the given keys already exists in the dictionary but has a different value.</exception>
		// Token: 0x060002A9 RID: 681 RVA: 0x00007A0A File Offset: 0x00005C0A
		public ImmutableSortedDictionary<TKey, TValue> AddRange(IEnumerable<KeyValuePair<TKey, TValue>> items)
		{
			Requires.NotNull<IEnumerable<KeyValuePair<TKey, TValue>>>(items, "items");
			return this.AddRange(items, false, false);
		}

		/// <summary>Removes the element with the specified value from the immutable sorted dictionary.</summary>
		/// <param name="value">The value of the element to remove.</param>
		/// <returns>A new immutable dictionary with the specified element removed; or this instance if the specified value cannot be found in the dictionary.</returns>
		// Token: 0x060002AA RID: 682 RVA: 0x00007A20 File Offset: 0x00005C20
		public ImmutableSortedDictionary<TKey, TValue> Remove(TKey value)
		{
			Requires.NotNullAllowStructs<TKey>(value, "value");
			bool flag;
			ImmutableSortedDictionary<TKey, TValue>.Node root = this._root.Remove(value, this._keyComparer, out flag);
			return this.Wrap(root, this._count - 1);
		}

		/// <summary>Removes the elements with the specified keys from the immutable sorted dictionary.</summary>
		/// <param name="keys">The keys of the elements to remove.</param>
		/// <returns>A new immutable dictionary with the specified keys removed; or this instance if the specified keys cannot be found in the dictionary.</returns>
		// Token: 0x060002AB RID: 683 RVA: 0x00007A5C File Offset: 0x00005C5C
		public ImmutableSortedDictionary<TKey, TValue> RemoveRange(IEnumerable<TKey> keys)
		{
			Requires.NotNull<IEnumerable<TKey>>(keys, "keys");
			ImmutableSortedDictionary<TKey, TValue>.Node node = this._root;
			int num = this._count;
			foreach (TKey key in keys)
			{
				bool flag;
				ImmutableSortedDictionary<TKey, TValue>.Node node2 = node.Remove(key, this._keyComparer, out flag);
				if (flag)
				{
					node = node2;
					num--;
				}
			}
			return this.Wrap(node, num);
		}

		/// <summary>Gets an instance of the immutable sorted dictionary that uses the specified key and value comparers.</summary>
		/// <param name="keyComparer">The key comparer to use.</param>
		/// <param name="valueComparer">The value comparer to use.</param>
		/// <returns>An instance of the immutable dictionary that uses the given comparers.</returns>
		// Token: 0x060002AC RID: 684 RVA: 0x00007ADC File Offset: 0x00005CDC
		public ImmutableSortedDictionary<TKey, TValue> WithComparers(IComparer<TKey> keyComparer, IEqualityComparer<TValue> valueComparer)
		{
			if (keyComparer == null)
			{
				keyComparer = Comparer<TKey>.Default;
			}
			if (valueComparer == null)
			{
				valueComparer = EqualityComparer<TValue>.Default;
			}
			if (keyComparer != this._keyComparer)
			{
				ImmutableSortedDictionary<TKey, TValue> immutableSortedDictionary = new ImmutableSortedDictionary<TKey, TValue>(ImmutableSortedDictionary<TKey, TValue>.Node.EmptyNode, 0, keyComparer, valueComparer);
				return immutableSortedDictionary.AddRange(this, false, true);
			}
			if (valueComparer == this._valueComparer)
			{
				return this;
			}
			return new ImmutableSortedDictionary<TKey, TValue>(this._root, this._count, this._keyComparer, valueComparer);
		}

		/// <summary>Gets an instance of the immutable sorted dictionary that uses the specified key comparer.</summary>
		/// <param name="keyComparer">The key comparer to use.</param>
		/// <returns>An instance of the immutable dictionary that uses the given comparer.</returns>
		// Token: 0x060002AD RID: 685 RVA: 0x00007B43 File Offset: 0x00005D43
		public ImmutableSortedDictionary<TKey, TValue> WithComparers(IComparer<TKey> keyComparer)
		{
			return this.WithComparers(keyComparer, this._valueComparer);
		}

		/// <summary>Determines whether the immutable sorted dictionary contains an element with the specified value.</summary>
		/// <param name="value">The value to locate. The value can be <see langword="null" /> for reference types.</param>
		/// <returns>
		///   <see langword="true" /> if the dictionary contains an element with the specified value; otherwise, <see langword="false" />.</returns>
		// Token: 0x060002AE RID: 686 RVA: 0x00007B52 File Offset: 0x00005D52
		public bool ContainsValue(TValue value)
		{
			return this._root.ContainsValue(value, this._valueComparer);
		}

		// Token: 0x060002AF RID: 687 RVA: 0x00007B66 File Offset: 0x00005D66
		[ExcludeFromCodeCoverage]
		IImmutableDictionary<TKey, TValue> IImmutableDictionary<!0, !1>.Add(TKey key, TValue value)
		{
			return this.Add(key, value);
		}

		// Token: 0x060002B0 RID: 688 RVA: 0x00007B70 File Offset: 0x00005D70
		[ExcludeFromCodeCoverage]
		IImmutableDictionary<TKey, TValue> IImmutableDictionary<!0, !1>.SetItem(TKey key, TValue value)
		{
			return this.SetItem(key, value);
		}

		// Token: 0x060002B1 RID: 689 RVA: 0x00007B7A File Offset: 0x00005D7A
		IImmutableDictionary<TKey, TValue> IImmutableDictionary<!0, !1>.SetItems(IEnumerable<KeyValuePair<TKey, TValue>> items)
		{
			return this.SetItems(items);
		}

		// Token: 0x060002B2 RID: 690 RVA: 0x00007B83 File Offset: 0x00005D83
		[ExcludeFromCodeCoverage]
		IImmutableDictionary<TKey, TValue> IImmutableDictionary<!0, !1>.AddRange(IEnumerable<KeyValuePair<TKey, TValue>> pairs)
		{
			return this.AddRange(pairs);
		}

		// Token: 0x060002B3 RID: 691 RVA: 0x00007B8C File Offset: 0x00005D8C
		[ExcludeFromCodeCoverage]
		IImmutableDictionary<TKey, TValue> IImmutableDictionary<!0, !1>.RemoveRange(IEnumerable<TKey> keys)
		{
			return this.RemoveRange(keys);
		}

		// Token: 0x060002B4 RID: 692 RVA: 0x00007B95 File Offset: 0x00005D95
		[ExcludeFromCodeCoverage]
		IImmutableDictionary<TKey, TValue> IImmutableDictionary<!0, !1>.Remove(TKey key)
		{
			return this.Remove(key);
		}

		/// <summary>Determines whether this immutable sorted map contains the specified key.</summary>
		/// <param name="key">The key to locate.</param>
		/// <returns>
		///   <see langword="true" /> if the immutable dictionary contains the specified key; otherwise, <see langword="false" />.</returns>
		// Token: 0x060002B5 RID: 693 RVA: 0x00007B9E File Offset: 0x00005D9E
		public bool ContainsKey(TKey key)
		{
			Requires.NotNullAllowStructs<TKey>(key, "key");
			return this._root.ContainsKey(key, this._keyComparer);
		}

		/// <summary>Determines whether this immutable sorted dictionary contains the specified key/value pair.</summary>
		/// <param name="pair">The key/value pair to locate.</param>
		/// <returns>
		///   <see langword="true" /> if the specified key/value pair is found in the dictionary; otherwise, <see langword="false" />.</returns>
		// Token: 0x060002B6 RID: 694 RVA: 0x00007BBD File Offset: 0x00005DBD
		public bool Contains(KeyValuePair<TKey, TValue> pair)
		{
			return this._root.Contains(pair, this._keyComparer, this._valueComparer);
		}

		/// <summary>Gets the value associated with the specified key.</summary>
		/// <param name="key">The key whose value will be retrieved.</param>
		/// <param name="value">When this method returns, contains the value associated with the specified key, if the key is found; otherwise, contains the default value for the type of the <paramref name="value" /> parameter.</param>
		/// <returns>
		///   <see langword="true" /> if the dictionary contains an element with the specified key; otherwise, <see langword="false" />.</returns>
		// Token: 0x060002B7 RID: 695 RVA: 0x00007BD7 File Offset: 0x00005DD7
		public bool TryGetValue(TKey key, out TValue value)
		{
			Requires.NotNullAllowStructs<TKey>(key, "key");
			return this._root.TryGetValue(key, this._keyComparer, out value);
		}

		/// <summary>Determines whether this dictionary contains a specified key.</summary>
		/// <param name="equalKey">The key to search for.</param>
		/// <param name="actualKey">The matching key located in the dictionary if found, or <c>equalkey</c> if no match is found.</param>
		/// <returns>
		///   <see langword="true" /> if a match for <paramref name="equalKey" /> is found; otherwise, <see langword="false" />.</returns>
		// Token: 0x060002B8 RID: 696 RVA: 0x00007BF7 File Offset: 0x00005DF7
		public bool TryGetKey(TKey equalKey, out TKey actualKey)
		{
			Requires.NotNullAllowStructs<TKey>(equalKey, "equalKey");
			return this._root.TryGetKey(equalKey, this._keyComparer, out actualKey);
		}

		// Token: 0x060002B9 RID: 697 RVA: 0x00007C17 File Offset: 0x00005E17
		void IDictionary<!0, !1>.Add(TKey key, TValue value)
		{
			throw new NotSupportedException();
		}

		// Token: 0x060002BA RID: 698 RVA: 0x00007C1E File Offset: 0x00005E1E
		bool IDictionary<!0, !1>.Remove(TKey key)
		{
			throw new NotSupportedException();
		}

		// Token: 0x060002BB RID: 699 RVA: 0x00007C25 File Offset: 0x00005E25
		void ICollection<KeyValuePair<!0, !1>>.Add(KeyValuePair<TKey, TValue> item)
		{
			throw new NotSupportedException();
		}

		// Token: 0x060002BC RID: 700 RVA: 0x00007C2C File Offset: 0x00005E2C
		void ICollection<KeyValuePair<!0, !1>>.Clear()
		{
			throw new NotSupportedException();
		}

		// Token: 0x060002BD RID: 701 RVA: 0x00007C33 File Offset: 0x00005E33
		bool ICollection<KeyValuePair<!0, !1>>.Remove(KeyValuePair<TKey, TValue> item)
		{
			throw new NotSupportedException();
		}

		// Token: 0x060002BE RID: 702 RVA: 0x00007C3C File Offset: 0x00005E3C
		void ICollection<KeyValuePair<!0, !1>>.CopyTo(KeyValuePair<TKey, TValue>[] array, int arrayIndex)
		{
			Requires.NotNull<KeyValuePair<TKey, TValue>[]>(array, "array");
			Requires.Range(arrayIndex >= 0, "arrayIndex", null);
			Requires.Range(array.Length >= arrayIndex + this.Count, "arrayIndex", null);
			foreach (KeyValuePair<TKey, TValue> keyValuePair in this)
			{
				array[arrayIndex++] = keyValuePair;
			}
		}

		/// <summary>Gets a value indicating whether the <see cref="T:System.Collections.IDictionary" /> object has a fixed size.</summary>
		/// <returns>
		///   <see langword="true" /> if the <see cref="T:System.Collections.IDictionary" /> object has a fixed size; otherwise, <see langword="false" />.</returns>
		// Token: 0x1700006D RID: 109
		// (get) Token: 0x060002BF RID: 703 RVA: 0x00007CC8 File Offset: 0x00005EC8
		bool IDictionary.IsFixedSize
		{
			get
			{
				return true;
			}
		}

		/// <summary>Gets a value indicating whether the <see cref="T:System.Collections.Generic.ICollection`1" /> is read-only.</summary>
		/// <returns>
		///   <see langword="true" /> if the <see cref="T:System.Collections.Generic.ICollection`1" /> is read-only; otherwise, <see langword="false" />.</returns>
		// Token: 0x1700006E RID: 110
		// (get) Token: 0x060002C0 RID: 704 RVA: 0x00007CCB File Offset: 0x00005ECB
		bool IDictionary.IsReadOnly
		{
			get
			{
				return true;
			}
		}

		/// <summary>Gets an <see cref="T:System.Collections.Generic.ICollection`1" /> containing the keys of the <see cref="T:System.Collections.Generic.IDictionary`2" />.</summary>
		/// <returns>An <see cref="T:System.Collections.Generic.ICollection`1" /> containing the keys of the object that implements <see cref="T:System.Collections.Generic.IDictionary`2" />.</returns>
		// Token: 0x1700006F RID: 111
		// (get) Token: 0x060002C1 RID: 705 RVA: 0x00007CCE File Offset: 0x00005ECE
		ICollection IDictionary.Keys
		{
			get
			{
				return new KeysCollectionAccessor<TKey, TValue>(this);
			}
		}

		/// <summary>Gets an <see cref="T:System.Collections.Generic.ICollection`1" /> containing the values in the <see cref="T:System.Collections.Generic.IDictionary`2" />.</summary>
		/// <returns>An <see cref="T:System.Collections.Generic.ICollection`1" /> containing the values in the object that implements <see cref="T:System.Collections.Generic.IDictionary`2" />.</returns>
		// Token: 0x17000070 RID: 112
		// (get) Token: 0x060002C2 RID: 706 RVA: 0x00007CD6 File Offset: 0x00005ED6
		ICollection IDictionary.Values
		{
			get
			{
				return new ValuesCollectionAccessor<TKey, TValue>(this);
			}
		}

		/// <summary>Adds an element with the provided key and value to the dictionary object.</summary>
		/// <param name="key">The object to use as the key of the element to add.</param>
		/// <param name="value">The object to use as the value of the element to add.</param>
		// Token: 0x060002C3 RID: 707 RVA: 0x00007CDE File Offset: 0x00005EDE
		void IDictionary.Add(object key, object value)
		{
			throw new NotSupportedException();
		}

		/// <summary>Determines whether the immutable dictionary object contains an element with the specified key.</summary>
		/// <param name="key">The key to locate in the dictionary object.</param>
		/// <returns>
		///   <see langword="true" /> if the dictionary contains an element with the key; otherwise, <see langword="false" />.</returns>
		// Token: 0x060002C4 RID: 708 RVA: 0x00007CE5 File Offset: 0x00005EE5
		bool IDictionary.Contains(object key)
		{
			return this.ContainsKey((TKey)((object)key));
		}

		/// <summary>Returns an <see cref="T:System.Collections.IDictionaryEnumerator" /> object for the immutable dictionary object.</summary>
		/// <returns>An enumerator object for the dictionary object.</returns>
		// Token: 0x060002C5 RID: 709 RVA: 0x00007CF3 File Offset: 0x00005EF3
		IDictionaryEnumerator IDictionary.GetEnumerator()
		{
			return new DictionaryEnumerator<TKey, TValue>(this.GetEnumerator());
		}

		/// <summary>Removes the element with the specified key from the immutable dictionary object.</summary>
		/// <param name="key">The key of the element to remove.</param>
		// Token: 0x060002C6 RID: 710 RVA: 0x00007D05 File Offset: 0x00005F05
		void IDictionary.Remove(object key)
		{
			throw new NotSupportedException();
		}

		/// <summary>Gets or sets the element with the specified key.</summary>
		/// <param name="key">The key.</param>
		// Token: 0x17000071 RID: 113
		object IDictionary.this[object key]
		{
			get
			{
				return this[(TKey)((object)key)];
			}
			set
			{
				throw new NotSupportedException();
			}
		}

		/// <summary>Clears this instance.</summary>
		/// <exception cref="T:System.NotSupportedException">The dictionary object is read-only.</exception>
		// Token: 0x060002C9 RID: 713 RVA: 0x00007D26 File Offset: 0x00005F26
		void IDictionary.Clear()
		{
			throw new NotSupportedException();
		}

		/// <summary>Copies the elements of the dictionary to an array, starting at a particular array index.</summary>
		/// <param name="array">The one-dimensional array that is the destination of the elements copied from the dictionary. The array must have zero-based indexing.</param>
		/// <param name="index">The zero-based index in <paramref name="array" /> at which copying begins.</param>
		// Token: 0x060002CA RID: 714 RVA: 0x00007D2D File Offset: 0x00005F2D
		void ICollection.CopyTo(Array array, int index)
		{
			this._root.CopyTo(array, index, this.Count);
		}

		/// <summary>Gets an object that can be used to synchronize access to the <see cref="T:System.Collections.ICollection" />.</summary>
		/// <returns>An object that can be used to synchronize access to the <see cref="T:System.Collections.ICollection" />.</returns>
		// Token: 0x17000072 RID: 114
		// (get) Token: 0x060002CB RID: 715 RVA: 0x00007D42 File Offset: 0x00005F42
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		object ICollection.SyncRoot
		{
			get
			{
				return this;
			}
		}

		/// <summary>Gets a value indicating whether access to the <see cref="T:System.Collections.ICollection" /> is synchronized (thread safe).</summary>
		/// <returns>
		///   <see langword="true" /> if access to the <see cref="T:System.Collections.ICollection" /> is synchronized (thread-safe); otherwise, <see langword="false" />.</returns>
		// Token: 0x17000073 RID: 115
		// (get) Token: 0x060002CC RID: 716 RVA: 0x00007D45 File Offset: 0x00005F45
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		bool ICollection.IsSynchronized
		{
			get
			{
				return true;
			}
		}

		// Token: 0x060002CD RID: 717 RVA: 0x00007D48 File Offset: 0x00005F48
		[ExcludeFromCodeCoverage]
		IEnumerator<KeyValuePair<TKey, TValue>> IEnumerable<KeyValuePair<!0, !1>>.GetEnumerator()
		{
			if (!this.IsEmpty)
			{
				return this.GetEnumerator();
			}
			return Enumerable.Empty<KeyValuePair<TKey, TValue>>().GetEnumerator();
		}

		/// <summary>Returns an enumerator that iterates through a collection.</summary>
		/// <returns>An enumerator object that can be used to iterate through the collection.</returns>
		// Token: 0x060002CE RID: 718 RVA: 0x00007D75 File Offset: 0x00005F75
		[ExcludeFromCodeCoverage]
		IEnumerator IEnumerable.GetEnumerator()
		{
			return this.GetEnumerator();
		}

		/// <summary>Returns an enumerator that iterates through the immutable sorted dictionary.</summary>
		/// <returns>An enumerator that can be used to iterate through the dictionary.</returns>
		// Token: 0x060002CF RID: 719 RVA: 0x00007D82 File Offset: 0x00005F82
		public ImmutableSortedDictionary<TKey, TValue>.Enumerator GetEnumerator()
		{
			return this._root.GetEnumerator();
		}

		// Token: 0x060002D0 RID: 720 RVA: 0x00007D8F File Offset: 0x00005F8F
		private static ImmutableSortedDictionary<TKey, TValue> Wrap(ImmutableSortedDictionary<TKey, TValue>.Node root, int count, IComparer<TKey> keyComparer, IEqualityComparer<TValue> valueComparer)
		{
			if (!root.IsEmpty)
			{
				return new ImmutableSortedDictionary<TKey, TValue>(root, count, keyComparer, valueComparer);
			}
			return ImmutableSortedDictionary<TKey, TValue>.Empty.WithComparers(keyComparer, valueComparer);
		}

		// Token: 0x060002D1 RID: 721 RVA: 0x00007DB0 File Offset: 0x00005FB0
		private static bool TryCastToImmutableMap(IEnumerable<KeyValuePair<TKey, TValue>> sequence, out ImmutableSortedDictionary<TKey, TValue> other)
		{
			other = (sequence as ImmutableSortedDictionary<TKey, TValue>);
			if (other != null)
			{
				return true;
			}
			ImmutableSortedDictionary<TKey, TValue>.Builder builder = sequence as ImmutableSortedDictionary<TKey, TValue>.Builder;
			if (builder != null)
			{
				other = builder.ToImmutable();
				return true;
			}
			return false;
		}

		// Token: 0x060002D2 RID: 722 RVA: 0x00007DE0 File Offset: 0x00005FE0
		private ImmutableSortedDictionary<TKey, TValue> AddRange(IEnumerable<KeyValuePair<TKey, TValue>> items, bool overwriteOnCollision, bool avoidToSortedMap)
		{
			Requires.NotNull<IEnumerable<KeyValuePair<TKey, TValue>>>(items, "items");
			if (this.IsEmpty && !avoidToSortedMap)
			{
				return this.FillFromEmpty(items, overwriteOnCollision);
			}
			ImmutableSortedDictionary<TKey, TValue>.Node node = this._root;
			int num = this._count;
			foreach (KeyValuePair<TKey, TValue> keyValuePair in items)
			{
				bool flag = false;
				bool flag2;
				ImmutableSortedDictionary<TKey, TValue>.Node node2 = overwriteOnCollision ? node.SetItem(keyValuePair.Key, keyValuePair.Value, this._keyComparer, this._valueComparer, out flag, out flag2) : node.Add(keyValuePair.Key, keyValuePair.Value, this._keyComparer, this._valueComparer, out flag2);
				if (flag2)
				{
					node = node2;
					if (!flag)
					{
						num++;
					}
				}
			}
			return this.Wrap(node, num);
		}

		// Token: 0x060002D3 RID: 723 RVA: 0x00007EB8 File Offset: 0x000060B8
		private ImmutableSortedDictionary<TKey, TValue> Wrap(ImmutableSortedDictionary<TKey, TValue>.Node root, int adjustedCountIfDifferentRoot)
		{
			if (this._root == root)
			{
				return this;
			}
			if (!root.IsEmpty)
			{
				return new ImmutableSortedDictionary<TKey, TValue>(root, adjustedCountIfDifferentRoot, this._keyComparer, this._valueComparer);
			}
			return this.Clear();
		}

		// Token: 0x060002D4 RID: 724 RVA: 0x00007EE8 File Offset: 0x000060E8
		private ImmutableSortedDictionary<TKey, TValue> FillFromEmpty(IEnumerable<KeyValuePair<TKey, TValue>> items, bool overwriteOnCollision)
		{
			Requires.NotNull<IEnumerable<KeyValuePair<TKey, TValue>>>(items, "items");
			ImmutableSortedDictionary<TKey, TValue> immutableSortedDictionary;
			if (ImmutableSortedDictionary<TKey, TValue>.TryCastToImmutableMap(items, out immutableSortedDictionary))
			{
				return immutableSortedDictionary.WithComparers(this.KeyComparer, this.ValueComparer);
			}
			IDictionary<TKey, TValue> dictionary = items as IDictionary<!0, !1>;
			SortedDictionary<TKey, TValue> sortedDictionary;
			if (dictionary != null)
			{
				sortedDictionary = new SortedDictionary<TKey, TValue>(dictionary, this.KeyComparer);
			}
			else
			{
				sortedDictionary = new SortedDictionary<TKey, TValue>(this.KeyComparer);
				foreach (KeyValuePair<TKey, TValue> keyValuePair in items)
				{
					TValue x;
					if (overwriteOnCollision)
					{
						sortedDictionary[keyValuePair.Key] = keyValuePair.Value;
					}
					else if (sortedDictionary.TryGetValue(keyValuePair.Key, out x))
					{
						if (!this._valueComparer.Equals(x, keyValuePair.Value))
						{
							throw new ArgumentException(SR.Format(SR.DuplicateKey, keyValuePair.Key));
						}
					}
					else
					{
						sortedDictionary.Add(keyValuePair.Key, keyValuePair.Value);
					}
				}
			}
			if (sortedDictionary.Count == 0)
			{
				return this;
			}
			ImmutableSortedDictionary<TKey, TValue>.Node root = ImmutableSortedDictionary<TKey, TValue>.Node.NodeTreeFromSortedDictionary(sortedDictionary);
			return new ImmutableSortedDictionary<TKey, TValue>(root, sortedDictionary.Count, this.KeyComparer, this.ValueComparer);
		}

		/// <summary>Gets an empty immutable sorted dictionary.</summary>
		// Token: 0x04000026 RID: 38
		public static readonly ImmutableSortedDictionary<TKey, TValue> Empty = new ImmutableSortedDictionary<TKey, TValue>(null, null);

		// Token: 0x04000027 RID: 39
		private readonly ImmutableSortedDictionary<TKey, TValue>.Node _root;

		// Token: 0x04000028 RID: 40
		private readonly int _count;

		// Token: 0x04000029 RID: 41
		private readonly IComparer<TKey> _keyComparer;

		// Token: 0x0400002A RID: 42
		private readonly IEqualityComparer<TValue> _valueComparer;

		/// <summary>Represents a sorted dictionary that mutates with little or no memory allocations and that can produce or build on immutable sorted dictionary instances very efficiently.
		/// NuGet package: System.Collections.Immutable (about immutable collections and how to install)</summary>
		/// <typeparam name="TKey" />
		/// <typeparam name="TValue" />
		// Token: 0x02000067 RID: 103
		[DebuggerDisplay("Count = {Count}")]
		[DebuggerTypeProxy(typeof(ImmutableSortedDictionaryBuilderDebuggerProxy<, >))]
		public sealed class Builder : IDictionary<!0, !1>, ICollection<KeyValuePair<!0, !1>>, IEnumerable<KeyValuePair<!0, !1>>, IEnumerable, IReadOnlyDictionary<TKey, TValue>, IReadOnlyCollection<KeyValuePair<TKey, TValue>>, IDictionary, ICollection
		{
			// Token: 0x06000555 RID: 1365 RVA: 0x0000E404 File Offset: 0x0000C604
			internal Builder(ImmutableSortedDictionary<TKey, TValue> map)
			{
				Requires.NotNull<ImmutableSortedDictionary<TKey, TValue>>(map, "map");
				this._root = map._root;
				this._keyComparer = map.KeyComparer;
				this._valueComparer = map.ValueComparer;
				this._count = map.Count;
				this._immutable = map;
			}

			// Token: 0x17000100 RID: 256
			// (get) Token: 0x06000556 RID: 1366 RVA: 0x0000E47A File Offset: 0x0000C67A
			ICollection<TKey> IDictionary<!0, !1>.Keys
			{
				get
				{
					return this.Root.Keys.ToArray(this.Count);
				}
			}

			/// <summary>Gets a strongly typed, read-only collection of elements.</summary>
			/// <returns>A strongly typed, read-only collection of elements.</returns>
			// Token: 0x17000101 RID: 257
			// (get) Token: 0x06000557 RID: 1367 RVA: 0x0000E492 File Offset: 0x0000C692
			public IEnumerable<TKey> Keys
			{
				get
				{
					return this.Root.Keys;
				}
			}

			// Token: 0x17000102 RID: 258
			// (get) Token: 0x06000558 RID: 1368 RVA: 0x0000E49F File Offset: 0x0000C69F
			ICollection<TValue> IDictionary<!0, !1>.Values
			{
				get
				{
					return this.Root.Values.ToArray(this.Count);
				}
			}

			/// <summary>Gets a collection that contains the values of the immutable sorted dictionary.</summary>
			/// <returns>A collection that contains the values of the object that implements the dictionary.</returns>
			// Token: 0x17000103 RID: 259
			// (get) Token: 0x06000559 RID: 1369 RVA: 0x0000E4B7 File Offset: 0x0000C6B7
			public IEnumerable<TValue> Values
			{
				get
				{
					return this.Root.Values;
				}
			}

			/// <summary>Gets the number of elements in this immutable sorted dictionary.</summary>
			/// <returns>The number of elements in this dictionary.</returns>
			// Token: 0x17000104 RID: 260
			// (get) Token: 0x0600055A RID: 1370 RVA: 0x0000E4C4 File Offset: 0x0000C6C4
			public int Count
			{
				get
				{
					return this._count;
				}
			}

			// Token: 0x17000105 RID: 261
			// (get) Token: 0x0600055B RID: 1371 RVA: 0x0000E4CC File Offset: 0x0000C6CC
			bool ICollection<KeyValuePair<!0, !1>>.IsReadOnly
			{
				get
				{
					return false;
				}
			}

			// Token: 0x17000106 RID: 262
			// (get) Token: 0x0600055C RID: 1372 RVA: 0x0000E4CF File Offset: 0x0000C6CF
			internal int Version
			{
				get
				{
					return this._version;
				}
			}

			// Token: 0x17000107 RID: 263
			// (get) Token: 0x0600055D RID: 1373 RVA: 0x0000E4D7 File Offset: 0x0000C6D7
			// (set) Token: 0x0600055E RID: 1374 RVA: 0x0000E4DF File Offset: 0x0000C6DF
			private ImmutableSortedDictionary<TKey, TValue>.Node Root
			{
				get
				{
					return this._root;
				}
				set
				{
					this._version++;
					if (this._root != value)
					{
						this._root = value;
						this._immutable = null;
					}
				}
			}

			/// <summary>Gets or sets the value for a specified key in the immutable sorted dictionary.</summary>
			/// <param name="key">The key to retrieve the value for.</param>
			/// <returns>The value associated with the given key.</returns>
			// Token: 0x17000108 RID: 264
			public TValue this[TKey key]
			{
				get
				{
					TValue result;
					if (this.TryGetValue(key, out result))
					{
						return result;
					}
					throw new KeyNotFoundException(SR.Format(SR.Arg_KeyNotFoundWithKey, key.ToString()));
				}
				set
				{
					bool flag;
					bool flag2;
					this.Root = this._root.SetItem(key, value, this._keyComparer, this._valueComparer, out flag, out flag2);
					if (flag2 && !flag)
					{
						this._count++;
					}
				}
			}

			/// <summary>Returns a read-only reference to the value associated with the provided <paramref name="key" />.</summary>
			/// <param name="key" />
			/// <exception cref="T:System.Collections.Generic.KeyNotFoundException">The <paramref name="key" /> is not present.</exception>
			// Token: 0x06000561 RID: 1377 RVA: 0x0000E584 File Offset: 0x0000C784
			public ref readonly TValue ValueRef(TKey key)
			{
				Requires.NotNullAllowStructs<TKey>(key, "key");
				return this._root.ValueRef(key, this._keyComparer);
			}

			/// <summary>Gets a value that indicates whether the <see cref="T:System.Collections.IDictionary" /> object has a fixed size.</summary>
			/// <returns>
			///   <see langword="true" /> if the <see cref="T:System.Collections.IDictionary" /> object has a fixed size; otherwise, <see langword="false" />.</returns>
			// Token: 0x17000109 RID: 265
			// (get) Token: 0x06000562 RID: 1378 RVA: 0x0000E5A3 File Offset: 0x0000C7A3
			bool IDictionary.IsFixedSize
			{
				get
				{
					return false;
				}
			}

			/// <summary>Gets a value that indicates whether the <see cref="T:System.Collections.Generic.ICollection`1" /> is read-only.</summary>
			/// <returns>
			///   <see langword="true" /> if the <see cref="T:System.Collections.Generic.ICollection`1" /> is read-only; otherwise, <see langword="false" />.</returns>
			// Token: 0x1700010A RID: 266
			// (get) Token: 0x06000563 RID: 1379 RVA: 0x0000E5A6 File Offset: 0x0000C7A6
			bool IDictionary.IsReadOnly
			{
				get
				{
					return false;
				}
			}

			/// <summary>Gets an <see cref="T:System.Collections.Generic.ICollection`1" /> containing the keys of the <see cref="T:System.Collections.Generic.IDictionary`2" />.</summary>
			/// <returns>An <see cref="T:System.Collections.Generic.ICollection`1" /> containing the keys of the object that implements <see cref="T:System.Collections.Generic.IDictionary`2" />.</returns>
			// Token: 0x1700010B RID: 267
			// (get) Token: 0x06000564 RID: 1380 RVA: 0x0000E5A9 File Offset: 0x0000C7A9
			ICollection IDictionary.Keys
			{
				get
				{
					return this.Keys.ToArray(this.Count);
				}
			}

			/// <summary>Gets an <see cref="T:System.Collections.Generic.ICollection`1" /> containing the values in the <see cref="T:System.Collections.Generic.IDictionary`2" />.</summary>
			/// <returns>An <see cref="T:System.Collections.Generic.ICollection`1" /> containing the values in the object that implements <see cref="T:System.Collections.Generic.IDictionary`2" />.</returns>
			// Token: 0x1700010C RID: 268
			// (get) Token: 0x06000565 RID: 1381 RVA: 0x0000E5BC File Offset: 0x0000C7BC
			ICollection IDictionary.Values
			{
				get
				{
					return this.Values.ToArray(this.Count);
				}
			}

			/// <summary>Gets an object that can be used to synchronize access to the <see cref="T:System.Collections.ICollection" />.</summary>
			/// <returns>An object that can be used to synchronize access to the <see cref="T:System.Collections.ICollection" />.</returns>
			// Token: 0x1700010D RID: 269
			// (get) Token: 0x06000566 RID: 1382 RVA: 0x0000E5CF File Offset: 0x0000C7CF
			[DebuggerBrowsable(DebuggerBrowsableState.Never)]
			object ICollection.SyncRoot
			{
				get
				{
					if (this._syncRoot == null)
					{
						Interlocked.CompareExchange<object>(ref this._syncRoot, new object(), null);
					}
					return this._syncRoot;
				}
			}

			/// <summary>Gets a value that indicates whether access to the <see cref="T:System.Collections.ICollection" /> is synchronized (thread safe).</summary>
			/// <returns>
			///   <see langword="true" /> if access to the <see cref="T:System.Collections.ICollection" /> is synchronized (thread safe); otherwise, <see langword="false" />.</returns>
			// Token: 0x1700010E RID: 270
			// (get) Token: 0x06000567 RID: 1383 RVA: 0x0000E5F1 File Offset: 0x0000C7F1
			[DebuggerBrowsable(DebuggerBrowsableState.Never)]
			bool ICollection.IsSynchronized
			{
				get
				{
					return false;
				}
			}

			/// <summary>Gets or sets the key comparer.</summary>
			/// <returns>The key comparer.</returns>
			// Token: 0x1700010F RID: 271
			// (get) Token: 0x06000568 RID: 1384 RVA: 0x0000E5F4 File Offset: 0x0000C7F4
			// (set) Token: 0x06000569 RID: 1385 RVA: 0x0000E5FC File Offset: 0x0000C7FC
			public IComparer<TKey> KeyComparer
			{
				get
				{
					return this._keyComparer;
				}
				set
				{
					Requires.NotNull<IComparer<TKey>>(value, "value");
					if (value != this._keyComparer)
					{
						ImmutableSortedDictionary<TKey, TValue>.Node node = ImmutableSortedDictionary<TKey, TValue>.Node.EmptyNode;
						int num = 0;
						foreach (KeyValuePair<TKey, TValue> keyValuePair in this)
						{
							bool flag;
							node = node.Add(keyValuePair.Key, keyValuePair.Value, value, this._valueComparer, out flag);
							if (flag)
							{
								num++;
							}
						}
						this._keyComparer = value;
						this.Root = node;
						this._count = num;
					}
				}
			}

			/// <summary>Gets or sets the value comparer.</summary>
			/// <returns>The value comparer.</returns>
			// Token: 0x17000110 RID: 272
			// (get) Token: 0x0600056A RID: 1386 RVA: 0x0000E69C File Offset: 0x0000C89C
			// (set) Token: 0x0600056B RID: 1387 RVA: 0x0000E6A4 File Offset: 0x0000C8A4
			public IEqualityComparer<TValue> ValueComparer
			{
				get
				{
					return this._valueComparer;
				}
				set
				{
					Requires.NotNull<IEqualityComparer<TValue>>(value, "value");
					if (value != this._valueComparer)
					{
						this._valueComparer = value;
						this._immutable = null;
					}
				}
			}

			/// <summary>Adds an element with the provided key and value to the dictionary object.</summary>
			/// <param name="key">The key of the element to add.</param>
			/// <param name="value">The value of the element to add.</param>
			// Token: 0x0600056C RID: 1388 RVA: 0x0000E6C8 File Offset: 0x0000C8C8
			void IDictionary.Add(object key, object value)
			{
				this.Add((TKey)((object)key), (TValue)((object)value));
			}

			/// <summary>Determines whether the dictionary object contains an element with the specified key.</summary>
			/// <param name="key">The key to locate.</param>
			/// <returns>
			///   <see langword="true" /> if the dictionary contains an element with the key; otherwise, <see langword="false" />.</returns>
			// Token: 0x0600056D RID: 1389 RVA: 0x0000E6DC File Offset: 0x0000C8DC
			bool IDictionary.Contains(object key)
			{
				return this.ContainsKey((TKey)((object)key));
			}

			/// <summary>Returns an <see cref="T:System.Collections.IDictionaryEnumerator" /> object for the dictionary.</summary>
			/// <returns>An <see cref="T:System.Collections.IDictionaryEnumerator" /> object for the dictionary.</returns>
			// Token: 0x0600056E RID: 1390 RVA: 0x0000E6EA File Offset: 0x0000C8EA
			IDictionaryEnumerator IDictionary.GetEnumerator()
			{
				return new DictionaryEnumerator<TKey, TValue>(this.GetEnumerator());
			}

			/// <summary>Removes the element with the specified key from the dictionary.</summary>
			/// <param name="key">The key of the element to remove.</param>
			// Token: 0x0600056F RID: 1391 RVA: 0x0000E6FC File Offset: 0x0000C8FC
			void IDictionary.Remove(object key)
			{
				this.Remove((TKey)((object)key));
			}

			/// <summary>Gets or sets the element with the specified key.</summary>
			/// <param name="key">The key.</param>
			// Token: 0x17000111 RID: 273
			object IDictionary.this[object key]
			{
				get
				{
					return this[(TKey)((object)key)];
				}
				set
				{
					this[(TKey)((object)key)] = (TValue)((object)value);
				}
			}

			/// <summary>Copies the elements of the dictionary to an array, starting at a particular array index.
			/// NuGet package: System.Collections.Immutable (about immutable collections and how to install)</summary>
			/// <param name="array">The one-dimensional array that is the destination of the elements copied from the dictionary. The array must have zero-based indexing.</param>
			/// <param name="index">The zero-based index in <paramref name="array" /> at which copying begins.</param>
			// Token: 0x06000572 RID: 1394 RVA: 0x0000E732 File Offset: 0x0000C932
			void ICollection.CopyTo(Array array, int index)
			{
				this.Root.CopyTo(array, index, this.Count);
			}

			/// <summary>Adds an element that has the specified key and value to the immutable sorted dictionary.</summary>
			/// <param name="key">The key of the element to add.</param>
			/// <param name="value">The value of the element to add.</param>
			// Token: 0x06000573 RID: 1395 RVA: 0x0000E748 File Offset: 0x0000C948
			public void Add(TKey key, TValue value)
			{
				bool flag;
				this.Root = this.Root.Add(key, value, this._keyComparer, this._valueComparer, out flag);
				if (flag)
				{
					this._count++;
				}
			}

			/// <summary>Determines whether the immutable sorted dictionary contains an element with the specified key.</summary>
			/// <param name="key">The key to locate in the dictionary.</param>
			/// <returns>
			///   <see langword="true" /> if the dictionary contains an element with the key; otherwise, <see langword="false" />.</returns>
			// Token: 0x06000574 RID: 1396 RVA: 0x0000E787 File Offset: 0x0000C987
			public bool ContainsKey(TKey key)
			{
				return this.Root.ContainsKey(key, this._keyComparer);
			}

			/// <summary>Removes the element with the specified key from the immutable sorted dictionary.</summary>
			/// <param name="key">The key of the element to remove.</param>
			/// <returns>
			///   <see langword="true" /> if the element is successfully removed; otherwise, <see langword="false" />. This method also returns <see langword="false" /> if <paramref name="key" /> was not found in the original dictionary.</returns>
			// Token: 0x06000575 RID: 1397 RVA: 0x0000E79C File Offset: 0x0000C99C
			public bool Remove(TKey key)
			{
				bool flag;
				this.Root = this.Root.Remove(key, this._keyComparer, out flag);
				if (flag)
				{
					this._count--;
				}
				return flag;
			}

			/// <summary>Gets the value associated with the specified key.</summary>
			/// <param name="key">The key whose value will be retrieved.</param>
			/// <param name="value">When this method returns, contains the value associated with the specified key, if the key is found; otherwise, contains the default value for the type of the <paramref name="value" /> parameter. This parameter is passed uninitialized.</param>
			/// <returns>
			///   <see langword="true" /> if the object that implements the dictionary contains an element with the specified key; otherwise, <see langword="false" />.</returns>
			// Token: 0x06000576 RID: 1398 RVA: 0x0000E7D5 File Offset: 0x0000C9D5
			public bool TryGetValue(TKey key, out TValue value)
			{
				return this.Root.TryGetValue(key, this._keyComparer, out value);
			}

			/// <summary>Determines whether this dictionary contains a specified key.</summary>
			/// <param name="equalKey">The key to search for.</param>
			/// <param name="actualKey">The matching key located in the dictionary if found, or <c>equalkey</c> if no match is found.</param>
			/// <returns>
			///   <see langword="true" /> if a match for <paramref name="equalKey" /> is found; otherwise, <see langword="false" />.</returns>
			// Token: 0x06000577 RID: 1399 RVA: 0x0000E7EA File Offset: 0x0000C9EA
			public bool TryGetKey(TKey equalKey, out TKey actualKey)
			{
				Requires.NotNullAllowStructs<TKey>(equalKey, "equalKey");
				return this.Root.TryGetKey(equalKey, this._keyComparer, out actualKey);
			}

			/// <summary>Adds the specified item to the immutable sorted dictionary.</summary>
			/// <param name="item">The object to add to the dictionary.</param>
			// Token: 0x06000578 RID: 1400 RVA: 0x0000E80A File Offset: 0x0000CA0A
			public void Add(KeyValuePair<TKey, TValue> item)
			{
				this.Add(item.Key, item.Value);
			}

			/// <summary>Removes all items from the immutable sorted dictionary.</summary>
			// Token: 0x06000579 RID: 1401 RVA: 0x0000E820 File Offset: 0x0000CA20
			public void Clear()
			{
				this.Root = ImmutableSortedDictionary<TKey, TValue>.Node.EmptyNode;
				this._count = 0;
			}

			/// <summary>Determines whether the immutable sorted dictionary contains a specific value.</summary>
			/// <param name="item">The object to locate in the dictionary.</param>
			/// <returns>
			///   <see langword="true" /> if <paramref name="item" /> is found in the dictionary; otherwise, <see langword="false" />.</returns>
			// Token: 0x0600057A RID: 1402 RVA: 0x0000E834 File Offset: 0x0000CA34
			public bool Contains(KeyValuePair<TKey, TValue> item)
			{
				return this.Root.Contains(item, this._keyComparer, this._valueComparer);
			}

			// Token: 0x0600057B RID: 1403 RVA: 0x0000E84E File Offset: 0x0000CA4E
			void ICollection<KeyValuePair<!0, !1>>.CopyTo(KeyValuePair<TKey, TValue>[] array, int arrayIndex)
			{
				this.Root.CopyTo(array, arrayIndex, this.Count);
			}

			/// <summary>Removes the first occurrence of a specific object from the immutable sorted dictionary.</summary>
			/// <param name="item">The object to remove from the dictionary.</param>
			/// <returns>
			///   <see langword="true" /> if <paramref name="item" /> was successfully removed from the dictionary; otherwise, <see langword="false" />. This method also returns <see langword="false" /> if <paramref name="item" /> is not found in the dictionary.</returns>
			// Token: 0x0600057C RID: 1404 RVA: 0x0000E863 File Offset: 0x0000CA63
			public bool Remove(KeyValuePair<TKey, TValue> item)
			{
				return this.Contains(item) && this.Remove(item.Key);
			}

			/// <summary>Returns an enumerator that iterates through the immutable sorted dictionary.</summary>
			/// <returns>An enumerator that can be used to iterate through the dictionary.</returns>
			// Token: 0x0600057D RID: 1405 RVA: 0x0000E87D File Offset: 0x0000CA7D
			public ImmutableSortedDictionary<TKey, TValue>.Enumerator GetEnumerator()
			{
				return this.Root.GetEnumerator(this);
			}

			// Token: 0x0600057E RID: 1406 RVA: 0x0000E88B File Offset: 0x0000CA8B
			IEnumerator<KeyValuePair<TKey, TValue>> IEnumerable<KeyValuePair<!0, !1>>.GetEnumerator()
			{
				return this.GetEnumerator();
			}

			/// <summary>Returns an enumerator that iterates through a collection.</summary>
			/// <returns>An enumerator object that can be used to iterate through the collection.</returns>
			// Token: 0x0600057F RID: 1407 RVA: 0x0000E898 File Offset: 0x0000CA98
			IEnumerator IEnumerable.GetEnumerator()
			{
				return this.GetEnumerator();
			}

			/// <summary>Determines whether the immutable sorted dictionary contains an element with the specified value.</summary>
			/// <param name="value">The value to locate in the dictionary. The value can be <see langword="null" /> for reference types.</param>
			/// <returns>
			///   <see langword="true" /> if the immutable sorted dictionary contains an element with the specified value; otherwise, <see langword="false" />.</returns>
			// Token: 0x06000580 RID: 1408 RVA: 0x0000E8A5 File Offset: 0x0000CAA5
			public bool ContainsValue(TValue value)
			{
				return this._root.ContainsValue(value, this._valueComparer);
			}

			/// <summary>Adds a sequence of values to the immutable sorted dictionary.</summary>
			/// <param name="items">The items to add to the dictionary.</param>
			// Token: 0x06000581 RID: 1409 RVA: 0x0000E8BC File Offset: 0x0000CABC
			public void AddRange(IEnumerable<KeyValuePair<TKey, TValue>> items)
			{
				Requires.NotNull<IEnumerable<KeyValuePair<TKey, TValue>>>(items, "items");
				foreach (KeyValuePair<TKey, TValue> item in items)
				{
					this.Add(item);
				}
			}

			/// <summary>Removes any entries with keys that match those found in the specified sequence from the immutable sorted dictionary.</summary>
			/// <param name="keys">The keys for entries to remove from the dictionary.</param>
			// Token: 0x06000582 RID: 1410 RVA: 0x0000E910 File Offset: 0x0000CB10
			public void RemoveRange(IEnumerable<TKey> keys)
			{
				Requires.NotNull<IEnumerable<TKey>>(keys, "keys");
				foreach (TKey key in keys)
				{
					this.Remove(key);
				}
			}

			/// <summary>Gets the value for a given key if a matching key exists in the dictionary; otherwise the default value.</summary>
			/// <param name="key">The key to search for.</param>
			/// <returns>The value for the key, or <c>default(TValue)</c> if no matching key was found.</returns>
			// Token: 0x06000583 RID: 1411 RVA: 0x0000E964 File Offset: 0x0000CB64
			public TValue GetValueOrDefault(TKey key)
			{
				return this.GetValueOrDefault(key, default(TValue));
			}

			/// <summary>Gets the value for a given key if a matching key exists in the dictionary; otherwise the default value.</summary>
			/// <param name="key">The key to search for.</param>
			/// <param name="defaultValue">The default value to return if no matching key is found in the dictionary.</param>
			/// <returns>The value for the key, or <paramref name="defaultValue" /> if no matching key was found.</returns>
			// Token: 0x06000584 RID: 1412 RVA: 0x0000E984 File Offset: 0x0000CB84
			public TValue GetValueOrDefault(TKey key, TValue defaultValue)
			{
				Requires.NotNullAllowStructs<TKey>(key, "key");
				TValue result;
				if (this.TryGetValue(key, out result))
				{
					return result;
				}
				return defaultValue;
			}

			/// <summary>Creates an immutable sorted dictionary based on the contents of this instance.</summary>
			/// <returns>An immutable sorted dictionary.</returns>
			// Token: 0x06000585 RID: 1413 RVA: 0x0000E9AA File Offset: 0x0000CBAA
			public ImmutableSortedDictionary<TKey, TValue> ToImmutable()
			{
				if (this._immutable == null)
				{
					this._immutable = ImmutableSortedDictionary<TKey, TValue>.Wrap(this.Root, this._count, this._keyComparer, this._valueComparer);
				}
				return this._immutable;
			}

			// Token: 0x040000C6 RID: 198
			private ImmutableSortedDictionary<TKey, TValue>.Node _root = ImmutableSortedDictionary<TKey, TValue>.Node.EmptyNode;

			// Token: 0x040000C7 RID: 199
			private IComparer<TKey> _keyComparer = Comparer<TKey>.Default;

			// Token: 0x040000C8 RID: 200
			private IEqualityComparer<TValue> _valueComparer = EqualityComparer<TValue>.Default;

			// Token: 0x040000C9 RID: 201
			private int _count;

			// Token: 0x040000CA RID: 202
			private ImmutableSortedDictionary<TKey, TValue> _immutable;

			// Token: 0x040000CB RID: 203
			private int _version;

			// Token: 0x040000CC RID: 204
			private object _syncRoot;
		}

		/// <summary>Enumerates the contents of a binary tree.
		/// NuGet package: System.Collections.Immutable (about immutable collections and how to install)</summary>
		/// <typeparam name="TKey" />
		/// <typeparam name="TValue" />
		// Token: 0x02000068 RID: 104
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		public struct Enumerator : IEnumerator<KeyValuePair<TKey, TValue>>, IDisposable, IEnumerator, ISecurePooledObjectUser
		{
			// Token: 0x06000586 RID: 1414 RVA: 0x0000E9E0 File Offset: 0x0000CBE0
			internal Enumerator(ImmutableSortedDictionary<TKey, TValue>.Node root, ImmutableSortedDictionary<TKey, TValue>.Builder builder = null)
			{
				Requires.NotNull<ImmutableSortedDictionary<TKey, TValue>.Node>(root, "root");
				this._root = root;
				this._builder = builder;
				this._current = null;
				this._enumeratingBuilderVersion = ((builder != null) ? builder.Version : -1);
				this._poolUserId = SecureObjectPool.NewId();
				this._stack = null;
				if (!this._root.IsEmpty)
				{
					if (!ImmutableSortedDictionary<TKey, TValue>.Enumerator.s_enumeratingStacks.TryTake(this, out this._stack))
					{
						this._stack = ImmutableSortedDictionary<TKey, TValue>.Enumerator.s_enumeratingStacks.PrepNew(this, new Stack<RefAsValueType<ImmutableSortedDictionary<TKey, TValue>.Node>>(root.Height));
					}
					this.PushLeft(this._root);
				}
			}

			/// <summary>Gets the element at the current position of the enumerator.</summary>
			/// <returns>The element at the current position of the enumerator.</returns>
			// Token: 0x17000112 RID: 274
			// (get) Token: 0x06000587 RID: 1415 RVA: 0x0000EA83 File Offset: 0x0000CC83
			public KeyValuePair<TKey, TValue> Current
			{
				get
				{
					this.ThrowIfDisposed();
					if (this._current != null)
					{
						return this._current.Value;
					}
					throw new InvalidOperationException();
				}
			}

			// Token: 0x17000113 RID: 275
			// (get) Token: 0x06000588 RID: 1416 RVA: 0x0000EAA4 File Offset: 0x0000CCA4
			int ISecurePooledObjectUser.PoolUserId
			{
				get
				{
					return this._poolUserId;
				}
			}

			/// <summary>The current element.</summary>
			// Token: 0x17000114 RID: 276
			// (get) Token: 0x06000589 RID: 1417 RVA: 0x0000EAAC File Offset: 0x0000CCAC
			object IEnumerator.Current
			{
				get
				{
					return this.Current;
				}
			}

			/// <summary>Releases the resources used by the current instance of the <see cref="T:System.Collections.Immutable.ImmutableSortedDictionary`2.Enumerator" /> class.</summary>
			// Token: 0x0600058A RID: 1418 RVA: 0x0000EABC File Offset: 0x0000CCBC
			public void Dispose()
			{
				this._root = null;
				this._current = null;
				Stack<RefAsValueType<ImmutableSortedDictionary<TKey, TValue>.Node>> stack;
				if (this._stack != null && this._stack.TryUse<ImmutableSortedDictionary<TKey, TValue>.Enumerator>(ref this, out stack))
				{
					stack.ClearFastWhenEmpty<RefAsValueType<ImmutableSortedDictionary<TKey, TValue>.Node>>();
					ImmutableSortedDictionary<TKey, TValue>.Enumerator.s_enumeratingStacks.TryAdd(this, this._stack);
				}
				this._stack = null;
			}

			/// <summary>Advances the enumerator to the next element of the immutable sorted dictionary.</summary>
			/// <returns>
			///   <see langword="true" /> if the enumerator was successfully advanced to the next element; <see langword="false" /> if the enumerator has passed the end of the sorted dictionary.</returns>
			// Token: 0x0600058B RID: 1419 RVA: 0x0000EB14 File Offset: 0x0000CD14
			public bool MoveNext()
			{
				this.ThrowIfDisposed();
				this.ThrowIfChanged();
				if (this._stack != null)
				{
					Stack<RefAsValueType<ImmutableSortedDictionary<TKey, TValue>.Node>> stack = this._stack.Use<ImmutableSortedDictionary<TKey, TValue>.Enumerator>(ref this);
					if (stack.Count > 0)
					{
						ImmutableSortedDictionary<TKey, TValue>.Node value = stack.Pop().Value;
						this._current = value;
						this.PushLeft(value.Right);
						return true;
					}
				}
				this._current = null;
				return false;
			}

			/// <summary>Sets the enumerator to its initial position, which is before the first element in the immutable sorted dictionary.</summary>
			// Token: 0x0600058C RID: 1420 RVA: 0x0000EB74 File Offset: 0x0000CD74
			public void Reset()
			{
				this.ThrowIfDisposed();
				this._enumeratingBuilderVersion = ((this._builder != null) ? this._builder.Version : -1);
				this._current = null;
				if (this._stack != null)
				{
					Stack<RefAsValueType<ImmutableSortedDictionary<TKey, TValue>.Node>> stack = this._stack.Use<ImmutableSortedDictionary<TKey, TValue>.Enumerator>(ref this);
					stack.ClearFastWhenEmpty<RefAsValueType<ImmutableSortedDictionary<TKey, TValue>.Node>>();
					this.PushLeft(this._root);
				}
			}

			// Token: 0x0600058D RID: 1421 RVA: 0x0000EBD1 File Offset: 0x0000CDD1
			internal void ThrowIfDisposed()
			{
				if (this._root == null || (this._stack != null && !this._stack.IsOwned<ImmutableSortedDictionary<TKey, TValue>.Enumerator>(ref this)))
				{
					Requires.FailObjectDisposed<ImmutableSortedDictionary<TKey, TValue>.Enumerator>(this);
				}
			}

			// Token: 0x0600058E RID: 1422 RVA: 0x0000EBFC File Offset: 0x0000CDFC
			private void ThrowIfChanged()
			{
				if (this._builder != null && this._builder.Version != this._enumeratingBuilderVersion)
				{
					throw new InvalidOperationException(SR.CollectionModifiedDuringEnumeration);
				}
			}

			// Token: 0x0600058F RID: 1423 RVA: 0x0000EC24 File Offset: 0x0000CE24
			private void PushLeft(ImmutableSortedDictionary<TKey, TValue>.Node node)
			{
				Requires.NotNull<ImmutableSortedDictionary<TKey, TValue>.Node>(node, "node");
				Stack<RefAsValueType<ImmutableSortedDictionary<TKey, TValue>.Node>> stack = this._stack.Use<ImmutableSortedDictionary<TKey, TValue>.Enumerator>(ref this);
				while (!node.IsEmpty)
				{
					stack.Push(new RefAsValueType<ImmutableSortedDictionary<TKey, TValue>.Node>(node));
					node = node.Left;
				}
			}

			// Token: 0x040000CD RID: 205
			private static readonly SecureObjectPool<Stack<RefAsValueType<ImmutableSortedDictionary<TKey, TValue>.Node>>, ImmutableSortedDictionary<TKey, TValue>.Enumerator> s_enumeratingStacks = new SecureObjectPool<Stack<RefAsValueType<ImmutableSortedDictionary<TKey, TValue>.Node>>, ImmutableSortedDictionary<TKey, TValue>.Enumerator>();

			// Token: 0x040000CE RID: 206
			private readonly ImmutableSortedDictionary<TKey, TValue>.Builder _builder;

			// Token: 0x040000CF RID: 207
			private readonly int _poolUserId;

			// Token: 0x040000D0 RID: 208
			private ImmutableSortedDictionary<TKey, TValue>.Node _root;

			// Token: 0x040000D1 RID: 209
			private SecurePooledObject<Stack<RefAsValueType<ImmutableSortedDictionary<TKey, TValue>.Node>>> _stack;

			// Token: 0x040000D2 RID: 210
			private ImmutableSortedDictionary<TKey, TValue>.Node _current;

			// Token: 0x040000D3 RID: 211
			private int _enumeratingBuilderVersion;
		}

		// Token: 0x02000069 RID: 105
		[DebuggerDisplay("{_key} = {_value}")]
		internal sealed class Node : IBinaryTree<KeyValuePair<TKey, TValue>>, IBinaryTree, IEnumerable<KeyValuePair<!0, !1>>, IEnumerable
		{
			// Token: 0x06000591 RID: 1425 RVA: 0x0000EC73 File Offset: 0x0000CE73
			private Node()
			{
				this._frozen = true;
			}

			// Token: 0x06000592 RID: 1426 RVA: 0x0000EC84 File Offset: 0x0000CE84
			private Node(TKey key, TValue value, ImmutableSortedDictionary<TKey, TValue>.Node left, ImmutableSortedDictionary<TKey, TValue>.Node right, bool frozen = false)
			{
				Requires.NotNullAllowStructs<TKey>(key, "key");
				Requires.NotNull<ImmutableSortedDictionary<TKey, TValue>.Node>(left, "left");
				Requires.NotNull<ImmutableSortedDictionary<TKey, TValue>.Node>(right, "right");
				this._key = key;
				this._value = value;
				this._left = left;
				this._right = right;
				this._height = checked(1 + Math.Max(left._height, right._height));
				this._frozen = frozen;
			}

			// Token: 0x17000115 RID: 277
			// (get) Token: 0x06000593 RID: 1427 RVA: 0x0000ECF9 File Offset: 0x0000CEF9
			public bool IsEmpty
			{
				get
				{
					return this._left == null;
				}
			}

			// Token: 0x17000116 RID: 278
			// (get) Token: 0x06000594 RID: 1428 RVA: 0x0000ED04 File Offset: 0x0000CF04
			IBinaryTree<KeyValuePair<TKey, TValue>> IBinaryTree<KeyValuePair<!0, !1>>.Left
			{
				get
				{
					return this._left;
				}
			}

			// Token: 0x17000117 RID: 279
			// (get) Token: 0x06000595 RID: 1429 RVA: 0x0000ED0C File Offset: 0x0000CF0C
			IBinaryTree<KeyValuePair<TKey, TValue>> IBinaryTree<KeyValuePair<!0, !1>>.Right
			{
				get
				{
					return this._right;
				}
			}

			// Token: 0x17000118 RID: 280
			// (get) Token: 0x06000596 RID: 1430 RVA: 0x0000ED14 File Offset: 0x0000CF14
			public int Height
			{
				get
				{
					return (int)this._height;
				}
			}

			// Token: 0x17000119 RID: 281
			// (get) Token: 0x06000597 RID: 1431 RVA: 0x0000ED1C File Offset: 0x0000CF1C
			public ImmutableSortedDictionary<TKey, TValue>.Node Left
			{
				get
				{
					return this._left;
				}
			}

			// Token: 0x1700011A RID: 282
			// (get) Token: 0x06000598 RID: 1432 RVA: 0x0000ED24 File Offset: 0x0000CF24
			IBinaryTree IBinaryTree.Left
			{
				get
				{
					return this._left;
				}
			}

			// Token: 0x1700011B RID: 283
			// (get) Token: 0x06000599 RID: 1433 RVA: 0x0000ED2C File Offset: 0x0000CF2C
			public ImmutableSortedDictionary<TKey, TValue>.Node Right
			{
				get
				{
					return this._right;
				}
			}

			// Token: 0x1700011C RID: 284
			// (get) Token: 0x0600059A RID: 1434 RVA: 0x0000ED34 File Offset: 0x0000CF34
			IBinaryTree IBinaryTree.Right
			{
				get
				{
					return this._right;
				}
			}

			// Token: 0x1700011D RID: 285
			// (get) Token: 0x0600059B RID: 1435 RVA: 0x0000ED3C File Offset: 0x0000CF3C
			public KeyValuePair<TKey, TValue> Value
			{
				get
				{
					return new KeyValuePair<TKey, TValue>(this._key, this._value);
				}
			}

			// Token: 0x1700011E RID: 286
			// (get) Token: 0x0600059C RID: 1436 RVA: 0x0000ED4F File Offset: 0x0000CF4F
			int IBinaryTree.Count
			{
				get
				{
					throw new NotSupportedException();
				}
			}

			// Token: 0x1700011F RID: 287
			// (get) Token: 0x0600059D RID: 1437 RVA: 0x0000ED56 File Offset: 0x0000CF56
			internal IEnumerable<TKey> Keys
			{
				get
				{
					return from p in this
					select p.Key;
				}
			}

			// Token: 0x17000120 RID: 288
			// (get) Token: 0x0600059E RID: 1438 RVA: 0x0000ED7D File Offset: 0x0000CF7D
			internal IEnumerable<TValue> Values
			{
				get
				{
					return from p in this
					select p.Value;
				}
			}

			// Token: 0x0600059F RID: 1439 RVA: 0x0000EDA4 File Offset: 0x0000CFA4
			public ImmutableSortedDictionary<TKey, TValue>.Enumerator GetEnumerator()
			{
				return new ImmutableSortedDictionary<TKey, TValue>.Enumerator(this, null);
			}

			// Token: 0x060005A0 RID: 1440 RVA: 0x0000EDAD File Offset: 0x0000CFAD
			IEnumerator<KeyValuePair<TKey, TValue>> IEnumerable<KeyValuePair<!0, !1>>.GetEnumerator()
			{
				return this.GetEnumerator();
			}

			// Token: 0x060005A1 RID: 1441 RVA: 0x0000EDBA File Offset: 0x0000CFBA
			IEnumerator IEnumerable.GetEnumerator()
			{
				return this.GetEnumerator();
			}

			// Token: 0x060005A2 RID: 1442 RVA: 0x0000EDC7 File Offset: 0x0000CFC7
			internal ImmutableSortedDictionary<TKey, TValue>.Enumerator GetEnumerator(ImmutableSortedDictionary<TKey, TValue>.Builder builder)
			{
				return new ImmutableSortedDictionary<TKey, TValue>.Enumerator(this, builder);
			}

			// Token: 0x060005A3 RID: 1443 RVA: 0x0000EDD0 File Offset: 0x0000CFD0
			internal void CopyTo(KeyValuePair<TKey, TValue>[] array, int arrayIndex, int dictionarySize)
			{
				Requires.NotNull<KeyValuePair<TKey, TValue>[]>(array, "array");
				Requires.Range(arrayIndex >= 0, "arrayIndex", null);
				Requires.Range(array.Length >= arrayIndex + dictionarySize, "arrayIndex", null);
				foreach (KeyValuePair<TKey, TValue> keyValuePair in this)
				{
					array[arrayIndex++] = keyValuePair;
				}
			}

			// Token: 0x060005A4 RID: 1444 RVA: 0x0000EE58 File Offset: 0x0000D058
			internal void CopyTo(Array array, int arrayIndex, int dictionarySize)
			{
				Requires.NotNull<Array>(array, "array");
				Requires.Range(arrayIndex >= 0, "arrayIndex", null);
				Requires.Range(array.Length >= arrayIndex + dictionarySize, "arrayIndex", null);
				foreach (KeyValuePair<TKey, TValue> keyValuePair in this)
				{
					array.SetValue(new DictionaryEntry(keyValuePair.Key, keyValuePair.Value), arrayIndex++);
				}
			}

			// Token: 0x060005A5 RID: 1445 RVA: 0x0000EF04 File Offset: 0x0000D104
			internal static ImmutableSortedDictionary<TKey, TValue>.Node NodeTreeFromSortedDictionary(SortedDictionary<TKey, TValue> dictionary)
			{
				Requires.NotNull<SortedDictionary<TKey, TValue>>(dictionary, "dictionary");
				IOrderedCollection<KeyValuePair<TKey, TValue>> orderedCollection = dictionary.AsOrderedCollection<KeyValuePair<TKey, TValue>>();
				return ImmutableSortedDictionary<TKey, TValue>.Node.NodeTreeFromList(orderedCollection, 0, orderedCollection.Count);
			}

			// Token: 0x060005A6 RID: 1446 RVA: 0x0000EF30 File Offset: 0x0000D130
			internal ImmutableSortedDictionary<TKey, TValue>.Node Add(TKey key, TValue value, IComparer<TKey> keyComparer, IEqualityComparer<TValue> valueComparer, out bool mutated)
			{
				Requires.NotNullAllowStructs<TKey>(key, "key");
				Requires.NotNull<IComparer<TKey>>(keyComparer, "keyComparer");
				Requires.NotNull<IEqualityComparer<TValue>>(valueComparer, "valueComparer");
				bool flag;
				return this.SetOrAdd(key, value, keyComparer, valueComparer, false, out flag, out mutated);
			}

			// Token: 0x060005A7 RID: 1447 RVA: 0x0000EF6F File Offset: 0x0000D16F
			internal ImmutableSortedDictionary<TKey, TValue>.Node SetItem(TKey key, TValue value, IComparer<TKey> keyComparer, IEqualityComparer<TValue> valueComparer, out bool replacedExistingValue, out bool mutated)
			{
				Requires.NotNullAllowStructs<TKey>(key, "key");
				Requires.NotNull<IComparer<TKey>>(keyComparer, "keyComparer");
				Requires.NotNull<IEqualityComparer<TValue>>(valueComparer, "valueComparer");
				return this.SetOrAdd(key, value, keyComparer, valueComparer, true, out replacedExistingValue, out mutated);
			}

			// Token: 0x060005A8 RID: 1448 RVA: 0x0000EFA3 File Offset: 0x0000D1A3
			internal ImmutableSortedDictionary<TKey, TValue>.Node Remove(TKey key, IComparer<TKey> keyComparer, out bool mutated)
			{
				Requires.NotNullAllowStructs<TKey>(key, "key");
				Requires.NotNull<IComparer<TKey>>(keyComparer, "keyComparer");
				return this.RemoveRecursive(key, keyComparer, out mutated);
			}

			// Token: 0x060005A9 RID: 1449 RVA: 0x0000EFC4 File Offset: 0x0000D1C4
			internal ref readonly TValue ValueRef(TKey key, IComparer<TKey> keyComparer)
			{
				Requires.NotNullAllowStructs<TKey>(key, "key");
				Requires.NotNull<IComparer<TKey>>(keyComparer, "keyComparer");
				ImmutableSortedDictionary<TKey, TValue>.Node node = this.Search(key, keyComparer);
				if (node.IsEmpty)
				{
					throw new KeyNotFoundException(SR.Format(SR.Arg_KeyNotFoundWithKey, key.ToString()));
				}
				return ref node._value;
			}

			// Token: 0x060005AA RID: 1450 RVA: 0x0000F01C File Offset: 0x0000D21C
			internal bool TryGetValue(TKey key, IComparer<TKey> keyComparer, out TValue value)
			{
				Requires.NotNullAllowStructs<TKey>(key, "key");
				Requires.NotNull<IComparer<TKey>>(keyComparer, "keyComparer");
				ImmutableSortedDictionary<TKey, TValue>.Node node = this.Search(key, keyComparer);
				if (node.IsEmpty)
				{
					value = default(TValue);
					return false;
				}
				value = node._value;
				return true;
			}

			// Token: 0x060005AB RID: 1451 RVA: 0x0000F068 File Offset: 0x0000D268
			internal bool TryGetKey(TKey equalKey, IComparer<TKey> keyComparer, out TKey actualKey)
			{
				Requires.NotNullAllowStructs<TKey>(equalKey, "equalKey");
				Requires.NotNull<IComparer<TKey>>(keyComparer, "keyComparer");
				ImmutableSortedDictionary<TKey, TValue>.Node node = this.Search(equalKey, keyComparer);
				if (node.IsEmpty)
				{
					actualKey = equalKey;
					return false;
				}
				actualKey = node._key;
				return true;
			}

			// Token: 0x060005AC RID: 1452 RVA: 0x0000F0B2 File Offset: 0x0000D2B2
			internal bool ContainsKey(TKey key, IComparer<TKey> keyComparer)
			{
				Requires.NotNullAllowStructs<TKey>(key, "key");
				Requires.NotNull<IComparer<TKey>>(keyComparer, "keyComparer");
				return !this.Search(key, keyComparer).IsEmpty;
			}

			// Token: 0x060005AD RID: 1453 RVA: 0x0000F0DC File Offset: 0x0000D2DC
			internal bool ContainsValue(TValue value, IEqualityComparer<TValue> valueComparer)
			{
				Requires.NotNull<IEqualityComparer<TValue>>(valueComparer, "valueComparer");
				foreach (KeyValuePair<TKey, TValue> keyValuePair in this)
				{
					if (valueComparer.Equals(value, keyValuePair.Value))
					{
						return true;
					}
				}
				return false;
			}

			// Token: 0x060005AE RID: 1454 RVA: 0x0000F148 File Offset: 0x0000D348
			internal bool Contains(KeyValuePair<TKey, TValue> pair, IComparer<TKey> keyComparer, IEqualityComparer<TValue> valueComparer)
			{
				Requires.NotNullAllowStructs<TKey>(pair.Key, "Key");
				Requires.NotNull<IComparer<TKey>>(keyComparer, "keyComparer");
				Requires.NotNull<IEqualityComparer<TValue>>(valueComparer, "valueComparer");
				ImmutableSortedDictionary<TKey, TValue>.Node node = this.Search(pair.Key, keyComparer);
				return !node.IsEmpty && valueComparer.Equals(node._value, pair.Value);
			}

			// Token: 0x060005AF RID: 1455 RVA: 0x0000F1A8 File Offset: 0x0000D3A8
			internal void Freeze()
			{
				if (!this._frozen)
				{
					this._left.Freeze();
					this._right.Freeze();
					this._frozen = true;
				}
			}

			// Token: 0x060005B0 RID: 1456 RVA: 0x0000F1D0 File Offset: 0x0000D3D0
			private static ImmutableSortedDictionary<TKey, TValue>.Node RotateLeft(ImmutableSortedDictionary<TKey, TValue>.Node tree)
			{
				Requires.NotNull<ImmutableSortedDictionary<TKey, TValue>.Node>(tree, "tree");
				if (tree._right.IsEmpty)
				{
					return tree;
				}
				ImmutableSortedDictionary<TKey, TValue>.Node right = tree._right;
				return right.Mutate(tree.Mutate(null, right._left), null);
			}

			// Token: 0x060005B1 RID: 1457 RVA: 0x0000F214 File Offset: 0x0000D414
			private static ImmutableSortedDictionary<TKey, TValue>.Node RotateRight(ImmutableSortedDictionary<TKey, TValue>.Node tree)
			{
				Requires.NotNull<ImmutableSortedDictionary<TKey, TValue>.Node>(tree, "tree");
				if (tree._left.IsEmpty)
				{
					return tree;
				}
				ImmutableSortedDictionary<TKey, TValue>.Node left = tree._left;
				return left.Mutate(null, tree.Mutate(left._right, null));
			}

			// Token: 0x060005B2 RID: 1458 RVA: 0x0000F258 File Offset: 0x0000D458
			private static ImmutableSortedDictionary<TKey, TValue>.Node DoubleLeft(ImmutableSortedDictionary<TKey, TValue>.Node tree)
			{
				Requires.NotNull<ImmutableSortedDictionary<TKey, TValue>.Node>(tree, "tree");
				if (tree._right.IsEmpty)
				{
					return tree;
				}
				ImmutableSortedDictionary<TKey, TValue>.Node tree2 = tree.Mutate(null, ImmutableSortedDictionary<TKey, TValue>.Node.RotateRight(tree._right));
				return ImmutableSortedDictionary<TKey, TValue>.Node.RotateLeft(tree2);
			}

			// Token: 0x060005B3 RID: 1459 RVA: 0x0000F298 File Offset: 0x0000D498
			private static ImmutableSortedDictionary<TKey, TValue>.Node DoubleRight(ImmutableSortedDictionary<TKey, TValue>.Node tree)
			{
				Requires.NotNull<ImmutableSortedDictionary<TKey, TValue>.Node>(tree, "tree");
				if (tree._left.IsEmpty)
				{
					return tree;
				}
				ImmutableSortedDictionary<TKey, TValue>.Node tree2 = tree.Mutate(ImmutableSortedDictionary<TKey, TValue>.Node.RotateLeft(tree._left), null);
				return ImmutableSortedDictionary<TKey, TValue>.Node.RotateRight(tree2);
			}

			// Token: 0x060005B4 RID: 1460 RVA: 0x0000F2D8 File Offset: 0x0000D4D8
			private static int Balance(ImmutableSortedDictionary<TKey, TValue>.Node tree)
			{
				Requires.NotNull<ImmutableSortedDictionary<TKey, TValue>.Node>(tree, "tree");
				return (int)(tree._right._height - tree._left._height);
			}

			// Token: 0x060005B5 RID: 1461 RVA: 0x0000F2FC File Offset: 0x0000D4FC
			private static bool IsRightHeavy(ImmutableSortedDictionary<TKey, TValue>.Node tree)
			{
				Requires.NotNull<ImmutableSortedDictionary<TKey, TValue>.Node>(tree, "tree");
				return ImmutableSortedDictionary<TKey, TValue>.Node.Balance(tree) >= 2;
			}

			// Token: 0x060005B6 RID: 1462 RVA: 0x0000F315 File Offset: 0x0000D515
			private static bool IsLeftHeavy(ImmutableSortedDictionary<TKey, TValue>.Node tree)
			{
				Requires.NotNull<ImmutableSortedDictionary<TKey, TValue>.Node>(tree, "tree");
				return ImmutableSortedDictionary<TKey, TValue>.Node.Balance(tree) <= -2;
			}

			// Token: 0x060005B7 RID: 1463 RVA: 0x0000F330 File Offset: 0x0000D530
			private static ImmutableSortedDictionary<TKey, TValue>.Node MakeBalanced(ImmutableSortedDictionary<TKey, TValue>.Node tree)
			{
				Requires.NotNull<ImmutableSortedDictionary<TKey, TValue>.Node>(tree, "tree");
				if (ImmutableSortedDictionary<TKey, TValue>.Node.IsRightHeavy(tree))
				{
					if (ImmutableSortedDictionary<TKey, TValue>.Node.Balance(tree._right) >= 0)
					{
						return ImmutableSortedDictionary<TKey, TValue>.Node.RotateLeft(tree);
					}
					return ImmutableSortedDictionary<TKey, TValue>.Node.DoubleLeft(tree);
				}
				else
				{
					if (!ImmutableSortedDictionary<TKey, TValue>.Node.IsLeftHeavy(tree))
					{
						return tree;
					}
					if (ImmutableSortedDictionary<TKey, TValue>.Node.Balance(tree._left) <= 0)
					{
						return ImmutableSortedDictionary<TKey, TValue>.Node.RotateRight(tree);
					}
					return ImmutableSortedDictionary<TKey, TValue>.Node.DoubleRight(tree);
				}
			}

			// Token: 0x060005B8 RID: 1464 RVA: 0x0000F394 File Offset: 0x0000D594
			private static ImmutableSortedDictionary<TKey, TValue>.Node NodeTreeFromList(IOrderedCollection<KeyValuePair<TKey, TValue>> items, int start, int length)
			{
				Requires.NotNull<IOrderedCollection<KeyValuePair<TKey, TValue>>>(items, "items");
				Requires.Range(start >= 0, "start", null);
				Requires.Range(length >= 0, "length", null);
				if (length == 0)
				{
					return ImmutableSortedDictionary<TKey, TValue>.Node.EmptyNode;
				}
				int num = (length - 1) / 2;
				int num2 = length - 1 - num;
				ImmutableSortedDictionary<TKey, TValue>.Node left = ImmutableSortedDictionary<TKey, TValue>.Node.NodeTreeFromList(items, start, num2);
				ImmutableSortedDictionary<TKey, TValue>.Node right = ImmutableSortedDictionary<TKey, TValue>.Node.NodeTreeFromList(items, start + num2 + 1, num);
				KeyValuePair<TKey, TValue> keyValuePair = items[start + num2];
				return new ImmutableSortedDictionary<TKey, TValue>.Node(keyValuePair.Key, keyValuePair.Value, left, right, true);
			}

			// Token: 0x060005B9 RID: 1465 RVA: 0x0000F41C File Offset: 0x0000D61C
			private ImmutableSortedDictionary<TKey, TValue>.Node SetOrAdd(TKey key, TValue value, IComparer<TKey> keyComparer, IEqualityComparer<TValue> valueComparer, bool overwriteExistingValue, out bool replacedExistingValue, out bool mutated)
			{
				replacedExistingValue = false;
				if (this.IsEmpty)
				{
					mutated = true;
					return new ImmutableSortedDictionary<TKey, TValue>.Node(key, value, this, this, false);
				}
				ImmutableSortedDictionary<TKey, TValue>.Node node = this;
				int num = keyComparer.Compare(key, this._key);
				if (num > 0)
				{
					ImmutableSortedDictionary<TKey, TValue>.Node right = this._right.SetOrAdd(key, value, keyComparer, valueComparer, overwriteExistingValue, out replacedExistingValue, out mutated);
					if (mutated)
					{
						node = this.Mutate(null, right);
					}
				}
				else if (num < 0)
				{
					ImmutableSortedDictionary<TKey, TValue>.Node left = this._left.SetOrAdd(key, value, keyComparer, valueComparer, overwriteExistingValue, out replacedExistingValue, out mutated);
					if (mutated)
					{
						node = this.Mutate(left, null);
					}
				}
				else
				{
					if (valueComparer.Equals(this._value, value))
					{
						mutated = false;
						return this;
					}
					if (!overwriteExistingValue)
					{
						throw new ArgumentException(SR.Format(SR.DuplicateKey, key));
					}
					mutated = true;
					replacedExistingValue = true;
					node = new ImmutableSortedDictionary<TKey, TValue>.Node(key, value, this._left, this._right, false);
				}
				if (!mutated)
				{
					return node;
				}
				return ImmutableSortedDictionary<TKey, TValue>.Node.MakeBalanced(node);
			}

			// Token: 0x060005BA RID: 1466 RVA: 0x0000F50C File Offset: 0x0000D70C
			private ImmutableSortedDictionary<TKey, TValue>.Node RemoveRecursive(TKey key, IComparer<TKey> keyComparer, out bool mutated)
			{
				if (this.IsEmpty)
				{
					mutated = false;
					return this;
				}
				ImmutableSortedDictionary<TKey, TValue>.Node node = this;
				int num = keyComparer.Compare(key, this._key);
				if (num == 0)
				{
					mutated = true;
					if (this._right.IsEmpty && this._left.IsEmpty)
					{
						node = ImmutableSortedDictionary<TKey, TValue>.Node.EmptyNode;
					}
					else if (this._right.IsEmpty && !this._left.IsEmpty)
					{
						node = this._left;
					}
					else if (!this._right.IsEmpty && this._left.IsEmpty)
					{
						node = this._right;
					}
					else
					{
						ImmutableSortedDictionary<TKey, TValue>.Node node2 = this._right;
						while (!node2._left.IsEmpty)
						{
							node2 = node2._left;
						}
						bool flag;
						ImmutableSortedDictionary<TKey, TValue>.Node right = this._right.Remove(node2._key, keyComparer, out flag);
						node = node2.Mutate(this._left, right);
					}
				}
				else if (num < 0)
				{
					ImmutableSortedDictionary<TKey, TValue>.Node left = this._left.Remove(key, keyComparer, out mutated);
					if (mutated)
					{
						node = this.Mutate(left, null);
					}
				}
				else
				{
					ImmutableSortedDictionary<TKey, TValue>.Node right2 = this._right.Remove(key, keyComparer, out mutated);
					if (mutated)
					{
						node = this.Mutate(null, right2);
					}
				}
				if (!node.IsEmpty)
				{
					return ImmutableSortedDictionary<TKey, TValue>.Node.MakeBalanced(node);
				}
				return node;
			}

			// Token: 0x060005BB RID: 1467 RVA: 0x0000F648 File Offset: 0x0000D848
			private ImmutableSortedDictionary<TKey, TValue>.Node Mutate(ImmutableSortedDictionary<TKey, TValue>.Node left = null, ImmutableSortedDictionary<TKey, TValue>.Node right = null)
			{
				if (this._frozen)
				{
					return new ImmutableSortedDictionary<TKey, TValue>.Node(this._key, this._value, left ?? this._left, right ?? this._right, false);
				}
				if (left != null)
				{
					this._left = left;
				}
				if (right != null)
				{
					this._right = right;
				}
				this._height = checked(1 + Math.Max(this._left._height, this._right._height));
				return this;
			}

			// Token: 0x060005BC RID: 1468 RVA: 0x0000F6C0 File Offset: 0x0000D8C0
			private ImmutableSortedDictionary<TKey, TValue>.Node Search(TKey key, IComparer<TKey> keyComparer)
			{
				if (this.IsEmpty)
				{
					return this;
				}
				int num = keyComparer.Compare(key, this._key);
				if (num == 0)
				{
					return this;
				}
				if (num > 0)
				{
					return this._right.Search(key, keyComparer);
				}
				return this._left.Search(key, keyComparer);
			}

			// Token: 0x040000D4 RID: 212
			internal static readonly ImmutableSortedDictionary<TKey, TValue>.Node EmptyNode = new ImmutableSortedDictionary<TKey, TValue>.Node();

			// Token: 0x040000D5 RID: 213
			private readonly TKey _key;

			// Token: 0x040000D6 RID: 214
			private readonly TValue _value;

			// Token: 0x040000D7 RID: 215
			private bool _frozen;

			// Token: 0x040000D8 RID: 216
			private byte _height;

			// Token: 0x040000D9 RID: 217
			private ImmutableSortedDictionary<TKey, TValue>.Node _left;

			// Token: 0x040000DA RID: 218
			private ImmutableSortedDictionary<TKey, TValue>.Node _right;
		}
	}
}
