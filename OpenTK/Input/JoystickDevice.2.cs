using System;

namespace OpenTK.Input
{
	// Token: 0x0200051E RID: 1310
	internal class JoystickDevice<TDetail> : JoystickDevice where TDetail : new()
	{
		// Token: 0x06003D98 RID: 15768 RVA: 0x000A1CFC File Offset: 0x0009FEFC
		internal JoystickDevice(int id, int axes, int buttons) : base(id, axes, buttons)
		{
		}

		// Token: 0x04004DC6 RID: 19910
		internal TDetail Details = (default(TDetail) == null) ? Activator.CreateInstance<TDetail>() : default(TDetail);
	}
}
