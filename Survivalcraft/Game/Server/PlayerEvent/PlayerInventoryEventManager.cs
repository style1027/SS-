using System;
using System.Collections.Generic;
using Engine;

namespace Game.Server.PlayerEvent
{
	// Token: 0x0200041E RID: 1054
	public static class PlayerInventoryEventManager
	{
		// Token: 0x0600247B RID: 9339 RVA: 0x0013EAD8 File Offset: 0x0013CCD8
		public static void AddObject(IPlayerInventoryHandle handleObject)
		{
			if (!PlayerInventoryEventManager.playerInventoryHandleList.Contains(handleObject))
			{
				PlayerInventoryEventManager.playerInventoryHandleList.Add(handleObject);
			}
		}

		// Token: 0x0600247C RID: 9340 RVA: 0x0013EAF2 File Offset: 0x0013CCF2
		public static void RemoveObject(IPlayerInventoryHandle handleObject)
		{
			if (PlayerInventoryEventManager.playerInventoryHandleList.Contains(handleObject))
			{
				PlayerInventoryEventManager.playerInventoryHandleList.Remove(handleObject);
			}
		}

		// Token: 0x0600247D RID: 9341 RVA: 0x0013EB10 File Offset: 0x0013CD10
		public static bool PlayerDrop(ComponentPlayer componentPlayer)
		{
			bool isCanUse = true;
			foreach (IPlayerInventoryHandle handler in PlayerInventoryEventManager.playerInventoryHandleList)
			{
				bool getBool = handler.PlayerDrop(componentPlayer);
				if (isCanUse)
				{
					isCanUse = getBool;
				}
			}
			return isCanUse;
		}

		// Token: 0x0600247E RID: 9342 RVA: 0x0013EB6C File Offset: 0x0013CD6C
		public static bool PlayerDrapDrop(ComponentPlayer componentPlayer, Vector3 worldPos, InventoryDragData inventoryDragData, int count)
		{
			bool isCanUse = true;
			foreach (IPlayerInventoryHandle handler in PlayerInventoryEventManager.playerInventoryHandleList)
			{
				bool getBool = handler.PlayerDrapDrop(componentPlayer, worldPos, inventoryDragData, count);
				if (isCanUse)
				{
					isCanUse = getBool;
				}
			}
			return isCanUse;
		}

		// Token: 0x0600247F RID: 9343 RVA: 0x0013EBCC File Offset: 0x0013CDCC
		public static bool PlayerHandleMoveItem(ComponentPlayer componentPlayer, IInventory sourceInventory, int sourceSlotIndex, IInventory targetInventory, int targetSlotIndex, int count)
		{
			bool isCanUse = true;
			foreach (IPlayerInventoryHandle handler in PlayerInventoryEventManager.playerInventoryHandleList)
			{
				bool getBool = handler.PlayerHandleMoveItem(componentPlayer, sourceInventory, sourceSlotIndex, targetInventory, targetSlotIndex, count);
				if (isCanUse)
				{
					isCanUse = getBool;
				}
			}
			return isCanUse;
		}

		// Token: 0x06002480 RID: 9344 RVA: 0x0013EC30 File Offset: 0x0013CE30
		public static bool PlayerHandleDragDrop(ComponentPlayer componentPlayer, IInventory sourceInventory, int sourceSlotIndex, DragMode dragMode, IInventory targetInventory, int targetSlotIndex, bool processingOnly)
		{
			bool isCanUse = true;
			foreach (IPlayerInventoryHandle handler in PlayerInventoryEventManager.playerInventoryHandleList)
			{
				bool getBool = handler.PlayerHandleDragDrop(componentPlayer, sourceInventory, sourceSlotIndex, dragMode, targetInventory, targetSlotIndex, processingOnly);
				if (isCanUse)
				{
					isCanUse = getBool;
				}
			}
			return isCanUse;
		}

		// Token: 0x040018D3 RID: 6355
		private static List<IPlayerInventoryHandle> playerInventoryHandleList = new List<IPlayerInventoryHandle>();
	}
}
