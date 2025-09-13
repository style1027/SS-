using System;

namespace System.Runtime.CompilerServices
{
	/// <summary>Indicates whether a method is an asynchronous iterator.</summary>
	// Token: 0x02000008 RID: 8
	[AttributeUsage(AttributeTargets.Method, Inherited = false, AllowMultiple = false)]
	public sealed class AsyncIteratorStateMachineAttribute : StateMachineAttribute
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Runtime.CompilerServices.AsyncIteratorStateMachineAttribute" /> class.</summary>
		/// <param name="stateMachineType">The type object for the underlying state machine type that's used to implement a state machine method.</param>
		// Token: 0x0600000D RID: 13 RVA: 0x000020E2 File Offset: 0x000002E2
		public AsyncIteratorStateMachineAttribute(Type stateMachineType) : base(stateMachineType)
		{
		}
	}
}
