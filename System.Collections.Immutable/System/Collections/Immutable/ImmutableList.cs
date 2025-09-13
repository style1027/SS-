using System;
using System.Collections.Generic;

namespace System.Collections.Immutable
{
	/// <summary>Provides a set of initialization methods for instances of the <see cref="T:System.Collections.Immutable.ImmutableList`1" /> class.
	/// NuGet package: System.Collections.Immutable (about immutable collections and how to install)</summary>
	// Token: 0x02000028 RID: 40
	public static class ImmutableList
	{
		/// <summary>Creates an empty immutable list.</summary>
		/// <typeparam name="T">The type of items to be stored in the .</typeparam>
		/// <returns>An empty immutable list.</returns>
		// Token: 0x060001F8 RID: 504 RVA: 0x000068E2 File Offset: 0x00004AE2
		public static ImmutableList<T> Create<T>()
		{
			return ImmutableList<T>.Empty;
		}

		/// <summary>Creates a new immutable list that contains the specified item.</summary>
		/// <param name="item">The item to prepopulate the list with.</param>
		/// <typeparam name="T">The type of items in the .</typeparam>
		/// <returns>A new  that contains the specified item.</returns>
		// Token: 0x060001F9 RID: 505 RVA: 0x000068E9 File Offset: 0x00004AE9
		public static ImmutableList<T> Create<T>(T item)
		{
			return ImmutableList<T>.Empty.Add(item);
		}

		/// <summary>Creates a new immutable list that contains the specified items.</summary>
		/// <param name="items">The items to add to the list.</param>
		/// <typeparam name="T">The type of items in the .</typeparam>
		/// <returns>An immutable list that contains the specified items.</returns>
		// Token: 0x060001FA RID: 506 RVA: 0x000068F6 File Offset: 0x00004AF6
		public static ImmutableList<T> CreateRange<T>(IEnumerable<T> items)
		{
			return ImmutableList<T>.Empty.AddRange(items);
		}

		/// <summary>Creates a new immutable list that contains the specified array of items.</summary>
		/// <param name="items">An array that contains the items to prepopulate the list with.</param>
		/// <typeparam name="T">The type of items in the .</typeparam>
		/// <returns>A new immutable list that contains the specified items.</returns>
		// Token: 0x060001FB RID: 507 RVA: 0x00006903 File Offset: 0x00004B03
		public static ImmutableList<T> Create<T>(params T[] items)
		{
			return ImmutableList<T>.Empty.AddRange(items);
		}

		/// <summary>Creates a new immutable list builder.</summary>
		/// <typeparam name="T">The type of items stored by the collection.</typeparam>
		/// <returns>The immutable collection builder.</returns>
		// Token: 0x060001FC RID: 508 RVA: 0x00006910 File Offset: 0x00004B10
		public static ImmutableList<T>.Builder CreateBuilder<T>()
		{
			return ImmutableList.Create<T>().ToBuilder();
		}

		/// <summary>Enumerates a sequence and produces an immutable list of its contents.</summary>
		/// <param name="source">The sequence to enumerate.</param>
		/// <typeparam name="TSource">The type of the elements in the sequence.</typeparam>
		/// <returns>An immutable list that contains the items in the specified sequence.</returns>
		// Token: 0x060001FD RID: 509 RVA: 0x0000691C File Offset: 0x00004B1C
		public static ImmutableList<TSource> ToImmutableList<TSource>(this IEnumerable<TSource> source)
		{
			ImmutableList<TSource> immutableList = source as ImmutableList<TSource>;
			if (immutableList != null)
			{
				return immutableList;
			}
			return ImmutableList<TSource>.Empty.AddRange(source);
		}

		/// <summary>Creates an immutable list from the current contents of the builder's collection.</summary>
		/// <param name="builder">The builder to create the immutable list from.</param>
		/// <typeparam name="TSource">The type of the elements in the list.</typeparam>
		/// <returns>An immutable list that contains the current contents in the builder's collection.</returns>
		// Token: 0x060001FE RID: 510 RVA: 0x00006940 File Offset: 0x00004B40
		public static ImmutableList<TSource> ToImmutableList<TSource>(this ImmutableList<TSource>.Builder builder)
		{
			Requires.NotNull<ImmutableList<TSource>.Builder>(builder, "builder");
			return builder.ToImmutable();
		}

		/// <summary>Replaces the first equal element in the list with the specified element.</summary>
		/// <param name="list">The list to search.</param>
		/// <param name="oldValue">The element to replace.</param>
		/// <param name="newValue">The element to replace the old element with.</param>
		/// <typeparam name="T">The type of items in the list.</typeparam>
		/// <returns>The new list -- even if the value being replaced is equal to the new value for that position.</returns>
		/// <exception cref="T:System.ArgumentException">Thrown when the old value does not exist in the list.</exception>
		// Token: 0x060001FF RID: 511 RVA: 0x00006953 File Offset: 0x00004B53
		public static IImmutableList<T> Replace<T>(this IImmutableList<T> list, T oldValue, T newValue)
		{
			Requires.NotNull<IImmutableList<T>>(list, "list");
			return list.Replace(oldValue, newValue, EqualityComparer<T>.Default);
		}

		/// <summary>Removes the specified value from this list.</summary>
		/// <param name="list">The list to search.</param>
		/// <param name="value">The value to remove.</param>
		/// <typeparam name="T">The type of items in the list.</typeparam>
		/// <returns>A new immutable list with the element removed, or this list if the element is not in this list.</returns>
		// Token: 0x06000200 RID: 512 RVA: 0x0000696D File Offset: 0x00004B6D
		public static IImmutableList<T> Remove<T>(this IImmutableList<T> list, T value)
		{
			Requires.NotNull<IImmutableList<T>>(list, "list");
			return list.Remove(value, EqualityComparer<T>.Default);
		}

		/// <summary>Removes the specified values from this list.</summary>
		/// <param name="list">The list to search.</param>
		/// <param name="items">The items to remove if matches are found in this list.</param>
		/// <typeparam name="T">The type of items in the list.</typeparam>
		/// <returns>A new immutable list with the elements removed.</returns>
		// Token: 0x06000201 RID: 513 RVA: 0x00006986 File Offset: 0x00004B86
		public static IImmutableList<T> RemoveRange<T>(this IImmutableList<T> list, IEnumerable<T> items)
		{
			Requires.NotNull<IImmutableList<T>>(list, "list");
			return list.RemoveRange(items, EqualityComparer<T>.Default);
		}

		/// <summary>Searches for the specified object and returns the zero-based index of the first occurrence within the list.</summary>
		/// <param name="list">The list to search.</param>
		/// <param name="item">The object to locate in the list. The value can be null for reference types.</param>
		/// <typeparam name="T">The type of items in the list.</typeparam>
		/// <returns>The zero-based index of the first occurrence of item within the range of elements in the list that extends from index to the last element, if found; otherwise, -1.</returns>
		// Token: 0x06000202 RID: 514 RVA: 0x0000699F File Offset: 0x00004B9F
		public static int IndexOf<T>(this IImmutableList<T> list, T item)
		{
			Requires.NotNull<IImmutableList<T>>(list, "list");
			return list.IndexOf(item, 0, list.Count, EqualityComparer<T>.Default);
		}

		/// <summary>Searches for the specified object and returns the zero-based index of the first occurrence within the list.</summary>
		/// <param name="list">The list to search.</param>
		/// <param name="item">The object to locate in the Immutable list. The value can be null for reference types.</param>
		/// <param name="equalityComparer">The equality comparer to use in the search.</param>
		/// <typeparam name="T">The type of items in the list.</typeparam>
		/// <returns>The zero-based index of the first occurrence of item within the range of elements in the immutable list that extends from index to the last element, if found; otherwise, -1.</returns>
		// Token: 0x06000203 RID: 515 RVA: 0x000069BF File Offset: 0x00004BBF
		public static int IndexOf<T>(this IImmutableList<T> list, T item, IEqualityComparer<T> equalityComparer)
		{
			Requires.NotNull<IImmutableList<T>>(list, "list");
			return list.IndexOf(item, 0, list.Count, equalityComparer);
		}

		/// <summary>Searches for the specified object and returns the zero-based index of the first occurrence within the range of elements in the immutable list that extends from the specified index to the last element.</summary>
		/// <param name="list">The list to search.</param>
		/// <param name="item">The object to locate in the Immutable list. The value can be null for reference types.</param>
		/// <param name="startIndex">The zero-based starting index of the search. 0 (zero) is valid in an empty list.</param>
		/// <typeparam name="T">The type of items in the list.</typeparam>
		/// <returns>The zero-based index of the first occurrence of item within the range of elements in the Immutable list that extends from index to the last element, if found; otherwise, -1.</returns>
		// Token: 0x06000204 RID: 516 RVA: 0x000069DB File Offset: 0x00004BDB
		public static int IndexOf<T>(this IImmutableList<T> list, T item, int startIndex)
		{
			Requires.NotNull<IImmutableList<T>>(list, "list");
			return list.IndexOf(item, startIndex, list.Count - startIndex, EqualityComparer<T>.Default);
		}

		/// <summary>Searches for the specified object and returns the zero-based index of the first occurrence within the range of elements in the immutable list that extends from the specified index to the last element.</summary>
		/// <param name="list">The list to search.</param>
		/// <param name="item">The object to locate in the Immutable list. The value can be null for reference types.</param>
		/// <param name="startIndex">The zero-based starting index of the search. 0 (zero) is valid in an empty list.</param>
		/// <param name="count">The number of elements in the section to search.</param>
		/// <typeparam name="T">The type of items in the list.</typeparam>
		/// <returns>The zero-based index of the first occurrence of item within the range of elements in the Immutable list that extends from index to the last element, if found; otherwise, -1.</returns>
		// Token: 0x06000205 RID: 517 RVA: 0x000069FD File Offset: 0x00004BFD
		public static int IndexOf<T>(this IImmutableList<T> list, T item, int startIndex, int count)
		{
			Requires.NotNull<IImmutableList<T>>(list, "list");
			return list.IndexOf(item, startIndex, count, EqualityComparer<T>.Default);
		}

		/// <summary>Searches for the specified object and returns the zero-based index of the last occurrence within the entire immutable list.</summary>
		/// <param name="list">The list to search.</param>
		/// <param name="item">The object to locate in the Immutable list. The value can be null for reference types.</param>
		/// <typeparam name="T">The type of items in the list.</typeparam>
		/// <returns>The zero-based index of the last occurrence of item within the entire the Immutable list, if found; otherwise, -1.</returns>
		// Token: 0x06000206 RID: 518 RVA: 0x00006A18 File Offset: 0x00004C18
		public static int LastIndexOf<T>(this IImmutableList<T> list, T item)
		{
			Requires.NotNull<IImmutableList<T>>(list, "list");
			if (list.Count == 0)
			{
				return -1;
			}
			return list.LastIndexOf(item, list.Count - 1, list.Count, EqualityComparer<T>.Default);
		}

		/// <summary>Searches for the specified object and returns the zero-based index of the last occurrence within the entire immutable list.</summary>
		/// <param name="list">The list to search.</param>
		/// <param name="item">The object to locate in the Immutable list. The value can be null for reference types.</param>
		/// <param name="equalityComparer">The equality comparer to use in the search.</param>
		/// <typeparam name="T">The type of items in the list.</typeparam>
		/// <returns>The zero-based index of the last occurrence of item within the entire the Immutable list, if found; otherwise, -1.</returns>
		// Token: 0x06000207 RID: 519 RVA: 0x00006A49 File Offset: 0x00004C49
		public static int LastIndexOf<T>(this IImmutableList<T> list, T item, IEqualityComparer<T> equalityComparer)
		{
			Requires.NotNull<IImmutableList<T>>(list, "list");
			if (list.Count == 0)
			{
				return -1;
			}
			return list.LastIndexOf(item, list.Count - 1, list.Count, equalityComparer);
		}

		/// <summary>Searches for the specified object and returns the zero-based index of the last occurrence within the range of elements in the immutable list that extends from the first element to the specified index.</summary>
		/// <param name="list">The list to search.</param>
		/// <param name="item">The object to locate in the Immutable list. The value can be null for reference types.</param>
		/// <param name="startIndex">The zero-based starting index of the backward search.</param>
		/// <typeparam name="T">The type of items in the list.</typeparam>
		/// <returns>The zero-based index of the last occurrence of item within the range of elements in the Immutable list that extends from the first element to index, if found; otherwise, -1.</returns>
		// Token: 0x06000208 RID: 520 RVA: 0x00006A76 File Offset: 0x00004C76
		public static int LastIndexOf<T>(this IImmutableList<T> list, T item, int startIndex)
		{
			Requires.NotNull<IImmutableList<T>>(list, "list");
			if (list.Count == 0 && startIndex == 0)
			{
				return -1;
			}
			return list.LastIndexOf(item, startIndex, startIndex + 1, EqualityComparer<T>.Default);
		}

		/// <summary>Searches for the specified object and returns the zero-based index of the last occurrence within the range of elements in the immutable list that extends from the first element to the specified index.</summary>
		/// <param name="list">The list to search.</param>
		/// <param name="item">The object to locate in the Immutable list. The value can be null for reference types.</param>
		/// <param name="startIndex">The zero-based starting index of the backward search.</param>
		/// <param name="count">The number of elements in the section to search.</param>
		/// <typeparam name="T">The type of items in the list.</typeparam>
		/// <returns>The zero-based index of the last occurrence of item within the range of elements in the Immutable list that extends from the first element to index, if found; otherwise, -1.</returns>
		// Token: 0x06000209 RID: 521 RVA: 0x00006AA0 File Offset: 0x00004CA0
		public static int LastIndexOf<T>(this IImmutableList<T> list, T item, int startIndex, int count)
		{
			Requires.NotNull<IImmutableList<T>>(list, "list");
			return list.LastIndexOf(item, startIndex, count, EqualityComparer<T>.Default);
		}
	}
}
