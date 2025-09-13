using System;

namespace OpenTK.Platform.Windows
{
	// Token: 0x020000A6 RID: 166
	internal struct BroadcastDeviceInterface
	{
		// Token: 0x040003F7 RID: 1015
		public int Size;

		// Token: 0x040003F8 RID: 1016
		public DeviceBroadcastType DeviceType;

		// Token: 0x040003F9 RID: 1017
		private int dbcc_reserved;

		// Token: 0x040003FA RID: 1018
		public Guid ClassGuid;

		// Token: 0x040003FB RID: 1019
		public char dbcc_name;
	}
}
