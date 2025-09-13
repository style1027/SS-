using System;
using System.Collections.Generic;
using Engine;
using GameEntitySystem;

namespace Game.Server.Event
{
	// Token: 0x02000423 RID: 1059
	public interface ICreatureSpawnEventHandle
	{
		// Token: 0x170005DB RID: 1499
		// (get) Token: 0x06002490 RID: 9360
		byte FirstLevel { get; }

		// Token: 0x06002491 RID: 9361
		bool Update(SubsystemCreatureSpawn subsystemCreatureSpawn, float dt);

		// Token: 0x06002492 RID: 9362
		void OnEntityAdded(SubsystemCreatureSpawn subsystemCreatureSpawn, Entity entity);

		// Token: 0x06002493 RID: 9363
		void OnEntityRemoved(SubsystemCreatureSpawn subsystemCreatureSpawn, Entity entity);

		// Token: 0x06002494 RID: 9364
		void OnPlayerSpawned(PlayerData playerData, Entity playerEntity, Vector3 position);

		// Token: 0x06002495 RID: 9365
		void InitCreatureTypes(SubsystemCreatureSpawn subsystemCreatureSpawn, List<SubsystemCreatureSpawn.CreatureType> creatureTypes);
	}
}
