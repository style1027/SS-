using System;
using Engine;
using GameEntitySystem;
using TemplatesDatabase;

namespace Game
{
	// Token: 0x0200023A RID: 570
	public class ComponentHerdBehavior : ComponentBehavior, IUpdateable
	{
		// Token: 0x170001F2 RID: 498
		// (get) Token: 0x06001355 RID: 4949 RVA: 0x000BB3E1 File Offset: 0x000B95E1
		// (set) Token: 0x06001356 RID: 4950 RVA: 0x000BB3E9 File Offset: 0x000B95E9
		public string HerdName { get; set; }

		// Token: 0x170001F3 RID: 499
		// (get) Token: 0x06001357 RID: 4951 RVA: 0x000BB3F2 File Offset: 0x000B95F2
		public UpdateOrder UpdateOrder
		{
			get
			{
				return UpdateOrder.Default;
			}
		}

		// Token: 0x170001F4 RID: 500
		// (get) Token: 0x06001358 RID: 4952 RVA: 0x000BB3F5 File Offset: 0x000B95F5
		public override float ImportanceLevel
		{
			get
			{
				return this.m_importanceLevel;
			}
		}

		// Token: 0x06001359 RID: 4953 RVA: 0x000BB400 File Offset: 0x000B9600
		public void CallNearbyCreaturesHelp(ComponentCreature target, float maxRange, float maxChaseTime, bool isPersistent)
		{
			Vector3 position = target.ComponentBody.Position;
			foreach (ComponentCreature creature in this.m_subsystemCreatureSpawn.Creatures)
			{
				if (Vector3.DistanceSquared(position, creature.ComponentBody.Position) < 256f)
				{
					ComponentHerdBehavior componentHerdBehavior = creature.Entity.FindComponent<ComponentHerdBehavior>();
					if (componentHerdBehavior != null && componentHerdBehavior.HerdName == this.HerdName && componentHerdBehavior.m_autoNearbyCreaturesHelp)
					{
						ComponentChaseBehavior componentChaseBehavior = creature.Entity.FindComponent<ComponentChaseBehavior>();
						if (componentChaseBehavior != null && componentChaseBehavior.Target == null)
						{
							componentChaseBehavior.Attack(target, maxRange, maxChaseTime, isPersistent);
						}
					}
				}
			}
			ModsManager.HookAction("CallNearbyCreaturesHelp", delegate(ModLoader modLoader)
			{
				modLoader.CallNearbyCreaturesHelp(this, target, maxRange, maxChaseTime, isPersistent);
				return false;
			});
		}

		// Token: 0x0600135A RID: 4954 RVA: 0x000BB528 File Offset: 0x000B9728
		public Vector3? FindHerdCenter()
		{
			if (string.IsNullOrEmpty(this.HerdName))
			{
				return null;
			}
			Vector3 position = this.m_componentCreature.ComponentBody.Position;
			int num = 0;
			Vector3 zero = Vector3.Zero;
			foreach (ComponentCreature creature in this.m_subsystemCreatureSpawn.Creatures)
			{
				if (creature.ComponentHealth.Health > 0f)
				{
					ComponentHerdBehavior componentHerdBehavior = creature.Entity.FindComponent<ComponentHerdBehavior>();
					if (componentHerdBehavior != null && componentHerdBehavior.HerdName == this.HerdName)
					{
						Vector3 position2 = creature.ComponentBody.Position;
						if (Vector3.DistanceSquared(position, position2) < this.m_herdingRange * this.m_herdingRange)
						{
							zero += position2;
							num++;
						}
					}
				}
			}
			if (num > 0)
			{
				return new Vector3?(zero / (float)num);
			}
			return null;
		}

		// Token: 0x0600135B RID: 4955 RVA: 0x000BB634 File Offset: 0x000B9834
		public void Update(float dt)
		{
			if (string.IsNullOrEmpty(this.m_stateMachine.CurrentState) || !this.IsActive)
			{
				this.m_stateMachine.TransitionTo("Inactive");
			}
			this.m_dt = dt;
			this.m_stateMachine.Update();
		}

		// Token: 0x0600135C RID: 4956 RVA: 0x000BB674 File Offset: 0x000B9874
		public override void Load(ValuesDictionary valuesDictionary, IdToEntityMap idToEntityMap)
		{
			this.m_subsystemTime = base.Project.FindSubsystem<SubsystemTime>(true);
			this.m_subsystemCreatureSpawn = base.Project.FindSubsystem<SubsystemCreatureSpawn>(true);
			this.m_componentCreature = base.Entity.FindComponent<ComponentCreature>(true);
			this.m_componentPathfinding = base.Entity.FindComponent<ComponentPathfinding>(true);
			this.HerdName = valuesDictionary.GetValue<string>("HerdName");
			this.m_herdingRange = valuesDictionary.GetValue<float>("HerdingRange");
			this.m_autoNearbyCreaturesHelp = valuesDictionary.GetValue<bool>("AutoNearbyCreaturesHelp");
			this.m_componentCreature.ComponentHealth.Attacked += delegate(ComponentCreature attacker)
			{
				this.CallNearbyCreaturesHelp(attacker, 20f, 30f, false);
			};
			this.m_stateMachine.AddState("Inactive", null, delegate
			{
				if (this.m_subsystemTime.PeriodicGameTimeEvent(1.0, (double)(1f * ((float)(this.GetHashCode() % 256) / 256f))))
				{
					Vector3? vector2 = this.FindHerdCenter();
					if (vector2 != null)
					{
						float num = Vector3.Distance(vector2.Value, this.m_componentCreature.ComponentBody.Position);
						if (num > 10f)
						{
							this.m_importanceLevel = 1f;
						}
						if (num > 12f)
						{
							this.m_importanceLevel = 3f;
						}
						if (num > 16f)
						{
							this.m_importanceLevel = 50f;
						}
						if (num > 20f)
						{
							this.m_importanceLevel = 250f;
						}
					}
				}
				if (this.IsActive)
				{
					this.m_stateMachine.TransitionTo("Herd");
				}
			}, null);
			this.m_stateMachine.AddState("Stuck", delegate
			{
				this.m_stateMachine.TransitionTo("Herd");
				if (this.m_random.Bool(0.5f))
				{
					this.m_componentCreature.ComponentCreatureSounds.PlayIdleSound(false);
					this.m_importanceLevel = 0f;
				}
			}, null, null);
			this.m_stateMachine.AddState("Herd", delegate
			{
				Vector3? vector = this.FindHerdCenter();
				if (vector != null && Vector3.Distance(this.m_componentCreature.ComponentBody.Position, vector.Value) > 6f)
				{
					float speed = (this.m_importanceLevel > 10f) ? this.m_random.Float(0.9f, 1f) : this.m_random.Float(0.25f, 0.35f);
					int maxPathfindingPositions = (this.m_importanceLevel > 200f) ? 100 : 0;
					this.m_componentPathfinding.SetDestination(new Vector3?(vector.Value), speed, 7f, maxPathfindingPositions, false, true, false, null);
					return;
				}
				this.m_importanceLevel = 0f;
			}, delegate
			{
				this.m_componentCreature.ComponentLocomotion.LookOrder = this.m_look - this.m_componentCreature.ComponentLocomotion.LookAngles;
				if (this.m_componentPathfinding.IsStuck)
				{
					this.m_stateMachine.TransitionTo("Stuck");
				}
				if (this.m_componentPathfinding.Destination == null)
				{
					this.m_importanceLevel = 0f;
				}
				if (this.m_random.Float(0f, 1f) < 0.05f * this.m_dt)
				{
					this.m_componentCreature.ComponentCreatureSounds.PlayIdleSound(false);
				}
				if (this.m_random.Float(0f, 1f) < 1.5f * this.m_dt)
				{
					this.m_look = new Vector2(MathUtils.DegToRad(45f) * this.m_random.Float(-1f, 1f), MathUtils.DegToRad(10f) * this.m_random.Float(-1f, 1f));
				}
			}, null);
		}

		// Token: 0x04000C5E RID: 3166
		public SubsystemCreatureSpawn m_subsystemCreatureSpawn;

		// Token: 0x04000C5F RID: 3167
		public SubsystemTime m_subsystemTime;

		// Token: 0x04000C60 RID: 3168
		public ComponentCreature m_componentCreature;

		// Token: 0x04000C61 RID: 3169
		public ComponentPathfinding m_componentPathfinding;

		// Token: 0x04000C62 RID: 3170
		public float m_dt;

		// Token: 0x04000C63 RID: 3171
		public float m_importanceLevel;

		// Token: 0x04000C64 RID: 3172
		public Game.Random m_random = new Game.Random();

		// Token: 0x04000C65 RID: 3173
		public Vector2 m_look;

		// Token: 0x04000C66 RID: 3174
		public float m_herdingRange;

		// Token: 0x04000C67 RID: 3175
		public bool m_autoNearbyCreaturesHelp;
	}
}
