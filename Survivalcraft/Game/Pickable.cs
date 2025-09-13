using System;
using Engine;

namespace Game
{
	// Token: 0x0200031D RID: 797
	public class Pickable : WorldItem
	{
		// Token: 0x04001221 RID: 4641
		public int Count;

		// Token: 0x04001222 RID: 4642
		public Vector3? FlyToPosition;

		// Token: 0x04001223 RID: 4643
		public Matrix? StuckMatrix;

		// Token: 0x04001224 RID: 4644
		public bool SplashGenerated = true;

		// Token: 0x04001225 RID: 4645
		public bool PlayPickupSound;

		// Token: 0x04001226 RID: 4646
		public ushort Id;

		// Token: 0x04001227 RID: 4647
		public Vector3? LastPosition;

		// Token: 0x04001228 RID: 4648
		public byte? GetPickPlayer;

		// Token: 0x04001229 RID: 4649
		public Vector3 PostionFix;

		// Token: 0x0400122A RID: 4650
		public bool PlaySound;

		// Token: 0x0400122B RID: 4651
		public float distance;

		// Token: 0x0400122C RID: 4652
		public bool Net_ToRemove;
	}
}
