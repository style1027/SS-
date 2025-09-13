using System;
using System.Collections.Generic;
using Engine;
using Game.NetWork;
using GameEntitySystem;
using TemplatesDatabase;

namespace Game
{
	// Token: 0x020001B2 RID: 434
	public class SubsystemBlockEntities : Subsystem
	{
		// Token: 0x06000B64 RID: 2916 RVA: 0x00074330 File Offset: 0x00072530
		public ComponentBlockEntity GetBlockEntity(int x, int y, int z)
		{
			ComponentBlockEntity value;
			this.m_blockEntities.TryGetValue(new Point3(x, y, z), out value);
			return value;
		}

		// Token: 0x06000B65 RID: 2917 RVA: 0x00074354 File Offset: 0x00072554
		public void CreateBlockEntity(string EntityName, Point3 point, ComponentMiner miner)
		{
			if (CommonLib.WorkType == WorkType.Client)
			{
				return;
			}
			this.CreateBlockEntityLogic(EntityName, point, miner);
		}

		// Token: 0x06000B66 RID: 2918 RVA: 0x00074368 File Offset: 0x00072568
		public void CreateBlockEntityLogic(string EntityName, Point3 point, ComponentMiner miner)
		{
			DatabaseObject databaseObject = base.Project.GameDatabase.Database.FindDatabaseObject(EntityName, base.Project.GameDatabase.EntityTemplateType, true);
			ValuesDictionary valuesDictionary = new ValuesDictionary();
			valuesDictionary.PopulateFromDatabaseObject(databaseObject);
			valuesDictionary.GetValue<ValuesDictionary>("BlockEntity").SetValue<Point3>("Coordinates", point);
			valuesDictionary.GetValue<ValuesDictionary>("BlockEntity").SetValue<Guid>("Owner", miner.ComponentPlayer.PlayerGuid);
			Entity entity = base.Project.CreateEntity(valuesDictionary);
			base.Project.AddEntity(entity);
		}

		// Token: 0x06000B67 RID: 2919 RVA: 0x000743FC File Offset: 0x000725FC
		public override void OnEntityAdded(Entity entity)
		{
			ComponentBlockEntity componentBlockEntity = entity.FindComponent<ComponentBlockEntity>();
			if (componentBlockEntity != null)
			{
				if (this.m_blockEntities.ContainsKey(componentBlockEntity.Coordinates))
				{
					componentBlockEntity.Project.RemoveEntity(componentBlockEntity.Entity, true);
					return;
				}
				this.m_blockEntities.Add(componentBlockEntity.Coordinates, componentBlockEntity);
			}
		}

		// Token: 0x06000B68 RID: 2920 RVA: 0x0007444C File Offset: 0x0007264C
		public override void OnEntityRemoved(Entity entity)
		{
			ComponentBlockEntity componentBlockEntity = entity.FindComponent<ComponentBlockEntity>();
			if (componentBlockEntity != null)
			{
				this.m_blockEntities.Remove(componentBlockEntity.Coordinates);
			}
		}

		// Token: 0x04000754 RID: 1876
		public Dictionary<Point3, ComponentBlockEntity> m_blockEntities = new Dictionary<Point3, ComponentBlockEntity>();
	}
}
