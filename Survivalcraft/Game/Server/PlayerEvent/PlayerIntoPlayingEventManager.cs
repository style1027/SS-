using System;
using System.Collections.Generic;

namespace Game.Server.PlayerEvent
{
	// Token: 0x0200041C RID: 1052
	public static class PlayerIntoPlayingEventManager
	{
		// Token: 0x06002472 RID: 9330 RVA: 0x0013EA41 File Offset: 0x0013CC41
		public static void AddObject(IPlayerIntoPlayingHandle handleObject)
		{
			if (!PlayerIntoPlayingEventManager.playerIntoPlayingHandleList.Contains(handleObject))
			{
				PlayerIntoPlayingEventManager.playerIntoPlayingHandleList.Add(handleObject);
			}
		}

		// Token: 0x06002473 RID: 9331 RVA: 0x0013EA5B File Offset: 0x0013CC5B
		public static void RemoveObject(IPlayerIntoPlayingHandle handleObject)
		{
			if (PlayerIntoPlayingEventManager.playerIntoPlayingHandleList.Contains(handleObject))
			{
				PlayerIntoPlayingEventManager.playerIntoPlayingHandleList.Remove(handleObject);
			}
		}

		// Token: 0x06002474 RID: 9332 RVA: 0x0013EA78 File Offset: 0x0013CC78
		public static void PlayerIntoPlayingEvent(ComponentPlayer componentPlayer)
		{
			foreach (IPlayerIntoPlayingHandle handler in PlayerIntoPlayingEventManager.playerIntoPlayingHandleList)
			{
				handler.PlayerIntoPlayingEvent(componentPlayer);
			}
		}

		// Token: 0x040018D2 RID: 6354
		private static List<IPlayerIntoPlayingHandle> playerIntoPlayingHandleList = new List<IPlayerIntoPlayingHandle>();
	}
}
