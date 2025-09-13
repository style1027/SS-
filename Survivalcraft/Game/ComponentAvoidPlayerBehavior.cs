using System;
using Engine;
using GameEntitySystem;
using TemplatesDatabase;

namespace Game
{
	// Token: 0x02000213 RID: 531
	public class ComponentAvoidPlayerBehavior : ComponentBehavior, IUpdateable
	{
		// Token: 0x1700013B RID: 315
		// (get) Token: 0x060010AC RID: 4268 RVA: 0x000A5847 File Offset: 0x000A3A47
		public UpdateOrder UpdateOrder
		{
			get
			{
				return UpdateOrder.Default;
			}
		}

		// Token: 0x1700013C RID: 316
		// (get) Token: 0x060010AD RID: 4269 RVA: 0x000A584A File Offset: 0x000A3A4A
		public override float ImportanceLevel
		{
			get
			{
				return this.m_importanceLevel;
			}
		}

		// Token: 0x060010AE RID: 4270 RVA: 0x000A5854 File Offset: 0x000A3A54
		public void Update(float dt)
		{
			if (this.m_subsystemTime.GameTime >= this.m_nextUpdateTime)
			{
				this.m_dt = this.m_random.Float(0.4f, 0.6f) + MathUtils.Min((float)(this.m_subsystemTime.GameTime - this.m_nextUpdateTime), 0.1f);
				this.m_nextUpdateTime = this.m_subsystemTime.GameTime + (double)this.m_dt;
				this.m_stateMachine.Update();
			}
		}

		// Token: 0x060010AF RID: 4271 RVA: 0x000A58D4 File Offset: 0x000A3AD4
		public override void Load(ValuesDictionary valuesDictionary, IdToEntityMap idToEntityMap)
		{
			this.m_subsystemTime = base.Project.FindSubsystem<SubsystemTime>(true);
			this.m_subsystemSky = base.Project.FindSubsystem<SubsystemSky>(true);
			this.m_subsystemBodies = base.Project.FindSubsystem<SubsystemBodies>(true);
			this.m_componentCreature = base.Entity.FindComponent<ComponentCreature>(true);
			this.m_componentPathfinding = base.Entity.FindComponent<ComponentPathfinding>(true);
			this.m_dayRange = valuesDictionary.GetValue<float>("DayRange");
			this.m_nightRange = valuesDictionary.GetValue<float>("NightRange");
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
				float targetScore;
				this.m_target = this.FindTarget(out targetScore);
				if (this.m_target != null)
				{
					Vector3.Distance(this.m_target.ComponentBody.Position, this.m_componentCreature.ComponentBody.Position);
					this.SetImportanceLevel(targetScore);
					return;
				}
				this.m_importanceLevel = 0f;
			}, null);
			this.m_stateMachine.AddState("Move", null, delegate
			{
				if (!this.IsActive)
				{
					this.m_stateMachine.TransitionTo("Inactive");
					return;
				}
				if (this.m_target == null || this.m_componentPathfinding.IsStuck || this.m_componentPathfinding.Destination == null)
				{
					this.m_importanceLevel = 0f;
					return;
				}
				float num = this.ScoreTarget(this.m_target);
				this.SetImportanceLevel(num);
				Vector3 vector = Vector3.Normalize(this.m_componentCreature.ComponentBody.Position - this.m_target.ComponentBody.Position);
				Vector3 value = this.m_componentCreature.ComponentBody.Position + 10f * Vector3.Normalize(new Vector3(vector.X, 0f, vector.Z));
				this.m_componentPathfinding.SetDestination(new Vector3?(value), MathUtils.Lerp(0.6f, 1f, num), 1f, 0, false, true, false, null);
				this.m_componentCreature.ComponentCreatureModel.LookRandomOrder = true;
				if (this.m_random.Float(0f, 1f) < 0.1f * this.m_dt)
				{
					this.m_componentCreature.ComponentCreatureSounds.PlayIdleSound(true);
				}
			}, null);
			this.m_stateMachine.TransitionTo("Inactive");
		}

		// Token: 0x060010B0 RID: 4272 RVA: 0x000A59B4 File Offset: 0x000A3BB4
		public void SetImportanceLevel(float score)
		{
			this.m_importanceLevel = MathUtils.Lerp(4f, 8f, MathUtils.Sqrt(score));
		}

		// Token: 0x060010B1 RID: 4273 RVA: 0x000A59D4 File Offset: 0x000A3BD4
		public ComponentCreature FindTarget(out float targetScore)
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
			targetScore = num;
			return result;
		}

		// Token: 0x060010B2 RID: 4274 RVA: 0x000A5A84 File Offset: 0x000A3C84
		public float ScoreTarget(ComponentCreature target)
		{
			float num = (this.m_subsystemSky.SkyLightIntensity > 0.2f) ? this.m_dayRange : this.m_nightRange;
			if (num <= 0f)
			{
				return 0f;
			}
			if (!target.IsAddedToProject || target.ComponentHealth.Health <= 0f || target.Entity.FindComponent<ComponentPlayer>() == null)
			{
				return 0f;
			}
			float num2 = Vector3.Distance(target.ComponentBody.Position, this.m_componentCreature.ComponentBody.Position);
			return MathUtils.Saturate(1f - num2 / num);
		}

		// Token: 0x04000A01 RID: 2561
		public SubsystemTime m_subsystemTime;

		// Token: 0x04000A02 RID: 2562
		public SubsystemSky m_subsystemSky;

		// Token: 0x04000A03 RID: 2563
		public SubsystemBodies m_subsystemBodies;

		// Token: 0x04000A04 RID: 2564
		public ComponentCreature m_componentCreature;

		// Token: 0x04000A05 RID: 2565
		public ComponentPathfinding m_componentPathfinding;

		// Token: 0x04000A06 RID: 2566
		public DynamicArray<ComponentBody> m_componentBodies = new DynamicArray<ComponentBody>();

		// Token: 0x04000A07 RID: 2567
		public Game.Random m_random = new Game.Random();

		// Token: 0x04000A08 RID: 2568
		public float m_importanceLevel;

		// Token: 0x04000A09 RID: 2569
		public float m_dayRange;

		// Token: 0x04000A0A RID: 2570
		public float m_nightRange;

		// Token: 0x04000A0B RID: 2571
		public float m_dt;

		// Token: 0x04000A0C RID: 2572
		public ComponentCreature m_target;

		// Token: 0x04000A0D RID: 2573
		public double m_nextUpdateTime;
	}
}
