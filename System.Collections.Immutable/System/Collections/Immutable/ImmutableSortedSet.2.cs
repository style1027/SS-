using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Threading;

namespace System.Collections.Immutable
{
	/// <summary>Represents an immutable sorted set implementation.
	/// NuGet package: System.Collections.Immutable (about immutable collections and how to install)</summary>
	/// <typeparam name="T">The type of elements in the set.</typeparam>
	// Token: 0x02000031 RID: 49
	[DebuggerDisplay("Count = {Count}")]
	[DebuggerTypeProxy(typeof(ImmutableEnumerableDebuggerProxy<>))]
	public sealed class ImmutableSortedSet<T> : IImmutableSet<!0>, IReadOnlyCollection<!0>, IEnumerable<!0>, IEnumerable, ISortKeyCollection<T>, IReadOnlyList<!0>, IList<!0>, ICollection<!0>, ISet<!0>, IList, ICollection, IStrongEnumerable<T, ImmutableSortedSet<T>.Enumerator>
	{
		// Token: 0x060002E5 RID: 741 RVA: 0x0000814C File Offset: 0x0000634C
		internal ImmutableSortedSet(IComparer<T> comparer = null)
		{
			this._root = ImmutableSortedSet<T>.Node.EmptyNode;
			this._comparer = (comparer ?? Comparer<T>.Default);
		}

		// Token: 0x060002E6 RID: 742 RVA: 0x0000816F File Offset: 0x0000636F
		private ImmutableSortedSet(ImmutableSortedSet<T>.Node root, IComparer<T> comparer)
		{
			Requires.NotNull<ImmutableSortedSet<T>.Node>(root, "root");
			Requires.NotNull<IComparer<T>>(comparer, "comparer");
			root.Freeze();
			this._root = root;
			this._comparer = comparer;
		}

		/// <summary>Removes all elements from the immutable sorted set.</summary>
		/// <returns>An empty set with the elements removed.</returns>
		// Token: 0x060002E7 RID: 743 RVA: 0x000081A1 File Offset: 0x000063A1
		public ImmutableSortedSet<T> Clear()
		{
			if (!this._root.IsEmpty)
			{
				return ImmutableSortedSet<T>.Empty.WithComparer(this._comparer);
			}
			return this;
		}

		/// <summary>Gets the maximum value in the immutable sorted set, as defined by the comparer.</summary>
		/// <returns>The maximum value in the set.</returns>
		// Token: 0x17000075 RID: 117
		// (get) Token: 0x060002E8 RID: 744 RVA: 0x000081C2 File Offset: 0x000063C2
		public T Max
		{
			get
			{
				return this._root.Max;
			}
		}

		/// <summary>Gets the minimum value in the immutable sorted set, as defined by the comparer.</summary>
		/// <returns>The minimum value in the set.</returns>
		// Token: 0x17000076 RID: 118
		// (get) Token: 0x060002E9 RID: 745 RVA: 0x000081CF File Offset: 0x000063CF
		public T Min
		{
			get
			{
				return this._root.Min;
			}
		}

		/// <summary>Gets a value that indicates whether this immutable sorted set is empty.</summary>
		/// <returns>
		///   <see langword="true" /> if this set is empty; otherwise, <see langword="false" />.</returns>
		// Token: 0x17000077 RID: 119
		// (get) Token: 0x060002EA RID: 746 RVA: 0x000081DC File Offset: 0x000063DC
		public bool IsEmpty
		{
			get
			{
				return this._root.IsEmpty;
			}
		}

		/// <summary>Gets the number of elements in the immutable sorted set.</summary>
		/// <returns>The number of elements in the immutable sorted set.</returns>
		// Token: 0x17000078 RID: 120
		// (get) Token: 0x060002EB RID: 747 RVA: 0x000081E9 File Offset: 0x000063E9
		public int Count
		{
			get
			{
				return this._root.Count;
			}
		}

		/// <summary>Gets the comparer used to sort keys in the immutable sorted set.</summary>
		/// <returns>The comparer used to sort keys.</returns>
		// Token: 0x17000079 RID: 121
		// (get) Token: 0x060002EC RID: 748 RVA: 0x000081F6 File Offset: 0x000063F6
		public IComparer<T> KeyComparer
		{
			get
			{
				return this._comparer;
			}
		}

		// Token: 0x1700007A RID: 122
		// (get) Token: 0x060002ED RID: 749 RVA: 0x000081FE File Offset: 0x000063FE
		internal IBinaryTree Root
		{
			get
			{
				return this._root;
			}
		}

		/// <summary>Gets the element of the immutable sorted set at the given index.</summary>
		/// <param name="index">The index of the element to retrieve from the sorted set.</param>
		/// <returns>The element at the given index.</returns>
		// Token: 0x1700007B RID: 123
		public unsafe T this[int index]
		{
			get
			{
				return *this._root.ItemRef(index);
			}
		}

		/// <summary>Gets a read-only reference of the element of the set at the given <paramref name="index" />.</summary>
		/// <param name="index">The 0-based index of the element in the set to return.</param>
		/// <returns>A read-only reference of the element at the given position.</returns>
		// Token: 0x060002EF RID: 751 RVA: 0x00008219 File Offset: 0x00006419
		public ref readonly T ItemRef(int index)
		{
			return this._root.ItemRef(index);
		}

		/// <summary>Creates a collection that has the same contents as this immutable sorted set that can be efficiently manipulated by using standard mutable interfaces.</summary>
		/// <returns>The sorted set builder.</returns>
		// Token: 0x060002F0 RID: 752 RVA: 0x00008227 File Offset: 0x00006427
		public ImmutableSortedSet<T>.Builder ToBuilder()
		{
			return new ImmutableSortedSet<T>.Builder(this);
		}

		/// <summary>Adds the specified value to this immutable sorted set.</summary>
		/// <param name="value">The value to add.</param>
		/// <returns>A new set with the element added, or this set if the element is already in this set.</returns>
		// Token: 0x060002F1 RID: 753 RVA: 0x00008230 File Offset: 0x00006430
		public ImmutableSortedSet<T> Add(T value)
		{
			bool flag;
			return this.Wrap(this._root.Add(value, this._comparer, out flag));
		}

		/// <summary>Removes the specified value from this immutable sorted set.</summary>
		/// <param name="value">The element to remove.</param>
		/// <returns>A new immutable sorted set with the element removed, or this set if the element was not found in the set.</returns>
		// Token: 0x060002F2 RID: 754 RVA: 0x00008258 File Offset: 0x00006458
		public ImmutableSortedSet<T> Remove(T value)
		{
			bool flag;
			return this.Wrap(this._root.Remove(value, this._comparer, out flag));
		}

		/// <summary>Searches the set for a given value and returns the equal value it finds, if any.</summary>
		/// <param name="equalValue">The value to search for.</param>
		/// <param name="actualValue">The value from the set that the search found, or the original value if the search yielded no match.</param>
		/// <returns>A value indicating whether the search was successful.</returns>
		// Token: 0x060002F3 RID: 755 RVA: 0x00008280 File Offset: 0x00006480
		public bool TryGetValue(T equalValue, out T actualValue)
		{
			ImmutableSortedSet<T>.Node node = this._root.Search(equalValue, this._comparer);
			if (node.IsEmpty)
			{
				actualValue = equalValue;
				return false;
			}
			actualValue = node.Key;
			return true;
		}

		/// <summary>Creates an immutable sorted set that contains elements that exist both in this set and in the specified set.</summary>
		/// <param name="other">The set to intersect with this one.</param>
		/// <returns>A new immutable sorted set that contains any elements that exist in both sets.</returns>
		// Token: 0x060002F4 RID: 756 RVA: 0x000082C0 File Offset: 0x000064C0
		public ImmutableSortedSet<T> Intersect(IEnumerable<T> other)
		{
			Requires.NotNull<IEnumerable<T>>(other, "other");
			ImmutableSortedSet<T> immutableSortedSet = this.Clear();
			foreach (T value in other.GetEnumerableDisposable<T, ImmutableSortedSet<T>.Enumerator>())
			{
				if (this.Contains(value))
				{
					immutableSortedSet = immutableSortedSet.Add(value);
				}
			}
			return immutableSortedSet;
		}

		/// <summary>Removes a specified set of items from this immutable sorted set.</summary>
		/// <param name="other">The items to remove from this set.</param>
		/// <returns>A new set with the items removed; or the original set if none of the items were in the set.</returns>
		// Token: 0x060002F5 RID: 757 RVA: 0x00008334 File Offset: 0x00006534
		public ImmutableSortedSet<T> Except(IEnumerable<T> other)
		{
			Requires.NotNull<IEnumerable<T>>(other, "other");
			ImmutableSortedSet<T>.Node node = this._root;
			foreach (T key in other.GetEnumerableDisposable<T, ImmutableSortedSet<T>.Enumerator>())
			{
				bool flag;
				node = node.Remove(key, this._comparer, out flag);
			}
			return this.Wrap(node);
		}

		/// <summary>Creates an immutable sorted set that contains elements that exist either in this set or in a given sequence, but not both.</summary>
		/// <param name="other">The other sequence of items.</param>
		/// <returns>The new immutable sorted set.</returns>
		// Token: 0x060002F6 RID: 758 RVA: 0x000083AC File Offset: 0x000065AC
		public ImmutableSortedSet<T> SymmetricExcept(IEnumerable<T> other)
		{
			Requires.NotNull<IEnumerable<T>>(other, "other");
			ImmutableSortedSet<T> immutableSortedSet = ImmutableSortedSet.CreateRange<T>(this._comparer, other);
			ImmutableSortedSet<T> immutableSortedSet2 = this.Clear();
			foreach (T value in this)
			{
				if (!immutableSortedSet.Contains(value))
				{
					immutableSortedSet2 = immutableSortedSet2.Add(value);
				}
			}
			foreach (T value2 in immutableSortedSet)
			{
				if (!this.Contains(value2))
				{
					immutableSortedSet2 = immutableSortedSet2.Add(value2);
				}
			}
			return immutableSortedSet2;
		}

		/// <summary>Adds a given set of items to this immutable sorted set.</summary>
		/// <param name="other">The items to add.</param>
		/// <returns>The new set with the items added; or the original set if all the items were already in the set.</returns>
		// Token: 0x060002F7 RID: 759 RVA: 0x00008470 File Offset: 0x00006670
		public ImmutableSortedSet<T> Union(IEnumerable<T> other)
		{
			Requires.NotNull<IEnumerable<T>>(other, "other");
			ImmutableSortedSet<T> immutableSortedSet;
			if (ImmutableSortedSet<T>.TryCastToImmutableSortedSet(other, out immutableSortedSet) && immutableSortedSet.KeyComparer == this.KeyComparer)
			{
				if (immutableSortedSet.IsEmpty)
				{
					return this;
				}
				if (this.IsEmpty)
				{
					return immutableSortedSet;
				}
				if (immutableSortedSet.Count > this.Count)
				{
					return immutableSortedSet.Union(this);
				}
			}
			int num;
			if (this.IsEmpty || (other.TryGetCount(out num) && (float)(this.Count + num) * 0.15f > (float)this.Count))
			{
				return this.LeafToRootRefill(other);
			}
			return this.UnionIncremental(other);
		}

		/// <summary>Returns the immutable sorted set that has the specified key comparer.</summary>
		/// <param name="comparer">The comparer to check for.</param>
		/// <returns>The immutable sorted set that has the specified key comparer.</returns>
		// Token: 0x060002F8 RID: 760 RVA: 0x00008504 File Offset: 0x00006704
		public ImmutableSortedSet<T> WithComparer(IComparer<T> comparer)
		{
			if (comparer == null)
			{
				comparer = Comparer<T>.Default;
			}
			if (comparer == this._comparer)
			{
				return this;
			}
			ImmutableSortedSet<T> immutableSortedSet = new ImmutableSortedSet<T>(ImmutableSortedSet<T>.Node.EmptyNode, comparer);
			return immutableSortedSet.Union(this);
		}

		/// <summary>Determines whether the current immutable sorted set and the specified collection contain the same elements.</summary>
		/// <param name="other">The collection to compare to the current set.</param>
		/// <returns>
		///   <see langword="true" /> if the sets are equal; otherwise, <see langword="false" />.</returns>
		// Token: 0x060002F9 RID: 761 RVA: 0x0000853C File Offset: 0x0000673C
		public bool SetEquals(IEnumerable<T> other)
		{
			Requires.NotNull<IEnumerable<T>>(other, "other");
			if (this == other)
			{
				return true;
			}
			SortedSet<T> sortedSet = new SortedSet<T>(other, this.KeyComparer);
			if (this.Count != sortedSet.Count)
			{
				return false;
			}
			int num = 0;
			foreach (T value in sortedSet)
			{
				if (!this.Contains(value))
				{
					return false;
				}
				num++;
			}
			return num == this.Count;
		}

		/// <summary>Determines whether the current immutable sorted set is a proper (strict) subset of the specified collection.</summary>
		/// <param name="other">The collection to compare to the current set.</param>
		/// <returns>
		///   <see langword="true" /> if the current set is a proper subset of <paramref name="other" />; otherwise, <see langword="false" />.</returns>
		// Token: 0x060002FA RID: 762 RVA: 0x000085D4 File Offset: 0x000067D4
		public bool IsProperSubsetOf(IEnumerable<T> other)
		{
			Requires.NotNull<IEnumerable<T>>(other, "other");
			if (this.IsEmpty)
			{
				return other.Any<T>();
			}
			SortedSet<T> sortedSet = new SortedSet<T>(other, this.KeyComparer);
			if (this.Count >= sortedSet.Count)
			{
				return false;
			}
			int num = 0;
			bool flag = false;
			foreach (T value in sortedSet)
			{
				if (this.Contains(value))
				{
					num++;
				}
				else
				{
					flag = true;
				}
				if (num == this.Count && flag)
				{
					return true;
				}
			}
			return false;
		}

		/// <summary>Determines whether the current immutable sorted set is a proper superset of a specified collection.</summary>
		/// <param name="other">The collection to compare to the current set.</param>
		/// <returns>
		///   <see langword="true" /> if the current set is a proper superset of <paramref name="other" />; otherwise, <see langword="false" />.</returns>
		// Token: 0x060002FB RID: 763 RVA: 0x00008680 File Offset: 0x00006880
		public bool IsProperSupersetOf(IEnumerable<T> other)
		{
			Requires.NotNull<IEnumerable<T>>(other, "other");
			if (this.IsEmpty)
			{
				return false;
			}
			int num = 0;
			foreach (T value in other.GetEnumerableDisposable<T, ImmutableSortedSet<T>.Enumerator>())
			{
				num++;
				if (!this.Contains(value))
				{
					return false;
				}
			}
			return this.Count > num;
		}

		/// <summary>Determines whether the current immutable sorted set is a subset of a specified collection.</summary>
		/// <param name="other">The collection to compare to the current set.</param>
		/// <returns>
		///   <see langword="true" /> if the current set is a subset of <paramref name="other" />; otherwise, <see langword="false" />.</returns>
		// Token: 0x060002FC RID: 764 RVA: 0x00008704 File Offset: 0x00006904
		public bool IsSubsetOf(IEnumerable<T> other)
		{
			Requires.NotNull<IEnumerable<T>>(other, "other");
			if (this.IsEmpty)
			{
				return true;
			}
			SortedSet<T> sortedSet = new SortedSet<T>(other, this.KeyComparer);
			int num = 0;
			foreach (T value in sortedSet)
			{
				if (this.Contains(value))
				{
					num++;
				}
			}
			return num == this.Count;
		}

		/// <summary>Determines whether the current immutable sorted set is a superset of a specified collection.</summary>
		/// <param name="other">The collection to compare to the current set.</param>
		/// <returns>
		///   <see langword="true" /> if the current set is a superset of <paramref name="other" />; otherwise, <see langword="false" />.</returns>
		// Token: 0x060002FD RID: 765 RVA: 0x00008788 File Offset: 0x00006988
		public bool IsSupersetOf(IEnumerable<T> other)
		{
			Requires.NotNull<IEnumerable<T>>(other, "other");
			foreach (T value in other.GetEnumerableDisposable<T, ImmutableSortedSet<T>.Enumerator>())
			{
				if (!this.Contains(value))
				{
					return false;
				}
			}
			return true;
		}

		/// <summary>Determines whether the current immutable sorted set and a specified collection share common elements.</summary>
		/// <param name="other">The collection to compare to the current set.</param>
		/// <returns>
		///   <see langword="true" /> if the current set and <paramref name="other" /> share at least one common element; otherwise, <see langword="false" />.</returns>
		// Token: 0x060002FE RID: 766 RVA: 0x000087F4 File Offset: 0x000069F4
		public bool Overlaps(IEnumerable<T> other)
		{
			Requires.NotNull<IEnumerable<T>>(other, "other");
			if (this.IsEmpty)
			{
				return false;
			}
			foreach (T value in other.GetEnumerableDisposable<T, ImmutableSortedSet<T>.Enumerator>())
			{
				if (this.Contains(value))
				{
					return true;
				}
			}
			return false;
		}

		/// <summary>Returns an <see cref="T:System.Collections.Generic.IEnumerable`1" /> that iterates over this immutable sorted set in reverse order.</summary>
		/// <returns>An enumerator that iterates over the immutable sorted set in reverse order.</returns>
		// Token: 0x060002FF RID: 767 RVA: 0x00008868 File Offset: 0x00006A68
		public IEnumerable<T> Reverse()
		{
			return new ImmutableSortedSet<T>.ReverseEnumerable(this._root);
		}

		/// <summary>Gets the position within this immutable sorted set that the specified value appears in.</summary>
		/// <param name="item">The value whose position is being sought.</param>
		/// <returns>The index of the specified <paramref name="item" /> in the sorted set, if <paramref name="item" /> is found. If <paramref name="item" /> is not found and is less than one or more elements in this set, this method returns a negative number that is the bitwise complement of the index of the first element that is larger than value. If <paramref name="item" /> is not found and is greater than any of the elements in the set, this method returns a negative number that is the bitwise complement of the index of the last element plus 1.</returns>
		// Token: 0x06000300 RID: 768 RVA: 0x00008875 File Offset: 0x00006A75
		public int IndexOf(T item)
		{
			return this._root.IndexOf(item, this._comparer);
		}

		/// <summary>Determines whether this immutable sorted set contains the specified value.</summary>
		/// <param name="value">The value to check for.</param>
		/// <returns>
		///   <see langword="true" /> if the set contains the specified value; otherwise, <see langword="false" />.</returns>
		// Token: 0x06000301 RID: 769 RVA: 0x00008889 File Offset: 0x00006A89
		public bool Contains(T value)
		{
			return this._root.Contains(value, this._comparer);
		}

		// Token: 0x06000302 RID: 770 RVA: 0x0000889D File Offset: 0x00006A9D
		[ExcludeFromCodeCoverage]
		IImmutableSet<T> IImmutableSet<!0>.Clear()
		{
			return this.Clear();
		}

		// Token: 0x06000303 RID: 771 RVA: 0x000088A5 File Offset: 0x00006AA5
		[ExcludeFromCodeCoverage]
		IImmutableSet<T> IImmutableSet<!0>.Add(T value)
		{
			return this.Add(value);
		}

		// Token: 0x06000304 RID: 772 RVA: 0x000088AE File Offset: 0x00006AAE
		[ExcludeFromCodeCoverage]
		IImmutableSet<T> IImmutableSet<!0>.Remove(T value)
		{
			return this.Remove(value);
		}

		// Token: 0x06000305 RID: 773 RVA: 0x000088B7 File Offset: 0x00006AB7
		[ExcludeFromCodeCoverage]
		IImmutableSet<T> IImmutableSet<!0>.Intersect(IEnumerable<T> other)
		{
			return this.Intersect(other);
		}

		// Token: 0x06000306 RID: 774 RVA: 0x000088C0 File Offset: 0x00006AC0
		[ExcludeFromCodeCoverage]
		IImmutableSet<T> IImmutableSet<!0>.Except(IEnumerable<T> other)
		{
			return this.Except(other);
		}

		// Token: 0x06000307 RID: 775 RVA: 0x000088C9 File Offset: 0x00006AC9
		[ExcludeFromCodeCoverage]
		IImmutableSet<T> IImmutableSet<!0>.SymmetricExcept(IEnumerable<T> other)
		{
			return this.SymmetricExcept(other);
		}

		// Token: 0x06000308 RID: 776 RVA: 0x000088D2 File Offset: 0x00006AD2
		[ExcludeFromCodeCoverage]
		IImmutableSet<T> IImmutableSet<!0>.Union(IEnumerable<T> other)
		{
			return this.Union(other);
		}

		// Token: 0x06000309 RID: 777 RVA: 0x000088DB File Offset: 0x00006ADB
		bool ISet<!0>.Add(T item)
		{
			throw new NotSupportedException();
		}

		// Token: 0x0600030A RID: 778 RVA: 0x000088E2 File Offset: 0x00006AE2
		void ISet<!0>.ExceptWith(IEnumerable<T> other)
		{
			throw new NotSupportedException();
		}

		// Token: 0x0600030B RID: 779 RVA: 0x000088E9 File Offset: 0x00006AE9
		void ISet<!0>.IntersectWith(IEnumerable<T> other)
		{
			throw new NotSupportedException();
		}

		// Token: 0x0600030C RID: 780 RVA: 0x000088F0 File Offset: 0x00006AF0
		void ISet<!0>.SymmetricExceptWith(IEnumerable<T> other)
		{
			throw new NotSupportedException();
		}

		// Token: 0x0600030D RID: 781 RVA: 0x000088F7 File Offset: 0x00006AF7
		void ISet<!0>.UnionWith(IEnumerable<T> other)
		{
			throw new NotSupportedException();
		}

		// Token: 0x1700007C RID: 124
		// (get) Token: 0x0600030E RID: 782 RVA: 0x000088FE File Offset: 0x00006AFE
		bool ICollection<!0>.IsReadOnly
		{
			get
			{
				return true;
			}
		}

		// Token: 0x0600030F RID: 783 RVA: 0x00008901 File Offset: 0x00006B01
		void ICollection<!0>.CopyTo(T[] array, int arrayIndex)
		{
			this._root.CopyTo(array, arrayIndex);
		}

		// Token: 0x06000310 RID: 784 RVA: 0x00008910 File Offset: 0x00006B10
		void ICollection<!0>.Add(T item)
		{
			throw new NotSupportedException();
		}

		// Token: 0x06000311 RID: 785 RVA: 0x00008917 File Offset: 0x00006B17
		void ICollection<!0>.Clear()
		{
			throw new NotSupportedException();
		}

		// Token: 0x06000312 RID: 786 RVA: 0x0000891E File Offset: 0x00006B1E
		bool ICollection<!0>.Remove(T item)
		{
			throw new NotSupportedException();
		}

		// Token: 0x1700007D RID: 125
		T IList<!0>.this[int index]
		{
			get
			{
				return this[index];
			}
			set
			{
				throw new NotSupportedException();
			}
		}

		// Token: 0x06000315 RID: 789 RVA: 0x00008935 File Offset: 0x00006B35
		void IList<!0>.Insert(int index, T item)
		{
			throw new NotSupportedException();
		}

		// Token: 0x06000316 RID: 790 RVA: 0x0000893C File Offset: 0x00006B3C
		void IList<!0>.RemoveAt(int index)
		{
			throw new NotSupportedException();
		}

		/// <summary>Gets a value that indicates whether the <see cref="T:System.Collections.IList" /> has a fixed size.</summary>
		/// <returns>
		///   <see langword="true" /> if the <see cref="T:System.Collections.IList" /> has a fixed size; otherwise, <see langword="false" />.</returns>
		// Token: 0x1700007E RID: 126
		// (get) Token: 0x06000317 RID: 791 RVA: 0x00008943 File Offset: 0x00006B43
		bool IList.IsFixedSize
		{
			get
			{
				return true;
			}
		}

		/// <summary>Gets a value that indicates whether the <see cref="T:System.Collections.Generic.ICollection`1" /> is read-only.</summary>
		/// <returns>
		///   <see langword="true" /> if the <see cref="T:System.Collections.Generic.ICollection`1" /> is read-only; otherwise, <see langword="false" />.</returns>
		// Token: 0x1700007F RID: 127
		// (get) Token: 0x06000318 RID: 792 RVA: 0x00008946 File Offset: 0x00006B46
		bool IList.IsReadOnly
		{
			get
			{
				return true;
			}
		}

		/// <summary>See <see cref="T:System.Collections.ICollection" />.</summary>
		// Token: 0x17000080 RID: 128
		// (get) Token: 0x06000319 RID: 793 RVA: 0x00008949 File Offset: 0x00006B49
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		object ICollection.SyncRoot
		{
			get
			{
				return this;
			}
		}

		/// <summary>See the <see cref="T:System.Collections.ICollection" /> interface.</summary>
		// Token: 0x17000081 RID: 129
		// (get) Token: 0x0600031A RID: 794 RVA: 0x0000894C File Offset: 0x00006B4C
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		bool ICollection.IsSynchronized
		{
			get
			{
				return true;
			}
		}

		/// <summary>Adds an item to the set.</summary>
		/// <param name="value">The object to add to the set.</param>
		/// <returns>The position into which the new element was inserted, or -1 to indicate that the item was not inserted into the collection.</returns>
		/// <exception cref="T:System.NotSupportedException">The set is read-only or has a fixed size.</exception>
		// Token: 0x0600031B RID: 795 RVA: 0x0000894F File Offset: 0x00006B4F
		int IList.Add(object value)
		{
			throw new NotSupportedException();
		}

		/// <summary>Removes all items from the set.</summary>
		/// <exception cref="T:System.NotSupportedException">Thrown in all cases.</exception>
		// Token: 0x0600031C RID: 796 RVA: 0x00008956 File Offset: 0x00006B56
		void IList.Clear()
		{
			throw new NotSupportedException();
		}

		/// <summary>Determines whether the set contains a specific value.</summary>
		/// <param name="value">The object to locate in the set.</param>
		/// <returns>
		///   <see langword="true" /> if the object is found in the set; otherwise, <see langword="false" />.</returns>
		// Token: 0x0600031D RID: 797 RVA: 0x0000895D File Offset: 0x00006B5D
		bool IList.Contains(object value)
		{
			return this.Contains((T)((object)value));
		}

		/// <summary>Determines the index of a specific item in the set.</summary>
		/// <param name="value">The object to locate in the set.</param>
		/// <returns>The index of <paramref name="value" /> if found in the list; otherwise, -1.</returns>
		// Token: 0x0600031E RID: 798 RVA: 0x0000896B File Offset: 0x00006B6B
		int IList.IndexOf(object value)
		{
			return this.IndexOf((T)((object)value));
		}

		/// <summary>Inserts an item into the set at the specified index.</summary>
		/// <param name="index">The zero-based index at which <paramref name="value" /> should be inserted.</param>
		/// <param name="value">The object to insert into the set.</param>
		/// <exception cref="T:System.NotSupportedException">The set is read-only or has a fixed size.</exception>
		// Token: 0x0600031F RID: 799 RVA: 0x00008979 File Offset: 0x00006B79
		void IList.Insert(int index, object value)
		{
			throw new NotSupportedException();
		}

		/// <summary>Removes the first occurrence of a specific object from the set.</summary>
		/// <param name="value">The object to remove from the set.</param>
		/// <exception cref="T:System.NotSupportedException">The set is read-only or has a fixed size.</exception>
		// Token: 0x06000320 RID: 800 RVA: 0x00008980 File Offset: 0x00006B80
		void IList.Remove(object value)
		{
			throw new NotSupportedException();
		}

		/// <summary>Removes the item at the specified index of the set.</summary>
		/// <param name="index">The zero-based index of the item to remove.</param>
		/// <exception cref="T:System.NotSupportedException">The set is read-only or has a fixed size.</exception>
		// Token: 0x06000321 RID: 801 RVA: 0x00008987 File Offset: 0x00006B87
		void IList.RemoveAt(int index)
		{
			throw new NotSupportedException();
		}

		/// <summary>Gets or sets the <see cref="T:System.Object" /> at the specified index.</summary>
		/// <param name="index">The index.</param>
		/// <returns>The <see cref="T:System.Object" />.</returns>
		/// <exception cref="T:System.NotSupportedException" />
		// Token: 0x17000082 RID: 130
		object IList.this[int index]
		{
			get
			{
				return this[index];
			}
			set
			{
				throw new NotSupportedException();
			}
		}

		/// <summary>Copies the elements of the set to an array, starting at a particular array index.</summary>
		/// <param name="array">The one-dimensional array that is the destination of the elements copied from the set. The array must have zero-based indexing.</param>
		/// <param name="index">The zero-based index in <paramref name="array" /> at which copying begins.</param>
		// Token: 0x06000324 RID: 804 RVA: 0x000089A3 File Offset: 0x00006BA3
		void ICollection.CopyTo(Array array, int index)
		{
			this._root.CopyTo(array, index);
		}

		// Token: 0x06000325 RID: 805 RVA: 0x000089B4 File Offset: 0x00006BB4
		[ExcludeFromCodeCoverage]
		IEnumerator<T> IEnumerable<!0>.GetEnumerator()
		{
			if (!this.IsEmpty)
			{
				return this.GetEnumerator();
			}
			return Enumerable.Empty<T>().GetEnumerator();
		}

		/// <summary>Returns an enumerator that iterates through a collection.</summary>
		/// <returns>An enumerator object that can be used to iterate through the collection.</returns>
		// Token: 0x06000326 RID: 806 RVA: 0x000089E1 File Offset: 0x00006BE1
		[ExcludeFromCodeCoverage]
		IEnumerator IEnumerable.GetEnumerator()
		{
			return this.GetEnumerator();
		}

		/// <summary>Returns an enumerator that iterates through the immutable sorted set.</summary>
		/// <returns>An enumerator that can be used to iterate through the set.</returns>
		// Token: 0x06000327 RID: 807 RVA: 0x000089EE File Offset: 0x00006BEE
		public ImmutableSortedSet<T>.Enumerator GetEnumerator()
		{
			return this._root.GetEnumerator();
		}

		// Token: 0x06000328 RID: 808 RVA: 0x000089FC File Offset: 0x00006BFC
		private static bool TryCastToImmutableSortedSet(IEnumerable<T> sequence, out ImmutableSortedSet<T> other)
		{
			other = (sequence as ImmutableSortedSet<T>);
			if (other != null)
			{
				return true;
			}
			ImmutableSortedSet<T>.Builder builder = sequence as ImmutableSortedSet<T>.Builder;
			if (builder != null)
			{
				other = builder.ToImmutable();
				return true;
			}
			return false;
		}

		// Token: 0x06000329 RID: 809 RVA: 0x00008A2C File Offset: 0x00006C2C
		private static ImmutableSortedSet<T> Wrap(ImmutableSortedSet<T>.Node root, IComparer<T> comparer)
		{
			if (!root.IsEmpty)
			{
				return new ImmutableSortedSet<T>(root, comparer);
			}
			return ImmutableSortedSet<T>.Empty.WithComparer(comparer);
		}

		// Token: 0x0600032A RID: 810 RVA: 0x00008A4C File Offset: 0x00006C4C
		private ImmutableSortedSet<T> UnionIncremental(IEnumerable<T> items)
		{
			Requires.NotNull<IEnumerable<T>>(items, "items");
			ImmutableSortedSet<T>.Node node = this._root;
			foreach (T key in items.GetEnumerableDisposable<T, ImmutableSortedSet<T>.Enumerator>())
			{
				bool flag;
				node = node.Add(key, this._comparer, out flag);
			}
			return this.Wrap(node);
		}

		// Token: 0x0600032B RID: 811 RVA: 0x00008AC4 File Offset: 0x00006CC4
		private ImmutableSortedSet<T> Wrap(ImmutableSortedSet<T>.Node root)
		{
			if (root == this._root)
			{
				return this;
			}
			if (!root.IsEmpty)
			{
				return new ImmutableSortedSet<T>(root, this._comparer);
			}
			return this.Clear();
		}

		// Token: 0x0600032C RID: 812 RVA: 0x00008AEC File Offset: 0x00006CEC
		private ImmutableSortedSet<T> LeafToRootRefill(IEnumerable<T> addedItems)
		{
			Requires.NotNull<IEnumerable<T>>(addedItems, "addedItems");
			List<T> list;
			if (this.IsEmpty)
			{
				int num;
				if (addedItems.TryGetCount(out num) && num == 0)
				{
					return this;
				}
				list = new List<T>(addedItems);
				if (list.Count == 0)
				{
					return this;
				}
			}
			else
			{
				list = new List<T>(this);
				list.AddRange(addedItems);
			}
			IComparer<T> keyComparer = this.KeyComparer;
			list.Sort(keyComparer);
			int num2 = 1;
			for (int i = 1; i < list.Count; i++)
			{
				if (keyComparer.Compare(list[i], list[i - 1]) != 0)
				{
					list[num2++] = list[i];
				}
			}
			list.RemoveRange(num2, list.Count - num2);
			ImmutableSortedSet<T>.Node root = ImmutableSortedSet<T>.Node.NodeTreeFromList(list.AsOrderedCollection<T>(), 0, list.Count);
			return this.Wrap(root);
		}

		// Token: 0x0400002D RID: 45
		private const float RefillOverIncrementalThreshold = 0.15f;

		/// <summary>Gets an empty immutable sorted set.</summary>
		// Token: 0x0400002E RID: 46
		public static readonly ImmutableSortedSet<T> Empty = new ImmutableSortedSet<T>(null);

		// Token: 0x0400002F RID: 47
		private readonly ImmutableSortedSet<T>.Node _root;

		// Token: 0x04000030 RID: 48
		private readonly IComparer<T> _comparer;

		/// <summary>Represents a sorted set that enables changes with little or no memory allocations, and efficiently manipulates or builds immutable sorted sets.
		/// NuGet package: System.Collections.Immutable (about immutable collections and how to install)</summary>
		/// <typeparam name="T" />
		// Token: 0x0200006A RID: 106
		[DebuggerDisplay("Count = {Count}")]
		[DebuggerTypeProxy(typeof(ImmutableSortedSetBuilderDebuggerProxy<>))]
		public sealed class Builder : ISortKeyCollection<T>, IReadOnlyCollection<!0>, IEnumerable<!0>, IEnumerable, ISet<!0>, ICollection<!0>, ICollection
		{
			// Token: 0x060005BE RID: 1470 RVA: 0x0000F718 File Offset: 0x0000D918
			internal Builder(ImmutableSortedSet<T> set)
			{
				Requires.NotNull<ImmutableSortedSet<T>>(set, "set");
				this._root = set._root;
				this._comparer = set.KeyComparer;
				this._immutable = set;
			}

			/// <summary>Gets the number of elements in the immutable sorted set.</summary>
			/// <returns>The number of elements in this set.</returns>
			// Token: 0x17000121 RID: 289
			// (get) Token: 0x060005BF RID: 1471 RVA: 0x0000F76B File Offset: 0x0000D96B
			public int Count
			{
				get
				{
					return this.Root.Count;
				}
			}

			// Token: 0x17000122 RID: 290
			// (get) Token: 0x060005C0 RID: 1472 RVA: 0x0000F778 File Offset: 0x0000D978
			bool ICollection<!0>.IsReadOnly
			{
				get
				{
					return false;
				}
			}

			/// <summary>Gets the element of the set at the given index.</summary>
			/// <param name="index">The 0-based index of the element in the set to return.</param>
			/// <returns>The element at the given position.</returns>
			// Token: 0x17000123 RID: 291
			public unsafe T this[int index]
			{
				get
				{
					return *this._root.ItemRef(index);
				}
			}

			/// <summary>Gets a read-only reference to the element of the set at the given <paramref name="index" />.</summary>
			/// <param name="index">The 0-based index of the element in the set to return.</param>
			/// <returns>A read-only reference to the element at the given position.</returns>
			// Token: 0x060005C2 RID: 1474 RVA: 0x0000F78E File Offset: 0x0000D98E
			public ref readonly T ItemRef(int index)
			{
				return this._root.ItemRef(index);
			}

			/// <summary>Gets the maximum value in the immutable sorted set, as defined by the comparer.</summary>
			/// <returns>The maximum value in the set.</returns>
			// Token: 0x17000124 RID: 292
			// (get) Token: 0x060005C3 RID: 1475 RVA: 0x0000F79C File Offset: 0x0000D99C
			public T Max
			{
				get
				{
					return this._root.Max;
				}
			}

			/// <summary>Gets the minimum value in the immutable sorted set, as defined by the comparer.</summary>
			/// <returns>The minimum value in the set.</returns>
			// Token: 0x17000125 RID: 293
			// (get) Token: 0x060005C4 RID: 1476 RVA: 0x0000F7A9 File Offset: 0x0000D9A9
			public T Min
			{
				get
				{
					return this._root.Min;
				}
			}

			/// <summary>Gets or sets the object that is used to determine equality for the values in the immutable sorted set.</summary>
			/// <returns>The comparer that is used to determine equality for the values in the set.</returns>
			// Token: 0x17000126 RID: 294
			// (get) Token: 0x060005C5 RID: 1477 RVA: 0x0000F7B6 File Offset: 0x0000D9B6
			// (set) Token: 0x060005C6 RID: 1478 RVA: 0x0000F7C0 File Offset: 0x0000D9C0
			public IComparer<T> KeyComparer
			{
				get
				{
					return this._comparer;
				}
				set
				{
					Requires.NotNull<IComparer<T>>(value, "value");
					if (value != this._comparer)
					{
						ImmutableSortedSet<T>.Node node = ImmutableSortedSet<T>.Node.EmptyNode;
						foreach (T key in this)
						{
							bool flag;
							node = node.Add(key, value, out flag);
						}
						this._immutable = null;
						this._comparer = value;
						this.Root = node;
					}
				}
			}

			// Token: 0x17000127 RID: 295
			// (get) Token: 0x060005C7 RID: 1479 RVA: 0x0000F844 File Offset: 0x0000DA44
			internal int Version
			{
				get
				{
					return this._version;
				}
			}

			// Token: 0x17000128 RID: 296
			// (get) Token: 0x060005C8 RID: 1480 RVA: 0x0000F84C File Offset: 0x0000DA4C
			// (set) Token: 0x060005C9 RID: 1481 RVA: 0x0000F854 File Offset: 0x0000DA54
			private ImmutableSortedSet<T>.Node Root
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

			/// <summary>Adds an element to the current set and returns a value to indicate whether the element was successfully added.</summary>
			/// <param name="item">The element to add to the set.</param>
			/// <returns>
			///   <see langword="true" /> if the element is added to the set; <see langword="false" /> if the element is already in the set</returns>
			// Token: 0x060005CA RID: 1482 RVA: 0x0000F87C File Offset: 0x0000DA7C
			public bool Add(T item)
			{
				bool result;
				this.Root = this.Root.Add(item, this._comparer, out result);
				return result;
			}

			/// <summary>Removes the specified set of items from the current set.</summary>
			/// <param name="other">The collection of items to remove from the set.</param>
			// Token: 0x060005CB RID: 1483 RVA: 0x0000F8A4 File Offset: 0x0000DAA4
			public void ExceptWith(IEnumerable<T> other)
			{
				Requires.NotNull<IEnumerable<T>>(other, "other");
				foreach (T key in other)
				{
					bool flag;
					this.Root = this.Root.Remove(key, this._comparer, out flag);
				}
			}

			/// <summary>Modifies the current set so that it contains only elements that are also in a specified collection.</summary>
			/// <param name="other">The collection to compare to the current set.</param>
			// Token: 0x060005CC RID: 1484 RVA: 0x0000F90C File Offset: 0x0000DB0C
			public void IntersectWith(IEnumerable<T> other)
			{
				Requires.NotNull<IEnumerable<T>>(other, "other");
				ImmutableSortedSet<T>.Node node = ImmutableSortedSet<T>.Node.EmptyNode;
				foreach (T t in other)
				{
					if (this.Contains(t))
					{
						bool flag;
						node = node.Add(t, this._comparer, out flag);
					}
				}
				this.Root = node;
			}

			/// <summary>Determines whether the current set is a proper (strict) subset of a specified collection.</summary>
			/// <param name="other">The collection to compare to the current set.</param>
			/// <returns>
			///   <see langword="true" /> if the current set is a proper subset of <paramref name="other" />; otherwise, <see langword="false" />.</returns>
			// Token: 0x060005CD RID: 1485 RVA: 0x0000F980 File Offset: 0x0000DB80
			public bool IsProperSubsetOf(IEnumerable<T> other)
			{
				return this.ToImmutable().IsProperSubsetOf(other);
			}

			/// <summary>Determines whether the current set is a proper (strict) superset of a specified collection.</summary>
			/// <param name="other">The collection to compare to the current set.</param>
			/// <returns>
			///   <see langword="true" /> if the current set is a proper superset of <paramref name="other" />; otherwise, <see langword="false" />.</returns>
			// Token: 0x060005CE RID: 1486 RVA: 0x0000F98E File Offset: 0x0000DB8E
			public bool IsProperSupersetOf(IEnumerable<T> other)
			{
				return this.ToImmutable().IsProperSupersetOf(other);
			}

			/// <summary>Determines whether the current set is a subset of a specified collection.</summary>
			/// <param name="other">The collection is compare to the current set.</param>
			/// <returns>
			///   <see langword="true" /> if the current set is a subset of <paramref name="other" />; otherwise, <see langword="false" />.</returns>
			// Token: 0x060005CF RID: 1487 RVA: 0x0000F99C File Offset: 0x0000DB9C
			public bool IsSubsetOf(IEnumerable<T> other)
			{
				return this.ToImmutable().IsSubsetOf(other);
			}

			/// <summary>Determines whether the current set is a superset of a specified collection.</summary>
			/// <param name="other">The collection to compare to the current set.</param>
			/// <returns>
			///   <see langword="true" /> if the current set is a superset of <paramref name="other" />; otherwise, <see langword="false" />.</returns>
			// Token: 0x060005D0 RID: 1488 RVA: 0x0000F9AA File Offset: 0x0000DBAA
			public bool IsSupersetOf(IEnumerable<T> other)
			{
				return this.ToImmutable().IsSupersetOf(other);
			}

			/// <summary>Determines whether the current set overlaps with the specified collection.</summary>
			/// <param name="other">The collection to compare to the current set.</param>
			/// <returns>
			///   <see langword="true" /> if the current set and <paramref name="other" /> share at least one common element; otherwise, <see langword="false" />.</returns>
			// Token: 0x060005D1 RID: 1489 RVA: 0x0000F9B8 File Offset: 0x0000DBB8
			public bool Overlaps(IEnumerable<T> other)
			{
				return this.ToImmutable().Overlaps(other);
			}

			/// <summary>Determines whether the current set and the specified collection contain the same elements.</summary>
			/// <param name="other">The collection to compare to the current set.</param>
			/// <returns>
			///   <see langword="true" /> if the current set is equal to <paramref name="other" />; otherwise, <see langword="false" />.</returns>
			// Token: 0x060005D2 RID: 1490 RVA: 0x0000F9C6 File Offset: 0x0000DBC6
			public bool SetEquals(IEnumerable<T> other)
			{
				return this.ToImmutable().SetEquals(other);
			}

			/// <summary>Modifies the current set so that it contains only elements that are present either in the current set or in the specified collection, but not both.</summary>
			/// <param name="other">The collection to compare to the current set.</param>
			// Token: 0x060005D3 RID: 1491 RVA: 0x0000F9D4 File Offset: 0x0000DBD4
			public void SymmetricExceptWith(IEnumerable<T> other)
			{
				this.Root = this.ToImmutable().SymmetricExcept(other)._root;
			}

			/// <summary>Modifies the current set so that it contains all elements that are present in both the current set and in the specified collection.</summary>
			/// <param name="other">The collection to compare to the current state.</param>
			// Token: 0x060005D4 RID: 1492 RVA: 0x0000F9F0 File Offset: 0x0000DBF0
			public void UnionWith(IEnumerable<T> other)
			{
				Requires.NotNull<IEnumerable<T>>(other, "other");
				foreach (T key in other)
				{
					bool flag;
					this.Root = this.Root.Add(key, this._comparer, out flag);
				}
			}

			// Token: 0x060005D5 RID: 1493 RVA: 0x0000FA58 File Offset: 0x0000DC58
			void ICollection<!0>.Add(T item)
			{
				this.Add(item);
			}

			/// <summary>Removes all elements from this set.</summary>
			// Token: 0x060005D6 RID: 1494 RVA: 0x0000FA62 File Offset: 0x0000DC62
			public void Clear()
			{
				this.Root = ImmutableSortedSet<T>.Node.EmptyNode;
			}

			/// <summary>Determines whether the set contains the specified object.</summary>
			/// <param name="item">The object to locate in the set.</param>
			/// <returns>
			///   <see langword="true" /> if <paramref name="item" /> is found in the set; otherwise, <see langword="false" />.</returns>
			// Token: 0x060005D7 RID: 1495 RVA: 0x0000FA6F File Offset: 0x0000DC6F
			public bool Contains(T item)
			{
				return this.Root.Contains(item, this._comparer);
			}

			// Token: 0x060005D8 RID: 1496 RVA: 0x0000FA83 File Offset: 0x0000DC83
			void ICollection<!0>.CopyTo(T[] array, int arrayIndex)
			{
				this._root.CopyTo(array, arrayIndex);
			}

			/// <summary>Removes the first occurrence of the specified object from the set.</summary>
			/// <param name="item">The object to remove from the set.</param>
			/// <returns>
			///   <see langword="true" /> if <paramref name="item" /> was removed from the set; <see langword="false" /> if <paramref name="item" /> was not found in the set.</returns>
			// Token: 0x060005D9 RID: 1497 RVA: 0x0000FA94 File Offset: 0x0000DC94
			public bool Remove(T item)
			{
				bool result;
				this.Root = this.Root.Remove(item, this._comparer, out result);
				return result;
			}

			/// <summary>Returns an enumerator that iterates through the set.</summary>
			/// <returns>A enumerator that can be used to iterate through the set.</returns>
			// Token: 0x060005DA RID: 1498 RVA: 0x0000FABC File Offset: 0x0000DCBC
			public ImmutableSortedSet<T>.Enumerator GetEnumerator()
			{
				return this.Root.GetEnumerator(this);
			}

			// Token: 0x060005DB RID: 1499 RVA: 0x0000FACA File Offset: 0x0000DCCA
			IEnumerator<T> IEnumerable<!0>.GetEnumerator()
			{
				return this.Root.GetEnumerator();
			}

			/// <summary>Returns an enumerator that iterates through the collection.</summary>
			/// <returns>A enumerator that can be used to iterate through the collection.</returns>
			// Token: 0x060005DC RID: 1500 RVA: 0x0000FADC File Offset: 0x0000DCDC
			IEnumerator IEnumerable.GetEnumerator()
			{
				return this.GetEnumerator();
			}

			/// <summary>Returns an enumerator that iterates over the immutable sorted set in reverse order.</summary>
			/// <returns>An enumerator that iterates over the set in reverse order.</returns>
			// Token: 0x060005DD RID: 1501 RVA: 0x0000FAE9 File Offset: 0x0000DCE9
			public IEnumerable<T> Reverse()
			{
				return new ImmutableSortedSet<T>.ReverseEnumerable(this._root);
			}

			/// <summary>Creates an immutable sorted set based on the contents of this instance.</summary>
			/// <returns>An immutable set.</returns>
			// Token: 0x060005DE RID: 1502 RVA: 0x0000FAF6 File Offset: 0x0000DCF6
			public ImmutableSortedSet<T> ToImmutable()
			{
				if (this._immutable == null)
				{
					this._immutable = ImmutableSortedSet<T>.Wrap(this.Root, this._comparer);
				}
				return this._immutable;
			}

			/// <summary>Copies the elements of the set to an array, starting at a particular array index.</summary>
			/// <param name="array">The one-dimensional array that is the destination of the elements copied from the set. The array must have zero-based indexing.</param>
			/// <param name="arrayIndex">The zero-based index in <paramref name="array" /> at which copying begins.</param>
			// Token: 0x060005DF RID: 1503 RVA: 0x0000FB1D File Offset: 0x0000DD1D
			void ICollection.CopyTo(Array array, int arrayIndex)
			{
				this.Root.CopyTo(array, arrayIndex);
			}

			/// <summary>Gets a value that indicates whether access to the <see cref="T:System.Collections.ICollection" /> is synchronized (thread-safe).</summary>
			/// <returns>
			///   <see langword="true" /> if access to the <see cref="T:System.Collections.ICollection" /> is synchronized (thread-safe); otherwise, <see langword="false" />.</returns>
			// Token: 0x17000129 RID: 297
			// (get) Token: 0x060005E0 RID: 1504 RVA: 0x0000FB2C File Offset: 0x0000DD2C
			[DebuggerBrowsable(DebuggerBrowsableState.Never)]
			bool ICollection.IsSynchronized
			{
				get
				{
					return false;
				}
			}

			/// <summary>Gets an object that can be used to synchronize access to the <see cref="T:System.Collections.ICollection" />.</summary>
			/// <returns>An object that can be used to synchronize access to the <see cref="T:System.Collections.ICollection" />.</returns>
			// Token: 0x1700012A RID: 298
			// (get) Token: 0x060005E1 RID: 1505 RVA: 0x0000FB2F File Offset: 0x0000DD2F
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

			// Token: 0x040000DB RID: 219
			private ImmutableSortedSet<T>.Node _root = ImmutableSortedSet<T>.Node.EmptyNode;

			// Token: 0x040000DC RID: 220
			private IComparer<T> _comparer = Comparer<T>.Default;

			// Token: 0x040000DD RID: 221
			private ImmutableSortedSet<T> _immutable;

			// Token: 0x040000DE RID: 222
			private int _version;

			// Token: 0x040000DF RID: 223
			private object _syncRoot;
		}

		// Token: 0x0200006B RID: 107
		private class ReverseEnumerable : IEnumerable<!0>, IEnumerable
		{
			// Token: 0x060005E2 RID: 1506 RVA: 0x0000FB51 File Offset: 0x0000DD51
			internal ReverseEnumerable(ImmutableSortedSet<T>.Node root)
			{
				Requires.NotNull<ImmutableSortedSet<T>.Node>(root, "root");
				this._root = root;
			}

			// Token: 0x060005E3 RID: 1507 RVA: 0x0000FB6B File Offset: 0x0000DD6B
			public IEnumerator<T> GetEnumerator()
			{
				return this._root.Reverse();
			}

			// Token: 0x060005E4 RID: 1508 RVA: 0x0000FB78 File Offset: 0x0000DD78
			IEnumerator IEnumerable.GetEnumerator()
			{
				return this.GetEnumerator();
			}

			// Token: 0x040000E0 RID: 224
			private readonly ImmutableSortedSet<T>.Node _root;
		}

		/// <summary>Enumerates the contents of a binary tree.
		/// NuGet package: System.Collections.Immutable (about immutable collections and how to install)</summary>
		/// <typeparam name="T" />
		// Token: 0x0200006C RID: 108
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		public struct Enumerator : IEnumerator<!0>, IDisposable, IEnumerator, ISecurePooledObjectUser, IStrongEnumerator<T>
		{
			// Token: 0x060005E5 RID: 1509 RVA: 0x0000FB80 File Offset: 0x0000DD80
			internal Enumerator(ImmutableSortedSet<T>.Node root, ImmutableSortedSet<T>.Builder builder = null, bool reverse = false)
			{
				Requires.NotNull<ImmutableSortedSet<T>.Node>(root, "root");
				this._root = root;
				this._builder = builder;
				this._current = null;
				this._reverse = reverse;
				this._enumeratingBuilderVersion = ((builder != null) ? builder.Version : -1);
				this._poolUserId = SecureObjectPool.NewId();
				this._stack = null;
				if (!ImmutableSortedSet<T>.Enumerator.s_enumeratingStacks.TryTake(this, out this._stack))
				{
					this._stack = ImmutableSortedSet<T>.Enumerator.s_enumeratingStacks.PrepNew(this, new Stack<RefAsValueType<ImmutableSortedSet<T>.Node>>(root.Height));
				}
				this.PushNext(this._root);
			}

			// Token: 0x1700012B RID: 299
			// (get) Token: 0x060005E6 RID: 1510 RVA: 0x0000FC1D File Offset: 0x0000DE1D
			int ISecurePooledObjectUser.PoolUserId
			{
				get
				{
					return this._poolUserId;
				}
			}

			/// <summary>Gets the element at the current position of the enumerator.
			/// NuGet package: System.Collections.Immutable (about immutable collections and how to install)</summary>
			/// <returns>The element at the current position of the enumerator.</returns>
			// Token: 0x1700012C RID: 300
			// (get) Token: 0x060005E7 RID: 1511 RVA: 0x0000FC25 File Offset: 0x0000DE25
			public T Current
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

			/// <summary>The current element.</summary>
			// Token: 0x1700012D RID: 301
			// (get) Token: 0x060005E8 RID: 1512 RVA: 0x0000FC46 File Offset: 0x0000DE46
			object IEnumerator.Current
			{
				get
				{
					return this.Current;
				}
			}

			/// <summary>Releases the resources used by the current instance of the <see cref="T:System.Collections.Immutable.ImmutableSortedSet`1.Enumerator" /> class.
			/// NuGet package: System.Collections.Immutable (about immutable collections and how to install)</summary>
			// Token: 0x060005E9 RID: 1513 RVA: 0x0000FC54 File Offset: 0x0000DE54
			public void Dispose()
			{
				this._root = null;
				this._current = null;
				Stack<RefAsValueType<ImmutableSortedSet<T>.Node>> stack;
				if (this._stack != null && this._stack.TryUse<ImmutableSortedSet<T>.Enumerator>(ref this, out stack))
				{
					stack.ClearFastWhenEmpty<RefAsValueType<ImmutableSortedSet<T>.Node>>();
					ImmutableSortedSet<T>.Enumerator.s_enumeratingStacks.TryAdd(this, this._stack);
					this._stack = null;
				}
			}

			/// <summary>Advances the enumerator to the next element of the immutable sorted set.
			/// NuGet package: System.Collections.Immutable (about immutable collections and how to install)</summary>
			/// <returns>
			///   <see langword="true" /> if the enumerator was successfully advanced to the next element; <see langword="false" /> if the enumerator has passed the end of the sorted set.</returns>
			// Token: 0x060005EA RID: 1514 RVA: 0x0000FCAC File Offset: 0x0000DEAC
			public bool MoveNext()
			{
				this.ThrowIfDisposed();
				this.ThrowIfChanged();
				Stack<RefAsValueType<ImmutableSortedSet<T>.Node>> stack = this._stack.Use<ImmutableSortedSet<T>.Enumerator>(ref this);
				if (stack.Count > 0)
				{
					ImmutableSortedSet<T>.Node value = stack.Pop().Value;
					this._current = value;
					this.PushNext(this._reverse ? value.Left : value.Right);
					return true;
				}
				this._current = null;
				return false;
			}

			/// <summary>Sets the enumerator to its initial position, which is before the first element in the immutable sorted set.
			/// NuGet package: System.Collections.Immutable (about immutable collections and how to install)</summary>
			// Token: 0x060005EB RID: 1515 RVA: 0x0000FD14 File Offset: 0x0000DF14
			public void Reset()
			{
				this.ThrowIfDisposed();
				this._enumeratingBuilderVersion = ((this._builder != null) ? this._builder.Version : -1);
				this._current = null;
				Stack<RefAsValueType<ImmutableSortedSet<T>.Node>> stack = this._stack.Use<ImmutableSortedSet<T>.Enumerator>(ref this);
				stack.ClearFastWhenEmpty<RefAsValueType<ImmutableSortedSet<T>.Node>>();
				this.PushNext(this._root);
			}

			// Token: 0x060005EC RID: 1516 RVA: 0x0000FD69 File Offset: 0x0000DF69
			private void ThrowIfDisposed()
			{
				if (this._root == null || (this._stack != null && !this._stack.IsOwned<ImmutableSortedSet<T>.Enumerator>(ref this)))
				{
					Requires.FailObjectDisposed<ImmutableSortedSet<T>.Enumerator>(this);
				}
			}

			// Token: 0x060005ED RID: 1517 RVA: 0x0000FD94 File Offset: 0x0000DF94
			private void ThrowIfChanged()
			{
				if (this._builder != null && this._builder.Version != this._enumeratingBuilderVersion)
				{
					throw new InvalidOperationException(SR.CollectionModifiedDuringEnumeration);
				}
			}

			// Token: 0x060005EE RID: 1518 RVA: 0x0000FDBC File Offset: 0x0000DFBC
			private void PushNext(ImmutableSortedSet<T>.Node node)
			{
				Requires.NotNull<ImmutableSortedSet<T>.Node>(node, "node");
				Stack<RefAsValueType<ImmutableSortedSet<T>.Node>> stack = this._stack.Use<ImmutableSortedSet<T>.Enumerator>(ref this);
				while (!node.IsEmpty)
				{
					stack.Push(new RefAsValueType<ImmutableSortedSet<T>.Node>(node));
					node = (this._reverse ? node.Right : node.Left);
				}
			}

			// Token: 0x040000E1 RID: 225
			private static readonly SecureObjectPool<Stack<RefAsValueType<ImmutableSortedSet<T>.Node>>, ImmutableSortedSet<T>.Enumerator> s_enumeratingStacks = new SecureObjectPool<Stack<RefAsValueType<ImmutableSortedSet<T>.Node>>, ImmutableSortedSet<T>.Enumerator>();

			// Token: 0x040000E2 RID: 226
			private readonly ImmutableSortedSet<T>.Builder _builder;

			// Token: 0x040000E3 RID: 227
			private readonly int _poolUserId;

			// Token: 0x040000E4 RID: 228
			private readonly bool _reverse;

			// Token: 0x040000E5 RID: 229
			private ImmutableSortedSet<T>.Node _root;

			// Token: 0x040000E6 RID: 230
			private SecurePooledObject<Stack<RefAsValueType<ImmutableSortedSet<T>.Node>>> _stack;

			// Token: 0x040000E7 RID: 231
			private ImmutableSortedSet<T>.Node _current;

			// Token: 0x040000E8 RID: 232
			private int _enumeratingBuilderVersion;
		}

		// Token: 0x0200006D RID: 109
		[DebuggerDisplay("{_key}")]
		internal sealed class Node : IBinaryTree<!0>, IBinaryTree, IEnumerable<!0>, IEnumerable
		{
			// Token: 0x060005F0 RID: 1520 RVA: 0x0000FE1B File Offset: 0x0000E01B
			private Node()
			{
				this._frozen = true;
			}

			// Token: 0x060005F1 RID: 1521 RVA: 0x0000FE2C File Offset: 0x0000E02C
			private Node(T key, ImmutableSortedSet<T>.Node left, ImmutableSortedSet<T>.Node right, bool frozen = false)
			{
				Requires.NotNull<ImmutableSortedSet<T>.Node>(left, "left");
				Requires.NotNull<ImmutableSortedSet<T>.Node>(right, "right");
				this._key = key;
				this._left = left;
				this._right = right;
				this._height = checked(1 + Math.Max(left._height, right._height));
				this._count = 1 + left._count + right._count;
				this._frozen = frozen;
			}

			// Token: 0x1700012E RID: 302
			// (get) Token: 0x060005F2 RID: 1522 RVA: 0x0000FEA1 File Offset: 0x0000E0A1
			public bool IsEmpty
			{
				get
				{
					return this._left == null;
				}
			}

			// Token: 0x1700012F RID: 303
			// (get) Token: 0x060005F3 RID: 1523 RVA: 0x0000FEAC File Offset: 0x0000E0AC
			public int Height
			{
				get
				{
					return (int)this._height;
				}
			}

			// Token: 0x17000130 RID: 304
			// (get) Token: 0x060005F4 RID: 1524 RVA: 0x0000FEB4 File Offset: 0x0000E0B4
			public ImmutableSortedSet<T>.Node Left
			{
				get
				{
					return this._left;
				}
			}

			// Token: 0x17000131 RID: 305
			// (get) Token: 0x060005F5 RID: 1525 RVA: 0x0000FEBC File Offset: 0x0000E0BC
			IBinaryTree IBinaryTree.Left
			{
				get
				{
					return this._left;
				}
			}

			// Token: 0x17000132 RID: 306
			// (get) Token: 0x060005F6 RID: 1526 RVA: 0x0000FEC4 File Offset: 0x0000E0C4
			public ImmutableSortedSet<T>.Node Right
			{
				get
				{
					return this._right;
				}
			}

			// Token: 0x17000133 RID: 307
			// (get) Token: 0x060005F7 RID: 1527 RVA: 0x0000FECC File Offset: 0x0000E0CC
			IBinaryTree IBinaryTree.Right
			{
				get
				{
					return this._right;
				}
			}

			// Token: 0x17000134 RID: 308
			// (get) Token: 0x060005F8 RID: 1528 RVA: 0x0000FED4 File Offset: 0x0000E0D4
			IBinaryTree<T> IBinaryTree<!0>.Left
			{
				get
				{
					return this._left;
				}
			}

			// Token: 0x17000135 RID: 309
			// (get) Token: 0x060005F9 RID: 1529 RVA: 0x0000FEDC File Offset: 0x0000E0DC
			IBinaryTree<T> IBinaryTree<!0>.Right
			{
				get
				{
					return this._right;
				}
			}

			// Token: 0x17000136 RID: 310
			// (get) Token: 0x060005FA RID: 1530 RVA: 0x0000FEE4 File Offset: 0x0000E0E4
			public T Value
			{
				get
				{
					return this._key;
				}
			}

			// Token: 0x17000137 RID: 311
			// (get) Token: 0x060005FB RID: 1531 RVA: 0x0000FEEC File Offset: 0x0000E0EC
			public int Count
			{
				get
				{
					return this._count;
				}
			}

			// Token: 0x17000138 RID: 312
			// (get) Token: 0x060005FC RID: 1532 RVA: 0x0000FEF4 File Offset: 0x0000E0F4
			internal T Key
			{
				get
				{
					return this._key;
				}
			}

			// Token: 0x17000139 RID: 313
			// (get) Token: 0x060005FD RID: 1533 RVA: 0x0000FEFC File Offset: 0x0000E0FC
			internal T Max
			{
				get
				{
					if (this.IsEmpty)
					{
						return default(T);
					}
					ImmutableSortedSet<T>.Node node = this;
					while (!node._right.IsEmpty)
					{
						node = node._right;
					}
					return node._key;
				}
			}

			// Token: 0x1700013A RID: 314
			// (get) Token: 0x060005FE RID: 1534 RVA: 0x0000FF3C File Offset: 0x0000E13C
			internal T Min
			{
				get
				{
					if (this.IsEmpty)
					{
						return default(T);
					}
					ImmutableSortedSet<T>.Node node = this;
					while (!node._left.IsEmpty)
					{
						node = node._left;
					}
					return node._key;
				}
			}

			// Token: 0x1700013B RID: 315
			internal T this[int index]
			{
				get
				{
					Requires.Range(index >= 0 && index < this.Count, "index", null);
					if (index < this._left._count)
					{
						return this._left[index];
					}
					if (index > this._left._count)
					{
						return this._right[index - this._left._count - 1];
					}
					return this._key;
				}
			}

			// Token: 0x06000600 RID: 1536 RVA: 0x0000FFF0 File Offset: 0x0000E1F0
			internal ref readonly T ItemRef(int index)
			{
				Requires.Range(index >= 0 && index < this.Count, "index", null);
				if (index < this._left._count)
				{
					return this._left.ItemRef(index);
				}
				if (index > this._left._count)
				{
					return this._right.ItemRef(index - this._left._count - 1);
				}
				return ref this._key;
			}

			// Token: 0x06000601 RID: 1537 RVA: 0x00010062 File Offset: 0x0000E262
			public ImmutableSortedSet<T>.Enumerator GetEnumerator()
			{
				return new ImmutableSortedSet<T>.Enumerator(this, null, false);
			}

			// Token: 0x06000602 RID: 1538 RVA: 0x0001006C File Offset: 0x0000E26C
			[ExcludeFromCodeCoverage]
			IEnumerator<T> IEnumerable<!0>.GetEnumerator()
			{
				return this.GetEnumerator();
			}

			// Token: 0x06000603 RID: 1539 RVA: 0x00010079 File Offset: 0x0000E279
			[ExcludeFromCodeCoverage]
			IEnumerator IEnumerable.GetEnumerator()
			{
				return this.GetEnumerator();
			}

			// Token: 0x06000604 RID: 1540 RVA: 0x00010086 File Offset: 0x0000E286
			internal ImmutableSortedSet<T>.Enumerator GetEnumerator(ImmutableSortedSet<T>.Builder builder)
			{
				return new ImmutableSortedSet<T>.Enumerator(this, builder, false);
			}

			// Token: 0x06000605 RID: 1541 RVA: 0x00010090 File Offset: 0x0000E290
			internal void CopyTo(T[] array, int arrayIndex)
			{
				Requires.NotNull<T[]>(array, "array");
				Requires.Range(arrayIndex >= 0, "arrayIndex", null);
				Requires.Range(array.Length >= arrayIndex + this.Count, "arrayIndex", null);
				foreach (T t in this)
				{
					array[arrayIndex++] = t;
				}
			}

			// Token: 0x06000606 RID: 1542 RVA: 0x0001011C File Offset: 0x0000E31C
			internal void CopyTo(Array array, int arrayIndex)
			{
				Requires.NotNull<Array>(array, "array");
				Requires.Range(arrayIndex >= 0, "arrayIndex", null);
				Requires.Range(array.Length >= arrayIndex + this.Count, "arrayIndex", null);
				foreach (T t in this)
				{
					array.SetValue(t, arrayIndex++);
				}
			}

			// Token: 0x06000607 RID: 1543 RVA: 0x000101B0 File Offset: 0x0000E3B0
			internal ImmutableSortedSet<T>.Node Add(T key, IComparer<T> comparer, out bool mutated)
			{
				Requires.NotNull<IComparer<T>>(comparer, "comparer");
				if (this.IsEmpty)
				{
					mutated = true;
					return new ImmutableSortedSet<T>.Node(key, this, this, false);
				}
				ImmutableSortedSet<T>.Node node = this;
				int num = comparer.Compare(key, this._key);
				if (num > 0)
				{
					ImmutableSortedSet<T>.Node right = this._right.Add(key, comparer, out mutated);
					if (mutated)
					{
						node = this.Mutate(null, right);
					}
				}
				else
				{
					if (num >= 0)
					{
						mutated = false;
						return this;
					}
					ImmutableSortedSet<T>.Node left = this._left.Add(key, comparer, out mutated);
					if (mutated)
					{
						node = this.Mutate(left, null);
					}
				}
				if (!mutated)
				{
					return node;
				}
				return ImmutableSortedSet<T>.Node.MakeBalanced(node);
			}

			// Token: 0x06000608 RID: 1544 RVA: 0x00010244 File Offset: 0x0000E444
			internal ImmutableSortedSet<T>.Node Remove(T key, IComparer<T> comparer, out bool mutated)
			{
				Requires.NotNull<IComparer<T>>(comparer, "comparer");
				if (this.IsEmpty)
				{
					mutated = false;
					return this;
				}
				ImmutableSortedSet<T>.Node node = this;
				int num = comparer.Compare(key, this._key);
				if (num == 0)
				{
					mutated = true;
					if (this._right.IsEmpty && this._left.IsEmpty)
					{
						node = ImmutableSortedSet<T>.Node.EmptyNode;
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
						ImmutableSortedSet<T>.Node node2 = this._right;
						while (!node2._left.IsEmpty)
						{
							node2 = node2._left;
						}
						bool flag;
						ImmutableSortedSet<T>.Node right = this._right.Remove(node2._key, comparer, out flag);
						node = node2.Mutate(this._left, right);
					}
				}
				else if (num < 0)
				{
					ImmutableSortedSet<T>.Node left = this._left.Remove(key, comparer, out mutated);
					if (mutated)
					{
						node = this.Mutate(left, null);
					}
				}
				else
				{
					ImmutableSortedSet<T>.Node right2 = this._right.Remove(key, comparer, out mutated);
					if (mutated)
					{
						node = this.Mutate(null, right2);
					}
				}
				if (!node.IsEmpty)
				{
					return ImmutableSortedSet<T>.Node.MakeBalanced(node);
				}
				return node;
			}

			// Token: 0x06000609 RID: 1545 RVA: 0x00010389 File Offset: 0x0000E589
			internal bool Contains(T key, IComparer<T> comparer)
			{
				Requires.NotNull<IComparer<T>>(comparer, "comparer");
				return !this.Search(key, comparer).IsEmpty;
			}

			// Token: 0x0600060A RID: 1546 RVA: 0x000103A6 File Offset: 0x0000E5A6
			internal void Freeze()
			{
				if (!this._frozen)
				{
					this._left.Freeze();
					this._right.Freeze();
					this._frozen = true;
				}
			}

			// Token: 0x0600060B RID: 1547 RVA: 0x000103D0 File Offset: 0x0000E5D0
			internal ImmutableSortedSet<T>.Node Search(T key, IComparer<T> comparer)
			{
				Requires.NotNull<IComparer<T>>(comparer, "comparer");
				if (this.IsEmpty)
				{
					return this;
				}
				int num = comparer.Compare(key, this._key);
				if (num == 0)
				{
					return this;
				}
				if (num > 0)
				{
					return this._right.Search(key, comparer);
				}
				return this._left.Search(key, comparer);
			}

			// Token: 0x0600060C RID: 1548 RVA: 0x00010424 File Offset: 0x0000E624
			internal int IndexOf(T key, IComparer<T> comparer)
			{
				Requires.NotNull<IComparer<T>>(comparer, "comparer");
				if (this.IsEmpty)
				{
					return -1;
				}
				int num = comparer.Compare(key, this._key);
				if (num == 0)
				{
					return this._left.Count;
				}
				if (num > 0)
				{
					int num2 = this._right.IndexOf(key, comparer);
					bool flag = num2 < 0;
					if (flag)
					{
						num2 = ~num2;
					}
					num2 = this._left.Count + 1 + num2;
					if (flag)
					{
						num2 = ~num2;
					}
					return num2;
				}
				return this._left.IndexOf(key, comparer);
			}

			// Token: 0x0600060D RID: 1549 RVA: 0x000104A5 File Offset: 0x0000E6A5
			internal IEnumerator<T> Reverse()
			{
				return new ImmutableSortedSet<T>.Enumerator(this, null, true);
			}

			// Token: 0x0600060E RID: 1550 RVA: 0x000104B4 File Offset: 0x0000E6B4
			private static ImmutableSortedSet<T>.Node RotateLeft(ImmutableSortedSet<T>.Node tree)
			{
				Requires.NotNull<ImmutableSortedSet<T>.Node>(tree, "tree");
				if (tree._right.IsEmpty)
				{
					return tree;
				}
				ImmutableSortedSet<T>.Node right = tree._right;
				return right.Mutate(tree.Mutate(null, right._left), null);
			}

			// Token: 0x0600060F RID: 1551 RVA: 0x000104F8 File Offset: 0x0000E6F8
			private static ImmutableSortedSet<T>.Node RotateRight(ImmutableSortedSet<T>.Node tree)
			{
				Requires.NotNull<ImmutableSortedSet<T>.Node>(tree, "tree");
				if (tree._left.IsEmpty)
				{
					return tree;
				}
				ImmutableSortedSet<T>.Node left = tree._left;
				return left.Mutate(null, tree.Mutate(left._right, null));
			}

			// Token: 0x06000610 RID: 1552 RVA: 0x0001053C File Offset: 0x0000E73C
			private static ImmutableSortedSet<T>.Node DoubleLeft(ImmutableSortedSet<T>.Node tree)
			{
				Requires.NotNull<ImmutableSortedSet<T>.Node>(tree, "tree");
				if (tree._right.IsEmpty)
				{
					return tree;
				}
				ImmutableSortedSet<T>.Node tree2 = tree.Mutate(null, ImmutableSortedSet<T>.Node.RotateRight(tree._right));
				return ImmutableSortedSet<T>.Node.RotateLeft(tree2);
			}

			// Token: 0x06000611 RID: 1553 RVA: 0x0001057C File Offset: 0x0000E77C
			private static ImmutableSortedSet<T>.Node DoubleRight(ImmutableSortedSet<T>.Node tree)
			{
				Requires.NotNull<ImmutableSortedSet<T>.Node>(tree, "tree");
				if (tree._left.IsEmpty)
				{
					return tree;
				}
				ImmutableSortedSet<T>.Node tree2 = tree.Mutate(ImmutableSortedSet<T>.Node.RotateLeft(tree._left), null);
				return ImmutableSortedSet<T>.Node.RotateRight(tree2);
			}

			// Token: 0x06000612 RID: 1554 RVA: 0x000105BC File Offset: 0x0000E7BC
			private static int Balance(ImmutableSortedSet<T>.Node tree)
			{
				Requires.NotNull<ImmutableSortedSet<T>.Node>(tree, "tree");
				return (int)(tree._right._height - tree._left._height);
			}

			// Token: 0x06000613 RID: 1555 RVA: 0x000105E0 File Offset: 0x0000E7E0
			private static bool IsRightHeavy(ImmutableSortedSet<T>.Node tree)
			{
				Requires.NotNull<ImmutableSortedSet<T>.Node>(tree, "tree");
				return ImmutableSortedSet<T>.Node.Balance(tree) >= 2;
			}

			// Token: 0x06000614 RID: 1556 RVA: 0x000105F9 File Offset: 0x0000E7F9
			private static bool IsLeftHeavy(ImmutableSortedSet<T>.Node tree)
			{
				Requires.NotNull<ImmutableSortedSet<T>.Node>(tree, "tree");
				return ImmutableSortedSet<T>.Node.Balance(tree) <= -2;
			}

			// Token: 0x06000615 RID: 1557 RVA: 0x00010614 File Offset: 0x0000E814
			private static ImmutableSortedSet<T>.Node MakeBalanced(ImmutableSortedSet<T>.Node tree)
			{
				Requires.NotNull<ImmutableSortedSet<T>.Node>(tree, "tree");
				if (ImmutableSortedSet<T>.Node.IsRightHeavy(tree))
				{
					if (ImmutableSortedSet<T>.Node.Balance(tree._right) >= 0)
					{
						return ImmutableSortedSet<T>.Node.RotateLeft(tree);
					}
					return ImmutableSortedSet<T>.Node.DoubleLeft(tree);
				}
				else
				{
					if (!ImmutableSortedSet<T>.Node.IsLeftHeavy(tree))
					{
						return tree;
					}
					if (ImmutableSortedSet<T>.Node.Balance(tree._left) <= 0)
					{
						return ImmutableSortedSet<T>.Node.RotateRight(tree);
					}
					return ImmutableSortedSet<T>.Node.DoubleRight(tree);
				}
			}

			// Token: 0x06000616 RID: 1558 RVA: 0x00010678 File Offset: 0x0000E878
			internal static ImmutableSortedSet<T>.Node NodeTreeFromList(IOrderedCollection<T> items, int start, int length)
			{
				Requires.NotNull<IOrderedCollection<T>>(items, "items");
				if (length == 0)
				{
					return ImmutableSortedSet<T>.Node.EmptyNode;
				}
				int num = (length - 1) / 2;
				int num2 = length - 1 - num;
				ImmutableSortedSet<T>.Node left = ImmutableSortedSet<T>.Node.NodeTreeFromList(items, start, num2);
				ImmutableSortedSet<T>.Node right = ImmutableSortedSet<T>.Node.NodeTreeFromList(items, start + num2 + 1, num);
				return new ImmutableSortedSet<T>.Node(items[start + num2], left, right, true);
			}

			// Token: 0x06000617 RID: 1559 RVA: 0x000106CC File Offset: 0x0000E8CC
			private ImmutableSortedSet<T>.Node Mutate(ImmutableSortedSet<T>.Node left = null, ImmutableSortedSet<T>.Node right = null)
			{
				if (this._frozen)
				{
					return new ImmutableSortedSet<T>.Node(this._key, left ?? this._left, right ?? this._right, false);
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
				this._count = 1 + this._left._count + this._right._count;
				return this;
			}

			// Token: 0x040000E9 RID: 233
			internal static readonly ImmutableSortedSet<T>.Node EmptyNode = new ImmutableSortedSet<T>.Node();

			// Token: 0x040000EA RID: 234
			private readonly T _key;

			// Token: 0x040000EB RID: 235
			private bool _frozen;

			// Token: 0x040000EC RID: 236
			private byte _height;

			// Token: 0x040000ED RID: 237
			private int _count;

			// Token: 0x040000EE RID: 238
			private ImmutableSortedSet<T>.Node _left;

			// Token: 0x040000EF RID: 239
			private ImmutableSortedSet<T>.Node _right;
		}
	}
}
