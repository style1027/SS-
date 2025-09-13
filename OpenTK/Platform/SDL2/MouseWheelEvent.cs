using System;

namespace OpenTK.Platform.SDL2
{
	// Token: 0x020005D3 RID: 1491
	internal struct MouseWheelEvent
	{
		// Token: 0x04005555 RID: 21845
		public const uint TouchMouseID = 4294967295U;

		// Token: 0x04005556 RID: 21846
		public MouseWheelEvent.EventType Type;

		// Token: 0x04005557 RID: 21847
		public uint Timestamp;

		// Token: 0x04005558 RID: 21848
		public uint WindowID;

		// Token: 0x04005559 RID: 21849
		public uint Which;

		// Token: 0x0400555A RID: 21850
		public int X;

		// Token: 0x0400555B RID: 21851
		public int Y;

		// Token: 0x020005D4 RID: 1492
		public enum EventType : uint
		{
			// Token: 0x0400555D RID: 21853
			FingerDown = 1792U,
			// Token: 0x0400555E RID: 21854
			FingerUp,
			// Token: 0x0400555F RID: 21855
			FingerMotion,
			// Token: 0x04005560 RID: 21856
			DollarGesture = 2048U,
			// Token: 0x04005561 RID: 21857
			DollarRecord,
			// Token: 0x04005562 RID: 21858
			MultiGesture
		}
	}
}
