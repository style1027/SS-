using System;

namespace OpenTK.Platform.Linux
{
	// Token: 0x02000B88 RID: 2952
	internal struct JoystickEvent
	{
		// Token: 0x0400B8D1 RID: 47313
		public uint Time;

		// Token: 0x0400B8D2 RID: 47314
		public short Value;

		// Token: 0x0400B8D3 RID: 47315
		public JoystickEventType Type;

		// Token: 0x0400B8D4 RID: 47316
		public byte Number;
	}
}
