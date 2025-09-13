using System;
using Game.NetWork;
using GameEntitySystem;
using TemplatesDatabase;

namespace Game
{
	// Token: 0x0200025A RID: 602
	public class ComponentSpawn : Component, IUpdateable
	{
		// Token: 0x17000293 RID: 659
		// (get) Token: 0x06001592 RID: 5522 RVA: 0x000CDCBB File Offset: 0x000CBEBB
		// (set) Token: 0x06001593 RID: 5523 RVA: 0x000CDCC3 File Offset: 0x000CBEC3
		public ComponentFrame ComponentFrame { get; set; }

		// Token: 0x17000294 RID: 660
		// (get) Token: 0x06001594 RID: 5524 RVA: 0x000CDCCC File Offset: 0x000CBECC
		// (set) Token: 0x06001595 RID: 5525 RVA: 0x000CDCD4 File Offset: 0x000CBED4
		public ComponentCreature ComponentCreature { get; set; }

		// Token: 0x17000295 RID: 661
		// (get) Token: 0x06001596 RID: 5526 RVA: 0x000CDCDD File Offset: 0x000CBEDD
		// (set) Token: 0x06001597 RID: 5527 RVA: 0x000CDCE5 File Offset: 0x000CBEE5
		public bool AutoDespawn { get; set; }

		// Token: 0x17000296 RID: 662
		// (get) Token: 0x06001598 RID: 5528 RVA: 0x000CDCF0 File Offset: 0x000CBEF0
		public bool IsDespawning
		{
			get
			{
				return this.DespawnTime != null;
			}
		}

		// Token: 0x17000297 RID: 663
		// (get) Token: 0x06001599 RID: 5529 RVA: 0x000CDD0B File Offset: 0x000CBF0B
		// (set) Token: 0x0600159A RID: 5530 RVA: 0x000CDD13 File Offset: 0x000CBF13
		public double SpawnTime { get; set; }

		// Token: 0x17000298 RID: 664
		// (get) Token: 0x0600159B RID: 5531 RVA: 0x000CDD1C File Offset: 0x000CBF1C
		// (set) Token: 0x0600159C RID: 5532 RVA: 0x000CDD24 File Offset: 0x000CBF24
		public double? DespawnTime { get; set; }

		// Token: 0x17000299 RID: 665
		// (get) Token: 0x0600159D RID: 5533 RVA: 0x000CDD2D File Offset: 0x000CBF2D
		// (set) Token: 0x0600159E RID: 5534 RVA: 0x000CDD35 File Offset: 0x000CBF35
		public float SpawnDuration { get; set; }

		// Token: 0x1700029A RID: 666
		// (get) Token: 0x0600159F RID: 5535 RVA: 0x000CDD3E File Offset: 0x000CBF3E
		// (set) Token: 0x060015A0 RID: 5536 RVA: 0x000CDD46 File Offset: 0x000CBF46
		public float DespawnDuration { get; set; }

		// Token: 0x1700029B RID: 667
		// (get) Token: 0x060015A1 RID: 5537 RVA: 0x000CDD4F File Offset: 0x000CBF4F
		public UpdateOrder UpdateOrder
		{
			get
			{
				return UpdateOrder.Default;
			}
		}

		// Token: 0x14000012 RID: 18
		// (add) Token: 0x060015A2 RID: 5538 RVA: 0x000CDD54 File Offset: 0x000CBF54
		// (remove) Token: 0x060015A3 RID: 5539 RVA: 0x000CDD8C File Offset: 0x000CBF8C
		public event Action<ComponentSpawn> Despawned;

		// Token: 0x060015A4 RID: 5540 RVA: 0x000CDDC4 File Offset: 0x000CBFC4
		public void Despawn()
		{
			if (this.DespawnTime == null)
			{
				this.DespawnTime = new double?(this.m_subsystemGameInfo.TotalElapsedGameTime);
			}
		}

		// Token: 0x060015A5 RID: 5541 RVA: 0x000CDDF8 File Offset: 0x000CBFF8
		public override void Load(ValuesDictionary valuesDictionary, IdToEntityMap idToEntityMap)
		{
			this.Body = base.Entity.FindComponent<ComponentBody>();
			this.m_subsystemGameInfo = base.Project.FindSubsystem<SubsystemGameInfo>(true);
			this.ComponentFrame = base.Entity.FindComponent<ComponentFrame>(true);
			this.ComponentCreature = base.Entity.FindComponent<ComponentCreature>();
			this.AutoDespawn = valuesDictionary.GetValue<bool>("AutoDespawn");
			double value = valuesDictionary.GetValue<double>("SpawnTime");
			double value2 = valuesDictionary.GetValue<double>("DespawnTime");
			if (CommonLib.WorkType == WorkType.Client)
			{
				this.SpawnDuration = 0f;
			}
			else
			{
				this.SpawnDuration = 2f;
			}
			this.DespawnDuration = 2f;
			this.SpawnTime = ((value < 0.0) ? this.m_subsystemGameInfo.TotalElapsedGameTime : value);
			this.DespawnTime = ((value2 >= 0.0) ? new double?(value2) : null);
		}

		// Token: 0x060015A6 RID: 5542 RVA: 0x000CDEE4 File Offset: 0x000CC0E4
		public override void Save(ValuesDictionary valuesDictionary, EntityToIdMap entityToIdMap)
		{
			valuesDictionary.SetValue<double>("SpawnTime", this.SpawnTime);
			if (this.DespawnTime != null && this.ComponentCreature != null && this.ComponentCreature.ComponentHealth.Health <= 0f)
			{
				valuesDictionary.SetValue<double>("DespawnTime", this.DespawnTime.Value);
			}
		}

		// Token: 0x060015A7 RID: 5543 RVA: 0x000CDF4C File Offset: 0x000CC14C
		public void Update(float dt)
		{
			if (this.DespawnTime != null && this.m_subsystemGameInfo.TotalElapsedGameTime >= this.DespawnTime.Value + (double)this.DespawnDuration)
			{
				base.Project.RemoveEntity(base.Entity, true);
				Action<ComponentSpawn> despawned = this.Despawned;
				if (despawned == null)
				{
					return;
				}
				despawned(this);
			}
		}

		// Token: 0x04000E25 RID: 3621
		public SubsystemGameInfo m_subsystemGameInfo;

		// Token: 0x04000E2B RID: 3627
		public float _SpawnDuration;

		// Token: 0x04000E2F RID: 3631
		public ComponentBody Body;

		// Token: 0x04000E30 RID: 3632
		public bool ConstantSpawn;
	}
}
