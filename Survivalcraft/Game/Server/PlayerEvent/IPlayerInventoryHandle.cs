using System;
using Engine;

namespace Game.Server.PlayerEvent
{
	// Token: 0x0200041D RID: 1053
	public interface IPlayerInventoryHandle
	{
		// Token: 0x170005D8 RID: 1496
		// (get) Token: 0x06002476 RID: 9334
		byte FirstLevel { get; }

		// Token: 0x06002477 RID: 9335
		bool PlayerDrop(ComponentPlayer componentPlayer);

		// Token: 0x06002478 RID: 9336
		bool PlayerDrapDrop(ComponentPlayer componentPlayer, Vector3 worldPos, InventoryDragData inventoryDragData, int count);

		// Token: 0x06002479 RID: 9337
		bool PlayerHandleMoveItem(ComponentPlayer componentPlayer, IInventory sourceInventory, int sourceSlotIndex, IInventory targetInventory, int targetSlotIndex, int count);

		// Token: 0x0600247A RID: 9338
		bool PlayerHandleDragDrop(ComponentPlayer componentPlayer, IInventory sourceInventory, int sourceSlotIndex, DragMode dragMode, IInventory targetInventory, int targetSlotIndex, bool processingOnly);
	}
}
