using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Linq;

namespace System.Collections.Immutable
{
	/// <summary>Represents an immutable stack.
	/// NuGet package: System.Collections.Immutable (about immutable collections and how to install)</summary>
	/// <typeparam name="T">The type of element on the stack.</typeparam>
	// Token: 0x02000034 RID: 52
	[DebuggerDisplay("IsEmpty = {IsEmpty}; Top = {_head}")]
	[DebuggerTypeProxy(typeof(ImmutableEnumerableDebuggerProxy<>))]
	public sealed class ImmutableStack<T> : IImmutableStack<T>, IEnumerable<!0>, IEnumerable
	{
		// Token: 0x06000335 RID: 821 RVA: 0x00008CC6 File Offset: 0x00006EC6
		private ImmutableStack()
		{
		}

		// Token: 0x06000336 RID: 822 RVA: 0x00008CCE File Offset: 0x00006ECE
		private ImmutableStack(T head, ImmutableStack<T> tail)
		{
			this._head = head;
			this._tail = tail;
		}

		/// <summary>Gets an empty immutable stack.</summary>
		/// <returns>An empty immutable stack.</returns>
		// Token: 0x17000084 RID: 132
		// (get) Token: 0x06000337 RID: 823 RVA: 0x00008CE4 File Offset: 0x00006EE4
		public static ImmutableStack<T> Empty
		{
			get
			{
				return ImmutableStack<T>.s_EmptyField;
			}
		}

		/// <summary>Removes all objects from the immutable stack.</summary>
		/// <returns>An empty immutable stack.</returns>
		// Token: 0x06000338 RID: 824 RVA: 0x00008CEB File Offset: 0x00006EEB
		public ImmutableStack<T> Clear()
		{
			return ImmutableStack<T>.Empty;
		}

		// Token: 0x06000339 RID: 825 RVA: 0x00008CF2 File Offset: 0x00006EF2
		IImmutableStack<T> IImmutableStack<!0>.Clear()
		{
			return this.Clear();
		}

		/// <summary>Gets a value that indicates whether this instance of the immutable stack is empty.</summary>
		/// <returns>
		///   <see langword="true" /> if this instance is empty; otherwise, <see langword="false" />.</returns>
		// Token: 0x17000085 RID: 133
		// (get) Token: 0x0600033A RID: 826 RVA: 0x00008CFA File Offset: 0x00006EFA
		public bool IsEmpty
		{
			get
			{
				return this._tail == null;
			}
		}

		/// <summary>Returns the object at the top of the stack without removing it.</summary>
		/// <returns>The object at the top of the stack.</returns>
		/// <exception cref="T:System.InvalidOperationException">The stack is empty.</exception>
		// Token: 0x0600033B RID: 827 RVA: 0x00008D05 File Offset: 0x00006F05
		public T Peek()
		{
			if (this.IsEmpty)
			{
				throw new InvalidOperationException(SR.InvalidEmptyOperation);
			}
			return this._head;
		}

		/// <summary>Gets a read-only reference to the element on the top of the stack.</summary>
		/// <returns>A read-only reference to the element on the top of the stack.</returns>
		/// <exception cref="T:System.InvalidOperationException">Thrown when the stack is empty.</exception>
		// Token: 0x0600033C RID: 828 RVA: 0x00008D20 File Offset: 0x00006F20
		public ref readonly T PeekRef()
		{
			if (this.IsEmpty)
			{
				throw new InvalidOperationException(SR.InvalidEmptyOperation);
			}
			return ref this._head;
		}

		/// <summary>Inserts an object at the top of the immutable stack and returns the new stack.</summary>
		/// <param name="value">The object to push onto the stack.</param>
		/// <returns>The new stack.</returns>
		// Token: 0x0600033D RID: 829 RVA: 0x00008D3B File Offset: 0x00006F3B
		public ImmutableStack<T> Push(T value)
		{
			return new ImmutableStack<T>(value, this);
		}

		// Token: 0x0600033E RID: 830 RVA: 0x00008D44 File Offset: 0x00006F44
		IImmutableStack<T> IImmutableStack<!0>.Push(T value)
		{
			return this.Push(value);
		}

		/// <summary>Removes the element at the top of the immutable stack and returns the stack after the removal.</summary>
		/// <returns>A stack; never <see langword="null" />.</returns>
		/// <exception cref="T:System.InvalidOperationException">The stack is empty.</exception>
		// Token: 0x0600033F RID: 831 RVA: 0x00008D4D File Offset: 0x00006F4D
		public ImmutableStack<T> Pop()
		{
			if (this.IsEmpty)
			{
				throw new InvalidOperationException(SR.InvalidEmptyOperation);
			}
			return this._tail;
		}

		/// <summary>Removes the specified element from the immutable stack and returns the stack after the removal.</summary>
		/// <param name="value">The value to remove from the stack.</param>
		/// <returns>A stack; never <see langword="null" />.</returns>
		// Token: 0x06000340 RID: 832 RVA: 0x00008D68 File Offset: 0x00006F68
		public ImmutableStack<T> Pop(out T value)
		{
			value = this.Peek();
			return this.Pop();
		}

		// Token: 0x06000341 RID: 833 RVA: 0x00008D7C File Offset: 0x00006F7C
		IImmutableStack<T> IImmutableStack<!0>.Pop()
		{
			return this.Pop();
		}

		/// <summary>Returns an enumerator that iterates through the immutable stack.</summary>
		/// <returns>An enumerator that can be used to iterate through the stack.</returns>
		// Token: 0x06000342 RID: 834 RVA: 0x00008D84 File Offset: 0x00006F84
		public ImmutableStack<T>.Enumerator GetEnumerator()
		{
			return new ImmutableStack<T>.Enumerator(this);
		}

		// Token: 0x06000343 RID: 835 RVA: 0x00008D8C File Offset: 0x00006F8C
		IEnumerator<T> IEnumerable<!0>.GetEnumerator()
		{
			if (!this.IsEmpty)
			{
				return new ImmutableStack<T>.EnumeratorObject(this);
			}
			return Enumerable.Empty<T>().GetEnumerator();
		}

		/// <summary>Returns an enumerator that iterates through a collection.</summary>
		/// <returns>An <see cref="T:System.Collections.IEnumerator" /> object that can be used to iterate through the collection.</returns>
		// Token: 0x06000344 RID: 836 RVA: 0x00008DB4 File Offset: 0x00006FB4
		IEnumerator IEnumerable.GetEnumerator()
		{
			return new ImmutableStack<T>.EnumeratorObject(this);
		}

		// Token: 0x06000345 RID: 837 RVA: 0x00008DBC File Offset: 0x00006FBC
		internal ImmutableStack<T> Reverse()
		{
			ImmutableStack<T> immutableStack = this.Clear();
			ImmutableStack<T> immutableStack2 = this;
			while (!immutableStack2.IsEmpty)
			{
				immutableStack = immutableStack.Push(immutableStack2.Peek());
				immutableStack2 = immutableStack2.Pop();
			}
			return immutableStack;
		}

		// Token: 0x04000032 RID: 50
		private static readonly ImmutableStack<T> s_EmptyField = new ImmutableStack<T>();

		// Token: 0x04000033 RID: 51
		private readonly T _head;

		// Token: 0x04000034 RID: 52
		private readonly ImmutableStack<T> _tail;

		/// <summary>Enumerates the contents of an immutable stack without allocating any memory.
		/// NuGet package: System.Collections.Immutable (about immutable collections and how to install)</summary>
		/// <typeparam name="T" />
		// Token: 0x0200006E RID: 110
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		public struct Enumerator
		{
			// Token: 0x06000619 RID: 1561 RVA: 0x00010768 File Offset: 0x0000E968
			internal Enumerator(ImmutableStack<T> stack)
			{
				Requires.NotNull<ImmutableStack<T>>(stack, "stack");
				this._originalStack = stack;
				this._remainingStack = null;
			}

			/// <summary>Gets the element at the current position of the enumerator.</summary>
			/// <returns>The element at the current position of the enumerator.</returns>
			// Token: 0x1700013C RID: 316
			// (get) Token: 0x0600061A RID: 1562 RVA: 0x00010783 File Offset: 0x0000E983
			public T Current
			{
				get
				{
					if (this._remainingStack == null || this._remainingStack.IsEmpty)
					{
						throw new InvalidOperationException();
					}
					return this._remainingStack.Peek();
				}
			}

			/// <summary>Advances the enumerator to the next element of the immutable stack.</summary>
			/// <returns>
			///   <see langword="true" /> if the enumerator was successfully advanced to the next element; <see langword="false" /> if the enumerator has passed the end of the stack.</returns>
			// Token: 0x0600061B RID: 1563 RVA: 0x000107AC File Offset: 0x0000E9AC
			public bool MoveNext()
			{
				if (this._remainingStack == null)
				{
					this._remainingStack = this._originalStack;
				}
				else if (!this._remainingStack.IsEmpty)
				{
					this._remainingStack = this._remainingStack.Pop();
				}
				return !this._remainingStack.IsEmpty;
			}

			// Token: 0x040000F0 RID: 240
			private readonly ImmutableStack<T> _originalStack;

			// Token: 0x040000F1 RID: 241
			private ImmutableStack<T> _remainingStack;
		}

		// Token: 0x0200006F RID: 111
		private class EnumeratorObject : IEnumerator<!0>, IDisposable, IEnumerator
		{
			// Token: 0x0600061C RID: 1564 RVA: 0x000107FB File Offset: 0x0000E9FB
			internal EnumeratorObject(ImmutableStack<T> stack)
			{
				Requires.NotNull<ImmutableStack<T>>(stack, "stack");
				this._originalStack = stack;
			}

			// Token: 0x1700013D RID: 317
			// (get) Token: 0x0600061D RID: 1565 RVA: 0x00010815 File Offset: 0x0000EA15
			public T Current
			{
				get
				{
					this.ThrowIfDisposed();
					if (this._remainingStack == null || this._remainingStack.IsEmpty)
					{
						throw new InvalidOperationException();
					}
					return this._remainingStack.Peek();
				}
			}

			// Token: 0x1700013E RID: 318
			// (get) Token: 0x0600061E RID: 1566 RVA: 0x00010843 File Offset: 0x0000EA43
			object IEnumerator.Current
			{
				get
				{
					return this.Current;
				}
			}

			// Token: 0x0600061F RID: 1567 RVA: 0x00010850 File Offset: 0x0000EA50
			public bool MoveNext()
			{
				this.ThrowIfDisposed();
				if (this._remainingStack == null)
				{
					this._remainingStack = this._originalStack;
				}
				else if (!this._remainingStack.IsEmpty)
				{
					this._remainingStack = this._remainingStack.Pop();
				}
				return !this._remainingStack.IsEmpty;
			}

			// Token: 0x06000620 RID: 1568 RVA: 0x000108A5 File Offset: 0x0000EAA5
			public void Reset()
			{
				this.ThrowIfDisposed();
				this._remainingStack = null;
			}

			// Token: 0x06000621 RID: 1569 RVA: 0x000108B4 File Offset: 0x0000EAB4
			public void Dispose()
			{
				this._disposed = true;
			}

			// Token: 0x06000622 RID: 1570 RVA: 0x000108BD File Offset: 0x0000EABD
			private void ThrowIfDisposed()
			{
				if (this._disposed)
				{
					Requires.FailObjectDisposed<ImmutableStack<T>.EnumeratorObject>(this);
				}
			}

			// Token: 0x040000F2 RID: 242
			private readonly ImmutableStack<T> _originalStack;

			// Token: 0x040000F3 RID: 243
			private ImmutableStack<T> _remainingStack;

			// Token: 0x040000F4 RID: 244
			private bool _disposed;
		}
	}
}
