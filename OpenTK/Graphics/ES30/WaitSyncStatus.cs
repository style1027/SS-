using System;

namespace OpenTK.Graphics.ES30
{
	// Token: 0x020008CB RID: 2251
	public enum WaitSyncStatus
	{
		// Token: 0x04008F3A RID: 36666
		AlreadySignaled = 37146,
		// Token: 0x04008F3B RID: 36667
		AlreadySignaledApple = 37146,
		// Token: 0x04008F3C RID: 36668
		TimeoutExpired,
		// Token: 0x04008F3D RID: 36669
		TimeoutExpiredApple = 37147,
		// Token: 0x04008F3E RID: 36670
		ConditionSatisfied,
		// Token: 0x04008F3F RID: 36671
		ConditionSatisfiedApple = 37148,
		// Token: 0x04008F40 RID: 36672
		WaitFailed,
		// Token: 0x04008F41 RID: 36673
		WaitFailedApple = 37149
	}
}
