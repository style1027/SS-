using System;
using Engine;
using Game.NetWork;
using GameEntitySystem;
using TemplatesDatabase;

namespace Game
{
	// Token: 0x0200025C RID: 604
	public class ComponentSteedBehavior : ComponentBehavior, IUpdateable
	{
		// Token: 0x1700029E RID: 670
		// (get) Token: 0x060015B4 RID: 5556 RVA: 0x000CE453 File Offset: 0x000CC653
		// (set) Token: 0x060015B5 RID: 5557 RVA: 0x000CE45B File Offset: 0x000CC65B
		public int SpeedOrder { get; set; }

		// Token: 0x1700029F RID: 671
		// (get) Token: 0x060015B6 RID: 5558 RVA: 0x000CE464 File Offset: 0x000CC664
		// (set) Token: 0x060015B7 RID: 5559 RVA: 0x000CE46C File Offset: 0x000CC66C
		public float TurnOrder { get; set; }

		// Token: 0x170002A0 RID: 672
		// (get) Token: 0x060015B8 RID: 5560 RVA: 0x000CE475 File Offset: 0x000CC675
		// (set) Token: 0x060015B9 RID: 5561 RVA: 0x000CE47D File Offset: 0x000CC67D
		public float JumpOrder { get; set; }

		// Token: 0x170002A1 RID: 673
		// (get) Token: 0x060015BA RID: 5562 RVA: 0x000CE486 File Offset: 0x000CC686
		// (set) Token: 0x060015BB RID: 5563 RVA: 0x000CE48E File Offset: 0x000CC68E
		public bool WasOrderIssued { get; set; }

		// Token: 0x170002A2 RID: 674
		// (get) Token: 0x060015BC RID: 5564 RVA: 0x000CE497 File Offset: 0x000CC697
		public UpdateOrder UpdateOrder
		{
			get
			{
				return UpdateOrder.Default;
			}
		}

		// Token: 0x170002A3 RID: 675
		// (get) Token: 0x060015BD RID: 5565 RVA: 0x000CE49A File Offset: 0x000CC69A
		public override float ImportanceLevel
		{
			get
			{
				return this.m_importanceLevel;
			}
		}

		// Token: 0x060015BE RID: 5566 RVA: 0x000CE4A4 File Offset: 0x000CC6A4
		public void Update(float dt)
		{
			this.m_stateMachine.Update();
			if (this.SpeedOrder != 0 || this.TurnOrder != 0f || this.JumpOrder != 0f)
			{
				this.SpeedOrder = 0;
				this.TurnOrder = 0f;
				this.JumpOrder = 0f;
				this.WasOrderIssued = true;
			}
			else
			{
				this.WasOrderIssued = false;
			}
			if (this.m_subsystemTime.PeriodicGameTimeEvent(1.0, (double)((float)(this.GetHashCode() % 100) * 0.01f)))
			{
				this.m_importanceLevel = 0f;
				if (this.m_isEnabled)
				{
					if (this.m_componentMount.Rider != null)
					{
						this.m_importanceLevel = 275f;
					}
					else if (this.FindNearbyRider(7f) != null)
					{
						this.m_importanceLevel = 7f;
					}
				}
			}
			if (!this.IsActive)
			{
				this.m_stateMachine.TransitionTo("Inactive");
			}
		}

		// Token: 0x060015BF RID: 5567 RVA: 0x000CE590 File Offset: 0x000CC790
		public override void Load(ValuesDictionary valuesDictionary, IdToEntityMap idToEntityMap)
		{
			this.m_subsystemTime = base.Project.FindSubsystem<SubsystemTime>(true);
			this.m_subsystemBodies = base.Project.FindSubsystem<SubsystemBodies>(true);
			this.m_componentCreature = base.Entity.FindComponent<ComponentCreature>(true);
			this.m_componentPathfinding = base.Entity.FindComponent<ComponentPathfinding>(true);
			this.m_componentMount = base.Entity.FindComponent<ComponentMount>(true);
			this.m_isEnabled = base.Entity.ValuesDictionary.DatabaseObject.Name.EndsWith("_Saddled");
			this.m_stateMachine.AddState("Inactive", null, delegate
			{
				if (this.IsActive)
				{
					this.m_stateMachine.TransitionTo("Wait");
				}
			}, null);
			this.m_stateMachine.AddState("Wait", delegate
			{
				ComponentRider componentRider = this.FindNearbyRider(6f);
				if (componentRider != null)
				{
					this.m_componentPathfinding.SetDestination(new Vector3?(componentRider.ComponentCreature.ComponentBody.Position), this.m_random.Float(0.2f, 0.3f), 3.25f, 0, false, true, false, null);
					if (this.m_random.Float(0f, 1f) < 0.5f)
					{
						this.m_componentCreature.ComponentCreatureSounds.PlayIdleSound(true);
					}
				}
			}, delegate
			{
				if (this.m_componentMount.Rider != null)
				{
					this.m_stateMachine.TransitionTo("Steed");
				}
				this.m_componentCreature.ComponentCreatureModel.LookRandomOrder = true;
			}, null);
			this.m_stateMachine.AddState("Steed", delegate
			{
				this.m_componentPathfinding.Stop();
				this.m_speed = 0f;
				this.m_speedLevel = 1;
			}, delegate
			{
				this.ProcessRidingOrders();
			}, null);
			this.m_stateMachine.TransitionTo("Inactive");
		}

		// Token: 0x060015C0 RID: 5568 RVA: 0x000CE69C File Offset: 0x000CC89C
		public ComponentRider FindNearbyRider(float range)
		{
			this.m_bodies.Clear();
			this.m_subsystemBodies.FindBodiesAroundPoint(new Vector2(this.m_componentCreature.ComponentBody.Position.X, this.m_componentCreature.ComponentBody.Position.Z), range, this.m_bodies);
			foreach (ComponentBody body in this.m_bodies)
			{
				if (Vector3.DistanceSquared(this.m_componentCreature.ComponentBody.Position, body.Position) < range * range)
				{
					ComponentRider componentRider = body.Entity.FindComponent<ComponentRider>();
					if (componentRider != null)
					{
						return componentRider;
					}
				}
			}
			return null;
		}

		// Token: 0x060015C1 RID: 5569 RVA: 0x000CE76C File Offset: 0x000CC96C
		public void ProcessRidingOrders()
		{
			if (CommonLib.WorkType != WorkType.Local && this.m_componentCreature.ComponentBody.ChildBodies.Count > 0)
			{
				ComponentBody body = this.m_componentCreature.ComponentBody.ChildBodies[0];
				if (body.Player != null && !body.Player.PlayerData.IsMainPlayer)
				{
					return;
				}
			}
			this.m_speedLevel = MathUtils.Clamp(this.m_speedLevel + this.SpeedOrder, 0, this.m_speedLevels.Length - 1);
			if (this.m_speedLevel == this.m_speedLevels.Length - 1 && this.SpeedOrder > 0)
			{
				this.m_timeToSpeedReduction = this.m_random.Float(8f, 12f);
			}
			if (this.m_speedLevel == 0 && this.SpeedOrder < 0)
			{
				this.m_timeToSpeedReduction = 1.25f;
			}
			this.m_timeToSpeedReduction -= this.m_subsystemTime.GameTimeDelta;
			if (this.m_timeToSpeedReduction <= 0f && this.m_speedLevel == this.m_speedLevels.Length - 1)
			{
				this.m_speedLevel--;
				this.m_speedChangeFactor = 0.25f;
			}
			else if (this.m_timeToSpeedReduction <= 0f && this.m_speedLevel == 0)
			{
				this.m_speedLevel = 1;
				this.m_speedChangeFactor = 100f;
			}
			else
			{
				this.m_speedChangeFactor = 100f;
			}
			if (this.m_subsystemTime.PeriodicGameTimeEvent(0.25, 0.0))
			{
				float num = new Vector2(this.m_componentCreature.ComponentBody.CollisionVelocityChange.X, this.m_componentCreature.ComponentBody.CollisionVelocityChange.Z).Length();
				if (this.m_speedLevel == 0 || num < 0.1f || this.m_componentCreature.ComponentBody.Velocity.Length() > MathUtils.Abs(0.5f * this.m_speed * this.m_componentCreature.ComponentLocomotion.WalkSpeed))
				{
					this.m_lastNotBlockedTime = this.m_subsystemTime.GameTime;
				}
				else if (this.m_subsystemTime.GameTime - this.m_lastNotBlockedTime > 0.75)
				{
					this.m_speedLevel = 1;
				}
			}
			this.m_speed += MathUtils.Saturate(this.m_speedChangeFactor * this.m_subsystemTime.GameTimeDelta) * (this.m_speedLevels[this.m_speedLevel] - this.m_speed);
			this.m_turnSpeed += 2f * this.m_subsystemTime.GameTimeDelta * (MathUtils.Clamp(this.TurnOrder, -0.5f, 0.5f) - this.m_turnSpeed);
			this.m_componentCreature.ComponentLocomotion.TurnOrder = new Vector2(this.m_turnSpeed, 0f);
			this.m_componentCreature.ComponentLocomotion.WalkOrder = new Vector2?(new Vector2(0f, this.m_speed));
			if (MathUtils.Abs(this.m_speed) > 0.01f || MathUtils.Abs(this.m_turnSpeed) > 0.01f)
			{
				this.m_componentCreature.ComponentLocomotion.LookOrder = new Vector2(2f * this.m_turnSpeed, 0f) - this.m_componentCreature.ComponentLocomotion.LookAngles;
			}
			this.m_componentCreature.ComponentLocomotion.JumpOrder = MathUtils.Max(this.m_componentCreature.ComponentLocomotion.JumpOrder, this.JumpOrder);
		}

		// Token: 0x04000E3B RID: 3643
		public SubsystemTime m_subsystemTime;

		// Token: 0x04000E3C RID: 3644
		public SubsystemBodies m_subsystemBodies;

		// Token: 0x04000E3D RID: 3645
		public ComponentCreature m_componentCreature;

		// Token: 0x04000E3E RID: 3646
		public ComponentPathfinding m_componentPathfinding;

		// Token: 0x04000E3F RID: 3647
		public ComponentMount m_componentMount;

		// Token: 0x04000E40 RID: 3648
		public float m_importanceLevel;

		// Token: 0x04000E41 RID: 3649
		public bool m_isEnabled;

		// Token: 0x04000E42 RID: 3650
		public Game.Random m_random = new Game.Random();

		// Token: 0x04000E43 RID: 3651
		public DynamicArray<ComponentBody> m_bodies = new DynamicArray<ComponentBody>();

		// Token: 0x04000E44 RID: 3652
		public float[] m_speedLevels = new float[]
		{
			-0.33f,
			0f,
			0.33f,
			0.66f,
			1f
		};

		// Token: 0x04000E45 RID: 3653
		public int m_speedLevel;

		// Token: 0x04000E46 RID: 3654
		public float m_speed;

		// Token: 0x04000E47 RID: 3655
		public float m_turnSpeed;

		// Token: 0x04000E48 RID: 3656
		public float m_speedChangeFactor;

		// Token: 0x04000E49 RID: 3657
		public float m_timeToSpeedReduction;

		// Token: 0x04000E4A RID: 3658
		public double m_lastNotBlockedTime;
	}
}
