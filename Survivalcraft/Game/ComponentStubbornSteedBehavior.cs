using System;
using GameEntitySystem;
using TemplatesDatabase;

namespace Game
{
	// Token: 0x0200025D RID: 605
	public class ComponentStubbornSteedBehavior : ComponentBehavior, IUpdateable
	{
		// Token: 0x170002A4 RID: 676
		// (get) Token: 0x060015C8 RID: 5576 RVA: 0x000CEC1B File Offset: 0x000CCE1B
		public UpdateOrder UpdateOrder
		{
			get
			{
				return UpdateOrder.Default;
			}
		}

		// Token: 0x170002A5 RID: 677
		// (get) Token: 0x060015C9 RID: 5577 RVA: 0x000CEC1E File Offset: 0x000CCE1E
		public override float ImportanceLevel
		{
			get
			{
				return this.m_importanceLevel;
			}
		}

		// Token: 0x060015CA RID: 5578 RVA: 0x000CEC28 File Offset: 0x000CCE28
		public void Update(float dt)
		{
			this.m_stateMachine.Update();
			if (!this.IsActive)
			{
				this.m_stateMachine.TransitionTo("Inactive");
			}
			if (this.m_subsystemTime.PeriodicGameTimeEvent(1.0, (double)this.m_periodicEventOffset))
			{
				this.m_importanceLevel = ((this.m_subsystemGameInfo.TotalElapsedGameTime < this.m_stubbornEndTime && this.m_componentEatPickableBehavior.Satiation <= 0f && this.m_componentMount.Rider != null) ? 210f : 0f);
			}
		}

		// Token: 0x060015CB RID: 5579 RVA: 0x000CECBC File Offset: 0x000CCEBC
		public override void Load(ValuesDictionary valuesDictionary, IdToEntityMap idToEntityMap)
		{
			this.m_subsystemTime = base.Project.FindSubsystem<SubsystemTime>(true);
			this.m_subsystemGameInfo = base.Project.FindSubsystem<SubsystemGameInfo>(true);
			this.m_componentCreature = base.Entity.FindComponent<ComponentCreature>(true);
			this.m_componentMount = base.Entity.FindComponent<ComponentMount>(true);
			this.m_componentSteedBehavior = base.Entity.FindComponent<ComponentSteedBehavior>(true);
			this.m_componentEatPickableBehavior = base.Entity.FindComponent<ComponentEatPickableBehavior>(true);
			this.m_stubbornProbability = valuesDictionary.GetValue<float>("StubbornProbability");
			this.m_stubbornEndTime = valuesDictionary.GetValue<double>("StubbornEndTime");
			this.m_periodicEventOffset = this.m_random.Float(0f, 100f);
			this.m_isSaddled = base.Entity.ValuesDictionary.DatabaseObject.Name.EndsWith("_Saddled");
			this.m_stateMachine.AddState("Inactive", null, delegate
			{
				if (this.m_subsystemTime.PeriodicGameTimeEvent(1.0, (double)this.m_periodicEventOffset) && this.m_componentMount.Rider != null && this.m_random.Float(0f, 1f) < this.m_stubbornProbability && (!this.m_isSaddled || this.m_componentEatPickableBehavior.Satiation <= 0f))
				{
					this.m_stubbornEndTime = this.m_subsystemGameInfo.TotalElapsedGameTime + (double)this.m_random.Float(60f, 120f);
				}
				if (this.IsActive)
				{
					this.m_stateMachine.TransitionTo("Stubborn");
				}
			}, null);
			this.m_stateMachine.AddState("Stubborn", null, delegate
			{
				if (this.m_componentSteedBehavior.WasOrderIssued)
				{
					this.m_componentCreature.ComponentCreatureModel.HeadShakeOrder = this.m_random.Float(0.6f, 1f);
					this.m_componentCreature.ComponentCreatureSounds.PlayPainSound();
				}
			}, null);
			this.m_stateMachine.TransitionTo("Inactive");
		}

		// Token: 0x060015CC RID: 5580 RVA: 0x000CEDE3 File Offset: 0x000CCFE3
		public override void Save(ValuesDictionary valuesDictionary, EntityToIdMap entityToIdMap)
		{
			valuesDictionary.SetValue<double>("StubbornEndTime", this.m_stubbornEndTime);
		}

		// Token: 0x04000E4F RID: 3663
		public SubsystemTime m_subsystemTime;

		// Token: 0x04000E50 RID: 3664
		public SubsystemGameInfo m_subsystemGameInfo;

		// Token: 0x04000E51 RID: 3665
		public ComponentCreature m_componentCreature;

		// Token: 0x04000E52 RID: 3666
		public ComponentMount m_componentMount;

		// Token: 0x04000E53 RID: 3667
		public ComponentSteedBehavior m_componentSteedBehavior;

		// Token: 0x04000E54 RID: 3668
		public ComponentEatPickableBehavior m_componentEatPickableBehavior;

		// Token: 0x04000E55 RID: 3669
		public float m_importanceLevel;

		// Token: 0x04000E56 RID: 3670
		public bool m_isSaddled;

		// Token: 0x04000E57 RID: 3671
		public Random m_random = new Random();

		// Token: 0x04000E58 RID: 3672
		public float m_periodicEventOffset;

		// Token: 0x04000E59 RID: 3673
		public float m_stubbornProbability;

		// Token: 0x04000E5A RID: 3674
		public double m_stubbornEndTime;
	}
}
