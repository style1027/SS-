using System;
using System.Threading;

namespace System.Collections.Generic
{
	/// <summary>Exposes an enumerator that provides asynchronous iteration over values of a specified type.</summary>
	/// <typeparam name="T">The type of values to enumerate.</typeparam>
	// Token: 0x02000005 RID: 5
	public interface IAsyncEnumerable<out T>
	{
		/// <summary>Returns an enumerator that iterates asynchronously through the collection.</summary>
		/// <param name="cancellationToken">A <see cref="T:System.Threading.CancellationToken" /> that may be used to cancel the asynchronous iteration.</param>
		/// <returns>An enumerator that can be used to iterate asynchronously through the collection.</returns>
		// Token: 0x06000004 RID: 4
		IAsyncEnumerator<T> GetAsyncEnumerator(CancellationToken cancellationToken = default(CancellationToken));
	}
}
