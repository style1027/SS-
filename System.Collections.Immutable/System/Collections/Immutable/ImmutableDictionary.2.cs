using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Threading;

namespace System.Collections.Immutable
{
	/// <summary>Represents an immutable, unordered collection of keys and values.
	/// NuGet package: System.Collections.Immutable (about immutable collections and how to install)</summary>
	/// <typeparam name="TKey">The type of the keys in the dictionary.</typeparam>
	/// <typeparam name="TValue">The type of the values in the dictionary.</typeparam>
	// Token: 0x02000021 RID: 33
	[DebuggerDisplay("Count = {Count}")]
	[DebuggerTypeProxy(typeof(ImmutableDictionaryDebuggerProxy<, >))]
	public sealed class ImmutableDictionary<TKey, TValue> : IImmutableDictionary<TKey, TValue>, IReadOnlyDictionary<TKey, TValue>, IReadOnlyCollection<KeyValuePair<TKey, TValue>>, IEnumerable<KeyValuePair<TKey, TValue>>, IEnumerable, IImmutableDictionaryInternal<TKey, TValue>, IHashKeyCollection<TKey>, IDictionary<TKey, TValue>, ICollection<KeyValuePair<TKey, TValue>>, IDictionary, ICollection
	{
		// Token: 0x06000181 RID: 385 RVA: 0x0000557D File Offset: 0x0000377D
		private ImmutableDictionary(SortedInt32KeyNode<ImmutableDictionary<TKey, TValue>.HashBucket> root, ImmutableDictionary<TKey, TValue>.Comparers comparers, int count) : this(Requires.NotNullPassthrough<ImmutableDictionary<TKey, TValue>.Comparers>(comparers, "comparers"))
		{
			Requires.NotNull<SortedInt32KeyNode<ImmutableDictionary<TKey, TValue>.HashBucket>>(root, "root");
			root.Freeze(ImmutableDictionary<TKey, TValue>.s_FreezeBucketAction);
			this._root = root;
			this._count = count;
		}

		// Token: 0x06000182 RID: 386 RVA: 0x000055B4 File Offset: 0x000037B4
		private ImmutableDictionary(ImmutableDictionary<TKey, TValue>.Comparers comparers = null)
		{
			this._comparers = (comparers ?? ImmutableDictionary<TKey, TValue>.Comparers.Get(EqualityComparer<TKey>.Default, EqualityComparer<TValue>.Default));
			this._root = SortedInt32KeyNode<ImmutableDictionary<TKey, TValue>.HashBucket>.EmptyNode;
		}

		/// <summary>Retrieves an empty immutable dictionary that has the same ordering and key/value comparison rules as this dictionary instance.</summary>
		/// <returns>An empty dictionary with equivalent ordering and key/value comparison rules.</returns>
		// Token: 0x06000183 RID: 387 RVA: 0x000055E1 File Offset: 0x000037E1
		public ImmutableDictionary<TKey, TValue> Clear()
		{
			if (!this.IsEmpty)
			{
				return ImmutableDictionary<TKey, TValue>.EmptyWithComparers(this._comparers);
			}
			return this;
		}

		/// <summary>Gets the number of key/value pairs in the immutable dictionary.</summary>
		/// <returns>The number of key/value pairs in the dictionary.</returns>
		// Token: 0x1700003B RID: 59
		// (get) Token: 0x06000184 RID: 388 RVA: 0x000055F8 File Offset: 0x000037F8
		public int Count
		{
			get
			{
				return this._count;
			}
		}

		/// <summary>Gets a value that indicates whether this instance of the immutable dictionary is empty.</summary>
		/// <returns>
		///   <see langword="true" /> if this instance is empty; otherwise, <see langword="false" />.</returns>
		// Token: 0x1700003C RID: 60
		// (get) Token: 0x06000185 RID: 389 RVA: 0x00005600 File Offset: 0x00003800
		public bool IsEmpty
		{
			get
			{
				return this.Count == 0;
			}
		}

		/// <summary>Gets the key comparer for the immutable dictionary.</summary>
		/// <returns>The key comparer.</returns>
		// Token: 0x1700003D RID: 61
		// (get) Token: 0x06000186 RID: 390 RVA: 0x0000560B File Offset: 0x0000380B
		public IEqualityComparer<TKey> KeyComparer
		{
			get
			{
				return this._comparers.KeyComparer;
			}
		}

		/// <summary>Gets the value comparer used to determine whether values are equal.</summary>
		/// <returns>The value comparer used to determine whether values are equal.</returns>
		// Token: 0x1700003E RID: 62
		// (get) Token: 0x06000187 RID: 391 RVA: 0x00005618 File Offset: 0x00003818
		public IEqualityComparer<TValue> ValueComparer
		{
			get
			{
				return this._comparers.ValueComparer;
			}
		}

		/// <summary>Gets the keys in the immutable dictionary.</summary>
		/// <returns>The keys in the immutable dictionary.</returns>
		// Token: 0x1700003F RID: 63
		// (get) Token: 0x06000188 RID: 392 RVA: 0x00005628 File Offset: 0x00003828
		public IEnumerable<TKey> Keys
		{
			get
			{
				foreach (KeyValuePair<int, ImmutableDictionary<TKey, TValue>.HashBucket> keyValuePair in this._root)
				{
					foreach (KeyValuePair<TKey, TValue> keyValuePair2 in keyValuePair.Value)
					{
						yield return keyValuePair2.Key;
					}
					ImmutableDictionary<TKey, TValue>.HashBucket.Enumerator enumerator2 = default(ImmutableDictionary<TKey, TValue>.HashBucket.Enumerator);
				}
				SortedInt32KeyNode<ImmutableDictionary<TKey, TValue>.HashBucket>.Enumerator enumerator = default(SortedInt32KeyNode<ImmutableDictionary<TKey, TValue>.HashBucket>.Enumerator);
				yield break;
				yield break;
			}
		}

		/// <summary>Gets the values in the immutable dictionary.</summary>
		/// <returns>The values in the immutable dictionary.</returns>
		// Token: 0x17000040 RID: 64
		// (get) Token: 0x06000189 RID: 393 RVA: 0x00005648 File Offset: 0x00003848
		public IEnumerable<TValue> Values
		{
			get
			{
				foreach (KeyValuePair<int, ImmutableDictionary<TKey, TValue>.HashBucket> keyValuePair in this._root)
				{
					foreach (KeyValuePair<TKey, TValue> keyValuePair2 in keyValuePair.Value)
					{
						yield return keyValuePair2.Value;
					}
					ImmutableDictionary<TKey, TValue>.HashBucket.Enumerator enumerator2 = default(ImmutableDictionary<TKey, TValue>.HashBucket.Enumerator);
				}
				SortedInt32KeyNode<ImmutableDictionary<TKey, TValue>.HashBucket>.Enumerator enumerator = default(SortedInt32KeyNode<ImmutableDictionary<TKey, TValue>.HashBucket>.Enumerator);
				yield break;
				yield break;
			}
		}

		// Token: 0x0600018A RID: 394 RVA: 0x00005665 File Offset: 0x00003865
		[ExcludeFromCodeCoverage]
		IImmutableDictionary<TKey, TValue> IImmutableDictionary<!0, !1>.Clear()
		{
			return this.Clear();
		}

		// Token: 0x17000041 RID: 65
		// (get) Token: 0x0600018B RID: 395 RVA: 0x0000566D File Offset: 0x0000386D
		ICollection<TKey> IDictionary<!0, !1>.Keys
		{
			get
			{
				return new KeysCollectionAccessor<TKey, TValue>(this);
			}
		}

		// Token: 0x17000042 RID: 66
		// (get) Token: 0x0600018C RID: 396 RVA: 0x00005675 File Offset: 0x00003875
		ICollection<TValue> IDictionary<!0, !1>.Values
		{
			get
			{
				return new ValuesCollectionAccessor<TKey, TValue>(this);
			}
		}

		// Token: 0x17000043 RID: 67
		// (get) Token: 0x0600018D RID: 397 RVA: 0x0000567D File Offset: 0x0000387D
		private ImmutableDictionary<TKey, TValue>.MutationInput Origin
		{
			get
			{
				return new ImmutableDictionary<TKey, TValue>.MutationInput(this);
			}
		}

		/// <summary>Gets the <paramref name="TValue" /> associated with the specified key.</summary>
		/// <param name="key">The type of the key.</param>
		/// <returns>The value associated with the specified key. If no results are found, the operation throws an exception.</returns>
		// Token: 0x17000044 RID: 68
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
				throw new KeyNotFoundException();
			}
		}

		// Token: 0x17000045 RID: 69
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

		// Token: 0x17000046 RID: 70
		// (get) Token: 0x06000191 RID: 401 RVA: 0x000056C2 File Offset: 0x000038C2
		bool ICollection<KeyValuePair<!0, !1>>.IsReadOnly
		{
			get
			{
				return true;
			}
		}

		/// <summary>Creates an immutable dictionary with the same contents as this dictionary that can be efficiently mutated across multiple operations by using standard mutable interfaces.</summary>
		/// <returns>A collection with the same contents as this dictionary that can be efficiently mutated across multiple operations by using standard mutable interfaces.</returns>
		// Token: 0x06000192 RID: 402 RVA: 0x000056C5 File Offset: 0x000038C5
		public ImmutableDictionary<TKey, TValue>.Builder ToBuilder()
		{
			return new ImmutableDictionary<TKey, TValue>.Builder(this);
		}

		/// <summary>Adds an element with the specified key and value to the immutable dictionary.</summary>
		/// <param name="key">The key of the element to add.</param>
		/// <param name="value">The value of the element to add.</param>
		/// <returns>A new immutable dictionary that contains the additional key/value pair.</returns>
		/// <exception cref="T:System.ArgumentException">The given key already exists in the dictionary but has a different value.</exception>
		// Token: 0x06000193 RID: 403 RVA: 0x000056D0 File Offset: 0x000038D0
		public ImmutableDictionary<TKey, TValue> Add(TKey key, TValue value)
		{
			Requires.NotNullAllowStructs<TKey>(key, "key");
			return ImmutableDictionary<TKey, TValue>.Add(key, value, ImmutableDictionary<TKey, TValue>.KeyCollisionBehavior.ThrowIfValueDifferent, this.Origin).Finalize(this);
		}

		/// <summary>Adds the specified key/value pairs to the immutable dictionary.</summary>
		/// <param name="pairs">The key/value pairs to add.</param>
		/// <returns>A new immutable dictionary that contains the additional key/value pairs.</returns>
		/// <exception cref="T:System.ArgumentException">One of the given keys already exists in the dictionary but has a different value.</exception>
		// Token: 0x06000194 RID: 404 RVA: 0x000056FF File Offset: 0x000038FF
		public ImmutableDictionary<TKey, TValue> AddRange(IEnumerable<KeyValuePair<TKey, TValue>> pairs)
		{
			Requires.NotNull<IEnumerable<KeyValuePair<TKey, TValue>>>(pairs, "pairs");
			return this.AddRange(pairs, false);
		}

		/// <summary>Sets the specified key and value in the immutable dictionary, possibly overwriting an existing value for the key.</summary>
		/// <param name="key">The key of the entry to add.</param>
		/// <param name="value">The key value to set.</param>
		/// <returns>A new immutable dictionary that contains the specified key/value pair.</returns>
		// Token: 0x06000195 RID: 405 RVA: 0x00005714 File Offset: 0x00003914
		public ImmutableDictionary<TKey, TValue> SetItem(TKey key, TValue value)
		{
			Requires.NotNullAllowStructs<TKey>(key, "key");
			return ImmutableDictionary<TKey, TValue>.Add(key, value, ImmutableDictionary<TKey, TValue>.KeyCollisionBehavior.SetValue, this.Origin).Finalize(this);
		}

		/// <summary>Sets the specified key/value pairs in the immutable dictionary, possibly overwriting existing values for the keys.</summary>
		/// <param name="items">The key/value pairs to set in the dictionary. If any of the keys already exist in the dictionary, this method will overwrite their previous values.</param>
		/// <returns>A new immutable dictionary that contains the specified key/value pairs.</returns>
		// Token: 0x06000196 RID: 406 RVA: 0x00005744 File Offset: 0x00003944
		public ImmutableDictionary<TKey, TValue> SetItems(IEnumerable<KeyValuePair<TKey, TValue>> items)
		{
			Requires.NotNull<IEnumerable<KeyValuePair<TKey, TValue>>>(items, "items");
			return ImmutableDictionary<TKey, TValue>.AddRange(items, this.Origin, ImmutableDictionary<TKey, TValue>.KeyCollisionBehavior.SetValue).Finalize(this);
		}

		/// <summary>Removes the element with the specified key from the immutable dictionary.</summary>
		/// <param name="key">The key of the element to remove.</param>
		/// <returns>A new immutable dictionary with the specified element removed; or this instance if the specified key cannot be found in the dictionary.</returns>
		// Token: 0x06000197 RID: 407 RVA: 0x00005774 File Offset: 0x00003974
		public ImmutableDictionary<TKey, TValue> Remove(TKey key)
		{
			Requires.NotNullAllowStructs<TKey>(key, "key");
			return ImmutableDictionary<TKey, TValue>.Remove(key, this.Origin).Finalize(this);
		}

		/// <summary>Removes the elements with the specified keys from the immutable dictionary.</summary>
		/// <param name="keys">The keys of the elements to remove.</param>
		/// <returns>A new immutable dictionary with the specified keys removed; or this instance if the specified keys cannot be found in the dictionary.</returns>
		// Token: 0x06000198 RID: 408 RVA: 0x000057A4 File Offset: 0x000039A4
		public ImmutableDictionary<TKey, TValue> RemoveRange(IEnumerable<TKey> keys)
		{
			Requires.NotNull<IEnumerable<TKey>>(keys, "keys");
			int num = this._count;
			SortedInt32KeyNode<ImmutableDictionary<TKey, TValue>.HashBucket> sortedInt32KeyNode = this._root;
			foreach (TKey tkey in keys)
			{
				int hashCode = this.KeyComparer.GetHashCode(tkey);
				ImmutableDictionary<TKey, TValue>.HashBucket hashBucket;
				if (sortedInt32KeyNode.TryGetValue(hashCode, out hashBucket))
				{
					ImmutableDictionary<TKey, TValue>.OperationResult operationResult;
					ImmutableDictionary<TKey, TValue>.HashBucket newBucket = hashBucket.Remove(tkey, this._comparers.KeyOnlyComparer, out operationResult);
					sortedInt32KeyNode = ImmutableDictionary<TKey, TValue>.UpdateRoot(sortedInt32KeyNode, hashCode, newBucket, this._comparers.HashBucketEqualityComparer);
					if (operationResult == ImmutableDictionary<TKey, TValue>.OperationResult.SizeChanged)
					{
						num--;
					}
				}
			}
			return this.Wrap(sortedInt32KeyNode, num);
		}

		/// <summary>Determines whether the immutable dictionary contains an element with the specified key.</summary>
		/// <param name="key">The key to locate.</param>
		/// <returns>
		///   <see langword="true" /> if the immutable dictionary contains an element with the specified key; otherwise, <see langword="false" />.</returns>
		// Token: 0x06000199 RID: 409 RVA: 0x00005858 File Offset: 0x00003A58
		public bool ContainsKey(TKey key)
		{
			Requires.NotNullAllowStructs<TKey>(key, "key");
			return ImmutableDictionary<TKey, TValue>.ContainsKey(key, this.Origin);
		}

		/// <summary>Determines whether this immutable dictionary contains the specified key/value pair.</summary>
		/// <param name="pair">The key/value pair to locate.</param>
		/// <returns>
		///   <see langword="true" /> if the specified key/value pair is found in the dictionary; otherwise, <see langword="false" />.</returns>
		// Token: 0x0600019A RID: 410 RVA: 0x00005871 File Offset: 0x00003A71
		public bool Contains(KeyValuePair<TKey, TValue> pair)
		{
			return ImmutableDictionary<TKey, TValue>.Contains(pair, this.Origin);
		}

		/// <summary>Gets the value associated with the specified key.</summary>
		/// <param name="key">The key whose value will be retrieved.</param>
		/// <param name="value">When this method returns, contains the value associated with the specified key, if the key is found; otherwise, contains the default value for the type of the <paramref name="value" /> parameter. This parameter is passed uninitialized.</param>
		/// <returns>
		///   <see langword="true" /> if the object that implements the dictionary contains an element with the specified key; otherwise, <see langword="false" />.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="key" /> is null.</exception>
		// Token: 0x0600019B RID: 411 RVA: 0x0000587F File Offset: 0x00003A7F
		public bool TryGetValue(TKey key, out TValue value)
		{
			Requires.NotNullAllowStructs<TKey>(key, "key");
			return ImmutableDictionary<TKey, TValue>.TryGetValue(key, this.Origin, out value);
		}

		/// <summary>Determines whether this dictionary contains a specified key.</summary>
		/// <param name="equalKey">The key to search for.</param>
		/// <param name="actualKey">The matching key located in the dictionary if found, or <c>equalkey</c> if no match is found.</param>
		/// <returns>
		///   <see langword="true" /> if a match for <paramref name="equalKey" /> is found; otherwise, <see langword="false" />.</returns>
		// Token: 0x0600019C RID: 412 RVA: 0x00005899 File Offset: 0x00003A99
		public bool TryGetKey(TKey equalKey, out TKey actualKey)
		{
			Requires.NotNullAllowStructs<TKey>(equalKey, "equalKey");
			return ImmutableDictionary<TKey, TValue>.TryGetKey(equalKey, this.Origin, out actualKey);
		}

		/// <summary>Gets an instance of the immutable dictionary that uses the specified key and value comparers.</summary>
		/// <param name="keyComparer">The key comparer to use.</param>
		/// <param name="valueComparer">The value comparer to use.</param>
		/// <returns>An instance of the immutable dictionary that uses the given comparers.</returns>
		// Token: 0x0600019D RID: 413 RVA: 0x000058B4 File Offset: 0x00003AB4
		public ImmutableDictionary<TKey, TValue> WithComparers(IEqualityComparer<TKey> keyComparer, IEqualityComparer<TValue> valueComparer)
		{
			if (keyComparer == null)
			{
				keyComparer = EqualityComparer<TKey>.Default;
			}
			if (valueComparer == null)
			{
				valueComparer = EqualityComparer<TValue>.Default;
			}
			if (this.KeyComparer != keyComparer)
			{
				ImmutableDictionary<TKey, TValue>.Comparers comparers = ImmutableDictionary<TKey, TValue>.Comparers.Get(keyComparer, valueComparer);
				ImmutableDictionary<TKey, TValue> immutableDictionary = new ImmutableDictionary<TKey, TValue>(comparers);
				return immutableDictionary.AddRange(this, true);
			}
			if (this.ValueComparer == valueComparer)
			{
				return this;
			}
			ImmutableDictionary<TKey, TValue>.Comparers comparers2 = this._comparers.WithValueComparer(valueComparer);
			return new ImmutableDictionary<TKey, TValue>(this._root, comparers2, this._count);
		}

		/// <summary>Gets an instance of the immutable dictionary that uses the specified key comparer.</summary>
		/// <param name="keyComparer">The key comparer to use.</param>
		/// <returns>An instance of the immutable dictionary that uses the given comparer.</returns>
		// Token: 0x0600019E RID: 414 RVA: 0x00005922 File Offset: 0x00003B22
		public ImmutableDictionary<TKey, TValue> WithComparers(IEqualityComparer<TKey> keyComparer)
		{
			return this.WithComparers(keyComparer, this._comparers.ValueComparer);
		}

		/// <summary>Determines whether the immutable dictionary contains an element with the specified value.</summary>
		/// <param name="value">The value to locate. The value can be <see langword="null" /> for reference types.</param>
		/// <returns>
		///   <see langword="true" /> if the dictionary contains an element with the specified value; otherwise, <see langword="false" />.</returns>
		// Token: 0x0600019F RID: 415 RVA: 0x00005938 File Offset: 0x00003B38
		public bool ContainsValue(TValue value)
		{
			foreach (KeyValuePair<TKey, TValue> keyValuePair in this)
			{
				if (this.ValueComparer.Equals(value, keyValuePair.Value))
				{
					return true;
				}
			}
			return false;
		}

		/// <summary>Returns an enumerator that iterates through the immutable dictionary.</summary>
		/// <returns>An enumerator that can be used to iterate through the dictionary.</returns>
		// Token: 0x060001A0 RID: 416 RVA: 0x0000599C File Offset: 0x00003B9C
		public ImmutableDictionary<TKey, TValue>.Enumerator GetEnumerator()
		{
			return new ImmutableDictionary<TKey, TValue>.Enumerator(this._root, null);
		}

		// Token: 0x060001A1 RID: 417 RVA: 0x000059AA File Offset: 0x00003BAA
		[ExcludeFromCodeCoverage]
		IImmutableDictionary<TKey, TValue> IImmutableDictionary<!0, !1>.Add(TKey key, TValue value)
		{
			return this.Add(key, value);
		}

		// Token: 0x060001A2 RID: 418 RVA: 0x000059B4 File Offset: 0x00003BB4
		[ExcludeFromCodeCoverage]
		IImmutableDictionary<TKey, TValue> IImmutableDictionary<!0, !1>.SetItem(TKey key, TValue value)
		{
			return this.SetItem(key, value);
		}

		// Token: 0x060001A3 RID: 419 RVA: 0x000059BE File Offset: 0x00003BBE
		IImmutableDictionary<TKey, TValue> IImmutableDictionary<!0, !1>.SetItems(IEnumerable<KeyValuePair<TKey, TValue>> items)
		{
			return this.SetItems(items);
		}

		// Token: 0x060001A4 RID: 420 RVA: 0x000059C7 File Offset: 0x00003BC7
		[ExcludeFromCodeCoverage]
		IImmutableDictionary<TKey, TValue> IImmutableDictionary<!0, !1>.AddRange(IEnumerable<KeyValuePair<TKey, TValue>> pairs)
		{
			return this.AddRange(pairs);
		}

		// Token: 0x060001A5 RID: 421 RVA: 0x000059D0 File Offset: 0x00003BD0
		[ExcludeFromCodeCoverage]
		IImmutableDictionary<TKey, TValue> IImmutableDictionary<!0, !1>.RemoveRange(IEnumerable<TKey> keys)
		{
			return this.RemoveRange(keys);
		}

		// Token: 0x060001A6 RID: 422 RVA: 0x000059D9 File Offset: 0x00003BD9
		[ExcludeFromCodeCoverage]
		IImmutableDictionary<TKey, TValue> IImmutableDictionary<!0, !1>.Remove(TKey key)
		{
			return this.Remove(key);
		}

		// Token: 0x060001A7 RID: 423 RVA: 0x000059E2 File Offset: 0x00003BE2
		void IDictionary<!0, !1>.Add(TKey key, TValue value)
		{
			throw new NotSupportedException();
		}

		// Token: 0x060001A8 RID: 424 RVA: 0x000059E9 File Offset: 0x00003BE9
		bool IDictionary<!0, !1>.Remove(TKey key)
		{
			throw new NotSupportedException();
		}

		// Token: 0x060001A9 RID: 425 RVA: 0x000059F0 File Offset: 0x00003BF0
		void ICollection<KeyValuePair<!0, !1>>.Add(KeyValuePair<TKey, TValue> item)
		{
			throw new NotSupportedException();
		}

		// Token: 0x060001AA RID: 426 RVA: 0x000059F7 File Offset: 0x00003BF7
		void ICollection<KeyValuePair<!0, !1>>.Clear()
		{
			throw new NotSupportedException();
		}

		// Token: 0x060001AB RID: 427 RVA: 0x000059FE File Offset: 0x00003BFE
		bool ICollection<KeyValuePair<!0, !1>>.Remove(KeyValuePair<TKey, TValue> item)
		{
			throw new NotSupportedException();
		}

		// Token: 0x060001AC RID: 428 RVA: 0x00005A08 File Offset: 0x00003C08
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
		// Token: 0x17000047 RID: 71
		// (get) Token: 0x060001AD RID: 429 RVA: 0x00005A94 File Offset: 0x00003C94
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
		// Token: 0x17000048 RID: 72
		// (get) Token: 0x060001AE RID: 430 RVA: 0x00005A97 File Offset: 0x00003C97
		bool IDictionary.IsReadOnly
		{
			get
			{
				return true;
			}
		}

		/// <summary>Gets an <see cref="T:System.Collections.Generic.ICollection`1" /> containing the keys of the <see cref="T:System.Collections.Generic.IDictionary`2" />.</summary>
		/// <returns>An <see cref="T:System.Collections.Generic.ICollection`1" /> containing the keys of the object that implements <see cref="T:System.Collections.Generic.IDictionary`2" />.</returns>
		// Token: 0x17000049 RID: 73
		// (get) Token: 0x060001AF RID: 431 RVA: 0x00005A9A File Offset: 0x00003C9A
		ICollection IDictionary.Keys
		{
			get
			{
				return new KeysCollectionAccessor<TKey, TValue>(this);
			}
		}

		/// <summary>Gets an <see cref="T:System.Collections.Generic.ICollection`1" /> containing the values in the <see cref="T:System.Collections.Generic.IDictionary`2" />.</summary>
		/// <returns>An <see cref="T:System.Collections.Generic.ICollection`1" /> containing the values in the object that implements <see cref="T:System.Collections.Generic.IDictionary`2" />.</returns>
		// Token: 0x1700004A RID: 74
		// (get) Token: 0x060001B0 RID: 432 RVA: 0x00005AA2 File Offset: 0x00003CA2
		ICollection IDictionary.Values
		{
			get
			{
				return new ValuesCollectionAccessor<TKey, TValue>(this);
			}
		}

		// Token: 0x1700004B RID: 75
		// (get) Token: 0x060001B1 RID: 433 RVA: 0x00005AAA File Offset: 0x00003CAA
		internal SortedInt32KeyNode<ImmutableDictionary<TKey, TValue>.HashBucket> Root
		{
			get
			{
				return this._root;
			}
		}

		/// <summary>Adds an element with the provided key and value to the immutable dictionary object.</summary>
		/// <param name="key">The object to use as the key of the element to add.</param>
		/// <param name="value">The object to use as the value of the element to add.</param>
		// Token: 0x060001B2 RID: 434 RVA: 0x00005AB2 File Offset: 0x00003CB2
		void IDictionary.Add(object key, object value)
		{
			throw new NotSupportedException();
		}

		/// <summary>Determines whether the immutable dictionary object contains an element with the specified key.</summary>
		/// <param name="key">The key to locate in the dictionary object.</param>
		/// <returns>
		///   <see langword="true" /> if the dictionary contains an element with the key; otherwise, <see langword="false" />.</returns>
		// Token: 0x060001B3 RID: 435 RVA: 0x00005AB9 File Offset: 0x00003CB9
		bool IDictionary.Contains(object key)
		{
			return this.ContainsKey((TKey)((object)key));
		}

		/// <summary>Returns an <see cref="T:System.Collections.IDictionaryEnumerator" /> object for the immutable dictionary object.</summary>
		/// <returns>An enumerator object for the dictionary object.</returns>
		// Token: 0x060001B4 RID: 436 RVA: 0x00005AC7 File Offset: 0x00003CC7
		IDictionaryEnumerator IDictionary.GetEnumerator()
		{
			return new DictionaryEnumerator<TKey, TValue>(this.GetEnumerator());
		}

		/// <summary>Removes the element with the specified key from the immutable dictionary object.</summary>
		/// <param name="key">The key of the element to remove.</param>
		// Token: 0x060001B5 RID: 437 RVA: 0x00005AD9 File Offset: 0x00003CD9
		void IDictionary.Remove(object key)
		{
			throw new NotSupportedException();
		}

		/// <summary>Gets or sets the element with the specified key.</summary>
		/// <param name="key">The key.</param>
		// Token: 0x1700004C RID: 76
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
		// Token: 0x060001B8 RID: 440 RVA: 0x00005AFA File Offset: 0x00003CFA
		void IDictionary.Clear()
		{
			throw new NotSupportedException();
		}

		/// <summary>Copies the elements of the dictionary to an array, starting at a particular array index.</summary>
		/// <param name="array">The one-dimensional array that is the destination of the elements copied from the dictionary. The array must have zero-based indexing.</param>
		/// <param name="arrayIndex">The zero-based index in <paramref name="array" /> at which copying begins.</param>
		// Token: 0x060001B9 RID: 441 RVA: 0x00005B04 File Offset: 0x00003D04
		void ICollection.CopyTo(Array array, int arrayIndex)
		{
			Requires.NotNull<Array>(array, "array");
			Requires.Range(arrayIndex >= 0, "arrayIndex", null);
			Requires.Range(array.Length >= arrayIndex + this.Count, "arrayIndex", null);
			foreach (KeyValuePair<TKey, TValue> keyValuePair in this)
			{
				array.SetValue(new DictionaryEntry(keyValuePair.Key, keyValuePair.Value), arrayIndex++);
			}
		}

		/// <summary>Gets an object that can be used to synchronize access to the <see cref="T:System.Collections.ICollection" />.</summary>
		/// <returns>An object that can be used to synchronize access to the <see cref="T:System.Collections.ICollection" />.</returns>
		// Token: 0x1700004D RID: 77
		// (get) Token: 0x060001BA RID: 442 RVA: 0x00005BB4 File Offset: 0x00003DB4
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
		///   <see langword="true" /> if access to the <see cref="T:System.Collections.ICollection" /> is synchronized (thread safe); otherwise, <see langword="false" />.</returns>
		// Token: 0x1700004E RID: 78
		// (get) Token: 0x060001BB RID: 443 RVA: 0x00005BB7 File Offset: 0x00003DB7
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		bool ICollection.IsSynchronized
		{
			get
			{
				return true;
			}
		}

		// Token: 0x060001BC RID: 444 RVA: 0x00005BBC File Offset: 0x00003DBC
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
		// Token: 0x060001BD RID: 445 RVA: 0x00005BE9 File Offset: 0x00003DE9
		[ExcludeFromCodeCoverage]
		IEnumerator IEnumerable.GetEnumerator()
		{
			return this.GetEnumerator();
		}

		// Token: 0x060001BE RID: 446 RVA: 0x00005BF6 File Offset: 0x00003DF6
		private static ImmutableDictionary<TKey, TValue> EmptyWithComparers(ImmutableDictionary<TKey, TValue>.Comparers comparers)
		{
			Requires.NotNull<ImmutableDictionary<TKey, TValue>.Comparers>(comparers, "comparers");
			if (ImmutableDictionary<TKey, TValue>.Empty._comparers != comparers)
			{
				return new ImmutableDictionary<TKey, TValue>(comparers);
			}
			return ImmutableDictionary<TKey, TValue>.Empty;
		}

		// Token: 0x060001BF RID: 447 RVA: 0x00005C1C File Offset: 0x00003E1C
		private static bool TryCastToImmutableMap(IEnumerable<KeyValuePair<TKey, TValue>> sequence, out ImmutableDictionary<TKey, TValue> other)
		{
			other = (sequence as ImmutableDictionary<TKey, TValue>);
			if (other != null)
			{
				return true;
			}
			ImmutableDictionary<TKey, TValue>.Builder builder = sequence as ImmutableDictionary<TKey, TValue>.Builder;
			if (builder != null)
			{
				other = builder.ToImmutable();
				return true;
			}
			return false;
		}

		// Token: 0x060001C0 RID: 448 RVA: 0x00005C4C File Offset: 0x00003E4C
		private static bool ContainsKey(TKey key, ImmutableDictionary<TKey, TValue>.MutationInput origin)
		{
			int hashCode = origin.KeyComparer.GetHashCode(key);
			ImmutableDictionary<TKey, TValue>.HashBucket hashBucket;
			TValue tvalue;
			return origin.Root.TryGetValue(hashCode, out hashBucket) && hashBucket.TryGetValue(key, origin.Comparers, out tvalue);
		}

		// Token: 0x060001C1 RID: 449 RVA: 0x00005C8C File Offset: 0x00003E8C
		private static bool Contains(KeyValuePair<TKey, TValue> keyValuePair, ImmutableDictionary<TKey, TValue>.MutationInput origin)
		{
			int hashCode = origin.KeyComparer.GetHashCode(keyValuePair.Key);
			ImmutableDictionary<TKey, TValue>.HashBucket hashBucket;
			TValue x;
			return origin.Root.TryGetValue(hashCode, out hashBucket) && hashBucket.TryGetValue(keyValuePair.Key, origin.Comparers, out x) && origin.ValueComparer.Equals(x, keyValuePair.Value);
		}

		// Token: 0x060001C2 RID: 450 RVA: 0x00005CF0 File Offset: 0x00003EF0
		private static bool TryGetValue(TKey key, ImmutableDictionary<TKey, TValue>.MutationInput origin, out TValue value)
		{
			int hashCode = origin.KeyComparer.GetHashCode(key);
			ImmutableDictionary<TKey, TValue>.HashBucket hashBucket;
			if (origin.Root.TryGetValue(hashCode, out hashBucket))
			{
				return hashBucket.TryGetValue(key, origin.Comparers, out value);
			}
			value = default(TValue);
			return false;
		}

		// Token: 0x060001C3 RID: 451 RVA: 0x00005D38 File Offset: 0x00003F38
		private static bool TryGetKey(TKey equalKey, ImmutableDictionary<TKey, TValue>.MutationInput origin, out TKey actualKey)
		{
			int hashCode = origin.KeyComparer.GetHashCode(equalKey);
			ImmutableDictionary<TKey, TValue>.HashBucket hashBucket;
			if (origin.Root.TryGetValue(hashCode, out hashBucket))
			{
				return hashBucket.TryGetKey(equalKey, origin.Comparers, out actualKey);
			}
			actualKey = equalKey;
			return false;
		}

		// Token: 0x060001C4 RID: 452 RVA: 0x00005D80 File Offset: 0x00003F80
		private static ImmutableDictionary<TKey, TValue>.MutationResult Add(TKey key, TValue value, ImmutableDictionary<TKey, TValue>.KeyCollisionBehavior behavior, ImmutableDictionary<TKey, TValue>.MutationInput origin)
		{
			Requires.NotNullAllowStructs<TKey>(key, "key");
			int hashCode = origin.KeyComparer.GetHashCode(key);
			ImmutableDictionary<TKey, TValue>.OperationResult operationResult;
			ImmutableDictionary<TKey, TValue>.HashBucket newBucket = origin.Root.GetValueOrDefault(hashCode).Add(key, value, origin.KeyOnlyComparer, origin.ValueComparer, behavior, out operationResult);
			if (operationResult == ImmutableDictionary<TKey, TValue>.OperationResult.NoChangeRequired)
			{
				return new ImmutableDictionary<TKey, TValue>.MutationResult(origin);
			}
			SortedInt32KeyNode<ImmutableDictionary<TKey, TValue>.HashBucket> root = ImmutableDictionary<TKey, TValue>.UpdateRoot(origin.Root, hashCode, newBucket, origin.HashBucketComparer);
			return new ImmutableDictionary<TKey, TValue>.MutationResult(root, (operationResult == ImmutableDictionary<TKey, TValue>.OperationResult.SizeChanged) ? 1 : 0);
		}

		// Token: 0x060001C5 RID: 453 RVA: 0x00005E00 File Offset: 0x00004000
		private static ImmutableDictionary<TKey, TValue>.MutationResult AddRange(IEnumerable<KeyValuePair<TKey, TValue>> items, ImmutableDictionary<TKey, TValue>.MutationInput origin, ImmutableDictionary<TKey, TValue>.KeyCollisionBehavior collisionBehavior = ImmutableDictionary<TKey, TValue>.KeyCollisionBehavior.ThrowIfValueDifferent)
		{
			Requires.NotNull<IEnumerable<KeyValuePair<TKey, TValue>>>(items, "items");
			int num = 0;
			SortedInt32KeyNode<ImmutableDictionary<TKey, TValue>.HashBucket> sortedInt32KeyNode = origin.Root;
			foreach (KeyValuePair<TKey, TValue> keyValuePair in items)
			{
				int hashCode = origin.KeyComparer.GetHashCode(keyValuePair.Key);
				ImmutableDictionary<TKey, TValue>.OperationResult operationResult;
				ImmutableDictionary<TKey, TValue>.HashBucket newBucket = sortedInt32KeyNode.GetValueOrDefault(hashCode).Add(keyValuePair.Key, keyValuePair.Value, origin.KeyOnlyComparer, origin.ValueComparer, collisionBehavior, out operationResult);
				sortedInt32KeyNode = ImmutableDictionary<TKey, TValue>.UpdateRoot(sortedInt32KeyNode, hashCode, newBucket, origin.HashBucketComparer);
				if (operationResult == ImmutableDictionary<TKey, TValue>.OperationResult.SizeChanged)
				{
					num++;
				}
			}
			return new ImmutableDictionary<TKey, TValue>.MutationResult(sortedInt32KeyNode, num);
		}

		// Token: 0x060001C6 RID: 454 RVA: 0x00005EC0 File Offset: 0x000040C0
		private static ImmutableDictionary<TKey, TValue>.MutationResult Remove(TKey key, ImmutableDictionary<TKey, TValue>.MutationInput origin)
		{
			int hashCode = origin.KeyComparer.GetHashCode(key);
			ImmutableDictionary<TKey, TValue>.HashBucket hashBucket;
			if (origin.Root.TryGetValue(hashCode, out hashBucket))
			{
				ImmutableDictionary<TKey, TValue>.OperationResult operationResult;
				SortedInt32KeyNode<ImmutableDictionary<TKey, TValue>.HashBucket> root = ImmutableDictionary<TKey, TValue>.UpdateRoot(origin.Root, hashCode, hashBucket.Remove(key, origin.KeyOnlyComparer, out operationResult), origin.HashBucketComparer);
				return new ImmutableDictionary<TKey, TValue>.MutationResult(root, (operationResult == ImmutableDictionary<TKey, TValue>.OperationResult.SizeChanged) ? -1 : 0);
			}
			return new ImmutableDictionary<TKey, TValue>.MutationResult(origin);
		}

		// Token: 0x060001C7 RID: 455 RVA: 0x00005F28 File Offset: 0x00004128
		private static SortedInt32KeyNode<ImmutableDictionary<TKey, TValue>.HashBucket> UpdateRoot(SortedInt32KeyNode<ImmutableDictionary<TKey, TValue>.HashBucket> root, int hashCode, ImmutableDictionary<TKey, TValue>.HashBucket newBucket, IEqualityComparer<ImmutableDictionary<TKey, TValue>.HashBucket> hashBucketComparer)
		{
			bool flag;
			if (newBucket.IsEmpty)
			{
				return root.Remove(hashCode, out flag);
			}
			bool flag2;
			return root.SetItem(hashCode, newBucket, hashBucketComparer, out flag2, out flag);
		}

		// Token: 0x060001C8 RID: 456 RVA: 0x00005F55 File Offset: 0x00004155
		private static ImmutableDictionary<TKey, TValue> Wrap(SortedInt32KeyNode<ImmutableDictionary<TKey, TValue>.HashBucket> root, ImmutableDictionary<TKey, TValue>.Comparers comparers, int count)
		{
			Requires.NotNull<SortedInt32KeyNode<ImmutableDictionary<TKey, TValue>.HashBucket>>(root, "root");
			Requires.NotNull<ImmutableDictionary<TKey, TValue>.Comparers>(comparers, "comparers");
			Requires.Range(count >= 0, "count", null);
			return new ImmutableDictionary<TKey, TValue>(root, comparers, count);
		}

		// Token: 0x060001C9 RID: 457 RVA: 0x00005F87 File Offset: 0x00004187
		private ImmutableDictionary<TKey, TValue> Wrap(SortedInt32KeyNode<ImmutableDictionary<TKey, TValue>.HashBucket> root, int adjustedCountIfDifferentRoot)
		{
			if (root == null)
			{
				return this.Clear();
			}
			if (this._root == root)
			{
				return this;
			}
			if (!root.IsEmpty)
			{
				return new ImmutableDictionary<TKey, TValue>(root, this._comparers, adjustedCountIfDifferentRoot);
			}
			return this.Clear();
		}

		// Token: 0x060001CA RID: 458 RVA: 0x00005FBC File Offset: 0x000041BC
		private ImmutableDictionary<TKey, TValue> AddRange(IEnumerable<KeyValuePair<TKey, TValue>> pairs, bool avoidToHashMap)
		{
			Requires.NotNull<IEnumerable<KeyValuePair<TKey, TValue>>>(pairs, "pairs");
			ImmutableDictionary<TKey, TValue> immutableDictionary;
			if (this.IsEmpty && !avoidToHashMap && ImmutableDictionary<TKey, TValue>.TryCastToImmutableMap(pairs, out immutableDictionary))
			{
				return immutableDictionary.WithComparers(this.KeyComparer, this.ValueComparer);
			}
			return ImmutableDictionary<TKey, TValue>.AddRange(pairs, this.Origin, ImmutableDictionary<TKey, TValue>.KeyCollisionBehavior.ThrowIfValueDifferent).Finalize(this);
		}

		/// <summary>Gets an empty immutable dictionary.</summary>
		// Token: 0x04000015 RID: 21
		public static readonly ImmutableDictionary<TKey, TValue> Empty = new ImmutableDictionary<TKey, TValue>(null);

		// Token: 0x04000016 RID: 22
		private static readonly Action<KeyValuePair<int, ImmutableDictionary<TKey, TValue>.HashBucket>> s_FreezeBucketAction = delegate(KeyValuePair<int, ImmutableDictionary<TKey, TValue>.HashBucket> kv)
		{
			kv.Value.Freeze();
		};

		// Token: 0x04000017 RID: 23
		private readonly int _count;

		// Token: 0x04000018 RID: 24
		private readonly SortedInt32KeyNode<ImmutableDictionary<TKey, TValue>.HashBucket> _root;

		// Token: 0x04000019 RID: 25
		private readonly ImmutableDictionary<TKey, TValue>.Comparers _comparers;

		/// <summary>Represents a hash map that mutates with little or no memory allocations and that can produce or build on immutable hash map instances very efficiently.
		/// NuGet package: System.Collections.Immutable (about immutable collections and how to install)</summary>
		/// <typeparam name="TKey" />
		/// <typeparam name="TValue" />
		// Token: 0x02000054 RID: 84
		[DebuggerDisplay("Count = {Count}")]
		[DebuggerTypeProxy(typeof(ImmutableDictionaryBuilderDebuggerProxy<, >))]
		public sealed class Builder : IDictionary<!0, !1>, ICollection<KeyValuePair<!0, !1>>, IEnumerable<KeyValuePair<!0, !1>>, IEnumerable, IReadOnlyDictionary<TKey, TValue>, IReadOnlyCollection<KeyValuePair<TKey, TValue>>, IDictionary, ICollection
		{
			// Token: 0x06000429 RID: 1065 RVA: 0x0000AE7C File Offset: 0x0000907C
			internal Builder(ImmutableDictionary<TKey, TValue> map)
			{
				Requires.NotNull<ImmutableDictionary<TKey, TValue>>(map, "map");
				this._root = map._root;
				this._count = map._count;
				this._comparers = map._comparers;
				this._immutable = map;
			}

			/// <summary>Gets or sets the key comparer.</summary>
			/// <returns>The key comparer.</returns>
			// Token: 0x170000B3 RID: 179
			// (get) Token: 0x0600042A RID: 1066 RVA: 0x0000AED0 File Offset: 0x000090D0
			// (set) Token: 0x0600042B RID: 1067 RVA: 0x0000AEE0 File Offset: 0x000090E0
			public IEqualityComparer<TKey> KeyComparer
			{
				get
				{
					return this._comparers.KeyComparer;
				}
				set
				{
					Requires.NotNull<IEqualityComparer<TKey>>(value, "value");
					if (value != this.KeyComparer)
					{
						ImmutableDictionary<TKey, TValue>.Comparers comparers = ImmutableDictionary<TKey, TValue>.Comparers.Get(value, this.ValueComparer);
						ImmutableDictionary<TKey, TValue>.MutationInput origin = new ImmutableDictionary<TKey, TValue>.MutationInput(SortedInt32KeyNode<ImmutableDictionary<TKey, TValue>.HashBucket>.EmptyNode, comparers);
						ImmutableDictionary<TKey, TValue>.MutationResult mutationResult = ImmutableDictionary<TKey, TValue>.AddRange(this, origin, ImmutableDictionary<TKey, TValue>.KeyCollisionBehavior.ThrowIfValueDifferent);
						this._immutable = null;
						this._comparers = comparers;
						this._count = mutationResult.CountAdjustment;
						this.Root = mutationResult.Root;
					}
				}
			}

			/// <summary>Gets or sets the value comparer.</summary>
			/// <returns>The value comparer.</returns>
			// Token: 0x170000B4 RID: 180
			// (get) Token: 0x0600042C RID: 1068 RVA: 0x0000AF4C File Offset: 0x0000914C
			// (set) Token: 0x0600042D RID: 1069 RVA: 0x0000AF59 File Offset: 0x00009159
			public IEqualityComparer<TValue> ValueComparer
			{
				get
				{
					return this._comparers.ValueComparer;
				}
				set
				{
					Requires.NotNull<IEqualityComparer<TValue>>(value, "value");
					if (value != this.ValueComparer)
					{
						this._comparers = this._comparers.WithValueComparer(value);
						this._immutable = null;
					}
				}
			}

			/// <summary>Gets the number of elements contained in the immutable dictionary.</summary>
			/// <returns>The number of elements contained in the immutable dictionary.</returns>
			// Token: 0x170000B5 RID: 181
			// (get) Token: 0x0600042E RID: 1070 RVA: 0x0000AF88 File Offset: 0x00009188
			public int Count
			{
				get
				{
					return this._count;
				}
			}

			// Token: 0x170000B6 RID: 182
			// (get) Token: 0x0600042F RID: 1071 RVA: 0x0000AF90 File Offset: 0x00009190
			bool ICollection<KeyValuePair<!0, !1>>.IsReadOnly
			{
				get
				{
					return false;
				}
			}

			/// <summary>Gets a collection that contains the keys of the immutable dictionary.</summary>
			/// <returns>A collection that contains the keys of the object that implements the immutable dictionary.</returns>
			// Token: 0x170000B7 RID: 183
			// (get) Token: 0x06000430 RID: 1072 RVA: 0x0000AF94 File Offset: 0x00009194
			public IEnumerable<TKey> Keys
			{
				get
				{
					foreach (KeyValuePair<TKey, TValue> keyValuePair in this)
					{
						yield return keyValuePair.Key;
					}
					ImmutableDictionary<TKey, TValue>.Enumerator enumerator = default(ImmutableDictionary<TKey, TValue>.Enumerator);
					yield break;
					yield break;
				}
			}

			// Token: 0x170000B8 RID: 184
			// (get) Token: 0x06000431 RID: 1073 RVA: 0x0000AFB1 File Offset: 0x000091B1
			ICollection<TKey> IDictionary<!0, !1>.Keys
			{
				get
				{
					return this.Keys.ToArray(this.Count);
				}
			}

			/// <summary>Gets a collection that contains the values of the immutable dictionary.</summary>
			/// <returns>A collection that contains the values of the object that implements the dictionary.</returns>
			// Token: 0x170000B9 RID: 185
			// (get) Token: 0x06000432 RID: 1074 RVA: 0x0000AFC4 File Offset: 0x000091C4
			public IEnumerable<TValue> Values
			{
				get
				{
					foreach (KeyValuePair<TKey, TValue> keyValuePair in this)
					{
						yield return keyValuePair.Value;
					}
					ImmutableDictionary<TKey, TValue>.Enumerator enumerator = default(ImmutableDictionary<TKey, TValue>.Enumerator);
					yield break;
					yield break;
				}
			}

			// Token: 0x170000BA RID: 186
			// (get) Token: 0x06000433 RID: 1075 RVA: 0x0000AFE1 File Offset: 0x000091E1
			ICollection<TValue> IDictionary<!0, !1>.Values
			{
				get
				{
					return this.Values.ToArray(this.Count);
				}
			}

			/// <summary>Gets a value that indicates whether the <see cref="T:System.Collections.IDictionary" /> object has a fixed size.</summary>
			/// <returns>
			///   <see langword="true" /> if the <see cref="T:System.Collections.IDictionary" /> object has a fixed size; otherwise, <see langword="false" />.</returns>
			// Token: 0x170000BB RID: 187
			// (get) Token: 0x06000434 RID: 1076 RVA: 0x0000AFF4 File Offset: 0x000091F4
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
			// Token: 0x170000BC RID: 188
			// (get) Token: 0x06000435 RID: 1077 RVA: 0x0000AFF7 File Offset: 0x000091F7
			bool IDictionary.IsReadOnly
			{
				get
				{
					return false;
				}
			}

			/// <summary>Gets an <see cref="T:System.Collections.Generic.ICollection`1" /> containing the keys of the <see cref="T:System.Collections.Generic.IDictionary`2" />.</summary>
			/// <returns>An <see cref="T:System.Collections.Generic.ICollection`1" /> containing the keys of the object that implements <see cref="T:System.Collections.Generic.IDictionary`2" />.</returns>
			// Token: 0x170000BD RID: 189
			// (get) Token: 0x06000436 RID: 1078 RVA: 0x0000AFFA File Offset: 0x000091FA
			ICollection IDictionary.Keys
			{
				get
				{
					return this.Keys.ToArray(this.Count);
				}
			}

			/// <summary>Gets an <see cref="T:System.Collections.Generic.ICollection`1" /> containing the values in the <see cref="T:System.Collections.Generic.IDictionary`2" />.</summary>
			/// <returns>An <see cref="T:System.Collections.Generic.ICollection`1" /> containing the values in the object that implements <see cref="T:System.Collections.Generic.IDictionary`2" />.</returns>
			// Token: 0x170000BE RID: 190
			// (get) Token: 0x06000437 RID: 1079 RVA: 0x0000B00D File Offset: 0x0000920D
			ICollection IDictionary.Values
			{
				get
				{
					return this.Values.ToArray(this.Count);
				}
			}

			/// <summary>Gets an object that can be used to synchronize access to the <see cref="T:System.Collections.ICollection" />.</summary>
			/// <returns>An object that can be used to synchronize access to the <see cref="T:System.Collections.ICollection" />.</returns>
			// Token: 0x170000BF RID: 191
			// (get) Token: 0x06000438 RID: 1080 RVA: 0x0000B020 File Offset: 0x00009220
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
			// Token: 0x170000C0 RID: 192
			// (get) Token: 0x06000439 RID: 1081 RVA: 0x0000B042 File Offset: 0x00009242
			[DebuggerBrowsable(DebuggerBrowsableState.Never)]
			bool ICollection.IsSynchronized
			{
				get
				{
					return false;
				}
			}

			/// <summary>Adds an element with the provided key and value to the dictionary object.</summary>
			/// <param name="key">The key of the element to add.</param>
			/// <param name="value">The value of the element to add.</param>
			// Token: 0x0600043A RID: 1082 RVA: 0x0000B045 File Offset: 0x00009245
			void IDictionary.Add(object key, object value)
			{
				this.Add((TKey)((object)key), (TValue)((object)value));
			}

			/// <summary>Determines whether the dictionary object contains an element with the specified key.</summary>
			/// <param name="key">The key to locate.</param>
			/// <returns>
			///   <see langword="true" /> if the dictionary contains an element with the key; otherwise, <see langword="false" />.</returns>
			// Token: 0x0600043B RID: 1083 RVA: 0x0000B059 File Offset: 0x00009259
			bool IDictionary.Contains(object key)
			{
				return this.ContainsKey((TKey)((object)key));
			}

			/// <summary>Returns an <see cref="T:System.Collections.IDictionaryEnumerator" /> object for the dictionary.</summary>
			/// <returns>An <see cref="T:System.Collections.IDictionaryEnumerator" /> object for the dictionary.</returns>
			/// <exception cref="T:System.NotImplementedException" />
			// Token: 0x0600043C RID: 1084 RVA: 0x0000B067 File Offset: 0x00009267
			IDictionaryEnumerator IDictionary.GetEnumerator()
			{
				return new DictionaryEnumerator<TKey, TValue>(this.GetEnumerator());
			}

			/// <summary>Removes the element with the specified key from the dictionary.</summary>
			/// <param name="key">The key of the element to remove.</param>
			// Token: 0x0600043D RID: 1085 RVA: 0x0000B079 File Offset: 0x00009279
			void IDictionary.Remove(object key)
			{
				this.Remove((TKey)((object)key));
			}

			/// <summary>Gets or sets the element with the specified key.</summary>
			/// <param name="key">The key.</param>
			// Token: 0x170000C1 RID: 193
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

			/// <summary>Copies the elements of the dictionary to an array of type <see cref="T:System.Collections.Generic.KeyValuePair`2" />, starting at the specified array index.</summary>
			/// <param name="array">The one-dimensional array of type <see cref="T:System.Collections.Generic.KeyValuePair`2" /> that is the destination of the elements copied from the dictionary. The array must have zero-based indexing.</param>
			/// <param name="arrayIndex">The zero-based index in <paramref name="array" /> at which copying begins.</param>
			// Token: 0x06000440 RID: 1088 RVA: 0x0000B0B0 File Offset: 0x000092B0
			void ICollection.CopyTo(Array array, int arrayIndex)
			{
				Requires.NotNull<Array>(array, "array");
				Requires.Range(arrayIndex >= 0, "arrayIndex", null);
				Requires.Range(array.Length >= arrayIndex + this.Count, "arrayIndex", null);
				foreach (KeyValuePair<TKey, TValue> keyValuePair in this)
				{
					array.SetValue(new DictionaryEntry(keyValuePair.Key, keyValuePair.Value), arrayIndex++);
				}
			}

			// Token: 0x170000C2 RID: 194
			// (get) Token: 0x06000441 RID: 1089 RVA: 0x0000B160 File Offset: 0x00009360
			internal int Version
			{
				get
				{
					return this._version;
				}
			}

			// Token: 0x170000C3 RID: 195
			// (get) Token: 0x06000442 RID: 1090 RVA: 0x0000B168 File Offset: 0x00009368
			private ImmutableDictionary<TKey, TValue>.MutationInput Origin
			{
				get
				{
					return new ImmutableDictionary<TKey, TValue>.MutationInput(this.Root, this._comparers);
				}
			}

			// Token: 0x170000C4 RID: 196
			// (get) Token: 0x06000443 RID: 1091 RVA: 0x0000B17B File Offset: 0x0000937B
			// (set) Token: 0x06000444 RID: 1092 RVA: 0x0000B183 File Offset: 0x00009383
			private SortedInt32KeyNode<ImmutableDictionary<TKey, TValue>.HashBucket> Root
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

			/// <summary>Gets or sets the element with the specified key.</summary>
			/// <param name="key">The element to get or set.</param>
			/// <returns>The element that has the specified key.</returns>
			/// <exception cref="T:System.ArgumentNullException">
			///   <paramref name="key" /> is <see langword="null" />.</exception>
			/// <exception cref="T:System.Collections.Generic.KeyNotFoundException">The property is being retrieved, and <paramref name="key" /> is not found.</exception>
			/// <exception cref="T:System.NotSupportedException">The property is being set, and the <see cref="T:System.Collections.Generic.IDictionary`2" /> is read-only.</exception>
			// Token: 0x170000C5 RID: 197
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
					ImmutableDictionary<TKey, TValue>.MutationResult result = ImmutableDictionary<TKey, TValue>.Add(key, value, ImmutableDictionary<TKey, TValue>.KeyCollisionBehavior.SetValue, this.Origin);
					this.Apply(result);
				}
			}

			/// <summary>Adds a sequence of values to this collection.</summary>
			/// <param name="items">The items to add to this collection.</param>
			// Token: 0x06000447 RID: 1095 RVA: 0x0000B208 File Offset: 0x00009408
			public void AddRange(IEnumerable<KeyValuePair<TKey, TValue>> items)
			{
				ImmutableDictionary<TKey, TValue>.MutationResult result = ImmutableDictionary<TKey, TValue>.AddRange(items, this.Origin, ImmutableDictionary<TKey, TValue>.KeyCollisionBehavior.ThrowIfValueDifferent);
				this.Apply(result);
			}

			/// <summary>Removes any entries with keys that match those found in the specified sequence from the immutable dictionary.</summary>
			/// <param name="keys">The keys for entries to remove from the dictionary.</param>
			// Token: 0x06000448 RID: 1096 RVA: 0x0000B22C File Offset: 0x0000942C
			public void RemoveRange(IEnumerable<TKey> keys)
			{
				Requires.NotNull<IEnumerable<TKey>>(keys, "keys");
				foreach (TKey key in keys)
				{
					this.Remove(key);
				}
			}

			/// <summary>Returns an enumerator that iterates through the immutable dictionary.</summary>
			/// <returns>An enumerator that can be used to iterate through the collection.</returns>
			// Token: 0x06000449 RID: 1097 RVA: 0x0000B280 File Offset: 0x00009480
			public ImmutableDictionary<TKey, TValue>.Enumerator GetEnumerator()
			{
				return new ImmutableDictionary<TKey, TValue>.Enumerator(this._root, this);
			}

			/// <summary>Gets the value for a given key if a matching key exists in the dictionary.</summary>
			/// <param name="key">The key to search for.</param>
			/// <returns>The value for the key, or <c>default(TValue)</c> if no matching key was found.</returns>
			// Token: 0x0600044A RID: 1098 RVA: 0x0000B290 File Offset: 0x00009490
			public TValue GetValueOrDefault(TKey key)
			{
				return this.GetValueOrDefault(key, default(TValue));
			}

			/// <summary>Gets the value for a given key if a matching key exists in the dictionary.</summary>
			/// <param name="key">The key to search for.</param>
			/// <param name="defaultValue">The default value to return if no matching key is found in the dictionary.</param>
			/// <returns>The value for the key, or <paramref name="defaultValue" /> if no matching key was found.</returns>
			// Token: 0x0600044B RID: 1099 RVA: 0x0000B2B0 File Offset: 0x000094B0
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

			/// <summary>Creates an immutable dictionary based on the contents of this instance.</summary>
			/// <returns>An immutable dictionary.</returns>
			// Token: 0x0600044C RID: 1100 RVA: 0x0000B2D6 File Offset: 0x000094D6
			public ImmutableDictionary<TKey, TValue> ToImmutable()
			{
				if (this._immutable == null)
				{
					this._immutable = ImmutableDictionary<TKey, TValue>.Wrap(this._root, this._comparers, this._count);
				}
				return this._immutable;
			}

			/// <summary>Adds an element that has the specified key and value to the immutable dictionary.</summary>
			/// <param name="key">The key of the element to add.</param>
			/// <param name="value">The value of the element to add.</param>
			/// <exception cref="T:System.ArgumentNullException">
			///   <paramref name="key" /> is null.</exception>
			/// <exception cref="T:System.ArgumentException">An element with the same key already exists in the dictionary.</exception>
			/// <exception cref="T:System.NotSupportedException">The dictionary is read-only.</exception>
			// Token: 0x0600044D RID: 1101 RVA: 0x0000B304 File Offset: 0x00009504
			public void Add(TKey key, TValue value)
			{
				ImmutableDictionary<TKey, TValue>.MutationResult result = ImmutableDictionary<TKey, TValue>.Add(key, value, ImmutableDictionary<TKey, TValue>.KeyCollisionBehavior.ThrowIfValueDifferent, this.Origin);
				this.Apply(result);
			}

			/// <summary>Determines whether the immutable dictionary contains an element that has the specified key.</summary>
			/// <param name="key">The key to locate in the dictionary.</param>
			/// <returns>
			///   <see langword="true" /> if the dictionary contains an element with the key; otherwise, <see langword="false" />.</returns>
			/// <exception cref="T:System.ArgumentNullException">
			///   <paramref name="key" /> is null.</exception>
			// Token: 0x0600044E RID: 1102 RVA: 0x0000B328 File Offset: 0x00009528
			public bool ContainsKey(TKey key)
			{
				return ImmutableDictionary<TKey, TValue>.ContainsKey(key, this.Origin);
			}

			/// <summary>Determines whether the immutable dictionary contains an element that has the specified value.</summary>
			/// <param name="value">The value to locate in the immutable dictionary. The value can be <see langword="null" /> for reference types.</param>
			/// <returns>
			///   <see langword="true" /> if the dictionary contains an element with the specified value; otherwise, <see langword="false" />.</returns>
			// Token: 0x0600044F RID: 1103 RVA: 0x0000B338 File Offset: 0x00009538
			public bool ContainsValue(TValue value)
			{
				foreach (KeyValuePair<TKey, TValue> keyValuePair in this)
				{
					if (this.ValueComparer.Equals(value, keyValuePair.Value))
					{
						return true;
					}
				}
				return false;
			}

			/// <summary>Removes the element with the specified key from the immutable dictionary.</summary>
			/// <param name="key">The key of the element to remove.</param>
			/// <returns>
			///   <see langword="true" /> if the element is successfully removed; otherwise, <see langword="false" />.  This method also returns <see langword="false" /> if <paramref name="key" /> was not found in the dictionary.</returns>
			/// <exception cref="T:System.ArgumentNullException">
			///   <paramref name="key" /> is null.</exception>
			/// <exception cref="T:System.NotSupportedException">The dictionary is read-only.</exception>
			// Token: 0x06000450 RID: 1104 RVA: 0x0000B39C File Offset: 0x0000959C
			public bool Remove(TKey key)
			{
				ImmutableDictionary<TKey, TValue>.MutationResult result = ImmutableDictionary<TKey, TValue>.Remove(key, this.Origin);
				return this.Apply(result);
			}

			/// <summary>Returns the value associated with the specified key.</summary>
			/// <param name="key">The key whose value will be retrieved.</param>
			/// <param name="value">When this method returns, contains the value associated with the specified key, if the key is found; otherwise, returns the default value for the type of the <paramref name="value" /> parameter. This parameter is passed uninitialized.</param>
			/// <returns>
			///   <see langword="true" /> if the object that implements the immutable dictionary contains an element with the specified key; otherwise, <see langword="false" />.</returns>
			/// <exception cref="T:System.ArgumentNullException">
			///   <paramref name="key" /> is null.</exception>
			// Token: 0x06000451 RID: 1105 RVA: 0x0000B3BD File Offset: 0x000095BD
			public bool TryGetValue(TKey key, out TValue value)
			{
				return ImmutableDictionary<TKey, TValue>.TryGetValue(key, this.Origin, out value);
			}

			/// <summary>Determines whether this dictionary contains a specified key.</summary>
			/// <param name="equalKey">The key to search for.</param>
			/// <param name="actualKey">The matching key located in the dictionary if found, or <c>equalkey</c> if no match is found.</param>
			/// <returns>
			///   <see langword="true" /> if a match for <paramref name="equalKey" /> is found; otherwise, <see langword="false" />.</returns>
			// Token: 0x06000452 RID: 1106 RVA: 0x0000B3CC File Offset: 0x000095CC
			public bool TryGetKey(TKey equalKey, out TKey actualKey)
			{
				return ImmutableDictionary<TKey, TValue>.TryGetKey(equalKey, this.Origin, out actualKey);
			}

			/// <summary>Adds the specified item to the immutable dictionary.</summary>
			/// <param name="item">The object to add to the dictionary.</param>
			/// <exception cref="T:System.NotSupportedException">The dictionary is read-only.</exception>
			// Token: 0x06000453 RID: 1107 RVA: 0x0000B3DB File Offset: 0x000095DB
			public void Add(KeyValuePair<TKey, TValue> item)
			{
				this.Add(item.Key, item.Value);
			}

			/// <summary>Removes all items from the immutable dictionary.</summary>
			/// <exception cref="T:System.NotSupportedException">The dictionary is read-only.</exception>
			// Token: 0x06000454 RID: 1108 RVA: 0x0000B3F1 File Offset: 0x000095F1
			public void Clear()
			{
				this.Root = SortedInt32KeyNode<ImmutableDictionary<TKey, TValue>.HashBucket>.EmptyNode;
				this._count = 0;
			}

			/// <summary>Determines whether the immutable dictionary contains a specific value.</summary>
			/// <param name="item">The object to locate in the dictionary.</param>
			/// <returns>
			///   <see langword="true" /> if <paramref name="item" /> is found in the dictionary; otherwise, <see langword="false" />.</returns>
			// Token: 0x06000455 RID: 1109 RVA: 0x0000B405 File Offset: 0x00009605
			public bool Contains(KeyValuePair<TKey, TValue> item)
			{
				return ImmutableDictionary<TKey, TValue>.Contains(item, this.Origin);
			}

			// Token: 0x06000456 RID: 1110 RVA: 0x0000B414 File Offset: 0x00009614
			void ICollection<KeyValuePair<!0, !1>>.CopyTo(KeyValuePair<TKey, TValue>[] array, int arrayIndex)
			{
				Requires.NotNull<KeyValuePair<TKey, TValue>[]>(array, "array");
				foreach (KeyValuePair<TKey, TValue> keyValuePair in this)
				{
					array[arrayIndex++] = keyValuePair;
				}
			}

			/// <summary>Removes the first occurrence of a specific object from the immutable dictionary.</summary>
			/// <param name="item">The object to remove from the dictionary.</param>
			/// <returns>
			///   <see langword="true" /> if <paramref name="item" /> was successfully removed from the dictionary; otherwise, <see langword="false" />. This method also returns false if <paramref name="item" /> is not found in the dictionary.</returns>
			/// <exception cref="T:System.NotSupportedException">The dictionary is read-only.</exception>
			// Token: 0x06000457 RID: 1111 RVA: 0x0000B474 File Offset: 0x00009674
			public bool Remove(KeyValuePair<TKey, TValue> item)
			{
				return this.Contains(item) && this.Remove(item.Key);
			}

			// Token: 0x06000458 RID: 1112 RVA: 0x0000B48E File Offset: 0x0000968E
			IEnumerator<KeyValuePair<TKey, TValue>> IEnumerable<KeyValuePair<!0, !1>>.GetEnumerator()
			{
				return this.GetEnumerator();
			}

			/// <summary>Returns an enumerator that iterates through a collection.</summary>
			/// <returns>An enumerator object that can be used to iterate through the collection.</returns>
			// Token: 0x06000459 RID: 1113 RVA: 0x0000B49B File Offset: 0x0000969B
			IEnumerator IEnumerable.GetEnumerator()
			{
				return this.GetEnumerator();
			}

			// Token: 0x0600045A RID: 1114 RVA: 0x0000B4A8 File Offset: 0x000096A8
			private bool Apply(ImmutableDictionary<TKey, TValue>.MutationResult result)
			{
				this.Root = result.Root;
				this._count += result.CountAdjustment;
				return result.CountAdjustment != 0;
			}

			// Token: 0x0400007B RID: 123
			private SortedInt32KeyNode<ImmutableDictionary<TKey, TValue>.HashBucket> _root = SortedInt32KeyNode<ImmutableDictionary<TKey, TValue>.HashBucket>.EmptyNode;

			// Token: 0x0400007C RID: 124
			private ImmutableDictionary<TKey, TValue>.Comparers _comparers;

			// Token: 0x0400007D RID: 125
			private int _count;

			// Token: 0x0400007E RID: 126
			private ImmutableDictionary<TKey, TValue> _immutable;

			// Token: 0x0400007F RID: 127
			private int _version;

			// Token: 0x04000080 RID: 128
			private object _syncRoot;
		}

		// Token: 0x02000055 RID: 85
		internal sealed class Comparers : IEqualityComparer<ImmutableDictionary<TKey, TValue>.HashBucket>, IEqualityComparer<KeyValuePair<TKey, TValue>>
		{
			// Token: 0x0600045B RID: 1115 RVA: 0x0000B4D5 File Offset: 0x000096D5
			internal Comparers(IEqualityComparer<TKey> keyComparer, IEqualityComparer<TValue> valueComparer)
			{
				Requires.NotNull<IEqualityComparer<TKey>>(keyComparer, "keyComparer");
				Requires.NotNull<IEqualityComparer<TValue>>(valueComparer, "valueComparer");
				this._keyComparer = keyComparer;
				this._valueComparer = valueComparer;
			}

			// Token: 0x170000C6 RID: 198
			// (get) Token: 0x0600045C RID: 1116 RVA: 0x0000B501 File Offset: 0x00009701
			internal IEqualityComparer<TKey> KeyComparer
			{
				get
				{
					return this._keyComparer;
				}
			}

			// Token: 0x170000C7 RID: 199
			// (get) Token: 0x0600045D RID: 1117 RVA: 0x0000B509 File Offset: 0x00009709
			internal IEqualityComparer<KeyValuePair<TKey, TValue>> KeyOnlyComparer
			{
				get
				{
					return this;
				}
			}

			// Token: 0x170000C8 RID: 200
			// (get) Token: 0x0600045E RID: 1118 RVA: 0x0000B50C File Offset: 0x0000970C
			internal IEqualityComparer<TValue> ValueComparer
			{
				get
				{
					return this._valueComparer;
				}
			}

			// Token: 0x170000C9 RID: 201
			// (get) Token: 0x0600045F RID: 1119 RVA: 0x0000B514 File Offset: 0x00009714
			internal IEqualityComparer<ImmutableDictionary<TKey, TValue>.HashBucket> HashBucketEqualityComparer
			{
				get
				{
					return this;
				}
			}

			// Token: 0x06000460 RID: 1120 RVA: 0x0000B518 File Offset: 0x00009718
			public bool Equals(ImmutableDictionary<TKey, TValue>.HashBucket x, ImmutableDictionary<TKey, TValue>.HashBucket y)
			{
				return x.AdditionalElements == y.AdditionalElements && this.KeyComparer.Equals(x.FirstValue.Key, y.FirstValue.Key) && this.ValueComparer.Equals(x.FirstValue.Value, y.FirstValue.Value);
			}

			// Token: 0x06000461 RID: 1121 RVA: 0x0000B58C File Offset: 0x0000978C
			public int GetHashCode(ImmutableDictionary<TKey, TValue>.HashBucket obj)
			{
				return this.KeyComparer.GetHashCode(obj.FirstValue.Key);
			}

			// Token: 0x06000462 RID: 1122 RVA: 0x0000B5B3 File Offset: 0x000097B3
			bool IEqualityComparer<KeyValuePair<!0, !1>>.Equals(KeyValuePair<TKey, TValue> x, KeyValuePair<TKey, TValue> y)
			{
				return this._keyComparer.Equals(x.Key, y.Key);
			}

			// Token: 0x06000463 RID: 1123 RVA: 0x0000B5CE File Offset: 0x000097CE
			int IEqualityComparer<KeyValuePair<!0, !1>>.GetHashCode(KeyValuePair<TKey, TValue> obj)
			{
				return this._keyComparer.GetHashCode(obj.Key);
			}

			// Token: 0x06000464 RID: 1124 RVA: 0x0000B5E2 File Offset: 0x000097E2
			internal static ImmutableDictionary<TKey, TValue>.Comparers Get(IEqualityComparer<TKey> keyComparer, IEqualityComparer<TValue> valueComparer)
			{
				Requires.NotNull<IEqualityComparer<TKey>>(keyComparer, "keyComparer");
				Requires.NotNull<IEqualityComparer<TValue>>(valueComparer, "valueComparer");
				if (keyComparer != ImmutableDictionary<TKey, TValue>.Comparers.Default.KeyComparer || valueComparer != ImmutableDictionary<TKey, TValue>.Comparers.Default.ValueComparer)
				{
					return new ImmutableDictionary<TKey, TValue>.Comparers(keyComparer, valueComparer);
				}
				return ImmutableDictionary<TKey, TValue>.Comparers.Default;
			}

			// Token: 0x06000465 RID: 1125 RVA: 0x0000B621 File Offset: 0x00009821
			internal ImmutableDictionary<TKey, TValue>.Comparers WithValueComparer(IEqualityComparer<TValue> valueComparer)
			{
				Requires.NotNull<IEqualityComparer<TValue>>(valueComparer, "valueComparer");
				if (this._valueComparer != valueComparer)
				{
					return ImmutableDictionary<TKey, TValue>.Comparers.Get(this.KeyComparer, valueComparer);
				}
				return this;
			}

			// Token: 0x04000081 RID: 129
			internal static readonly ImmutableDictionary<TKey, TValue>.Comparers Default = new ImmutableDictionary<TKey, TValue>.Comparers(EqualityComparer<TKey>.Default, EqualityComparer<TValue>.Default);

			// Token: 0x04000082 RID: 130
			private readonly IEqualityComparer<TKey> _keyComparer;

			// Token: 0x04000083 RID: 131
			private readonly IEqualityComparer<TValue> _valueComparer;
		}

		/// <summary>Enumerates the contents of the immutable dictionary without allocating any memory.
		/// NuGet package: System.Collections.Immutable (about immutable collections and how to install)</summary>
		/// <typeparam name="TKey" />
		/// <typeparam name="TValue" />
		// Token: 0x02000056 RID: 86
		public struct Enumerator : IEnumerator<KeyValuePair<TKey, TValue>>, IDisposable, IEnumerator
		{
			// Token: 0x06000467 RID: 1127 RVA: 0x0000B65B File Offset: 0x0000985B
			internal Enumerator(SortedInt32KeyNode<ImmutableDictionary<TKey, TValue>.HashBucket> root, ImmutableDictionary<TKey, TValue>.Builder builder = null)
			{
				this._builder = builder;
				this._mapEnumerator = new SortedInt32KeyNode<ImmutableDictionary<TKey, TValue>.HashBucket>.Enumerator(root);
				this._bucketEnumerator = default(ImmutableDictionary<TKey, TValue>.HashBucket.Enumerator);
				this._enumeratingBuilderVersion = ((builder != null) ? builder.Version : -1);
			}

			/// <summary>Gets the element at the current position of the enumerator.</summary>
			/// <returns>The element in the dictionary at the current position of the enumerator.</returns>
			// Token: 0x170000CA RID: 202
			// (get) Token: 0x06000468 RID: 1128 RVA: 0x0000B68E File Offset: 0x0000988E
			public KeyValuePair<TKey, TValue> Current
			{
				get
				{
					this._mapEnumerator.ThrowIfDisposed();
					return this._bucketEnumerator.Current;
				}
			}

			/// <summary>Gets the current element.</summary>
			// Token: 0x170000CB RID: 203
			// (get) Token: 0x06000469 RID: 1129 RVA: 0x0000B6A6 File Offset: 0x000098A6
			object IEnumerator.Current
			{
				get
				{
					return this.Current;
				}
			}

			/// <summary>Advances the enumerator to the next element of the immutable dictionary.</summary>
			/// <returns>
			///   <see langword="true" /> if the enumerator was successfully advanced to the next element; <see langword="false" /> if the enumerator has passed the end of the dictionary.</returns>
			/// <exception cref="T:System.InvalidOperationException">The dictionary was modified after the enumerator was created.</exception>
			// Token: 0x0600046A RID: 1130 RVA: 0x0000B6B4 File Offset: 0x000098B4
			public bool MoveNext()
			{
				this.ThrowIfChanged();
				if (this._bucketEnumerator.MoveNext())
				{
					return true;
				}
				if (this._mapEnumerator.MoveNext())
				{
					KeyValuePair<int, ImmutableDictionary<TKey, TValue>.HashBucket> keyValuePair = this._mapEnumerator.Current;
					this._bucketEnumerator = new ImmutableDictionary<TKey, TValue>.HashBucket.Enumerator(keyValuePair.Value);
					return this._bucketEnumerator.MoveNext();
				}
				return false;
			}

			/// <summary>Sets the enumerator to its initial position, which is before the first element in the dictionary.</summary>
			/// <exception cref="T:System.InvalidOperationException">The dictionary was modified after the enumerator was created.</exception>
			// Token: 0x0600046B RID: 1131 RVA: 0x0000B70E File Offset: 0x0000990E
			public void Reset()
			{
				this._enumeratingBuilderVersion = ((this._builder != null) ? this._builder.Version : -1);
				this._mapEnumerator.Reset();
				this._bucketEnumerator.Dispose();
				this._bucketEnumerator = default(ImmutableDictionary<TKey, TValue>.HashBucket.Enumerator);
			}

			/// <summary>Releases the resources used by the current instance of the <see cref="T:System.Collections.Immutable.ImmutableDictionary`2.Enumerator" /> class.</summary>
			// Token: 0x0600046C RID: 1132 RVA: 0x0000B74E File Offset: 0x0000994E
			public void Dispose()
			{
				this._mapEnumerator.Dispose();
				this._bucketEnumerator.Dispose();
			}

			// Token: 0x0600046D RID: 1133 RVA: 0x0000B766 File Offset: 0x00009966
			private void ThrowIfChanged()
			{
				if (this._builder != null && this._builder.Version != this._enumeratingBuilderVersion)
				{
					throw new InvalidOperationException(SR.CollectionModifiedDuringEnumeration);
				}
			}

			// Token: 0x04000084 RID: 132
			private readonly ImmutableDictionary<TKey, TValue>.Builder _builder;

			// Token: 0x04000085 RID: 133
			private SortedInt32KeyNode<ImmutableDictionary<TKey, TValue>.HashBucket>.Enumerator _mapEnumerator;

			// Token: 0x04000086 RID: 134
			private ImmutableDictionary<TKey, TValue>.HashBucket.Enumerator _bucketEnumerator;

			// Token: 0x04000087 RID: 135
			private int _enumeratingBuilderVersion;
		}

		// Token: 0x02000057 RID: 87
		internal readonly struct HashBucket : IEnumerable<KeyValuePair<!0, !1>>, IEnumerable
		{
			// Token: 0x0600046E RID: 1134 RVA: 0x0000B78E File Offset: 0x0000998E
			private HashBucket(KeyValuePair<TKey, TValue> firstElement, ImmutableList<KeyValuePair<TKey, TValue>>.Node additionalElements = null)
			{
				this._firstValue = firstElement;
				this._additionalElements = (additionalElements ?? ImmutableList<KeyValuePair<TKey, TValue>>.Node.EmptyNode);
			}

			// Token: 0x170000CC RID: 204
			// (get) Token: 0x0600046F RID: 1135 RVA: 0x0000B7A7 File Offset: 0x000099A7
			internal bool IsEmpty
			{
				get
				{
					return this._additionalElements == null;
				}
			}

			// Token: 0x170000CD RID: 205
			// (get) Token: 0x06000470 RID: 1136 RVA: 0x0000B7B2 File Offset: 0x000099B2
			internal KeyValuePair<TKey, TValue> FirstValue
			{
				get
				{
					if (this.IsEmpty)
					{
						throw new InvalidOperationException();
					}
					return this._firstValue;
				}
			}

			// Token: 0x170000CE RID: 206
			// (get) Token: 0x06000471 RID: 1137 RVA: 0x0000B7C8 File Offset: 0x000099C8
			internal ImmutableList<KeyValuePair<TKey, TValue>>.Node AdditionalElements
			{
				get
				{
					return this._additionalElements;
				}
			}

			// Token: 0x06000472 RID: 1138 RVA: 0x0000B7D0 File Offset: 0x000099D0
			public ImmutableDictionary<TKey, TValue>.HashBucket.Enumerator GetEnumerator()
			{
				return new ImmutableDictionary<TKey, TValue>.HashBucket.Enumerator(this);
			}

			// Token: 0x06000473 RID: 1139 RVA: 0x0000B7DD File Offset: 0x000099DD
			IEnumerator<KeyValuePair<TKey, TValue>> IEnumerable<KeyValuePair<!0, !1>>.GetEnumerator()
			{
				return this.GetEnumerator();
			}

			// Token: 0x06000474 RID: 1140 RVA: 0x0000B7EA File Offset: 0x000099EA
			IEnumerator IEnumerable.GetEnumerator()
			{
				return this.GetEnumerator();
			}

			// Token: 0x06000475 RID: 1141 RVA: 0x0000B7F7 File Offset: 0x000099F7
			public override bool Equals(object obj)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06000476 RID: 1142 RVA: 0x0000B7FE File Offset: 0x000099FE
			public override int GetHashCode()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06000477 RID: 1143 RVA: 0x0000B808 File Offset: 0x00009A08
			internal ImmutableDictionary<TKey, TValue>.HashBucket Add(TKey key, TValue value, IEqualityComparer<KeyValuePair<TKey, TValue>> keyOnlyComparer, IEqualityComparer<TValue> valueComparer, ImmutableDictionary<TKey, TValue>.KeyCollisionBehavior behavior, out ImmutableDictionary<TKey, TValue>.OperationResult result)
			{
				KeyValuePair<TKey, TValue> keyValuePair = new KeyValuePair<TKey, TValue>(key, value);
				if (this.IsEmpty)
				{
					result = ImmutableDictionary<TKey, TValue>.OperationResult.SizeChanged;
					return new ImmutableDictionary<TKey, TValue>.HashBucket(keyValuePair, null);
				}
				if (keyOnlyComparer.Equals(keyValuePair, this._firstValue))
				{
					switch (behavior)
					{
					case ImmutableDictionary<TKey, TValue>.KeyCollisionBehavior.SetValue:
						result = ImmutableDictionary<TKey, TValue>.OperationResult.AppliedWithoutSizeChange;
						return new ImmutableDictionary<TKey, TValue>.HashBucket(keyValuePair, this._additionalElements);
					case ImmutableDictionary<TKey, TValue>.KeyCollisionBehavior.Skip:
						result = ImmutableDictionary<TKey, TValue>.OperationResult.NoChangeRequired;
						return this;
					case ImmutableDictionary<TKey, TValue>.KeyCollisionBehavior.ThrowIfValueDifferent:
						if (!valueComparer.Equals(this._firstValue.Value, value))
						{
							throw new ArgumentException(SR.Format(SR.DuplicateKey, key));
						}
						result = ImmutableDictionary<TKey, TValue>.OperationResult.NoChangeRequired;
						return this;
					case ImmutableDictionary<TKey, TValue>.KeyCollisionBehavior.ThrowAlways:
						throw new ArgumentException(SR.Format(SR.DuplicateKey, key));
					default:
						throw new InvalidOperationException();
					}
				}
				else
				{
					int num = this._additionalElements.IndexOf(keyValuePair, keyOnlyComparer);
					if (num < 0)
					{
						result = ImmutableDictionary<TKey, TValue>.OperationResult.SizeChanged;
						return new ImmutableDictionary<TKey, TValue>.HashBucket(this._firstValue, this._additionalElements.Add(keyValuePair));
					}
					switch (behavior)
					{
					case ImmutableDictionary<TKey, TValue>.KeyCollisionBehavior.SetValue:
						result = ImmutableDictionary<TKey, TValue>.OperationResult.AppliedWithoutSizeChange;
						return new ImmutableDictionary<TKey, TValue>.HashBucket(this._firstValue, this._additionalElements.ReplaceAt(num, keyValuePair));
					case ImmutableDictionary<TKey, TValue>.KeyCollisionBehavior.Skip:
						result = ImmutableDictionary<TKey, TValue>.OperationResult.NoChangeRequired;
						return this;
					case ImmutableDictionary<TKey, TValue>.KeyCollisionBehavior.ThrowIfValueDifferent:
					{
						ref readonly KeyValuePair<TKey, TValue> ptr = ref this._additionalElements.ItemRef(num);
						KeyValuePair<TKey, TValue> keyValuePair2 = ptr;
						if (!valueComparer.Equals(keyValuePair2.Value, value))
						{
							throw new ArgumentException(SR.Format(SR.DuplicateKey, key));
						}
						result = ImmutableDictionary<TKey, TValue>.OperationResult.NoChangeRequired;
						return this;
					}
					case ImmutableDictionary<TKey, TValue>.KeyCollisionBehavior.ThrowAlways:
						throw new ArgumentException(SR.Format(SR.DuplicateKey, key));
					default:
						throw new InvalidOperationException();
					}
				}
			}

			// Token: 0x06000478 RID: 1144 RVA: 0x0000B9A4 File Offset: 0x00009BA4
			internal ImmutableDictionary<TKey, TValue>.HashBucket Remove(TKey key, IEqualityComparer<KeyValuePair<TKey, TValue>> keyOnlyComparer, out ImmutableDictionary<TKey, TValue>.OperationResult result)
			{
				if (this.IsEmpty)
				{
					result = ImmutableDictionary<TKey, TValue>.OperationResult.NoChangeRequired;
					return this;
				}
				KeyValuePair<TKey, TValue> keyValuePair = new KeyValuePair<TKey, TValue>(key, default(TValue));
				if (keyOnlyComparer.Equals(this._firstValue, keyValuePair))
				{
					if (this._additionalElements.IsEmpty)
					{
						result = ImmutableDictionary<TKey, TValue>.OperationResult.SizeChanged;
						return default(ImmutableDictionary<TKey, TValue>.HashBucket);
					}
					int count = this._additionalElements.Left.Count;
					result = ImmutableDictionary<TKey, TValue>.OperationResult.SizeChanged;
					return new ImmutableDictionary<TKey, TValue>.HashBucket(this._additionalElements.Key, this._additionalElements.RemoveAt(count));
				}
				else
				{
					int num = this._additionalElements.IndexOf(keyValuePair, keyOnlyComparer);
					if (num < 0)
					{
						result = ImmutableDictionary<TKey, TValue>.OperationResult.NoChangeRequired;
						return this;
					}
					result = ImmutableDictionary<TKey, TValue>.OperationResult.SizeChanged;
					return new ImmutableDictionary<TKey, TValue>.HashBucket(this._firstValue, this._additionalElements.RemoveAt(num));
				}
			}

			// Token: 0x06000479 RID: 1145 RVA: 0x0000BA68 File Offset: 0x00009C68
			internal unsafe bool TryGetValue(TKey key, ImmutableDictionary<TKey, TValue>.Comparers comparers, out TValue value)
			{
				if (this.IsEmpty)
				{
					value = default(TValue);
					return false;
				}
				if (comparers.KeyComparer.Equals(this._firstValue.Key, key))
				{
					value = this._firstValue.Value;
					return true;
				}
				KeyValuePair<TKey, TValue> item = new KeyValuePair<TKey, TValue>(key, default(TValue));
				int num = this._additionalElements.IndexOf(item, comparers.KeyOnlyComparer);
				if (num < 0)
				{
					value = default(TValue);
					return false;
				}
				KeyValuePair<TKey, TValue> keyValuePair = *this._additionalElements.ItemRef(num);
				value = keyValuePair.Value;
				return true;
			}

			// Token: 0x0600047A RID: 1146 RVA: 0x0000BB0C File Offset: 0x00009D0C
			internal unsafe bool TryGetKey(TKey equalKey, ImmutableDictionary<TKey, TValue>.Comparers comparers, out TKey actualKey)
			{
				if (this.IsEmpty)
				{
					actualKey = equalKey;
					return false;
				}
				if (comparers.KeyComparer.Equals(this._firstValue.Key, equalKey))
				{
					actualKey = this._firstValue.Key;
					return true;
				}
				KeyValuePair<TKey, TValue> item = new KeyValuePair<TKey, TValue>(equalKey, default(TValue));
				int num = this._additionalElements.IndexOf(item, comparers.KeyOnlyComparer);
				if (num < 0)
				{
					actualKey = equalKey;
					return false;
				}
				KeyValuePair<TKey, TValue> keyValuePair = *this._additionalElements.ItemRef(num);
				actualKey = keyValuePair.Key;
				return true;
			}

			// Token: 0x0600047B RID: 1147 RVA: 0x0000BBAD File Offset: 0x00009DAD
			internal void Freeze()
			{
				if (this._additionalElements != null)
				{
					this._additionalElements.Freeze();
				}
			}

			// Token: 0x04000088 RID: 136
			private readonly KeyValuePair<TKey, TValue> _firstValue;

			// Token: 0x04000089 RID: 137
			private readonly ImmutableList<KeyValuePair<TKey, TValue>>.Node _additionalElements;

			// Token: 0x02000076 RID: 118
			internal struct Enumerator : IEnumerator<KeyValuePair<TKey, TValue>>, IDisposable, IEnumerator
			{
				// Token: 0x06000655 RID: 1621 RVA: 0x0001118F File Offset: 0x0000F38F
				internal Enumerator(ImmutableDictionary<TKey, TValue>.HashBucket bucket)
				{
					this._bucket = bucket;
					this._currentPosition = ImmutableDictionary<TKey, TValue>.HashBucket.Enumerator.Position.BeforeFirst;
					this._additionalEnumerator = default(ImmutableList<KeyValuePair<TKey, TValue>>.Enumerator);
				}

				// Token: 0x1700014C RID: 332
				// (get) Token: 0x06000656 RID: 1622 RVA: 0x000111AB File Offset: 0x0000F3AB
				object IEnumerator.Current
				{
					get
					{
						return this.Current;
					}
				}

				// Token: 0x1700014D RID: 333
				// (get) Token: 0x06000657 RID: 1623 RVA: 0x000111B8 File Offset: 0x0000F3B8
				public KeyValuePair<TKey, TValue> Current
				{
					get
					{
						ImmutableDictionary<TKey, TValue>.HashBucket.Enumerator.Position currentPosition = this._currentPosition;
						if (currentPosition == ImmutableDictionary<TKey, TValue>.HashBucket.Enumerator.Position.First)
						{
							return this._bucket._firstValue;
						}
						if (currentPosition != ImmutableDictionary<TKey, TValue>.HashBucket.Enumerator.Position.Additional)
						{
							throw new InvalidOperationException();
						}
						return this._additionalEnumerator.Current;
					}
				}

				// Token: 0x06000658 RID: 1624 RVA: 0x000111F4 File Offset: 0x0000F3F4
				public bool MoveNext()
				{
					if (this._bucket.IsEmpty)
					{
						this._currentPosition = ImmutableDictionary<TKey, TValue>.HashBucket.Enumerator.Position.End;
						return false;
					}
					switch (this._currentPosition)
					{
					case ImmutableDictionary<TKey, TValue>.HashBucket.Enumerator.Position.BeforeFirst:
						this._currentPosition = ImmutableDictionary<TKey, TValue>.HashBucket.Enumerator.Position.First;
						return true;
					case ImmutableDictionary<TKey, TValue>.HashBucket.Enumerator.Position.First:
						if (this._bucket._additionalElements.IsEmpty)
						{
							this._currentPosition = ImmutableDictionary<TKey, TValue>.HashBucket.Enumerator.Position.End;
							return false;
						}
						this._currentPosition = ImmutableDictionary<TKey, TValue>.HashBucket.Enumerator.Position.Additional;
						this._additionalEnumerator = new ImmutableList<KeyValuePair<TKey, TValue>>.Enumerator(this._bucket._additionalElements, null, -1, -1, false);
						return this._additionalEnumerator.MoveNext();
					case ImmutableDictionary<TKey, TValue>.HashBucket.Enumerator.Position.Additional:
						return this._additionalEnumerator.MoveNext();
					case ImmutableDictionary<TKey, TValue>.HashBucket.Enumerator.Position.End:
						return false;
					default:
						throw new InvalidOperationException();
					}
				}

				// Token: 0x06000659 RID: 1625 RVA: 0x0001129A File Offset: 0x0000F49A
				public void Reset()
				{
					this._additionalEnumerator.Dispose();
					this._currentPosition = ImmutableDictionary<TKey, TValue>.HashBucket.Enumerator.Position.BeforeFirst;
				}

				// Token: 0x0600065A RID: 1626 RVA: 0x000112AE File Offset: 0x0000F4AE
				public void Dispose()
				{
					this._additionalEnumerator.Dispose();
				}

				// Token: 0x04000111 RID: 273
				private readonly ImmutableDictionary<TKey, TValue>.HashBucket _bucket;

				// Token: 0x04000112 RID: 274
				private ImmutableDictionary<TKey, TValue>.HashBucket.Enumerator.Position _currentPosition;

				// Token: 0x04000113 RID: 275
				private ImmutableList<KeyValuePair<TKey, TValue>>.Enumerator _additionalEnumerator;

				// Token: 0x02000079 RID: 121
				private enum Position
				{
					// Token: 0x0400011D RID: 285
					BeforeFirst,
					// Token: 0x0400011E RID: 286
					First,
					// Token: 0x0400011F RID: 287
					Additional,
					// Token: 0x04000120 RID: 288
					End
				}
			}
		}

		// Token: 0x02000058 RID: 88
		private readonly struct MutationInput
		{
			// Token: 0x0600047C RID: 1148 RVA: 0x0000BBC2 File Offset: 0x00009DC2
			internal MutationInput(SortedInt32KeyNode<ImmutableDictionary<TKey, TValue>.HashBucket> root, ImmutableDictionary<TKey, TValue>.Comparers comparers)
			{
				this._root = root;
				this._comparers = comparers;
			}

			// Token: 0x0600047D RID: 1149 RVA: 0x0000BBD2 File Offset: 0x00009DD2
			internal MutationInput(ImmutableDictionary<TKey, TValue> map)
			{
				this._root = map._root;
				this._comparers = map._comparers;
			}

			// Token: 0x170000CF RID: 207
			// (get) Token: 0x0600047E RID: 1150 RVA: 0x0000BBEC File Offset: 0x00009DEC
			internal SortedInt32KeyNode<ImmutableDictionary<TKey, TValue>.HashBucket> Root
			{
				get
				{
					return this._root;
				}
			}

			// Token: 0x170000D0 RID: 208
			// (get) Token: 0x0600047F RID: 1151 RVA: 0x0000BBF4 File Offset: 0x00009DF4
			internal ImmutableDictionary<TKey, TValue>.Comparers Comparers
			{
				get
				{
					return this._comparers;
				}
			}

			// Token: 0x170000D1 RID: 209
			// (get) Token: 0x06000480 RID: 1152 RVA: 0x0000BBFC File Offset: 0x00009DFC
			internal IEqualityComparer<TKey> KeyComparer
			{
				get
				{
					return this._comparers.KeyComparer;
				}
			}

			// Token: 0x170000D2 RID: 210
			// (get) Token: 0x06000481 RID: 1153 RVA: 0x0000BC09 File Offset: 0x00009E09
			internal IEqualityComparer<KeyValuePair<TKey, TValue>> KeyOnlyComparer
			{
				get
				{
					return this._comparers.KeyOnlyComparer;
				}
			}

			// Token: 0x170000D3 RID: 211
			// (get) Token: 0x06000482 RID: 1154 RVA: 0x0000BC16 File Offset: 0x00009E16
			internal IEqualityComparer<TValue> ValueComparer
			{
				get
				{
					return this._comparers.ValueComparer;
				}
			}

			// Token: 0x170000D4 RID: 212
			// (get) Token: 0x06000483 RID: 1155 RVA: 0x0000BC23 File Offset: 0x00009E23
			internal IEqualityComparer<ImmutableDictionary<TKey, TValue>.HashBucket> HashBucketComparer
			{
				get
				{
					return this._comparers.HashBucketEqualityComparer;
				}
			}

			// Token: 0x0400008A RID: 138
			private readonly SortedInt32KeyNode<ImmutableDictionary<TKey, TValue>.HashBucket> _root;

			// Token: 0x0400008B RID: 139
			private readonly ImmutableDictionary<TKey, TValue>.Comparers _comparers;
		}

		// Token: 0x02000059 RID: 89
		private readonly struct MutationResult
		{
			// Token: 0x06000484 RID: 1156 RVA: 0x0000BC30 File Offset: 0x00009E30
			internal MutationResult(ImmutableDictionary<TKey, TValue>.MutationInput unchangedInput)
			{
				this._root = unchangedInput.Root;
				this._countAdjustment = 0;
			}

			// Token: 0x06000485 RID: 1157 RVA: 0x0000BC46 File Offset: 0x00009E46
			internal MutationResult(SortedInt32KeyNode<ImmutableDictionary<TKey, TValue>.HashBucket> root, int countAdjustment)
			{
				Requires.NotNull<SortedInt32KeyNode<ImmutableDictionary<TKey, TValue>.HashBucket>>(root, "root");
				this._root = root;
				this._countAdjustment = countAdjustment;
			}

			// Token: 0x170000D5 RID: 213
			// (get) Token: 0x06000486 RID: 1158 RVA: 0x0000BC61 File Offset: 0x00009E61
			internal SortedInt32KeyNode<ImmutableDictionary<TKey, TValue>.HashBucket> Root
			{
				get
				{
					return this._root;
				}
			}

			// Token: 0x170000D6 RID: 214
			// (get) Token: 0x06000487 RID: 1159 RVA: 0x0000BC69 File Offset: 0x00009E69
			internal int CountAdjustment
			{
				get
				{
					return this._countAdjustment;
				}
			}

			// Token: 0x06000488 RID: 1160 RVA: 0x0000BC71 File Offset: 0x00009E71
			internal ImmutableDictionary<TKey, TValue> Finalize(ImmutableDictionary<TKey, TValue> priorMap)
			{
				Requires.NotNull<ImmutableDictionary<TKey, TValue>>(priorMap, "priorMap");
				return priorMap.Wrap(this.Root, priorMap._count + this.CountAdjustment);
			}

			// Token: 0x0400008C RID: 140
			private readonly SortedInt32KeyNode<ImmutableDictionary<TKey, TValue>.HashBucket> _root;

			// Token: 0x0400008D RID: 141
			private readonly int _countAdjustment;
		}

		// Token: 0x0200005A RID: 90
		internal enum KeyCollisionBehavior
		{
			// Token: 0x0400008F RID: 143
			SetValue,
			// Token: 0x04000090 RID: 144
			Skip,
			// Token: 0x04000091 RID: 145
			ThrowIfValueDifferent,
			// Token: 0x04000092 RID: 146
			ThrowAlways
		}

		// Token: 0x0200005B RID: 91
		internal enum OperationResult
		{
			// Token: 0x04000094 RID: 148
			AppliedWithoutSizeChange,
			// Token: 0x04000095 RID: 149
			SizeChanged,
			// Token: 0x04000096 RID: 150
			NoChangeRequired
		}
	}
}
