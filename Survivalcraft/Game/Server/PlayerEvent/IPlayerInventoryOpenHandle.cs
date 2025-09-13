using System;
using Engine;

namespace Game.Server.PlayerEvent
{
	// Token: 0x02000421 RID: 1057
	public interface IPlayerInventoryOpenHandle
	{
		// Token: 0x170005DA RID: 1498
		// (get) Token: 0x06002488 RID: 9352
		byte FirstLevel { get; }

		// Token: 0x06002489 RID: 9353
		bool PlayerOpenInventoryEvent(PlayerData playerData, IInventory inventory);

		// Token: 0x0600248A RID: 9354
		bool PlayerOpenPointInventoryEvent(PlayerData playerData, Point3 point, IInventory inventory);
	}
}
