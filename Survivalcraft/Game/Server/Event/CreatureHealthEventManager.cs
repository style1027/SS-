using System;
using System.Collections.Generic;
using Engine;

namespace Game.Server.Event
{
	// Token: 0x0200042A RID: 1066
	public static class CreatureHealthEventManager
	{
		// Token: 0x060024AF RID: 9391 RVA: 0x0013F2DC File Offset: 0x0013D4DC
		public static void AddObject(ICreatureHealthEventHandle handleObject)
		{
			if (!CreatureHealthEventManager.HandleList.Contains(handleObject))
			{
				CreatureHealthEventManager.HandleList.Add(handleObject);
			}
		}

		// Token: 0x060024B0 RID: 9392 RVA: 0x0013F2F6 File Offset: 0x0013D4F6
		public static void RemoveObject(ICreatureHealthEventHandle handleObject)
		{
			if (CreatureHealthEventManager.HandleList.Contains(handleObject))
			{
				CreatureHealthEventManager.HandleList.Remove(handleObject);
			}
		}

		// Token: 0x060024B1 RID: 9393 RVA: 0x0013F314 File Offset: 0x0013D514
		public static bool Heal(ComponentHealth componentHealth, float amount)
		{
			bool pass = true;
			foreach (ICreatureHealthEventHandle handler in CreatureHealthEventManager.HandleList)
			{
				try
				{
					pass &= handler.Heal(componentHealth, amount);
				}
				catch (Exception e)
				{
					Log.Warning("CreatureHealthEventManager.Heal:" + e.Message);
				}
			}
			return pass;
		}

		// Token: 0x060024B2 RID: 9394 RVA: 0x0013F394 File Offset: 0x0013D594
		public static bool Injure(ComponentHealth componentHealth, float amount, ComponentCreature attacker, string cause)
		{
			bool pass = true;
			foreach (ICreatureHealthEventHandle handler in CreatureHealthEventManager.HandleList)
			{
				try
				{
					pass &= handler.Injure(componentHealth, amount, attacker, cause);
				}
				catch (Exception e)
				{
					Log.Warning("CreatureHealthEventManager.Injure:" + e.Message);
				}
			}
			return pass;
		}

		// Token: 0x040018D9 RID: 6361
		private static List<ICreatureHealthEventHandle> HandleList = new List<ICreatureHealthEventHandle>();
	}
}
