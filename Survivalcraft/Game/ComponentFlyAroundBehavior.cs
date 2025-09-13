using System;
using Engine;
using GameEntitySystem;
using TemplatesDatabase;

namespace Game
{
	// Token: 0x02000231 RID: 561
	public class ComponentFlyAroundBehavior : ComponentBehavior, IUpdateable
	{
		// Token: 0x170001BF RID: 447
		// (get) Token: 0x06001297 RID: 4759 RVA: 0x000B55B6 File Offset: 0x000B37B6
		public UpdateOrder UpdateOrder
		{
			get
			{
				return UpdateOrder.Default;
			}
		}

		// Token: 0x170001C0 RID: 448
		// (get) Token: 0x06001298 RID: 4760 RVA: 0x000B55B9 File Offset: 0x000B37B9
		public override float ImportanceLevel
		{
			get
			{
				return this.m_importanceLevel;
			}
		}

		// Token: 0x06001299 RID: 4761 RVA: 0x000B55C4 File Offset: 0x000B37C4
		public void Update(float dt)
		{
			if (string.IsNullOrEmpty(this.m_stateMachine.CurrentState))
			{
				this.m_stateMachine.TransitionTo("Inactive");
			}
			if (this.m_random.Float(0f, 1f) < 0.05f * dt)
			{
				this.m_importanceLevel = this.m_random.Float(1f, 2f);
			}
			if (this.IsActive)
			{
				this.m_stateMachine.Update();
				return;
			}
			this.m_stateMachine.TransitionTo("Inactive");
		}

		// Token: 0x0600129A RID: 4762 RVA: 0x000B5650 File Offset: 0x000B3850
		public override void Load(ValuesDictionary valuesDictionary, IdToEntityMap idToEntityMap)
		{
			this.m_subsystemTerrain = base.Project.FindSubsystem<SubsystemTerrain>(true);
			this.m_componentCreature = base.Entity.FindComponent<ComponentCreature>(true);
			this.m_componentPathfinding = base.Entity.FindComponent<ComponentPathfinding>(true);
			this.m_stateMachine.AddState("Inactive", null, delegate
			{
				if (this.IsActive)
				{
					this.m_stateMachine.TransitionTo("Fly");
				}
			}, null);
			this.m_stateMachine.AddState("Stuck", delegate
			{
				this.m_stateMachine.TransitionTo("Fly");
				if (this.m_random.Float(0f, 1f) < 0.5f)
				{
					this.m_componentCreature.ComponentCreatureSounds.PlayIdleSound(false);
					this.m_importanceLevel = 1f;
				}
			}, null, null);
			this.m_stateMachine.AddState("Fly", delegate
			{
				this.m_angle = this.m_random.Float(0f, 6.2831855f);
				this.m_componentPathfinding.Stop();
			}, delegate
			{
				Vector3 position = this.m_componentCreature.ComponentBody.Position;
				if (this.m_componentPathfinding.Destination == null)
				{
					float num = (this.m_random.Float(0f, 1f) < 0.2f) ? this.m_random.Float(0.4f, 0.6f) : (0f - this.m_random.Float(0.4f, 0.6f));
					this.m_angle = MathUtils.NormalizeAngle(this.m_angle + num);
					Vector2 vector = Vector2.CreateFromAngle(this.m_angle);
					Vector3 value = position + new Vector3(vector.X, 0f, vector.Y) * 10f;
					value.Y = this.EstimateHeight(new Vector2(value.X, value.Z), 8) + this.m_random.Float(3f, 5f);
					this.m_componentPathfinding.SetDestination(new Vector3?(value), this.m_random.Float(0.6f, 1.05f), 6f, 0, false, true, false, null);
					if (this.m_random.Float(0f, 1f) < 0.15f)
					{
						this.m_componentCreature.ComponentCreatureSounds.PlayIdleSound(false);
						return;
					}
				}
				else if (this.m_componentPathfinding.IsStuck)
				{
					this.m_stateMachine.TransitionTo("Stuck");
				}
			}, null);
		}

		// Token: 0x0600129B RID: 4763 RVA: 0x000B56F8 File Offset: 0x000B38F8
		public float EstimateHeight(Vector2 position, int radius)
		{
			int num = 0;
			for (int i = 0; i < 15; i++)
			{
				int x = Terrain.ToCell(position.X) + this.m_random.Int(-radius, radius);
				int z = Terrain.ToCell(position.Y) + this.m_random.Int(-radius, radius);
				num = MathUtils.Max(num, this.m_subsystemTerrain.Terrain.GetTopHeight(x, z));
			}
			return (float)num;
		}

		// Token: 0x04000BB5 RID: 2997
		public SubsystemTerrain m_subsystemTerrain;

		// Token: 0x04000BB6 RID: 2998
		public ComponentCreature m_componentCreature;

		// Token: 0x04000BB7 RID: 2999
		public ComponentPathfinding m_componentPathfinding;

		// Token: 0x04000BB8 RID: 3000
		public float m_angle;

		// Token: 0x04000BB9 RID: 3001
		public float m_importanceLevel = 1f;

		// Token: 0x04000BBA RID: 3002
		public Game.Random m_random = new Game.Random();
	}
}
