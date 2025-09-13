using System;
using System.Collections.Generic;
using Engine;

namespace Game.Server.PlayerEvent
{
	// Token: 0x02000422 RID: 1058
	public static class PlayerInventoryOpenEventManager
	{
		// Token: 0x0600248B RID: 9355 RVA: 0x0013ED40 File Offset: 0x0013CF40
		public static void AddObject(IPlayerInventoryOpenHandle handleObject)
		{
			if (!PlayerInventoryOpenEventManager.playerInventoryOpenHandleList.Contains(handleObject))
			{
				PlayerInventoryOpenEventManager.playerInventoryOpenHandleList.Add(handleObject);
			}
		}

		// Token: 0x0600248C RID: 9356 RVA: 0x0013ED5A File Offset: 0x0013CF5A
		public static void RemoveObject(IPlayerInventoryOpenHandle handleObject)
		{
			if (PlayerInventoryOpenEventManager.playerInventoryOpenHandleList.Contains(handleObject))
			{
				PlayerInventoryOpenEventManager.playerInventoryOpenHandleList.Remove(handleObject);
			}
		}

		// Token: 0x0600248D RID: 9357 RVA: 0x0013ED78 File Offset: 0x0013CF78
		public static bool PlayerOpenInventoryEvent(PlayerData playerData, IInventory inventory)
		{
			bool isCanUse = true;
			foreach (IPlayerInventoryOpenHandle handler in PlayerInventoryOpenEventManager.playerInventoryOpenHandleList)
			{
				bool getBool = handler.PlayerOpenInventoryEvent(playerData, inventory);
				if (isCanUse)
				{
					isCanUse = getBool;
				}
			}
			return isCanUse;
		}

		// Token: 0x0600248E RID: 9358 RVA: 0x0013EDD4 File Offset: 0x0013CFD4
		public static bool PlayerOpenPointInventoryEvent(PlayerData playerData, Point3 point, IInventory inventory)
		{
			bool isCanUse = true;
			foreach (IPlayerInventoryOpenHandle handler in PlayerInventoryOpenEventManager.playerInventoryOpenHandleList)
			{
				bool getBool = handler.PlayerOpenPointInventoryEvent(playerData, point, inventory);
				if (isCanUse)
				{
					isCanUse = getBool;
				}
			}
			return isCanUse;
		}

		// Token: 0x040018D5 RID: 6357
		private static List<IPlayerInventoryOpenHandle> playerInventoryOpenHandleList = new List<IPlayerInventoryOpenHandle>();
	}
}
