using System;
using System.Collections.Generic;

namespace Game.Server.PlayerEvent
{
	// Token: 0x02000418 RID: 1048
	public static class PlayerEnterGameEventManager
	{
		// Token: 0x06002463 RID: 9315 RVA: 0x0013E855 File Offset: 0x0013CA55
		public static void AddObject(IPlayerEnterGameEventHandle handleObject)
		{
			if (!PlayerEnterGameEventManager.m_eventObjectList.Contains(handleObject))
			{
				PlayerEnterGameEventManager.m_eventObjectList.Add(handleObject);
			}
		}

		// Token: 0x06002464 RID: 9316 RVA: 0x0013E86F File Offset: 0x0013CA6F
		public static void RemoveObject(IPlayerEnterGameEventHandle handleObject)
		{
			if (PlayerEnterGameEventManager.m_eventObjectList.Contains(handleObject))
			{
				PlayerEnterGameEventManager.m_eventObjectList.Remove(handleObject);
			}
		}

		// Token: 0x06002465 RID: 9317 RVA: 0x0013E88C File Offset: 0x0013CA8C
		public static void PlayerEnter(PlayerData playerData)
		{
			foreach (IPlayerEnterGameEventHandle handler in PlayerEnterGameEventManager.m_eventObjectList)
			{
				handler.PlayerEnter(playerData);
			}
		}

		// Token: 0x06002466 RID: 9318 RVA: 0x0013E8E0 File Offset: 0x0013CAE0
		public static void PlayerLeave(PlayerData playerData)
		{
			foreach (IPlayerEnterGameEventHandle handler in PlayerEnterGameEventManager.m_eventObjectList)
			{
				handler.PlayerLeave(playerData);
			}
		}

		// Token: 0x040018D0 RID: 6352
		private static List<IPlayerEnterGameEventHandle> m_eventObjectList = new List<IPlayerEnterGameEventHandle>();
	}
}
