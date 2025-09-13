using System;
using Engine;

namespace Game.Server.PlayerEvent
{
	// Token: 0x0200041F RID: 1055
	public interface IPlayerMoveHandle
	{
		// Token: 0x170005D9 RID: 1497
		// (get) Token: 0x06002482 RID: 9346
		byte FirstLevel { get; }

		// Token: 0x06002483 RID: 9347
		bool PlayerMoveEvent(ComponentPlayer componentPlayer, Vector3 position);
	}
}
