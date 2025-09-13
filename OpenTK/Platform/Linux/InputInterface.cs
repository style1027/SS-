using System;
using System.Runtime.InteropServices;

namespace OpenTK.Platform.Linux
{
	// Token: 0x02000B97 RID: 2967
	[StructLayout(LayoutKind.Sequential)]
	internal class InputInterface
	{
		// Token: 0x06005C4D RID: 23629 RVA: 0x000FA094 File Offset: 0x000F8294
		public InputInterface(OpenRestrictedCallback open_restricted, CloseRestrictedCallback close_restricted)
		{
			if (open_restricted == null || close_restricted == null)
			{
				throw new ArgumentNullException();
			}
			this.open = Marshal.GetFunctionPointerForDelegate(open_restricted);
			this.close = Marshal.GetFunctionPointerForDelegate(close_restricted);
		}

		// Token: 0x0400B908 RID: 47368
		internal readonly IntPtr open;

		// Token: 0x0400B909 RID: 47369
		internal readonly IntPtr close;
	}
}
