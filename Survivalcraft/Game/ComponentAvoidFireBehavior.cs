using System;
using Engine;
using GameEntitySystem;
using TemplatesDatabase;

namespace Game
{
	// Token: 0x02000212 RID: 530
	public class ComponentAvoidFireBehavior : ComponentBehavior, IUpdateable
	{
		// Token: 0x17000138 RID: 312
		// (get) Token: 0x0600109E RID: 4254 RVA: 0x000A5106 File Offset: 0x000A3306
		public UpdateOrder UpdateOrder
		{
			get
			{
				return UpdateOrder.Default;
			}
		}

		// Token: 0x17000139 RID: 313
		// (get) Token: 0x0600109F RID: 4255 RVA: 0x000A5109 File Offset: 0x000A3309
		public override float ImportanceLevel
		{
			get
			{
				return this.m_importanceLevel;
			}
		}

		// Token: 0x1700013A RID: 314
		// (get) Token: 0x060010A0 RID: 4256 RVA: 0x000A5111 File Offset: 0x000A3311
		public override string DebugInfo
		{
			get
			{
				if (this.m_ignoreFireUntil >= this.m_subsystemTime.GameTime)
				{
					return string.Empty;
				}
				return string.Format("ifu={0:0}", this.m_ignoreFireUntil - this.m_subsystemTime.GameTime);
			}
		}

		// Token: 0x060010A1 RID: 4257 RVA: 0x000A514D File Offset: 0x000A334D
		public void Update(float dt)
		{
			this.m_stateMachine.Update();
		}

		// Token: 0x060010A2 RID: 4258 RVA: 0x000A515C File Offset: 0x000A335C
		public override void Load(ValuesDictionary valuesDictionary, IdToEntityMap idToEntityMap)
		{
			this.m_subsystemTime = base.Project.FindSubsystem<SubsystemTime>(true);
			this.m_subsystemSky = base.Project.FindSubsystem<SubsystemSky>(true);
			this.m_componentCreature = base.Entity.FindComponent<ComponentCreature>(true);
			this.m_componentPathfinding = base.Entity.FindComponent<ComponentPathfinding>(true);
			this.m_subsystemCampfireBlockBehavior = base.Project.FindSubsystem<SubsystemCampfireBlockBehavior>(true);
			this.m_dayRange = valuesDictionary.GetValue<float>("DayRange");
			this.m_nightRange = valuesDictionary.GetValue<float>("NightRange");
			this.m_periodicEventOffset = this.m_random.Float(0f, 10f);
			this.m_stateMachine.AddState("Inactive", delegate
			{
				this.m_importanceLevel = 0f;
				this.m_target = null;
			}, delegate
			{
				if (this.IsActive)
				{
					this.m_stateMachine.TransitionTo((this.m_importanceLevel < 10f) ? "Circle" : "Move");
					return;
				}
				if (this.m_subsystemTime.PeriodicGameTimeEvent(1.0, (double)this.m_periodicEventOffset))
				{
					float targetScore;
					this.m_target = this.FindTarget(out targetScore);
					if (this.m_target != null)
					{
						if (this.m_random.Float(0f, 1f) < 0.015f)
						{
							this.m_ignoreFireUntil = this.m_subsystemTime.GameTime + 20.0;
						}
						Vector3.Distance(this.m_target.Value, this.m_componentCreature.ComponentBody.Position);
						this.m_importanceLevel = ((this.m_subsystemTime.GameTime < this.m_ignoreFireUntil) ? 0f : ((targetScore > 0.5f) ? 250f : this.m_random.Float(1f, 5f)));
						return;
					}
					this.m_importanceLevel = 0f;
				}
			}, null);
			this.m_stateMachine.AddState("Move", delegate
			{
				if (this.m_target != null)
				{
					Vector3 vector2 = Vector3.Normalize(Vector3.Normalize(this.m_componentCreature.ComponentBody.Position - this.m_target.Value) + this.m_random.Vector3(0.5f));
					Vector3 value2 = this.m_componentCreature.ComponentBody.Position + this.m_random.Float(6f, 8f) * Vector3.Normalize(new Vector3(vector2.X, 0f, vector2.Z));
					this.m_componentPathfinding.SetDestination(new Vector3?(value2), this.m_random.Float(0.6f, 0.8f), 1f, 0, false, true, false, null);
				}
			}, delegate
			{
				if (!this.IsActive)
				{
					this.m_stateMachine.TransitionTo("Inactive");
				}
				else if (this.m_target == null || this.m_componentPathfinding.IsStuck || this.m_componentPathfinding.Destination == null || this.ScoreTarget(this.m_target.Value) <= 0f)
				{
					this.m_importanceLevel = 0f;
				}
				if (this.m_random.Float(0f, 1f) < 0.1f * this.m_subsystemTime.GameTimeDelta)
				{
					this.m_componentCreature.ComponentCreatureSounds.PlayIdleSound(true);
				}
				this.m_componentCreature.ComponentCreatureModel.LookRandomOrder = true;
			}, null);
			this.m_stateMachine.AddState("Circle", delegate
			{
				if (this.m_target != null)
				{
					Vector3 vector = Vector3.Cross(Vector3.Normalize(this.m_componentCreature.ComponentBody.Position - this.m_target.Value), Vector3.UnitY) * this.m_circlingDirection;
					Vector3 value = this.m_componentCreature.ComponentBody.Position + this.m_random.Float(6f, 8f) * Vector3.Normalize(new Vector3(vector.X, 0f, vector.Z));
					this.m_componentPathfinding.SetDestination(new Vector3?(value), this.m_random.Float(0.4f, 0.9f), 1f, 0, false, true, false, null);
				}
			}, delegate
			{
				if (!this.IsActive)
				{
					this.m_stateMachine.TransitionTo("Inactive");
				}
				else if (this.m_componentPathfinding.IsStuck)
				{
					this.m_circlingDirection = 0f - this.m_circlingDirection;
					this.m_importanceLevel = 0f;
				}
				else if (this.m_target == null || this.m_componentPathfinding.Destination == null || this.ScoreTarget(this.m_target.Value) <= 0f)
				{
					this.m_importanceLevel = 0f;
				}
				if (this.m_random.Float(0f, 1f) < 0.1f * this.m_subsystemTime.GameTimeDelta)
				{
					this.m_componentCreature.ComponentCreatureSounds.PlayIdleSound(true);
				}
				this.m_componentCreature.ComponentCreatureModel.LookAtOrder = this.m_target;
			}, null);
			this.m_stateMachine.TransitionTo("Inactive");
		}

		// Token: 0x060010A3 RID: 4259 RVA: 0x000A528C File Offset: 0x000A348C
		public Vector3? FindTarget(out float targetScore)
		{
			Vector3 position = this.m_componentCreature.ComponentBody.Position;
			Vector3? result = null;
			float num = 0f;
			foreach (Point3 campfire in this.m_subsystemCampfireBlockBehavior.Campfires)
			{
				Vector3 vector = new Vector3((float)campfire.X, (float)campfire.Y, (float)campfire.Z);
				float num2 = this.ScoreTarget(vector);
				if (num2 > num)
				{
					num = num2;
					result = new Vector3?(vector);
				}
			}
			targetScore = num;
			return result;
		}

		// Token: 0x060010A4 RID: 4260 RVA: 0x000A5338 File Offset: 0x000A3538
		public float ScoreTarget(Vector3 target)
		{
			float num = (this.m_subsystemSky.SkyLightIntensity > 0.2f) ? this.m_dayRange : this.m_nightRange;
			if (num > 0f)
			{
				float num2 = Vector3.Distance(target, this.m_componentCreature.ComponentBody.Position);
				return MathUtils.Saturate(1f - num2 / num);
			}
			return 0f;
		}

		// Token: 0x040009F4 RID: 2548
		public SubsystemTime m_subsystemTime;

		// Token: 0x040009F5 RID: 2549
		public SubsystemSky m_subsystemSky;

		// Token: 0x040009F6 RID: 2550
		public SubsystemCampfireBlockBehavior m_subsystemCampfireBlockBehavior;

		// Token: 0x040009F7 RID: 2551
		public ComponentCreature m_componentCreature;

		// Token: 0x040009F8 RID: 2552
		public ComponentPathfinding m_componentPathfinding;

		// Token: 0x040009F9 RID: 2553
		public Game.Random m_random = new Game.Random();

		// Token: 0x040009FA RID: 2554
		public float m_importanceLevel;

		// Token: 0x040009FB RID: 2555
		public float m_dayRange;

		// Token: 0x040009FC RID: 2556
		public float m_nightRange;

		// Token: 0x040009FD RID: 2557
		public Vector3? m_target;

		// Token: 0x040009FE RID: 2558
		public float m_circlingDirection = 1f;

		// Token: 0x040009FF RID: 2559
		public float m_periodicEventOffset;

		// Token: 0x04000A00 RID: 2560
		public double m_ignoreFireUntil;
	}
}
