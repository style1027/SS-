using System;

namespace OpenTK.Platform.SDL2
{
	// Token: 0x020005E3 RID: 1507
	internal struct WindowEvent
	{
		// Token: 0x0400558C RID: 21900
		public EventType Type;

		// Token: 0x0400558D RID: 21901
		public uint Timestamp;

		// Token: 0x0400558E RID: 21902
		public uint WindowID;

		// Token: 0x0400558F RID: 21903
		public WindowEventID Event;

		// Token: 0x04005590 RID: 21904
		private byte padding1;

		// Token: 0x04005591 RID: 21905
		private byte padding2;

		// Token: 0x04005592 RID: 21906
		private byte padding3;

		// Token: 0x04005593 RID: 21907
		public int Data1;

		// Token: 0x04005594 RID: 21908
		public int Data2;
	}
}
