using System;
using System.Linq;
using Engine;
using Game.NetWork;
using Game.NetWork.Packages;
using GameEntitySystem;
using TemplatesDatabase;

namespace Game
{
	// Token: 0x02000227 RID: 551
	public class ComponentDigInMudBehavior : ComponentBehavior, IUpdateable
	{
		// Token: 0x170001AA RID: 426
		// (get) Token: 0x0600122B RID: 4651 RVA: 0x000B0BCF File Offset: 0x000AEDCF
		public UpdateOrder UpdateOrder
		{
			get
			{
				return UpdateOrder.Default;
			}
		}

		// Token: 0x170001AB RID: 427
		// (get) Token: 0x0600122C RID: 4652 RVA: 0x000B0BD2 File Offset: 0x000AEDD2
		public override float ImportanceLevel
		{
			get
			{
				return this.m_importanceLevel;
			}
		}

		// Token: 0x170001AC RID: 428
		// (get) Token: 0x0600122D RID: 4653 RVA: 0x000B0BDA File Offset: 0x000AEDDA
		// (set) Token: 0x0600122E RID: 4654 RVA: 0x000B0BE2 File Offset: 0x000AEDE2
		public bool IsDigIn
		{
			get
			{
				return this.m_isDigIn;
			}
			set
			{
				if (this.m_isDigIn != value)
				{
					this.m_isDigIn = value;
					if (CommonLib.WorkType == WorkType.Server)
					{
						CommonLib.Net.QueuePackage(new ComponentBehaviorPackage(this, this.m_isDigIn));
					}
				}
			}
		}

		// Token: 0x0600122F RID: 4655 RVA: 0x000B0C14 File Offset: 0x000AEE14
		public void Update(float dt)
		{
			if (CommonLib.WorkType != WorkType.Client)
			{
				this.m_stateMachine.Update();
				this.m_collidedWithBody = null;
				return;
			}
			if (this.IsDigIn)
			{
				this.m_componentFishModel.DigInOrder = this.m_maxDigInDepth;
				return;
			}
			this.m_componentFishModel.DigInOrder = 0f;
		}

		// Token: 0x06001230 RID: 4656 RVA: 0x000B0C68 File Offset: 0x000AEE68
		public override void Load(ValuesDictionary valuesDictionary, IdToEntityMap idToEntityMap)
		{
			this.m_subsystemTerrain = base.Project.FindSubsystem<SubsystemTerrain>(true);
			this.m_subsystemTime = base.Project.FindSubsystem<SubsystemTime>(true);
			this.m_componentCreature = base.Entity.FindComponent<ComponentCreature>(true);
			this.m_componentPathfinding = base.Entity.FindComponent<ComponentPathfinding>(true);
			this.m_componentMiner = base.Entity.FindComponent<ComponentMiner>(true);
			this.m_componentFishModel = base.Entity.FindComponent<ComponentFishModel>(true);
			this.m_componentSwimAwayBehavior = base.Entity.FindComponent<ComponentSwimAwayBehavior>(true);
			string digInBlockName = valuesDictionary.GetValue<string>("DigInBlockName");
			this.m_digInBlockIndex = ((!string.IsNullOrEmpty(digInBlockName)) ? BlocksManager.Blocks.First((Block b) => b.GetType().Name == digInBlockName).BlockIndex : 0);
			this.m_maxDigInDepth = valuesDictionary.GetValue<float>("MaxDigInDepth");
			ComponentBody componentBody = this.m_componentCreature.ComponentBody;
			componentBody.CollidedWithBody = (Action<ComponentBody>)Delegate.Combine(componentBody.CollidedWithBody, new Action<ComponentBody>(delegate(ComponentBody b)
			{
				this.m_collidedWithBody = b;
			}));
			this.m_stateMachine.AddState("Inactive", delegate
			{
				this.m_importanceLevel = 0f;
			}, delegate
			{
				if (this.m_random.Float(0f, 1f) < 0.5f * this.m_subsystemTime.GameTimeDelta && this.m_subsystemTime.GameTime > this.m_digOutTime + 15.0 && this.m_digInBlockIndex != 0)
				{
					int x = Terrain.ToCell(this.m_componentCreature.ComponentBody.Position.X);
					int y = Terrain.ToCell(this.m_componentCreature.ComponentBody.Position.Y - 0.9f);
					int z = Terrain.ToCell(this.m_componentCreature.ComponentBody.Position.Z);
					if (this.m_subsystemTerrain.Terrain.GetCellContents(x, y, z) == this.m_digInBlockIndex)
					{
						this.m_importanceLevel = this.m_random.Float(1f, 3f);
					}
				}
				if (this.IsActive)
				{
					this.m_stateMachine.TransitionTo("Sink");
				}
			}, null);
			this.m_stateMachine.AddState("Sink", delegate
			{
				this.m_importanceLevel = 10f;
				this.m_sinkTime = this.m_subsystemTime.GameTime;
				this.m_componentPathfinding.Stop();
			}, delegate
			{
				if (this.m_random.Float(0f, 1f) < 2f * this.m_subsystemTime.GameTimeDelta)
				{
					int? standingOnValue = this.m_componentCreature.ComponentBody.StandingOnValue;
					int digInBlockIndex = this.m_digInBlockIndex;
					if ((standingOnValue.GetValueOrDefault() == digInBlockIndex & standingOnValue != null) && this.m_componentCreature.ComponentBody.Velocity.LengthSquared() < 1f)
					{
						this.m_stateMachine.TransitionTo("DigIn");
					}
				}
				if (!this.IsActive || this.m_subsystemTime.GameTime > this.m_sinkTime + 6.0)
				{
					this.m_stateMachine.TransitionTo("Inactive");
				}
			}, null);
			this.m_stateMachine.AddState("DigIn", delegate
			{
				this.m_digInTime = this.m_subsystemTime.GameTime;
				this.m_digOutTime = this.m_digInTime + (double)this.m_random.Float(30f, 60f);
				this.IsDigIn = true;
			}, delegate
			{
				this.m_componentFishModel.DigInOrder = this.m_maxDigInDepth;
				if (this.m_collidedWithBody != null)
				{
					if (this.m_subsystemTime.GameTime - this.m_digInTime > 2.0 && this.m_collidedWithBody.Density < 0.95f)
					{
						this.m_componentMiner.Hit(this.m_collidedWithBody, this.m_collidedWithBody.Position, Vector3.Normalize(this.m_collidedWithBody.Position - this.m_componentCreature.ComponentBody.Position));
					}
					this.m_componentSwimAwayBehavior.SwimAwayFrom(this.m_collidedWithBody);
					this.m_stateMachine.TransitionTo("Inactive");
				}
				if (this.IsActive && this.m_subsystemTime.GameTime < this.m_digOutTime)
				{
					int? standingOnValue = this.m_componentCreature.ComponentBody.StandingOnValue;
					int digInBlockIndex = this.m_digInBlockIndex;
					if ((standingOnValue.GetValueOrDefault() == digInBlockIndex & standingOnValue != null) && this.m_componentCreature.ComponentBody.Velocity.LengthSquared() <= 1f)
					{
						return;
					}
				}
				this.m_stateMachine.TransitionTo("Inactive");
			}, delegate
			{
				this.IsDigIn = false;
			});
			this.m_stateMachine.TransitionTo("Inactive");
		}

		// Token: 0x06001231 RID: 4657 RVA: 0x000B0E18 File Offset: 0x000AF018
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

		// Token: 0x04000B29 RID: 2857
		public SubsystemTerrain m_subsystemTerrain;

		// Token: 0x04000B2A RID: 2858
		public SubsystemTime m_subsystemTime;

		// Token: 0x04000B2B RID: 2859
		public ComponentCreature m_componentCreature;

		// Token: 0x04000B2C RID: 2860
		public ComponentPathfinding m_componentPathfinding;

		// Token: 0x04000B2D RID: 2861
		public ComponentMiner m_componentMiner;

		// Token: 0x04000B2E RID: 2862
		public ComponentFishModel m_componentFishModel;

		// Token: 0x04000B2F RID: 2863
		public ComponentSwimAwayBehavior m_componentSwimAwayBehavior;

		// Token: 0x04000B30 RID: 2864
		public Game.Random m_random = new Game.Random();

		// Token: 0x04000B31 RID: 2865
		public float m_importanceLevel;

		// Token: 0x04000B32 RID: 2866
		public double m_sinkTime;

		// Token: 0x04000B33 RID: 2867
		public double m_digInTime;

		// Token: 0x04000B34 RID: 2868
		public double m_digOutTime = double.NegativeInfinity;

		// Token: 0x04000B35 RID: 2869
		public float m_maxDigInDepth;

		// Token: 0x04000B36 RID: 2870
		public int m_digInBlockIndex;

		// Token: 0x04000B37 RID: 2871
		public ComponentBody m_collidedWithBody;

		// Token: 0x04000B38 RID: 2872
		private bool m_isDigIn;
	}
}
