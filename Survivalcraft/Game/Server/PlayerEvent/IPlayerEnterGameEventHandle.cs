using System;

namespace Game.Server.PlayerEvent
{
	// Token: 0x02000417 RID: 1047
	public interface IPlayerEnterGameEventHandle
	{
		// Token: 0x170005D5 RID: 1493
		// (get) Token: 0x06002460 RID: 9312
		byte FirstLevel { get; }

		// Token: 0x06002461 RID: 9313
		void PlayerEnter(PlayerData playerData);

		// Token: 0x06002462 RID: 9314
		void PlayerLeave(PlayerData playerData);
	}
}
