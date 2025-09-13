using System;

namespace OpenTK.Platform.Dummy
{
	// Token: 0x0200006A RID: 106
	internal class DummyWindowInfo : IWindowInfo, IDisposable
	{
		// Token: 0x06000706 RID: 1798 RVA: 0x00018260 File Offset: 0x00016460
		public void Dispose()
		{
		}

		// Token: 0x17000165 RID: 357
		// (get) Token: 0x06000707 RID: 1799 RVA: 0x00018264 File Offset: 0x00016464
		public IntPtr Handle
		{
			get
			{
				return IntPtr.Zero;
			}
		}
	}
}
