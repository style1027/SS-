using System;
using System.Collections.Generic;

namespace System.Collections.Immutable
{
	/// <summary>Provides a set of initialization methods for instances of the <see cref="T:System.Collections.Immutable.ImmutableQueue`1" /> class.
	/// NuGet package: System.Collections.Immutable (about immutable collections and how to install)</summary>
	// Token: 0x0200002B RID: 43
	public static class ImmutableQueue
	{
		/// <summary>Creates an empty immutable queue.</summary>
		/// <typeparam name="T">The type of items to be stored in the immutable queue.</typeparam>
		/// <returns>An empty immutable queue.</returns>
		// Token: 0x0600026D RID: 621 RVA: 0x00007398 File Offset: 0x00005598
		public static ImmutableQueue<T> Create<T>()
		{
			return ImmutableQueue<T>.Empty;
		}

		/// <summary>Creates a new immutable queue that contains the specified item.</summary>
		/// <param name="item">The item to prepopulate the queue with.</param>
		/// <typeparam name="T">The type of items in the immutable queue.</typeparam>
		/// <returns>A new immutable queue that contains the specified item.</returns>
		// Token: 0x0600026E RID: 622 RVA: 0x0000739F File Offset: 0x0000559F
		public static ImmutableQueue<T> Create<T>(T item)
		{
			return ImmutableQueue<T>.Empty.Enqueue(item);
		}

		/// <summary>Creates a new immutable queue that contains the specified items.</summary>
		/// <param name="items">The items to add to the queue before immutability is applied.</param>
		/// <typeparam name="T">The type of elements in the queue.</typeparam>
		/// <returns>An immutable queue that contains the specified items.</returns>
		// Token: 0x0600026F RID: 623 RVA: 0x000073AC File Offset: 0x000055AC
		public static ImmutableQueue<T> CreateRange<T>(IEnumerable<T> items)
		{
			Requires.NotNull<IEnumerable<T>>(items, "items");
			T[] array = items as T[];
			if (array != null)
			{
				return ImmutableQueue.Create<T>(array);
			}
			ImmutableQueue<T> result;
			using (IEnumerator<T> enumerator = items.GetEnumerator())
			{
				if (!enumerator.MoveNext())
				{
					result = ImmutableQueue<T>.Empty;
				}
				else
				{
					ImmutableStack<T> forwards = ImmutableStack.Create<T>(enumerator.Current);
					ImmutableStack<T> immutableStack = ImmutableStack<T>.Empty;
					while (enumerator.MoveNext())
					{
						T value = enumerator.Current;
						immutableStack = immutableStack.Push(value);
					}
					result = new ImmutableQueue<T>(forwards, immutableStack);
				}
			}
			return result;
		}

		/// <summary>Creates a new immutable queue that contains the specified array of items.</summary>
		/// <param name="items">An array that contains the items to prepopulate the queue with.</param>
		/// <typeparam name="T">The type of items in the immutable queue.</typeparam>
		/// <returns>A new immutable queue that contains the specified items.</returns>
		// Token: 0x06000270 RID: 624 RVA: 0x00007440 File Offset: 0x00005640
		public static ImmutableQueue<T> Create<T>(params T[] items)
		{
			Requires.NotNull<T[]>(items, "items");
			if (items.Length == 0)
			{
				return ImmutableQueue<T>.Empty;
			}
			ImmutableStack<T> immutableStack = ImmutableStack<T>.Empty;
			for (int i = items.Length - 1; i >= 0; i--)
			{
				immutableStack = immutableStack.Push(items[i]);
			}
			return new ImmutableQueue<T>(immutableStack, ImmutableStack<T>.Empty);
		}

		/// <summary>Removes the item at the beginning of the immutable queue, and returns the new queue.</summary>
		/// <param name="queue">The queue to remove the item from.</param>
		/// <param name="value">When this method returns, contains the item from the beginning of the queue.</param>
		/// <typeparam name="T">The type of elements in the immutable queue.</typeparam>
		/// <returns>The new queue with the item removed.</returns>
		/// <exception cref="T:System.InvalidOperationException">The stack is empty.</exception>
		// Token: 0x06000271 RID: 625 RVA: 0x00007491 File Offset: 0x00005691
		public static IImmutableQueue<T> Dequeue<T>(this IImmutableQueue<T> queue, out T value)
		{
			Requires.NotNull<IImmutableQueue<T>>(queue, "queue");
			value = queue.Peek();
			return queue.Dequeue();
		}
	}
}
