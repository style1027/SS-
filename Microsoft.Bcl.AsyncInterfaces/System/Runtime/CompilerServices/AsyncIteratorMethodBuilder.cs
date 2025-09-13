using System;
using System.Runtime.InteropServices;
using System.Threading;

namespace System.Runtime.CompilerServices
{
	/// <summary>Represents a builder for asynchronous iterators.</summary>
	// Token: 0x02000007 RID: 7
	[StructLayout(LayoutKind.Auto)]
	public struct AsyncIteratorMethodBuilder
	{
		/// <summary>Creates an instance of the <see cref="T:System.Runtime.CompilerServices.AsyncIteratorMethodBuilder" /> struct.</summary>
		/// <returns>The initialized instance.</returns>
		// Token: 0x06000007 RID: 7 RVA: 0x00002060 File Offset: 0x00000260
		public static AsyncIteratorMethodBuilder Create()
		{
			return new AsyncIteratorMethodBuilder
			{
				_methodBuilder = AsyncTaskMethodBuilder.Create()
			};
		}

		/// <summary>Invokes <see cref="M:System.Runtime.CompilerServices.IAsyncStateMachine.MoveNext" /> on the state machine while guarding the <see cref="T:System.Threading.ExecutionContext" />.</summary>
		/// <typeparam name="TStateMachine">The type of the state machine.</typeparam>
		/// <param name="stateMachine">The state machine instance, passed by reference.</param>
		// Token: 0x06000008 RID: 8 RVA: 0x00002082 File Offset: 0x00000282
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public void MoveNext<TStateMachine>(ref TStateMachine stateMachine) where TStateMachine : IAsyncStateMachine
		{
			this._methodBuilder.Start<TStateMachine>(ref stateMachine);
		}

		/// <summary>Schedules the state machine to proceed to the next action when the specified awaiter completes.</summary>
		/// <typeparam name="TAwaiter">The type of the awaiter.</typeparam>
		/// <typeparam name="TStateMachine">The type of the state machine.</typeparam>
		/// <param name="awaiter">The awaiter.</param>
		/// <param name="stateMachine">The state machine.</param>
		// Token: 0x06000009 RID: 9 RVA: 0x00002090 File Offset: 0x00000290
		public void AwaitOnCompleted<TAwaiter, TStateMachine>(ref TAwaiter awaiter, ref TStateMachine stateMachine) where TAwaiter : INotifyCompletion where TStateMachine : IAsyncStateMachine
		{
			this._methodBuilder.AwaitOnCompleted<TAwaiter, TStateMachine>(ref awaiter, ref stateMachine);
		}

		/// <summary>Schedules the state machine to proceed to the next action when the specified awaiter completes.</summary>
		/// <typeparam name="TAwaiter">The type of the awaiter.</typeparam>
		/// <typeparam name="TStateMachine">The type of the state machine.</typeparam>
		/// <param name="awaiter">The awaiter.</param>
		/// <param name="stateMachine">The state machine.</param>
		// Token: 0x0600000A RID: 10 RVA: 0x0000209F File Offset: 0x0000029F
		public void AwaitUnsafeOnCompleted<TAwaiter, TStateMachine>(ref TAwaiter awaiter, ref TStateMachine stateMachine) where TAwaiter : ICriticalNotifyCompletion where TStateMachine : IAsyncStateMachine
		{
			this._methodBuilder.AwaitUnsafeOnCompleted<TAwaiter, TStateMachine>(ref awaiter, ref stateMachine);
		}

		/// <summary>Marks iteration as being completed, whether successfully or otherwise.</summary>
		// Token: 0x0600000B RID: 11 RVA: 0x000020AE File Offset: 0x000002AE
		public void Complete()
		{
			this._methodBuilder.SetResult();
		}

		/// <summary>Gets an object that may be used to uniquely identify this builder to the debugger.</summary>
		// Token: 0x17000002 RID: 2
		// (get) Token: 0x0600000C RID: 12 RVA: 0x000020BB File Offset: 0x000002BB
		internal object ObjectIdForDebugger
		{
			get
			{
				object result;
				if ((result = this._id) == null)
				{
					result = (Interlocked.CompareExchange(ref this._id, new object(), null) ?? this._id);
				}
				return result;
			}
		}

		// Token: 0x04000001 RID: 1
		private AsyncTaskMethodBuilder _methodBuilder;

		// Token: 0x04000002 RID: 2
		private object _id;
	}
}
