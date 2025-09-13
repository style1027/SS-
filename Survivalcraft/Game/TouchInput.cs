using System;
using Engine;

namespace Game
{
	// Token: 0x02000377 RID: 887
	public struct TouchInput
	{
		// Token: 0x04001537 RID: 5431
		public TouchInputType InputType;

		// Token: 0x04001538 RID: 5432
		public Vector2 Position;

		// Token: 0x04001539 RID: 5433
		public Vector2 Move;

		// Token: 0x0400153A RID: 5434
		public Vector2 TotalMove;

		// Token: 0x0400153B RID: 5435
		public Vector2 TotalMoveLimited;

		// Token: 0x0400153C RID: 5436
		public float Duration;

		// Token: 0x0400153D RID: 5437
		public int DurationFrames;
	}
}
