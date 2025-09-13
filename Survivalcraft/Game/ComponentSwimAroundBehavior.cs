using System;
using Engine;
using GameEntitySystem;
using TemplatesDatabase;

namespace Game
{
	// Token: 0x0200025F RID: 607
	public class ComponentSwimAroundBehavior : ComponentBehavior, IUpdateable
	{
		// Token: 0x170002AA RID: 682
		// (get) Token: 0x060015DE RID: 5598 RVA: 0x000CF2E4 File Offset: 0x000CD4E4
		public UpdateOrder UpdateOrder
		{
			get
			{
				return UpdateOrder.Default;
			}
		}

		// Token: 0x170002AB RID: 683
		// (get) Token: 0x060015DF RID: 5599 RVA: 0x000CF2E7 File Offset: 0x000CD4E7
		public override float ImportanceLevel
		{
			get
			{
				return this.m_importanceLevel;
			}
		}

		// Token: 0x060015E0 RID: 5600 RVA: 0x000CF2F0 File Offset: 0x000CD4F0
		public void Update(float dt)
		{
			if (string.IsNullOrEmpty(this.m_stateMachine.CurrentState))
			{
				this.m_stateMachine.TransitionTo("Inactive");
			}
			if (this.m_random.Float(0f, 1f) < 0.05f * dt)
			{
				this.m_importanceLevel = this.m_random.Float(1f, 3f);
			}
			if (this.IsActive)
			{
				this.m_stateMachine.Update();
				return;
			}
			this.m_stateMachine.TransitionTo("Inactive");
		}

		// Token: 0x060015E1 RID: 5601 RVA: 0x000CF37C File Offset: 0x000CD57C
		public override void Load(ValuesDictionary valuesDictionary, IdToEntityMap idToEntityMap)
		{
			this.m_subsystemTerrain = base.Project.FindSubsystem<SubsystemTerrain>(true);
			this.m_componentCreature = base.Entity.FindComponent<ComponentCreature>(true);
			this.m_componentPathfinding = base.Entity.FindComponent<ComponentPathfinding>(true);
			this.m_stateMachine.AddState("Inactive", null, delegate
			{
				if (this.IsActive)
				{
					this.m_stateMachine.TransitionTo("Swim");
				}
			}, null);
			this.m_stateMachine.AddState("Stuck", delegate
			{
				if (this.m_random.Float(0f, 1f) < 0.5f)
				{
					this.m_importanceLevel = 1f;
				}
				this.m_stateMachine.TransitionTo("Swim");
			}, null, null);
			this.m_stateMachine.AddState("Swim", delegate
			{
				this.m_componentPathfinding.Stop();
			}, delegate
			{
				Vector3 position = this.m_componentCreature.ComponentBody.Position;
				if (this.m_componentPathfinding.Destination != null)
				{
					if (this.m_componentPathfinding.IsStuck)
					{
						this.m_stateMachine.TransitionTo("Stuck");
					}
					return;
				}
				Vector3? destination = this.FindDestination();
				if (destination != null)
				{
					this.m_componentPathfinding.SetDestination(destination, this.m_random.Float(0.3f, 0.4f), 1f, 0, false, true, false, null);
					return;
				}
				this.m_importanceLevel = 1f;
			}, null);
		}

		// Token: 0x060015E2 RID: 5602 RVA: 0x000CF424 File Offset: 0x000CD624
		public Vector3? FindDestination()
		{
			Vector3 vector = 0.5f * (this.m_componentCreature.ComponentBody.BoundingBox.Min + this.m_componentCreature.ComponentBody.BoundingBox.Max);
			float num = 2f;
			Vector3? result = null;
			float num2 = this.m_random.Float(10f, 16f);
			for (int i = 0; i < 16; i++)
			{
				Vector2 vector2 = this.m_random.Vector2(1f, 1f);
				float y = 0.3f * this.m_random.Float(-0.9f, 1f);
				Vector3 v = Vector3.Normalize(new Vector3(vector2.X, y, vector2.Y));
				Vector3 vector3 = vector + num2 * v;
				TerrainRaycastResult? terrainRaycastResult = this.m_subsystemTerrain.Raycast(vector, vector3, false, false, delegate(int value, float d)
				{
					int num3 = Terrain.ExtractContents(value);
					return !(BlocksManager.Blocks[num3] is WaterBlock);
				});
				if (terrainRaycastResult == null)
				{
					if (num2 > num)
					{
						result = new Vector3?(vector3);
						num = num2;
					}
				}
				else if (terrainRaycastResult.Value.Distance > num)
				{
					result = new Vector3?(vector + v * terrainRaycastResult.Value.Distance);
					num = terrainRaycastResult.Value.Distance;
				}
			}
			return result;
		}

		// Token: 0x04000E64 RID: 3684
		public SubsystemTerrain m_subsystemTerrain;

		// Token: 0x04000E65 RID: 3685
		public ComponentCreature m_componentCreature;

		// Token: 0x04000E66 RID: 3686
		public ComponentPathfinding m_componentPathfinding;

		// Token: 0x04000E67 RID: 3687
		public float m_importanceLevel = 1f;

		// Token: 0x04000E68 RID: 3688
		public Game.Random m_random = new Game.Random();
	}
}
