using System;
using System.Collections.Generic;

namespace System.Collections.Immutable
{
	/// <summary>Represents an immutable first-in, first-out collection of objects.
	/// NuGet package: System.Collections.Immutable (about immutable collections and how to install)</summary>
	/// <typeparam name="T">The type of elements in the queue.</typeparam>
	// Token: 0x02000016 RID: 22
	public interface IImmutableQueue<T> : IEnumerable<T>, IEnumerable
	{
		/// <summary>Gets a value that indicates whether this immutable queue is empty.</summary>
		/// <returns>
		///   <see langword="true" /> if this queue is empty; otherwise, <see langword="false" />.</returns>
		// Token: 0x1700001B RID: 27
		// (get) Token: 0x06000088 RID: 136
		bool IsEmpty { get; }

		/// <summary>Returns a new queue with all the elements removed.</summary>
		/// <returns>An empty immutable queue.</returns>
		// Token: 0x06000089 RID: 137
		IImmutableQueue<T> Clear();

		/// <summary>Returns the element at the beginning of the immutable queue without removing it.</summary>
		/// <returns>The element at the beginning of the queue.</returns>
		/// <exception cref="T:System.InvalidOperationException">The queue is empty.</exception>
		// Token: 0x0600008A RID: 138
		T Peek();

		/// <summary>Adds an element to the end of the immutable queue, and returns the new queue.</summary>
		/// <param name="value">The element to add.</param>
		/// <returns>The new immutable queue with the specified element added.</returns>
		// Token: 0x0600008B RID: 139
		IImmutableQueue<T> Enqueue(T value);

		/// <summary>Removes the first element in the immutable queue, and returns the new queue.</summary>
		/// <returns>The new immutable queue with the first element removed. This value is never <see langword="null" />.</returns>
		/// <exception cref="T:System.InvalidOperationException">The queue is empty.</exception>
		// Token: 0x0600008C RID: 140
		IImmutableQueue<T> Dequeue();
	}
}
