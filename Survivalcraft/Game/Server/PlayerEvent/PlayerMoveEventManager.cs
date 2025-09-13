using System;
using System.Collections.Generic;
using Engine;

namespace Game.Server.PlayerEvent
{
	// Token: 0x02000420 RID: 1056
	public static class PlayerMoveEventManager
	{
		// Token: 0x06002484 RID: 9348 RVA: 0x0013ECA0 File Offset: 0x0013CEA0
		public static void AddObject(IPlayerMoveHandle handleObject)
		{
			if (!PlayerMoveEventManager.playerMoveHandleList.Contains(handleObject))
			{
				PlayerMoveEventManager.playerMoveHandleList.Add(handleObject);
			}
		}

		// Token: 0x06002485 RID: 9349 RVA: 0x0013ECBA File Offset: 0x0013CEBA
		public static void RemoveObject(IPlayerMoveHandle handleObject)
		{
			if (PlayerMoveEventManager.playerMoveHandleList.Contains(handleObject))
			{
				PlayerMoveEventManager.playerMoveHandleList.Remove(handleObject);
			}
		}

		// Token: 0x06002486 RID: 9350 RVA: 0x0013ECD8 File Offset: 0x0013CED8
		public static bool PlayerMoveEvent(ComponentPlayer componentPlayer, Vector3 positionl)
		{
			bool isCanDig = true;
			foreach (IPlayerMoveHandle handler in PlayerMoveEventManager.playerMoveHandleList)
			{
				bool getBool = handler.PlayerMoveEvent(componentPlayer, positionl);
				if (isCanDig)
				{
					isCanDig = getBool;
				}
			}
			return isCanDig;
		}

		// Token: 0x040018D4 RID: 6356
		private static List<IPlayerMoveHandle> playerMoveHandleList = new List<IPlayerMoveHandle>();
	}
}
