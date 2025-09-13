using System;
using Engine;
using Game.NetWork;
using GameEntitySystem;
using TemplatesDatabase;

namespace Game
{
	// Token: 0x02000229 RID: 553
	public class ComponentDumpRiderBehavior : ComponentBehavior, IUpdateable
	{
		// Token: 0x170001AD RID: 429
		// (get) Token: 0x06001237 RID: 4663 RVA: 0x000B1252 File Offset: 0x000AF452
		public UpdateOrder UpdateOrder
		{
			get
			{
				return UpdateOrder.Default;
			}
		}

		// Token: 0x170001AE RID: 430
		// (get) Token: 0x06001238 RID: 4664 RVA: 0x000B1255 File Offset: 0x000AF455
		public override float ImportanceLevel
		{
			get
			{
				return this.m_importanceLevel;
			}
		}

		// Token: 0x06001239 RID: 4665 RVA: 0x000B125D File Offset: 0x000AF45D
		public void Update(float dt)
		{
			this.m_stateMachine.Update();
		}

		// Token: 0x0600123A RID: 4666 RVA: 0x000B126C File Offset: 0x000AF46C
		public override void Load(ValuesDictionary valuesDictionary, IdToEntityMap idToEntityMap)
		{
			this.m_subsystemTime = base.Project.FindSubsystem<SubsystemTime>(true);
			this.m_componentCreature = base.Entity.FindComponent<ComponentCreature>(true);
			this.m_componentPathfinding = base.Entity.FindComponent<ComponentPathfinding>(true);
			this.m_componentMount = base.Entity.FindComponent<ComponentMount>(true);
			this.m_isEnabled = !base.Entity.ValuesDictionary.DatabaseObject.Name.EndsWith("_Saddled");
			this.m_stateMachine.AddState("Inactive", delegate
			{
				this.m_importanceLevel = 0f;
				this.m_rider = null;
			}, delegate
			{
				if (this.m_isEnabled && this.m_random.Float(0f, 1f) < 1f * this.m_subsystemTime.GameTimeDelta && this.m_componentMount.Rider != null)
				{
					this.m_importanceLevel = 220f;
					this.m_dumpStartTime = this.m_subsystemTime.GameTime;
					this.m_rider = this.m_componentMount.Rider;
				}
				if (this.IsActive)
				{
					this.m_stateMachine.TransitionTo("WildJumping");
				}
			}, null);
			this.m_stateMachine.AddState("WildJumping", delegate
			{
				this.m_componentCreature.ComponentCreatureSounds.PlayPainSound();
				this.m_componentPathfinding.Stop();
			}, delegate
			{
				if (!this.IsActive)
				{
					this.m_stateMachine.TransitionTo("Inactive");
				}
				else if (this.m_componentMount.Rider == null)
				{
					this.m_importanceLevel = 0f;
					this.RunAway();
				}
				if (this.m_random.Float(0f, 1f) < 1f * this.m_subsystemTime.GameTimeDelta)
				{
					this.m_componentCreature.ComponentCreatureSounds.PlayPainSound();
				}
				if (this.m_random.Float(0f, 1f) < 3f * this.m_subsystemTime.GameTimeDelta)
				{
					this.m_walkOrder = new Vector2(this.m_random.Float(-0.5f, 0.5f), this.m_random.Float(-0.5f, 1.5f));
				}
				if (this.m_random.Float(0f, 1f) < 2.5f * this.m_subsystemTime.GameTimeDelta)
				{
					this.m_turnOrder.X = this.m_random.Float(-1f, 1f);
				}
				if (this.m_random.Float(0f, 1f) < 2f * this.m_subsystemTime.GameTimeDelta)
				{
					this.m_componentCreature.ComponentLocomotion.JumpOrder = this.m_random.Float(0.9f, 1f);
					if (this.m_componentMount.Rider != null && this.m_subsystemTime.GameTime - this.m_dumpStartTime > 3.0)
					{
						if (this.m_random.Float(0f, 1f) < 0.05f)
						{
							this.m_componentMount.Rider.StartDismounting();
							if (CommonLib.WorkType != WorkType.Client)
							{
								this.m_componentMount.Rider.ComponentCreature.ComponentHealth.Injure(this.m_random.Float(0.05f, 0.2f), this.m_componentCreature, false, "Thrown from a mount");
							}
						}
						if (this.m_random.Float(0f, 1f) < 0.25f && CommonLib.WorkType != WorkType.Client)
						{
							this.m_componentMount.Rider.ComponentCreature.ComponentHealth.Injure(0.05f, this.m_componentCreature, false, "Thrown from a mount");
						}
					}
				}
				if (this.m_random.Float(0f, 1f) < 4f * this.m_subsystemTime.GameTimeDelta)
				{
					this.m_lookOrder = new Vector2(this.m_random.Float(-3f, 3f), this.m_lookOrder.Y);
				}
				if (this.m_random.Float(0f, 1f) < 0.25f * this.m_subsystemTime.GameTimeDelta)
				{
					this.TransitionToRandomDumpingBehavior();
				}
				this.m_componentCreature.ComponentLocomotion.WalkOrder = new Vector2?(this.m_walkOrder);
				this.m_componentCreature.ComponentLocomotion.TurnOrder = this.m_turnOrder;
				this.m_componentCreature.ComponentLocomotion.LookOrder = this.m_lookOrder;
			}, null);
			this.m_stateMachine.AddState("BlindRacing", delegate
			{
				this.m_componentCreature.ComponentCreatureSounds.PlayPainSound();
				this.m_componentPathfinding.SetDestination(new Vector3?(this.m_componentCreature.ComponentBody.Position + new Vector3(this.m_random.Float(-15f, 15f), 0f, this.m_random.Float(-15f, 15f))), 1f, 2f, 0, false, true, false, null);
			}, delegate
			{
				if (!this.IsActive)
				{
					this.m_stateMachine.TransitionTo("Inactive");
				}
				else if (this.m_componentMount.Rider == null)
				{
					this.m_importanceLevel = 0f;
					this.RunAway();
				}
				else if (this.m_componentPathfinding.Destination == null || this.m_componentPathfinding.IsStuck)
				{
					this.TransitionToRandomDumpingBehavior();
				}
				if (this.m_random.Float(0f, 1f) < 0.5f * this.m_subsystemTime.GameTimeDelta)
				{
					this.m_componentCreature.ComponentLocomotion.JumpOrder = 1f;
					this.m_componentCreature.ComponentCreatureSounds.PlayPainSound();
				}
			}, null);
			this.m_stateMachine.AddState("Stupor", delegate
			{
				this.m_componentCreature.ComponentCreatureSounds.PlayPainSound();
				this.m_componentPathfinding.Stop();
			}, delegate
			{
				if (!this.IsActive)
				{
					this.m_stateMachine.TransitionTo("Inactive");
				}
				else if (this.m_componentMount.Rider == null)
				{
					this.m_importanceLevel = 0f;
				}
				if (this.m_subsystemTime.PeriodicGameTimeEvent(2.0, 0.0))
				{
					this.TransitionToRandomDumpingBehavior();
				}
			}, null);
			this.m_stateMachine.TransitionTo("Inactive");
		}

		// Token: 0x0600123B RID: 4667 RVA: 0x000B13A0 File Offset: 0x000AF5A0
		public void TransitionToRandomDumpingBehavior()
		{
			float num = this.m_random.Float(0f, 1f);
			if (num < 0.5f)
			{
				this.m_stateMachine.TransitionTo("WildJumping");
				return;
			}
			if (num < 0.8f)
			{
				this.m_stateMachine.TransitionTo("BlindRacing");
				return;
			}
			this.m_stateMachine.TransitionTo("Stupor");
		}

		// Token: 0x0600123C RID: 4668 RVA: 0x000B1405 File Offset: 0x000AF605
		public void RunAway()
		{
			if (this.m_rider != null)
			{
				ComponentRunAwayBehavior componentRunAwayBehavior = base.Entity.FindComponent<ComponentRunAwayBehavior>();
				if (componentRunAwayBehavior == null)
				{
					return;
				}
				componentRunAwayBehavior.RunAwayFrom(this.m_rider.ComponentCreature.ComponentBody);
			}
		}

		// Token: 0x04000B3E RID: 2878
		public SubsystemTime m_subsystemTime;

		// Token: 0x04000B3F RID: 2879
		public ComponentCreature m_componentCreature;

		// Token: 0x04000B40 RID: 2880
		public ComponentPathfinding m_componentPathfinding;

		// Token: 0x04000B41 RID: 2881
		public ComponentMount m_componentMount;

		// Token: 0x04000B42 RID: 2882
		public float m_importanceLevel;

		// Token: 0x04000B43 RID: 2883
		public bool m_isEnabled;

		// Token: 0x04000B44 RID: 2884
		public Game.Random m_random = new Game.Random();

		// Token: 0x04000B45 RID: 2885
		public ComponentRider m_rider;

		// Token: 0x04000B46 RID: 2886
		public double m_dumpStartTime;

		// Token: 0x04000B47 RID: 2887
		public Vector2 m_walkOrder;

		// Token: 0x04000B48 RID: 2888
		public Vector2 m_turnOrder;

		// Token: 0x04000B49 RID: 2889
		public Vector2 m_lookOrder;
	}
}
