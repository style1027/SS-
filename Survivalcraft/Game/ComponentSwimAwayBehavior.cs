using System;
using Engine;
using GameEntitySystem;
using TemplatesDatabase;

namespace Game
{
	// Token: 0x02000260 RID: 608
	public class ComponentSwimAwayBehavior : ComponentBehavior, IUpdateable
	{
		// Token: 0x170002AC RID: 684
		// (get) Token: 0x060015E8 RID: 5608 RVA: 0x000CF6AC File Offset: 0x000CD8AC
		public UpdateOrder UpdateOrder
		{
			get
			{
				return UpdateOrder.Default;
			}
		}

		// Token: 0x170002AD RID: 685
		// (get) Token: 0x060015E9 RID: 5609 RVA: 0x000CF6AF File Offset: 0x000CD8AF
		public override float ImportanceLevel
		{
			get
			{
				return this.m_importanceLevel;
			}
		}

		// Token: 0x060015EA RID: 5610 RVA: 0x000CF6B7 File Offset: 0x000CD8B7
		public void SwimAwayFrom(ComponentBody attacker)
		{
			this.m_attacker = attacker;
			this.m_timeToForgetAttacker = this.m_random.Float(10f, 20f);
		}

		// Token: 0x060015EB RID: 5611 RVA: 0x000CF6DB File Offset: 0x000CD8DB
		public void Update(float dt)
		{
			this.m_stateMachine.Update();
		}

		// Token: 0x060015EC RID: 5612 RVA: 0x000CF6E8 File Offset: 0x000CD8E8
		public override void Load(ValuesDictionary valuesDictionary, IdToEntityMap idToEntityMap)
		{
			this.m_subsystemTerrain = base.Project.FindSubsystem<SubsystemTerrain>(true);
			this.m_subsystemTime = base.Project.FindSubsystem<SubsystemTime>(true);
			this.m_componentCreature = base.Entity.FindComponent<ComponentCreature>(true);
			this.m_componentPathfinding = base.Entity.FindComponent<ComponentPathfinding>(true);
			this.m_componentHerdBehavior = base.Entity.FindComponent<ComponentHerdBehavior>();
			this.m_componentCreature.ComponentHealth.Attacked += delegate(ComponentCreature attacker)
			{
				this.SwimAwayFrom(attacker.ComponentBody);
			};
			this.m_stateMachine.AddState("Inactive", delegate
			{
				this.m_importanceLevel = 0f;
				this.m_attacker = null;
			}, delegate
			{
				if (this.m_attacker != null)
				{
					this.m_timeToForgetAttacker -= this.m_subsystemTime.GameTimeDelta;
					if (this.m_timeToForgetAttacker <= 0f)
					{
						this.m_attacker = null;
					}
				}
				if (this.m_componentCreature.ComponentHealth.HealthChange < 0f)
				{
					this.m_importanceLevel = (float)((this.m_componentCreature.ComponentHealth.Health < 0.33f) ? 300 : 100);
				}
				else if (this.m_attacker != null && Vector3.DistanceSquared(this.m_attacker.Position, this.m_componentCreature.ComponentBody.Position) < 25f)
				{
					this.m_importanceLevel = 100f;
				}
				if (this.IsActive)
				{
					this.m_stateMachine.TransitionTo("SwimmingAway");
				}
			}, null);
			this.m_stateMachine.AddState("SwimmingAway", delegate
			{
				this.m_componentPathfinding.SetDestination(new Vector3?(this.FindSafePlace()), 1f, 1f, 0, false, true, false, null);
			}, delegate
			{
				if (!this.IsActive || this.m_componentPathfinding.Destination == null || this.m_componentPathfinding.IsStuck)
				{
					this.m_stateMachine.TransitionTo("Inactive");
				}
			}, null);
			this.m_stateMachine.TransitionTo("Inactive");
		}

		// Token: 0x060015ED RID: 5613 RVA: 0x000CF7CC File Offset: 0x000CD9CC
		public Vector3 FindSafePlace()
		{
			Vector3 vector = 0.5f * (this.m_componentCreature.ComponentBody.BoundingBox.Min + this.m_componentCreature.ComponentBody.BoundingBox.Max);
			Vector3? herdPosition = (this.m_componentHerdBehavior != null) ? this.m_componentHerdBehavior.FindHerdCenter() : null;
			float num = float.NegativeInfinity;
			Vector3 result = vector;
			for (int i = 0; i < 40; i++)
			{
				Vector2 vector2 = this.m_random.Vector2(1f, 1f);
				float y = 0.4f * this.m_random.Float(-1f, 1f);
				Vector3 v = Vector3.Normalize(new Vector3(vector2.X, y, vector2.Y));
				Vector3 vector3 = vector + this.m_random.Float(10f, 20f) * v;
				TerrainRaycastResult? terrainRaycastResult = this.m_subsystemTerrain.Raycast(vector, vector3, false, false, delegate(int value, float d)
				{
					int num3 = Terrain.ExtractContents(value);
					return !(BlocksManager.Blocks[num3] is WaterBlock);
				});
				Vector3 vector4 = (terrainRaycastResult != null) ? (vector + v * terrainRaycastResult.Value.Distance) : vector3;
				float num2 = this.ScoreSafePlace(vector, vector4, herdPosition);
				if (num2 > num)
				{
					num = num2;
					result = vector4;
				}
			}
			return result;
		}

		// Token: 0x060015EE RID: 5614 RVA: 0x000CF940 File Offset: 0x000CDB40
		public float ScoreSafePlace(Vector3 currentPosition, Vector3 safePosition, Vector3? herdPosition)
		{
			Vector2 vector = new Vector2(currentPosition.X, currentPosition.Z);
			Vector2 vector2 = new Vector2(safePosition.X, safePosition.Z);
			Vector2? vector3 = (herdPosition != null) ? new Vector2?(new Vector2(herdPosition.Value.X, herdPosition.Value.Z)) : null;
			Segment2 s = new Segment2(vector, vector2);
			float num = (vector3 != null) ? Segment2.Distance(s, vector3.Value) : 0f;
			if (this.m_attacker != null)
			{
				Vector3 position = this.m_attacker.Position;
				Vector2 vector4 = new Vector2(position.X, position.Z);
				float num2 = Vector2.Distance(vector4, vector2);
				float num3 = Segment2.Distance(s, vector4);
				return num2 + 1.5f * num3 - num;
			}
			return 1.5f * Vector2.Distance(vector, vector2) - num;
		}

		// Token: 0x04000E69 RID: 3689
		public SubsystemTerrain m_subsystemTerrain;

		// Token: 0x04000E6A RID: 3690
		public SubsystemTime m_subsystemTime;

		// Token: 0x04000E6B RID: 3691
		public ComponentCreature m_componentCreature;

		// Token: 0x04000E6C RID: 3692
		public ComponentPathfinding m_componentPathfinding;

		// Token: 0x04000E6D RID: 3693
		public ComponentHerdBehavior m_componentHerdBehavior;

		// Token: 0x04000E6E RID: 3694
		public Game.Random m_random = new Game.Random();

		// Token: 0x04000E6F RID: 3695
		public float m_importanceLevel;

		// Token: 0x04000E70 RID: 3696
		public ComponentFrame m_attacker;

		// Token: 0x04000E71 RID: 3697
		public float m_timeToForgetAttacker;
	}
}
