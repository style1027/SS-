using System;
using System.Collections.Generic;

namespace System.Collections.Immutable
{
	/// <summary>Provides a set of initialization methods for instances of the <see cref="T:System.Collections.Immutable.ImmutableHashSet`1" /> class.
	/// NuGet package: System.Collections.Immutable (about immutable collections and how to install)</summary>
	// Token: 0x02000026 RID: 38
	public static class ImmutableHashSet
	{
		/// <summary>Creates an empty immutable hash set.</summary>
		/// <typeparam name="T">The type of items to be stored in the immutable hash set.</typeparam>
		/// <returns>An empty immutable hash set.</returns>
		// Token: 0x060001DA RID: 474 RVA: 0x00006344 File Offset: 0x00004544
		public static ImmutableHashSet<T> Create<T>()
		{
			return ImmutableHashSet<T>.Empty;
		}

		/// <summary>Creates an empty immutable hash set that uses the specified equality comparer.</summary>
		/// <param name="equalityComparer">The object to use for comparing objects in the set for equality.</param>
		/// <typeparam name="T">The type of items in the immutable hash set.</typeparam>
		/// <returns>An empty immutable hash set.</returns>
		// Token: 0x060001DB RID: 475 RVA: 0x0000634B File Offset: 0x0000454B
		public static ImmutableHashSet<T> Create<T>(IEqualityComparer<T> equalityComparer)
		{
			return ImmutableHashSet<T>.Empty.WithComparer(equalityComparer);
		}

		/// <summary>Creates a new immutable hash set that contains the specified item.</summary>
		/// <param name="item">The item to prepopulate the hash set with.</param>
		/// <typeparam name="T">The type of items in the immutable hash set.</typeparam>
		/// <returns>A new immutable hash set that contains the specified item.</returns>
		// Token: 0x060001DC RID: 476 RVA: 0x00006358 File Offset: 0x00004558
		public static ImmutableHashSet<T> Create<T>(T item)
		{
			return ImmutableHashSet<T>.Empty.Add(item);
		}

		/// <summary>Creates a new immutable hash set that contains the specified item and uses the specified equality comparer for the set type.</summary>
		/// <param name="equalityComparer">The object to use for comparing objects in the set for equality.</param>
		/// <param name="item">The item to prepopulate the hash set with.</param>
		/// <typeparam name="T">The type of items in the immutable hash set.</typeparam>
		/// <returns>A new immutable hash set that contains the specified item.</returns>
		// Token: 0x060001DD RID: 477 RVA: 0x00006365 File Offset: 0x00004565
		public static ImmutableHashSet<T> Create<T>(IEqualityComparer<T> equalityComparer, T item)
		{
			return ImmutableHashSet<T>.Empty.WithComparer(equalityComparer).Add(item);
		}

		/// <summary>Creates a new immutable hash set prefilled with the specified items.</summary>
		/// <param name="items">The items to add to the hash set.</param>
		/// <typeparam name="T">The type of items stored by the collection.</typeparam>
		/// <returns>The new immutable hash set that contains the specified items.</returns>
		// Token: 0x060001DE RID: 478 RVA: 0x00006378 File Offset: 0x00004578
		public static ImmutableHashSet<T> CreateRange<T>(IEnumerable<T> items)
		{
			return ImmutableHashSet<T>.Empty.Union(items);
		}

		/// <summary>Creates a new immutable hash set that contains the specified items and uses the specified equality comparer for the set type.</summary>
		/// <param name="equalityComparer">The object to use for comparing objects in the set for equality.</param>
		/// <param name="items">The items add to the collection before immutability is applied.</param>
		/// <typeparam name="T">The type of items stored in the collection.</typeparam>
		/// <returns>The new immutable hash set.</returns>
		// Token: 0x060001DF RID: 479 RVA: 0x00006385 File Offset: 0x00004585
		public static ImmutableHashSet<T> CreateRange<T>(IEqualityComparer<T> equalityComparer, IEnumerable<T> items)
		{
			return ImmutableHashSet<T>.Empty.WithComparer(equalityComparer).Union(items);
		}

		/// <summary>Creates a new immutable hash set that contains the specified array of items.</summary>
		/// <param name="items">An array that contains the items to prepopulate the hash set with.</param>
		/// <typeparam name="T">The type of items in the immutable hash set.</typeparam>
		/// <returns>A new immutable hash set that contains the specified items.</returns>
		// Token: 0x060001E0 RID: 480 RVA: 0x00006398 File Offset: 0x00004598
		public static ImmutableHashSet<T> Create<T>(params T[] items)
		{
			return ImmutableHashSet<T>.Empty.Union(items);
		}

		/// <summary>Creates a new immutable hash set that contains the items in the specified collection and uses the specified equality comparer for the set type.</summary>
		/// <param name="equalityComparer">The object to use for comparing objects in the set for equality.</param>
		/// <param name="items">An array that contains the items to prepopulate the hash set with.</param>
		/// <typeparam name="T">The type of items stored in the immutable hash set.</typeparam>
		/// <returns>A new immutable hash set that contains the specified items.</returns>
		// Token: 0x060001E1 RID: 481 RVA: 0x000063A5 File Offset: 0x000045A5
		public static ImmutableHashSet<T> Create<T>(IEqualityComparer<T> equalityComparer, params T[] items)
		{
			return ImmutableHashSet<T>.Empty.WithComparer(equalityComparer).Union(items);
		}

		/// <summary>Creates a new immutable hash set builder.</summary>
		/// <typeparam name="T">The type of items stored by the collection.</typeparam>
		/// <returns>The immutable hash set builder.</returns>
		// Token: 0x060001E2 RID: 482 RVA: 0x000063B8 File Offset: 0x000045B8
		public static ImmutableHashSet<T>.Builder CreateBuilder<T>()
		{
			return ImmutableHashSet.Create<T>().ToBuilder();
		}

		/// <summary>Creates a new immutable hash set builder.</summary>
		/// <param name="equalityComparer">The object to use for comparing objects in the set for equality.</param>
		/// <typeparam name="T">The type of items stored by the collection.</typeparam>
		/// <returns>The new immutable hash set builder.</returns>
		// Token: 0x060001E3 RID: 483 RVA: 0x000063C4 File Offset: 0x000045C4
		public static ImmutableHashSet<T>.Builder CreateBuilder<T>(IEqualityComparer<T> equalityComparer)
		{
			return ImmutableHashSet.Create<T>(equalityComparer).ToBuilder();
		}

		/// <summary>Enumerates a sequence, produces an immutable hash set of its contents, and uses the specified equality comparer for the set type.</summary>
		/// <param name="source">The sequence to enumerate.</param>
		/// <param name="equalityComparer">The object to use for comparing objects in the set for equality.</param>
		/// <typeparam name="TSource">The type of the elements in the sequence.</typeparam>
		/// <returns>An immutable hash set that contains the items in the specified sequence and uses the specified equality comparer.</returns>
		// Token: 0x060001E4 RID: 484 RVA: 0x000063D4 File Offset: 0x000045D4
		public static ImmutableHashSet<TSource> ToImmutableHashSet<TSource>(this IEnumerable<TSource> source, IEqualityComparer<TSource> equalityComparer)
		{
			ImmutableHashSet<TSource> immutableHashSet = source as ImmutableHashSet<TSource>;
			if (immutableHashSet != null)
			{
				return immutableHashSet.WithComparer(equalityComparer);
			}
			return ImmutableHashSet<TSource>.Empty.WithComparer(equalityComparer).Union(source);
		}

		/// <summary>Creates an immutable hash set from the current contents of the builder's set.</summary>
		/// <param name="builder">The builder to create the immutable hash set from.</param>
		/// <typeparam name="TSource">The type of the elements in the hash set.</typeparam>
		/// <returns>An immutable hash set that contains the current contents in the builder's set.</returns>
		// Token: 0x060001E5 RID: 485 RVA: 0x00006404 File Offset: 0x00004604
		public static ImmutableHashSet<TSource> ToImmutableHashSet<TSource>(this ImmutableHashSet<TSource>.Builder builder)
		{
			Requires.NotNull<ImmutableHashSet<TSource>.Builder>(builder, "builder");
			return builder.ToImmutable();
		}

		/// <summary>Enumerates a sequence and produces an immutable hash set of its contents.</summary>
		/// <param name="source">The sequence to enumerate.</param>
		/// <typeparam name="TSource">The type of the elements in the sequence.</typeparam>
		/// <returns>An immutable hash set that contains the items in the specified sequence.</returns>
		// Token: 0x060001E6 RID: 486 RVA: 0x00006417 File Offset: 0x00004617
		public static ImmutableHashSet<TSource> ToImmutableHashSet<TSource>(this IEnumerable<TSource> source)
		{
			return source.ToImmutableHashSet(null);
		}
	}
}
