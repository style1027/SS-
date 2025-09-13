using System;

namespace OpenTK.Graphics.OpenGL4
{
	// Token: 0x0200064C RID: 1612
	public enum ArbSync
	{
		// Token: 0x0400624D RID: 25165
		SyncFlushCommandsBit = 1,
		// Token: 0x0400624E RID: 25166
		MaxServerWaitTimeout = 37137,
		// Token: 0x0400624F RID: 25167
		ObjectType,
		// Token: 0x04006250 RID: 25168
		SyncCondition,
		// Token: 0x04006251 RID: 25169
		SyncStatus,
		// Token: 0x04006252 RID: 25170
		SyncFlags,
		// Token: 0x04006253 RID: 25171
		SyncFence,
		// Token: 0x04006254 RID: 25172
		SyncGpuCommandsComplete,
		// Token: 0x04006255 RID: 25173
		Unsignaled,
		// Token: 0x04006256 RID: 25174
		Signaled,
		// Token: 0x04006257 RID: 25175
		AlreadySignaled,
		// Token: 0x04006258 RID: 25176
		TimeoutExpired,
		// Token: 0x04006259 RID: 25177
		ConditionSatisfied,
		// Token: 0x0400625A RID: 25178
		WaitFailed,
		// Token: 0x0400625B RID: 25179
		TimeoutIgnored = -1
	}
}
