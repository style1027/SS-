using System;
using Engine;
using Game.NetWork;
using GameEntitySystem;
using TemplatesDatabase;

namespace Game
{
	// Token: 0x02000242 RID: 578
	public class ComponentLayEggBehavior : ComponentBehavior, IUpdateable
	{
		// Token: 0x17000208 RID: 520
		// (get) Token: 0x060013BD RID: 5053 RVA: 0x000BFE74 File Offset: 0x000BE074
		public UpdateOrder UpdateOrder
		{
			get
			{
				return UpdateOrder.Default;
			}
		}

		// Token: 0x17000209 RID: 521
		// (get) Token: 0x060013BE RID: 5054 RVA: 0x000BFE77 File Offset: 0x000BE077
		public override float ImportanceLevel
		{
			get
			{
				return this.m_importanceLevel;
			}
		}

		// Token: 0x060013BF RID: 5055 RVA: 0x000BFE80 File Offset: 0x000BE080
		public void Update(float dt)
		{
			if (string.IsNullOrEmpty(this.m_stateMachine.CurrentState))
			{
				this.m_stateMachine.TransitionTo("Move");
			}
			if (this.m_eggType != null && this.m_random.Float(0f, 1f) < this.m_layFrequency * dt)
			{
				this.m_importanceLevel = this.m_random.Float(1f, 2f);
			}
			this.m_dt = dt;
			if (this.IsActive)
			{
				this.m_stateMachine.Update();
				return;
			}
			this.m_stateMachine.TransitionTo("Inactive");
		}

		// Token: 0x060013C0 RID: 5056 RVA: 0x000BFF1C File Offset: 0x000BE11C
		public override void Load(ValuesDictionary valuesDictionary, IdToEntityMap idToEntityMap)
		{
			this.m_subsystemTime = base.Project.FindSubsystem<SubsystemTime>(true);
			this.m_subsystemTerrain = base.Project.FindSubsystem<SubsystemTerrain>(true);
			this.m_subsystemPickables = base.Project.FindSubsystem<SubsystemPickables>(true);
			this.m_subsystemAudio = base.Project.FindSubsystem<SubsystemAudio>(true);
			this.m_componentCreature = base.Entity.FindComponent<ComponentCreature>(true);
			this.m_componentPathfinding = base.Entity.FindComponent<ComponentPathfinding>(true);
			EggBlock eggBlock = (EggBlock)BlocksManager.Blocks[118];
			this.m_layFrequency = valuesDictionary.GetValue<float>("LayFrequency");
			this.m_eggType = eggBlock.GetEggTypeByCreatureTemplateName(base.Entity.ValuesDictionary.DatabaseObject.Name);
			this.m_stateMachine.AddState("Inactive", null, delegate
			{
				if (this.IsActive)
				{
					this.m_stateMachine.TransitionTo("Move");
				}
			}, null);
			this.m_stateMachine.AddState("Stuck", delegate
			{
				this.m_stateMachine.TransitionTo("Move");
			}, null, null);
			this.m_stateMachine.AddState("Move", delegate
			{
				Vector3 position2 = this.m_componentCreature.ComponentBody.Position;
				float num = 5f;
				Vector3 value3 = position2 + new Vector3(num * this.m_random.Float(-1f, 1f), 0f, num * this.m_random.Float(-1f, 1f));
				value3.Y = (float)(this.m_subsystemTerrain.Terrain.GetTopHeight(Terrain.ToCell(value3.X), Terrain.ToCell(value3.Z)) + 1);
				this.m_componentPathfinding.SetDestination(new Vector3?(value3), this.m_random.Float(0.4f, 0.6f), 0.5f, 0, false, true, false, null);
			}, delegate
			{
				if (this.m_componentPathfinding.Destination == null)
				{
					this.m_stateMachine.TransitionTo("Lay");
					return;
				}
				if (this.m_componentPathfinding.IsStuck)
				{
					if (this.m_random.Float(0f, 1f) < 0.5f)
					{
						this.m_stateMachine.TransitionTo("Stuck");
						return;
					}
					this.m_importanceLevel = 0f;
				}
			}, null);
			this.m_stateMachine.AddState("Lay", delegate
			{
				this.m_layTime = 0f;
			}, delegate
			{
				if (this.m_eggType != null)
				{
					this.m_layTime += this.m_dt;
					if (this.m_componentCreature.ComponentBody.StandingOnValue != null)
					{
						this.m_componentCreature.ComponentLocomotion.LookOrder = new Vector2(0f, 0.25f * (float)MathUtils.Sin(20.0 * this.m_subsystemTime.GameTime) + this.m_layTime / 3f) - this.m_componentCreature.ComponentLocomotion.LookAngles;
						if (this.m_layTime >= 3f && CommonLib.WorkType != WorkType.Client)
						{
							this.m_importanceLevel = 0f;
							int value = Terrain.MakeBlockValue(118, 0, EggBlock.SetIsLaid(EggBlock.SetEggType(0, this.m_eggType.EggTypeIndex), true));
							Matrix matrix = this.m_componentCreature.ComponentBody.Matrix;
							Vector3 position = 0.5f * (this.m_componentCreature.ComponentBody.BoundingBox.Min + this.m_componentCreature.ComponentBody.BoundingBox.Max);
							Vector3 value2 = 3f * Vector3.Normalize(-matrix.Forward + 0.1f * matrix.Up + 0.2f * this.m_random.Float(-1f, 1f) * matrix.Right);
							this.m_subsystemPickables.AddPickable(value, 1, position, new Vector3?(value2), null);
							this.m_subsystemAudio.PlaySound("Audio/EggLaid", 1f, this.m_random.Float(-0.1f, 0.1f), position, 2f, true);
							return;
						}
					}
					else if (this.m_layTime >= 3f)
					{
						this.m_importanceLevel = 0f;
						return;
					}
				}
				else
				{
					this.m_importanceLevel = 0f;
				}
			}, null);
		}

		// Token: 0x04000CBB RID: 3259
		public SubsystemTime m_subsystemTime;

		// Token: 0x04000CBC RID: 3260
		public SubsystemTerrain m_subsystemTerrain;

		// Token: 0x04000CBD RID: 3261
		public SubsystemPickables m_subsystemPickables;

		// Token: 0x04000CBE RID: 3262
		public SubsystemAudio m_subsystemAudio;

		// Token: 0x04000CBF RID: 3263
		public ComponentCreature m_componentCreature;

		// Token: 0x04000CC0 RID: 3264
		public ComponentPathfinding m_componentPathfinding;

		// Token: 0x04000CC1 RID: 3265
		public EggBlock.EggType m_eggType;

		// Token: 0x04000CC2 RID: 3266
		public float m_layFrequency;

		// Token: 0x04000CC3 RID: 3267
		public float m_importanceLevel;

		// Token: 0x04000CC4 RID: 3268
		public float m_dt;

		// Token: 0x04000CC5 RID: 3269
		public float m_layTime;

		// Token: 0x04000CC6 RID: 3270
		public Game.Random m_random = new Game.Random();
	}
}
