using System;
using OpenTK.Input;

namespace OpenTK.Platform.Linux
{
	// Token: 0x02000B7D RID: 2941
	internal struct LinuxJoyDetails
	{
		// Token: 0x0400B89D RID: 47261
		public Guid Guid;

		// Token: 0x0400B89E RID: 47262
		public int FileDescriptor;

		// Token: 0x0400B89F RID: 47263
		public JoystickState State;
	}
}
