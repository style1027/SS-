using System;
using System.Collections.Generic;
using Engine;

namespace Game.Server.PlayerEvent
{
	// Token: 0x02000416 RID: 1046
	public static class PlayerInteractEventManager
	{
		// Token: 0x06002459 RID: 9305 RVA: 0x0013E60C File Offset: 0x0013C80C
		public static bool Interact(ComponentPlayer componentPlayer, CellFace cellFace)
		{
			bool pass = true;
			foreach (IPlayerInteractEventHandle handler in PlayerInteractEventManager.m_eventObjectList)
			{
				try
				{
					pass &= handler.Interact(componentPlayer, cellFace);
				}
				catch (Exception e)
				{
					Log.Warning("PlayerInteractEventManager.Interact:" + e.Message);
				}
			}
			return pass;
		}

		// Token: 0x0600245A RID: 9306 RVA: 0x0013E68C File Offset: 0x0013C88C
		public static bool Use(ComponentPlayer componentPlayer, object raycast, int activeBlockValue)
		{
			bool pass = true;
			foreach (IPlayerInteractEventHandle handler in PlayerInteractEventManager.m_eventObjectList)
			{
				try
				{
					pass &= handler.Use(componentPlayer, raycast, activeBlockValue);
				}
				catch (Exception e)
				{
					Log.Warning("PlayerInteractEventManager.Use:" + e.Message);
				}
			}
			return pass;
		}

		// Token: 0x0600245B RID: 9307 RVA: 0x0013E70C File Offset: 0x0013C90C
		public static bool Hit(ComponentPlayer componentPlayer, ComponentBody componentBody, Vector3 hitPoint, Vector3 hitDirection)
		{
			bool pass = true;
			foreach (IPlayerInteractEventHandle handler in PlayerInteractEventManager.m_eventObjectList)
			{
				try
				{
					pass &= handler.Hit(componentPlayer, componentBody, hitPoint, hitDirection);
				}
				catch (Exception e)
				{
					Log.Warning("PlayerInteractEventManager.Hit:" + e.Message);
				}
			}
			return pass;
		}

		// Token: 0x0600245C RID: 9308 RVA: 0x0013E790 File Offset: 0x0013C990
		public static bool Aim(ComponentPlayer componentPlayer, int activeBlockValue, Ray3 aim, AimState state)
		{
			bool pass = true;
			foreach (IPlayerInteractEventHandle handler in PlayerInteractEventManager.m_eventObjectList)
			{
				try
				{
					pass &= handler.Aim(componentPlayer, activeBlockValue, aim, state);
				}
				catch (Exception e)
				{
					Log.Warning("PlayerInteractEventManager.Aim:" + e.Message);
				}
			}
			return pass;
		}

		// Token: 0x0600245D RID: 9309 RVA: 0x0013E814 File Offset: 0x0013CA14
		public static void AddObject(IPlayerInteractEventHandle handleObject)
		{
			if (!PlayerInteractEventManager.m_eventObjectList.Contains(handleObject))
			{
				PlayerInteractEventManager.m_eventObjectList.Add(handleObject);
			}
		}

		// Token: 0x0600245E RID: 9310 RVA: 0x0013E82E File Offset: 0x0013CA2E
		public static void RemoveObject(IPlayerInteractEventHandle handleObject)
		{
			if (PlayerInteractEventManager.m_eventObjectList.Contains(handleObject))
			{
				PlayerInteractEventManager.m_eventObjectList.Remove(handleObject);
			}
		}

		// Token: 0x040018CF RID: 6351
		private static List<IPlayerInteractEventHandle> m_eventObjectList = new List<IPlayerInteractEventHandle>();
	}
}
