using System;
using System.Collections.Generic;

namespace System.Collections.Immutable
{
	/// <summary>Represents an immutable last-in-first-out (LIFO) collection.
	/// NuGet package: System.Collections.Immutable (about immutable collections and how to install)</summary>
	/// <typeparam name="T">The type of elements in the stack.</typeparam>
	// Token: 0x02000018 RID: 24
	public interface IImmutableStack<T> : IEnumerable<!0>, IEnumerable
	{
		/// <summary>Gets a value that indicates whether this immutable stack is empty.</summary>
		/// <returns>
		///   <see langword="true" /> if this stack is empty; otherwise,<see langword="false" />.</returns>
		// Token: 0x1700001C RID: 28
		// (get) Token: 0x0600009C RID: 156
		bool IsEmpty { get; }

		/// <summary>Removes all objects from the immutable stack.</summary>
		/// <returns>An empty immutable stack.</returns>
		// Token: 0x0600009D RID: 157
		IImmutableStack<T> Clear();

		/// <summary>Inserts an element at the top of the immutable stack and returns the new stack.</summary>
		/// <param name="value">The element to push onto the stack.</param>
		/// <returns>The new stack.</returns>
		// Token: 0x0600009E RID: 158
		IImmutableStack<T> Push(T value);

		/// <summary>Removes the element at the top of the immutable stack and returns the new stack.</summary>
		/// <returns>The new stack; never <see langword="null" /></returns>
		/// <exception cref="T:System.InvalidOperationException">The stack is empty.</exception>
		// Token: 0x0600009F RID: 159
		IImmutableStack<T> Pop();

		/// <summary>Returns the element at the top of the immutable stack without removing it.</summary>
		/// <returns>The element at the top of the stack.</returns>
		/// <exception cref="T:System.InvalidOperationException">The stack is empty.</exception>
		// Token: 0x060000A0 RID: 160
		T Peek();
	}
}
