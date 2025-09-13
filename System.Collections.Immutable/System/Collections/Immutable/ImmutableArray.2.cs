using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Linq;
using System.Runtime.Versioning;

namespace System.Collections.Immutable
{
	/// <summary>Represents an array that is immutable; meaning it cannot be changed once it is created.
	/// NuGet package: System.Collections.Immutable (about immutable collections and how to install)</summary>
	/// <typeparam name="T">The type of element stored by the array.</typeparam>
	// Token: 0x0200001E RID: 30
	[DebuggerDisplay("{DebuggerDisplay,nq}")]
	[NonVersionable]
	public struct ImmutableArray<T> : IReadOnlyList<T>, IReadOnlyCollection<T>, IEnumerable<T>, IEnumerable, IList<T>, ICollection<T>, IEquatable<ImmutableArray<T>>, IList, ICollection, IImmutableArray, IStructuralComparable, IStructuralEquatable, IImmutableList<T>
	{
		// Token: 0x17000028 RID: 40
		T IList<!0>.this[int index]
		{
			get
			{
				ImmutableArray<T> immutableArray = this;
				immutableArray.ThrowInvalidOperationIfNotInitialized();
				return immutableArray[index];
			}
			set
			{
				throw new NotSupportedException();
			}
		}

		// Token: 0x17000029 RID: 41
		// (get) Token: 0x06000101 RID: 257 RVA: 0x00004022 File Offset: 0x00002222
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		bool ICollection<!0>.IsReadOnly
		{
			get
			{
				return true;
			}
		}

		// Token: 0x1700002A RID: 42
		// (get) Token: 0x06000102 RID: 258 RVA: 0x00004028 File Offset: 0x00002228
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		int ICollection<!0>.Count
		{
			get
			{
				ImmutableArray<T> immutableArray = this;
				immutableArray.ThrowInvalidOperationIfNotInitialized();
				return immutableArray.Length;
			}
		}

		// Token: 0x1700002B RID: 43
		// (get) Token: 0x06000103 RID: 259 RVA: 0x0000404C File Offset: 0x0000224C
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		int IReadOnlyCollection<!0>.Count
		{
			get
			{
				ImmutableArray<T> immutableArray = this;
				immutableArray.ThrowInvalidOperationIfNotInitialized();
				return immutableArray.Length;
			}
		}

		// Token: 0x1700002C RID: 44
		T IReadOnlyList<!0>.this[int index]
		{
			get
			{
				ImmutableArray<T> immutableArray = this;
				immutableArray.ThrowInvalidOperationIfNotInitialized();
				return immutableArray[index];
			}
		}

		/// <summary>Creates a new read-only span over this immutable array.</summary>
		/// <returns>The read-only span representation of this immutable array.</returns>
		// Token: 0x06000105 RID: 261 RVA: 0x00004093 File Offset: 0x00002293
		public ReadOnlySpan<T> AsSpan()
		{
			return new ReadOnlySpan<T>(this.array);
		}

		/// <summary>Creates a new read-only memory region over this immutable array.</summary>
		/// <returns>The read-only memory representation of this immutable array.</returns>
		// Token: 0x06000106 RID: 262 RVA: 0x000040A0 File Offset: 0x000022A0
		public ReadOnlyMemory<T> AsMemory()
		{
			return new ReadOnlyMemory<T>(this.array);
		}

		/// <summary>Searches the array for the specified item.</summary>
		/// <param name="item">The item to search for.</param>
		/// <returns>The zero-based index position of the item if it is found, or -1 if it is not.</returns>
		// Token: 0x06000107 RID: 263 RVA: 0x000040B0 File Offset: 0x000022B0
		public int IndexOf(T item)
		{
			ImmutableArray<T> immutableArray = this;
			return immutableArray.IndexOf(item, 0, immutableArray.Length, EqualityComparer<T>.Default);
		}

		/// <summary>Searches the array for the specified item.</summary>
		/// <param name="item">The item to search for.</param>
		/// <param name="startIndex">The index at which to begin the search.</param>
		/// <param name="equalityComparer">The equality comparer to use in the search.</param>
		/// <returns>The zero-based index position of the item if it is found, or -1 if it is not.</returns>
		// Token: 0x06000108 RID: 264 RVA: 0x000040DC File Offset: 0x000022DC
		public int IndexOf(T item, int startIndex, IEqualityComparer<T> equalityComparer)
		{
			ImmutableArray<T> immutableArray = this;
			return immutableArray.IndexOf(item, startIndex, immutableArray.Length - startIndex, equalityComparer);
		}

		/// <summary>Searches the array for the specified item.</summary>
		/// <param name="item">The item to search for.</param>
		/// <param name="startIndex">The index at which to begin the search.</param>
		/// <returns>The zero-based index position of the item if it is found, or -1 if it is not.</returns>
		// Token: 0x06000109 RID: 265 RVA: 0x00004104 File Offset: 0x00002304
		public int IndexOf(T item, int startIndex)
		{
			ImmutableArray<T> immutableArray = this;
			return immutableArray.IndexOf(item, startIndex, immutableArray.Length - startIndex, EqualityComparer<T>.Default);
		}

		/// <summary>Searches the array for the specified item.</summary>
		/// <param name="item">The item to search for.</param>
		/// <param name="startIndex">The index at which to begin the search.</param>
		/// <param name="count">The number of elements to search.</param>
		/// <returns>The zero-based index position of the item if it is found, or -1 if it is not.</returns>
		// Token: 0x0600010A RID: 266 RVA: 0x0000412F File Offset: 0x0000232F
		public int IndexOf(T item, int startIndex, int count)
		{
			return this.IndexOf(item, startIndex, count, EqualityComparer<T>.Default);
		}

		/// <summary>Searches the array for the specified item.</summary>
		/// <param name="item">The item to search for.</param>
		/// <param name="startIndex">The index at which to begin the search.</param>
		/// <param name="count">The number of elements to search.</param>
		/// <param name="equalityComparer">The equality comparer to use in the search.</param>
		/// <returns>The zero-based index position of the item if it is found, or -1 if it is not.</returns>
		// Token: 0x0600010B RID: 267 RVA: 0x00004140 File Offset: 0x00002340
		public int IndexOf(T item, int startIndex, int count, IEqualityComparer<T> equalityComparer)
		{
			ImmutableArray<T> immutableArray = this;
			immutableArray.ThrowNullRefIfNotInitialized();
			if (count == 0 && startIndex == 0)
			{
				return -1;
			}
			Requires.Range(startIndex >= 0 && startIndex < immutableArray.Length, "startIndex", null);
			Requires.Range(count >= 0 && startIndex + count <= immutableArray.Length, "count", null);
			equalityComparer = (equalityComparer ?? EqualityComparer<T>.Default);
			if (equalityComparer == EqualityComparer<T>.Default)
			{
				return Array.IndexOf<T>(immutableArray.array, item, startIndex, count);
			}
			for (int i = startIndex; i < startIndex + count; i++)
			{
				if (equalityComparer.Equals(immutableArray.array[i], item))
				{
					return i;
				}
			}
			return -1;
		}

		/// <summary>Searches the array for the specified item; starting at the end of the array.</summary>
		/// <param name="item">The item to search for.</param>
		/// <returns>The 0-based index into the array where the item was found; or -1 if it could not be found.</returns>
		// Token: 0x0600010C RID: 268 RVA: 0x000041EC File Offset: 0x000023EC
		public int LastIndexOf(T item)
		{
			ImmutableArray<T> immutableArray = this;
			if (immutableArray.Length == 0)
			{
				return -1;
			}
			return immutableArray.LastIndexOf(item, immutableArray.Length - 1, immutableArray.Length, EqualityComparer<T>.Default);
		}

		/// <summary>Searches the array for the specified item; starting at the end of the array.</summary>
		/// <param name="item">The item to search for.</param>
		/// <param name="startIndex">The index at which to begin the search.</param>
		/// <returns>The 0-based index into the array where the item was found; or -1 if it could not be found.</returns>
		// Token: 0x0600010D RID: 269 RVA: 0x00004228 File Offset: 0x00002428
		public int LastIndexOf(T item, int startIndex)
		{
			ImmutableArray<T> immutableArray = this;
			if (immutableArray.Length == 0 && startIndex == 0)
			{
				return -1;
			}
			return immutableArray.LastIndexOf(item, startIndex, startIndex + 1, EqualityComparer<T>.Default);
		}

		/// <summary>Searches the array for the specified item; starting at the end of the array.</summary>
		/// <param name="item">The item to search for.</param>
		/// <param name="startIndex">The index at which to begin the search.</param>
		/// <param name="count">The number of elements to search.</param>
		/// <returns>The 0-based index into the array where the item was found; or -1 if it could not be found.</returns>
		// Token: 0x0600010E RID: 270 RVA: 0x0000425B File Offset: 0x0000245B
		public int LastIndexOf(T item, int startIndex, int count)
		{
			return this.LastIndexOf(item, startIndex, count, EqualityComparer<T>.Default);
		}

		/// <summary>Searches the array for the specified item; starting at the end of the array.</summary>
		/// <param name="item">The item to search for.</param>
		/// <param name="startIndex">The index at which to begin the search.</param>
		/// <param name="count">The number of elements to search.</param>
		/// <param name="equalityComparer">The equality comparer to use in the search.</param>
		/// <returns>The 0-based index into the array where the item was found; or -1 if it could not be found.</returns>
		// Token: 0x0600010F RID: 271 RVA: 0x0000426C File Offset: 0x0000246C
		public int LastIndexOf(T item, int startIndex, int count, IEqualityComparer<T> equalityComparer)
		{
			ImmutableArray<T> immutableArray = this;
			immutableArray.ThrowNullRefIfNotInitialized();
			if (startIndex == 0 && count == 0)
			{
				return -1;
			}
			Requires.Range(startIndex >= 0 && startIndex < immutableArray.Length, "startIndex", null);
			Requires.Range(count >= 0 && startIndex - count + 1 >= 0, "count", null);
			equalityComparer = (equalityComparer ?? EqualityComparer<T>.Default);
			if (equalityComparer == EqualityComparer<T>.Default)
			{
				return Array.LastIndexOf<T>(immutableArray.array, item, startIndex, count);
			}
			for (int i = startIndex; i >= startIndex - count + 1; i--)
			{
				if (equalityComparer.Equals(item, immutableArray.array[i]))
				{
					return i;
				}
			}
			return -1;
		}

		/// <summary>Determines whether the specified item exists in the array.</summary>
		/// <param name="item">The item to search for.</param>
		/// <returns>
		///   <see langword="true" /> if the specified item was found in the array; otherwise <see langword="false" />.</returns>
		// Token: 0x06000110 RID: 272 RVA: 0x00004316 File Offset: 0x00002516
		public bool Contains(T item)
		{
			return this.IndexOf(item) >= 0;
		}

		/// <summary>Returns a new array with the specified value inserted at the specified position.</summary>
		/// <param name="index">The 0-based index into the array at which the new item should be added.</param>
		/// <param name="item">The item to insert at the start of the array.</param>
		/// <returns>A new array with the item inserted at the specified index.</returns>
		// Token: 0x06000111 RID: 273 RVA: 0x00004328 File Offset: 0x00002528
		public ImmutableArray<T> Insert(int index, T item)
		{
			ImmutableArray<T> immutableArray = this;
			immutableArray.ThrowNullRefIfNotInitialized();
			Requires.Range(index >= 0 && index <= immutableArray.Length, "index", null);
			if (immutableArray.Length == 0)
			{
				return ImmutableArray.Create<T>(item);
			}
			T[] array = new T[immutableArray.Length + 1];
			array[index] = item;
			if (index != 0)
			{
				Array.Copy(immutableArray.array, 0, array, 0, index);
			}
			if (index != immutableArray.Length)
			{
				Array.Copy(immutableArray.array, index, array, index + 1, immutableArray.Length - index);
			}
			return new ImmutableArray<T>(array);
		}

		/// <summary>Inserts the specified values at the specified index.</summary>
		/// <param name="index">The index at which to insert the value.</param>
		/// <param name="items">The elements to insert.</param>
		/// <returns>A new immutable array with the items inserted at the specified index.</returns>
		// Token: 0x06000112 RID: 274 RVA: 0x000043C4 File Offset: 0x000025C4
		public ImmutableArray<T> InsertRange(int index, IEnumerable<T> items)
		{
			ImmutableArray<T> immutableArray = this;
			immutableArray.ThrowNullRefIfNotInitialized();
			Requires.Range(index >= 0 && index <= immutableArray.Length, "index", null);
			Requires.NotNull<IEnumerable<T>>(items, "items");
			if (immutableArray.Length == 0)
			{
				return ImmutableArray.CreateRange<T>(items);
			}
			int count = ImmutableExtensions.GetCount<T>(ref items);
			if (count == 0)
			{
				return immutableArray;
			}
			T[] array = new T[immutableArray.Length + count];
			if (index != 0)
			{
				Array.Copy(immutableArray.array, 0, array, 0, index);
			}
			if (index != immutableArray.Length)
			{
				Array.Copy(immutableArray.array, index, array, index + count, immutableArray.Length - index);
			}
			if (!items.TryCopyTo(array, index))
			{
				int num = index;
				foreach (T t in items)
				{
					array[num++] = t;
				}
			}
			return new ImmutableArray<T>(array);
		}

		/// <summary>Inserts the specified values at the specified index.</summary>
		/// <param name="index">The index at which to insert the value.</param>
		/// <param name="items">The elements to insert.</param>
		/// <returns>A new immutable array with the items inserted at the specified index.</returns>
		// Token: 0x06000113 RID: 275 RVA: 0x000044C4 File Offset: 0x000026C4
		public ImmutableArray<T> InsertRange(int index, ImmutableArray<T> items)
		{
			ImmutableArray<T> immutableArray = this;
			immutableArray.ThrowNullRefIfNotInitialized();
			items.ThrowNullRefIfNotInitialized();
			Requires.Range(index >= 0 && index <= immutableArray.Length, "index", null);
			if (immutableArray.IsEmpty)
			{
				return items;
			}
			if (items.IsEmpty)
			{
				return immutableArray;
			}
			T[] array = new T[immutableArray.Length + items.Length];
			if (index != 0)
			{
				Array.Copy(immutableArray.array, 0, array, 0, index);
			}
			if (index != immutableArray.Length)
			{
				Array.Copy(immutableArray.array, index, array, index + items.Length, immutableArray.Length - index);
			}
			Array.Copy(items.array, 0, array, index, items.Length);
			return new ImmutableArray<T>(array);
		}

		/// <summary>Returns a copy of the original array with the specified item added to the end.</summary>
		/// <param name="item">The item to be added to the end of the array.</param>
		/// <returns>A new array with the specified item added to the end.</returns>
		// Token: 0x06000114 RID: 276 RVA: 0x00004588 File Offset: 0x00002788
		public ImmutableArray<T> Add(T item)
		{
			ImmutableArray<T> immutableArray = this;
			if (immutableArray.Length == 0)
			{
				return ImmutableArray.Create<T>(item);
			}
			return immutableArray.Insert(immutableArray.Length, item);
		}

		/// <summary>Returns a copy of the original array with the specified elements added to the end of the array.</summary>
		/// <param name="items">The elements to add to the array.</param>
		/// <returns>A new array with the elements added.</returns>
		// Token: 0x06000115 RID: 277 RVA: 0x000045BC File Offset: 0x000027BC
		public ImmutableArray<T> AddRange(IEnumerable<T> items)
		{
			ImmutableArray<T> immutableArray = this;
			return immutableArray.InsertRange(immutableArray.Length, items);
		}

		/// <summary>Returns a copy of the original array with the specified elements added to the end of the array.</summary>
		/// <param name="items">The elements to add to the array.</param>
		/// <returns>A new array with the elements added.</returns>
		// Token: 0x06000116 RID: 278 RVA: 0x000045E0 File Offset: 0x000027E0
		public ImmutableArray<T> AddRange(ImmutableArray<T> items)
		{
			ImmutableArray<T> immutableArray = this;
			return immutableArray.InsertRange(immutableArray.Length, items);
		}

		/// <summary>Replaces the item at the specified index with the specified item.</summary>
		/// <param name="index">The index of the item to replace.</param>
		/// <param name="item">The item to add to the list.</param>
		/// <returns>The new array that contains <paramref name="item" /> at the specified index.</returns>
		// Token: 0x06000117 RID: 279 RVA: 0x00004604 File Offset: 0x00002804
		public ImmutableArray<T> SetItem(int index, T item)
		{
			ImmutableArray<T> immutableArray = this;
			immutableArray.ThrowNullRefIfNotInitialized();
			Requires.Range(index >= 0 && index < immutableArray.Length, "index", null);
			T[] array = new T[immutableArray.Length];
			Array.Copy(immutableArray.array, 0, array, 0, immutableArray.Length);
			array[index] = item;
			return new ImmutableArray<T>(array);
		}

		/// <summary>Finds the first element in the array equal to the specified value and replaces the value with the specified new value.</summary>
		/// <param name="oldValue">The value to find and replace in the array.</param>
		/// <param name="newValue">The value to replace the <c>oldvalue</c> with.</param>
		/// <returns>A new array that contains <paramref name="newValue" /> even if the new and old values are the same.</returns>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="oldValue" /> is not found in the array.</exception>
		// Token: 0x06000118 RID: 280 RVA: 0x0000466B File Offset: 0x0000286B
		public ImmutableArray<T> Replace(T oldValue, T newValue)
		{
			return this.Replace(oldValue, newValue, EqualityComparer<T>.Default);
		}

		/// <summary>Finds the first element in the array equal to the specified value and replaces the value with the specified new value.</summary>
		/// <param name="oldValue">The value to find and replace in the array.</param>
		/// <param name="newValue">The value to replace the <c>oldvalue</c> with.</param>
		/// <param name="equalityComparer">The equality comparer to use to compare values.</param>
		/// <returns>A new array that contains <paramref name="newValue" /> even if the new and old values are the same.</returns>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="oldValue" /> is not found in the array.</exception>
		// Token: 0x06000119 RID: 281 RVA: 0x0000467C File Offset: 0x0000287C
		public ImmutableArray<T> Replace(T oldValue, T newValue, IEqualityComparer<T> equalityComparer)
		{
			ImmutableArray<T> immutableArray = this;
			int num = immutableArray.IndexOf(oldValue, 0, immutableArray.Length, equalityComparer);
			if (num < 0)
			{
				throw new ArgumentException(SR.CannotFindOldValue, "oldValue");
			}
			return immutableArray.SetItem(num, newValue);
		}

		/// <summary>Returns an array with the first occurrence of the specified element removed from the array. If no match is found, the current array is returned.</summary>
		/// <param name="item">The item to remove.</param>
		/// <returns>A new array with the item removed.</returns>
		// Token: 0x0600011A RID: 282 RVA: 0x000046BF File Offset: 0x000028BF
		public ImmutableArray<T> Remove(T item)
		{
			return this.Remove(item, EqualityComparer<T>.Default);
		}

		/// <summary>Returns an array with the first occurrence of the specified element removed from the array.
		/// If no match is found, the current array is returned.</summary>
		/// <param name="item">The item to remove.</param>
		/// <param name="equalityComparer">The equality comparer to use in the search.</param>
		/// <returns>A new array with the specified item removed.</returns>
		// Token: 0x0600011B RID: 283 RVA: 0x000046D0 File Offset: 0x000028D0
		public ImmutableArray<T> Remove(T item, IEqualityComparer<T> equalityComparer)
		{
			ImmutableArray<T> result = this;
			result.ThrowNullRefIfNotInitialized();
			int num = result.IndexOf(item, 0, result.Length, equalityComparer);
			if (num >= 0)
			{
				return result.RemoveAt(num);
			}
			return result;
		}

		/// <summary>Returns an array with the element at the specified position removed.</summary>
		/// <param name="index">The 0-based index of the element to remove from the returned array.</param>
		/// <returns>A new array with the item at the specified index removed.</returns>
		// Token: 0x0600011C RID: 284 RVA: 0x0000470B File Offset: 0x0000290B
		public ImmutableArray<T> RemoveAt(int index)
		{
			return this.RemoveRange(index, 1);
		}

		/// <summary>Returns an array with the elements at the specified position removed.</summary>
		/// <param name="index">The 0-based index of the starting element to remove from the array.</param>
		/// <param name="length">The number of elements to remove from the array.</param>
		/// <returns>The new array with the specified elements removed.</returns>
		// Token: 0x0600011D RID: 285 RVA: 0x00004718 File Offset: 0x00002918
		public ImmutableArray<T> RemoveRange(int index, int length)
		{
			ImmutableArray<T> immutableArray = this;
			immutableArray.ThrowNullRefIfNotInitialized();
			Requires.Range(index >= 0 && index <= immutableArray.Length, "index", null);
			Requires.Range(length >= 0 && index + length <= immutableArray.Length, "length", null);
			if (length == 0)
			{
				return immutableArray;
			}
			T[] array = new T[immutableArray.Length - length];
			Array.Copy(immutableArray.array, 0, array, 0, index);
			Array.Copy(immutableArray.array, index + length, array, index, immutableArray.Length - index - length);
			return new ImmutableArray<T>(array);
		}

		/// <summary>Removes the specified items from this array.</summary>
		/// <param name="items">The items to remove if matches are found in this list.</param>
		/// <returns>A new array with the elements removed.</returns>
		// Token: 0x0600011E RID: 286 RVA: 0x000047B7 File Offset: 0x000029B7
		public ImmutableArray<T> RemoveRange(IEnumerable<T> items)
		{
			return this.RemoveRange(items, EqualityComparer<T>.Default);
		}

		/// <summary>Removes the specified items from this array.</summary>
		/// <param name="items">The items to remove if matches are found in this list.</param>
		/// <param name="equalityComparer">The equality comparer to use in the search.</param>
		/// <returns>A new array with the elements removed.</returns>
		// Token: 0x0600011F RID: 287 RVA: 0x000047C8 File Offset: 0x000029C8
		public ImmutableArray<T> RemoveRange(IEnumerable<T> items, IEqualityComparer<T> equalityComparer)
		{
			ImmutableArray<T> immutableArray = this;
			immutableArray.ThrowNullRefIfNotInitialized();
			Requires.NotNull<IEnumerable<T>>(items, "items");
			SortedSet<int> sortedSet = new SortedSet<int>();
			foreach (T item in items)
			{
				int num = immutableArray.IndexOf(item, 0, immutableArray.Length, equalityComparer);
				while (num >= 0 && !sortedSet.Add(num) && num + 1 < immutableArray.Length)
				{
					num = immutableArray.IndexOf(item, num + 1, equalityComparer);
				}
			}
			return immutableArray.RemoveAtRange(sortedSet);
		}

		/// <summary>Removes the specified values from this list.</summary>
		/// <param name="items">The items to remove if matches are found in this list.</param>
		/// <returns>A new list with the elements removed.</returns>
		// Token: 0x06000120 RID: 288 RVA: 0x00004870 File Offset: 0x00002A70
		public ImmutableArray<T> RemoveRange(ImmutableArray<T> items)
		{
			return this.RemoveRange(items, EqualityComparer<T>.Default);
		}

		/// <summary>Removes the specified items from this list.</summary>
		/// <param name="items">The items to remove if matches are found in this list.</param>
		/// <param name="equalityComparer">The equality comparer to use in the search.</param>
		/// <returns>A new array with the elements removed.</returns>
		// Token: 0x06000121 RID: 289 RVA: 0x00004880 File Offset: 0x00002A80
		public ImmutableArray<T> RemoveRange(ImmutableArray<T> items, IEqualityComparer<T> equalityComparer)
		{
			ImmutableArray<T> result = this;
			Requires.NotNull<T[]>(items.array, "items");
			if (items.IsEmpty)
			{
				result.ThrowNullRefIfNotInitialized();
				return result;
			}
			if (items.Length == 1)
			{
				return result.Remove(items[0], equalityComparer);
			}
			return result.RemoveRange(items.array, equalityComparer);
		}

		/// <summary>Removes all the items from the array that meet the specified condition.</summary>
		/// <param name="match">The delegate that defines the conditions of the elements to remove.</param>
		/// <returns>A new array with items that meet the specified condition removed.</returns>
		// Token: 0x06000122 RID: 290 RVA: 0x000048E0 File Offset: 0x00002AE0
		public ImmutableArray<T> RemoveAll(Predicate<T> match)
		{
			ImmutableArray<T> immutableArray = this;
			immutableArray.ThrowNullRefIfNotInitialized();
			Requires.NotNull<Predicate<T>>(match, "match");
			if (immutableArray.IsEmpty)
			{
				return immutableArray;
			}
			List<int> list = null;
			for (int i = 0; i < immutableArray.array.Length; i++)
			{
				if (match(immutableArray.array[i]))
				{
					if (list == null)
					{
						list = new List<int>();
					}
					list.Add(i);
				}
			}
			if (list == null)
			{
				return immutableArray;
			}
			return immutableArray.RemoveAtRange(list);
		}

		/// <summary>Returns an array with all the elements removed.</summary>
		/// <returns>An array with all of the elements removed.</returns>
		// Token: 0x06000123 RID: 291 RVA: 0x00004957 File Offset: 0x00002B57
		public ImmutableArray<T> Clear()
		{
			return ImmutableArray<T>.Empty;
		}

		/// <summary>Sorts the elements in the immutable array using the default comparer.</summary>
		/// <returns>A new immutable array that contains the items in this array, in sorted order.</returns>
		// Token: 0x06000124 RID: 292 RVA: 0x00004960 File Offset: 0x00002B60
		public ImmutableArray<T> Sort()
		{
			ImmutableArray<T> immutableArray = this;
			return immutableArray.Sort(0, immutableArray.Length, Comparer<T>.Default);
		}

		/// <summary>Sorts the elements in the entire <see cref="T:System.Collections.Immutable.ImmutableArray`1" /> using             the specified <see cref="T:System.Comparison`1" />.</summary>
		/// <param name="comparison">The <see cref="T:System.Comparison`1" /> to use when comparing elements.</param>
		/// <returns>The sorted list.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="comparison" /> is null.</exception>
		// Token: 0x06000125 RID: 293 RVA: 0x00004988 File Offset: 0x00002B88
		public ImmutableArray<T> Sort(Comparison<T> comparison)
		{
			Requires.NotNull<Comparison<T>>(comparison, "comparison");
			ImmutableArray<T> immutableArray = this;
			return immutableArray.Sort(Comparer<T>.Create(comparison));
		}

		/// <summary>Sorts the elements in the immutable array using the specified comparer.</summary>
		/// <param name="comparer">The implementation to use when comparing elements, or <see langword="null" /> to use the default comparer</param>
		/// <returns>A new immutable array that contains the items in this array, in sorted order.</returns>
		// Token: 0x06000126 RID: 294 RVA: 0x000049B4 File Offset: 0x00002BB4
		public ImmutableArray<T> Sort(IComparer<T> comparer)
		{
			ImmutableArray<T> immutableArray = this;
			return immutableArray.Sort(0, immutableArray.Length, comparer);
		}

		/// <summary>Sorts the specified elements in the immutable array using the specified comparer.</summary>
		/// <param name="index">The index of the first element to sort.</param>
		/// <param name="count">The number of elements to include in the sort.</param>
		/// <param name="comparer">The implementation to use when comparing elements, or <see langword="null" /> to use the default comparer</param>
		/// <returns>A new immutable array that contains the items in this array, in sorted order.</returns>
		// Token: 0x06000127 RID: 295 RVA: 0x000049D8 File Offset: 0x00002BD8
		public ImmutableArray<T> Sort(int index, int count, IComparer<T> comparer)
		{
			ImmutableArray<T> immutableArray = this;
			immutableArray.ThrowNullRefIfNotInitialized();
			Requires.Range(index >= 0, "index", null);
			Requires.Range(count >= 0 && index + count <= immutableArray.Length, "count", null);
			if (count > 1)
			{
				if (comparer == null)
				{
					comparer = Comparer<T>.Default;
				}
				bool flag = false;
				for (int i = index + 1; i < index + count; i++)
				{
					if (comparer.Compare(immutableArray.array[i - 1], immutableArray.array[i]) > 0)
					{
						flag = true;
						break;
					}
				}
				if (flag)
				{
					T[] array = new T[immutableArray.Length];
					Array.Copy(immutableArray.array, 0, array, 0, immutableArray.Length);
					Array.Sort<T>(array, index, count, comparer);
					return new ImmutableArray<T>(array);
				}
			}
			return immutableArray;
		}

		/// <summary>Filters the elements of this array to those assignable to the specified type.</summary>
		/// <typeparam name="TResult">The type to filter the elements of the sequence on.</typeparam>
		/// <returns>An <see cref="T:System.Collections.IEnumerable" /> that contains elements from the input sequence of type of <paramref name="TResult" />.</returns>
		// Token: 0x06000128 RID: 296 RVA: 0x00004AA4 File Offset: 0x00002CA4
		public IEnumerable<TResult> OfType<TResult>()
		{
			ImmutableArray<T> immutableArray = this;
			if (immutableArray.array == null || immutableArray.array.Length == 0)
			{
				return Enumerable.Empty<TResult>();
			}
			return immutableArray.array.OfType<TResult>();
		}

		// Token: 0x06000129 RID: 297 RVA: 0x00004ADA File Offset: 0x00002CDA
		void IList<!0>.Insert(int index, T item)
		{
			throw new NotSupportedException();
		}

		// Token: 0x0600012A RID: 298 RVA: 0x00004AE1 File Offset: 0x00002CE1
		void IList<!0>.RemoveAt(int index)
		{
			throw new NotSupportedException();
		}

		// Token: 0x0600012B RID: 299 RVA: 0x00004AE8 File Offset: 0x00002CE8
		void ICollection<!0>.Add(T item)
		{
			throw new NotSupportedException();
		}

		// Token: 0x0600012C RID: 300 RVA: 0x00004AEF File Offset: 0x00002CEF
		void ICollection<!0>.Clear()
		{
			throw new NotSupportedException();
		}

		// Token: 0x0600012D RID: 301 RVA: 0x00004AF6 File Offset: 0x00002CF6
		bool ICollection<!0>.Remove(T item)
		{
			throw new NotSupportedException();
		}

		// Token: 0x0600012E RID: 302 RVA: 0x00004B00 File Offset: 0x00002D00
		[ExcludeFromCodeCoverage]
		IImmutableList<T> IImmutableList<!0>.Clear()
		{
			ImmutableArray<T> immutableArray = this;
			immutableArray.ThrowInvalidOperationIfNotInitialized();
			return immutableArray.Clear();
		}

		// Token: 0x0600012F RID: 303 RVA: 0x00004B28 File Offset: 0x00002D28
		[ExcludeFromCodeCoverage]
		IImmutableList<T> IImmutableList<!0>.Add(T value)
		{
			ImmutableArray<T> immutableArray = this;
			immutableArray.ThrowInvalidOperationIfNotInitialized();
			return immutableArray.Add(value);
		}

		// Token: 0x06000130 RID: 304 RVA: 0x00004B50 File Offset: 0x00002D50
		[ExcludeFromCodeCoverage]
		IImmutableList<T> IImmutableList<!0>.AddRange(IEnumerable<T> items)
		{
			ImmutableArray<T> immutableArray = this;
			immutableArray.ThrowInvalidOperationIfNotInitialized();
			return immutableArray.AddRange(items);
		}

		// Token: 0x06000131 RID: 305 RVA: 0x00004B78 File Offset: 0x00002D78
		[ExcludeFromCodeCoverage]
		IImmutableList<T> IImmutableList<!0>.Insert(int index, T element)
		{
			ImmutableArray<T> immutableArray = this;
			immutableArray.ThrowInvalidOperationIfNotInitialized();
			return immutableArray.Insert(index, element);
		}

		// Token: 0x06000132 RID: 306 RVA: 0x00004BA4 File Offset: 0x00002DA4
		[ExcludeFromCodeCoverage]
		IImmutableList<T> IImmutableList<!0>.InsertRange(int index, IEnumerable<T> items)
		{
			ImmutableArray<T> immutableArray = this;
			immutableArray.ThrowInvalidOperationIfNotInitialized();
			return immutableArray.InsertRange(index, items);
		}

		// Token: 0x06000133 RID: 307 RVA: 0x00004BD0 File Offset: 0x00002DD0
		[ExcludeFromCodeCoverage]
		IImmutableList<T> IImmutableList<!0>.Remove(T value, IEqualityComparer<T> equalityComparer)
		{
			ImmutableArray<T> immutableArray = this;
			immutableArray.ThrowInvalidOperationIfNotInitialized();
			return immutableArray.Remove(value, equalityComparer);
		}

		// Token: 0x06000134 RID: 308 RVA: 0x00004BFC File Offset: 0x00002DFC
		[ExcludeFromCodeCoverage]
		IImmutableList<T> IImmutableList<!0>.RemoveAll(Predicate<T> match)
		{
			ImmutableArray<T> immutableArray = this;
			immutableArray.ThrowInvalidOperationIfNotInitialized();
			return immutableArray.RemoveAll(match);
		}

		// Token: 0x06000135 RID: 309 RVA: 0x00004C24 File Offset: 0x00002E24
		[ExcludeFromCodeCoverage]
		IImmutableList<T> IImmutableList<!0>.RemoveRange(IEnumerable<T> items, IEqualityComparer<T> equalityComparer)
		{
			ImmutableArray<T> immutableArray = this;
			immutableArray.ThrowInvalidOperationIfNotInitialized();
			return immutableArray.RemoveRange(items, equalityComparer);
		}

		// Token: 0x06000136 RID: 310 RVA: 0x00004C50 File Offset: 0x00002E50
		[ExcludeFromCodeCoverage]
		IImmutableList<T> IImmutableList<!0>.RemoveRange(int index, int count)
		{
			ImmutableArray<T> immutableArray = this;
			immutableArray.ThrowInvalidOperationIfNotInitialized();
			return immutableArray.RemoveRange(index, count);
		}

		// Token: 0x06000137 RID: 311 RVA: 0x00004C7C File Offset: 0x00002E7C
		[ExcludeFromCodeCoverage]
		IImmutableList<T> IImmutableList<!0>.RemoveAt(int index)
		{
			ImmutableArray<T> immutableArray = this;
			immutableArray.ThrowInvalidOperationIfNotInitialized();
			return immutableArray.RemoveAt(index);
		}

		// Token: 0x06000138 RID: 312 RVA: 0x00004CA4 File Offset: 0x00002EA4
		[ExcludeFromCodeCoverage]
		IImmutableList<T> IImmutableList<!0>.SetItem(int index, T value)
		{
			ImmutableArray<T> immutableArray = this;
			immutableArray.ThrowInvalidOperationIfNotInitialized();
			return immutableArray.SetItem(index, value);
		}

		// Token: 0x06000139 RID: 313 RVA: 0x00004CD0 File Offset: 0x00002ED0
		IImmutableList<T> IImmutableList<!0>.Replace(T oldValue, T newValue, IEqualityComparer<T> equalityComparer)
		{
			ImmutableArray<T> immutableArray = this;
			immutableArray.ThrowInvalidOperationIfNotInitialized();
			return immutableArray.Replace(oldValue, newValue, equalityComparer);
		}

		/// <summary>Throws <see cref="T:System.NotSupportedException" /> in all cases.</summary>
		/// <param name="value">The value to add to the array.</param>
		/// <returns>Throws <see cref="T:System.NotSupportedException" /> in all cases.</returns>
		/// <exception cref="T:System.NotSupportedException">Thrown in all cases.</exception>
		// Token: 0x0600013A RID: 314 RVA: 0x00004CFA File Offset: 0x00002EFA
		[ExcludeFromCodeCoverage]
		int IList.Add(object value)
		{
			throw new NotSupportedException();
		}

		/// <summary>Throws <see cref="T:System.NotSupportedException" /> in all cases.</summary>
		/// <exception cref="T:System.NotSupportedException">Thrown in all cases.</exception>
		// Token: 0x0600013B RID: 315 RVA: 0x00004D01 File Offset: 0x00002F01
		[ExcludeFromCodeCoverage]
		void IList.Clear()
		{
			throw new NotSupportedException();
		}

		/// <summary>Throws <see cref="T:System.NotSupportedException" /> in all cases.</summary>
		/// <param name="value">The value to check for.</param>
		/// <returns>Throws <see cref="T:System.NotSupportedException" /> in all cases.</returns>
		// Token: 0x0600013C RID: 316 RVA: 0x00004D08 File Offset: 0x00002F08
		[ExcludeFromCodeCoverage]
		bool IList.Contains(object value)
		{
			ImmutableArray<T> immutableArray = this;
			immutableArray.ThrowInvalidOperationIfNotInitialized();
			return immutableArray.Contains((T)((object)value));
		}

		/// <summary>Gets the value at the specified index.</summary>
		/// <param name="value">The value to return the index of.</param>
		/// <returns>The value of the element at the specified index.</returns>
		// Token: 0x0600013D RID: 317 RVA: 0x00004D30 File Offset: 0x00002F30
		[ExcludeFromCodeCoverage]
		int IList.IndexOf(object value)
		{
			ImmutableArray<T> immutableArray = this;
			immutableArray.ThrowInvalidOperationIfNotInitialized();
			return immutableArray.IndexOf((T)((object)value));
		}

		/// <summary>Throws <see cref="T:System.NotSupportedException" /> in all cases.</summary>
		/// <param name="index">Index that indicates where to insert the item.</param>
		/// <param name="value">The value to insert.</param>
		/// <exception cref="T:System.NotSupportedException">Thrown in all cases.</exception>
		// Token: 0x0600013E RID: 318 RVA: 0x00004D58 File Offset: 0x00002F58
		[ExcludeFromCodeCoverage]
		void IList.Insert(int index, object value)
		{
			throw new NotSupportedException();
		}

		/// <summary>Gets a value indicating whether this instance is fixed size.</summary>
		/// <returns>
		///   <see langword="true" /> if this instance is fixed size; otherwise, <see langword="false" />.</returns>
		// Token: 0x1700002D RID: 45
		// (get) Token: 0x0600013F RID: 319 RVA: 0x00004D5F File Offset: 0x00002F5F
		[ExcludeFromCodeCoverage]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		bool IList.IsFixedSize
		{
			get
			{
				return true;
			}
		}

		/// <summary>Gets a value indicating whether this instance is read only.</summary>
		/// <returns>
		///   <see langword="true" /> if this instance is read only; otherwise, <see langword="false" />.</returns>
		// Token: 0x1700002E RID: 46
		// (get) Token: 0x06000140 RID: 320 RVA: 0x00004D62 File Offset: 0x00002F62
		[ExcludeFromCodeCoverage]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		bool IList.IsReadOnly
		{
			get
			{
				return true;
			}
		}

		/// <summary>Gets the size of the array.</summary>
		/// <exception cref="T:System.InvalidOperationException">Thrown if the <see cref="P:System.Collections.Immutable.ImmutableArray`1.IsDefault" /> property returns true.</exception>
		// Token: 0x1700002F RID: 47
		// (get) Token: 0x06000141 RID: 321 RVA: 0x00004D68 File Offset: 0x00002F68
		[ExcludeFromCodeCoverage]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		int ICollection.Count
		{
			get
			{
				ImmutableArray<T> immutableArray = this;
				immutableArray.ThrowInvalidOperationIfNotInitialized();
				return immutableArray.Length;
			}
		}

		/// <summary>See the <see cref="T:System.Collections.ICollection" /> interface.</summary>
		// Token: 0x17000030 RID: 48
		// (get) Token: 0x06000142 RID: 322 RVA: 0x00004D8A File Offset: 0x00002F8A
		[ExcludeFromCodeCoverage]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		bool ICollection.IsSynchronized
		{
			get
			{
				return true;
			}
		}

		/// <summary>Gets the sync root.</summary>
		// Token: 0x17000031 RID: 49
		// (get) Token: 0x06000143 RID: 323 RVA: 0x00004D8D File Offset: 0x00002F8D
		[ExcludeFromCodeCoverage]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		object ICollection.SyncRoot
		{
			get
			{
				throw new NotSupportedException();
			}
		}

		/// <summary>Throws <see cref="T:System.NotSupportedException" /> in all cases.</summary>
		/// <param name="value">The value to remove from the array.</param>
		/// <exception cref="T:System.NotSupportedException">Thrown in all cases.</exception>
		// Token: 0x06000144 RID: 324 RVA: 0x00004D94 File Offset: 0x00002F94
		[ExcludeFromCodeCoverage]
		void IList.Remove(object value)
		{
			throw new NotSupportedException();
		}

		/// <summary>Throws <see cref="T:System.NotSupportedException" /> in all cases.</summary>
		/// <param name="index">The index of the item to remove.</param>
		/// <exception cref="T:System.NotSupportedException">Thrown in all cases.</exception>
		// Token: 0x06000145 RID: 325 RVA: 0x00004D9B File Offset: 0x00002F9B
		[ExcludeFromCodeCoverage]
		void IList.RemoveAt(int index)
		{
			throw new NotSupportedException();
		}

		/// <summary>Gets or sets the <see cref="T:System.Object" /> at the specified index.</summary>
		/// <param name="index">The index.</param>
		/// <returns>The object at the specified index.</returns>
		/// <exception cref="T:System.NotSupportedException">Always thrown from the setter.</exception>
		/// <exception cref="T:System.InvalidOperationException">Thrown if the <see cref="P:System.Collections.Immutable.ImmutableArray`1.IsDefault" /> property returns true.</exception>
		// Token: 0x17000032 RID: 50
		[ExcludeFromCodeCoverage]
		object IList.this[int index]
		{
			get
			{
				ImmutableArray<T> immutableArray = this;
				immutableArray.ThrowInvalidOperationIfNotInitialized();
				return immutableArray[index];
			}
			set
			{
				throw new NotSupportedException();
			}
		}

		/// <summary>Copies this array to another array starting at the specified index.</summary>
		/// <param name="array">The array to copy this array to.</param>
		/// <param name="index">The index in the destination array to start the copy operation.</param>
		// Token: 0x06000148 RID: 328 RVA: 0x00004DD4 File Offset: 0x00002FD4
		[ExcludeFromCodeCoverage]
		void ICollection.CopyTo(Array array, int index)
		{
			ImmutableArray<T> immutableArray = this;
			immutableArray.ThrowInvalidOperationIfNotInitialized();
			Array.Copy(immutableArray.array, 0, array, index, immutableArray.Length);
		}

		/// <summary>Determines whether this array is structurally equal to the specified array.</summary>
		/// <param name="other">The array to compare with the current instance.</param>
		/// <param name="comparer">An object that determines whether the current instance and other are structurally equal.</param>
		/// <returns>
		///   <see langword="true" /> if the two arrays are structurally equal; otherwise, <see langword="false" />.</returns>
		// Token: 0x06000149 RID: 329 RVA: 0x00004E04 File Offset: 0x00003004
		bool IStructuralEquatable.Equals(object other, IEqualityComparer comparer)
		{
			ImmutableArray<T> immutableArray = this;
			Array array = other as Array;
			if (array == null)
			{
				IImmutableArray immutableArray2 = other as IImmutableArray;
				if (immutableArray2 != null)
				{
					array = immutableArray2.Array;
					if (immutableArray.array == null && array == null)
					{
						return true;
					}
					if (immutableArray.array == null)
					{
						return false;
					}
				}
			}
			IStructuralEquatable structuralEquatable = immutableArray.array;
			return structuralEquatable.Equals(array, comparer);
		}

		/// <summary>Returns a hash code for the current instance.</summary>
		/// <param name="comparer">An object that computes the hash code of the current object.</param>
		/// <returns>The hash code for the current instance.</returns>
		// Token: 0x0600014A RID: 330 RVA: 0x00004E5C File Offset: 0x0000305C
		int IStructuralEquatable.GetHashCode(IEqualityComparer comparer)
		{
			ImmutableArray<T> immutableArray = this;
			IStructuralEquatable structuralEquatable = immutableArray.array;
			if (structuralEquatable == null)
			{
				return immutableArray.GetHashCode();
			}
			return structuralEquatable.GetHashCode(comparer);
		}

		/// <summary>Determines whether the current collection element precedes, occurs in the same position as, or follows another element in the sort order.</summary>
		/// <param name="other">The element to compare with the current instance.</param>
		/// <param name="comparer">The object used to compare members of the current array with the corresponding members of other array.</param>
		/// <returns>An integer that indicates whether the current element precedes, is in the same position or follows the other element.</returns>
		/// <exception cref="T:System.ArgumentException">The arrays are not the same length.</exception>
		// Token: 0x0600014B RID: 331 RVA: 0x00004E90 File Offset: 0x00003090
		int IStructuralComparable.CompareTo(object other, IComparer comparer)
		{
			ImmutableArray<T> immutableArray = this;
			Array array = other as Array;
			if (array == null)
			{
				IImmutableArray immutableArray2 = other as IImmutableArray;
				if (immutableArray2 != null)
				{
					array = immutableArray2.Array;
					if (immutableArray.array == null && array == null)
					{
						return 0;
					}
					if (immutableArray.array == null ^ array == null)
					{
						throw new ArgumentException(SR.ArrayInitializedStateNotEqual, "other");
					}
				}
			}
			if (array != null)
			{
				IStructuralComparable structuralComparable = immutableArray.array;
				return structuralComparable.CompareTo(array, comparer);
			}
			throw new ArgumentException(SR.ArrayLengthsNotEqual, "other");
		}

		// Token: 0x0600014C RID: 332 RVA: 0x00004F10 File Offset: 0x00003110
		private ImmutableArray<T> RemoveAtRange(ICollection<int> indicesToRemove)
		{
			ImmutableArray<T> immutableArray = this;
			immutableArray.ThrowNullRefIfNotInitialized();
			Requires.NotNull<ICollection<int>>(indicesToRemove, "indicesToRemove");
			if (indicesToRemove.Count == 0)
			{
				return immutableArray;
			}
			T[] array = new T[immutableArray.Length - indicesToRemove.Count];
			int num = 0;
			int num2 = 0;
			int num3 = -1;
			foreach (int num4 in indicesToRemove)
			{
				int num5 = (num3 == -1) ? num4 : (num4 - num3 - 1);
				Array.Copy(immutableArray.array, num + num2, array, num, num5);
				num2++;
				num += num5;
				num3 = num4;
			}
			Array.Copy(immutableArray.array, num + num2, array, num, immutableArray.Length - (num + num2));
			return new ImmutableArray<T>(array);
		}

		// Token: 0x0600014D RID: 333 RVA: 0x00004FE8 File Offset: 0x000031E8
		internal ImmutableArray(T[] items)
		{
			this.array = items;
		}

		/// <summary>Returns a value that indicates if two arrays are equal.</summary>
		/// <param name="left">The array to the left of the operator.</param>
		/// <param name="right">The array to the right of the operator.</param>
		/// <returns>
		///   <see langword="true" /> if the arrays are equal; otherwise, <see langword="false" />.</returns>
		// Token: 0x0600014E RID: 334 RVA: 0x00004FF1 File Offset: 0x000031F1
		[NonVersionable]
		public static bool operator ==(ImmutableArray<T> left, ImmutableArray<T> right)
		{
			return left.Equals(right);
		}

		/// <summary>Returns a value that indicates whether two arrays are not equal.</summary>
		/// <param name="left">The array to the left of the operator.</param>
		/// <param name="right">The array to the right of the operator.</param>
		/// <returns>
		///   <see langword="true" /> if the arrays are not equal; otherwise, <see langword="false" />.</returns>
		// Token: 0x0600014F RID: 335 RVA: 0x00004FFB File Offset: 0x000031FB
		[NonVersionable]
		public static bool operator !=(ImmutableArray<T> left, ImmutableArray<T> right)
		{
			return !left.Equals(right);
		}

		/// <summary>Returns a value that indicates if two arrays are equal.</summary>
		/// <param name="left">The array to the left of the operator.</param>
		/// <param name="right">The array to the right of the operator.</param>
		/// <returns>
		///   <see langword="true" /> if the arrays are equal; otherwise, <see langword="false" />.</returns>
		// Token: 0x06000150 RID: 336 RVA: 0x00005008 File Offset: 0x00003208
		public static bool operator ==(ImmutableArray<T>? left, ImmutableArray<T>? right)
		{
			return left.GetValueOrDefault().Equals(right.GetValueOrDefault());
		}

		/// <summary>Checks for inequality between two array.</summary>
		/// <param name="left">The object to the left of the operator.</param>
		/// <param name="right">The object to the right of the operator.</param>
		/// <returns>
		///   <see langword="true" /> if the two arrays are not equal; otherwise, <see langword="false" />.</returns>
		// Token: 0x06000151 RID: 337 RVA: 0x0000502C File Offset: 0x0000322C
		public static bool operator !=(ImmutableArray<T>? left, ImmutableArray<T>? right)
		{
			return !left.GetValueOrDefault().Equals(right.GetValueOrDefault());
		}

		/// <summary>Gets the element at the specified index in the immutable array.</summary>
		/// <param name="index">The zero-based index of the element to get.</param>
		/// <returns>The element at the specified index in the immutable array.</returns>
		// Token: 0x17000033 RID: 51
		public T this[int index]
		{
			[NonVersionable]
			get
			{
				return this.array[index];
			}
		}

		/// <summary>Gets a read-only reference to the element at the specified <paramref name="index" /> in the read-only list.</summary>
		/// <param name="index">The zero-based index of the element to get a reference to.</param>
		/// <returns>A read-only reference to the element at the specified <paramref name="index" /> in the read-only list.</returns>
		// Token: 0x06000153 RID: 339 RVA: 0x00005060 File Offset: 0x00003260
		public ref readonly T ItemRef(int index)
		{
			return ref this.array[index];
		}

		/// <summary>Gets a value indicating whether this <see cref="T:System.Collections.Immutable.ImmutableArray`1" /> is empty.</summary>
		/// <returns>
		///   <see langword="true" /> if the <see cref="T:System.Collections.Immutable.ImmutableArray`1" /> is empty; otherwise, <see langword="false" />.</returns>
		// Token: 0x17000034 RID: 52
		// (get) Token: 0x06000154 RID: 340 RVA: 0x00005070 File Offset: 0x00003270
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		public bool IsEmpty
		{
			[NonVersionable]
			get
			{
				return this.Length == 0;
			}
		}

		/// <summary>Gets the number of elements in the array.</summary>
		/// <returns>The number of elements in the array</returns>
		// Token: 0x17000035 RID: 53
		// (get) Token: 0x06000155 RID: 341 RVA: 0x0000507B File Offset: 0x0000327B
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		public int Length
		{
			[NonVersionable]
			get
			{
				return this.array.Length;
			}
		}

		/// <summary>Gets a value indicating whether this array was declared but not initialized.</summary>
		/// <returns>
		///   <see langword="true" /> if the <see cref="T:System.Collections.Immutable.ImmutableArray`1" /> is <see langword="null" />; otherwise, <see langword="false" />.</returns>
		// Token: 0x17000036 RID: 54
		// (get) Token: 0x06000156 RID: 342 RVA: 0x00005085 File Offset: 0x00003285
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		public bool IsDefault
		{
			get
			{
				return this.array == null;
			}
		}

		/// <summary>Gets a value indicating whether this <see cref="T:System.Collections.Immutable.ImmutableArray`1" /> is empty or is not initialized.</summary>
		/// <returns>
		///   <see langword="true" /> if the <see cref="T:System.Collections.Immutable.ImmutableArray`1" /> is <see langword="null" /> or <see cref="F:System.Collections.Immutable.ImmutableArray`1.Empty" />; otherwise, <see langword="false" />.</returns>
		// Token: 0x17000037 RID: 55
		// (get) Token: 0x06000157 RID: 343 RVA: 0x00005090 File Offset: 0x00003290
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		public bool IsDefaultOrEmpty
		{
			get
			{
				ImmutableArray<T> immutableArray = this;
				return immutableArray.array == null || immutableArray.array.Length == 0;
			}
		}

		// Token: 0x17000038 RID: 56
		// (get) Token: 0x06000158 RID: 344 RVA: 0x000050B8 File Offset: 0x000032B8
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		Array IImmutableArray.Array
		{
			get
			{
				return this.array;
			}
		}

		// Token: 0x17000039 RID: 57
		// (get) Token: 0x06000159 RID: 345 RVA: 0x000050C0 File Offset: 0x000032C0
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string DebuggerDisplay
		{
			get
			{
				ImmutableArray<T> immutableArray = this;
				if (!immutableArray.IsDefault)
				{
					return string.Format(CultureInfo.CurrentCulture, "Length = {0}", immutableArray.Length);
				}
				return "Uninitialized";
			}
		}

		/// <summary>Copies the contents of this array to the specified array.</summary>
		/// <param name="destination">The array to copy to.</param>
		// Token: 0x0600015A RID: 346 RVA: 0x00005100 File Offset: 0x00003300
		public void CopyTo(T[] destination)
		{
			ImmutableArray<T> immutableArray = this;
			immutableArray.ThrowNullRefIfNotInitialized();
			Array.Copy(immutableArray.array, 0, destination, 0, immutableArray.Length);
		}

		/// <summary>Copies the contents of this array to the specified array starting at the specified destination index.</summary>
		/// <param name="destination">The array to copy to.</param>
		/// <param name="destinationIndex">The index in <paramref name="array" /> where copying begins.</param>
		// Token: 0x0600015B RID: 347 RVA: 0x00005130 File Offset: 0x00003330
		public void CopyTo(T[] destination, int destinationIndex)
		{
			ImmutableArray<T> immutableArray = this;
			immutableArray.ThrowNullRefIfNotInitialized();
			Array.Copy(immutableArray.array, 0, destination, destinationIndex, immutableArray.Length);
		}

		/// <summary>Copies the specified items in this array to the specified array at the specified starting index.</summary>
		/// <param name="sourceIndex">The index of this array where copying begins.</param>
		/// <param name="destination">The array to copy to.</param>
		/// <param name="destinationIndex">The index in <paramref name="array" /> where copying begins.</param>
		/// <param name="length">The number of elements to copy from this array.</param>
		// Token: 0x0600015C RID: 348 RVA: 0x00005160 File Offset: 0x00003360
		public void CopyTo(int sourceIndex, T[] destination, int destinationIndex, int length)
		{
			ImmutableArray<T> immutableArray = this;
			immutableArray.ThrowNullRefIfNotInitialized();
			Array.Copy(immutableArray.array, sourceIndex, destination, destinationIndex, length);
		}

		/// <summary>Creates a mutable array that has the same contents as this array and can be efficiently mutated across multiple operations using standard mutable interfaces.</summary>
		/// <returns>The new builder with the same contents as this array.</returns>
		// Token: 0x0600015D RID: 349 RVA: 0x0000518C File Offset: 0x0000338C
		public ImmutableArray<T>.Builder ToBuilder()
		{
			ImmutableArray<T> items = this;
			if (items.Length == 0)
			{
				return new ImmutableArray<T>.Builder();
			}
			ImmutableArray<T>.Builder builder = new ImmutableArray<T>.Builder(items.Length);
			builder.AddRange(items);
			return builder;
		}

		/// <summary>Returns an enumerator that iterates through the contents of the array.</summary>
		/// <returns>An enumerator.</returns>
		// Token: 0x0600015E RID: 350 RVA: 0x000051C4 File Offset: 0x000033C4
		public ImmutableArray<T>.Enumerator GetEnumerator()
		{
			ImmutableArray<T> immutableArray = this;
			immutableArray.ThrowNullRefIfNotInitialized();
			return new ImmutableArray<T>.Enumerator(immutableArray.array);
		}

		/// <summary>Returns a hash code for this instance.</summary>
		/// <returns>A hash code for this instance, suitable for use in hashing algorithms and data structures like a hash table.</returns>
		// Token: 0x0600015F RID: 351 RVA: 0x000051EC File Offset: 0x000033EC
		public override int GetHashCode()
		{
			ImmutableArray<T> immutableArray = this;
			if (immutableArray.array != null)
			{
				return immutableArray.array.GetHashCode();
			}
			return 0;
		}

		/// <summary>Determines if this array is equal to the specified object.</summary>
		/// <param name="obj">The <see cref="T:System.Object" /> to compare with this array.</param>
		/// <returns>
		///   <see langword="true" /> if this array is equal to <paramref name="obj" />; otherwise, <see langword="false" />.</returns>
		// Token: 0x06000160 RID: 352 RVA: 0x00005218 File Offset: 0x00003418
		public override bool Equals(object obj)
		{
			IImmutableArray immutableArray = obj as IImmutableArray;
			return immutableArray != null && this.array == immutableArray.Array;
		}

		/// <summary>Indicates whether specified array is equal to this array.</summary>
		/// <param name="other">An object to compare with this object.</param>
		/// <returns>
		///   <see langword="true" /> if <paramref name="other" /> is equal to this array; otherwise, <see langword="false" />.</returns>
		// Token: 0x06000161 RID: 353 RVA: 0x0000523F File Offset: 0x0000343F
		[NonVersionable]
		public bool Equals(ImmutableArray<T> other)
		{
			return this.array == other.array;
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Collections.Immutable.ImmutableArray`1" /> struct based on the contents             of an existing instance, allowing a covariant static cast to efficiently reuse the existing array.</summary>
		/// <param name="items">The array to initialize the array with. No copy is made.</param>
		/// <typeparam name="TDerived" />
		// Token: 0x06000162 RID: 354 RVA: 0x00005250 File Offset: 0x00003450
		public static ImmutableArray<T> CastUp<TDerived>(ImmutableArray<TDerived> items) where TDerived : class, T
		{
			T[] items2 = items.array;
			return new ImmutableArray<T>(items2);
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Collections.Immutable.ImmutableArray`1" /> struct by casting the underlying array to an array of type <typeparamref name="TOther" />.</summary>
		/// <typeparam name="TOther" />
		/// <exception cref="T:System.InvalidCastException">Thrown if the cast is illegal.</exception>
		// Token: 0x06000163 RID: 355 RVA: 0x0000526A File Offset: 0x0000346A
		public ImmutableArray<TOther> CastArray<TOther>() where TOther : class
		{
			return new ImmutableArray<TOther>((TOther[])this.array);
		}

		/// <summary>Returns a new immutable array that contains the elements of this array cast to a different type.</summary>
		/// <typeparam name="TOther">The type of array element to return.</typeparam>
		/// <returns>An immutable array that contains the elements of this array, cast to a different type. If the cast fails, returns an array whose <see cref="P:System.Collections.Immutable.ImmutableArray`1.IsDefault" /> property returns <see langword="true" />.</returns>
		// Token: 0x06000164 RID: 356 RVA: 0x0000527C File Offset: 0x0000347C
		public ImmutableArray<TOther> As<TOther>() where TOther : class
		{
			return new ImmutableArray<TOther>(this.array as TOther[]);
		}

		// Token: 0x06000165 RID: 357 RVA: 0x00005290 File Offset: 0x00003490
		IEnumerator<T> IEnumerable<!0>.GetEnumerator()
		{
			ImmutableArray<T> immutableArray = this;
			immutableArray.ThrowInvalidOperationIfNotInitialized();
			return ImmutableArray<T>.EnumeratorObject.Create(immutableArray.array);
		}

		/// <summary>Returns an enumerator that iterates through the immutable array.</summary>
		/// <returns>An enumerator that iterates through the immutable array.</returns>
		/// <exception cref="T:System.InvalidOperationException">The <see cref="P:System.Collections.Immutable.ImmutableArray`1.IsDefault" /> property returns <see langword="true" />.</exception>
		// Token: 0x06000166 RID: 358 RVA: 0x000052B8 File Offset: 0x000034B8
		IEnumerator IEnumerable.GetEnumerator()
		{
			ImmutableArray<T> immutableArray = this;
			immutableArray.ThrowInvalidOperationIfNotInitialized();
			return ImmutableArray<T>.EnumeratorObject.Create(immutableArray.array);
		}

		// Token: 0x06000167 RID: 359 RVA: 0x000052E0 File Offset: 0x000034E0
		internal void ThrowNullRefIfNotInitialized()
		{
			int num = this.array.Length;
		}

		// Token: 0x06000168 RID: 360 RVA: 0x000052F6 File Offset: 0x000034F6
		private void ThrowInvalidOperationIfNotInitialized()
		{
			if (this.IsDefault)
			{
				throw new InvalidOperationException(SR.InvalidOperationOnDefaultArray);
			}
		}

		/// <summary>Gets an empty immutable array.</summary>
		// Token: 0x04000012 RID: 18
		public static readonly ImmutableArray<T> Empty = new ImmutableArray<T>(new T[0]);

		// Token: 0x04000013 RID: 19
		[DebuggerBrowsable(DebuggerBrowsableState.RootHidden)]
		internal T[] array;

		/// <summary>A writable array accessor that can be converted into an <see cref="T:System.Collections.Immutable.ImmutableArray`1" /> instance without allocating extra memory.
		/// NuGet package: System.Collections.Immutable (about immutable collections and how to install)</summary>
		/// <typeparam name="T" />
		// Token: 0x0200004E RID: 78
		[DebuggerDisplay("Count = {Count}")]
		[DebuggerTypeProxy(typeof(ImmutableArrayBuilderDebuggerProxy<>))]
		public sealed class Builder : IList<!0>, ICollection<!0>, IEnumerable<!0>, IEnumerable, IReadOnlyList<!0>, IReadOnlyCollection<!0>
		{
			// Token: 0x060003E6 RID: 998 RVA: 0x0000A3AC File Offset: 0x000085AC
			internal Builder(int capacity)
			{
				Requires.Range(capacity >= 0, "capacity", null);
				this._elements = new T[capacity];
				this._count = 0;
			}

			// Token: 0x060003E7 RID: 999 RVA: 0x0000A3D9 File Offset: 0x000085D9
			internal Builder() : this(8)
			{
			}

			/// <summary>Gets or sets the length of the internal array. When set, the internal array is reallocated to the given capacity if it is not already the specified length.</summary>
			/// <returns>The length of the internal array.</returns>
			// Token: 0x170000AC RID: 172
			// (get) Token: 0x060003E8 RID: 1000 RVA: 0x0000A3E2 File Offset: 0x000085E2
			// (set) Token: 0x060003E9 RID: 1001 RVA: 0x0000A3EC File Offset: 0x000085EC
			public int Capacity
			{
				get
				{
					return this._elements.Length;
				}
				set
				{
					if (value < this._count)
					{
						throw new ArgumentException(SR.CapacityMustBeGreaterThanOrEqualToCount, "value");
					}
					if (value != this._elements.Length)
					{
						if (value > 0)
						{
							T[] array = new T[value];
							if (this._count > 0)
							{
								Array.Copy(this._elements, 0, array, 0, this._count);
							}
							this._elements = array;
							return;
						}
						this._elements = ImmutableArray<T>.Empty.array;
					}
				}
			}

			/// <summary>Gets or sets the number of items in the array.</summary>
			/// <returns>The number of items in the array.</returns>
			// Token: 0x170000AD RID: 173
			// (get) Token: 0x060003EA RID: 1002 RVA: 0x0000A45D File Offset: 0x0000865D
			// (set) Token: 0x060003EB RID: 1003 RVA: 0x0000A468 File Offset: 0x00008668
			public int Count
			{
				get
				{
					return this._count;
				}
				set
				{
					Requires.Range(value >= 0, "value", null);
					if (value < this._count)
					{
						if (this._count - value > 64)
						{
							Array.Clear(this._elements, value, this._count - value);
						}
						else
						{
							for (int i = value; i < this.Count; i++)
							{
								this._elements[i] = default(T);
							}
						}
					}
					else if (value > this._count)
					{
						this.EnsureCapacity(value);
					}
					this._count = value;
				}
			}

			// Token: 0x060003EC RID: 1004 RVA: 0x0000A4F1 File Offset: 0x000086F1
			private static void ThrowIndexOutOfRangeException()
			{
				throw new IndexOutOfRangeException();
			}

			/// <summary>Gets or sets the item at the specified index.</summary>
			/// <param name="index">The index of the item to get or set.</param>
			/// <returns>The item at the specified index.</returns>
			/// <exception cref="T:System.IndexOutOfRangeException">The specified index is not in the array.</exception>
			// Token: 0x170000AE RID: 174
			public T this[int index]
			{
				get
				{
					if (index >= this.Count)
					{
						ImmutableArray<T>.Builder.ThrowIndexOutOfRangeException();
					}
					return this._elements[index];
				}
				set
				{
					if (index >= this.Count)
					{
						ImmutableArray<T>.Builder.ThrowIndexOutOfRangeException();
					}
					this._elements[index] = value;
				}
			}

			/// <summary>Gets a read-only reference to the element at the specified index.</summary>
			/// <param name="index">The item index.</param>
			/// <returns>The read-only reference to the element at the specified index.</returns>
			/// <exception cref="T:System.IndexOutOfRangeException">
			///   <paramref name="index" /> is greater or equal to the array count.</exception>
			// Token: 0x060003EF RID: 1007 RVA: 0x0000A531 File Offset: 0x00008731
			public ref readonly T ItemRef(int index)
			{
				if (index >= this.Count)
				{
					ImmutableArray<T>.Builder.ThrowIndexOutOfRangeException();
				}
				return ref this._elements[index];
			}

			// Token: 0x170000AF RID: 175
			// (get) Token: 0x060003F0 RID: 1008 RVA: 0x0000A54F File Offset: 0x0000874F
			bool ICollection<!0>.IsReadOnly
			{
				get
				{
					return false;
				}
			}

			/// <summary>Returns an immutable array that contains the current contents of this <see cref="T:System.Collections.Immutable.ImmutableArray`1.Builder" />.</summary>
			/// <returns>An immutable array that contains the current contents of this <see cref="T:System.Collections.Immutable.ImmutableArray`1.Builder" />.</returns>
			// Token: 0x060003F1 RID: 1009 RVA: 0x0000A552 File Offset: 0x00008752
			public ImmutableArray<T> ToImmutable()
			{
				return new ImmutableArray<T>(this.ToArray());
			}

			/// <summary>Extracts the internal array as an <see cref="T:System.Collections.Immutable.ImmutableArray`1" /> and replaces it              with a zero length array.</summary>
			/// <exception cref="T:System.InvalidOperationException">When <see cref="P:System.Collections.Immutable.ImmutableArray`1.Builder.Count" /> doesn't              equal <see cref="P:System.Collections.Immutable.ImmutableArray`1.Builder.Capacity" />.</exception>
			// Token: 0x060003F2 RID: 1010 RVA: 0x0000A560 File Offset: 0x00008760
			public ImmutableArray<T> MoveToImmutable()
			{
				if (this.Capacity != this.Count)
				{
					throw new InvalidOperationException(SR.CapacityMustEqualCountOnMove);
				}
				T[] elements = this._elements;
				this._elements = ImmutableArray<T>.Empty.array;
				this._count = 0;
				return new ImmutableArray<T>(elements);
			}

			/// <summary>Removes all items from the array.</summary>
			// Token: 0x060003F3 RID: 1011 RVA: 0x0000A5AA File Offset: 0x000087AA
			public void Clear()
			{
				this.Count = 0;
			}

			/// <summary>Inserts an item in the array at the specified index.</summary>
			/// <param name="index">The zero-based index at which to insert the item.</param>
			/// <param name="item">The object to insert into the array.</param>
			// Token: 0x060003F4 RID: 1012 RVA: 0x0000A5B4 File Offset: 0x000087B4
			public void Insert(int index, T item)
			{
				Requires.Range(index >= 0 && index <= this.Count, "index", null);
				this.EnsureCapacity(this.Count + 1);
				if (index < this.Count)
				{
					Array.Copy(this._elements, index, this._elements, index + 1, this.Count - index);
				}
				this._count++;
				this._elements[index] = item;
			}

			/// <summary>Adds the specified item to the array.</summary>
			/// <param name="item">The object to add to the array.</param>
			// Token: 0x060003F5 RID: 1013 RVA: 0x0000A630 File Offset: 0x00008830
			public void Add(T item)
			{
				int num = this._count + 1;
				this.EnsureCapacity(num);
				this._elements[this._count] = item;
				this._count = num;
			}

			/// <summary>Adds the specified items to the end of the array.</summary>
			/// <param name="items">The items to add to the array.</param>
			// Token: 0x060003F6 RID: 1014 RVA: 0x0000A668 File Offset: 0x00008868
			public void AddRange(IEnumerable<T> items)
			{
				Requires.NotNull<IEnumerable<T>>(items, "items");
				int num;
				if (items.TryGetCount(out num))
				{
					this.EnsureCapacity(this.Count + num);
					if (items.TryCopyTo(this._elements, this._count))
					{
						this._count += num;
						return;
					}
				}
				foreach (T item in items)
				{
					this.Add(item);
				}
			}

			/// <summary>Adds the specified items to the end of the array.</summary>
			/// <param name="items">The items to add to the array.</param>
			// Token: 0x060003F7 RID: 1015 RVA: 0x0000A6F8 File Offset: 0x000088F8
			public void AddRange(params T[] items)
			{
				Requires.NotNull<T[]>(items, "items");
				int count = this.Count;
				this.Count += items.Length;
				Array.Copy(items, 0, this._elements, count, items.Length);
			}

			/// <summary>Adds the specified items that derive from the type currently in the array, to the end of the array.</summary>
			/// <param name="items">The items to add to end of the array.</param>
			/// <typeparam name="TDerived">The type that derives from the type of item already in the array.</typeparam>
			// Token: 0x060003F8 RID: 1016 RVA: 0x0000A738 File Offset: 0x00008938
			public void AddRange<TDerived>(TDerived[] items) where TDerived : T
			{
				Requires.NotNull<TDerived[]>(items, "items");
				int count = this.Count;
				this.Count += items.Length;
				Array.Copy(items, 0, this._elements, count, items.Length);
			}

			/// <summary>Adds the specified items to the end of the array.</summary>
			/// <param name="items">The items to add to the array.</param>
			/// <param name="length">The number of elements from the source array to add.</param>
			// Token: 0x060003F9 RID: 1017 RVA: 0x0000A778 File Offset: 0x00008978
			public void AddRange(T[] items, int length)
			{
				Requires.NotNull<T[]>(items, "items");
				Requires.Range(length >= 0 && length <= items.Length, "length", null);
				int count = this.Count;
				this.Count += length;
				Array.Copy(items, 0, this._elements, count, length);
			}

			/// <summary>Adds the specified items to the end of the array.</summary>
			/// <param name="items">The items to add to the array.</param>
			// Token: 0x060003FA RID: 1018 RVA: 0x0000A7CF File Offset: 0x000089CF
			public void AddRange(ImmutableArray<T> items)
			{
				this.AddRange(items, items.Length);
			}

			/// <summary>Adds the specified items to the end of the array.</summary>
			/// <param name="items">The items to add to the array.</param>
			/// <param name="length">The number of elements from the source array to add.</param>
			// Token: 0x060003FB RID: 1019 RVA: 0x0000A7DF File Offset: 0x000089DF
			public void AddRange(ImmutableArray<T> items, int length)
			{
				Requires.Range(length >= 0, "length", null);
				if (items.array != null)
				{
					this.AddRange(items.array, length);
				}
			}

			/// <summary>Adds the specified items that derive from the type currently in the array, to the end of the array.</summary>
			/// <param name="items">The items to add to the end of the array.</param>
			/// <typeparam name="TDerived">The type that derives from the type of item already in the array.</typeparam>
			// Token: 0x060003FC RID: 1020 RVA: 0x0000A808 File Offset: 0x00008A08
			public void AddRange<TDerived>(ImmutableArray<TDerived> items) where TDerived : T
			{
				if (items.array != null)
				{
					this.AddRange<TDerived>(items.array);
				}
			}

			/// <summary>Adds the specified items to the end of the array.</summary>
			/// <param name="items">The items to add to the array.</param>
			// Token: 0x060003FD RID: 1021 RVA: 0x0000A81E File Offset: 0x00008A1E
			public void AddRange(ImmutableArray<T>.Builder items)
			{
				Requires.NotNull<ImmutableArray<T>.Builder>(items, "items");
				this.AddRange(items._elements, items.Count);
			}

			/// <summary>Adds the specified items that derive from the type currently in the array, to the end of the array.</summary>
			/// <param name="items">The items to add to the end of the array.</param>
			/// <typeparam name="TDerived">The type that derives from the type of item already in the array.</typeparam>
			// Token: 0x060003FE RID: 1022 RVA: 0x0000A83D File Offset: 0x00008A3D
			public void AddRange<TDerived>(ImmutableArray<TDerived>.Builder items) where TDerived : T
			{
				Requires.NotNull<ImmutableArray<TDerived>.Builder>(items, "items");
				this.AddRange<TDerived>(items._elements, items.Count);
			}

			/// <summary>Removes the specified element.</summary>
			/// <param name="element">The item to remove.</param>
			/// <returns>
			///   <see langword="true" /> if <paramref name="element" /> was found and removed; otherwise, <see langword="false" />.</returns>
			// Token: 0x060003FF RID: 1023 RVA: 0x0000A85C File Offset: 0x00008A5C
			public bool Remove(T element)
			{
				int num = this.IndexOf(element);
				if (num >= 0)
				{
					this.RemoveAt(num);
					return true;
				}
				return false;
			}

			/// <summary>Removes the item at the specified index from the array.</summary>
			/// <param name="index">The zero-based index of the item to remove.</param>
			// Token: 0x06000400 RID: 1024 RVA: 0x0000A880 File Offset: 0x00008A80
			public void RemoveAt(int index)
			{
				Requires.Range(index >= 0 && index < this.Count, "index", null);
				if (index < this.Count - 1)
				{
					Array.Copy(this._elements, index + 1, this._elements, index, this.Count - index - 1);
				}
				int count = this.Count;
				this.Count = count - 1;
			}

			/// <summary>Determines whether the array contains a specific value.</summary>
			/// <param name="item">The object to locate in the array.</param>
			/// <returns>
			///   <see langword="true" /> if the object is found; otherwise, <see langword="false" />.</returns>
			// Token: 0x06000401 RID: 1025 RVA: 0x0000A8E2 File Offset: 0x00008AE2
			public bool Contains(T item)
			{
				return this.IndexOf(item) >= 0;
			}

			/// <summary>Creates a new array with the current contents of this <see cref="T:System.Collections.Immutable.ImmutableArray`1.Builder" />.</summary>
			/// <returns>A new array with the contents of this <see cref="T:System.Collections.Immutable.ImmutableArray`1.Builder" />.</returns>
			// Token: 0x06000402 RID: 1026 RVA: 0x0000A8F4 File Offset: 0x00008AF4
			public T[] ToArray()
			{
				if (this.Count == 0)
				{
					return ImmutableArray<T>.Empty.array;
				}
				T[] array = new T[this.Count];
				Array.Copy(this._elements, 0, array, 0, this.Count);
				return array;
			}

			/// <summary>Copies the current contents to the specified array.</summary>
			/// <param name="array">The array to copy to.</param>
			/// <param name="index">The index to start the copy operation.</param>
			// Token: 0x06000403 RID: 1027 RVA: 0x0000A938 File Offset: 0x00008B38
			public void CopyTo(T[] array, int index)
			{
				Requires.NotNull<T[]>(array, "array");
				Requires.Range(index >= 0 && index + this.Count <= array.Length, "index", null);
				Array.Copy(this._elements, 0, array, index, this.Count);
			}

			// Token: 0x06000404 RID: 1028 RVA: 0x0000A988 File Offset: 0x00008B88
			private void EnsureCapacity(int capacity)
			{
				if (this._elements.Length < capacity)
				{
					int newSize = Math.Max(this._elements.Length * 2, capacity);
					Array.Resize<T>(ref this._elements, newSize);
				}
			}

			/// <summary>Determines the index of a specific item in the array.</summary>
			/// <param name="item">The item to locate in the array.</param>
			/// <returns>The index of <paramref name="item" /> if it's found in the list; otherwise, -1.</returns>
			// Token: 0x06000405 RID: 1029 RVA: 0x0000A9BD File Offset: 0x00008BBD
			public int IndexOf(T item)
			{
				return this.IndexOf(item, 0, this._count, EqualityComparer<T>.Default);
			}

			/// <summary>Determines the index of the specified item.</summary>
			/// <param name="item">The item to locate in the array.</param>
			/// <param name="startIndex">The starting position of the search.</param>
			/// <returns>The index of <paramref name="item" /> if it's found in the list; otherwise, -1.</returns>
			// Token: 0x06000406 RID: 1030 RVA: 0x0000A9D2 File Offset: 0x00008BD2
			public int IndexOf(T item, int startIndex)
			{
				return this.IndexOf(item, startIndex, this.Count - startIndex, EqualityComparer<T>.Default);
			}

			/// <summary>Determines the index of the specified item.</summary>
			/// <param name="item">The item to locate in the array.</param>
			/// <param name="startIndex">The starting position of the search.</param>
			/// <param name="count">The number of elements to search.</param>
			/// <returns>The index of <paramref name="item" /> if it's found in the list; otherwise, -1.</returns>
			// Token: 0x06000407 RID: 1031 RVA: 0x0000A9E9 File Offset: 0x00008BE9
			public int IndexOf(T item, int startIndex, int count)
			{
				return this.IndexOf(item, startIndex, count, EqualityComparer<T>.Default);
			}

			/// <summary>Determines the index for the specified item.</summary>
			/// <param name="item">The item to locate in the array.</param>
			/// <param name="startIndex">The index at which to begin the search.</param>
			/// <param name="count">The starting position of the search.</param>
			/// <param name="equalityComparer">The equality comparer to use in the search</param>
			/// <returns>The index of <paramref name="item" /> if it's found in the list; otherwise, -1.</returns>
			// Token: 0x06000408 RID: 1032 RVA: 0x0000A9FC File Offset: 0x00008BFC
			public int IndexOf(T item, int startIndex, int count, IEqualityComparer<T> equalityComparer)
			{
				if (count == 0 && startIndex == 0)
				{
					return -1;
				}
				Requires.Range(startIndex >= 0 && startIndex < this.Count, "startIndex", null);
				Requires.Range(count >= 0 && startIndex + count <= this.Count, "count", null);
				equalityComparer = (equalityComparer ?? EqualityComparer<T>.Default);
				if (equalityComparer == EqualityComparer<T>.Default)
				{
					return Array.IndexOf<T>(this._elements, item, startIndex, count);
				}
				for (int i = startIndex; i < startIndex + count; i++)
				{
					if (equalityComparer.Equals(this._elements[i], item))
					{
						return i;
					}
				}
				return -1;
			}

			/// <summary>Determines the 0-based index of the last occurrence of the specified item in this array.</summary>
			/// <param name="item">The item to search for.</param>
			/// <returns>The 0-based index where the item was found; or -1 if it could not be found.</returns>
			// Token: 0x06000409 RID: 1033 RVA: 0x0000AA98 File Offset: 0x00008C98
			public int LastIndexOf(T item)
			{
				if (this.Count == 0)
				{
					return -1;
				}
				return this.LastIndexOf(item, this.Count - 1, this.Count, EqualityComparer<T>.Default);
			}

			/// <summary>Determines the 0-based index of the last occurrence of the specified item in this array.</summary>
			/// <param name="item">The item to search for.</param>
			/// <param name="startIndex">The starting position of the search.</param>
			/// <returns>The 0-based index into the array where the item was found; or -1 if it could not be found.</returns>
			// Token: 0x0600040A RID: 1034 RVA: 0x0000AABE File Offset: 0x00008CBE
			public int LastIndexOf(T item, int startIndex)
			{
				if (this.Count == 0 && startIndex == 0)
				{
					return -1;
				}
				Requires.Range(startIndex >= 0 && startIndex < this.Count, "startIndex", null);
				return this.LastIndexOf(item, startIndex, startIndex + 1, EqualityComparer<T>.Default);
			}

			/// <summary>Determines the 0-based index of the last occurrence of the specified item in this array.</summary>
			/// <param name="item">The item to search for.</param>
			/// <param name="startIndex">The starting position of the search.</param>
			/// <param name="count">The number of elements to search.</param>
			/// <returns>The 0-based index into the array where the item was found; or -1 if it could not be found.</returns>
			// Token: 0x0600040B RID: 1035 RVA: 0x0000AAF8 File Offset: 0x00008CF8
			public int LastIndexOf(T item, int startIndex, int count)
			{
				return this.LastIndexOf(item, startIndex, count, EqualityComparer<T>.Default);
			}

			/// <summary>Determines the 0-based index of the last occurrence of the specified item in this array.</summary>
			/// <param name="item">The item to search for.</param>
			/// <param name="startIndex">The starting position of the search.</param>
			/// <param name="count">The number of elements to search.</param>
			/// <param name="equalityComparer">The equality comparer to use in the search.</param>
			/// <returns>The 0-based index into the array where the item was found; or -1 if it could not be found.</returns>
			// Token: 0x0600040C RID: 1036 RVA: 0x0000AB08 File Offset: 0x00008D08
			public int LastIndexOf(T item, int startIndex, int count, IEqualityComparer<T> equalityComparer)
			{
				if (count == 0 && startIndex == 0)
				{
					return -1;
				}
				Requires.Range(startIndex >= 0 && startIndex < this.Count, "startIndex", null);
				Requires.Range(count >= 0 && startIndex - count + 1 >= 0, "count", null);
				equalityComparer = (equalityComparer ?? EqualityComparer<T>.Default);
				if (equalityComparer == EqualityComparer<T>.Default)
				{
					return Array.LastIndexOf<T>(this._elements, item, startIndex, count);
				}
				for (int i = startIndex; i >= startIndex - count + 1; i--)
				{
					if (equalityComparer.Equals(item, this._elements[i]))
					{
						return i;
					}
				}
				return -1;
			}

			/// <summary>Reverses the order of elements in the collection.</summary>
			// Token: 0x0600040D RID: 1037 RVA: 0x0000ABA4 File Offset: 0x00008DA4
			public void Reverse()
			{
				int i = 0;
				int num = this._count - 1;
				T[] elements = this._elements;
				while (i < num)
				{
					T t = elements[i];
					elements[i] = elements[num];
					elements[num] = t;
					i++;
					num--;
				}
			}

			/// <summary>Sorts the contents of the array.</summary>
			// Token: 0x0600040E RID: 1038 RVA: 0x0000ABEF File Offset: 0x00008DEF
			public void Sort()
			{
				if (this.Count > 1)
				{
					Array.Sort<T>(this._elements, 0, this.Count, Comparer<T>.Default);
				}
			}

			/// <summary>Sorts the elements in the entire array using the specified <see cref="T:System.Comparison`1" />.</summary>
			/// <param name="comparison">The <see cref="T:System.Comparison`1" /> to use when comparing elements.</param>
			/// <exception cref="T:System.ArgumentNullException">
			///   <paramref name="comparison" /> is null.</exception>
			// Token: 0x0600040F RID: 1039 RVA: 0x0000AC11 File Offset: 0x00008E11
			public void Sort(Comparison<T> comparison)
			{
				Requires.NotNull<Comparison<T>>(comparison, "comparison");
				if (this.Count > 1)
				{
					Array.Sort<T>(this._elements, 0, this._count, Comparer<T>.Create(comparison));
				}
			}

			/// <summary>Sorts the contents of the array.</summary>
			/// <param name="comparer">The comparer to use for sorting. If comparer is <see langword="null" />, the default comparer for the elements type in the array is used.</param>
			// Token: 0x06000410 RID: 1040 RVA: 0x0000AC3F File Offset: 0x00008E3F
			public void Sort(IComparer<T> comparer)
			{
				if (this.Count > 1)
				{
					Array.Sort<T>(this._elements, 0, this._count, comparer);
				}
			}

			/// <summary>Sorts the contents of the array.</summary>
			/// <param name="index">The starting index for the sort.</param>
			/// <param name="count">The number of elements to include in the sort.</param>
			/// <param name="comparer">The comparer to use for sorting. If comparer is <see langword="null" />, the default comparer for the elements type in the array is used.</param>
			// Token: 0x06000411 RID: 1041 RVA: 0x0000AC60 File Offset: 0x00008E60
			public void Sort(int index, int count, IComparer<T> comparer)
			{
				Requires.Range(index >= 0, "index", null);
				Requires.Range(count >= 0 && index + count <= this.Count, "count", null);
				if (count > 1)
				{
					Array.Sort<T>(this._elements, index, count, comparer);
				}
			}

			/// <summary>Gets an object that can be used to iterate through the collection.</summary>
			/// <returns>An object that can be used to iterate through the collection.</returns>
			// Token: 0x06000412 RID: 1042 RVA: 0x0000ACB1 File Offset: 0x00008EB1
			public IEnumerator<T> GetEnumerator()
			{
				int num;
				for (int i = 0; i < this.Count; i = num + 1)
				{
					yield return this[i];
					num = i;
				}
				yield break;
			}

			// Token: 0x06000413 RID: 1043 RVA: 0x0000ACC0 File Offset: 0x00008EC0
			IEnumerator<T> IEnumerable<!0>.GetEnumerator()
			{
				return this.GetEnumerator();
			}

			/// <summary>Returns an enumerator that iterates through the array.</summary>
			/// <returns>An enumerator that iterates through the array.</returns>
			// Token: 0x06000414 RID: 1044 RVA: 0x0000ACC8 File Offset: 0x00008EC8
			IEnumerator IEnumerable.GetEnumerator()
			{
				return this.GetEnumerator();
			}

			// Token: 0x06000415 RID: 1045 RVA: 0x0000ACD0 File Offset: 0x00008ED0
			private void AddRange<TDerived>(TDerived[] items, int length) where TDerived : T
			{
				this.EnsureCapacity(this.Count + length);
				int count = this.Count;
				this.Count += length;
				T[] elements = this._elements;
				for (int i = 0; i < length; i++)
				{
					elements[count + i] = (T)((object)items[i]);
				}
			}

			// Token: 0x0400006E RID: 110
			private T[] _elements;

			// Token: 0x0400006F RID: 111
			private int _count;
		}

		/// <summary>An array enumerator.
		/// NuGet package: System.Collections.Immutable (about immutable collections and how to install)</summary>
		/// <typeparam name="T" />
		// Token: 0x0200004F RID: 79
		public struct Enumerator
		{
			// Token: 0x06000416 RID: 1046 RVA: 0x0000AD2D File Offset: 0x00008F2D
			internal Enumerator(T[] array)
			{
				this._array = array;
				this._index = -1;
			}

			/// <summary>Gets the current item.</summary>
			/// <returns>The current item.</returns>
			// Token: 0x170000B0 RID: 176
			// (get) Token: 0x06000417 RID: 1047 RVA: 0x0000AD3D File Offset: 0x00008F3D
			public T Current
			{
				get
				{
					return this._array[this._index];
				}
			}

			/// <summary>Advances to the next value in the array.</summary>
			/// <returns>
			///   <see langword="true" /> if another item exists in the array; otherwise, <see langword="false" />.</returns>
			// Token: 0x06000418 RID: 1048 RVA: 0x0000AD50 File Offset: 0x00008F50
			public bool MoveNext()
			{
				int num = this._index + 1;
				this._index = num;
				return num < this._array.Length;
			}

			// Token: 0x04000070 RID: 112
			private readonly T[] _array;

			// Token: 0x04000071 RID: 113
			private int _index;
		}

		// Token: 0x02000050 RID: 80
		private class EnumeratorObject : IEnumerator<!0>, IDisposable, IEnumerator
		{
			// Token: 0x06000419 RID: 1049 RVA: 0x0000AD78 File Offset: 0x00008F78
			private EnumeratorObject(T[] array)
			{
				this._index = -1;
				this._array = array;
			}

			// Token: 0x170000B1 RID: 177
			// (get) Token: 0x0600041A RID: 1050 RVA: 0x0000AD8E File Offset: 0x00008F8E
			public T Current
			{
				get
				{
					if (this._index < this._array.Length)
					{
						return this._array[this._index];
					}
					throw new InvalidOperationException();
				}
			}

			// Token: 0x170000B2 RID: 178
			// (get) Token: 0x0600041B RID: 1051 RVA: 0x0000ADB7 File Offset: 0x00008FB7
			object IEnumerator.Current
			{
				get
				{
					return this.Current;
				}
			}

			// Token: 0x0600041C RID: 1052 RVA: 0x0000ADC4 File Offset: 0x00008FC4
			public bool MoveNext()
			{
				int num = this._index + 1;
				int num2 = this._array.Length;
				if (num <= num2)
				{
					this._index = num;
					return num < num2;
				}
				return false;
			}

			// Token: 0x0600041D RID: 1053 RVA: 0x0000ADF4 File Offset: 0x00008FF4
			void IEnumerator.Reset()
			{
				this._index = -1;
			}

			// Token: 0x0600041E RID: 1054 RVA: 0x0000ADFD File Offset: 0x00008FFD
			public void Dispose()
			{
			}

			// Token: 0x0600041F RID: 1055 RVA: 0x0000ADFF File Offset: 0x00008FFF
			internal static IEnumerator<T> Create(T[] array)
			{
				if (array.Length != 0)
				{
					return new ImmutableArray<T>.EnumeratorObject(array);
				}
				return ImmutableArray<T>.EnumeratorObject.s_EmptyEnumerator;
			}

			// Token: 0x04000072 RID: 114
			private static readonly IEnumerator<T> s_EmptyEnumerator = new ImmutableArray<T>.EnumeratorObject(ImmutableArray<T>.Empty.array);

			// Token: 0x04000073 RID: 115
			private readonly T[] _array;

			// Token: 0x04000074 RID: 116
			private int _index;
		}
	}
}
