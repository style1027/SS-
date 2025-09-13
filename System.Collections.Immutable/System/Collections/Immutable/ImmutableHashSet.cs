using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Linq;

namespace System.Collections.Immutable
{
	/// <summary>Represents an immutable, unordered hash set.
	/// NuGet package: System.Collections.Immutable (about immutable collections and how to install)</summary>
	/// <typeparam name="T">The type of elements in the hash set.</typeparam>
	// Token: 0x02000019 RID: 25
	[DebuggerDisplay("Count = {Count}")]
	[DebuggerTypeProxy(typeof(ImmutableEnumerableDebuggerProxy<>))]
	public sealed class ImmutableHashSet<T> : IImmutableSet<T>, IReadOnlyCollection<!0>, IEnumerable<!0>, IEnumerable, IHashKeyCollection<T>, ICollection<!0>, ISet<T>, ICollection, IStrongEnumerable<T, ImmutableHashSet<T>.Enumerator>
	{
		// Token: 0x060000A1 RID: 161 RVA: 0x00002D7A File Offset: 0x00000F7A
		internal ImmutableHashSet(IEqualityComparer<T> equalityComparer) : this(SortedInt32KeyNode<ImmutableHashSet<T>.HashBucket>.EmptyNode, equalityComparer, 0)
		{
		}

		// Token: 0x060000A2 RID: 162 RVA: 0x00002D8C File Offset: 0x00000F8C
		private ImmutableHashSet(SortedInt32KeyNode<ImmutableHashSet<T>.HashBucket> root, IEqualityComparer<T> equalityComparer, int count)
		{
			Requires.NotNull<SortedInt32KeyNode<ImmutableHashSet<T>.HashBucket>>(root, "root");
			Requires.NotNull<IEqualityComparer<T>>(equalityComparer, "equalityComparer");
			root.Freeze(ImmutableHashSet<T>.s_FreezeBucketAction);
			this._root = root;
			this._count = count;
			this._equalityComparer = equalityComparer;
			this._hashBucketEqualityComparer = ImmutableHashSet<T>.GetHashBucketEqualityComparer(equalityComparer);
		}

		/// <summary>Retrieves an empty immutable hash set that has the same sorting and ordering semantics as this instance.</summary>
		/// <returns>An empty hash set that has the same sorting and ordering semantics as this instance.</returns>
		// Token: 0x060000A3 RID: 163 RVA: 0x00002DE1 File Offset: 0x00000FE1
		public ImmutableHashSet<T> Clear()
		{
			if (!this.IsEmpty)
			{
				return ImmutableHashSet<T>.Empty.WithComparer(this._equalityComparer);
			}
			return this;
		}

		/// <summary>Gets the number of elements in the immutable hash set.</summary>
		/// <returns>The number of elements in the hash set.</returns>
		// Token: 0x1700001D RID: 29
		// (get) Token: 0x060000A4 RID: 164 RVA: 0x00002DFD File Offset: 0x00000FFD
		public int Count
		{
			get
			{
				return this._count;
			}
		}

		/// <summary>Gets a value that indicates whether the current immutable hash set is empty.</summary>
		/// <returns>
		///   <see langword="true" /> if this instance is empty; otherwise, <see langword="false" />.</returns>
		// Token: 0x1700001E RID: 30
		// (get) Token: 0x060000A5 RID: 165 RVA: 0x00002E05 File Offset: 0x00001005
		public bool IsEmpty
		{
			get
			{
				return this.Count == 0;
			}
		}

		/// <summary>Gets the object that is used to obtain hash codes for the keys and to check the equality of values in the immutable hash set.</summary>
		/// <returns>The comparer used to obtain hash codes for the keys and check equality.</returns>
		// Token: 0x1700001F RID: 31
		// (get) Token: 0x060000A6 RID: 166 RVA: 0x00002E10 File Offset: 0x00001010
		public IEqualityComparer<T> KeyComparer
		{
			get
			{
				return this._equalityComparer;
			}
		}

		// Token: 0x060000A7 RID: 167 RVA: 0x00002E18 File Offset: 0x00001018
		[ExcludeFromCodeCoverage]
		IImmutableSet<T> IImmutableSet<!0>.Clear()
		{
			return this.Clear();
		}

		/// <summary>See <see cref="T:System.Collections.ICollection" />.</summary>
		// Token: 0x17000020 RID: 32
		// (get) Token: 0x060000A8 RID: 168 RVA: 0x00002E20 File Offset: 0x00001020
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		object ICollection.SyncRoot
		{
			get
			{
				return this;
			}
		}

		/// <summary>See the <see cref="T:System.Collections.ICollection" /> interface.</summary>
		// Token: 0x17000021 RID: 33
		// (get) Token: 0x060000A9 RID: 169 RVA: 0x00002E23 File Offset: 0x00001023
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		bool ICollection.IsSynchronized
		{
			get
			{
				return true;
			}
		}

		// Token: 0x17000022 RID: 34
		// (get) Token: 0x060000AA RID: 170 RVA: 0x00002E26 File Offset: 0x00001026
		internal IBinaryTree Root
		{
			get
			{
				return this._root;
			}
		}

		// Token: 0x17000023 RID: 35
		// (get) Token: 0x060000AB RID: 171 RVA: 0x00002E2E File Offset: 0x0000102E
		private ImmutableHashSet<T>.MutationInput Origin
		{
			get
			{
				return new ImmutableHashSet<T>.MutationInput(this);
			}
		}

		/// <summary>Creates an immutable hash set that has the same contents as this set and can be efficiently mutated across multiple operations by using standard mutable interfaces.</summary>
		/// <returns>A set with the same contents as this set that can be efficiently mutated across multiple operations by using standard mutable interfaces.</returns>
		// Token: 0x060000AC RID: 172 RVA: 0x00002E36 File Offset: 0x00001036
		public ImmutableHashSet<T>.Builder ToBuilder()
		{
			return new ImmutableHashSet<T>.Builder(this);
		}

		/// <summary>Adds the specified element to the hash set.</summary>
		/// <param name="item">The element to add to the set.</param>
		/// <returns>A hash set that contains the added value and any values previously held by the  <see cref="T:System.Collections.Immutable.ImmutableHashSet`1" /> object.</returns>
		// Token: 0x060000AD RID: 173 RVA: 0x00002E40 File Offset: 0x00001040
		public ImmutableHashSet<T> Add(T item)
		{
			return ImmutableHashSet<T>.Add(item, this.Origin).Finalize(this);
		}

		/// <summary>Removes the specified element from this immutable hash set.</summary>
		/// <param name="item">The element to remove.</param>
		/// <returns>A new set with the specified element removed, or the current set if the element cannot be found in the set.</returns>
		// Token: 0x060000AE RID: 174 RVA: 0x00002E64 File Offset: 0x00001064
		public ImmutableHashSet<T> Remove(T item)
		{
			return ImmutableHashSet<T>.Remove(item, this.Origin).Finalize(this);
		}

		/// <summary>Searches the set for a given value and returns the equal value it finds, if any.</summary>
		/// <param name="equalValue">The value to search for.</param>
		/// <param name="actualValue">The value from the set that the search found, or the original value if the search yielded no match.</param>
		/// <returns>A value indicating whether the search was successful.</returns>
		// Token: 0x060000AF RID: 175 RVA: 0x00002E88 File Offset: 0x00001088
		public bool TryGetValue(T equalValue, out T actualValue)
		{
			int hashCode = this._equalityComparer.GetHashCode(equalValue);
			ImmutableHashSet<T>.HashBucket hashBucket;
			if (this._root.TryGetValue(hashCode, out hashBucket))
			{
				return hashBucket.TryExchange(equalValue, this._equalityComparer, out actualValue);
			}
			actualValue = equalValue;
			return false;
		}

		/// <summary>Creates a new immutable hash set that contains all elements that are present in either the current set or in the specified collection.</summary>
		/// <param name="other">The collection to add elements from.</param>
		/// <returns>A new immutable hash set with the items added; or the original set if all the items were already in the set.</returns>
		// Token: 0x060000B0 RID: 176 RVA: 0x00002ECA File Offset: 0x000010CA
		public ImmutableHashSet<T> Union(IEnumerable<T> other)
		{
			Requires.NotNull<IEnumerable<T>>(other, "other");
			return this.Union(other, false);
		}

		/// <summary>Creates an immutable hash set that contains elements that exist in both this set and the specified set.</summary>
		/// <param name="other">The collection to compare to the current set.</param>
		/// <returns>A new immutable set that contains any elements that exist in both sets.</returns>
		// Token: 0x060000B1 RID: 177 RVA: 0x00002EE0 File Offset: 0x000010E0
		public ImmutableHashSet<T> Intersect(IEnumerable<T> other)
		{
			Requires.NotNull<IEnumerable<T>>(other, "other");
			return ImmutableHashSet<T>.Intersect(other, this.Origin).Finalize(this);
		}

		/// <summary>Removes the elements in the specified collection from the current immutable hash set.</summary>
		/// <param name="other">The collection of items to remove from this set.</param>
		/// <returns>A new set with the items removed; or the original set if none of the items were in the set.</returns>
		// Token: 0x060000B2 RID: 178 RVA: 0x00002F10 File Offset: 0x00001110
		public ImmutableHashSet<T> Except(IEnumerable<T> other)
		{
			Requires.NotNull<IEnumerable<T>>(other, "other");
			return ImmutableHashSet<T>.Except(other, this._equalityComparer, this._hashBucketEqualityComparer, this._root).Finalize(this);
		}

		/// <summary>Creates an immutable hash set that contains only elements that are present either in the current set or in the specified collection, but not both.</summary>
		/// <param name="other">The collection to compare to the current set.</param>
		/// <returns>A new set that contains the elements that are present only in the current set or in the specified collection, but not both.</returns>
		// Token: 0x060000B3 RID: 179 RVA: 0x00002F4C File Offset: 0x0000114C
		public ImmutableHashSet<T> SymmetricExcept(IEnumerable<T> other)
		{
			Requires.NotNull<IEnumerable<T>>(other, "other");
			return ImmutableHashSet<T>.SymmetricExcept(other, this.Origin).Finalize(this);
		}

		/// <summary>Determines whether the current immutable hash set and the specified collection contain the same elements.</summary>
		/// <param name="other">The collection to compare to the current set.</param>
		/// <returns>
		///   <see langword="true" /> if the sets are equal; otherwise, <see langword="false" />.</returns>
		// Token: 0x060000B4 RID: 180 RVA: 0x00002F79 File Offset: 0x00001179
		public bool SetEquals(IEnumerable<T> other)
		{
			Requires.NotNull<IEnumerable<T>>(other, "other");
			return this == other || ImmutableHashSet<T>.SetEquals(other, this.Origin);
		}

		/// <summary>Determines whether the current immutable hash set is a proper (strict) subset of a specified collection.</summary>
		/// <param name="other">The collection to compare to the current set.</param>
		/// <returns>
		///   <see langword="true" /> if the current set is a proper subset of the specified collection; otherwise, <see langword="false" />.</returns>
		// Token: 0x060000B5 RID: 181 RVA: 0x00002F98 File Offset: 0x00001198
		public bool IsProperSubsetOf(IEnumerable<T> other)
		{
			Requires.NotNull<IEnumerable<T>>(other, "other");
			return ImmutableHashSet<T>.IsProperSubsetOf(other, this.Origin);
		}

		/// <summary>Determines whether the current immutable hash set is a proper (strict) superset of a specified collection.</summary>
		/// <param name="other">The collection to compare to the current set.</param>
		/// <returns>
		///   <see langword="true" /> if the current set is a proper superset of the specified collection; otherwise, <see langword="false" />.</returns>
		// Token: 0x060000B6 RID: 182 RVA: 0x00002FB1 File Offset: 0x000011B1
		public bool IsProperSupersetOf(IEnumerable<T> other)
		{
			Requires.NotNull<IEnumerable<T>>(other, "other");
			return ImmutableHashSet<T>.IsProperSupersetOf(other, this.Origin);
		}

		/// <summary>Determines whether the current immutable hash set is a subset of a specified collection.</summary>
		/// <param name="other">The collection to compare to the current set.</param>
		/// <returns>
		///   <see langword="true" /> if the current set is a subset of the specified collection; otherwise, <see langword="false" />.</returns>
		// Token: 0x060000B7 RID: 183 RVA: 0x00002FCA File Offset: 0x000011CA
		public bool IsSubsetOf(IEnumerable<T> other)
		{
			Requires.NotNull<IEnumerable<T>>(other, "other");
			return ImmutableHashSet<T>.IsSubsetOf(other, this.Origin);
		}

		/// <summary>Determines whether the current immutable hash set is a superset of a specified collection.</summary>
		/// <param name="other">The collection to compare to the current set.</param>
		/// <returns>
		///   <see langword="true" /> if the current set is a superset of the specified collection; otherwise, <see langword="false" />.</returns>
		// Token: 0x060000B8 RID: 184 RVA: 0x00002FE3 File Offset: 0x000011E3
		public bool IsSupersetOf(IEnumerable<T> other)
		{
			Requires.NotNull<IEnumerable<T>>(other, "other");
			return ImmutableHashSet<T>.IsSupersetOf(other, this.Origin);
		}

		/// <summary>Determines whether the current immutable hash set overlaps with the specified collection.</summary>
		/// <param name="other">The collection to compare to the current set.</param>
		/// <returns>
		///   <see langword="true" /> if the current set and the specified collection share at least one common element; otherwise, <see langword="false" />.</returns>
		// Token: 0x060000B9 RID: 185 RVA: 0x00002FFC File Offset: 0x000011FC
		public bool Overlaps(IEnumerable<T> other)
		{
			Requires.NotNull<IEnumerable<T>>(other, "other");
			return ImmutableHashSet<T>.Overlaps(other, this.Origin);
		}

		// Token: 0x060000BA RID: 186 RVA: 0x00003015 File Offset: 0x00001215
		[ExcludeFromCodeCoverage]
		IImmutableSet<T> IImmutableSet<!0>.Add(T item)
		{
			return this.Add(item);
		}

		// Token: 0x060000BB RID: 187 RVA: 0x0000301E File Offset: 0x0000121E
		[ExcludeFromCodeCoverage]
		IImmutableSet<T> IImmutableSet<!0>.Remove(T item)
		{
			return this.Remove(item);
		}

		// Token: 0x060000BC RID: 188 RVA: 0x00003027 File Offset: 0x00001227
		[ExcludeFromCodeCoverage]
		IImmutableSet<T> IImmutableSet<!0>.Union(IEnumerable<T> other)
		{
			return this.Union(other);
		}

		// Token: 0x060000BD RID: 189 RVA: 0x00003030 File Offset: 0x00001230
		[ExcludeFromCodeCoverage]
		IImmutableSet<T> IImmutableSet<!0>.Intersect(IEnumerable<T> other)
		{
			return this.Intersect(other);
		}

		// Token: 0x060000BE RID: 190 RVA: 0x00003039 File Offset: 0x00001239
		[ExcludeFromCodeCoverage]
		IImmutableSet<T> IImmutableSet<!0>.Except(IEnumerable<T> other)
		{
			return this.Except(other);
		}

		// Token: 0x060000BF RID: 191 RVA: 0x00003042 File Offset: 0x00001242
		[ExcludeFromCodeCoverage]
		IImmutableSet<T> IImmutableSet<!0>.SymmetricExcept(IEnumerable<T> other)
		{
			return this.SymmetricExcept(other);
		}

		/// <summary>Determines whether this immutable hash set contains the specified element.</summary>
		/// <param name="item">The object to locate in the immutable hash set.</param>
		/// <returns>
		///   <see langword="true" /> if <paramref name="item" /> is found in the <see cref="T:System.Collections.Immutable.ImmutableHashSet`1" />; otherwise, <see langword="false" />.</returns>
		// Token: 0x060000C0 RID: 192 RVA: 0x0000304B File Offset: 0x0000124B
		public bool Contains(T item)
		{
			return ImmutableHashSet<T>.Contains(item, this.Origin);
		}

		/// <summary>Gets an instance of the immutable hash set that uses the specified equality comparer for its search methods.</summary>
		/// <param name="equalityComparer">The equality comparer to use.</param>
		/// <returns>An instance of this immutable hash set that uses the given comparer.</returns>
		// Token: 0x060000C1 RID: 193 RVA: 0x0000305C File Offset: 0x0000125C
		public ImmutableHashSet<T> WithComparer(IEqualityComparer<T> equalityComparer)
		{
			if (equalityComparer == null)
			{
				equalityComparer = EqualityComparer<T>.Default;
			}
			if (equalityComparer == this._equalityComparer)
			{
				return this;
			}
			ImmutableHashSet<T> immutableHashSet = new ImmutableHashSet<T>(equalityComparer);
			return immutableHashSet.Union(this, true);
		}

		// Token: 0x060000C2 RID: 194 RVA: 0x0000308F File Offset: 0x0000128F
		bool ISet<!0>.Add(T item)
		{
			throw new NotSupportedException();
		}

		// Token: 0x060000C3 RID: 195 RVA: 0x00003096 File Offset: 0x00001296
		void ISet<!0>.ExceptWith(IEnumerable<T> other)
		{
			throw new NotSupportedException();
		}

		// Token: 0x060000C4 RID: 196 RVA: 0x0000309D File Offset: 0x0000129D
		void ISet<!0>.IntersectWith(IEnumerable<T> other)
		{
			throw new NotSupportedException();
		}

		// Token: 0x060000C5 RID: 197 RVA: 0x000030A4 File Offset: 0x000012A4
		void ISet<!0>.SymmetricExceptWith(IEnumerable<T> other)
		{
			throw new NotSupportedException();
		}

		// Token: 0x060000C6 RID: 198 RVA: 0x000030AB File Offset: 0x000012AB
		void ISet<!0>.UnionWith(IEnumerable<T> other)
		{
			throw new NotSupportedException();
		}

		// Token: 0x17000024 RID: 36
		// (get) Token: 0x060000C7 RID: 199 RVA: 0x000030B2 File Offset: 0x000012B2
		bool ICollection<!0>.IsReadOnly
		{
			get
			{
				return true;
			}
		}

		// Token: 0x060000C8 RID: 200 RVA: 0x000030B8 File Offset: 0x000012B8
		void ICollection<!0>.CopyTo(T[] array, int arrayIndex)
		{
			Requires.NotNull<T[]>(array, "array");
			Requires.Range(arrayIndex >= 0, "arrayIndex", null);
			Requires.Range(array.Length >= arrayIndex + this.Count, "arrayIndex", null);
			foreach (T t in this)
			{
				array[arrayIndex++] = t;
			}
		}

		// Token: 0x060000C9 RID: 201 RVA: 0x00003144 File Offset: 0x00001344
		void ICollection<!0>.Add(T item)
		{
			throw new NotSupportedException();
		}

		// Token: 0x060000CA RID: 202 RVA: 0x0000314B File Offset: 0x0000134B
		void ICollection<!0>.Clear()
		{
			throw new NotSupportedException();
		}

		// Token: 0x060000CB RID: 203 RVA: 0x00003152 File Offset: 0x00001352
		bool ICollection<!0>.Remove(T item)
		{
			throw new NotSupportedException();
		}

		/// <summary>Copies the elements of the set to an array, starting at a particular index.</summary>
		/// <param name="array">The one-dimensional array that is the destination of the elements copied from the set. The array must have zero-based indexing.</param>
		/// <param name="arrayIndex">The zero-based index in <paramref name="array" /> at which copying begins.</param>
		// Token: 0x060000CC RID: 204 RVA: 0x0000315C File Offset: 0x0000135C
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

		/// <summary>Returns an enumerator that iterates through the collection.</summary>
		/// <returns>An enumerator that can be used to iterate through the collection.</returns>
		// Token: 0x060000CD RID: 205 RVA: 0x000031F0 File Offset: 0x000013F0
		public ImmutableHashSet<T>.Enumerator GetEnumerator()
		{
			return new ImmutableHashSet<T>.Enumerator(this._root, null);
		}

		// Token: 0x060000CE RID: 206 RVA: 0x00003200 File Offset: 0x00001400
		IEnumerator<T> IEnumerable<!0>.GetEnumerator()
		{
			if (!this.IsEmpty)
			{
				return this.GetEnumerator();
			}
			return Enumerable.Empty<T>().GetEnumerator();
		}

		/// <summary>Returns an enumerator that iterates through a set.</summary>
		/// <returns>An enumerator that can be used to iterate through the set.</returns>
		// Token: 0x060000CF RID: 207 RVA: 0x0000322D File Offset: 0x0000142D
		IEnumerator IEnumerable.GetEnumerator()
		{
			return this.GetEnumerator();
		}

		// Token: 0x060000D0 RID: 208 RVA: 0x0000323C File Offset: 0x0000143C
		private static bool IsSupersetOf(IEnumerable<T> other, ImmutableHashSet<T>.MutationInput origin)
		{
			Requires.NotNull<IEnumerable<T>>(other, "other");
			foreach (T item in other.GetEnumerableDisposable<T, ImmutableHashSet<T>.Enumerator>())
			{
				if (!ImmutableHashSet<T>.Contains(item, origin))
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x060000D1 RID: 209 RVA: 0x000032A8 File Offset: 0x000014A8
		private static ImmutableHashSet<T>.MutationResult Add(T item, ImmutableHashSet<T>.MutationInput origin)
		{
			int hashCode = origin.EqualityComparer.GetHashCode(item);
			ImmutableHashSet<T>.OperationResult operationResult;
			ImmutableHashSet<T>.HashBucket newBucket = origin.Root.GetValueOrDefault(hashCode).Add(item, origin.EqualityComparer, out operationResult);
			if (operationResult == ImmutableHashSet<T>.OperationResult.NoChangeRequired)
			{
				return new ImmutableHashSet<T>.MutationResult(origin.Root, 0, ImmutableHashSet<T>.CountType.Adjustment);
			}
			SortedInt32KeyNode<ImmutableHashSet<T>.HashBucket> root = ImmutableHashSet<T>.UpdateRoot(origin.Root, hashCode, origin.HashBucketEqualityComparer, newBucket);
			return new ImmutableHashSet<T>.MutationResult(root, 1, ImmutableHashSet<T>.CountType.Adjustment);
		}

		// Token: 0x060000D2 RID: 210 RVA: 0x00003318 File Offset: 0x00001518
		private static ImmutableHashSet<T>.MutationResult Remove(T item, ImmutableHashSet<T>.MutationInput origin)
		{
			ImmutableHashSet<T>.OperationResult operationResult = ImmutableHashSet<T>.OperationResult.NoChangeRequired;
			int hashCode = origin.EqualityComparer.GetHashCode(item);
			SortedInt32KeyNode<ImmutableHashSet<T>.HashBucket> root = origin.Root;
			ImmutableHashSet<T>.HashBucket hashBucket;
			if (origin.Root.TryGetValue(hashCode, out hashBucket))
			{
				ImmutableHashSet<T>.HashBucket newBucket = hashBucket.Remove(item, origin.EqualityComparer, out operationResult);
				if (operationResult == ImmutableHashSet<T>.OperationResult.NoChangeRequired)
				{
					return new ImmutableHashSet<T>.MutationResult(origin.Root, 0, ImmutableHashSet<T>.CountType.Adjustment);
				}
				root = ImmutableHashSet<T>.UpdateRoot(origin.Root, hashCode, origin.HashBucketEqualityComparer, newBucket);
			}
			return new ImmutableHashSet<T>.MutationResult(root, (operationResult == ImmutableHashSet<T>.OperationResult.SizeChanged) ? -1 : 0, ImmutableHashSet<T>.CountType.Adjustment);
		}

		// Token: 0x060000D3 RID: 211 RVA: 0x0000339C File Offset: 0x0000159C
		private static bool Contains(T item, ImmutableHashSet<T>.MutationInput origin)
		{
			int hashCode = origin.EqualityComparer.GetHashCode(item);
			ImmutableHashSet<T>.HashBucket hashBucket;
			return origin.Root.TryGetValue(hashCode, out hashBucket) && hashBucket.Contains(item, origin.EqualityComparer);
		}

		// Token: 0x060000D4 RID: 212 RVA: 0x000033DC File Offset: 0x000015DC
		private static ImmutableHashSet<T>.MutationResult Union(IEnumerable<T> other, ImmutableHashSet<T>.MutationInput origin)
		{
			Requires.NotNull<IEnumerable<T>>(other, "other");
			int num = 0;
			SortedInt32KeyNode<ImmutableHashSet<T>.HashBucket> sortedInt32KeyNode = origin.Root;
			foreach (T t in other.GetEnumerableDisposable<T, ImmutableHashSet<T>.Enumerator>())
			{
				int hashCode = origin.EqualityComparer.GetHashCode(t);
				ImmutableHashSet<T>.OperationResult operationResult;
				ImmutableHashSet<T>.HashBucket newBucket = sortedInt32KeyNode.GetValueOrDefault(hashCode).Add(t, origin.EqualityComparer, out operationResult);
				if (operationResult == ImmutableHashSet<T>.OperationResult.SizeChanged)
				{
					sortedInt32KeyNode = ImmutableHashSet<T>.UpdateRoot(sortedInt32KeyNode, hashCode, origin.HashBucketEqualityComparer, newBucket);
					num++;
				}
			}
			return new ImmutableHashSet<T>.MutationResult(sortedInt32KeyNode, num, ImmutableHashSet<T>.CountType.Adjustment);
		}

		// Token: 0x060000D5 RID: 213 RVA: 0x00003494 File Offset: 0x00001694
		private static bool Overlaps(IEnumerable<T> other, ImmutableHashSet<T>.MutationInput origin)
		{
			Requires.NotNull<IEnumerable<T>>(other, "other");
			if (origin.Root.IsEmpty)
			{
				return false;
			}
			foreach (T item in other.GetEnumerableDisposable<T, ImmutableHashSet<T>.Enumerator>())
			{
				if (ImmutableHashSet<T>.Contains(item, origin))
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x060000D6 RID: 214 RVA: 0x00003510 File Offset: 0x00001710
		private static bool SetEquals(IEnumerable<T> other, ImmutableHashSet<T>.MutationInput origin)
		{
			Requires.NotNull<IEnumerable<T>>(other, "other");
			HashSet<T> hashSet = new HashSet<T>(other, origin.EqualityComparer);
			if (origin.Count != hashSet.Count)
			{
				return false;
			}
			foreach (T item in hashSet)
			{
				if (!ImmutableHashSet<T>.Contains(item, origin))
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x060000D7 RID: 215 RVA: 0x00003594 File Offset: 0x00001794
		private static SortedInt32KeyNode<ImmutableHashSet<T>.HashBucket> UpdateRoot(SortedInt32KeyNode<ImmutableHashSet<T>.HashBucket> root, int hashCode, IEqualityComparer<ImmutableHashSet<T>.HashBucket> hashBucketEqualityComparer, ImmutableHashSet<T>.HashBucket newBucket)
		{
			bool flag;
			if (newBucket.IsEmpty)
			{
				return root.Remove(hashCode, out flag);
			}
			bool flag2;
			return root.SetItem(hashCode, newBucket, hashBucketEqualityComparer, out flag2, out flag);
		}

		// Token: 0x060000D8 RID: 216 RVA: 0x000035C4 File Offset: 0x000017C4
		private static ImmutableHashSet<T>.MutationResult Intersect(IEnumerable<T> other, ImmutableHashSet<T>.MutationInput origin)
		{
			Requires.NotNull<IEnumerable<T>>(other, "other");
			SortedInt32KeyNode<ImmutableHashSet<T>.HashBucket> root = SortedInt32KeyNode<ImmutableHashSet<T>.HashBucket>.EmptyNode;
			int num = 0;
			foreach (T item in other.GetEnumerableDisposable<T, ImmutableHashSet<T>.Enumerator>())
			{
				if (ImmutableHashSet<T>.Contains(item, origin))
				{
					ImmutableHashSet<T>.MutationResult mutationResult = ImmutableHashSet<T>.Add(item, new ImmutableHashSet<T>.MutationInput(root, origin.EqualityComparer, origin.HashBucketEqualityComparer, num));
					root = mutationResult.Root;
					num += mutationResult.Count;
				}
			}
			return new ImmutableHashSet<T>.MutationResult(root, num, ImmutableHashSet<T>.CountType.FinalValue);
		}

		// Token: 0x060000D9 RID: 217 RVA: 0x0000366C File Offset: 0x0000186C
		private static ImmutableHashSet<T>.MutationResult Except(IEnumerable<T> other, IEqualityComparer<T> equalityComparer, IEqualityComparer<ImmutableHashSet<T>.HashBucket> hashBucketEqualityComparer, SortedInt32KeyNode<ImmutableHashSet<T>.HashBucket> root)
		{
			Requires.NotNull<IEnumerable<T>>(other, "other");
			Requires.NotNull<IEqualityComparer<T>>(equalityComparer, "equalityComparer");
			Requires.NotNull<SortedInt32KeyNode<ImmutableHashSet<T>.HashBucket>>(root, "root");
			int num = 0;
			SortedInt32KeyNode<ImmutableHashSet<T>.HashBucket> sortedInt32KeyNode = root;
			foreach (T t in other.GetEnumerableDisposable<T, ImmutableHashSet<T>.Enumerator>())
			{
				int hashCode = equalityComparer.GetHashCode(t);
				ImmutableHashSet<T>.HashBucket hashBucket;
				if (sortedInt32KeyNode.TryGetValue(hashCode, out hashBucket))
				{
					ImmutableHashSet<T>.OperationResult operationResult;
					ImmutableHashSet<T>.HashBucket newBucket = hashBucket.Remove(t, equalityComparer, out operationResult);
					if (operationResult == ImmutableHashSet<T>.OperationResult.SizeChanged)
					{
						num--;
						sortedInt32KeyNode = ImmutableHashSet<T>.UpdateRoot(sortedInt32KeyNode, hashCode, hashBucketEqualityComparer, newBucket);
					}
				}
			}
			return new ImmutableHashSet<T>.MutationResult(sortedInt32KeyNode, num, ImmutableHashSet<T>.CountType.Adjustment);
		}

		// Token: 0x060000DA RID: 218 RVA: 0x00003724 File Offset: 0x00001924
		private static ImmutableHashSet<T>.MutationResult SymmetricExcept(IEnumerable<T> other, ImmutableHashSet<T>.MutationInput origin)
		{
			Requires.NotNull<IEnumerable<T>>(other, "other");
			ImmutableHashSet<T> immutableHashSet = ImmutableHashSet.CreateRange<T>(origin.EqualityComparer, other);
			int num = 0;
			SortedInt32KeyNode<ImmutableHashSet<T>.HashBucket> root = SortedInt32KeyNode<ImmutableHashSet<T>.HashBucket>.EmptyNode;
			foreach (T item in new ImmutableHashSet<T>.NodeEnumerable(origin.Root))
			{
				if (!immutableHashSet.Contains(item))
				{
					ImmutableHashSet<T>.MutationResult mutationResult = ImmutableHashSet<T>.Add(item, new ImmutableHashSet<T>.MutationInput(root, origin.EqualityComparer, origin.HashBucketEqualityComparer, num));
					root = mutationResult.Root;
					num += mutationResult.Count;
				}
			}
			foreach (T item2 in immutableHashSet)
			{
				if (!ImmutableHashSet<T>.Contains(item2, origin))
				{
					ImmutableHashSet<T>.MutationResult mutationResult2 = ImmutableHashSet<T>.Add(item2, new ImmutableHashSet<T>.MutationInput(root, origin.EqualityComparer, origin.HashBucketEqualityComparer, num));
					root = mutationResult2.Root;
					num += mutationResult2.Count;
				}
			}
			return new ImmutableHashSet<T>.MutationResult(root, num, ImmutableHashSet<T>.CountType.FinalValue);
		}

		// Token: 0x060000DB RID: 219 RVA: 0x00003850 File Offset: 0x00001A50
		private static bool IsProperSubsetOf(IEnumerable<T> other, ImmutableHashSet<T>.MutationInput origin)
		{
			Requires.NotNull<IEnumerable<T>>(other, "other");
			if (origin.Root.IsEmpty)
			{
				return other.Any<T>();
			}
			HashSet<T> hashSet = new HashSet<T>(other, origin.EqualityComparer);
			if (origin.Count >= hashSet.Count)
			{
				return false;
			}
			int num = 0;
			bool flag = false;
			foreach (T item in hashSet)
			{
				if (ImmutableHashSet<T>.Contains(item, origin))
				{
					num++;
				}
				else
				{
					flag = true;
				}
				if (num == origin.Count && flag)
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x060000DC RID: 220 RVA: 0x00003904 File Offset: 0x00001B04
		private static bool IsProperSupersetOf(IEnumerable<T> other, ImmutableHashSet<T>.MutationInput origin)
		{
			Requires.NotNull<IEnumerable<T>>(other, "other");
			if (origin.Root.IsEmpty)
			{
				return false;
			}
			int num = 0;
			foreach (T item in other.GetEnumerableDisposable<T, ImmutableHashSet<T>.Enumerator>())
			{
				num++;
				if (!ImmutableHashSet<T>.Contains(item, origin))
				{
					return false;
				}
			}
			return origin.Count > num;
		}

		// Token: 0x060000DD RID: 221 RVA: 0x00003990 File Offset: 0x00001B90
		private static bool IsSubsetOf(IEnumerable<T> other, ImmutableHashSet<T>.MutationInput origin)
		{
			Requires.NotNull<IEnumerable<T>>(other, "other");
			if (origin.Root.IsEmpty)
			{
				return true;
			}
			HashSet<T> hashSet = new HashSet<T>(other, origin.EqualityComparer);
			int num = 0;
			foreach (T item in hashSet)
			{
				if (ImmutableHashSet<T>.Contains(item, origin))
				{
					num++;
				}
			}
			return num == origin.Count;
		}

		// Token: 0x060000DE RID: 222 RVA: 0x00003A1C File Offset: 0x00001C1C
		private static ImmutableHashSet<T> Wrap(SortedInt32KeyNode<ImmutableHashSet<T>.HashBucket> root, IEqualityComparer<T> equalityComparer, int count)
		{
			Requires.NotNull<SortedInt32KeyNode<ImmutableHashSet<T>.HashBucket>>(root, "root");
			Requires.NotNull<IEqualityComparer<T>>(equalityComparer, "equalityComparer");
			Requires.Range(count >= 0, "count", null);
			return new ImmutableHashSet<T>(root, equalityComparer, count);
		}

		// Token: 0x060000DF RID: 223 RVA: 0x00003A4E File Offset: 0x00001C4E
		private static IEqualityComparer<ImmutableHashSet<T>.HashBucket> GetHashBucketEqualityComparer(IEqualityComparer<T> valueComparer)
		{
			if (!ImmutableExtensions.IsValueType<T>())
			{
				return ImmutableHashSet<T>.HashBucketByRefEqualityComparer.DefaultInstance;
			}
			if (valueComparer == EqualityComparer<T>.Default)
			{
				return ImmutableHashSet<T>.HashBucketByValueEqualityComparer.DefaultInstance;
			}
			return new ImmutableHashSet<T>.HashBucketByValueEqualityComparer(valueComparer);
		}

		// Token: 0x060000E0 RID: 224 RVA: 0x00003A71 File Offset: 0x00001C71
		private ImmutableHashSet<T> Wrap(SortedInt32KeyNode<ImmutableHashSet<T>.HashBucket> root, int adjustedCountIfDifferentRoot)
		{
			if (root == this._root)
			{
				return this;
			}
			return new ImmutableHashSet<T>(root, this._equalityComparer, adjustedCountIfDifferentRoot);
		}

		// Token: 0x060000E1 RID: 225 RVA: 0x00003A8C File Offset: 0x00001C8C
		private ImmutableHashSet<T> Union(IEnumerable<T> items, bool avoidWithComparer)
		{
			Requires.NotNull<IEnumerable<T>>(items, "items");
			if (this.IsEmpty && !avoidWithComparer)
			{
				ImmutableHashSet<T> immutableHashSet = items as ImmutableHashSet<T>;
				if (immutableHashSet != null)
				{
					return immutableHashSet.WithComparer(this.KeyComparer);
				}
			}
			return ImmutableHashSet<T>.Union(items, this.Origin).Finalize(this);
		}

		/// <summary>Gets an immutable hash set for this type that uses the default <see cref="T:System.Collections.Generic.IEqualityComparer`1" />.</summary>
		// Token: 0x0400000B RID: 11
		public static readonly ImmutableHashSet<T> Empty = new ImmutableHashSet<T>(SortedInt32KeyNode<ImmutableHashSet<T>.HashBucket>.EmptyNode, EqualityComparer<T>.Default, 0);

		// Token: 0x0400000C RID: 12
		private static readonly Action<KeyValuePair<int, ImmutableHashSet<T>.HashBucket>> s_FreezeBucketAction = delegate(KeyValuePair<int, ImmutableHashSet<T>.HashBucket> kv)
		{
			kv.Value.Freeze();
		};

		// Token: 0x0400000D RID: 13
		private readonly IEqualityComparer<T> _equalityComparer;

		// Token: 0x0400000E RID: 14
		private readonly int _count;

		// Token: 0x0400000F RID: 15
		private readonly SortedInt32KeyNode<ImmutableHashSet<T>.HashBucket> _root;

		// Token: 0x04000010 RID: 16
		private readonly IEqualityComparer<ImmutableHashSet<T>.HashBucket> _hashBucketEqualityComparer;

		// Token: 0x02000043 RID: 67
		private class HashBucketByValueEqualityComparer : IEqualityComparer<ImmutableHashSet<T>.HashBucket>
		{
			// Token: 0x1700009A RID: 154
			// (get) Token: 0x06000399 RID: 921 RVA: 0x00009A4F File Offset: 0x00007C4F
			internal static IEqualityComparer<ImmutableHashSet<T>.HashBucket> DefaultInstance
			{
				get
				{
					return ImmutableHashSet<T>.HashBucketByValueEqualityComparer.s_defaultInstance;
				}
			}

			// Token: 0x0600039A RID: 922 RVA: 0x00009A56 File Offset: 0x00007C56
			internal HashBucketByValueEqualityComparer(IEqualityComparer<T> valueComparer)
			{
				Requires.NotNull<IEqualityComparer<T>>(valueComparer, "valueComparer");
				this._valueComparer = valueComparer;
			}

			// Token: 0x0600039B RID: 923 RVA: 0x00009A70 File Offset: 0x00007C70
			public bool Equals(ImmutableHashSet<T>.HashBucket x, ImmutableHashSet<T>.HashBucket y)
			{
				return x.EqualsByValue(y, this._valueComparer);
			}

			// Token: 0x0600039C RID: 924 RVA: 0x00009A80 File Offset: 0x00007C80
			public int GetHashCode(ImmutableHashSet<T>.HashBucket obj)
			{
				throw new NotSupportedException();
			}

			// Token: 0x04000050 RID: 80
			private static readonly IEqualityComparer<ImmutableHashSet<T>.HashBucket> s_defaultInstance = new ImmutableHashSet<T>.HashBucketByValueEqualityComparer(EqualityComparer<T>.Default);

			// Token: 0x04000051 RID: 81
			private readonly IEqualityComparer<T> _valueComparer;
		}

		// Token: 0x02000044 RID: 68
		private class HashBucketByRefEqualityComparer : IEqualityComparer<ImmutableHashSet<T>.HashBucket>
		{
			// Token: 0x1700009B RID: 155
			// (get) Token: 0x0600039E RID: 926 RVA: 0x00009A98 File Offset: 0x00007C98
			internal static IEqualityComparer<ImmutableHashSet<T>.HashBucket> DefaultInstance
			{
				get
				{
					return ImmutableHashSet<T>.HashBucketByRefEqualityComparer.s_defaultInstance;
				}
			}

			// Token: 0x0600039F RID: 927 RVA: 0x00009A9F File Offset: 0x00007C9F
			private HashBucketByRefEqualityComparer()
			{
			}

			// Token: 0x060003A0 RID: 928 RVA: 0x00009AA7 File Offset: 0x00007CA7
			public bool Equals(ImmutableHashSet<T>.HashBucket x, ImmutableHashSet<T>.HashBucket y)
			{
				return x.EqualsByRef(y);
			}

			// Token: 0x060003A1 RID: 929 RVA: 0x00009AB1 File Offset: 0x00007CB1
			public int GetHashCode(ImmutableHashSet<T>.HashBucket obj)
			{
				throw new NotSupportedException();
			}

			// Token: 0x04000052 RID: 82
			private static readonly IEqualityComparer<ImmutableHashSet<T>.HashBucket> s_defaultInstance = new ImmutableHashSet<T>.HashBucketByRefEqualityComparer();
		}

		/// <summary>Represents a hash set that mutates with little or no memory allocations and that can produce or build on immutable hash set instances very efficiently.
		/// NuGet package: System.Collections.Immutable (about immutable collections and how to install)</summary>
		/// <typeparam name="T" />
		// Token: 0x02000045 RID: 69
		[DebuggerDisplay("Count = {Count}")]
		public sealed class Builder : IReadOnlyCollection<!0>, IEnumerable<!0>, IEnumerable, ISet<!0>, ICollection<!0>
		{
			// Token: 0x060003A3 RID: 931 RVA: 0x00009AC4 File Offset: 0x00007CC4
			internal Builder(ImmutableHashSet<T> set)
			{
				Requires.NotNull<ImmutableHashSet<T>>(set, "set");
				this._root = set._root;
				this._count = set._count;
				this._equalityComparer = set._equalityComparer;
				this._hashBucketEqualityComparer = set._hashBucketEqualityComparer;
				this._immutable = set;
			}

			/// <summary>Gets the number of elements contained in the immutable hash set.</summary>
			/// <returns>The number of elements contained in the immutable hash set.</returns>
			// Token: 0x1700009C RID: 156
			// (get) Token: 0x060003A4 RID: 932 RVA: 0x00009B24 File Offset: 0x00007D24
			public int Count
			{
				get
				{
					return this._count;
				}
			}

			// Token: 0x1700009D RID: 157
			// (get) Token: 0x060003A5 RID: 933 RVA: 0x00009B2C File Offset: 0x00007D2C
			bool ICollection<!0>.IsReadOnly
			{
				get
				{
					return false;
				}
			}

			/// <summary>Gets or sets the key comparer.</summary>
			/// <returns>The key comparer.</returns>
			// Token: 0x1700009E RID: 158
			// (get) Token: 0x060003A6 RID: 934 RVA: 0x00009B2F File Offset: 0x00007D2F
			// (set) Token: 0x060003A7 RID: 935 RVA: 0x00009B38 File Offset: 0x00007D38
			public IEqualityComparer<T> KeyComparer
			{
				get
				{
					return this._equalityComparer;
				}
				set
				{
					Requires.NotNull<IEqualityComparer<T>>(value, "value");
					if (value != this._equalityComparer)
					{
						ImmutableHashSet<T>.MutationResult mutationResult = ImmutableHashSet<T>.Union(this, new ImmutableHashSet<T>.MutationInput(SortedInt32KeyNode<ImmutableHashSet<T>.HashBucket>.EmptyNode, value, this._hashBucketEqualityComparer, 0));
						this._immutable = null;
						this._equalityComparer = value;
						this.Root = mutationResult.Root;
						this._count = mutationResult.Count;
					}
				}
			}

			// Token: 0x1700009F RID: 159
			// (get) Token: 0x060003A8 RID: 936 RVA: 0x00009B9A File Offset: 0x00007D9A
			internal int Version
			{
				get
				{
					return this._version;
				}
			}

			// Token: 0x170000A0 RID: 160
			// (get) Token: 0x060003A9 RID: 937 RVA: 0x00009BA2 File Offset: 0x00007DA2
			private ImmutableHashSet<T>.MutationInput Origin
			{
				get
				{
					return new ImmutableHashSet<T>.MutationInput(this.Root, this._equalityComparer, this._hashBucketEqualityComparer, this._count);
				}
			}

			// Token: 0x170000A1 RID: 161
			// (get) Token: 0x060003AA RID: 938 RVA: 0x00009BC1 File Offset: 0x00007DC1
			// (set) Token: 0x060003AB RID: 939 RVA: 0x00009BC9 File Offset: 0x00007DC9
			private SortedInt32KeyNode<ImmutableHashSet<T>.HashBucket> Root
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

			/// <summary>Returns an enumerator that iterates through the immutable hash set.</summary>
			/// <returns>An enumerator that can be used to iterate through the set.</returns>
			// Token: 0x060003AC RID: 940 RVA: 0x00009BF0 File Offset: 0x00007DF0
			public ImmutableHashSet<T>.Enumerator GetEnumerator()
			{
				return new ImmutableHashSet<T>.Enumerator(this._root, this);
			}

			/// <summary>Creates an immutable hash set based on the contents of this instance.</summary>
			/// <returns>An immutable set.</returns>
			// Token: 0x060003AD RID: 941 RVA: 0x00009BFE File Offset: 0x00007DFE
			public ImmutableHashSet<T> ToImmutable()
			{
				if (this._immutable == null)
				{
					this._immutable = ImmutableHashSet<T>.Wrap(this._root, this._equalityComparer, this._count);
				}
				return this._immutable;
			}

			/// <summary>Adds the specified item to the immutable hash set.</summary>
			/// <param name="item">The item to add.</param>
			/// <returns>
			///   <see langword="true" /> if the item did not already belong to the collection; otherwise, <see langword="false" />.</returns>
			// Token: 0x060003AE RID: 942 RVA: 0x00009C2C File Offset: 0x00007E2C
			public bool Add(T item)
			{
				ImmutableHashSet<T>.MutationResult result = ImmutableHashSet<T>.Add(item, this.Origin);
				this.Apply(result);
				return result.Count != 0;
			}

			/// <summary>Removes the first occurrence of a specific object from the immutable hash set.</summary>
			/// <param name="item">The object to remove from the set.</param>
			/// <returns>
			///   <see langword="true" /> if <paramref name="item" /> was successfully removed from the set ; otherwise, <see langword="false" />. This method also returns <see langword="false" /> if <paramref name="item" /> is not found in the original set.</returns>
			/// <exception cref="T:System.NotSupportedException">The set is read-only.</exception>
			// Token: 0x060003AF RID: 943 RVA: 0x00009C58 File Offset: 0x00007E58
			public bool Remove(T item)
			{
				ImmutableHashSet<T>.MutationResult result = ImmutableHashSet<T>.Remove(item, this.Origin);
				this.Apply(result);
				return result.Count != 0;
			}

			/// <summary>Determines whether the immutable hash set contains a specific value.</summary>
			/// <param name="item">The object to locate in the hash set.</param>
			/// <returns>
			///   <see langword="true" /> if <paramref name="item" /> is found in the hash set ; otherwise, <see langword="false" />.</returns>
			// Token: 0x060003B0 RID: 944 RVA: 0x00009C83 File Offset: 0x00007E83
			public bool Contains(T item)
			{
				return ImmutableHashSet<T>.Contains(item, this.Origin);
			}

			/// <summary>Removes all items from the immutable hash set.</summary>
			/// <exception cref="T:System.NotSupportedException">The hash set is read-only.</exception>
			// Token: 0x060003B1 RID: 945 RVA: 0x00009C91 File Offset: 0x00007E91
			public void Clear()
			{
				this._count = 0;
				this.Root = SortedInt32KeyNode<ImmutableHashSet<T>.HashBucket>.EmptyNode;
			}

			/// <summary>Removes all elements in the specified collection from the current hash set.</summary>
			/// <param name="other">The collection of items to remove from the set.</param>
			// Token: 0x060003B2 RID: 946 RVA: 0x00009CA8 File Offset: 0x00007EA8
			public void ExceptWith(IEnumerable<T> other)
			{
				ImmutableHashSet<T>.MutationResult result = ImmutableHashSet<T>.Except(other, this._equalityComparer, this._hashBucketEqualityComparer, this._root);
				this.Apply(result);
			}

			/// <summary>Modifies the current set so that it contains only elements that are also in a specified collection.</summary>
			/// <param name="other">The collection to compare to the current set.</param>
			// Token: 0x060003B3 RID: 947 RVA: 0x00009CD8 File Offset: 0x00007ED8
			public void IntersectWith(IEnumerable<T> other)
			{
				ImmutableHashSet<T>.MutationResult result = ImmutableHashSet<T>.Intersect(other, this.Origin);
				this.Apply(result);
			}

			/// <summary>Determines whether the current set is a proper (strict) subset of a specified collection.</summary>
			/// <param name="other">The collection to compare to the current set.</param>
			/// <returns>
			///   <see langword="true" /> if the current set is a proper subset of <paramref name="other" />; otherwise, <see langword="false" />.</returns>
			// Token: 0x060003B4 RID: 948 RVA: 0x00009CF9 File Offset: 0x00007EF9
			public bool IsProperSubsetOf(IEnumerable<T> other)
			{
				return ImmutableHashSet<T>.IsProperSubsetOf(other, this.Origin);
			}

			/// <summary>Determines whether the current set is a proper (strict) superset of a specified collection.</summary>
			/// <param name="other">The collection to compare to the current set.</param>
			/// <returns>
			///   <see langword="true" /> if the current set is a proper superset of <paramref name="other" />; otherwise, <see langword="false" />.</returns>
			// Token: 0x060003B5 RID: 949 RVA: 0x00009D07 File Offset: 0x00007F07
			public bool IsProperSupersetOf(IEnumerable<T> other)
			{
				return ImmutableHashSet<T>.IsProperSupersetOf(other, this.Origin);
			}

			/// <summary>Determines whether the current set is a subset of a specified collection.</summary>
			/// <param name="other">The collection to compare to the current set.</param>
			/// <returns>
			///   <see langword="true" /> if the current set is a subset of <paramref name="other" />; otherwise, <see langword="false" />.</returns>
			// Token: 0x060003B6 RID: 950 RVA: 0x00009D15 File Offset: 0x00007F15
			public bool IsSubsetOf(IEnumerable<T> other)
			{
				return ImmutableHashSet<T>.IsSubsetOf(other, this.Origin);
			}

			/// <summary>Determines whether the current set is a superset of a specified collection.</summary>
			/// <param name="other">The collection to compare to the current set.</param>
			/// <returns>
			///   <see langword="true" /> if the current set is a superset of <paramref name="other" />; otherwise, <see langword="false" />.</returns>
			// Token: 0x060003B7 RID: 951 RVA: 0x00009D23 File Offset: 0x00007F23
			public bool IsSupersetOf(IEnumerable<T> other)
			{
				return ImmutableHashSet<T>.IsSupersetOf(other, this.Origin);
			}

			/// <summary>Determines whether the current set overlaps with the specified collection.</summary>
			/// <param name="other">The collection to compare to the current set.</param>
			/// <returns>
			///   <see langword="true" /> if the current set and <paramref name="other" /> share at least one common element; otherwise, <see langword="false" />.</returns>
			// Token: 0x060003B8 RID: 952 RVA: 0x00009D31 File Offset: 0x00007F31
			public bool Overlaps(IEnumerable<T> other)
			{
				return ImmutableHashSet<T>.Overlaps(other, this.Origin);
			}

			/// <summary>Determines whether the current set and the specified collection contain the same elements.</summary>
			/// <param name="other">The collection to compare to the current set.</param>
			/// <returns>
			///   <see langword="true" /> if the current set is equal to <paramref name="other" />; otherwise, <see langword="false" />.</returns>
			// Token: 0x060003B9 RID: 953 RVA: 0x00009D3F File Offset: 0x00007F3F
			public bool SetEquals(IEnumerable<T> other)
			{
				return this == other || ImmutableHashSet<T>.SetEquals(other, this.Origin);
			}

			/// <summary>Modifies the current set so that it contains only elements that are present either in the current set or in the specified collection, but not both.</summary>
			/// <param name="other">The collection to compare to the current set.</param>
			// Token: 0x060003BA RID: 954 RVA: 0x00009D54 File Offset: 0x00007F54
			public void SymmetricExceptWith(IEnumerable<T> other)
			{
				ImmutableHashSet<T>.MutationResult result = ImmutableHashSet<T>.SymmetricExcept(other, this.Origin);
				this.Apply(result);
			}

			/// <summary>Modifies the current set so that it contains all elements that are present in both the current set and in the specified collection.</summary>
			/// <param name="other">The collection to compare to the current set.</param>
			// Token: 0x060003BB RID: 955 RVA: 0x00009D78 File Offset: 0x00007F78
			public void UnionWith(IEnumerable<T> other)
			{
				ImmutableHashSet<T>.MutationResult result = ImmutableHashSet<T>.Union(other, this.Origin);
				this.Apply(result);
			}

			// Token: 0x060003BC RID: 956 RVA: 0x00009D99 File Offset: 0x00007F99
			void ICollection<!0>.Add(T item)
			{
				this.Add(item);
			}

			// Token: 0x060003BD RID: 957 RVA: 0x00009DA4 File Offset: 0x00007FA4
			void ICollection<!0>.CopyTo(T[] array, int arrayIndex)
			{
				Requires.NotNull<T[]>(array, "array");
				Requires.Range(arrayIndex >= 0, "arrayIndex", null);
				Requires.Range(array.Length >= arrayIndex + this.Count, "arrayIndex", null);
				foreach (T t in this)
				{
					array[arrayIndex++] = t;
				}
			}

			// Token: 0x060003BE RID: 958 RVA: 0x00009E30 File Offset: 0x00008030
			IEnumerator<T> IEnumerable<!0>.GetEnumerator()
			{
				return this.GetEnumerator();
			}

			/// <summary>Returns an enumerator that iterates through a collection.</summary>
			/// <returns>An enumerator that can be used to iterate through the collection.</returns>
			// Token: 0x060003BF RID: 959 RVA: 0x00009E3D File Offset: 0x0000803D
			IEnumerator IEnumerable.GetEnumerator()
			{
				return this.GetEnumerator();
			}

			// Token: 0x060003C0 RID: 960 RVA: 0x00009E4A File Offset: 0x0000804A
			private void Apply(ImmutableHashSet<T>.MutationResult result)
			{
				this.Root = result.Root;
				if (result.CountType == ImmutableHashSet<T>.CountType.Adjustment)
				{
					this._count += result.Count;
					return;
				}
				this._count = result.Count;
			}

			// Token: 0x04000053 RID: 83
			private SortedInt32KeyNode<ImmutableHashSet<T>.HashBucket> _root = SortedInt32KeyNode<ImmutableHashSet<T>.HashBucket>.EmptyNode;

			// Token: 0x04000054 RID: 84
			private IEqualityComparer<T> _equalityComparer;

			// Token: 0x04000055 RID: 85
			private IEqualityComparer<ImmutableHashSet<T>.HashBucket> _hashBucketEqualityComparer;

			// Token: 0x04000056 RID: 86
			private int _count;

			// Token: 0x04000057 RID: 87
			private ImmutableHashSet<T> _immutable;

			// Token: 0x04000058 RID: 88
			private int _version;
		}

		/// <summary>Enumerates the contents of the immutable hash set without allocating any memory.
		/// NuGet package: System.Collections.Immutable (about immutable collections and how to install)</summary>
		/// <typeparam name="T" />
		// Token: 0x02000046 RID: 70
		public struct Enumerator : IEnumerator<T>, IDisposable, IEnumerator, IStrongEnumerator<T>
		{
			// Token: 0x060003C1 RID: 961 RVA: 0x00009E84 File Offset: 0x00008084
			internal Enumerator(SortedInt32KeyNode<ImmutableHashSet<T>.HashBucket> root, ImmutableHashSet<T>.Builder builder = null)
			{
				this._builder = builder;
				this._mapEnumerator = new SortedInt32KeyNode<ImmutableHashSet<T>.HashBucket>.Enumerator(root);
				this._bucketEnumerator = default(ImmutableHashSet<T>.HashBucket.Enumerator);
				this._enumeratingBuilderVersion = ((builder != null) ? builder.Version : -1);
			}

			/// <summary>Gets the element at the current position of the enumerator.</summary>
			/// <returns>The element at the current position of the enumerator.</returns>
			// Token: 0x170000A2 RID: 162
			// (get) Token: 0x060003C2 RID: 962 RVA: 0x00009EB7 File Offset: 0x000080B7
			public T Current
			{
				get
				{
					this._mapEnumerator.ThrowIfDisposed();
					return this._bucketEnumerator.Current;
				}
			}

			/// <summary>Gets the current element.</summary>
			// Token: 0x170000A3 RID: 163
			// (get) Token: 0x060003C3 RID: 963 RVA: 0x00009ECF File Offset: 0x000080CF
			object IEnumerator.Current
			{
				get
				{
					return this.Current;
				}
			}

			/// <summary>Advances the enumerator to the next element of the immutable hash set.</summary>
			/// <returns>
			///   <see langword="true" /> if the enumerator was successfully advanced to the next element; <see langword="false" /> if the enumerator has passed the end of the hash set.</returns>
			/// <exception cref="T:System.InvalidOperationException">The hash set was modified after the enumerator was created.</exception>
			// Token: 0x060003C4 RID: 964 RVA: 0x00009EDC File Offset: 0x000080DC
			public bool MoveNext()
			{
				this.ThrowIfChanged();
				if (this._bucketEnumerator.MoveNext())
				{
					return true;
				}
				if (this._mapEnumerator.MoveNext())
				{
					KeyValuePair<int, ImmutableHashSet<T>.HashBucket> keyValuePair = this._mapEnumerator.Current;
					this._bucketEnumerator = new ImmutableHashSet<T>.HashBucket.Enumerator(keyValuePair.Value);
					return this._bucketEnumerator.MoveNext();
				}
				return false;
			}

			/// <summary>Sets the enumerator to its initial position, which is before the first element in the hash set.</summary>
			/// <exception cref="T:System.InvalidOperationException">The hash set was modified after the enumerator was created.</exception>
			// Token: 0x060003C5 RID: 965 RVA: 0x00009F36 File Offset: 0x00008136
			public void Reset()
			{
				this._enumeratingBuilderVersion = ((this._builder != null) ? this._builder.Version : -1);
				this._mapEnumerator.Reset();
				this._bucketEnumerator.Dispose();
				this._bucketEnumerator = default(ImmutableHashSet<T>.HashBucket.Enumerator);
			}

			/// <summary>Releases the resources used by the current instance of the <see cref="T:System.Collections.Immutable.ImmutableHashSet`1.Enumerator" /> class.</summary>
			// Token: 0x060003C6 RID: 966 RVA: 0x00009F76 File Offset: 0x00008176
			public void Dispose()
			{
				this._mapEnumerator.Dispose();
				this._bucketEnumerator.Dispose();
			}

			// Token: 0x060003C7 RID: 967 RVA: 0x00009F8E File Offset: 0x0000818E
			private void ThrowIfChanged()
			{
				if (this._builder != null && this._builder.Version != this._enumeratingBuilderVersion)
				{
					throw new InvalidOperationException(SR.CollectionModifiedDuringEnumeration);
				}
			}

			// Token: 0x04000059 RID: 89
			private readonly ImmutableHashSet<T>.Builder _builder;

			// Token: 0x0400005A RID: 90
			private SortedInt32KeyNode<ImmutableHashSet<T>.HashBucket>.Enumerator _mapEnumerator;

			// Token: 0x0400005B RID: 91
			private ImmutableHashSet<T>.HashBucket.Enumerator _bucketEnumerator;

			// Token: 0x0400005C RID: 92
			private int _enumeratingBuilderVersion;
		}

		// Token: 0x02000047 RID: 71
		internal enum OperationResult
		{
			// Token: 0x0400005E RID: 94
			SizeChanged,
			// Token: 0x0400005F RID: 95
			NoChangeRequired
		}

		// Token: 0x02000048 RID: 72
		internal readonly struct HashBucket
		{
			// Token: 0x060003C8 RID: 968 RVA: 0x00009FB6 File Offset: 0x000081B6
			private HashBucket(T firstElement, ImmutableList<T>.Node additionalElements = null)
			{
				this._firstValue = firstElement;
				this._additionalElements = (additionalElements ?? ImmutableList<T>.Node.EmptyNode);
			}

			// Token: 0x170000A4 RID: 164
			// (get) Token: 0x060003C9 RID: 969 RVA: 0x00009FCF File Offset: 0x000081CF
			internal bool IsEmpty
			{
				get
				{
					return this._additionalElements == null;
				}
			}

			// Token: 0x060003CA RID: 970 RVA: 0x00009FDA File Offset: 0x000081DA
			public ImmutableHashSet<T>.HashBucket.Enumerator GetEnumerator()
			{
				return new ImmutableHashSet<T>.HashBucket.Enumerator(this);
			}

			// Token: 0x060003CB RID: 971 RVA: 0x00009FE7 File Offset: 0x000081E7
			public override bool Equals(object obj)
			{
				throw new NotSupportedException();
			}

			// Token: 0x060003CC RID: 972 RVA: 0x00009FEE File Offset: 0x000081EE
			public override int GetHashCode()
			{
				throw new NotSupportedException();
			}

			// Token: 0x060003CD RID: 973 RVA: 0x00009FF5 File Offset: 0x000081F5
			internal bool EqualsByRef(ImmutableHashSet<T>.HashBucket other)
			{
				return this._firstValue == other._firstValue && this._additionalElements == other._additionalElements;
			}

			// Token: 0x060003CE RID: 974 RVA: 0x0000A01F File Offset: 0x0000821F
			internal bool EqualsByValue(ImmutableHashSet<T>.HashBucket other, IEqualityComparer<T> valueComparer)
			{
				return valueComparer.Equals(this._firstValue, other._firstValue) && this._additionalElements == other._additionalElements;
			}

			// Token: 0x060003CF RID: 975 RVA: 0x0000A048 File Offset: 0x00008248
			internal ImmutableHashSet<T>.HashBucket Add(T value, IEqualityComparer<T> valueComparer, out ImmutableHashSet<T>.OperationResult result)
			{
				if (this.IsEmpty)
				{
					result = ImmutableHashSet<T>.OperationResult.SizeChanged;
					return new ImmutableHashSet<T>.HashBucket(value, null);
				}
				if (valueComparer.Equals(value, this._firstValue) || this._additionalElements.IndexOf(value, valueComparer) >= 0)
				{
					result = ImmutableHashSet<T>.OperationResult.NoChangeRequired;
					return this;
				}
				result = ImmutableHashSet<T>.OperationResult.SizeChanged;
				return new ImmutableHashSet<T>.HashBucket(this._firstValue, this._additionalElements.Add(value));
			}

			// Token: 0x060003D0 RID: 976 RVA: 0x0000A0AB File Offset: 0x000082AB
			internal bool Contains(T value, IEqualityComparer<T> valueComparer)
			{
				return !this.IsEmpty && (valueComparer.Equals(value, this._firstValue) || this._additionalElements.IndexOf(value, valueComparer) >= 0);
			}

			// Token: 0x060003D1 RID: 977 RVA: 0x0000A0DC File Offset: 0x000082DC
			internal unsafe bool TryExchange(T value, IEqualityComparer<T> valueComparer, out T existingValue)
			{
				if (!this.IsEmpty)
				{
					if (valueComparer.Equals(value, this._firstValue))
					{
						existingValue = this._firstValue;
						return true;
					}
					int num = this._additionalElements.IndexOf(value, valueComparer);
					if (num >= 0)
					{
						existingValue = *this._additionalElements.ItemRef(num);
						return true;
					}
				}
				existingValue = value;
				return false;
			}

			// Token: 0x060003D2 RID: 978 RVA: 0x0000A144 File Offset: 0x00008344
			internal ImmutableHashSet<T>.HashBucket Remove(T value, IEqualityComparer<T> equalityComparer, out ImmutableHashSet<T>.OperationResult result)
			{
				if (this.IsEmpty)
				{
					result = ImmutableHashSet<T>.OperationResult.NoChangeRequired;
					return this;
				}
				if (equalityComparer.Equals(this._firstValue, value))
				{
					if (this._additionalElements.IsEmpty)
					{
						result = ImmutableHashSet<T>.OperationResult.SizeChanged;
						return default(ImmutableHashSet<T>.HashBucket);
					}
					int count = this._additionalElements.Left.Count;
					result = ImmutableHashSet<T>.OperationResult.SizeChanged;
					return new ImmutableHashSet<T>.HashBucket(this._additionalElements.Key, this._additionalElements.RemoveAt(count));
				}
				else
				{
					int num = this._additionalElements.IndexOf(value, equalityComparer);
					if (num < 0)
					{
						result = ImmutableHashSet<T>.OperationResult.NoChangeRequired;
						return this;
					}
					result = ImmutableHashSet<T>.OperationResult.SizeChanged;
					return new ImmutableHashSet<T>.HashBucket(this._firstValue, this._additionalElements.RemoveAt(num));
				}
			}

			// Token: 0x060003D3 RID: 979 RVA: 0x0000A1F3 File Offset: 0x000083F3
			internal void Freeze()
			{
				if (this._additionalElements != null)
				{
					this._additionalElements.Freeze();
				}
			}

			// Token: 0x04000060 RID: 96
			private readonly T _firstValue;

			// Token: 0x04000061 RID: 97
			private readonly ImmutableList<T>.Node _additionalElements;

			// Token: 0x02000072 RID: 114
			internal struct Enumerator : IEnumerator<!0>, IDisposable, IEnumerator
			{
				// Token: 0x06000636 RID: 1590 RVA: 0x00010C83 File Offset: 0x0000EE83
				internal Enumerator(ImmutableHashSet<T>.HashBucket bucket)
				{
					this._disposed = false;
					this._bucket = bucket;
					this._currentPosition = ImmutableHashSet<T>.HashBucket.Enumerator.Position.BeforeFirst;
					this._additionalEnumerator = default(ImmutableList<T>.Enumerator);
				}

				// Token: 0x17000144 RID: 324
				// (get) Token: 0x06000637 RID: 1591 RVA: 0x00010CA6 File Offset: 0x0000EEA6
				object IEnumerator.Current
				{
					get
					{
						return this.Current;
					}
				}

				// Token: 0x17000145 RID: 325
				// (get) Token: 0x06000638 RID: 1592 RVA: 0x00010CB4 File Offset: 0x0000EEB4
				public T Current
				{
					get
					{
						this.ThrowIfDisposed();
						ImmutableHashSet<T>.HashBucket.Enumerator.Position currentPosition = this._currentPosition;
						if (currentPosition == ImmutableHashSet<T>.HashBucket.Enumerator.Position.First)
						{
							return this._bucket._firstValue;
						}
						if (currentPosition != ImmutableHashSet<T>.HashBucket.Enumerator.Position.Additional)
						{
							throw new InvalidOperationException();
						}
						return this._additionalEnumerator.Current;
					}
				}

				// Token: 0x06000639 RID: 1593 RVA: 0x00010CF8 File Offset: 0x0000EEF8
				public bool MoveNext()
				{
					this.ThrowIfDisposed();
					if (this._bucket.IsEmpty)
					{
						this._currentPosition = ImmutableHashSet<T>.HashBucket.Enumerator.Position.End;
						return false;
					}
					switch (this._currentPosition)
					{
					case ImmutableHashSet<T>.HashBucket.Enumerator.Position.BeforeFirst:
						this._currentPosition = ImmutableHashSet<T>.HashBucket.Enumerator.Position.First;
						return true;
					case ImmutableHashSet<T>.HashBucket.Enumerator.Position.First:
						if (this._bucket._additionalElements.IsEmpty)
						{
							this._currentPosition = ImmutableHashSet<T>.HashBucket.Enumerator.Position.End;
							return false;
						}
						this._currentPosition = ImmutableHashSet<T>.HashBucket.Enumerator.Position.Additional;
						this._additionalEnumerator = new ImmutableList<T>.Enumerator(this._bucket._additionalElements, null, -1, -1, false);
						return this._additionalEnumerator.MoveNext();
					case ImmutableHashSet<T>.HashBucket.Enumerator.Position.Additional:
						return this._additionalEnumerator.MoveNext();
					case ImmutableHashSet<T>.HashBucket.Enumerator.Position.End:
						return false;
					default:
						throw new InvalidOperationException();
					}
				}

				// Token: 0x0600063A RID: 1594 RVA: 0x00010DA4 File Offset: 0x0000EFA4
				public void Reset()
				{
					this.ThrowIfDisposed();
					this._additionalEnumerator.Dispose();
					this._currentPosition = ImmutableHashSet<T>.HashBucket.Enumerator.Position.BeforeFirst;
				}

				// Token: 0x0600063B RID: 1595 RVA: 0x00010DBE File Offset: 0x0000EFBE
				public void Dispose()
				{
					this._disposed = true;
					this._additionalEnumerator.Dispose();
				}

				// Token: 0x0600063C RID: 1596 RVA: 0x00010DD2 File Offset: 0x0000EFD2
				private void ThrowIfDisposed()
				{
					if (this._disposed)
					{
						Requires.FailObjectDisposed<ImmutableHashSet<T>.HashBucket.Enumerator>(this);
					}
				}

				// Token: 0x040000FF RID: 255
				private readonly ImmutableHashSet<T>.HashBucket _bucket;

				// Token: 0x04000100 RID: 256
				private bool _disposed;

				// Token: 0x04000101 RID: 257
				private ImmutableHashSet<T>.HashBucket.Enumerator.Position _currentPosition;

				// Token: 0x04000102 RID: 258
				private ImmutableList<T>.Enumerator _additionalEnumerator;

				// Token: 0x02000078 RID: 120
				private enum Position
				{
					// Token: 0x04000118 RID: 280
					BeforeFirst,
					// Token: 0x04000119 RID: 281
					First,
					// Token: 0x0400011A RID: 282
					Additional,
					// Token: 0x0400011B RID: 283
					End
				}
			}
		}

		// Token: 0x02000049 RID: 73
		private readonly struct MutationInput
		{
			// Token: 0x060003D4 RID: 980 RVA: 0x0000A208 File Offset: 0x00008408
			internal MutationInput(ImmutableHashSet<T> set)
			{
				Requires.NotNull<ImmutableHashSet<T>>(set, "set");
				this._root = set._root;
				this._equalityComparer = set._equalityComparer;
				this._count = set._count;
				this._hashBucketEqualityComparer = set._hashBucketEqualityComparer;
			}

			// Token: 0x060003D5 RID: 981 RVA: 0x0000A248 File Offset: 0x00008448
			internal MutationInput(SortedInt32KeyNode<ImmutableHashSet<T>.HashBucket> root, IEqualityComparer<T> equalityComparer, IEqualityComparer<ImmutableHashSet<T>.HashBucket> hashBucketEqualityComparer, int count)
			{
				Requires.NotNull<SortedInt32KeyNode<ImmutableHashSet<T>.HashBucket>>(root, "root");
				Requires.NotNull<IEqualityComparer<T>>(equalityComparer, "equalityComparer");
				Requires.Range(count >= 0, "count", null);
				Requires.NotNull<IEqualityComparer<ImmutableHashSet<T>.HashBucket>>(hashBucketEqualityComparer, "hashBucketEqualityComparer");
				this._root = root;
				this._equalityComparer = equalityComparer;
				this._count = count;
				this._hashBucketEqualityComparer = hashBucketEqualityComparer;
			}

			// Token: 0x170000A5 RID: 165
			// (get) Token: 0x060003D6 RID: 982 RVA: 0x0000A2A6 File Offset: 0x000084A6
			internal SortedInt32KeyNode<ImmutableHashSet<T>.HashBucket> Root
			{
				get
				{
					return this._root;
				}
			}

			// Token: 0x170000A6 RID: 166
			// (get) Token: 0x060003D7 RID: 983 RVA: 0x0000A2AE File Offset: 0x000084AE
			internal IEqualityComparer<T> EqualityComparer
			{
				get
				{
					return this._equalityComparer;
				}
			}

			// Token: 0x170000A7 RID: 167
			// (get) Token: 0x060003D8 RID: 984 RVA: 0x0000A2B6 File Offset: 0x000084B6
			internal int Count
			{
				get
				{
					return this._count;
				}
			}

			// Token: 0x170000A8 RID: 168
			// (get) Token: 0x060003D9 RID: 985 RVA: 0x0000A2BE File Offset: 0x000084BE
			internal IEqualityComparer<ImmutableHashSet<T>.HashBucket> HashBucketEqualityComparer
			{
				get
				{
					return this._hashBucketEqualityComparer;
				}
			}

			// Token: 0x04000062 RID: 98
			private readonly SortedInt32KeyNode<ImmutableHashSet<T>.HashBucket> _root;

			// Token: 0x04000063 RID: 99
			private readonly IEqualityComparer<T> _equalityComparer;

			// Token: 0x04000064 RID: 100
			private readonly int _count;

			// Token: 0x04000065 RID: 101
			private readonly IEqualityComparer<ImmutableHashSet<T>.HashBucket> _hashBucketEqualityComparer;
		}

		// Token: 0x0200004A RID: 74
		private enum CountType
		{
			// Token: 0x04000067 RID: 103
			Adjustment,
			// Token: 0x04000068 RID: 104
			FinalValue
		}

		// Token: 0x0200004B RID: 75
		private readonly struct MutationResult
		{
			// Token: 0x060003DA RID: 986 RVA: 0x0000A2C6 File Offset: 0x000084C6
			internal MutationResult(SortedInt32KeyNode<ImmutableHashSet<T>.HashBucket> root, int count, ImmutableHashSet<T>.CountType countType = ImmutableHashSet<T>.CountType.Adjustment)
			{
				Requires.NotNull<SortedInt32KeyNode<ImmutableHashSet<T>.HashBucket>>(root, "root");
				this._root = root;
				this._count = count;
				this._countType = countType;
			}

			// Token: 0x170000A9 RID: 169
			// (get) Token: 0x060003DB RID: 987 RVA: 0x0000A2E8 File Offset: 0x000084E8
			internal SortedInt32KeyNode<ImmutableHashSet<T>.HashBucket> Root
			{
				get
				{
					return this._root;
				}
			}

			// Token: 0x170000AA RID: 170
			// (get) Token: 0x060003DC RID: 988 RVA: 0x0000A2F0 File Offset: 0x000084F0
			internal int Count
			{
				get
				{
					return this._count;
				}
			}

			// Token: 0x170000AB RID: 171
			// (get) Token: 0x060003DD RID: 989 RVA: 0x0000A2F8 File Offset: 0x000084F8
			internal ImmutableHashSet<T>.CountType CountType
			{
				get
				{
					return this._countType;
				}
			}

			// Token: 0x060003DE RID: 990 RVA: 0x0000A300 File Offset: 0x00008500
			internal ImmutableHashSet<T> Finalize(ImmutableHashSet<T> priorSet)
			{
				Requires.NotNull<ImmutableHashSet<T>>(priorSet, "priorSet");
				int num = this.Count;
				if (this.CountType == ImmutableHashSet<T>.CountType.Adjustment)
				{
					num += priorSet._count;
				}
				return priorSet.Wrap(this.Root, num);
			}

			// Token: 0x04000069 RID: 105
			private readonly SortedInt32KeyNode<ImmutableHashSet<T>.HashBucket> _root;

			// Token: 0x0400006A RID: 106
			private readonly int _count;

			// Token: 0x0400006B RID: 107
			private readonly ImmutableHashSet<T>.CountType _countType;
		}

		// Token: 0x0200004C RID: 76
		private readonly struct NodeEnumerable : IEnumerable<!0>, IEnumerable
		{
			// Token: 0x060003DF RID: 991 RVA: 0x0000A33D File Offset: 0x0000853D
			internal NodeEnumerable(SortedInt32KeyNode<ImmutableHashSet<T>.HashBucket> root)
			{
				Requires.NotNull<SortedInt32KeyNode<ImmutableHashSet<T>.HashBucket>>(root, "root");
				this._root = root;
			}

			// Token: 0x060003E0 RID: 992 RVA: 0x0000A351 File Offset: 0x00008551
			public ImmutableHashSet<T>.Enumerator GetEnumerator()
			{
				return new ImmutableHashSet<T>.Enumerator(this._root, null);
			}

			// Token: 0x060003E1 RID: 993 RVA: 0x0000A35F File Offset: 0x0000855F
			[ExcludeFromCodeCoverage]
			IEnumerator<T> IEnumerable<!0>.GetEnumerator()
			{
				return this.GetEnumerator();
			}

			// Token: 0x060003E2 RID: 994 RVA: 0x0000A36C File Offset: 0x0000856C
			[ExcludeFromCodeCoverage]
			IEnumerator IEnumerable.GetEnumerator()
			{
				return this.GetEnumerator();
			}

			// Token: 0x0400006C RID: 108
			private readonly SortedInt32KeyNode<ImmutableHashSet<T>.HashBucket> _root;
		}
	}
}
