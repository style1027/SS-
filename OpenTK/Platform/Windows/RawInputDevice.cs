using System;

namespace OpenTK.Platform.Windows
{
	// Token: 0x02000092 RID: 146
	internal struct RawInputDevice
	{
		// Token: 0x0600083C RID: 2108 RVA: 0x0001AB70 File Offset: 0x00018D70
		public override string ToString()
		{
			return string.Format("{0}/{1}, flags: {2}, window: {3}", new object[]
			{
				this.UsagePage,
				this.Usage,
				this.Flags,
				this.Target
			});
		}

		// Token: 0x040003A0 RID: 928
		internal short UsagePage;

		// Token: 0x040003A1 RID: 929
		internal short Usage;

		// Token: 0x040003A2 RID: 930
		internal RawInputDeviceFlags Flags;

		// Token: 0x040003A3 RID: 931
		internal IntPtr Target;
	}
}
