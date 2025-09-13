using System;

namespace Engine.Input
{
	// Token: 0x02000115 RID: 277
	public struct TouchLocation
	{
		// Token: 0x0400046B RID: 1131
		public int Id;

		// Token: 0x0400046C RID: 1132
		public Vector2 Position;

		// Token: 0x0400046D RID: 1133
		public TouchLocationState State;

		// Token: 0x0400046E RID: 1134
		internal bool ReleaseQueued;
	}
}
