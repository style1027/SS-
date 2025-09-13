using System;
using GameEntitySystem;
using TemplatesDatabase;

namespace Game
{
	// Token: 0x02000245 RID: 581
	public class ComponentLookAroundBehavior : ComponentBehavior, IUpdateable
	{
		// Token: 0x1700022A RID: 554
		// (get) Token: 0x0600141F RID: 5151 RVA: 0x000C3131 File Offset: 0x000C1331
		public UpdateOrder UpdateOrder
		{
			get
			{
				return UpdateOrder.Default;
			}
		}

		// Token: 0x1700022B RID: 555
		// (get) Token: 0x06001420 RID: 5152 RVA: 0x000C3134 File Offset: 0x000C1334
		public override float ImportanceLevel
		{
			get
			{
				return this.m_importanceLevel;
			}
		}

		// Token: 0x06001421 RID: 5153 RVA: 0x000C313C File Offset: 0x000C133C
		public void Update(float dt)
		{
			this.m_stateMachine.Update();
		}

		// Token: 0x06001422 RID: 5154 RVA: 0x000C314C File Offset: 0x000C134C
		public override void Load(ValuesDictionary valuesDictionary, IdToEntityMap idToEntityMap)
		{
			this.m_subsystemTime = base.Project.FindSubsystem<SubsystemTime>(true);
			this.m_componentCreature = base.Entity.FindComponent<ComponentCreature>(true);
			this.m_stateMachine.AddState("Inactive", delegate
			{
				this.m_importanceLevel = this.m_random.Float(0f, 1f);
			}, delegate
			{
				if (this.m_componentCreature.ComponentBody.StandingOnValue != null && this.m_random.Float(0f, 1f) < 0.05f * this.m_subsystemTime.GameTimeDelta)
				{
					this.m_importanceLevel = this.m_random.Float(1f, 5f);
				}
				if (this.IsActive)
				{
					this.m_stateMachine.TransitionTo("LookAround");
				}
			}, null);
			this.m_stateMachine.AddState("LookAround", delegate
			{
				this.m_lookAroundTime = this.m_random.Float(8f, 15f);
			}, delegate
			{
				if (!this.IsActive)
				{
					this.m_stateMachine.TransitionTo("Inactive");
				}
				else if (this.m_lookAroundTime <= 0f)
				{
					this.m_importanceLevel = 0f;
				}
				else if (this.m_random.Float(0f, 1f) < 0.1f * this.m_subsystemTime.GameTimeDelta)
				{
					this.m_componentCreature.ComponentCreatureSounds.PlayIdleSound(false);
				}
				this.m_componentCreature.ComponentCreatureModel.LookRandomOrder = true;
				this.m_lookAroundTime -= this.m_subsystemTime.GameTimeDelta;
			}, null);
			this.m_stateMachine.TransitionTo("Inactive");
		}

		// Token: 0x04000D0D RID: 3341
		public SubsystemTime m_subsystemTime;

		// Token: 0x04000D0E RID: 3342
		public ComponentCreature m_componentCreature;

		// Token: 0x04000D0F RID: 3343
		public Random m_random = new Random();

		// Token: 0x04000D10 RID: 3344
		public float m_lookAroundTime;

		// Token: 0x04000D11 RID: 3345
		public float m_importanceLevel;
	}
}
