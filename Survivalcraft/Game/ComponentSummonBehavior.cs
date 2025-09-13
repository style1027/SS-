using System;
using Engine;
using GameEntitySystem;
using TemplatesDatabase;

namespace Game
{
	// Token: 0x0200025E RID: 606
	public class ComponentSummonBehavior : ComponentBehavior, IUpdateable
	{
		// Token: 0x170002A6 RID: 678
		// (get) Token: 0x060015D0 RID: 5584 RVA: 0x000CEF0B File Offset: 0x000CD10B
		// (set) Token: 0x060015D1 RID: 5585 RVA: 0x000CEF13 File Offset: 0x000CD113
		public ComponentBody SummonTarget { get; set; }

		// Token: 0x170002A7 RID: 679
		// (get) Token: 0x060015D2 RID: 5586 RVA: 0x000CEF1C File Offset: 0x000CD11C
		public bool IsEnabled
		{
			get
			{
				return this.m_isEnabled;
			}
		}

		// Token: 0x170002A8 RID: 680
		// (get) Token: 0x060015D3 RID: 5587 RVA: 0x000CEF24 File Offset: 0x000CD124
		public UpdateOrder UpdateOrder
		{
			get
			{
				return UpdateOrder.Default;
			}
		}

		// Token: 0x170002A9 RID: 681
		// (get) Token: 0x060015D4 RID: 5588 RVA: 0x000CEF27 File Offset: 0x000CD127
		public override float ImportanceLevel
		{
			get
			{
				return this.m_importanceLevel;
			}
		}

		// Token: 0x060015D5 RID: 5589 RVA: 0x000CEF2F File Offset: 0x000CD12F
		public void Update(float dt)
		{
			this.m_stateMachine.Update();
		}

		// Token: 0x060015D6 RID: 5590 RVA: 0x000CEF3C File Offset: 0x000CD13C
		public override void Load(ValuesDictionary valuesDictionary, IdToEntityMap idToEntityMap)
		{
			this.m_subsystemTime = base.Project.FindSubsystem<SubsystemTime>(true);
			this.m_componentCreature = base.Entity.FindComponent<ComponentCreature>(true);
			this.m_componentPathfinding = base.Entity.FindComponent<ComponentPathfinding>(true);
			this.m_isEnabled = valuesDictionary.GetValue<bool>("IsEnabled");
			this.m_stateMachine.AddState("Inactive", delegate
			{
				this.m_importanceLevel = 0f;
				this.SummonTarget = null;
				this.m_summonedTime = 0.0;
			}, delegate
			{
				if (this.m_isEnabled && this.SummonTarget != null && this.m_summonedTime == 0.0)
				{
					this.m_subsystemTime.QueueGameTimeDelayedExecution(this.m_subsystemTime.GameTime + 0.5, delegate
					{
						this.m_componentCreature.ComponentCreatureSounds.PlayIdleSound(true);
						this.m_importanceLevel = 270f;
						this.m_summonedTime = this.m_subsystemTime.GameTime;
					});
				}
				if (this.IsActive)
				{
					this.m_stateMachine.TransitionTo("FollowTarget");
				}
			}, null);
			this.m_stateMachine.AddState("FollowTarget", delegate
			{
				this.FollowTarget(true);
			}, delegate
			{
				if (!this.IsActive)
				{
					this.m_stateMachine.TransitionTo("Inactive");
				}
				else if (this.SummonTarget == null || this.m_componentPathfinding.IsStuck || this.m_subsystemTime.GameTime - this.m_summonedTime > 30.0)
				{
					this.m_importanceLevel = 0f;
				}
				else if (this.m_componentPathfinding.Destination == null)
				{
					if (this.m_stoppedTime < 0.0)
					{
						this.m_stoppedTime = this.m_subsystemTime.GameTime;
					}
					if (this.m_subsystemTime.GameTime - this.m_stoppedTime > 6.0)
					{
						this.m_importanceLevel = 0f;
					}
				}
				this.FollowTarget(false);
				this.m_componentCreature.ComponentCreatureModel.LookRandomOrder = true;
			}, null);
			this.m_stateMachine.TransitionTo("Inactive");
		}

		// Token: 0x060015D7 RID: 5591 RVA: 0x000CEFF4 File Offset: 0x000CD1F4
		public void FollowTarget(bool noDelay)
		{
			if (this.SummonTarget != null && (noDelay || this.m_random.Float(0f, 1f) < 5f * this.m_subsystemTime.GameTimeDelta))
			{
				float num = Vector3.Distance(this.m_componentCreature.ComponentBody.Position, this.SummonTarget.Position);
				if (num > 4f)
				{
					Vector3 v = Vector3.Normalize(Vector3.Cross(Vector3.UnitY, this.SummonTarget.Position - this.m_componentCreature.ComponentBody.Position));
					v *= 0.75f * (float)((this.GetHashCode() % 2 != 0) ? 1 : -1) * (float)(1 + this.GetHashCode() % 3);
					float speed = MathUtils.Lerp(0.4f, 1f, MathUtils.Saturate(0.25f * (num - 5f)));
					this.m_componentPathfinding.SetDestination(new Vector3?(this.SummonTarget.Position + v), speed, 3.75f, 2000, true, false, true, null);
					this.m_stoppedTime = -1.0;
				}
			}
		}

		// Token: 0x04000E5B RID: 3675
		public SubsystemTime m_subsystemTime;

		// Token: 0x04000E5C RID: 3676
		public ComponentCreature m_componentCreature;

		// Token: 0x04000E5D RID: 3677
		public ComponentPathfinding m_componentPathfinding;

		// Token: 0x04000E5E RID: 3678
		public float m_importanceLevel;

		// Token: 0x04000E5F RID: 3679
		public Game.Random m_random = new Game.Random();

		// Token: 0x04000E60 RID: 3680
		public bool m_isEnabled;

		// Token: 0x04000E61 RID: 3681
		public double m_summonedTime;

		// Token: 0x04000E62 RID: 3682
		public double m_stoppedTime;
	}
}
