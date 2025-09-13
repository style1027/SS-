using System;

namespace System.Threading.Tasks.Sources
{
	// Token: 0x0200000E RID: 14
	internal static class ManualResetValueTaskSourceCoreShared
	{
		// Token: 0x06000024 RID: 36 RVA: 0x0000252E File Offset: 0x0000072E
		private static void CompletionSentinel(object _)
		{
			throw new InvalidOperationException();
		}

		// Token: 0x04000011 RID: 17
		internal static readonly Action<object> s_sentinel = new Action<object>(ManualResetValueTaskSourceCoreShared.CompletionSentinel);
	}
}
