using System;
using System.Threading.Tasks;

namespace System.Collections.Generic
{
	/// <summary>Supports a simple asynchronous iteration over a generic collection.</summary>
	/// <typeparam name="T">The type of objects to enumerate.</typeparam>
	// Token: 0x02000006 RID: 6
	public interface IAsyncEnumerator<out T> : IAsyncDisposable
	{
		/// <summary>Advances the enumerator asynchronously to the next element of the collection.</summary>
		/// <returns>
		/// A <see cref="T:System.Threading.Tasks.ValueTask`1" /> that will complete with a result of <c>true</c> if the enumerator
		/// was successfully advanced to the next element, or <c>false</c> if the enumerator has passed the end
		/// of the collection.
		/// </returns>
		// Token: 0x06000005 RID: 5
		ValueTask<bool> MoveNextAsync();

		/// <summary>Gets the element in the collection at the current position of the enumerator.</summary>
		// Token: 0x17000001 RID: 1
		// (get) Token: 0x06000006 RID: 6
		T Current { get; }
	}
}
