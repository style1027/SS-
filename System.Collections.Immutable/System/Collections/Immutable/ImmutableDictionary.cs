using System;
using System.Collections.Generic;
using System.Linq;

namespace System.Collections.Immutable
{
	/// <summary>Provides a set of initialization methods for instances of the <see cref="T:System.Collections.Immutable.ImmutableDictionary`2" /> class.
	/// NuGet package: System.Collections.Immutable (about immutable collections and how to install)</summary>
	// Token: 0x02000020 RID: 32
	public static class ImmutableDictionary
	{
		/// <summary>Creates an empty immutable dictionary.</summary>
		/// <typeparam name="TKey">The type of keys stored by the dictionary.</typeparam>
		/// <typeparam name="TValue">The type of values stored by the dictionary.</typeparam>
		/// <returns>An empty immutable dictionary.</returns>
		// Token: 0x0600016C RID: 364 RVA: 0x00005344 File Offset: 0x00003544
		public static ImmutableDictionary<TKey, TValue> Create<TKey, TValue>()
		{
			return ImmutableDictionary<TKey, TValue>.Empty;
		}

		/// <summary>Creates an empty immutable dictionary that uses the specified key comparer.</summary>
		/// <param name="keyComparer">The implementation to use to determine the equality of keys in the dictionary.</param>
		/// <typeparam name="TKey">The type of keys stored by the dictionary.</typeparam>
		/// <typeparam name="TValue">The type of values stored by the dictionary.</typeparam>
		/// <returns>An empty immutable dictionary.</returns>
		// Token: 0x0600016D RID: 365 RVA: 0x0000534B File Offset: 0x0000354B
		public static ImmutableDictionary<TKey, TValue> Create<TKey, TValue>(IEqualityComparer<TKey> keyComparer)
		{
			return ImmutableDictionary<TKey, TValue>.Empty.WithComparers(keyComparer);
		}

		/// <summary>Creates an empty immutable dictionary that uses the specified key and value comparers.</summary>
		/// <param name="keyComparer">The implementation to use to determine the equality of keys in the dictionary.</param>
		/// <param name="valueComparer">The implementation to use to determine the equality of values in the dictionary.</param>
		/// <typeparam name="TKey">The type of keys stored by the dictionary.</typeparam>
		/// <typeparam name="TValue">The type of values stored by the dictionary.</typeparam>
		/// <returns>An empty immutable dictionary.</returns>
		// Token: 0x0600016E RID: 366 RVA: 0x00005358 File Offset: 0x00003558
		public static ImmutableDictionary<TKey, TValue> Create<TKey, TValue>(IEqualityComparer<TKey> keyComparer, IEqualityComparer<TValue> valueComparer)
		{
			return ImmutableDictionary<TKey, TValue>.Empty.WithComparers(keyComparer, valueComparer);
		}

		/// <summary>Creates a new immutable dictionary that contains the specified items.</summary>
		/// <param name="items">The items used to populate the dictionary before it's immutable.</param>
		/// <typeparam name="TKey">The type of keys in the dictionary.</typeparam>
		/// <typeparam name="TValue">The type of values in the dictionary.</typeparam>
		/// <returns>A new immutable dictionary that contains the specified items.</returns>
		// Token: 0x0600016F RID: 367 RVA: 0x00005366 File Offset: 0x00003566
		public static ImmutableDictionary<TKey, TValue> CreateRange<TKey, TValue>(IEnumerable<KeyValuePair<TKey, TValue>> items)
		{
			return ImmutableDictionary<TKey, TValue>.Empty.AddRange(items);
		}

		/// <summary>Creates a new immutable dictionary that contains the specified items and uses the specified key comparer.</summary>
		/// <param name="keyComparer">The comparer implementation to use to compare keys for equality.</param>
		/// <param name="items">The items to add to the dictionary before it's immutable.</param>
		/// <typeparam name="TKey">The type of keys in the dictionary.</typeparam>
		/// <typeparam name="TValue">The type of values in the dictionary.</typeparam>
		/// <returns>A new immutable dictionary that contains the specified items and uses the specified comparer.</returns>
		// Token: 0x06000170 RID: 368 RVA: 0x00005373 File Offset: 0x00003573
		public static ImmutableDictionary<TKey, TValue> CreateRange<TKey, TValue>(IEqualityComparer<TKey> keyComparer, IEnumerable<KeyValuePair<TKey, TValue>> items)
		{
			return ImmutableDictionary<TKey, TValue>.Empty.WithComparers(keyComparer).AddRange(items);
		}

		/// <summary>Creates a new immutable dictionary that contains the specified items and uses the specified key comparer.</summary>
		/// <param name="keyComparer">The comparer implementation to use to compare keys for equality.</param>
		/// <param name="valueComparer">The comparer implementation to use to compare values for equality.</param>
		/// <param name="items">The items to add to the dictionary before it's immutable.</param>
		/// <typeparam name="TKey">The type of keys in the dictionary.</typeparam>
		/// <typeparam name="TValue">The type of values in the dictionary.</typeparam>
		/// <returns>A new immutable dictionary that contains the specified items and uses the specified comparer.</returns>
		// Token: 0x06000171 RID: 369 RVA: 0x00005386 File Offset: 0x00003586
		public static ImmutableDictionary<TKey, TValue> CreateRange<TKey, TValue>(IEqualityComparer<TKey> keyComparer, IEqualityComparer<TValue> valueComparer, IEnumerable<KeyValuePair<TKey, TValue>> items)
		{
			return ImmutableDictionary<TKey, TValue>.Empty.WithComparers(keyComparer, valueComparer).AddRange(items);
		}

		/// <summary>Creates a new immutable dictionary builder.</summary>
		/// <typeparam name="TKey">The type of keys stored by the dictionary.</typeparam>
		/// <typeparam name="TValue">The type of values stored by the dictionary.</typeparam>
		/// <returns>The new builder.</returns>
		// Token: 0x06000172 RID: 370 RVA: 0x0000539A File Offset: 0x0000359A
		public static ImmutableDictionary<TKey, TValue>.Builder CreateBuilder<TKey, TValue>()
		{
			return ImmutableDictionary.Create<TKey, TValue>().ToBuilder();
		}

		/// <summary>Creates a new immutable dictionary builder.</summary>
		/// <param name="keyComparer">The key comparer.</param>
		/// <typeparam name="TKey">The type of keys stored by the dictionary.</typeparam>
		/// <typeparam name="TValue">The type of values stored by the dictionary.</typeparam>
		/// <returns>The new builder.</returns>
		// Token: 0x06000173 RID: 371 RVA: 0x000053A6 File Offset: 0x000035A6
		public static ImmutableDictionary<TKey, TValue>.Builder CreateBuilder<TKey, TValue>(IEqualityComparer<TKey> keyComparer)
		{
			return ImmutableDictionary.Create<TKey, TValue>(keyComparer).ToBuilder();
		}

		/// <summary>Creates a new immutable dictionary builder.</summary>
		/// <param name="keyComparer">The key comparer.</param>
		/// <param name="valueComparer">The value comparer.</param>
		/// <typeparam name="TKey">The type of keys stored by the dictionary.</typeparam>
		/// <typeparam name="TValue">The type of values stored by the dictionary.</typeparam>
		/// <returns>The new builder.</returns>
		// Token: 0x06000174 RID: 372 RVA: 0x000053B3 File Offset: 0x000035B3
		public static ImmutableDictionary<TKey, TValue>.Builder CreateBuilder<TKey, TValue>(IEqualityComparer<TKey> keyComparer, IEqualityComparer<TValue> valueComparer)
		{
			return ImmutableDictionary.Create<TKey, TValue>(keyComparer, valueComparer).ToBuilder();
		}

		/// <summary>Enumerates and transforms a sequence, and produces an immutable dictionary of its contents by using the specified key and value comparers.</summary>
		/// <param name="source">The sequence to enumerate to generate the dictionary.</param>
		/// <param name="keySelector">The function that will produce the key for the dictionary from each sequence element.</param>
		/// <param name="elementSelector">The function that will produce the value for the dictionary from each sequence element.</param>
		/// <param name="keyComparer">The key comparer to use for the dictionary.</param>
		/// <param name="valueComparer">The value comparer to use for the dictionary.</param>
		/// <typeparam name="TSource">The type of the elements in the sequence.</typeparam>
		/// <typeparam name="TKey">The type of the keys in the resulting dictionary.</typeparam>
		/// <typeparam name="TValue">The type of the values in the resulting dictionary.</typeparam>
		/// <returns>An immutable dictionary that contains the items in the specified sequence.</returns>
		// Token: 0x06000175 RID: 373 RVA: 0x000053C4 File Offset: 0x000035C4
		public static ImmutableDictionary<TKey, TValue> ToImmutableDictionary<TSource, TKey, TValue>(this IEnumerable<TSource> source, Func<TSource, TKey> keySelector, Func<TSource, TValue> elementSelector, IEqualityComparer<TKey> keyComparer, IEqualityComparer<TValue> valueComparer)
		{
			Requires.NotNull<IEnumerable<TSource>>(source, "source");
			Requires.NotNull<Func<TSource, TKey>>(keySelector, "keySelector");
			Requires.NotNull<Func<TSource, TValue>>(elementSelector, "elementSelector");
			return ImmutableDictionary<TKey, TValue>.Empty.WithComparers(keyComparer, valueComparer).AddRange(from element in source
			select new KeyValuePair<TKey, TValue>(keySelector(element), elementSelector(element)));
		}

		/// <summary>Creates an immutable dictionary from the current contents of the builder's dictionary.</summary>
		/// <param name="builder">The builder to create the immutable dictionary from.</param>
		/// <typeparam name="TKey">The type of the keys in the dictionary.</typeparam>
		/// <typeparam name="TValue">The type of the values in the dictionary.</typeparam>
		/// <returns>An immutable dictionary that contains the current contents in the builder's dictionary.</returns>
		// Token: 0x06000176 RID: 374 RVA: 0x00005434 File Offset: 0x00003634
		public static ImmutableDictionary<TKey, TValue> ToImmutableDictionary<TKey, TValue>(this ImmutableDictionary<TKey, TValue>.Builder builder)
		{
			Requires.NotNull<ImmutableDictionary<TKey, TValue>.Builder>(builder, "builder");
			return builder.ToImmutable();
		}

		/// <summary>Enumerates and transforms a sequence, and produces an immutable dictionary of its contents by using the specified key comparer.</summary>
		/// <param name="source">The sequence to enumerate to generate the dictionary.</param>
		/// <param name="keySelector">The function that will produce the key for the dictionary from each sequence element.</param>
		/// <param name="elementSelector">The function that will produce the value for the dictionary from each sequence element.</param>
		/// <param name="keyComparer">The key comparer to use for the dictionary.</param>
		/// <typeparam name="TSource">The type of the elements in the sequence.</typeparam>
		/// <typeparam name="TKey">The type of the keys in the resulting dictionary.</typeparam>
		/// <typeparam name="TValue">The type of the values in the resulting dictionary.</typeparam>
		/// <returns>An immutable dictionary that contains the items in the specified sequence.</returns>
		// Token: 0x06000177 RID: 375 RVA: 0x00005447 File Offset: 0x00003647
		public static ImmutableDictionary<TKey, TValue> ToImmutableDictionary<TSource, TKey, TValue>(this IEnumerable<TSource> source, Func<TSource, TKey> keySelector, Func<TSource, TValue> elementSelector, IEqualityComparer<TKey> keyComparer)
		{
			return source.ToImmutableDictionary(keySelector, elementSelector, keyComparer, null);
		}

		/// <summary>Constructs an immutable dictionary from an existing collection of elements, applying a transformation function to the source keys.</summary>
		/// <param name="source">The source collection used to generate the immutable dictionary.</param>
		/// <param name="keySelector">The function used to transform keys for the immutable dictionary.</param>
		/// <typeparam name="TSource">The type of element in the source collection.</typeparam>
		/// <typeparam name="TKey">The type of key in the resulting immutable dictionary.</typeparam>
		/// <returns>The immutable dictionary that contains elements from <paramref name="source" />, with keys transformed by applying <paramref name="keySelector" />.</returns>
		// Token: 0x06000178 RID: 376 RVA: 0x00005453 File Offset: 0x00003653
		public static ImmutableDictionary<TKey, TSource> ToImmutableDictionary<TSource, TKey>(this IEnumerable<TSource> source, Func<TSource, TKey> keySelector)
		{
			return source.ToImmutableDictionary(keySelector, (TSource v) => v, null, null);
		}

		/// <summary>Constructs an immutable dictionary based on some transformation of a sequence.</summary>
		/// <param name="source">The source collection used to generate the immutable dictionary.</param>
		/// <param name="keySelector">The function used to transform keys for the immutable dictionary.</param>
		/// <param name="keyComparer">The key comparer to use for the dictionary.</param>
		/// <typeparam name="TSource">The type of element in the source collection.</typeparam>
		/// <typeparam name="TKey">The type of key in the resulting immutable dictionary.</typeparam>
		/// <returns>The immutable dictionary that contains elements from <paramref name="source" />, with keys transformed by applying <paramref name="keySelector" />.</returns>
		// Token: 0x06000179 RID: 377 RVA: 0x0000547D File Offset: 0x0000367D
		public static ImmutableDictionary<TKey, TSource> ToImmutableDictionary<TSource, TKey>(this IEnumerable<TSource> source, Func<TSource, TKey> keySelector, IEqualityComparer<TKey> keyComparer)
		{
			return source.ToImmutableDictionary(keySelector, (TSource v) => v, keyComparer, null);
		}

		/// <summary>Enumerates and transforms a sequence, and produces an immutable dictionary of its contents.</summary>
		/// <param name="source">The sequence to enumerate to generate the dictionary.</param>
		/// <param name="keySelector">The function that will produce the key for the dictionary from each sequence element.</param>
		/// <param name="elementSelector">The function that will produce the value for the dictionary from each sequence element.</param>
		/// <typeparam name="TSource">The type of the elements in the sequence.</typeparam>
		/// <typeparam name="TKey">The type of the keys in the resulting dictionary.</typeparam>
		/// <typeparam name="TValue">The type of the values in the resulting dictionary.</typeparam>
		/// <returns>An immutable dictionary that contains the items in the specified sequence.</returns>
		// Token: 0x0600017A RID: 378 RVA: 0x000054A7 File Offset: 0x000036A7
		public static ImmutableDictionary<TKey, TValue> ToImmutableDictionary<TSource, TKey, TValue>(this IEnumerable<TSource> source, Func<TSource, TKey> keySelector, Func<TSource, TValue> elementSelector)
		{
			return source.ToImmutableDictionary(keySelector, elementSelector, null, null);
		}

		/// <summary>Enumerates a sequence of key/value pairs and produces an immutable dictionary of its contents by using the specified key and value comparers.</summary>
		/// <param name="source">The sequence of key/value pairs to enumerate.</param>
		/// <param name="keyComparer">The key comparer to use when building the immutable dictionary.</param>
		/// <param name="valueComparer">The value comparer to use for the immutable dictionary.</param>
		/// <typeparam name="TKey">The type of the keys in the dictionary.</typeparam>
		/// <typeparam name="TValue">The type of the values in the dictionary.</typeparam>
		/// <returns>An immutable dictionary that contains the key/value pairs in the specified sequence.</returns>
		// Token: 0x0600017B RID: 379 RVA: 0x000054B4 File Offset: 0x000036B4
		public static ImmutableDictionary<TKey, TValue> ToImmutableDictionary<TKey, TValue>(this IEnumerable<KeyValuePair<TKey, TValue>> source, IEqualityComparer<TKey> keyComparer, IEqualityComparer<TValue> valueComparer)
		{
			Requires.NotNull<IEnumerable<KeyValuePair<TKey, TValue>>>(source, "source");
			ImmutableDictionary<TKey, TValue> immutableDictionary = source as ImmutableDictionary<TKey, TValue>;
			if (immutableDictionary != null)
			{
				return immutableDictionary.WithComparers(keyComparer, valueComparer);
			}
			return ImmutableDictionary<TKey, TValue>.Empty.WithComparers(keyComparer, valueComparer).AddRange(source);
		}

		/// <summary>Enumerates a sequence of key/value pairs and produces an immutable dictionary of its contents by using the specified key comparer.</summary>
		/// <param name="source">The sequence of key/value pairs to enumerate.</param>
		/// <param name="keyComparer">The key comparer to use when building the immutable dictionary.</param>
		/// <typeparam name="TKey">The type of the keys in the dictionary.</typeparam>
		/// <typeparam name="TValue">The type of the values in the dictionary.</typeparam>
		/// <returns>An immutable dictionary that contains the key/value pairs in the specified sequence.</returns>
		// Token: 0x0600017C RID: 380 RVA: 0x000054F1 File Offset: 0x000036F1
		public static ImmutableDictionary<TKey, TValue> ToImmutableDictionary<TKey, TValue>(this IEnumerable<KeyValuePair<TKey, TValue>> source, IEqualityComparer<TKey> keyComparer)
		{
			return source.ToImmutableDictionary(keyComparer, null);
		}

		/// <summary>Enumerates a sequence of key/value pairs and produces an immutable dictionary of its contents.</summary>
		/// <param name="source">The sequence of key/value pairs to enumerate.</param>
		/// <typeparam name="TKey">The type of the keys in the dictionary.</typeparam>
		/// <typeparam name="TValue">The type of the values in the dictionary.</typeparam>
		/// <returns>An immutable dictionary that contains the key/value pairs in the specified sequence.</returns>
		// Token: 0x0600017D RID: 381 RVA: 0x000054FB File Offset: 0x000036FB
		public static ImmutableDictionary<TKey, TValue> ToImmutableDictionary<TKey, TValue>(this IEnumerable<KeyValuePair<TKey, TValue>> source)
		{
			return source.ToImmutableDictionary(null, null);
		}

		/// <summary>Determines whether the specified immutable dictionary contains the specified key/value pair.</summary>
		/// <param name="map">The immutable dictionary to search.</param>
		/// <param name="key">The key to locate in the immutable dictionary.</param>
		/// <param name="value">The value to locate on the specified key, if the key is found.</param>
		/// <typeparam name="TKey">The type of the keys in the immutable dictionary.</typeparam>
		/// <typeparam name="TValue">The type of the values in the immutable dictionary.</typeparam>
		/// <returns>
		///   <see langword="true" /> if this map contains the specified key/value pair; otherwise, <see langword="false" />.</returns>
		// Token: 0x0600017E RID: 382 RVA: 0x00005505 File Offset: 0x00003705
		public static bool Contains<TKey, TValue>(this IImmutableDictionary<TKey, TValue> map, TKey key, TValue value)
		{
			Requires.NotNull<IImmutableDictionary<TKey, TValue>>(map, "map");
			Requires.NotNullAllowStructs<TKey>(key, "key");
			return map.Contains(new KeyValuePair<TKey, TValue>(key, value));
		}

		/// <summary>Gets the value for a given key if a matching key exists in the dictionary.</summary>
		/// <param name="dictionary">The dictionary to retrieve the value from.</param>
		/// <param name="key">The key to search for.</param>
		/// <typeparam name="TKey">The type of the key.</typeparam>
		/// <typeparam name="TValue">The type of the value.</typeparam>
		/// <returns>The value for the key, or <c>default(TValue)</c> if no matching key was found.</returns>
		// Token: 0x0600017F RID: 383 RVA: 0x0000552C File Offset: 0x0000372C
		public static TValue GetValueOrDefault<TKey, TValue>(this IImmutableDictionary<TKey, TValue> dictionary, TKey key)
		{
			return dictionary.GetValueOrDefault(key, default(TValue));
		}

		/// <summary>Gets the value for a given key if a matching key exists in the dictionary.</summary>
		/// <param name="dictionary">The dictionary to retrieve the value from.</param>
		/// <param name="key">The key to search for.</param>
		/// <param name="defaultValue">The default value to return if no matching key is found in the dictionary.</param>
		/// <typeparam name="TKey">The type of the key.</typeparam>
		/// <typeparam name="TValue">The type of the value.</typeparam>
		/// <returns>The value for the key, or <paramref name="defaultValue" /> if no matching key was found.</returns>
		// Token: 0x06000180 RID: 384 RVA: 0x0000554C File Offset: 0x0000374C
		public static TValue GetValueOrDefault<TKey, TValue>(this IImmutableDictionary<TKey, TValue> dictionary, TKey key, TValue defaultValue)
		{
			Requires.NotNull<IImmutableDictionary<TKey, TValue>>(dictionary, "dictionary");
			Requires.NotNullAllowStructs<TKey>(key, "key");
			TValue result;
			if (dictionary.TryGetValue(key, out result))
			{
				return result;
			}
			return defaultValue;
		}
	}
}
