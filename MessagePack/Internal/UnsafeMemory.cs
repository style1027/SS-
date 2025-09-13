using System;

namespace MessagePack.Internal
{
	// Token: 0x0200005D RID: 93
	public static class UnsafeMemory
	{
		// Token: 0x04000176 RID: 374
		public static readonly bool Is32Bit = IntPtr.Size == 4;
	}
}
