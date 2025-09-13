using System;

namespace OpenTK.Input
{
	// Token: 0x02000512 RID: 1298
	public interface IInputDevice
	{
		// Token: 0x17000272 RID: 626
		// (get) Token: 0x06003D31 RID: 15665
		string Description { get; }

		// Token: 0x17000273 RID: 627
		// (get) Token: 0x06003D32 RID: 15666
		InputDeviceType DeviceType { get; }
	}
}
