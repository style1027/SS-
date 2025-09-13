using System;

namespace OpenTK.Platform.SDL2
{
	// Token: 0x020005D0 RID: 1488
	internal struct Keysym
	{
		// Token: 0x0400553E RID: 21822
		public Scancode Scancode;

		// Token: 0x0400553F RID: 21823
		public Keycode Sym;

		// Token: 0x04005540 RID: 21824
		public Keymod Mod;

		// Token: 0x04005541 RID: 21825
		[Obsolete]
		public uint Unicode;
	}
}
