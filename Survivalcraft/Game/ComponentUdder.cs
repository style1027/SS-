using System;
using GameEntitySystem;
using TemplatesDatabase;

namespace Game
{
	// Token: 0x02000261 RID: 609
	public class ComponentUdder : Component
	{
		// Token: 0x170002AE RID: 686
		// (get) Token: 0x060015F5 RID: 5621 RVA: 0x000CFBB7 File Offset: 0x000CDDB7
		public bool HasMilk
		{
			get
			{
				return this.m_lastMilkingTime < 0.0 || this.m_subsystemGameInfo.TotalElapsedGameTime - this.m_lastMilkingTime >= (double)this.m_milkRegenerationTime;
			}
		}

		// Token: 0x060015F6 RID: 5622 RVA: 0x000CFBEC File Offset: 0x000CDDEC
		public bool Milk(ComponentMiner milker)
		{
			if (milker != null)
			{
				ComponentHerdBehavior componentHerdBehavior = base.Entity.FindComponent<ComponentHerdBehavior>();
				if (componentHerdBehavior != null)
				{
					componentHerdBehavior.CallNearbyCreaturesHelp(milker.ComponentCreature, 20f, 20f, true);
				}
			}
			if (this.HasMilk)
			{
				this.m_componentCreature.ComponentCreatureSounds.PlayIdleSound(false);
				this.m_lastMilkingTime = this.m_subsystemGameInfo.TotalElapsedGameTime;
				return true;
			}
			this.m_componentCreature.ComponentCreatureSounds.PlayPainSound();
			return false;
		}

		// Token: 0x060015F7 RID: 5623 RVA: 0x000CFC60 File Offset: 0x000CDE60
		public override void Load(ValuesDictionary valuesDictionary, IdToEntityMap idToEntityMap)
		{
			this.m_subsystemGameInfo = base.Project.FindSubsystem<SubsystemGameInfo>(true);
			this.m_componentCreature = base.Entity.FindComponent<ComponentCreature>(true);
			this.m_milkRegenerationTime = valuesDictionary.GetValue<float>("MilkRegenerationTime");
			this.m_lastMilkingTime = valuesDictionary.GetValue<double>("LastMilkingTime");
		}

		// Token: 0x060015F8 RID: 5624 RVA: 0x000CFCB3 File Offset: 0x000CDEB3
		public override void Save(ValuesDictionary valuesDictionary, EntityToIdMap entityToIdMap)
		{
			valuesDictionary.SetValue<double>("LastMilkingTime", this.m_lastMilkingTime);
		}

		// Token: 0x04000E72 RID: 3698
		public SubsystemGameInfo m_subsystemGameInfo;

		// Token: 0x04000E73 RID: 3699
		public ComponentCreature m_componentCreature;

		// Token: 0x04000E74 RID: 3700
		public float m_milkRegenerationTime;

		// Token: 0x04000E75 RID: 3701
		public double m_lastMilkingTime;
	}
}
