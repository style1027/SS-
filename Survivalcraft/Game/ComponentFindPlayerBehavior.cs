using System;
using Engine;
using GameEntitySystem;
using TemplatesDatabase;

namespace Game
{
	// Token: 0x0200022B RID: 555
	public class ComponentFindPlayerBehavior : ComponentBehavior, IUpdateable
	{
		// Token: 0x170001B3 RID: 435
		// (get) Token: 0x0600125C RID: 4700 RVA: 0x000B24E2 File Offset: 0x000B06E2
		public UpdateOrder UpdateOrder
		{
			get
			{
				return UpdateOrder.Default;
			}
		}

		// Token: 0x170001B4 RID: 436
		// (get) Token: 0x0600125D RID: 4701 RVA: 0x000B24E5 File Offset: 0x000B06E5
		public override float ImportanceLevel
		{
			get
			{
				return this.m_importanceLevel;
			}
		}

		// Token: 0x0600125E RID: 4702 RVA: 0x000B24F0 File Offset: 0x000B06F0
		public void Update(float dt)
		{
			if (this.m_subsystemTime.GameTime >= this.m_nextUpdateTime)
			{
				this.m_dt = this.m_random.Float(1.25f, 1.75f) + MathUtils.Min((float)(this.m_subsystemTime.GameTime - this.m_nextUpdateTime), 0.1f);
				this.m_nextUpdateTime = this.m_subsystemTime.GameTime + (double)this.m_dt;
				this.m_stateMachine.Update();
			}
		}

		// Token: 0x0600125F RID: 4703 RVA: 0x000B2570 File Offset: 0x000B0770
		public override void Load(ValuesDictionary valuesDictionary, IdToEntityMap idToEntityMap)
		{
			this.m_subsystemGameInfo = base.Project.FindSubsystem<SubsystemGameInfo>(true);
			this.m_subsystemTime = base.Project.FindSubsystem<SubsystemTime>(true);
			this.m_subsystemSky = base.Project.FindSubsystem<SubsystemSky>(true);
			this.m_subsystemBodies = base.Project.FindSubsystem<SubsystemBodies>(true);
			this.m_componentCreature = base.Entity.FindComponent<ComponentCreature>(true);
			this.m_componentPathfinding = base.Entity.FindComponent<ComponentPathfinding>(true);
			this.m_dayRange = valuesDictionary.GetValue<float>("DayRange");
			this.m_nightRange = valuesDictionary.GetValue<float>("NightRange");
			this.m_minRange = valuesDictionary.GetValue<float>("MinRange");
			this.m_stateMachine.AddState("Inactive", delegate
			{
				this.m_importanceLevel = 0f;
				this.m_target = null;
			}, delegate
			{
				if (this.IsActive)
				{
					this.m_stateMachine.TransitionTo("Move");
				}
				if (this.m_subsystemGameInfo.WorldSettings.GameMode > GameMode.Harmless)
				{
					this.m_target = this.FindTarget();
					if (this.m_target != null)
					{
						ComponentPlayer componentPlayer = this.m_target.Entity.FindComponent<ComponentPlayer>();
						if (componentPlayer != null && componentPlayer.ComponentSleep.IsSleeping)
						{
							this.m_importanceLevel = 5f;
							return;
						}
						if (this.m_random.Float(0f, 1f) < 0.05f * this.m_dt)
						{
							this.m_importanceLevel = this.m_random.Float(1f, 4f);
							return;
						}
					}
					else
					{
						this.m_importanceLevel = 0f;
					}
				}
			}, null);
			this.m_stateMachine.AddState("Move", delegate
			{
				if (this.m_target != null)
				{
					this.m_componentPathfinding.SetDestination(new Vector3?(this.m_target.ComponentBody.Position), this.m_random.Float(0.5f, 0.7f), this.m_minRange, 500, true, true, false, null);
				}
			}, delegate
			{
				if (!this.IsActive)
				{
					this.m_stateMachine.TransitionTo("Inactive");
				}
				else if (this.m_target == null || this.m_componentPathfinding.IsStuck || this.m_componentPathfinding.Destination == null || this.ScoreTarget(this.m_target) <= 0f)
				{
					this.m_importanceLevel = 0f;
				}
				if (this.m_random.Float(0f, 1f) < 0.1f * this.m_dt)
				{
					this.m_componentCreature.ComponentCreatureSounds.PlayIdleSound(true);
				}
				this.m_componentCreature.ComponentCreatureModel.LookRandomOrder = true;
			}, null);
			this.m_stateMachine.TransitionTo("Inactive");
		}

		// Token: 0x06001260 RID: 4704 RVA: 0x000B2680 File Offset: 0x000B0880
		public ComponentCreature FindTarget()
		{
			Vector3 position = this.m_componentCreature.ComponentBody.Position;
			ComponentCreature result = null;
			float num = 0f;
			this.m_componentBodies.Clear();
			this.m_subsystemBodies.FindBodiesAroundPoint(new Vector2(position.X, position.Z), MathUtils.Max(this.m_nightRange, this.m_dayRange), this.m_componentBodies);
			for (int i = 0; i < this.m_componentBodies.Count; i++)
			{
				ComponentCreature componentCreature = this.m_componentBodies.Array[i].Entity.FindComponent<ComponentCreature>();
				if (componentCreature != null)
				{
					float num2 = this.ScoreTarget(componentCreature);
					if (num2 > num)
					{
						num = num2;
						result = componentCreature;
					}
				}
			}
			return result;
		}

		// Token: 0x06001261 RID: 4705 RVA: 0x000B2730 File Offset: 0x000B0930
		public float ScoreTarget(ComponentCreature target)
		{
			float num = (this.m_subsystemSky.SkyLightIntensity > 0.2f) ? this.m_dayRange : this.m_nightRange;
			if (!target.IsAddedToProject || target.ComponentHealth.Health <= 0f || target.Entity.FindComponent<ComponentPlayer>() == null)
			{
				return 0f;
			}
			float num2 = Vector3.DistanceSquared(target.ComponentBody.Position, this.m_componentCreature.ComponentBody.Position);
			if (num2 < this.m_minRange * this.m_minRange)
			{
				return 0f;
			}
			return num * num - num2;
		}

		// Token: 0x04000B5B RID: 2907
		public SubsystemGameInfo m_subsystemGameInfo;

		// Token: 0x04000B5C RID: 2908
		public SubsystemTime m_subsystemTime;

		// Token: 0x04000B5D RID: 2909
		public SubsystemSky m_subsystemSky;

		// Token: 0x04000B5E RID: 2910
		public SubsystemBodies m_subsystemBodies;

		// Token: 0x04000B5F RID: 2911
		public ComponentCreature m_componentCreature;

		// Token: 0x04000B60 RID: 2912
		public ComponentPathfinding m_componentPathfinding;

		// Token: 0x04000B61 RID: 2913
		public DynamicArray<ComponentBody> m_componentBodies = new DynamicArray<ComponentBody>();

		// Token: 0x04000B62 RID: 2914
		public Game.Random m_random = new Game.Random();

		// Token: 0x04000B63 RID: 2915
		public float m_importanceLevel;

		// Token: 0x04000B64 RID: 2916
		public float m_dayRange;

		// Token: 0x04000B65 RID: 2917
		public float m_nightRange;

		// Token: 0x04000B66 RID: 2918
		public float m_minRange;

		// Token: 0x04000B67 RID: 2919
		public float m_dt;

		// Token: 0x04000B68 RID: 2920
		public ComponentCreature m_target;

		// Token: 0x04000B69 RID: 2921
		public double m_nextUpdateTime;
	}
}
