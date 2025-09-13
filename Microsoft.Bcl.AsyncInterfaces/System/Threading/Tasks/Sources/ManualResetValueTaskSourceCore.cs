using System;
using System.Runtime.ExceptionServices;
using System.Runtime.InteropServices;

namespace System.Threading.Tasks.Sources
{
	/// <summary>Provides the core logic for implementing a manual-reset <see cref="T:System.Threading.Tasks.Sources.IValueTaskSource" /> or <see cref="T:System.Threading.Tasks.Sources.IValueTaskSource`1" />.</summary>
	/// <typeparam name="TResult"></typeparam>
	// Token: 0x0200000D RID: 13
	[StructLayout(LayoutKind.Auto)]
	public struct ManualResetValueTaskSourceCore<TResult>
	{
		/// <summary>Gets or sets whether to force continuations to run asynchronously.</summary>
		/// <remarks>Continuations may run asynchronously if this is false, but they'll never run synchronously if this is true.</remarks>
		// Token: 0x17000003 RID: 3
		// (get) Token: 0x06000018 RID: 24 RVA: 0x000021B7 File Offset: 0x000003B7
		// (set) Token: 0x06000019 RID: 25 RVA: 0x000021BF File Offset: 0x000003BF
		public bool RunContinuationsAsynchronously { readonly get; set; }

		/// <summary>Resets to prepare for the next operation.</summary>
		// Token: 0x0600001A RID: 26 RVA: 0x000021C8 File Offset: 0x000003C8
		public void Reset()
		{
			this._version += 1;
			this._completed = false;
			this._result = default(TResult);
			this._error = null;
			this._executionContext = null;
			this._capturedContext = null;
			this._continuation = null;
			this._continuationState = null;
		}

		/// <summary>Completes with a successful result.</summary>
		/// <param name="result">The result.</param>
		// Token: 0x0600001B RID: 27 RVA: 0x0000221A File Offset: 0x0000041A
		public void SetResult(TResult result)
		{
			this._result = result;
			this.SignalCompletion();
		}

		/// <summary>Complets with an error.</summary>
		/// <param name="error"></param>
		// Token: 0x0600001C RID: 28 RVA: 0x00002229 File Offset: 0x00000429
		public void SetException(Exception error)
		{
			this._error = ExceptionDispatchInfo.Capture(error);
			this.SignalCompletion();
		}

		/// <summary>Gets the operation version.</summary>
		// Token: 0x17000004 RID: 4
		// (get) Token: 0x0600001D RID: 29 RVA: 0x0000223D File Offset: 0x0000043D
		public short Version
		{
			get
			{
				return this._version;
			}
		}

		/// <summary>Gets the status of the operation.</summary>
		/// <param name="token">Opaque value that was provided to the <see cref="T:System.Threading.Tasks.ValueTask" />'s constructor.</param>
		// Token: 0x0600001E RID: 30 RVA: 0x00002245 File Offset: 0x00000445
		public ValueTaskSourceStatus GetStatus(short token)
		{
			this.ValidateToken(token);
			if (this._continuation == null || !this._completed)
			{
				return ValueTaskSourceStatus.Pending;
			}
			if (this._error == null)
			{
				return ValueTaskSourceStatus.Succeeded;
			}
			if (!(this._error.SourceException is OperationCanceledException))
			{
				return ValueTaskSourceStatus.Faulted;
			}
			return ValueTaskSourceStatus.Canceled;
		}

		/// <summary>Gets the result of the operation.</summary>
		/// <param name="token">Opaque value that was provided to the <see cref="T:System.Threading.Tasks.ValueTask" />'s constructor.</param>
		// Token: 0x0600001F RID: 31 RVA: 0x0000227F File Offset: 0x0000047F
		public TResult GetResult(short token)
		{
			this.ValidateToken(token);
			if (!this._completed)
			{
				throw new InvalidOperationException();
			}
			ExceptionDispatchInfo error = this._error;
			if (error != null)
			{
				error.Throw();
			}
			return this._result;
		}

		/// <summary>Schedules the continuation action for this operation.</summary>
		/// <param name="continuation">The continuation to invoke when the operation has completed.</param>
		/// <param name="state">The state object to pass to <paramref name="continuation" /> when it's invoked.</param>
		/// <param name="token">Opaque value that was provided to the <see cref="T:System.Threading.Tasks.ValueTask" />'s constructor.</param>
		/// <param name="flags">The flags describing the behavior of the continuation.</param>
		// Token: 0x06000020 RID: 32 RVA: 0x000022B0 File Offset: 0x000004B0
		public void OnCompleted(Action<object> continuation, object state, short token, ValueTaskSourceOnCompletedFlags flags)
		{
			if (continuation == null)
			{
				throw new ArgumentNullException("continuation");
			}
			this.ValidateToken(token);
			if ((flags & ValueTaskSourceOnCompletedFlags.FlowExecutionContext) != ValueTaskSourceOnCompletedFlags.None)
			{
				this._executionContext = ExecutionContext.Capture();
			}
			if ((flags & ValueTaskSourceOnCompletedFlags.UseSchedulingContext) != ValueTaskSourceOnCompletedFlags.None)
			{
				SynchronizationContext synchronizationContext = SynchronizationContext.Current;
				if (synchronizationContext != null && synchronizationContext.GetType() != typeof(SynchronizationContext))
				{
					this._capturedContext = synchronizationContext;
				}
				else
				{
					TaskScheduler taskScheduler = TaskScheduler.Current;
					if (taskScheduler != TaskScheduler.Default)
					{
						this._capturedContext = taskScheduler;
					}
				}
			}
			object obj = this._continuation;
			if (obj == null)
			{
				this._continuationState = state;
				obj = Interlocked.CompareExchange<Action<object>>(ref this._continuation, continuation, null);
			}
			if (obj != null)
			{
				if (obj != ManualResetValueTaskSourceCoreShared.s_sentinel)
				{
					throw new InvalidOperationException();
				}
				object capturedContext = this._capturedContext;
				if (capturedContext == null)
				{
					Task.Factory.StartNew(continuation, state, CancellationToken.None, TaskCreationOptions.DenyChildAttach, TaskScheduler.Default);
					return;
				}
				SynchronizationContext synchronizationContext2 = capturedContext as SynchronizationContext;
				if (synchronizationContext2 != null)
				{
					synchronizationContext2.Post(delegate(object s)
					{
						Tuple<Action<object>, object> tuple = (Tuple<Action<object>, object>)s;
						tuple.Item1(tuple.Item2);
					}, Tuple.Create<Action<object>, object>(continuation, state));
					return;
				}
				TaskScheduler taskScheduler2 = capturedContext as TaskScheduler;
				if (taskScheduler2 == null)
				{
					return;
				}
				Task.Factory.StartNew(continuation, state, CancellationToken.None, TaskCreationOptions.DenyChildAttach, taskScheduler2);
			}
		}

		/// <summary>Ensures that the specified token matches the current version.</summary>
		/// <param name="token">The token supplied by <see cref="T:System.Threading.Tasks.ValueTask" />.</param>
		// Token: 0x06000021 RID: 33 RVA: 0x000023DA File Offset: 0x000005DA
		private void ValidateToken(short token)
		{
			if (token != this._version)
			{
				throw new InvalidOperationException();
			}
		}

		/// <summary>Signals that the operation has completed.  Invoked after the result or error has been set.</summary>
		// Token: 0x06000022 RID: 34 RVA: 0x000023EC File Offset: 0x000005EC
		private void SignalCompletion()
		{
			if (this._completed)
			{
				throw new InvalidOperationException();
			}
			this._completed = true;
			if (this._continuation != null || Interlocked.CompareExchange<Action<object>>(ref this._continuation, ManualResetValueTaskSourceCoreShared.s_sentinel, null) != null)
			{
				if (this._executionContext != null)
				{
					ExecutionContext.Run(this._executionContext, delegate(object s)
					{
						((ManualResetValueTaskSourceCore<TResult>)s).InvokeContinuation();
					}, this);
					return;
				}
				this.InvokeContinuation();
			}
		}

		/// <summary>
		/// Invokes the continuation with the appropriate captured context / scheduler.
		/// This assumes that if <see cref="F:System.Threading.Tasks.Sources.ManualResetValueTaskSourceCore`1._executionContext" /> is not null we're already
		/// running within that <see cref="T:System.Threading.ExecutionContext" />.
		/// </summary>
		// Token: 0x06000023 RID: 35 RVA: 0x00002470 File Offset: 0x00000670
		private void InvokeContinuation()
		{
			object capturedContext = this._capturedContext;
			if (capturedContext != null)
			{
				SynchronizationContext synchronizationContext = capturedContext as SynchronizationContext;
				if (synchronizationContext != null)
				{
					synchronizationContext.Post(delegate(object s)
					{
						Tuple<Action<object>, object> tuple = (Tuple<Action<object>, object>)s;
						tuple.Item1(tuple.Item2);
					}, Tuple.Create<Action<object>, object>(this._continuation, this._continuationState));
					return;
				}
				TaskScheduler taskScheduler = capturedContext as TaskScheduler;
				if (taskScheduler == null)
				{
					return;
				}
				Task.Factory.StartNew(this._continuation, this._continuationState, CancellationToken.None, TaskCreationOptions.DenyChildAttach, taskScheduler);
				return;
			}
			else
			{
				if (this.RunContinuationsAsynchronously)
				{
					Task.Factory.StartNew(this._continuation, this._continuationState, CancellationToken.None, TaskCreationOptions.DenyChildAttach, TaskScheduler.Default);
					return;
				}
				this._continuation(this._continuationState);
				return;
			}
		}

		/// <summary>
		/// The callback to invoke when the operation completes if <see cref="M:System.Threading.Tasks.Sources.ManualResetValueTaskSourceCore`1.OnCompleted(System.Action{System.Object},System.Object,System.Int16,System.Threading.Tasks.Sources.ValueTaskSourceOnCompletedFlags)" /> was called before the operation completed,
		/// or <see cref="F:System.Threading.Tasks.Sources.ManualResetValueTaskSourceCoreShared.s_sentinel" /> if the operation completed before a callback was supplied,
		/// or null if a callback hasn't yet been provided and the operation hasn't yet completed.
		/// </summary>
		// Token: 0x04000008 RID: 8
		private Action<object> _continuation;

		/// <summary>State to pass to <see cref="F:System.Threading.Tasks.Sources.ManualResetValueTaskSourceCore`1._continuation" />.</summary>
		// Token: 0x04000009 RID: 9
		private object _continuationState;

		/// <summary><see cref="T:System.Threading.ExecutionContext" /> to flow to the callback, or null if no flowing is required.</summary>
		// Token: 0x0400000A RID: 10
		private ExecutionContext _executionContext;

		/// <summary>
		/// A "captured" <see cref="T:System.Threading.SynchronizationContext" /> or <see cref="T:System.Threading.Tasks.TaskScheduler" /> with which to invoke the callback,
		/// or null if no special context is required.
		/// </summary>
		// Token: 0x0400000B RID: 11
		private object _capturedContext;

		/// <summary>Whether the current operation has completed.</summary>
		// Token: 0x0400000C RID: 12
		private bool _completed;

		/// <summary>The result with which the operation succeeded, or the default value if it hasn't yet completed or failed.</summary>
		// Token: 0x0400000D RID: 13
		private TResult _result;

		/// <summary>The exception with which the operation failed, or null if it hasn't yet completed or completed successfully.</summary>
		// Token: 0x0400000E RID: 14
		private ExceptionDispatchInfo _error;

		/// <summary>The current version of this value, used to help prevent misuse.</summary>
		// Token: 0x0400000F RID: 15
		private short _version;
	}
}
