using System;
using System.Runtime.InteropServices;

namespace OpenTK.Platform.Windows
{
	// Token: 0x0200008C RID: 140
	[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Auto)]
	internal class WindowsDisplayDevice
	{
		// Token: 0x06000839 RID: 2105 RVA: 0x0001AB08 File Offset: 0x00018D08
		internal WindowsDisplayDevice()
		{
			this.size = (int)((short)Marshal.SizeOf(this));
		}

		// Token: 0x04000366 RID: 870
		private readonly int size;

		// Token: 0x04000367 RID: 871
		[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 32)]
		internal string DeviceName;

		// Token: 0x04000368 RID: 872
		[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 128)]
		internal string DeviceString;

		// Token: 0x04000369 RID: 873
		internal DisplayDeviceStateFlags StateFlags;

		// Token: 0x0400036A RID: 874
		[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 128)]
		internal string DeviceID;

		// Token: 0x0400036B RID: 875
		[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 128)]
		internal string DeviceKey;
	}
}
