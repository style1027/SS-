using System;
using System.Collections.Generic;

namespace OpenTK.Input
{
	// Token: 0x02000515 RID: 1301
	[Obsolete]
	public interface IJoystickDriver
	{
		// Token: 0x17000281 RID: 641
		// (get) Token: 0x06003D58 RID: 15704
		IList<JoystickDevice> Joysticks { get; }
	}
}
