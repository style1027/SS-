using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace System.Threading.Tasks
{
	/// <summary>Provides a set of static methods for configuring <see cref="T:System.Threading.Tasks.Task" />-related behaviors on asynchronous enumerables and disposables.</summary>
	// Token: 0x0200000C RID: 12
	public static class TaskAsyncEnumerableExtensions
	{
		/// <summary>Configures how awaits on the tasks returned from an async disposable will be performed.</summary>
		/// <param name="source">The source async disposable.</param>
		/// <param name="continueOnCapturedContext">Whether to capture and marshal back to the current context.</param>
		/// <returns>The configured async disposable.</returns>
		// Token: 0x06000015 RID: 21 RVA: 0x00002187 File Offset: 0x00000387
		public static ConfiguredAsyncDisposable ConfigureAwait(this IAsyncDisposable source, bool continueOnCapturedContext)
		{
			return new ConfiguredAsyncDisposable(source, continueOnCapturedContext);
		}

		/// <summary>Configures how awaits on the tasks returned from an async iteration will be performed.</summary>
		/// <typeparam name="T">The type of the objects being iterated.</typeparam>
		/// <param name="source">The source enumerable being iterated.</param>
		/// <param name="continueOnCapturedContext">Whether to capture and marshal back to the current context.</param>
		/// <returns>The configured enumerable.</returns>
		// Token: 0x06000016 RID: 22 RVA: 0x00002190 File Offset: 0x00000390
		public static ConfiguredCancelableAsyncEnumerable<T> ConfigureAwait<T>(this IAsyncEnumerable<T> source, bool continueOnCapturedContext)
		{
			return new ConfiguredCancelableAsyncEnumerable<T>(source, continueOnCapturedContext, default(CancellationToken));
		}

		/// <summary>Sets the <see cref="T:System.Threading.CancellationToken" /> to be passed to <see cref="M:System.Collections.Generic.IAsyncEnumerable`1.GetAsyncEnumerator(System.Threading.CancellationToken)" /> when iterating.</summary>
		/// <typeparam name="T">The type of the objects being iterated.</typeparam>
		/// <param name="source">The source enumerable being iterated.</param>
		/// <param name="cancellationToken">The <see cref="T:System.Threading.CancellationToken" /> to use.</param>
		/// <returns>The configured enumerable.</returns>
		// Token: 0x06000017 RID: 23 RVA: 0x000021AD File Offset: 0x000003AD
		public static ConfiguredCancelableAsyncEnumerable<T> WithCancellation<T>(this IAsyncEnumerable<T> source, CancellationToken cancellationToken)
		{
			return new ConfiguredCancelableAsyncEnumerable<T>(source, true, cancellationToken);
		}
	}
}
