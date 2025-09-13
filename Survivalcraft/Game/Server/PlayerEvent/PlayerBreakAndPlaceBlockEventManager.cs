using System;
using System.Collections.Generic;
using Engine;

namespace Game.Server.PlayerEvent
{
	// Token: 0x0200041A RID: 1050
	public static class PlayerBreakAndPlaceBlockEventManager
	{
		// Token: 0x0600246B RID: 9323 RVA: 0x0013E940 File Offset: 0x0013CB40
		public static bool PlayerPlaceEvent(ComponentPlayer componentPlayer, Point3 point, int placeBlockValue)
		{
			bool isCanPlace = true;
			foreach (IPlayerBreakAndPlaceHandle handler in PlayerBreakAndPlaceBlockEventManager.m_eventObjectList)
			{
				bool getBool = handler.PlayerPlaceEvent(componentPlayer, point, placeBlockValue);
				if (isCanPlace)
				{
					isCanPlace = getBool;
				}
			}
			return isCanPlace;
		}

		// Token: 0x0600246C RID: 9324 RVA: 0x0013E9A0 File Offset: 0x0013CBA0
		public static bool PlayerBreakEvent(ComponentPlayer componentPlayer, Point3 point, int digBlockValue, int toolLevel)
		{
			bool isCanDig = true;
			foreach (IPlayerBreakAndPlaceHandle handler in PlayerBreakAndPlaceBlockEventManager.m_eventObjectList)
			{
				bool getBool = handler.PlayerBreakEvent(componentPlayer, point, digBlockValue, toolLevel);
				if (isCanDig)
				{
					isCanDig = getBool;
				}
			}
			return isCanDig;
		}

		// Token: 0x0600246D RID: 9325 RVA: 0x0013EA00 File Offset: 0x0013CC00
		public static void AddObject(IPlayerBreakAndPlaceHandle handleObject)
		{
			if (!PlayerBreakAndPlaceBlockEventManager.m_eventObjectList.Contains(handleObject))
			{
				PlayerBreakAndPlaceBlockEventManager.m_eventObjectList.Add(handleObject);
			}
		}

		// Token: 0x0600246E RID: 9326 RVA: 0x0013EA1A File Offset: 0x0013CC1A
		public static void RemoveObject(IPlayerBreakAndPlaceHandle handleObject)
		{
			if (PlayerBreakAndPlaceBlockEventManager.m_eventObjectList.Contains(handleObject))
			{
				PlayerBreakAndPlaceBlockEventManager.m_eventObjectList.Remove(handleObject);
			}
		}

		// Token: 0x040018D1 RID: 6353
		private static List<IPlayerBreakAndPlaceHandle> m_eventObjectList = new List<IPlayerBreakAndPlaceHandle>();
	}
}
