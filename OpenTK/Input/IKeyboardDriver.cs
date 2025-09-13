using System;
using System.Collections.Generic;

namespace OpenTK.Input
{
	// Token: 0x02000517 RID: 1303
	[Obsolete]
	public interface IKeyboardDriver
	{
		// Token: 0x17000283 RID: 643
		// (get) Token: 0x06003D5A RID: 15706
		IList<KeyboardDevice> Keyboard { get; }
	}
}
