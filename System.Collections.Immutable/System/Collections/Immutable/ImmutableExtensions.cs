using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;

namespace System.Collections.Immutable
{
	// Token: 0x02000025 RID: 37
	internal static class ImmutableExtensions
	{
		// Token: 0x060001D1 RID: 465 RVA: 0x000060CC File Offset: 0x000042CC
		internal static bool IsValueType<T>()
		{
			if (default(T) != null)
			{
				return true;
			}
			Type typeFromHandle = typeof(T);
			return typeFromHandle.IsConstructedGenericType && typeFromHandle.GetGenericTypeDefinition() == typeof(Nullable<>);
		}

		// Token: 0x060001D2 RID: 466 RVA: 0x00006118 File Offset: 0x00004318
		internal static IOrderedCollection<T> AsOrderedCollection<T>(this IEnumerable<T> sequence)
		{
			Requires.NotNull<IEnumerable<T>>(sequence, "sequence");
			IOrderedCollection<T> orderedCollection = sequence as IOrderedCollection<T>;
			if (orderedCollection != null)
			{
				return orderedCollection;
			}
			IList<T> list = sequence as IList<T>;
			if (list != null)
			{
				return new ImmutableExtensions.ListOfTWrapper<T>(list);
			}
			return new ImmutableExtensions.FallbackWrapper<T>(sequence);
		}

		// Token: 0x060001D3 RID: 467 RVA: 0x00006153 File Offset: 0x00004353
		internal static void ClearFastWhenEmpty<T>(this Stack<T> stack)
		{
			if (stack.Count > 0)
			{
				stack.Clear();
			}
		}

		// Token: 0x060001D4 RID: 468 RVA: 0x00006164 File Offset: 0x00004364
		internal static DisposableEnumeratorAdapter<T, TEnumerator> GetEnumerableDisposable<T, TEnumerator>(this IEnumerable<T> enumerable) where TEnumerator : struct, IStrongEnumerator<T>, IEnumerator<T>
		{
			Requires.NotNull<IEnumerable<T>>(enumerable, "enumerable");
			IStrongEnumerable<T, TEnumerator> strongEnumerable = enumerable as IStrongEnumerable<T, TEnumerator>;
			if (strongEnumerable != null)
			{
				return new DisposableEnumeratorAdapter<T, TEnumerator>(strongEnumerable.GetEnumerator());
			}
			return new DisposableEnumeratorAdapter<T, TEnumerator>(enumerable.GetEnumerator());
		}

		// Token: 0x060001D5 RID: 469 RVA: 0x0000619D File Offset: 0x0000439D
		internal static bool TryGetCount<T>(this IEnumerable<T> sequence, out int count)
		{
			return sequence.TryGetCount(out count);
		}

		// Token: 0x060001D6 RID: 470 RVA: 0x000061A8 File Offset: 0x000043A8
		internal static bool TryGetCount<T>(this IEnumerable sequence, out int count)
		{
			ICollection collection = sequence as ICollection;
			if (collection != null)
			{
				count = collection.Count;
				return true;
			}
			ICollection<T> collection2 = sequence as ICollection<T>;
			if (collection2 != null)
			{
				count = collection2.Count;
				return true;
			}
			IReadOnlyCollection<T> readOnlyCollection = sequence as IReadOnlyCollection<T>;
			if (readOnlyCollection != null)
			{
				count = readOnlyCollection.Count;
				return true;
			}
			count = 0;
			return false;
		}

		// Token: 0x060001D7 RID: 471 RVA: 0x000061F8 File Offset: 0x000043F8
		internal static int GetCount<T>(ref IEnumerable<T> sequence)
		{
			int count;
			if (!sequence.TryGetCount(out count))
			{
				List<T> list = sequence.ToList<T>();
				count = list.Count;
				sequence = list;
			}
			return count;
		}

		// Token: 0x060001D8 RID: 472 RVA: 0x00006224 File Offset: 0x00004424
		internal static bool TryCopyTo<T>(this IEnumerable<T> sequence, T[] array, int arrayIndex)
		{
			IList<T> list = sequence as IList<T>;
			if (list != null)
			{
				List<T> list2 = sequence as List<T>;
				if (list2 != null)
				{
					list2.CopyTo(array, arrayIndex);
					return true;
				}
				if (sequence.GetType() == typeof(T[]))
				{
					T[] array2 = (T[])sequence;
					Array.Copy(array2, 0, array, arrayIndex, array2.Length);
					return true;
				}
				if (sequence is ImmutableArray<T>)
				{
					ImmutableArray<T> immutableArray = (ImmutableArray<T>)sequence;
					Array.Copy(immutableArray.array, 0, array, arrayIndex, immutableArray.Length);
					return true;
				}
			}
			return false;
		}

		// Token: 0x060001D9 RID: 473 RVA: 0x000062A4 File Offset: 0x000044A4
		internal static T[] ToArray<T>(this IEnumerable<T> sequence, int count)
		{
			Requires.NotNull<IEnumerable<T>>(sequence, "sequence");
			Requires.Range(count >= 0, "count", null);
			if (count == 0)
			{
				return ImmutableArray<T>.Empty.array;
			}
			T[] array = new T[count];
			if (!sequence.TryCopyTo(array, 0))
			{
				int num = 0;
				foreach (T t in sequence)
				{
					Requires.Argument(num < count);
					array[num++] = t;
				}
				Requires.Argument(num == count);
			}
			return array;
		}

		// Token: 0x0200005F RID: 95
		private class ListOfTWrapper<T> : IOrderedCollection<T>, IEnumerable<!0>, IEnumerable
		{
			// Token: 0x060004A0 RID: 1184 RVA: 0x0000C0F8 File Offset: 0x0000A2F8
			internal ListOfTWrapper(IList<T> collection)
			{
				Requires.NotNull<IList<T>>(collection, "collection");
				this._collection = collection;
			}

			// Token: 0x170000DB RID: 219
			// (get) Token: 0x060004A1 RID: 1185 RVA: 0x0000C112 File Offset: 0x0000A312
			public int Count
			{
				get
				{
					return this._collection.Count;
				}
			}

			// Token: 0x170000DC RID: 220
			public T this[int index]
			{
				get
				{
					return this._collection[index];
				}
			}

			// Token: 0x060004A3 RID: 1187 RVA: 0x0000C12D File Offset: 0x0000A32D
			public IEnumerator<T> GetEnumerator()
			{
				return this._collection.GetEnumerator();
			}

			// Token: 0x060004A4 RID: 1188 RVA: 0x0000C13A File Offset: 0x0000A33A
			IEnumerator IEnumerable.GetEnumerator()
			{
				return this.GetEnumerator();
			}

			// Token: 0x040000A4 RID: 164
			private readonly IList<T> _collection;
		}

		// Token: 0x02000060 RID: 96
		private class FallbackWrapper<T> : IOrderedCollection<T>, IEnumerable<!0>, IEnumerable
		{
			// Token: 0x060004A5 RID: 1189 RVA: 0x0000C142 File Offset: 0x0000A342
			internal FallbackWrapper(IEnumerable<T> sequence)
			{
				Requires.NotNull<IEnumerable<T>>(sequence, "sequence");
				this._sequence = sequence;
			}

			// Token: 0x170000DD RID: 221
			// (get) Token: 0x060004A6 RID: 1190 RVA: 0x0000C15C File Offset: 0x0000A35C
			public int Count
			{
				get
				{
					if (this._collection == null)
					{
						int result;
						if (this._sequence.TryGetCount(out result))
						{
							return result;
						}
						this._collection = this._sequence.ToArray<T>();
					}
					return this._collection.Count;
				}
			}

			// Token: 0x170000DE RID: 222
			public T this[int index]
			{
				get
				{
					if (this._collection == null)
					{
						this._collection = this._sequence.ToArray<T>();
					}
					return this._collection[index];
				}
			}

			// Token: 0x060004A8 RID: 1192 RVA: 0x0000C1C5 File Offset: 0x0000A3C5
			public IEnumerator<T> GetEnumerator()
			{
				return this._sequence.GetEnumerator();
			}

			// Token: 0x060004A9 RID: 1193 RVA: 0x0000C1D2 File Offset: 0x0000A3D2
			[ExcludeFromCodeCoverage]
			IEnumerator IEnumerable.GetEnumerator()
			{
				return this.GetEnumerator();
			}

			// Token: 0x040000A5 RID: 165
			private readonly IEnumerable<T> _sequence;

			// Token: 0x040000A6 RID: 166
			private IList<T> _collection;
		}
	}
}
