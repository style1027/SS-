using System;
using System.Collections.Generic;
using System.Linq;

namespace System.Collections.Immutable
{
	/// <summary>Provides a set of initialization methods for instances of the <see cref="T:System.Collections.Immutable.ImmutableSortedDictionary`2" /> class.
	/// NuGet package: System.Collections.Immutable (about immutable collections and how to install)</summary>
	// Token: 0x0200002D RID: 45
	public static class ImmutableSortedDictionary
	{
		/// <summary>Creates an empty immutable sorted dictionary.</summary>
		/// <typeparam name="TKey">The type of keys stored by the dictionary.</typeparam>
		/// <typeparam name="TValue">The type of values stored by the dictionary.</typeparam>
		/// <returns>An empty immutable sorted dictionary.</returns>
		// Token: 0x06000283 RID: 643 RVA: 0x00007656 File Offset: 0x00005856
		public static ImmutableSortedDictionary<TKey, TValue> Create<TKey, TValue>()
		{
			return ImmutableSortedDictionary<TKey, TValue>.Empty;
		}

		/// <summary>Creates an empty immutable sorted dictionary that uses the specified key comparer.</summary>
		/// <param name="keyComparer">The implementation to use to determine the equality of keys in the dictionary.</param>
		/// <typeparam name="TKey">The type of keys stored by the dictionary.</typeparam>
		/// <typeparam name="TValue">The type of values stored by the dictionary.</typeparam>
		/// <returns>An empty immutable sorted dictionary.</returns>
		// Token: 0x06000284 RID: 644 RVA: 0x0000765D File Offset: 0x0000585D
		public static ImmutableSortedDictionary<TKey, TValue> Create<TKey, TValue>(IComparer<TKey> keyComparer)
		{
			return ImmutableSortedDictionary<TKey, TValue>.Empty.WithComparers(keyComparer);
		}

		/// <summary>Creates an empty immutable sorted dictionary that uses the specified key and value comparers.</summary>
		/// <param name="keyComparer">The implementation to use to determine the equality of keys in the dictionary.</param>
		/// <param name="valueComparer">The implementation to use to determine the equality of values in the dictionary.</param>
		/// <typeparam name="TKey">The type of keys stored by the dictionary.</typeparam>
		/// <typeparam name="TValue">The type of values stored by the dictionary.</typeparam>
		/// <returns>An empty immutable sorted dictionary.</returns>
		// Token: 0x06000285 RID: 645 RVA: 0x0000766A File Offset: 0x0000586A
		public static ImmutableSortedDictionary<TKey, TValue> Create<TKey, TValue>(IComparer<TKey> keyComparer, IEqualityComparer<TValue> valueComparer)
		{
			return ImmutableSortedDictionary<TKey, TValue>.Empty.WithComparers(keyComparer, valueComparer);
		}

		/// <summary>Creates an immutable sorted dictionary that contains the specified items and uses the default comparer.</summary>
		/// <param name="items">The items to add to the sorted dictionary before it's immutable.</param>
		/// <typeparam name="TKey">The type of keys stored in the dictionary.</typeparam>
		/// <typeparam name="TValue">The type of values stored in the dictionary.</typeparam>
		/// <returns>An immutable sorted dictionary that contains the specified items.</returns>
		// Token: 0x06000286 RID: 646 RVA: 0x00007678 File Offset: 0x00005878
		public static ImmutableSortedDictionary<TKey, TValue> CreateRange<TKey, TValue>(IEnumerable<KeyValuePair<TKey, TValue>> items)
		{
			return ImmutableSortedDictionary<TKey, TValue>.Empty.AddRange(items);
		}

		/// <summary>Creates a new immutable sorted dictionary from the specified range of items with the specified key comparer.</summary>
		/// <param name="keyComparer">The comparer implementation to use to evaluate keys for equality and sorting.</param>
		/// <param name="items">The items to add to the sorted dictionary.</param>
		/// <typeparam name="TKey">The type of keys stored in the dictionary.</typeparam>
		/// <typeparam name="TValue">The type of values stored in the dictionary.</typeparam>
		/// <returns>The new immutable sorted dictionary that contains the specified items and uses the specified key comparer.</returns>
		// Token: 0x06000287 RID: 647 RVA: 0x00007685 File Offset: 0x00005885
		public static ImmutableSortedDictionary<TKey, TValue> CreateRange<TKey, TValue>(IComparer<TKey> keyComparer, IEnumerable<KeyValuePair<TKey, TValue>> items)
		{
			return ImmutableSortedDictionary<TKey, TValue>.Empty.WithComparers(keyComparer).AddRange(items);
		}

		/// <summary>Creates a new immutable sorted dictionary from the specified range of items with the specified key and value comparers.</summary>
		/// <param name="keyComparer">The comparer implementation to use to compare keys for equality and sorting.</param>
		/// <param name="valueComparer">The comparer implementation to use to compare values for equality and sorting.</param>
		/// <param name="items">The items to add to the sorted dictionary before it's immutable.</param>
		/// <typeparam name="TKey">The type of keys stored in the dictionary.</typeparam>
		/// <typeparam name="TValue">The type of values stored in the dictionary.</typeparam>
		/// <returns>An immutable sorted dictionary that contains the specified items and uses the specified comparers.</returns>
		// Token: 0x06000288 RID: 648 RVA: 0x00007698 File Offset: 0x00005898
		public static ImmutableSortedDictionary<TKey, TValue> CreateRange<TKey, TValue>(IComparer<TKey> keyComparer, IEqualityComparer<TValue> valueComparer, IEnumerable<KeyValuePair<TKey, TValue>> items)
		{
			return ImmutableSortedDictionary<TKey, TValue>.Empty.WithComparers(keyComparer, valueComparer).AddRange(items);
		}

		/// <summary>Creates a new immutable sorted dictionary builder.</summary>
		/// <typeparam name="TKey">The type of keys stored by the dictionary.</typeparam>
		/// <typeparam name="TValue">The type of values stored by the dictionary.</typeparam>
		/// <returns>The immutable collection builder.</returns>
		// Token: 0x06000289 RID: 649 RVA: 0x000076AC File Offset: 0x000058AC
		public static ImmutableSortedDictionary<TKey, TValue>.Builder CreateBuilder<TKey, TValue>()
		{
			return ImmutableSortedDictionary.Create<TKey, TValue>().ToBuilder();
		}

		/// <summary>Creates a new immutable sorted dictionary builder.</summary>
		/// <param name="keyComparer">The key comparer.</param>
		/// <typeparam name="TKey">The type of keys stored by the dictionary.</typeparam>
		/// <typeparam name="TValue">The type of values stored by the dictionary.</typeparam>
		/// <returns>The immutable collection builder.</returns>
		// Token: 0x0600028A RID: 650 RVA: 0x000076B8 File Offset: 0x000058B8
		public static ImmutableSortedDictionary<TKey, TValue>.Builder CreateBuilder<TKey, TValue>(IComparer<TKey> keyComparer)
		{
			return ImmutableSortedDictionary.Create<TKey, TValue>(keyComparer).ToBuilder();
		}

		/// <summary>Creates a new immutable sorted dictionary builder.</summary>
		/// <param name="keyComparer">The key comparer.</param>
		/// <param name="valueComparer">The value comparer.</param>
		/// <typeparam name="TKey">The type of keys stored by the dictionary.</typeparam>
		/// <typeparam name="TValue">The type of values stored by the dictionary.</typeparam>
		/// <returns>The immutable collection builder.</returns>
		// Token: 0x0600028B RID: 651 RVA: 0x000076C5 File Offset: 0x000058C5
		public static ImmutableSortedDictionary<TKey, TValue>.Builder CreateBuilder<TKey, TValue>(IComparer<TKey> keyComparer, IEqualityComparer<TValue> valueComparer)
		{
			return ImmutableSortedDictionary.Create<TKey, TValue>(keyComparer, valueComparer).ToBuilder();
		}

		/// <summary>Enumerates and transforms a sequence, and produces an immutable sorted dictionary of its contents by using the specified key and value comparers.</summary>
		/// <param name="source">The sequence to enumerate to generate the dictionary.</param>
		/// <param name="keySelector">The function that will produce the key for the dictionary from each sequence element.</param>
		/// <param name="elementSelector">The function that will produce the value for the dictionary from each sequence element.</param>
		/// <param name="keyComparer">The key comparer to use for the dictionary.</param>
		/// <param name="valueComparer">The value comparer to use for the dictionary.</param>
		/// <typeparam name="TSource">The type of the elements in the sequence.</typeparam>
		/// <typeparam name="TKey">The type of the keys in the resulting dictionary.</typeparam>
		/// <typeparam name="TValue">The type of the values in the resulting dictionary.</typeparam>
		/// <returns>An immutable sorted dictionary that contains the items in the specified sequence.</returns>
		// Token: 0x0600028C RID: 652 RVA: 0x000076D4 File Offset: 0x000058D4
		public static ImmutableSortedDictionary<TKey, TValue> ToImmutableSortedDictionary<TSource, TKey, TValue>(this IEnumerable<TSource> source, Func<TSource, TKey> keySelector, Func<TSource, TValue> elementSelector, IComparer<TKey> keyComparer, IEqualityComparer<TValue> valueComparer)
		{
			Requires.NotNull<IEnumerable<TSource>>(source, "source");
			Requires.NotNull<Func<TSource, TKey>>(keySelector, "keySelector");
			Requires.NotNull<Func<TSource, TValue>>(elementSelector, "elementSelector");
			return ImmutableSortedDictionary<TKey, TValue>.Empty.WithComparers(keyComparer, valueComparer).AddRange(from element in source
			select new KeyValuePair<TKey, TValue>(keySelector(element), elementSelector(element)));
		}

		/// <summary>Creates an immutable sorted dictionary from the current contents of the builder's dictionary.</summary>
		/// <param name="builder">The builder to create the immutable sorted dictionary from.</param>
		/// <typeparam name="TKey">The type of the keys in the dictionary.</typeparam>
		/// <typeparam name="TValue">The type of the values in the dictionary.</typeparam>
		/// <returns>An immutable sorted dictionary that contains the current contents in the builder's dictionary.</returns>
		// Token: 0x0600028D RID: 653 RVA: 0x00007744 File Offset: 0x00005944
		public static ImmutableSortedDictionary<TKey, TValue> ToImmutableSortedDictionary<TKey, TValue>(this ImmutableSortedDictionary<TKey, TValue>.Builder builder)
		{
			Requires.NotNull<ImmutableSortedDictionary<TKey, TValue>.Builder>(builder, "builder");
			return builder.ToImmutable();
		}

		/// <summary>Enumerates and transforms a sequence, and produces an immutable sorted dictionary of its contents by using the specified key comparer.</summary>
		/// <param name="source">The sequence to enumerate to generate the dictionary.</param>
		/// <param name="keySelector">The function that will produce the key for the dictionary from each sequence element.</param>
		/// <param name="elementSelector">The function that will produce the value for the dictionary from each sequence element.</param>
		/// <param name="keyComparer">The key comparer to use for the dictionary.</param>
		/// <typeparam name="TSource">The type of the elements in the sequence.</typeparam>
		/// <typeparam name="TKey">The type of the keys in the resulting dictionary.</typeparam>
		/// <typeparam name="TValue">The type of the values in the resulting dictionary.</typeparam>
		/// <returns>An immutable dictionary that contains the items in the specified sequence.</returns>
		// Token: 0x0600028E RID: 654 RVA: 0x00007757 File Offset: 0x00005957
		public static ImmutableSortedDictionary<TKey, TValue> ToImmutableSortedDictionary<TSource, TKey, TValue>(this IEnumerable<TSource> source, Func<TSource, TKey> keySelector, Func<TSource, TValue> elementSelector, IComparer<TKey> keyComparer)
		{
			return source.ToImmutableSortedDictionary(keySelector, elementSelector, keyComparer, null);
		}

		/// <summary>Enumerates and transforms a sequence, and produces an immutable sorted dictionary of its contents.</summary>
		/// <param name="source">The sequence to enumerate to generate the dictionary.</param>
		/// <param name="keySelector">The function that will produce the key for the dictionary from each sequence element.</param>
		/// <param name="elementSelector">The function that will produce the value for the dictionary from each sequence element.</param>
		/// <typeparam name="TSource">The type of the elements in the sequence.</typeparam>
		/// <typeparam name="TKey">The type of the keys in the resulting dictionary.</typeparam>
		/// <typeparam name="TValue">The type of the values in the resulting dictionary.</typeparam>
		/// <returns>An immutable sorted dictionary that contains the items in the specified sequence.</returns>
		// Token: 0x0600028F RID: 655 RVA: 0x00007763 File Offset: 0x00005963
		public static ImmutableSortedDictionary<TKey, TValue> ToImmutableSortedDictionary<TSource, TKey, TValue>(this IEnumerable<TSource> source, Func<TSource, TKey> keySelector, Func<TSource, TValue> elementSelector)
		{
			return source.ToImmutableSortedDictionary(keySelector, elementSelector, null, null);
		}

		/// <summary>Enumerates a sequence of key/value pairs and produces an immutable sorted dictionary of its contents by using the specified key and value comparers.</summary>
		/// <param name="source">The sequence of key/value pairs to enumerate.</param>
		/// <param name="keyComparer">The key comparer to use when building the immutable dictionary.</param>
		/// <param name="valueComparer">The value comparer to use for the immutable dictionary.</param>
		/// <typeparam name="TKey">The type of the keys in the dictionary.</typeparam>
		/// <typeparam name="TValue">The type of the values in the dictionary.</typeparam>
		/// <returns>An immutable sorted dictionary that contains the key/value pairs in the specified sequence.</returns>
		// Token: 0x06000290 RID: 656 RVA: 0x00007770 File Offset: 0x00005970
		public static ImmutableSortedDictionary<TKey, TValue> ToImmutableSortedDictionary<TKey, TValue>(this IEnumerable<KeyValuePair<TKey, TValue>> source, IComparer<TKey> keyComparer, IEqualityComparer<TValue> valueComparer)
		{
			Requires.NotNull<IEnumerable<KeyValuePair<TKey, TValue>>>(source, "source");
			ImmutableSortedDictionary<TKey, TValue> immutableSortedDictionary = source as ImmutableSortedDictionary<TKey, TValue>;
			if (immutableSortedDictionary != null)
			{
				return immutableSortedDictionary.WithComparers(keyComparer, valueComparer);
			}
			return ImmutableSortedDictionary<TKey, TValue>.Empty.WithComparers(keyComparer, valueComparer).AddRange(source);
		}

		/// <summary>Enumerates a sequence of key/value pairs and produces an immutable dictionary of its contents by using the specified key comparer.</summary>
		/// <param name="source">The sequence of key/value pairs to enumerate.</param>
		/// <param name="keyComparer">The key comparer to use when building the immutable dictionary.</param>
		/// <typeparam name="TKey">The type of the keys in the dictionary.</typeparam>
		/// <typeparam name="TValue">The type of the values in the dictionary.</typeparam>
		/// <returns>An immutable sorted dictionary that contains the key/value pairs in the specified sequence.</returns>
		// Token: 0x06000291 RID: 657 RVA: 0x000077AD File Offset: 0x000059AD
		public static ImmutableSortedDictionary<TKey, TValue> ToImmutableSortedDictionary<TKey, TValue>(this IEnumerable<KeyValuePair<TKey, TValue>> source, IComparer<TKey> keyComparer)
		{
			return source.ToImmutableSortedDictionary(keyComparer, null);
		}

		/// <summary>Enumerates a sequence of key/value pairs and produces an immutable sorted dictionary of its contents.</summary>
		/// <param name="source">The sequence of key/value pairs to enumerate.</param>
		/// <typeparam name="TKey">The type of the keys in the dictionary.</typeparam>
		/// <typeparam name="TValue">The type of the values in the dictionary.</typeparam>
		/// <returns>An immutable sorted dictionary that contains the key/value pairs in the specified sequence.</returns>
		// Token: 0x06000292 RID: 658 RVA: 0x000077B7 File Offset: 0x000059B7
		public static ImmutableSortedDictionary<TKey, TValue> ToImmutableSortedDictionary<TKey, TValue>(this IEnumerable<KeyValuePair<TKey, TValue>> source)
		{
			return source.ToImmutableSortedDictionary(null, null);
		}
	}
}
