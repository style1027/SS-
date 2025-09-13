using System;
using System.Threading.Tasks;

namespace System
{
	/// <summary>Provides a mechanism for releasing unmanaged resources asynchronously.</summary>
	// Token: 0x02000004 RID: 4
	public interface IAsyncDisposable
	{
		/// <summary>
		/// Performs application-defined tasks associated with freeing, releasing, or
		/// resetting unmanaged resources asynchronously.
		/// </summary>
		// Token: 0x06000003 RID: 3
		ValueTask DisposeAsync();
	}
}
