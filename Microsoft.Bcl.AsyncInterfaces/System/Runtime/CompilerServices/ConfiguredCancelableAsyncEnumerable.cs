using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Threading;

namespace System.Runtime.CompilerServices
{
	/// <summary>Provides an awaitable async enumerable that enables cancelable iteration and configured awaits.</summary>
	// Token: 0x0200000A RID: 10
	[StructLayout(LayoutKind.Auto)]
	public readonly struct ConfiguredCancelableAsyncEnumerable<T>
	{
		// Token: 0x06000010 RID: 16 RVA: 0x00002122 File Offset: 0x00000322
		internal ConfiguredCancelableAsyncEnumerable(IAsyncEnumerable<T> enumerable, bool continueOnCapturedContext, CancellationToken cancellationToken)
		{
			this._enumerable = enumerable;
			this._continueOnCapturedContext = continueOnCapturedContext;
			this._cancellationToken = cancellationToken;
		}

		/// <summary>Configures how awaits on the tasks returned from an async iteration will be performed.</summary>
		/// <param name="continueOnCapturedContext">Whether to capture and marshal back to the current context.</param>
		/// <returns>The configured enumerable.</returns>
		/// <remarks>This will replace any previous value set by <see cref="M:System.Runtime.CompilerServices.ConfiguredCancelableAsyncEnumerable`1.ConfigureAwait(System.Boolean)" /> for this iteration.</remarks>
		// Token: 0x06000011 RID: 17 RVA: 0x00002139 File Offset: 0x00000339
		public ConfiguredCancelableAsyncEnumerable<T> ConfigureAwait(bool continueOnCapturedContext)
		{
			return new ConfiguredCancelableAsyncEnumerable<T>(this._enumerable, continueOnCapturedContext, this._cancellationToken);
		}

		/// <summary>Sets the <see cref="T:System.Threading.CancellationToken" /> to be passed to <see cref="M:System.Collections.Generic.IAsyncEnumerable`1.GetAsyncEnumerator(System.Threading.CancellationToken)" /> when iterating.</summary>
		/// <param name="cancellationToken">The <see cref="T:System.Threading.CancellationToken" /> to use.</param>
		/// <returns>The configured enumerable.</returns>
		/// <remarks>This will replace any previous <see cref="T:System.Threading.CancellationToken" /> set by <see cref="M:System.Runtime.CompilerServices.ConfiguredCancelableAsyncEnumerable`1.WithCancellation(System.Threading.CancellationToken)" /> for this iteration.</remarks>
		// Token: 0x06000012 RID: 18 RVA: 0x0000214D File Offset: 0x0000034D
		public ConfiguredCancelableAsyncEnumerable<T> WithCancellation(CancellationToken cancellationToken)
		{
			return new ConfiguredCancelableAsyncEnumerable<T>(this._enumerable, this._continueOnCapturedContext, cancellationToken);
		}

		// Token: 0x06000013 RID: 19 RVA: 0x00002161 File Offset: 0x00000361
		public ConfiguredCancelableAsyncEnumerable<T>.Enumerator GetAsyncEnumerator()
		{
			return new ConfiguredCancelableAsyncEnumerable<T>.Enumerator(this._enumerable.GetAsyncEnumerator(this._cancellationToken), this._continueOnCapturedContext);
		}

		// Token: 0x04000005 RID: 5
		private readonly IAsyncEnumerable<T> _enumerable;

		// Token: 0x04000006 RID: 6
		private readonly CancellationToken _cancellationToken;

		// Token: 0x04000007 RID: 7
		private readonly bool _continueOnCapturedContext;

		/// <summary>Provides an awaitable async enumerator that enables cancelable iteration and configured awaits.</summary>
		// Token: 0x0200000F RID: 15
		[StructLayout(LayoutKind.Auto)]
		public readonly struct Enumerator
		{
			// Token: 0x06000026 RID: 38 RVA: 0x00002548 File Offset: 0x00000748
			internal Enumerator(IAsyncEnumerator<T> enumerator, bool continueOnCapturedContext)
			{
				this._enumerator = enumerator;
				this._continueOnCapturedContext = continueOnCapturedContext;
			}

			/// <summary>Advances the enumerator asynchronously to the next element of the collection.</summary>
			/// <returns>
			/// A <see cref="T:System.Runtime.CompilerServices.ConfiguredValueTaskAwaitable`1" /> that will complete with a result of <c>true</c>
			/// if the enumerator was successfully advanced to the next element, or <c>false</c> if the enumerator has
			/// passed the end of the collection.
			/// </returns>
			// Token: 0x06000027 RID: 39 RVA: 0x00002558 File Offset: 0x00000758
			public ConfiguredValueTaskAwaitable<bool> MoveNextAsync()
			{
				return this._enumerator.MoveNextAsync().ConfigureAwait(this._continueOnCapturedContext);
			}

			/// <summary>Gets the element in the collection at the current position of the enumerator.</summary>
			// Token: 0x17000005 RID: 5
			// (get) Token: 0x06000028 RID: 40 RVA: 0x0000257E File Offset: 0x0000077E
			public T Current
			{
				get
				{
					return this._enumerator.Current;
				}
			}

			/// <summary>
			/// Performs application-defined tasks associated with freeing, releasing, or
			/// resetting unmanaged resources asynchronously.
			/// </summary>
			// Token: 0x06000029 RID: 41 RVA: 0x0000258C File Offset: 0x0000078C
			public ConfiguredValueTaskAwaitable DisposeAsync()
			{
				return this._enumerator.DisposeAsync().ConfigureAwait(this._continueOnCapturedContext);
			}

			// Token: 0x04000012 RID: 18
			private readonly IAsyncEnumerator<T> _enumerator;

			// Token: 0x04000013 RID: 19
			private readonly bool _continueOnCapturedContext;
		}
	}
}
