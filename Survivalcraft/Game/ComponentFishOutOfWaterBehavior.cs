using System;
using Engine;
using Game.NetWork;
using Game.NetWork.Packages;
using GameEntitySystem;
using TemplatesDatabase;

namespace Game
{
	// Token: 0x0200022E RID: 558
	public class ComponentFishOutOfWaterBehavior : ComponentBehavior, IUpdateable
	{
		// Token: 0x170001B9 RID: 441
		// (get) Token: 0x06001278 RID: 4728 RVA: 0x000B3E66 File Offset: 0x000B2066
		public UpdateOrder UpdateOrder
		{
			get
			{
				return UpdateOrder.Default;
			}
		}

		// Token: 0x170001BA RID: 442
		// (get) Token: 0x06001279 RID: 4729 RVA: 0x000B3E69 File Offset: 0x000B2069
		public override float ImportanceLevel
		{
			get
			{
				return this.m_importanceLevel;
			}
		}

		// Token: 0x170001BB RID: 443
		// (get) Token: 0x0600127A RID: 4730 RVA: 0x000B3E71 File Offset: 0x000B2071
		// (set) Token: 0x0600127B RID: 4731 RVA: 0x000B3E79 File Offset: 0x000B2079
		public bool IsBend
		{
			get
			{
				return this.m_isBend;
			}
			set
			{
				if (this.m_isBend != value)
				{
					this.m_isBend = value;
					if (CommonLib.WorkType == WorkType.Server)
					{
						CommonLib.Net.QueuePackage(new ComponentBehaviorPackage(this, this.m_isBend));
					}
				}
			}
		}

		// Token: 0x0600127C RID: 4732 RVA: 0x000B3EAC File Offset: 0x000B20AC
		public void Update(float dt)
		{
			if (CommonLib.WorkType != WorkType.Client)
			{
				this.m_stateMachine.Update();
				return;
			}
			if (this.IsBend)
			{
				this.m_componentFishModel.BendOrder = new float?(2f * (2f * MathUtils.Saturate(SimplexNoise.OctavedNoise((float)MathUtils.Remainder(this.m_subsystemTime.GameTime, 1000.0), 1.2f * this.m_componentCreature.ComponentLocomotion.TurnSpeed, 1, 1f, 1f, false)) - 1f));
				return;
			}
			this.m_componentFishModel.BendOrder = null;
		}

		// Token: 0x0600127D RID: 4733 RVA: 0x000B3F54 File Offset: 0x000B2154
		public override void Load(ValuesDictionary valuesDictionary, IdToEntityMap idToEntityMap)
		{
			this.m_subsystemTerrain = base.Project.FindSubsystem<SubsystemTerrain>(true);
			this.m_subsystemTime = base.Project.FindSubsystem<SubsystemTime>(true);
			this.m_componentCreature = base.Entity.FindComponent<ComponentCreature>(true);
			this.m_componentFishModel = base.Entity.FindComponent<ComponentFishModel>(true);
			this.m_stateMachine.AddState("Inactive", null, delegate
			{
				if (this.IsOutOfWater())
				{
					this.m_outOfWaterTime += this.m_subsystemTime.GameTimeDelta;
				}
				else
				{
					this.m_outOfWaterTime = 0f;
				}
				if (this.m_outOfWaterTime > 3f)
				{
					this.m_importanceLevel = 1000f;
				}
				if (this.IsActive)
				{
					this.m_stateMachine.TransitionTo("Jump");
				}
			}, null);
			this.m_stateMachine.AddState("Jump", delegate
			{
				this.IsBend = true;
			}, delegate
			{
				this.m_componentFishModel.BendOrder = new float?(2f * (2f * MathUtils.Saturate(SimplexNoise.OctavedNoise((float)MathUtils.Remainder(this.m_subsystemTime.GameTime, 1000.0), 1.2f * this.m_componentCreature.ComponentLocomotion.TurnSpeed, 1, 1f, 1f, false)) - 1f));
				if (!this.IsActive)
				{
					this.m_stateMachine.TransitionTo("Inactive");
				}
				if (!this.IsOutOfWater())
				{
					this.m_importanceLevel = 0f;
				}
				if (this.m_random.Float(0f, 1f) < 2.5f * this.m_subsystemTime.GameTimeDelta)
				{
					this.m_componentCreature.ComponentLocomotion.JumpOrder = this.m_random.Float(0.33f, 1f);
					this.m_direction = new Vector2(MathUtils.Sign(this.m_componentFishModel.BendOrder.Value), 0f);
				}
				if (this.m_componentCreature.ComponentBody.StandingOnValue == null)
				{
					this.m_componentCreature.ComponentLocomotion.TurnOrder = new Vector2(0f - this.m_componentFishModel.BendOrder.Value, 0f);
					this.m_componentCreature.ComponentLocomotion.WalkOrder = new Vector2?(this.m_direction);
				}
			}, delegate
			{
				this.IsBend = false;
			});
			this.m_stateMachine.TransitionTo("Inactive");
		}

		// Token: 0x0600127E RID: 4734 RVA: 0x000B400B File Offset: 0x000B220B
		public bool IsOutOfWater()
		{
			return this.m_componentCreature.ComponentBody.ImmersionFactor < 0.33f;
		}

		// Token: 0x0600127F RID: 4735 RVA: 0x000B4024 File Offset: 0x000B2224
		public Vector3? FindDestination()
		{
			for (int i = 0; i < 8; i++)
			{
				Vector2 vector = this.m_random.Vector2(1f, 1f);
				float y = 0.2f * this.m_random.Float(-0.8f, 1f);
				Vector3 v = Vector3.Normalize(new Vector3(vector.X, y, vector.Y));
				Vector3 vector2 = this.m_componentCreature.ComponentBody.Position + this.m_random.Float(8f, 16f) * v;
				TerrainRaycastResult? terrainRaycastResult = this.m_subsystemTerrain.Raycast(this.m_componentCreature.ComponentBody.Position, vector2, false, false, delegate(int value, float d)
				{
					int num = Terrain.ExtractContents(value);
					return !(BlocksManager.Blocks[num] is WaterBlock);
				});
				if (terrainRaycastResult == null)
				{
					return new Vector3?(vector2);
				}
				if (terrainRaycastResult.Value.Distance > 4f)
				{
					return new Vector3?(this.m_componentCreature.ComponentBody.Position + v * terrainRaycastResult.Value.Distance);
				}
			}
			return null;
		}

		// Token: 0x04000B8C RID: 2956
		public SubsystemTerrain m_subsystemTerrain;

		// Token: 0x04000B8D RID: 2957
		public SubsystemTime m_subsystemTime;

		// Token: 0x04000B8E RID: 2958
		public ComponentCreature m_componentCreature;

		// Token: 0x04000B8F RID: 2959
		public ComponentFishModel m_componentFishModel;

		// Token: 0x04000B90 RID: 2960
		public float m_importanceLevel;

		// Token: 0x04000B91 RID: 2961
		public float m_outOfWaterTime;

		// Token: 0x04000B92 RID: 2962
		public Vector2 m_direction;

		// Token: 0x04000B93 RID: 2963
		public Game.Random m_random = new Game.Random();

		// Token: 0x04000B94 RID: 2964
		private bool m_isBend;
	}
}
