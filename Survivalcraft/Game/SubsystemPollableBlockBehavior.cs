using System;

namespace Game
{
	// Token: 0x020001F2 RID: 498
	public abstract class SubsystemPollableBlockBehavior : SubsystemBlockBehavior
	{
		// Token: 0x06000F13 RID: 3859
		public abstract void OnPoll(int value, int x, int y, int z, int pollPass);
	}
}
