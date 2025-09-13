using System;

namespace OpenTK.Platform.Linux
{
	// Token: 0x02000B84 RID: 2948
	internal enum JoystickIoctlCode : uint
	{
		// Token: 0x0400B8B9 RID: 47289
		Version = 2147772929U,
		// Token: 0x0400B8BA RID: 47290
		Axes = 2147576337U,
		// Token: 0x0400B8BB RID: 47291
		Buttons,
		// Token: 0x0400B8BC RID: 47292
		Name128 = 2155899411U
	}
}
