using System;

namespace Game.Server.PlayerEvent
{
	// Token: 0x0200041B RID: 1051
	public interface IPlayerIntoPlayingHandle
	{
		// Token: 0x170005D7 RID: 1495
		// (get) Token: 0x06002470 RID: 9328
		byte FirstLevel { get; }

		// Token: 0x06002471 RID: 9329
		void PlayerIntoPlayingEvent(ComponentPlayer componentPlayer);
	}
}
