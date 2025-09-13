using System;
using System.Collections.Generic;

namespace System.Collections.Immutable
{
	/// <summary>Provides a set of initialization methods for instances of the <see cref="T:System.Collections.Immutable.ImmutableSortedSet`1" /> class.
	/// NuGet package: System.Collections.Immutable (about immutable collections and how to install)</summary>
	// Token: 0x02000030 RID: 48
	public static class ImmutableSortedSet
	{
		/// <summary>Creates an empty immutable sorted set.</summary>
		/// <typeparam name="T">The type of items to be stored in the immutable set.</typeparam>
		/// <returns>An empty immutable sorted set.</returns>
		// Token: 0x060002D8 RID: 728 RVA: 0x00008070 File Offset: 0x00006270
		public static ImmutableSortedSet<T> Create<T>()
		{
			return ImmutableSortedSet<T>.Empty;
		}

		/// <summary>Creates an empty immutable sorted set that uses the specified comparer.</summary>
		/// <param name="comparer">The implementation to use when comparing items in the set.</param>
		/// <typeparam name="T">The type of items in the immutable set.</typeparam>
		/// <returns>An empty immutable set.</returns>
		// Token: 0x060002D9 RID: 729 RVA: 0x00008077 File Offset: 0x00006277
		public static ImmutableSortedSet<T> Create<T>(IComparer<T> comparer)
		{
			return ImmutableSortedSet<T>.Empty.WithComparer(comparer);
		}

		/// <summary>Creates a new immutable sorted set that contains the specified item.</summary>
		/// <param name="item">The item to prepopulate the set with.</param>
		/// <typeparam name="T">The type of items in the immutable set.</typeparam>
		/// <returns>A new immutable set that contains the specified item.</returns>
		// Token: 0x060002DA RID: 730 RVA: 0x00008084 File Offset: 0x00006284
		public static ImmutableSortedSet<T> Create<T>(T item)
		{
			return ImmutableSortedSet<T>.Empty.Add(item);
		}

		/// <summary>Creates a new immutable sorted set that contains the specified item and uses the specified comparer.</summary>
		/// <param name="comparer">The implementation to use when comparing items in the set.</param>
		/// <param name="item">The item to prepopulate the set with.</param>
		/// <typeparam name="T">The type of items stored in the immutable set.</typeparam>
		/// <returns>A new immutable set that contains the specified item.</returns>
		// Token: 0x060002DB RID: 731 RVA: 0x00008091 File Offset: 0x00006291
		public static ImmutableSortedSet<T> Create<T>(IComparer<T> comparer, T item)
		{
			return ImmutableSortedSet<T>.Empty.WithComparer(comparer).Add(item);
		}

		/// <summary>Creates a new immutable collection that contains the specified items.</summary>
		/// <param name="items">The items to add to the set with before it's immutable.</param>
		/// <typeparam name="T">The type of items stored by the collection.</typeparam>
		/// <returns>The new immutable set that contains the specified items.</returns>
		// Token: 0x060002DC RID: 732 RVA: 0x000080A4 File Offset: 0x000062A4
		public static ImmutableSortedSet<T> CreateRange<T>(IEnumerable<T> items)
		{
			return ImmutableSortedSet<T>.Empty.Union(items);
		}

		/// <summary>Creates a new immutable collection that contains the specified items.</summary>
		/// <param name="comparer">The comparer to use to compare elements in this set.</param>
		/// <param name="items">The items to add to the set before it's immutable.</param>
		/// <typeparam name="T">The type of items stored by the collection.</typeparam>
		/// <returns>The new immutable set that contains the specified items.</returns>
		// Token: 0x060002DD RID: 733 RVA: 0x000080B1 File Offset: 0x000062B1
		public static ImmutableSortedSet<T> CreateRange<T>(IComparer<T> comparer, IEnumerable<T> items)
		{
			return ImmutableSortedSet<T>.Empty.WithComparer(comparer).Union(items);
		}

		/// <summary>Creates a new immutable sorted set that contains the specified array of items.</summary>
		/// <param name="items">An array that contains the items to prepopulate the set with.</param>
		/// <typeparam name="T">The type of items in the immutable set.</typeparam>
		/// <returns>A new immutable set that contains the specified items.</returns>
		// Token: 0x060002DE RID: 734 RVA: 0x000080C4 File Offset: 0x000062C4
		public static ImmutableSortedSet<T> Create<T>(params T[] items)
		{
			return ImmutableSortedSet<T>.Empty.Union(items);
		}

		/// <summary>Creates a new immutable sorted set that contains the specified array of items and uses the specified comparer.</summary>
		/// <param name="comparer">The implementation to use when comparing items in the set.</param>
		/// <param name="items">An array that contains the items to prepopulate the set with.</param>
		/// <typeparam name="T">The type of items in the immutable set.</typeparam>
		/// <returns>A new immutable set that contains the specified items.</returns>
		// Token: 0x060002DF RID: 735 RVA: 0x000080D1 File Offset: 0x000062D1
		public static ImmutableSortedSet<T> Create<T>(IComparer<T> comparer, params T[] items)
		{
			return ImmutableSortedSet<T>.Empty.WithComparer(comparer).Union(items);
		}

		/// <summary>Returns a collection that can be used to build an immutable sorted set.</summary>
		/// <typeparam name="T">The type of items stored by the collection.</typeparam>
		/// <returns>The immutable collection builder.</returns>
		// Token: 0x060002E0 RID: 736 RVA: 0x000080E4 File Offset: 0x000062E4
		public static ImmutableSortedSet<T>.Builder CreateBuilder<T>()
		{
			return ImmutableSortedSet.Create<T>().ToBuilder();
		}

		/// <summary>Returns a collection that can be used to build an immutable sorted set.</summary>
		/// <param name="comparer">The comparer used to compare items in the set for equality.</param>
		/// <typeparam name="T">The type of items stored by the collection.</typeparam>
		/// <returns>The immutable collection.</returns>
		// Token: 0x060002E1 RID: 737 RVA: 0x000080F0 File Offset: 0x000062F0
		public static ImmutableSortedSet<T>.Builder CreateBuilder<T>(IComparer<T> comparer)
		{
			return ImmutableSortedSet.Create<T>(comparer).ToBuilder();
		}

		/// <summary>Enumerates a sequence, produces an immutable sorted set of its contents, and uses the specified comparer.</summary>
		/// <param name="source">The sequence to enumerate.</param>
		/// <param name="comparer">The comparer to use for initializing and adding members to the sorted set.</param>
		/// <typeparam name="TSource">The type of the elements in the sequence.</typeparam>
		/// <returns>An immutable sorted set that contains the items in the specified sequence.</returns>
		// Token: 0x060002E2 RID: 738 RVA: 0x00008100 File Offset: 0x00006300
		public static ImmutableSortedSet<TSource> ToImmutableSortedSet<TSource>(this IEnumerable<TSource> source, IComparer<TSource> comparer)
		{
			ImmutableSortedSet<TSource> immutableSortedSet = source as ImmutableSortedSet<TSource>;
			if (immutableSortedSet != null)
			{
				return immutableSortedSet.WithComparer(comparer);
			}
			return ImmutableSortedSet<TSource>.Empty.WithComparer(comparer).Union(source);
		}

		/// <summary>Enumerates a sequence and produces an immutable sorted set of its contents.</summary>
		/// <param name="source">The sequence to enumerate.</param>
		/// <typeparam name="TSource">The type of the elements in the sequence.</typeparam>
		/// <returns>An immutable sorted set that contains the items in the specified sequence.</returns>
		// Token: 0x060002E3 RID: 739 RVA: 0x00008130 File Offset: 0x00006330
		public static ImmutableSortedSet<TSource> ToImmutableSortedSet<TSource>(this IEnumerable<TSource> source)
		{
			return source.ToImmutableSortedSet(null);
		}

		/// <summary>Creates an immutable sorted set from the current contents of the builder's set.</summary>
		/// <param name="builder">The builder to create the immutable sorted set from.</param>
		/// <typeparam name="TSource">The type of the elements in the immutable sorted set.</typeparam>
		/// <returns>An immutable sorted set that contains the current contents in the builder's set.</returns>
		// Token: 0x060002E4 RID: 740 RVA: 0x00008139 File Offset: 0x00006339
		public static ImmutableSortedSet<TSource> ToImmutableSortedSet<TSource>(this ImmutableSortedSet<TSource>.Builder builder)
		{
			Requires.NotNull<ImmutableSortedSet<TSource>.Builder>(builder, "builder");
			return builder.ToImmutable();
		}
	}
}
