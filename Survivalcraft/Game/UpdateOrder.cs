using System;

namespace Game
{
	// Token: 0x0200037F RID: 895
	public enum UpdateOrder
	{
		// Token: 0x04001552 RID: 5458
		Reset = -100,
		// Token: 0x04001553 RID: 5459
		SubsystemPlayers = -20,
		// Token: 0x04001554 RID: 5460
		Input = -10,
		// Token: 0x04001555 RID: 5461
		Default = 0,
		// Token: 0x04001556 RID: 5462
		Locomotion,
		// Token: 0x04001557 RID: 5463
		Body,
		// Token: 0x04001558 RID: 5464
		CreatureModels = 10,
		// Token: 0x04001559 RID: 5465
		FirstPersonModels = 20,
		// Token: 0x0400155A RID: 5466
		BlocksScanner = 99,
		// Token: 0x0400155B RID: 5467
		Terrain,
		// Token: 0x0400155C RID: 5468
		Views = 200,
		// Token: 0x0400155D RID: 5469
		BlockHighlight
	}
}
