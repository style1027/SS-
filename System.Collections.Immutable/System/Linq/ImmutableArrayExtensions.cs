using System;
using System.Collections.Generic;
using System.Collections.Immutable;

namespace System.Linq
{
	/// <summary>LINQ extension method overrides that offer greater efficiency for <see cref="T:System.Collections.Immutable.ImmutableArray`1" /> than the standard LINQ methods
	/// NuGet package: System.Collections.Immutable (about immutable collections and how to install)</summary>
	// Token: 0x0200000A RID: 10
	public static class ImmutableArrayExtensions
	{
		/// <summary>Projects each element of a sequence into a new form.</summary>
		/// <param name="immutableArray">The immutable array to select items from.</param>
		/// <param name="selector">A transform function to apply to each element.</param>
		/// <typeparam name="T">The type of element contained by the collection.</typeparam>
		/// <typeparam name="TResult">The type of the result element.</typeparam>
		/// <returns>An <see cref="T:System.Collections.Generic.IEnumerable`1" /> whose elements are the result of invoking the transform function on each element of source.</returns>
		// Token: 0x0600001D RID: 29 RVA: 0x00002314 File Offset: 0x00000514
		public static IEnumerable<TResult> Select<T, TResult>(this ImmutableArray<T> immutableArray, Func<T, TResult> selector)
		{
			immutableArray.ThrowNullRefIfNotInitialized();
			return immutableArray.array.Select(selector);
		}

		/// <summary>Projects each element of a sequence to an <see cref="T:System.Collections.Generic.IEnumerable`1" />,             flattens the resulting sequences into one sequence, and invokes a result             selector function on each element therein.</summary>
		/// <param name="immutableArray">The immutable array.</param>
		/// <param name="collectionSelector">A transform function to apply to each element of the input sequence.</param>
		/// <param name="resultSelector">A transform function to apply to each element of the intermediate sequence.</param>
		/// <typeparam name="TSource">The type of the elements of <paramref name="immutableArray" />.</typeparam>
		/// <typeparam name="TCollection">The type of the intermediate elements collected by <paramref name="collectionSelector" />.</typeparam>
		/// <typeparam name="TResult">The type of the elements of the resulting sequence.</typeparam>
		/// <returns>An <see cref="T:System.Collections.Generic.IEnumerable`1" /> whose elements are the result             of invoking the one-to-many transform function <paramref name="collectionSelector" /> on each             element of <paramref name="immutableArray" /> and then mapping each of those sequence elements and their             corresponding source element to a result element.</returns>
		// Token: 0x0600001E RID: 30 RVA: 0x00002329 File Offset: 0x00000529
		public static IEnumerable<TResult> SelectMany<TSource, TCollection, TResult>(this ImmutableArray<TSource> immutableArray, Func<TSource, IEnumerable<TCollection>> collectionSelector, Func<TSource, TCollection, TResult> resultSelector)
		{
			immutableArray.ThrowNullRefIfNotInitialized();
			if (collectionSelector == null || resultSelector == null)
			{
				return immutableArray.SelectMany(collectionSelector, resultSelector);
			}
			if (immutableArray.Length != 0)
			{
				return immutableArray.SelectManyIterator(collectionSelector, resultSelector);
			}
			return Enumerable.Empty<TResult>();
		}

		/// <summary>Filters a sequence of values based on a predicate.</summary>
		/// <param name="immutableArray">The array to filter.</param>
		/// <param name="predicate">The condition to use for filtering the array content.</param>
		/// <typeparam name="T">The type of element contained by the collection.</typeparam>
		/// <returns>Returns <see cref="T:System.Collections.Generic.IEnumerable`1" /> that contains elements that meet the condition.</returns>
		// Token: 0x0600001F RID: 31 RVA: 0x0000235D File Offset: 0x0000055D
		public static IEnumerable<T> Where<T>(this ImmutableArray<T> immutableArray, Func<T, bool> predicate)
		{
			immutableArray.ThrowNullRefIfNotInitialized();
			return immutableArray.array.Where(predicate);
		}

		/// <summary>Gets a value indicating whether the array contains any elements.</summary>
		/// <param name="immutableArray">The array to check for elements.</param>
		/// <typeparam name="T">The type of element contained by the collection.</typeparam>
		/// <returns>
		///   <see langword="true" /> if the array contains an elements; otherwise, <see langword="false" />.</returns>
		// Token: 0x06000020 RID: 32 RVA: 0x00002372 File Offset: 0x00000572
		public static bool Any<T>(this ImmutableArray<T> immutableArray)
		{
			return immutableArray.Length > 0;
		}

		/// <summary>Gets a value indicating whether the array contains any elements that match a specified condition.</summary>
		/// <param name="immutableArray">The array to check for elements.</param>
		/// <param name="predicate">The delegate that defines the condition to match to an element.</param>
		/// <typeparam name="T">The type of element contained by the collection.</typeparam>
		/// <returns>
		///   <see langword="true" /> if an element matches the specified condition; otherwise, <see langword="false" />.</returns>
		// Token: 0x06000021 RID: 33 RVA: 0x00002380 File Offset: 0x00000580
		public static bool Any<T>(this ImmutableArray<T> immutableArray, Func<T, bool> predicate)
		{
			immutableArray.ThrowNullRefIfNotInitialized();
			Requires.NotNull<Func<T, bool>>(predicate, "predicate");
			foreach (T arg in immutableArray.array)
			{
				if (predicate(arg))
				{
					return true;
				}
			}
			return false;
		}

		/// <summary>Gets a value indicating whether all elements in this array match a given condition.</summary>
		/// <param name="immutableArray">The array to check for matches.</param>
		/// <param name="predicate">The predicate.</param>
		/// <typeparam name="T">The type of element contained by the collection.</typeparam>
		/// <returns>
		///   <see langword="true" /> if every element of the source sequence passes the test in the specified predicate; otherwise, <see langword="false" />.</returns>
		// Token: 0x06000022 RID: 34 RVA: 0x000023C8 File Offset: 0x000005C8
		public static bool All<T>(this ImmutableArray<T> immutableArray, Func<T, bool> predicate)
		{
			immutableArray.ThrowNullRefIfNotInitialized();
			Requires.NotNull<Func<T, bool>>(predicate, "predicate");
			foreach (T arg in immutableArray.array)
			{
				if (!predicate(arg))
				{
					return false;
				}
			}
			return true;
		}

		/// <summary>Determines whether two sequences are equal according to an equality comparer.</summary>
		/// <param name="immutableArray">The array to use for comparison.</param>
		/// <param name="items">The items to use for comparison.</param>
		/// <param name="comparer">The comparer to use to check for equality.</param>
		/// <typeparam name="TDerived">The type of element in the compared array.</typeparam>
		/// <typeparam name="TBase">The type of element contained by the collection.</typeparam>
		/// <returns>
		///   <see langword="true" /> to indicate the sequences are equal; otherwise, <see langword="false" />.</returns>
		// Token: 0x06000023 RID: 35 RVA: 0x00002410 File Offset: 0x00000610
		public static bool SequenceEqual<TDerived, TBase>(this ImmutableArray<TBase> immutableArray, ImmutableArray<TDerived> items, IEqualityComparer<TBase> comparer = null) where TDerived : TBase
		{
			immutableArray.ThrowNullRefIfNotInitialized();
			items.ThrowNullRefIfNotInitialized();
			if (immutableArray.array == items.array)
			{
				return true;
			}
			if (immutableArray.Length != items.Length)
			{
				return false;
			}
			if (comparer == null)
			{
				comparer = EqualityComparer<TBase>.Default;
			}
			for (int i = 0; i < immutableArray.Length; i++)
			{
				if (!comparer.Equals(immutableArray.array[i], (TBase)((object)items.array[i])))
				{
					return false;
				}
			}
			return true;
		}

		/// <summary>Determines whether two sequences are equal according to an equality comparer.</summary>
		/// <param name="immutableArray">The array to use for comparison.</param>
		/// <param name="items">The items to use for comparison.</param>
		/// <param name="comparer">The comparer to use to check for equality.</param>
		/// <typeparam name="TDerived">The type of element in the compared array.</typeparam>
		/// <typeparam name="TBase">The type of element contained by the collection.</typeparam>
		/// <returns>
		///   <see langword="true" /> to indicate the sequences are equal; otherwise, <see langword="false" />.</returns>
		// Token: 0x06000024 RID: 36 RVA: 0x00002498 File Offset: 0x00000698
		public static bool SequenceEqual<TDerived, TBase>(this ImmutableArray<TBase> immutableArray, IEnumerable<TDerived> items, IEqualityComparer<TBase> comparer = null) where TDerived : TBase
		{
			Requires.NotNull<IEnumerable<TDerived>>(items, "items");
			if (comparer == null)
			{
				comparer = EqualityComparer<TBase>.Default;
			}
			int num = 0;
			int length = immutableArray.Length;
			foreach (TDerived tderived in items)
			{
				if (num == length)
				{
					return false;
				}
				if (!comparer.Equals(immutableArray[num], (TBase)((object)tderived)))
				{
					return false;
				}
				num++;
			}
			return num == length;
		}

		/// <summary>Determines whether two sequences are equal according to an equality comparer.</summary>
		/// <param name="immutableArray">The array to use for comparison.</param>
		/// <param name="items">The items to use for comparison.</param>
		/// <param name="predicate">The comparer to use to check for equality.</param>
		/// <typeparam name="TDerived">The type of element in the compared array.</typeparam>
		/// <typeparam name="TBase">The type of element contained by the collection.</typeparam>
		/// <returns>
		///   <see langword="true" /> to indicate the sequences are equal; otherwise, <see langword="false" />.</returns>
		// Token: 0x06000025 RID: 37 RVA: 0x0000252C File Offset: 0x0000072C
		public static bool SequenceEqual<TDerived, TBase>(this ImmutableArray<TBase> immutableArray, ImmutableArray<TDerived> items, Func<TBase, TBase, bool> predicate) where TDerived : TBase
		{
			Requires.NotNull<Func<TBase, TBase, bool>>(predicate, "predicate");
			immutableArray.ThrowNullRefIfNotInitialized();
			items.ThrowNullRefIfNotInitialized();
			if (immutableArray.array == items.array)
			{
				return true;
			}
			if (immutableArray.Length != items.Length)
			{
				return false;
			}
			int i = 0;
			int length = immutableArray.Length;
			while (i < length)
			{
				if (!predicate(immutableArray[i], (TBase)((object)items[i])))
				{
					return false;
				}
				i++;
			}
			return true;
		}

		/// <summary>Applies a function to a sequence of elements in a cumulative way.</summary>
		/// <param name="immutableArray">The collection to apply the function to.</param>
		/// <param name="func">A function to be invoked on each element, in a cumulative way.</param>
		/// <typeparam name="T">The type of element contained by the collection.</typeparam>
		/// <returns>The final value after the cumulative function has been applied to all elements.</returns>
		// Token: 0x06000026 RID: 38 RVA: 0x000025B0 File Offset: 0x000007B0
		public static T Aggregate<T>(this ImmutableArray<T> immutableArray, Func<T, T, T> func)
		{
			Requires.NotNull<Func<T, T, T>>(func, "func");
			if (immutableArray.Length == 0)
			{
				return default(T);
			}
			T t = immutableArray[0];
			int i = 1;
			int length = immutableArray.Length;
			while (i < length)
			{
				t = func(t, immutableArray[i]);
				i++;
			}
			return t;
		}

		/// <summary>Applies a function to a sequence of elements in a cumulative way.</summary>
		/// <param name="immutableArray">The collection to apply the function to.</param>
		/// <param name="seed">The initial accumulator value.</param>
		/// <param name="func">A function to be invoked on each element, in a cumulative way.</param>
		/// <typeparam name="TAccumulate">The type of the accumulated value.</typeparam>
		/// <typeparam name="T">The type of element contained by the collection.</typeparam>
		/// <returns>The final accumulator value.</returns>
		// Token: 0x06000027 RID: 39 RVA: 0x0000260C File Offset: 0x0000080C
		public static TAccumulate Aggregate<TAccumulate, T>(this ImmutableArray<T> immutableArray, TAccumulate seed, Func<TAccumulate, T, TAccumulate> func)
		{
			Requires.NotNull<Func<TAccumulate, T, TAccumulate>>(func, "func");
			TAccumulate taccumulate = seed;
			foreach (T arg in immutableArray.array)
			{
				taccumulate = func(taccumulate, arg);
			}
			return taccumulate;
		}

		/// <summary>Applies a function to a sequence of elements in a cumulative way.</summary>
		/// <param name="immutableArray">The collection to apply the function to.</param>
		/// <param name="seed">The initial accumulator value.</param>
		/// <param name="func">A function to be invoked on each element, in a cumulative way.</param>
		/// <param name="resultSelector" />
		/// <typeparam name="TAccumulate">The type of the accumulated value.</typeparam>
		/// <typeparam name="TResult">The type of result returned by the result selector.</typeparam>
		/// <typeparam name="T">The type of element contained by the collection.</typeparam>
		/// <returns>The final accumulator value.</returns>
		// Token: 0x06000028 RID: 40 RVA: 0x0000264D File Offset: 0x0000084D
		public static TResult Aggregate<TAccumulate, TResult, T>(this ImmutableArray<T> immutableArray, TAccumulate seed, Func<TAccumulate, T, TAccumulate> func, Func<TAccumulate, TResult> resultSelector)
		{
			Requires.NotNull<Func<TAccumulate, TResult>>(resultSelector, "resultSelector");
			return resultSelector(immutableArray.Aggregate(seed, func));
		}

		/// <summary>Returns the element at a specified index in the array.</summary>
		/// <param name="immutableArray">The array to find an element in.</param>
		/// <param name="index">The index for the element to retrieve.</param>
		/// <typeparam name="T">The type of element contained by the collection.</typeparam>
		/// <returns>The item at the specified index.</returns>
		// Token: 0x06000029 RID: 41 RVA: 0x00002668 File Offset: 0x00000868
		public static T ElementAt<T>(this ImmutableArray<T> immutableArray, int index)
		{
			return immutableArray[index];
		}

		/// <summary>Returns the element at a specified index in a sequence or a default value if the index is out of range.</summary>
		/// <param name="immutableArray">The array to find an element in.</param>
		/// <param name="index">The index for the element to retrieve.</param>
		/// <typeparam name="T">The type of element contained by the collection.</typeparam>
		/// <returns>The item at the specified index, or the default value if the index is not found.</returns>
		// Token: 0x0600002A RID: 42 RVA: 0x00002674 File Offset: 0x00000874
		public static T ElementAtOrDefault<T>(this ImmutableArray<T> immutableArray, int index)
		{
			if (index < 0 || index >= immutableArray.Length)
			{
				return default(T);
			}
			return immutableArray[index];
		}

		/// <summary>Returns the first element in a sequence that satisfies a specified condition.</summary>
		/// <param name="immutableArray">The array to get an item from.</param>
		/// <param name="predicate">The delegate that defines the conditions of the element to search for.</param>
		/// <typeparam name="T">The type of element contained by the collection.</typeparam>
		/// <returns>The first item in the list if it meets the condition specified by <paramref name="predicate" />.</returns>
		/// <exception cref="T:System.InvalidOperationException">If the array is empty.</exception>
		// Token: 0x0600002B RID: 43 RVA: 0x000026A4 File Offset: 0x000008A4
		public static T First<T>(this ImmutableArray<T> immutableArray, Func<T, bool> predicate)
		{
			Requires.NotNull<Func<T, bool>>(predicate, "predicate");
			foreach (T t in immutableArray.array)
			{
				if (predicate(t))
				{
					return t;
				}
			}
			return Enumerable.Empty<T>().First<T>();
		}

		/// <summary>Returns the first element in an array.</summary>
		/// <param name="immutableArray">The array to get an item from.</param>
		/// <typeparam name="T">The type of element contained by the collection.</typeparam>
		/// <returns>The first item in the array.</returns>
		/// <exception cref="T:System.InvalidOperationException">If the array is empty.</exception>
		// Token: 0x0600002C RID: 44 RVA: 0x000026EE File Offset: 0x000008EE
		public static T First<T>(this ImmutableArray<T> immutableArray)
		{
			if (immutableArray.Length <= 0)
			{
				return immutableArray.array.First<T>();
			}
			return immutableArray[0];
		}

		/// <summary>Returns the first element of a sequence, or a default value if the sequence contains no elements.</summary>
		/// <param name="immutableArray">The array to retrieve items from.</param>
		/// <typeparam name="T">The type of element contained by the collection.</typeparam>
		/// <returns>The first item in the list, if found; otherwise the default value for the item type.</returns>
		// Token: 0x0600002D RID: 45 RVA: 0x00002710 File Offset: 0x00000910
		public static T FirstOrDefault<T>(this ImmutableArray<T> immutableArray)
		{
			if (immutableArray.array.Length == 0)
			{
				return default(T);
			}
			return immutableArray.array[0];
		}

		/// <summary>Returns the first element of the sequence that satisfies a condition or a default value if no such element is found.</summary>
		/// <param name="immutableArray">The array to retrieve elements from.</param>
		/// <param name="predicate">The delegate that defines the conditions of the element to search for.</param>
		/// <typeparam name="T">The type of element contained by the collection.</typeparam>
		/// <returns>The first item in the list, if found; otherwise the default value for the item type.</returns>
		// Token: 0x0600002E RID: 46 RVA: 0x0000273C File Offset: 0x0000093C
		public static T FirstOrDefault<T>(this ImmutableArray<T> immutableArray, Func<T, bool> predicate)
		{
			Requires.NotNull<Func<T, bool>>(predicate, "predicate");
			foreach (T t in immutableArray.array)
			{
				if (predicate(t))
				{
					return t;
				}
			}
			return default(T);
		}

		/// <summary>Returns the last element of the array.</summary>
		/// <param name="immutableArray">The array to retrieve items from.</param>
		/// <typeparam name="T">The type of element contained by the array.</typeparam>
		/// <returns>The last element in the array.</returns>
		/// <exception cref="T:System.InvalidOperationException">Thrown if the collection is empty.</exception>
		// Token: 0x0600002F RID: 47 RVA: 0x00002785 File Offset: 0x00000985
		public static T Last<T>(this ImmutableArray<T> immutableArray)
		{
			if (immutableArray.Length <= 0)
			{
				return immutableArray.array.Last<T>();
			}
			return immutableArray[immutableArray.Length - 1];
		}

		/// <summary>Returns the last element of a sequence that satisfies a specified condition.</summary>
		/// <param name="immutableArray">The array to retrieve elements from.</param>
		/// <param name="predicate">The delegate that defines the conditions of the element to retrieve.</param>
		/// <typeparam name="T">The type of element contained by the collection.</typeparam>
		/// <returns>The last element of the array that satisfies the <paramref name="predicate" /> condition.</returns>
		/// <exception cref="T:System.InvalidOperationException">Thrown if the collection is empty.</exception>
		// Token: 0x06000030 RID: 48 RVA: 0x000027B0 File Offset: 0x000009B0
		public static T Last<T>(this ImmutableArray<T> immutableArray, Func<T, bool> predicate)
		{
			Requires.NotNull<Func<T, bool>>(predicate, "predicate");
			for (int i = immutableArray.Length - 1; i >= 0; i--)
			{
				if (predicate(immutableArray[i]))
				{
					return immutableArray[i];
				}
			}
			return Enumerable.Empty<T>().Last<T>();
		}

		/// <summary>Returns the last element of a sequence, or a default value if the sequence contains no elements.</summary>
		/// <param name="immutableArray">The array to retrieve items from.</param>
		/// <typeparam name="T">The type of element contained by the collection.</typeparam>
		/// <returns>The last element of a sequence, or a default value if the sequence contains no elements.</returns>
		// Token: 0x06000031 RID: 49 RVA: 0x000027FF File Offset: 0x000009FF
		public static T LastOrDefault<T>(this ImmutableArray<T> immutableArray)
		{
			immutableArray.ThrowNullRefIfNotInitialized();
			return immutableArray.array.LastOrDefault<T>();
		}

		/// <summary>Returns the last element of a sequence that satisfies a condition or a default value if no such element is found.</summary>
		/// <param name="immutableArray">The array to retrieve an element from.</param>
		/// <param name="predicate">The delegate that defines the conditions of the element to search for.</param>
		/// <typeparam name="T">The type of element contained by the collection.</typeparam>
		/// <returns>The last element of a sequence, or a default value if the sequence contains no elements.</returns>
		// Token: 0x06000032 RID: 50 RVA: 0x00002814 File Offset: 0x00000A14
		public static T LastOrDefault<T>(this ImmutableArray<T> immutableArray, Func<T, bool> predicate)
		{
			Requires.NotNull<Func<T, bool>>(predicate, "predicate");
			for (int i = immutableArray.Length - 1; i >= 0; i--)
			{
				if (predicate(immutableArray[i]))
				{
					return immutableArray[i];
				}
			}
			return default(T);
		}

		/// <summary>Returns the only element of a sequence, and throws an exception if there is not exactly one element in the sequence.</summary>
		/// <param name="immutableArray">The array to retrieve the element from.</param>
		/// <typeparam name="T">The type of element contained by the collection.</typeparam>
		/// <returns>The element in the sequence.</returns>
		// Token: 0x06000033 RID: 51 RVA: 0x00002862 File Offset: 0x00000A62
		public static T Single<T>(this ImmutableArray<T> immutableArray)
		{
			immutableArray.ThrowNullRefIfNotInitialized();
			return immutableArray.array.Single<T>();
		}

		/// <summary>Returns the only element of a sequence that satisfies a specified condition, and throws an exception if more than one such element exists.</summary>
		/// <param name="immutableArray" />
		/// <param name="predicate" />
		/// <typeparam name="T">The type of element contained by the collection.</typeparam>
		/// <returns>Returns <see cref="T:System.Boolean" />.</returns>
		// Token: 0x06000034 RID: 52 RVA: 0x00002878 File Offset: 0x00000A78
		public static T Single<T>(this ImmutableArray<T> immutableArray, Func<T, bool> predicate)
		{
			Requires.NotNull<Func<T, bool>>(predicate, "predicate");
			bool flag = true;
			T result = default(T);
			foreach (T t in immutableArray.array)
			{
				if (predicate(t))
				{
					if (!flag)
					{
						ImmutableArray.TwoElementArray.Single<byte>();
					}
					flag = false;
					result = t;
				}
			}
			if (flag)
			{
				Enumerable.Empty<T>().Single<T>();
			}
			return result;
		}

		/// <summary>Returns the only element of the array, or a default value if the sequence is empty; this method throws an exception if there is more than one element in the sequence.</summary>
		/// <param name="immutableArray">The array.</param>
		/// <typeparam name="T">The type of element contained by the collection.</typeparam>
		/// <returns>The element in the array, or the default value if the array is empty.</returns>
		/// <exception cref="T:System.InvalidOperationException">
		///   <paramref name="source" /> contains more than one element.</exception>
		// Token: 0x06000035 RID: 53 RVA: 0x000028E4 File Offset: 0x00000AE4
		public static T SingleOrDefault<T>(this ImmutableArray<T> immutableArray)
		{
			immutableArray.ThrowNullRefIfNotInitialized();
			return immutableArray.array.SingleOrDefault<T>();
		}

		/// <summary>Returns the only element of a sequence that satisfies a specified condition or a default value if no such element exists; this method throws an exception if more than one element satisfies the condition.</summary>
		/// <param name="immutableArray">The array to get the element from.</param>
		/// <param name="predicate">The condition the element must satisfy.</param>
		/// <typeparam name="T">The type of element contained by the collection.</typeparam>
		/// <returns>The element if it satisfies the specified condition; otherwise the default element.</returns>
		/// <exception cref="T:System.InvalidOperationException">More than one element satisfies the condition in <paramref name="predicate" />.</exception>
		// Token: 0x06000036 RID: 54 RVA: 0x000028F8 File Offset: 0x00000AF8
		public static T SingleOrDefault<T>(this ImmutableArray<T> immutableArray, Func<T, bool> predicate)
		{
			Requires.NotNull<Func<T, bool>>(predicate, "predicate");
			bool flag = true;
			T result = default(T);
			foreach (T t in immutableArray.array)
			{
				if (predicate(t))
				{
					if (!flag)
					{
						ImmutableArray.TwoElementArray.Single<byte>();
					}
					flag = false;
					result = t;
				}
			}
			return result;
		}

		/// <summary>Creates a dictionary based on the contents of this array.</summary>
		/// <param name="immutableArray">The array to create a dictionary from.</param>
		/// <param name="keySelector">The key selector.</param>
		/// <typeparam name="TKey">The type of the key.</typeparam>
		/// <typeparam name="T">The type of element contained by the collection.</typeparam>
		/// <returns>The newly initialized dictionary.</returns>
		// Token: 0x06000037 RID: 55 RVA: 0x00002956 File Offset: 0x00000B56
		public static Dictionary<TKey, T> ToDictionary<TKey, T>(this ImmutableArray<T> immutableArray, Func<T, TKey> keySelector)
		{
			return immutableArray.ToDictionary(keySelector, EqualityComparer<TKey>.Default);
		}

		/// <summary>Creates a dictionary based on the contents of this array.</summary>
		/// <param name="immutableArray">The array to create a dictionary from.</param>
		/// <param name="keySelector">The key selector.</param>
		/// <param name="elementSelector">The element selector.</param>
		/// <typeparam name="TKey">The type of the key.</typeparam>
		/// <typeparam name="TElement">The type of the element.</typeparam>
		/// <typeparam name="T">The type of element contained by the collection.</typeparam>
		/// <returns>The newly initialized dictionary.</returns>
		// Token: 0x06000038 RID: 56 RVA: 0x00002964 File Offset: 0x00000B64
		public static Dictionary<TKey, TElement> ToDictionary<TKey, TElement, T>(this ImmutableArray<T> immutableArray, Func<T, TKey> keySelector, Func<T, TElement> elementSelector)
		{
			return immutableArray.ToDictionary(keySelector, elementSelector, EqualityComparer<TKey>.Default);
		}

		/// <summary>Creates a dictionary based on the contents of this array.</summary>
		/// <param name="immutableArray">The array to create a dictionary from.</param>
		/// <param name="keySelector">The key selector.</param>
		/// <param name="comparer">The comparer to initialize the dictionary with.</param>
		/// <typeparam name="TKey">The type of the key.</typeparam>
		/// <typeparam name="T">The type of element contained by the collection.</typeparam>
		/// <returns>The newly initialized dictionary.</returns>
		// Token: 0x06000039 RID: 57 RVA: 0x00002974 File Offset: 0x00000B74
		public static Dictionary<TKey, T> ToDictionary<TKey, T>(this ImmutableArray<T> immutableArray, Func<T, TKey> keySelector, IEqualityComparer<TKey> comparer)
		{
			Requires.NotNull<Func<T, TKey>>(keySelector, "keySelector");
			Dictionary<TKey, T> dictionary = new Dictionary<TKey, T>(immutableArray.Length, comparer);
			foreach (T t in immutableArray)
			{
				dictionary.Add(keySelector(t), t);
			}
			return dictionary;
		}

		/// <summary>Creates a dictionary based on the contents of this array.</summary>
		/// <param name="immutableArray">The array to create a dictionary from.</param>
		/// <param name="keySelector">The key selector.</param>
		/// <param name="elementSelector">The element selector.</param>
		/// <param name="comparer">The comparer to initialize the dictionary with.</param>
		/// <typeparam name="TKey">The type of the key.</typeparam>
		/// <typeparam name="TElement">The type of the element.</typeparam>
		/// <typeparam name="T">The type of element contained by the collection.</typeparam>
		/// <returns>The newly initialized dictionary.</returns>
		// Token: 0x0600003A RID: 58 RVA: 0x000029C4 File Offset: 0x00000BC4
		public static Dictionary<TKey, TElement> ToDictionary<TKey, TElement, T>(this ImmutableArray<T> immutableArray, Func<T, TKey> keySelector, Func<T, TElement> elementSelector, IEqualityComparer<TKey> comparer)
		{
			Requires.NotNull<Func<T, TKey>>(keySelector, "keySelector");
			Requires.NotNull<Func<T, TElement>>(elementSelector, "elementSelector");
			Dictionary<TKey, TElement> dictionary = new Dictionary<TKey, TElement>(immutableArray.Length, comparer);
			foreach (T arg in immutableArray.array)
			{
				dictionary.Add(keySelector(arg), elementSelector(arg));
			}
			return dictionary;
		}

		/// <summary>Copies the contents of this array to a mutable array.</summary>
		/// <param name="immutableArray" />
		/// <typeparam name="T">The type of element contained by the collection.</typeparam>
		/// <returns>The newly instantiated array.</returns>
		// Token: 0x0600003B RID: 59 RVA: 0x00002A27 File Offset: 0x00000C27
		public static T[] ToArray<T>(this ImmutableArray<T> immutableArray)
		{
			immutableArray.ThrowNullRefIfNotInitialized();
			if (immutableArray.array.Length == 0)
			{
				return ImmutableArray<T>.Empty.array;
			}
			return (T[])immutableArray.array.Clone();
		}

		/// <summary>Returns the first element in the collection.</summary>
		/// <param name="builder">The builder to retrieve an item from.</param>
		/// <typeparam name="T">The type of items in the array.</typeparam>
		/// <returns>The first item in the list.</returns>
		/// <exception cref="T:System.InvalidOperationException">If the array is empty.</exception>
		// Token: 0x0600003C RID: 60 RVA: 0x00002A54 File Offset: 0x00000C54
		public static T First<T>(this ImmutableArray<T>.Builder builder)
		{
			Requires.NotNull<ImmutableArray<T>.Builder>(builder, "builder");
			if (!builder.Any<T>())
			{
				throw new InvalidOperationException();
			}
			return builder[0];
		}

		/// <summary>Returns the first element in the collection, or the default value if the collection is empty.</summary>
		/// <param name="builder">The builder to retrieve an element from.</param>
		/// <typeparam name="T">The type of item in the builder.</typeparam>
		/// <returns>The first item in the list, if found; otherwise the default value for the item type.</returns>
		// Token: 0x0600003D RID: 61 RVA: 0x00002A78 File Offset: 0x00000C78
		public static T FirstOrDefault<T>(this ImmutableArray<T>.Builder builder)
		{
			Requires.NotNull<ImmutableArray<T>.Builder>(builder, "builder");
			if (!builder.Any<T>())
			{
				return default(T);
			}
			return builder[0];
		}

		/// <summary>Returns the last element in the collection.</summary>
		/// <param name="builder">The builder to retrieve elements from.</param>
		/// <typeparam name="T">The type of item in the builder.</typeparam>
		/// <returns>The last element in the builder.</returns>
		/// <exception cref="T:System.InvalidOperationException">Thrown if the collection is empty.</exception>
		// Token: 0x0600003E RID: 62 RVA: 0x00002AA9 File Offset: 0x00000CA9
		public static T Last<T>(this ImmutableArray<T>.Builder builder)
		{
			Requires.NotNull<ImmutableArray<T>.Builder>(builder, "builder");
			if (!builder.Any<T>())
			{
				throw new InvalidOperationException();
			}
			return builder[builder.Count - 1];
		}

		/// <summary>Returns the last element in the collection, or the default value if the collection is empty.</summary>
		/// <param name="builder">The builder to retrieve an element from.</param>
		/// <typeparam name="T">The type of item in the builder.</typeparam>
		/// <returns>The last element of a sequence, or a default value if the sequence contains no elements.</returns>
		// Token: 0x0600003F RID: 63 RVA: 0x00002AD4 File Offset: 0x00000CD4
		public static T LastOrDefault<T>(this ImmutableArray<T>.Builder builder)
		{
			Requires.NotNull<ImmutableArray<T>.Builder>(builder, "builder");
			if (!builder.Any<T>())
			{
				return default(T);
			}
			return builder[builder.Count - 1];
		}

		/// <summary>Returns a value indicating whether this collection contains any elements.</summary>
		/// <param name="builder">The builder to check for matches.</param>
		/// <typeparam name="T">The type of elements in the array.</typeparam>
		/// <returns>
		///   <see langword="true" /> if the array builder contains any elements; otherwise, <see langword="false" />.</returns>
		// Token: 0x06000040 RID: 64 RVA: 0x00002B0C File Offset: 0x00000D0C
		public static bool Any<T>(this ImmutableArray<T>.Builder builder)
		{
			Requires.NotNull<ImmutableArray<T>.Builder>(builder, "builder");
			return builder.Count > 0;
		}

		// Token: 0x06000041 RID: 65 RVA: 0x00002B22 File Offset: 0x00000D22
		private static IEnumerable<TResult> SelectManyIterator<TSource, TCollection, TResult>(this ImmutableArray<TSource> immutableArray, Func<TSource, IEnumerable<TCollection>> collectionSelector, Func<TSource, TCollection, TResult> resultSelector)
		{
			foreach (TSource item in immutableArray.array)
			{
				foreach (TCollection arg in collectionSelector(item))
				{
					yield return resultSelector(item, arg);
				}
				IEnumerator<TCollection> enumerator = null;
				item = default(TSource);
			}
			TSource[] array = null;
			yield break;
			yield break;
		}
	}
}
