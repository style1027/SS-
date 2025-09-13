using System;

namespace OpenTK.Platform.SDL2
{
	// Token: 0x020005C9 RID: 1481
	internal struct JoyBallEvent
	{
		// Token: 0x0400551A RID: 21786
		public EventType Type;

		// Token: 0x0400551B RID: 21787
		public uint Timestamp;

		// Token: 0x0400551C RID: 21788
		public int Which;

		// Token: 0x0400551D RID: 21789
		public byte Ball;

		// Token: 0x0400551E RID: 21790
		private byte padding1;

		// Token: 0x0400551F RID: 21791
		private byte padding2;

		// Token: 0x04005520 RID: 21792
		private byte padding3;

		// Token: 0x04005521 RID: 21793
		public short Xrel;

		// Token: 0x04005522 RID: 21794
		public short Yrel;
	}
}
