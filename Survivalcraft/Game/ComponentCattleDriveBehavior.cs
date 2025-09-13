using System;
using Engine;
using GameEntitySystem;
using TemplatesDatabase;

namespace Game
{
	// Token: 0x0200021B RID: 539
	public class ComponentCattleDriveBehavior : ComponentBehavior, IUpdateable, INoiseListener
	{
		// Token: 0x1700016B RID: 363
		// (get) Token: 0x06001141 RID: 4417 RVA: 0x000AB150 File Offset: 0x000A9350
		public UpdateOrder UpdateOrder
		{
			get
			{
				return UpdateOrder.Default;
			}
		}

		// Token: 0x1700016C RID: 364
		// (get) Token: 0x06001142 RID: 4418 RVA: 0x000AB153 File Offset: 0x000A9353
		public override float ImportanceLevel
		{
			get
			{
				return this.m_importanceLevel;
			}
		}

		// Token: 0x06001143 RID: 4419 RVA: 0x000AB15C File Offset: 0x000A935C
		public void HearNoise(ComponentBody sourceBody, Vector3 sourcePosition, float loudness)
		{
			if (loudness >= 0.5f)
			{
				Vector3 v = this.m_componentCreature.ComponentBody.Position - sourcePosition;
				this.m_driveVector += Vector3.Normalize(v) * MathUtils.Max(8f - 0.25f * v.Length(), 1f);
				float num = 12f + this.m_random.Float(0f, 3f);
				if (this.m_driveVector.Length() > num)
				{
					this.m_driveVector = num * Vector3.Normalize(this.m_driveVector);
				}
			}
		}

		// Token: 0x06001144 RID: 4420 RVA: 0x000AB205 File Offset: 0x000A9405
		public void Update(float dt)
		{
			this.m_stateMachine.Update();
		}

		// Token: 0x06001145 RID: 4421 RVA: 0x000AB214 File Offset: 0x000A9414
		public override void Load(ValuesDictionary valuesDictionary, IdToEntityMap idToEntityMap)
		{
			this.m_subsystemTime = base.Project.FindSubsystem<SubsystemTime>(true);
			this.m_subsystemCreatureSpawn = base.Project.FindSubsystem<SubsystemCreatureSpawn>(true);
			this.m_componentCreature = base.Entity.FindComponent<ComponentCreature>(true);
			this.m_componentPathfinding = base.Entity.FindComponent<ComponentPathfinding>(true);
			this.m_componentHerdBehavior = base.Entity.FindComponent<ComponentHerdBehavior>(true);
			this.m_stateMachine.AddState("Inactive", delegate
			{
				this.m_importanceLevel = 0f;
				this.m_driveVector = Vector3.Zero;
			}, delegate
			{
				if (this.IsActive)
				{
					this.m_stateMachine.TransitionTo("Drive");
				}
				if (this.m_driveVector.Length() > 3f)
				{
					this.m_importanceLevel = 7f;
				}
				this.FadeDriveVector();
			}, null);
			this.m_stateMachine.AddState("Drive", delegate
			{
			}, delegate
			{
				if (!this.IsActive)
				{
					this.m_stateMachine.TransitionTo("Inactive");
				}
				if (this.m_driveVector.LengthSquared() < 1f || this.m_componentPathfinding.IsStuck)
				{
					this.m_importanceLevel = 0f;
				}
				if (this.m_random.Float(0f, 1f) < 0.1f * this.m_subsystemTime.GameTimeDelta)
				{
					this.m_componentCreature.ComponentCreatureSounds.PlayIdleSound(true);
				}
				if (this.m_random.Float(0f, 1f) < 3f * this.m_subsystemTime.GameTimeDelta)
				{
					Vector3 v = this.CalculateDriveDirectionAndSpeed();
					float speed = MathUtils.Saturate(0.2f * v.Length());
					this.m_componentPathfinding.SetDestination(new Vector3?(this.m_componentCreature.ComponentBody.Position + 15f * Vector3.Normalize(v)), speed, 5f, 0, false, true, false, null);
				}
				this.FadeDriveVector();
			}, null);
			this.m_stateMachine.TransitionTo("Inactive");
		}

		// Token: 0x06001146 RID: 4422 RVA: 0x000AB2F0 File Offset: 0x000A94F0
		public void FadeDriveVector()
		{
			float num = this.m_driveVector.Length();
			if (num > 0.1f)
			{
				this.m_driveVector -= this.m_subsystemTime.GameTimeDelta * this.m_driveVector / num;
			}
		}

		// Token: 0x06001147 RID: 4423 RVA: 0x000AB340 File Offset: 0x000A9540
		public Vector3 CalculateDriveDirectionAndSpeed()
		{
			int num = 1;
			Vector3 position = this.m_componentCreature.ComponentBody.Position;
			Vector3 v = position;
			Vector3 driveVector = this.m_driveVector;
			foreach (ComponentCreature creature in this.m_subsystemCreatureSpawn.Creatures)
			{
				if (creature != this.m_componentCreature && creature.ComponentHealth.Health > 0f)
				{
					ComponentCattleDriveBehavior componentCattleDriveBehavior = creature.Entity.FindComponent<ComponentCattleDriveBehavior>();
					if (componentCattleDriveBehavior != null && componentCattleDriveBehavior.m_componentHerdBehavior.HerdName == this.m_componentHerdBehavior.HerdName)
					{
						Vector3 position2 = creature.ComponentBody.Position;
						if (Vector3.DistanceSquared(position, position2) < 625f)
						{
							v += position2;
							driveVector += componentCattleDriveBehavior.m_driveVector;
							num++;
						}
					}
				}
			}
			v /= (float)num;
			driveVector /= (float)num;
			Vector3 v2 = v - position;
			float s = MathUtils.Max(1.5f * v2.Length() - 3f, 0f);
			return 0.33f * this.m_driveVector + 0.66f * driveVector + s * Vector3.Normalize(v2);
		}

		// Token: 0x04000A75 RID: 2677
		public SubsystemTime m_subsystemTime;

		// Token: 0x04000A76 RID: 2678
		public SubsystemCreatureSpawn m_subsystemCreatureSpawn;

		// Token: 0x04000A77 RID: 2679
		public ComponentCreature m_componentCreature;

		// Token: 0x04000A78 RID: 2680
		public ComponentPathfinding m_componentPathfinding;

		// Token: 0x04000A79 RID: 2681
		public ComponentHerdBehavior m_componentHerdBehavior;

		// Token: 0x04000A7A RID: 2682
		public Game.Random m_random = new Game.Random();

		// Token: 0x04000A7B RID: 2683
		public float m_importanceLevel;

		// Token: 0x04000A7C RID: 2684
		public Vector3 m_driveVector;
	}
}
