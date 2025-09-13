using System;
using System.Collections.Generic;
using Engine;
using GameEntitySystem;

namespace Game.Server.Event
{
	// Token: 0x02000424 RID: 1060
	public static class CreatureSpawnEventManager
	{
		// Token: 0x06002496 RID: 9366 RVA: 0x0013EE40 File Offset: 0x0013D040
		public static void AddObject(ICreatureSpawnEventHandle handleObject)
		{
			if (!CreatureSpawnEventManager.HandleList.Contains(handleObject))
			{
				CreatureSpawnEventManager.HandleList.Add(handleObject);
			}
		}

		// Token: 0x06002497 RID: 9367 RVA: 0x0013EE5A File Offset: 0x0013D05A
		public static void RemoveObject(ICreatureSpawnEventHandle handleObject)
		{
			if (CreatureSpawnEventManager.HandleList.Contains(handleObject))
			{
				CreatureSpawnEventManager.HandleList.Remove(handleObject);
			}
		}

		// Token: 0x06002498 RID: 9368 RVA: 0x0013EE78 File Offset: 0x0013D078
		public static bool Update(SubsystemCreatureSpawn subsystemCreatureSpawn, float dt)
		{
			bool pass = true;
			foreach (ICreatureSpawnEventHandle handler in CreatureSpawnEventManager.HandleList)
			{
				try
				{
					pass &= handler.Update(subsystemCreatureSpawn, dt);
				}
				catch (Exception e)
				{
					Log.Warning("CreatureSpawnEventManager.Update:" + e.Message);
				}
			}
			return pass;
		}

		// Token: 0x06002499 RID: 9369 RVA: 0x0013EEF8 File Offset: 0x0013D0F8
		public static void OnEntityAdded(SubsystemCreatureSpawn subsystemCreatureSpawn, Entity entity)
		{
			foreach (ICreatureSpawnEventHandle handler in CreatureSpawnEventManager.HandleList)
			{
				try
				{
					handler.OnEntityAdded(subsystemCreatureSpawn, entity);
				}
				catch (Exception e)
				{
					Log.Warning("CreatureSpawnEventManager.OnEntityAdded:" + e.Message);
				}
			}
		}

		// Token: 0x0600249A RID: 9370 RVA: 0x0013EF74 File Offset: 0x0013D174
		public static void OnEntityRemoved(SubsystemCreatureSpawn subsystemCreatureSpawn, Entity entity)
		{
			foreach (ICreatureSpawnEventHandle handler in CreatureSpawnEventManager.HandleList)
			{
				try
				{
					handler.OnEntityRemoved(subsystemCreatureSpawn, entity);
				}
				catch (Exception e)
				{
					Log.Warning("CreatureSpawnEventManager.OnEntityRemoved:" + e.Message);
				}
			}
		}

		// Token: 0x0600249B RID: 9371 RVA: 0x0013EFF0 File Offset: 0x0013D1F0
		public static void OnPlayerSpawned(PlayerData playerData, Entity playerEntity, Vector3 position)
		{
			foreach (ICreatureSpawnEventHandle handler in CreatureSpawnEventManager.HandleList)
			{
				try
				{
					handler.OnPlayerSpawned(playerData, playerEntity, position);
				}
				catch (Exception e)
				{
					Log.Warning("CreatureSpawnEventManager.OnPlayerSpawned:" + e.Message);
				}
			}
		}

		// Token: 0x0600249C RID: 9372 RVA: 0x0013F06C File Offset: 0x0013D26C
		public static void InitCreatureTypes(SubsystemCreatureSpawn subsystemCreatureSpawn, List<SubsystemCreatureSpawn.CreatureType> creatureTypes)
		{
			foreach (ICreatureSpawnEventHandle handler in CreatureSpawnEventManager.HandleList)
			{
				try
				{
					handler.InitCreatureTypes(subsystemCreatureSpawn, creatureTypes);
				}
				catch (Exception e)
				{
					Log.Warning("CreatureSpawnEventManager.InitCreatureTypes:" + e.Message);
				}
			}
		}

		// Token: 0x040018D6 RID: 6358
		private static List<ICreatureSpawnEventHandle> HandleList = new List<ICreatureSpawnEventHandle>();
	}
}
