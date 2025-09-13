using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Linq;

namespace System.Collections.Immutable
{
	/// <summary>Represents an immutable queue.
	/// NuGet package: System.Collections.Immutable (about immutable collections and how to install)</summary>
	/// <typeparam name="T">The type of elements in the queue.</typeparam>
	// Token: 0x0200002C RID: 44
	[DebuggerDisplay("IsEmpty = {IsEmpty}")]
	[DebuggerTypeProxy(typeof(ImmutableEnumerableDebuggerProxy<>))]
	public sealed class ImmutableQueue<T> : IImmutableQueue<T>, IEnumerable<!0>, IEnumerable
	{
		// Token: 0x06000272 RID: 626 RVA: 0x000074B0 File Offset: 0x000056B0
		internal ImmutableQueue(ImmutableStack<T> forwards, ImmutableStack<T> backwards)
		{
			this._forwards = forwards;
			this._backwards = backwards;
		}

		/// <summary>Removes all objects from the immutable queue.</summary>
		/// <returns>The empty immutable queue.</returns>
		// Token: 0x06000273 RID: 627 RVA: 0x000074C6 File Offset: 0x000056C6
		public ImmutableQueue<T> Clear()
		{
			return ImmutableQueue<T>.Empty;
		}

		/// <summary>Gets a value that indicates whether this immutable queue is empty.
		/// NuGet package: System.Collections.Immutable (about immutable collections and how to install)</summary>
		/// <returns>
		///   <see langword="true" /> if this queue is empty; otherwise, <see langword="false" />.</returns>
		// Token: 0x1700005E RID: 94
		// (get) Token: 0x06000274 RID: 628 RVA: 0x000074CD File Offset: 0x000056CD
		public bool IsEmpty
		{
			get
			{
				return this._forwards.IsEmpty;
			}
		}

		/// <summary>Gets an empty immutable queue.</summary>
		/// <returns>An empty immutable queue.</returns>
		// Token: 0x1700005F RID: 95
		// (get) Token: 0x06000275 RID: 629 RVA: 0x000074DA File Offset: 0x000056DA
		public static ImmutableQueue<T> Empty
		{
			get
			{
				return ImmutableQueue<T>.s_EmptyField;
			}
		}

		// Token: 0x06000276 RID: 630 RVA: 0x000074E1 File Offset: 0x000056E1
		IImmutableQueue<T> IImmutableQueue<!0>.Clear()
		{
			return this.Clear();
		}

		// Token: 0x17000060 RID: 96
		// (get) Token: 0x06000277 RID: 631 RVA: 0x000074E9 File Offset: 0x000056E9
		private ImmutableStack<T> BackwardsReversed
		{
			get
			{
				if (this._backwardsReversed == null)
				{
					this._backwardsReversed = this._backwards.Reverse();
				}
				return this._backwardsReversed;
			}
		}

		/// <summary>Returns the element at the beginning of the immutable queue without removing it.</summary>
		/// <returns>The element at the beginning of the queue.</returns>
		/// <exception cref="T:System.InvalidOperationException">The queue is empty.</exception>
		// Token: 0x06000278 RID: 632 RVA: 0x0000750A File Offset: 0x0000570A
		public T Peek()
		{
			if (this.IsEmpty)
			{
				throw new InvalidOperationException(SR.InvalidEmptyOperation);
			}
			return this._forwards.Peek();
		}

		/// <summary>Gets a read-only reference to the element at the front of the queue.</summary>
		/// <exception cref="T:System.InvalidOperationException">The queue is empty.</exception>
		// Token: 0x06000279 RID: 633 RVA: 0x0000752A File Offset: 0x0000572A
		public ref readonly T PeekRef()
		{
			if (this.IsEmpty)
			{
				throw new InvalidOperationException(SR.InvalidEmptyOperation);
			}
			return this._forwards.PeekRef();
		}

		/// <summary>Adds an element to the end of the immutable queue, and returns the new queue.</summary>
		/// <param name="value">The element to add.</param>
		/// <returns>The new immutable queue.</returns>
		// Token: 0x0600027A RID: 634 RVA: 0x0000754A File Offset: 0x0000574A
		public ImmutableQueue<T> Enqueue(T value)
		{
			if (this.IsEmpty)
			{
				return new ImmutableQueue<T>(ImmutableStack.Create<T>(value), ImmutableStack<T>.Empty);
			}
			return new ImmutableQueue<T>(this._forwards, this._backwards.Push(value));
		}

		// Token: 0x0600027B RID: 635 RVA: 0x0000757C File Offset: 0x0000577C
		IImmutableQueue<T> IImmutableQueue<!0>.Enqueue(T value)
		{
			return this.Enqueue(value);
		}

		/// <summary>Removes the element at the beginning of the immutable queue, and returns the new queue.</summary>
		/// <returns>The new immutable queue; never <see langword="null" />.</returns>
		/// <exception cref="T:System.InvalidOperationException">The queue is empty.</exception>
		// Token: 0x0600027C RID: 636 RVA: 0x00007588 File Offset: 0x00005788
		public ImmutableQueue<T> Dequeue()
		{
			if (this.IsEmpty)
			{
				throw new InvalidOperationException(SR.InvalidEmptyOperation);
			}
			ImmutableStack<T> immutableStack = this._forwards.Pop();
			if (!immutableStack.IsEmpty)
			{
				return new ImmutableQueue<T>(immutableStack, this._backwards);
			}
			if (this._backwards.IsEmpty)
			{
				return ImmutableQueue<T>.Empty;
			}
			return new ImmutableQueue<T>(this.BackwardsReversed, ImmutableStack<T>.Empty);
		}

		/// <summary>Removes the item at the beginning of the immutable queue, and returns the new queue.</summary>
		/// <param name="value">When this method returns, contains the element from the beginning of the queue.</param>
		/// <returns>The new immutable queue with the beginning element removed.</returns>
		/// <exception cref="T:System.InvalidOperationException">The queue is empty.</exception>
		// Token: 0x0600027D RID: 637 RVA: 0x000075EC File Offset: 0x000057EC
		public ImmutableQueue<T> Dequeue(out T value)
		{
			value = this.Peek();
			return this.Dequeue();
		}

		// Token: 0x0600027E RID: 638 RVA: 0x00007600 File Offset: 0x00005800
		IImmutableQueue<T> IImmutableQueue<!0>.Dequeue()
		{
			return this.Dequeue();
		}

		/// <summary>Returns an enumerator that iterates through the immutable queue.</summary>
		/// <returns>An enumerator that can be used to iterate through the queue.</returns>
		// Token: 0x0600027F RID: 639 RVA: 0x00007608 File Offset: 0x00005808
		public ImmutableQueue<T>.Enumerator GetEnumerator()
		{
			return new ImmutableQueue<T>.Enumerator(this);
		}

		// Token: 0x06000280 RID: 640 RVA: 0x00007610 File Offset: 0x00005810
		IEnumerator<T> IEnumerable<!0>.GetEnumerator()
		{
			if (!this.IsEmpty)
			{
				return new ImmutableQueue<T>.EnumeratorObject(this);
			}
			return Enumerable.Empty<T>().GetEnumerator();
		}

		/// <summary>Returns an enumerator that iterates through a collection.</summary>
		/// <returns>An <see cref="T:System.Collections.IEnumerator" /> object that can be used to iterate through the collection.</returns>
		// Token: 0x06000281 RID: 641 RVA: 0x00007638 File Offset: 0x00005838
		IEnumerator IEnumerable.GetEnumerator()
		{
			return new ImmutableQueue<T>.EnumeratorObject(this);
		}

		// Token: 0x04000022 RID: 34
		private static readonly ImmutableQueue<T> s_EmptyField = new ImmutableQueue<T>(ImmutableStack<T>.Empty, ImmutableStack<T>.Empty);

		// Token: 0x04000023 RID: 35
		private readonly ImmutableStack<T> _backwards;

		// Token: 0x04000024 RID: 36
		private readonly ImmutableStack<T> _forwards;

		// Token: 0x04000025 RID: 37
		private ImmutableStack<T> _backwardsReversed;

		/// <summary>Enumerates the contents of an immutable queue without allocating any memory.
		/// NuGet package: System.Collections.Immutable (about immutable collections and how to install)</summary>
		/// <typeparam name="T" />
		// Token: 0x02000064 RID: 100
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		public struct Enumerator
		{
			// Token: 0x06000549 RID: 1353 RVA: 0x0000E19D File Offset: 0x0000C39D
			internal Enumerator(ImmutableQueue<T> queue)
			{
				this._originalQueue = queue;
				this._remainingForwardsStack = null;
				this._remainingBackwardsStack = null;
			}

			/// <summary>Gets the element at the current position of the enumerator.</summary>
			/// <returns>The element at the current position of the enumerator.</returns>
			// Token: 0x170000FD RID: 253
			// (get) Token: 0x0600054A RID: 1354 RVA: 0x0000E1B4 File Offset: 0x0000C3B4
			public T Current
			{
				get
				{
					if (this._remainingForwardsStack == null)
					{
						throw new InvalidOperationException();
					}
					if (!this._remainingForwardsStack.IsEmpty)
					{
						return this._remainingForwardsStack.Peek();
					}
					if (!this._remainingBackwardsStack.IsEmpty)
					{
						return this._remainingBackwardsStack.Peek();
					}
					throw new InvalidOperationException();
				}
			}

			/// <summary>Advances the enumerator to the next element of the immutable queue.</summary>
			/// <returns>
			///   <see langword="true" /> if the enumerator was successfully advanced to the next element; <see langword="false" /> if the enumerator has passed the end of the queue.</returns>
			// Token: 0x0600054B RID: 1355 RVA: 0x0000E208 File Offset: 0x0000C408
			public bool MoveNext()
			{
				if (this._remainingForwardsStack == null)
				{
					this._remainingForwardsStack = this._originalQueue._forwards;
					this._remainingBackwardsStack = this._originalQueue.BackwardsReversed;
				}
				else if (!this._remainingForwardsStack.IsEmpty)
				{
					this._remainingForwardsStack = this._remainingForwardsStack.Pop();
				}
				else if (!this._remainingBackwardsStack.IsEmpty)
				{
					this._remainingBackwardsStack = this._remainingBackwardsStack.Pop();
				}
				return !this._remainingForwardsStack.IsEmpty || !this._remainingBackwardsStack.IsEmpty;
			}

			// Token: 0x040000BD RID: 189
			private readonly ImmutableQueue<T> _originalQueue;

			// Token: 0x040000BE RID: 190
			private ImmutableStack<T> _remainingForwardsStack;

			// Token: 0x040000BF RID: 191
			private ImmutableStack<T> _remainingBackwardsStack;
		}

		// Token: 0x02000065 RID: 101
		private class EnumeratorObject : IEnumerator<!0>, IDisposable, IEnumerator
		{
			// Token: 0x0600054C RID: 1356 RVA: 0x0000E29C File Offset: 0x0000C49C
			internal EnumeratorObject(ImmutableQueue<T> queue)
			{
				this._originalQueue = queue;
			}

			// Token: 0x170000FE RID: 254
			// (get) Token: 0x0600054D RID: 1357 RVA: 0x0000E2AC File Offset: 0x0000C4AC
			public T Current
			{
				get
				{
					this.ThrowIfDisposed();
					if (this._remainingForwardsStack == null)
					{
						throw new InvalidOperationException();
					}
					if (!this._remainingForwardsStack.IsEmpty)
					{
						return this._remainingForwardsStack.Peek();
					}
					if (!this._remainingBackwardsStack.IsEmpty)
					{
						return this._remainingBackwardsStack.Peek();
					}
					throw new InvalidOperationException();
				}
			}

			// Token: 0x170000FF RID: 255
			// (get) Token: 0x0600054E RID: 1358 RVA: 0x0000E304 File Offset: 0x0000C504
			object IEnumerator.Current
			{
				get
				{
					return this.Current;
				}
			}

			// Token: 0x0600054F RID: 1359 RVA: 0x0000E314 File Offset: 0x0000C514
			public bool MoveNext()
			{
				this.ThrowIfDisposed();
				if (this._remainingForwardsStack == null)
				{
					this._remainingForwardsStack = this._originalQueue._forwards;
					this._remainingBackwardsStack = this._originalQueue.BackwardsReversed;
				}
				else if (!this._remainingForwardsStack.IsEmpty)
				{
					this._remainingForwardsStack = this._remainingForwardsStack.Pop();
				}
				else if (!this._remainingBackwardsStack.IsEmpty)
				{
					this._remainingBackwardsStack = this._remainingBackwardsStack.Pop();
				}
				return !this._remainingForwardsStack.IsEmpty || !this._remainingBackwardsStack.IsEmpty;
			}

			// Token: 0x06000550 RID: 1360 RVA: 0x0000E3AE File Offset: 0x0000C5AE
			public void Reset()
			{
				this.ThrowIfDisposed();
				this._remainingBackwardsStack = null;
				this._remainingForwardsStack = null;
			}

			// Token: 0x06000551 RID: 1361 RVA: 0x0000E3C4 File Offset: 0x0000C5C4
			public void Dispose()
			{
				this._disposed = true;
			}

			// Token: 0x06000552 RID: 1362 RVA: 0x0000E3CD File Offset: 0x0000C5CD
			private void ThrowIfDisposed()
			{
				if (this._disposed)
				{
					Requires.FailObjectDisposed<ImmutableQueue<T>.EnumeratorObject>(this);
				}
			}

			// Token: 0x040000C0 RID: 192
			private readonly ImmutableQueue<T> _originalQueue;

			// Token: 0x040000C1 RID: 193
			private ImmutableStack<T> _remainingForwardsStack;

			// Token: 0x040000C2 RID: 194
			private ImmutableStack<T> _remainingBackwardsStack;

			// Token: 0x040000C3 RID: 195
			private bool _disposed;
		}
	}
}
