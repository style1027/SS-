using System;
using System.Collections.Generic;

namespace System.Collections.Immutable
{
	/// <summary>Provides a set of initialization methods for instances of the <see cref="T:System.Collections.Immutable.ImmutableStack`1" /> class.
	/// NuGet package: System.Collections.Immutable (about immutable collections and how to install)</summary>
	// Token: 0x02000033 RID: 51
	public static class ImmutableStack
	{
		/// <summary>Creates an empty immutable stack.</summary>
		/// <typeparam name="T">The type of items to be stored in the immutable stack.</typeparam>
		/// <returns>An empty immutable stack.</returns>
		// Token: 0x06000330 RID: 816 RVA: 0x00008BF5 File Offset: 0x00006DF5
		public static ImmutableStack<T> Create<T>()
		{
			return ImmutableStack<T>.Empty;
		}

		/// <summary>Creates a new immutable stack that contains the specified item.</summary>
		/// <param name="item">The item to prepopulate the stack with.</param>
		/// <typeparam name="T">The type of items in the immutable stack.</typeparam>
		/// <returns>A new immutable collection that contains the specified item.</returns>
		// Token: 0x06000331 RID: 817 RVA: 0x00008BFC File Offset: 0x00006DFC
		public static ImmutableStack<T> Create<T>(T item)
		{
			return ImmutableStack<T>.Empty.Push(item);
		}

		/// <summary>Creates a new immutable stack that contains the specified items.</summary>
		/// <param name="items">The items to add to the stack before it's immutable.</param>
		/// <typeparam name="T">The type of items in the stack.</typeparam>
		/// <returns>An immutable stack that contains the specified items.</returns>
		// Token: 0x06000332 RID: 818 RVA: 0x00008C0C File Offset: 0x00006E0C
		public static ImmutableStack<T> CreateRange<T>(IEnumerable<T> items)
		{
			Requires.NotNull<IEnumerable<T>>(items, "items");
			ImmutableStack<T> immutableStack = ImmutableStack<T>.Empty;
			foreach (T value in items)
			{
				immutableStack = immutableStack.Push(value);
			}
			return immutableStack;
		}

		/// <summary>Creates a new immutable stack that contains the specified array of items.</summary>
		/// <param name="items">An array that contains the items to prepopulate the stack with.</param>
		/// <typeparam name="T">The type of items in the immutable stack.</typeparam>
		/// <returns>A new immutable stack that contains the specified items.</returns>
		// Token: 0x06000333 RID: 819 RVA: 0x00008C68 File Offset: 0x00006E68
		public static ImmutableStack<T> Create<T>(params T[] items)
		{
			Requires.NotNull<T[]>(items, "items");
			ImmutableStack<T> immutableStack = ImmutableStack<T>.Empty;
			foreach (T value in items)
			{
				immutableStack = immutableStack.Push(value);
			}
			return immutableStack;
		}

		/// <summary>Removes the specified item from an immutable stack.</summary>
		/// <param name="stack">The stack to modify.</param>
		/// <param name="value">The item to remove from the stack.</param>
		/// <typeparam name="T">The type of items contained in the stack.</typeparam>
		/// <returns>A stack; never <see langword="null" />.</returns>
		/// <exception cref="T:System.InvalidOperationException">The stack is empty.</exception>
		// Token: 0x06000334 RID: 820 RVA: 0x00008CA7 File Offset: 0x00006EA7
		public static IImmutableStack<T> Pop<T>(this IImmutableStack<T> stack, out T value)
		{
			Requires.NotNull<IImmutableStack<T>>(stack, "stack");
			value = stack.Peek();
			return stack.Pop();
		}
	}
}
