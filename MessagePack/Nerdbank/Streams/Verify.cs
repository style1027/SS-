using System;
using System.Diagnostics;

namespace Nerdbank.Streams
{
	/// <summary>
	/// Common runtime checks that throw exceptions upon failure.
	/// </summary>
	// Token: 0x0200000A RID: 10
	internal static class Verify
	{
		/// <summary>
		/// Throws an <see cref="T:System.InvalidOperationException" /> if a condition is false.
		/// </summary>
		// Token: 0x0600002A RID: 42 RVA: 0x000026F7 File Offset: 0x000008F7
		[DebuggerStepThrough]
		internal static void Operation(bool condition, string message)
		{
			if (!condition)
			{
				throw new InvalidOperationException(message);
			}
		}
	}
}
