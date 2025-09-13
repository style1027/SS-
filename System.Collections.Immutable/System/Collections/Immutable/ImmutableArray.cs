using System;
using System.Collections.Generic;
using System.Linq;

namespace System.Collections.Immutable
{
	/// <summary>Provides methods for creating an array that is immutable; meaning it cannot be changed once it is created.
	/// NuGet package: System.Collections.Immutable (about immutable collections and how to install)</summary>
	// Token: 0x0200001D RID: 29
	public static class ImmutableArray
	{
		/// <summary>Creates an empty immutable array.</summary>
		/// <typeparam name="T">The type of elements stored in the array.</typeparam>
		/// <returns>An empty immutable array.</returns>
		// Token: 0x060000E8 RID: 232 RVA: 0x00003B07 File Offset: 0x00001D07
		public static ImmutableArray<T> Create<T>()
		{
			return ImmutableArray<T>.Empty;
		}

		/// <summary>Creates an immutable array that contains the specified object.</summary>
		/// <param name="item">The object to store in the array.</param>
		/// <typeparam name="T">The type of elements stored in the array.</typeparam>
		/// <returns>An immutable array that contains the specified object.</returns>
		// Token: 0x060000E9 RID: 233 RVA: 0x00003B10 File Offset: 0x00001D10
		public static ImmutableArray<T> Create<T>(T item)
		{
			T[] items = new T[]
			{
				item
			};
			return new ImmutableArray<T>(items);
		}

		/// <summary>Creates an immutable array that contains the specified objects.</summary>
		/// <param name="item1">The first object to store in the array.</param>
		/// <param name="item2">The second object to store in the array.</param>
		/// <typeparam name="T">The type of elements stored in the array.</typeparam>
		/// <returns>An immutable array that contains the specified objects.</returns>
		// Token: 0x060000EA RID: 234 RVA: 0x00003B34 File Offset: 0x00001D34
		public static ImmutableArray<T> Create<T>(T item1, T item2)
		{
			T[] items = new T[]
			{
				item1,
				item2
			};
			return new ImmutableArray<T>(items);
		}

		/// <summary>Creates an immutable array that contains the specified objects.</summary>
		/// <param name="item1">The first object to store in the array.</param>
		/// <param name="item2">The second object to store in the array.</param>
		/// <param name="item3">The third object to store in the array.</param>
		/// <typeparam name="T">The type of elements stored in the array.</typeparam>
		/// <returns>An immutable array that contains the specified objects.</returns>
		// Token: 0x060000EB RID: 235 RVA: 0x00003B60 File Offset: 0x00001D60
		public static ImmutableArray<T> Create<T>(T item1, T item2, T item3)
		{
			T[] items = new T[]
			{
				item1,
				item2,
				item3
			};
			return new ImmutableArray<T>(items);
		}

		/// <summary>Creates an immutable array that contains the specified objects.</summary>
		/// <param name="item1">The first object to store in the array.</param>
		/// <param name="item2">The second object to store in the array.</param>
		/// <param name="item3">The third object to store in the array.</param>
		/// <param name="item4">The fourth object to store in the array.</param>
		/// <typeparam name="T">The type of elements stored in the array.</typeparam>
		/// <returns>An immutable array that contains the specified objects.</returns>
		// Token: 0x060000EC RID: 236 RVA: 0x00003B94 File Offset: 0x00001D94
		public static ImmutableArray<T> Create<T>(T item1, T item2, T item3, T item4)
		{
			T[] items = new T[]
			{
				item1,
				item2,
				item3,
				item4
			};
			return new ImmutableArray<T>(items);
		}

		/// <summary>Creates a new <see cref="T:System.Collections.Immutable.ImmutableArray`1" /> populated with the specified items.</summary>
		/// <param name="items">The elements to add to the array.</param>
		/// <typeparam name="T">The type of element stored in the array.</typeparam>
		/// <returns>An immutable array that contains the specified items.</returns>
		// Token: 0x060000ED RID: 237 RVA: 0x00003BD0 File Offset: 0x00001DD0
		public static ImmutableArray<T> CreateRange<T>(IEnumerable<T> items)
		{
			Requires.NotNull<IEnumerable<T>>(items, "items");
			IImmutableArray immutableArray = items as IImmutableArray;
			if (immutableArray != null)
			{
				Array array = immutableArray.Array;
				if (array == null)
				{
					throw new InvalidOperationException(SR.InvalidOperationOnDefaultArray);
				}
				return new ImmutableArray<T>((T[])array);
			}
			else
			{
				int count;
				if (items.TryGetCount(out count))
				{
					return new ImmutableArray<T>(items.ToArray(count));
				}
				return new ImmutableArray<T>(items.ToArray<T>());
			}
		}

		/// <summary>Creates an immutable array from the specified array of objects.</summary>
		/// <param name="items">The array of objects to populate the array with.</param>
		/// <typeparam name="T">The type of elements stored in the array.</typeparam>
		/// <returns>An immutable array that contains the array of items.</returns>
		// Token: 0x060000EE RID: 238 RVA: 0x00003C35 File Offset: 0x00001E35
		public static ImmutableArray<T> Create<T>(params T[] items)
		{
			if (items == null)
			{
				return ImmutableArray.Create<T>();
			}
			return ImmutableArray.CreateDefensiveCopy<T>(items);
		}

		/// <summary>Creates an immutable array with specified objects from another array.</summary>
		/// <param name="items">The source array of objects.</param>
		/// <param name="start">The index of the first element to copy from <paramref name="items" />.</param>
		/// <param name="length">The number of elements from <paramref name="items" /> to include in this immutable array.</param>
		/// <typeparam name="T">The type of elements stored in the array.</typeparam>
		/// <returns>An immutable array that contains the specified objects from the source array.</returns>
		// Token: 0x060000EF RID: 239 RVA: 0x00003C48 File Offset: 0x00001E48
		public static ImmutableArray<T> Create<T>(T[] items, int start, int length)
		{
			Requires.NotNull<T[]>(items, "items");
			Requires.Range(start >= 0 && start <= items.Length, "start", null);
			Requires.Range(length >= 0 && start + length <= items.Length, "length", null);
			if (length == 0)
			{
				return ImmutableArray.Create<T>();
			}
			T[] array = new T[length];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = items[start + i];
			}
			return new ImmutableArray<T>(array);
		}

		/// <summary>Creates an immutable array with the specified objects from another immutable array.</summary>
		/// <param name="items">The source array of objects.</param>
		/// <param name="start">The index of the first element to copy from <paramref name="items" />.</param>
		/// <param name="length">The number of elements from <paramref name="items" /> to include in this immutable array.</param>
		/// <typeparam name="T">The type of elements stored in the array.</typeparam>
		/// <returns>An immutable array that contains the specified objects from the source array.</returns>
		// Token: 0x060000F0 RID: 240 RVA: 0x00003CCC File Offset: 0x00001ECC
		public static ImmutableArray<T> Create<T>(ImmutableArray<T> items, int start, int length)
		{
			Requires.Range(start >= 0 && start <= items.Length, "start", null);
			Requires.Range(length >= 0 && start + length <= items.Length, "length", null);
			if (length == 0)
			{
				return ImmutableArray.Create<T>();
			}
			if (start == 0 && length == items.Length)
			{
				return items;
			}
			T[] array = new T[length];
			Array.Copy(items.array, start, array, 0, length);
			return new ImmutableArray<T>(array);
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Collections.Immutable.ImmutableArray`1" /> struct.</summary>
		/// <param name="items">The source array to initialize the resulting array with.</param>
		/// <param name="selector">The function to apply to each element from the source array.</param>
		/// <typeparam name="TSource" />
		/// <typeparam name="TResult" />
		// Token: 0x060000F1 RID: 241 RVA: 0x00003D50 File Offset: 0x00001F50
		public static ImmutableArray<TResult> CreateRange<TSource, TResult>(ImmutableArray<TSource> items, Func<TSource, TResult> selector)
		{
			Requires.NotNull<Func<TSource, TResult>>(selector, "selector");
			int length = items.Length;
			if (length == 0)
			{
				return ImmutableArray.Create<TResult>();
			}
			TResult[] array = new TResult[length];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = selector(items[i]);
			}
			return new ImmutableArray<TResult>(array);
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Collections.Immutable.ImmutableArray`1" /> struct.</summary>
		/// <param name="items">The source array to initialize the resulting array with.</param>
		/// <param name="start">The index of the first element in the source array to include in the resulting array.</param>
		/// <param name="length">The number of elements from the source array to include in the resulting array.</param>
		/// <param name="selector">The function to apply to each element from the source array included in the resulting array.</param>
		/// <typeparam name="TSource" />
		/// <typeparam name="TResult" />
		// Token: 0x060000F2 RID: 242 RVA: 0x00003DAC File Offset: 0x00001FAC
		public static ImmutableArray<TResult> CreateRange<TSource, TResult>(ImmutableArray<TSource> items, int start, int length, Func<TSource, TResult> selector)
		{
			int length2 = items.Length;
			Requires.Range(start >= 0 && start <= length2, "start", null);
			Requires.Range(length >= 0 && start + length <= length2, "length", null);
			Requires.NotNull<Func<TSource, TResult>>(selector, "selector");
			if (length == 0)
			{
				return ImmutableArray.Create<TResult>();
			}
			TResult[] array = new TResult[length];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = selector(items[i + start]);
			}
			return new ImmutableArray<TResult>(array);
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Collections.Immutable.ImmutableArray`1" /> struct.</summary>
		/// <param name="items">The source array to initialize the resulting array with.</param>
		/// <param name="selector">The function to apply to each element from the source array.</param>
		/// <param name="arg">An argument to be passed to the selector mapping function.</param>
		/// <typeparam name="TSource" />
		/// <typeparam name="TArg" />
		/// <typeparam name="TResult" />
		// Token: 0x060000F3 RID: 243 RVA: 0x00003E3C File Offset: 0x0000203C
		public static ImmutableArray<TResult> CreateRange<TSource, TArg, TResult>(ImmutableArray<TSource> items, Func<TSource, TArg, TResult> selector, TArg arg)
		{
			Requires.NotNull<Func<TSource, TArg, TResult>>(selector, "selector");
			int length = items.Length;
			if (length == 0)
			{
				return ImmutableArray.Create<TResult>();
			}
			TResult[] array = new TResult[length];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = selector(items[i], arg);
			}
			return new ImmutableArray<TResult>(array);
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Collections.Immutable.ImmutableArray`1" /> struct.</summary>
		/// <param name="items">The source array to initialize the resulting array with.</param>
		/// <param name="start">The index of the first element in the source array to include in the resulting array.</param>
		/// <param name="length">The number of elements from the source array to include in the resulting array.</param>
		/// <param name="selector">The function to apply to each element from the source array included in the resulting array.</param>
		/// <param name="arg">An argument to be passed to the selector mapping function.</param>
		/// <typeparam name="TSource" />
		/// <typeparam name="TArg" />
		/// <typeparam name="TResult" />
		// Token: 0x060000F4 RID: 244 RVA: 0x00003E98 File Offset: 0x00002098
		public static ImmutableArray<TResult> CreateRange<TSource, TArg, TResult>(ImmutableArray<TSource> items, int start, int length, Func<TSource, TArg, TResult> selector, TArg arg)
		{
			int length2 = items.Length;
			Requires.Range(start >= 0 && start <= length2, "start", null);
			Requires.Range(length >= 0 && start + length <= length2, "length", null);
			Requires.NotNull<Func<TSource, TArg, TResult>>(selector, "selector");
			if (length == 0)
			{
				return ImmutableArray.Create<TResult>();
			}
			TResult[] array = new TResult[length];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = selector(items[i + start], arg);
			}
			return new ImmutableArray<TResult>(array);
		}

		/// <summary>Creates a mutable array that can be converted to an <see cref="T:System.Collections.Immutable.ImmutableArray" /> without allocating new memory.</summary>
		/// <typeparam name="T">The type of elements stored in the builder.</typeparam>
		/// <returns>A mutable array of the specified type that can be efficiently converted to an immutable array.</returns>
		// Token: 0x060000F5 RID: 245 RVA: 0x00003F2C File Offset: 0x0000212C
		public static ImmutableArray<T>.Builder CreateBuilder<T>()
		{
			return ImmutableArray.Create<T>().ToBuilder();
		}

		/// <summary>Creates a mutable array that can be converted to an <see cref="T:System.Collections.Immutable.ImmutableArray" /> without allocating new memory.</summary>
		/// <param name="initialCapacity">The initial capacity of the builder.</param>
		/// <typeparam name="T">The type of elements stored in the builder.</typeparam>
		/// <returns>A mutable array of the specified type that can be efficiently converted to an immutable array.</returns>
		// Token: 0x060000F6 RID: 246 RVA: 0x00003F46 File Offset: 0x00002146
		public static ImmutableArray<T>.Builder CreateBuilder<T>(int initialCapacity)
		{
			return new ImmutableArray<T>.Builder(initialCapacity);
		}

		/// <summary>Creates an immutable array from the specified collection.</summary>
		/// <param name="items">The collection of objects to copy to the immutable array.</param>
		/// <typeparam name="TSource">The type of elements contained in <paramref name="items" />.</typeparam>
		/// <returns>An immutable array that contains the specified collection of objects.</returns>
		// Token: 0x060000F7 RID: 247 RVA: 0x00003F4E File Offset: 0x0000214E
		public static ImmutableArray<TSource> ToImmutableArray<TSource>(this IEnumerable<TSource> items)
		{
			if (items is ImmutableArray<TSource>)
			{
				return (ImmutableArray<TSource>)items;
			}
			return ImmutableArray.CreateRange<TSource>(items);
		}

		/// <summary>Creates an immutable array from the current contents of the builder's array.</summary>
		/// <param name="builder">The builder to create the immutable array from.</param>
		/// <typeparam name="TSource">The type of elements contained in the immutable array.</typeparam>
		/// <returns>An immutable array that contains the current contents of the builder's array.</returns>
		// Token: 0x060000F8 RID: 248 RVA: 0x00003F65 File Offset: 0x00002165
		public static ImmutableArray<TSource> ToImmutableArray<TSource>(this ImmutableArray<TSource>.Builder builder)
		{
			Requires.NotNull<ImmutableArray<TSource>.Builder>(builder, "builder");
			return builder.ToImmutable();
		}

		/// <summary>Searches the sorted immutable array for a specified element using the default comparer and returns the zero-based index of the element, if it's found.</summary>
		/// <param name="array">The sorted array to search.</param>
		/// <param name="value">The object to search for.</param>
		/// <typeparam name="T">The type of element stored in the array.</typeparam>
		/// <returns>The zero-based index of the item in the array, if item is found; otherwise, a negative number that is the bitwise complement of the index of the next element that is larger than <paramref name="value" /> or, if there is no larger element, the bitwise complement of <see cref="P:System.Collections.Generic.ICollection`1.Count" />.</returns>
		/// <exception cref="T:System.InvalidOperationException">
		///   <paramref name="value" /> does not implement <see cref="T:System.IComparable" /> or the search encounters an element that does not implement <see cref="T:System.IComparable" />.</exception>
		// Token: 0x060000F9 RID: 249 RVA: 0x00003F78 File Offset: 0x00002178
		public static int BinarySearch<T>(this ImmutableArray<T> array, T value)
		{
			return Array.BinarySearch<T>(array.array, value);
		}

		/// <summary>Searches a sorted immutable array for a specified element and returns the zero-based index of the element, if it's found.</summary>
		/// <param name="array">The sorted array to search.</param>
		/// <param name="value">The object to search for.</param>
		/// <param name="comparer">The comparer implementation to use when comparing elements, or null to use the default comparer.</param>
		/// <typeparam name="T">The type of element stored in the array.</typeparam>
		/// <returns>The zero-based index of the item in the array, if item is found; otherwise, a negative number that is the bitwise complement of the index of the next element that is larger than <paramref name="value" /> or, if there is no larger element, the bitwise complement of <see cref="P:System.Collections.Generic.ICollection`1.Count" />.</returns>
		/// <exception cref="T:System.InvalidOperationException">
		///   <paramref name="comparer" /> is null and <paramref name="value" /> does not implement <see cref="T:System.IComparable" /> or the search encounters an element that does not implement <see cref="T:System.IComparable" />.</exception>
		// Token: 0x060000FA RID: 250 RVA: 0x00003F86 File Offset: 0x00002186
		public static int BinarySearch<T>(this ImmutableArray<T> array, T value, IComparer<T> comparer)
		{
			return Array.BinarySearch<T>(array.array, value, comparer);
		}

		/// <summary>Searches a sorted immutable array for a specified element and returns the zero-based index of the element, if it's found.</summary>
		/// <param name="array">The sorted array to search.</param>
		/// <param name="index">The starting index of the range to search.</param>
		/// <param name="length">The length of the range to search.</param>
		/// <param name="value">The object to search for.</param>
		/// <typeparam name="T">The type of element stored in the array.</typeparam>
		/// <returns>The zero-based index of the item in the array, if item is found; otherwise, a negative number that is the bitwise complement of the index of the next element that is larger than <paramref name="value" /> or, if there is no larger element, the bitwise complement of <see cref="P:System.Collections.Generic.ICollection`1.Count" />.</returns>
		/// <exception cref="T:System.InvalidOperationException">
		///   <paramref name="value" /> does not implement <see cref="T:System.IComparable" /> or the search encounters an element that does not implement <see cref="T:System.IComparable" />.</exception>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="index" /> and <paramref name="length" /> do not specify a valid range in <paramref name="array" />.</exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="index" /> is less than the lower bound of <paramref name="array" />.
		/// -or-
		/// <paramref name="length" /> is less than zero.</exception>
		// Token: 0x060000FB RID: 251 RVA: 0x00003F95 File Offset: 0x00002195
		public static int BinarySearch<T>(this ImmutableArray<T> array, int index, int length, T value)
		{
			return Array.BinarySearch<T>(array.array, index, length, value);
		}

		/// <summary>Searches a sorted immutable array for a specified element and returns the zero-based index of the element.</summary>
		/// <param name="array">The sorted array to search.</param>
		/// <param name="index">The starting index of the range to search.</param>
		/// <param name="length">The length of the range to search.</param>
		/// <param name="value">The object to search for.</param>
		/// <param name="comparer">The comparer to use when comparing elements for equality or <see langword="null" /> to use the default comparer.</param>
		/// <typeparam name="T">The type of element stored in the array.</typeparam>
		/// <returns>The zero-based index of the item in the array, if item is found; otherwise, a negative number that is the bitwise complement of the index of the next element that is larger than <paramref name="value" /> or, if there is no larger element, the bitwise complement of <see cref="P:System.Collections.Generic.ICollection`1.Count" />.</returns>
		/// <exception cref="T:System.InvalidOperationException">
		///   <paramref name="comparer" /> is null and <paramref name="value" /> does not implement <see cref="T:System.IComparable" /> or the search encounters an element that does not implement <see cref="T:System.IComparable" />.</exception>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="index" /> and <paramref name="length" /> do not specify a valid range in <paramref name="array" />.
		/// -or-
		/// <paramref name="comparer" /> is <see langword="null" />, and <paramref name="value" /> is of a type that is not compatible with the elements of <paramref name="array" />.</exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="index" /> is less than the lower bound of <paramref name="array" />.
		/// -or-
		/// <paramref name="length" /> is less than zero.</exception>
		// Token: 0x060000FC RID: 252 RVA: 0x00003FA5 File Offset: 0x000021A5
		public static int BinarySearch<T>(this ImmutableArray<T> array, int index, int length, T value, IComparer<T> comparer)
		{
			return Array.BinarySearch<T>(array.array, index, length, value, comparer);
		}

		// Token: 0x060000FD RID: 253 RVA: 0x00003FB8 File Offset: 0x000021B8
		internal static ImmutableArray<T> CreateDefensiveCopy<T>(T[] items)
		{
			if (items.Length == 0)
			{
				return ImmutableArray<T>.Empty;
			}
			T[] array = new T[items.Length];
			Array.Copy(items, 0, array, 0, items.Length);
			return new ImmutableArray<T>(array);
		}

		// Token: 0x04000011 RID: 17
		internal static readonly byte[] TwoElementArray = new byte[2];
	}
}
