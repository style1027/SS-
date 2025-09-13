using System;
using Engine;
using GameEntitySystem;
using TemplatesDatabase;

namespace Game
{
	// Token: 0x02000232 RID: 562
	public class ComponentFlyAwayBehavior : ComponentBehavior, IUpdateable, INoiseListener
	{
		// Token: 0x170001C1 RID: 449
		// (get) Token: 0x060012A1 RID: 4769 RVA: 0x000B599F File Offset: 0x000B3B9F
		public UpdateOrder UpdateOrder
		{
			get
			{
				return UpdateOrder.Default;
			}
		}

		// Token: 0x170001C2 RID: 450
		// (get) Token: 0x060012A2 RID: 4770 RVA: 0x000B59A2 File Offset: 0x000B3BA2
		public override float ImportanceLevel
		{
			get
			{
				return this.m_importanceLevel;
			}
		}

		// Token: 0x170001C3 RID: 451
		// (set) Token: 0x060012A3 RID: 4771 RVA: 0x000B59AA File Offset: 0x000B3BAA
		public override bool IsActive
		{
			set
			{
				base.IsActive = value;
				if (this.IsActive)
				{
					this.m_nextUpdateTime = 0.0;
				}
			}
		}

		// Token: 0x060012A4 RID: 4772 RVA: 0x000B59CC File Offset: 0x000B3BCC
		public void Update(float dt)
		{
			if (this.m_componentCreature.ComponentHealth.HealthChange < 0f)
			{
				this.m_stateMachine.TransitionTo("DangerDetected");
			}
			if (this.m_subsystemTime.GameTime >= this.m_nextUpdateTime)
			{
				this.m_nextUpdateTime = this.m_subsystemTime.GameTime + (double)this.m_random.Float(0.5f, 1f);
				this.m_stateMachine.Update();
			}
		}

		// Token: 0x060012A5 RID: 4773 RVA: 0x000B5A46 File Offset: 0x000B3C46
		public void HearNoise(ComponentBody sourceBody, Vector3 sourcePosition, float loudness)
		{
			if (loudness >= 0.25f && this.m_stateMachine.CurrentState != "RunningAway")
			{
				this.m_stateMachine.TransitionTo("DangerDetected");
			}
		}

		// Token: 0x060012A6 RID: 4774 RVA: 0x000B5A78 File Offset: 0x000B3C78
		public override void Load(ValuesDictionary valuesDictionary, IdToEntityMap idToEntityMap)
		{
			this.m_subsystemBodies = base.Project.FindSubsystem<SubsystemBodies>(true);
			this.m_subsystemTerrain = base.Project.FindSubsystem<SubsystemTerrain>(true);
			this.m_subsystemAudio = base.Project.FindSubsystem<SubsystemAudio>(true);
			this.m_subsystemTime = base.Project.FindSubsystem<SubsystemTime>(true);
			this.m_subsystemNoise = base.Project.FindSubsystem<SubsystemNoise>(true);
			this.m_componentCreature = base.Entity.FindComponent<ComponentCreature>(true);
			this.m_componentPathfinding = base.Entity.FindComponent<ComponentPathfinding>(true);
			ComponentBody componentBody = this.m_componentCreature.ComponentBody;
			componentBody.CollidedWithBody = (Action<ComponentBody>)Delegate.Combine(componentBody.CollidedWithBody, new Action<ComponentBody>(delegate(ComponentBody <p0>)
			{
				if (this.m_stateMachine.CurrentState != "RunningAway")
				{
					this.m_stateMachine.TransitionTo("DangerDetected");
				}
			}));
			this.m_stateMachine.AddState("LookingForDanger", null, delegate
			{
				if (this.ScanForDanger())
				{
					this.m_stateMachine.TransitionTo("DangerDetected");
				}
			}, null);
			this.m_stateMachine.AddState("DangerDetected", delegate
			{
				this.m_importanceLevel = (float)((this.m_componentCreature.ComponentHealth.Health < 0.33f) ? 300 : 100);
				this.m_nextUpdateTime = 0.0;
			}, delegate
			{
				if (this.IsActive)
				{
					this.m_stateMachine.TransitionTo("RunningAway");
					this.m_nextUpdateTime = 0.0;
				}
			}, null);
			this.m_stateMachine.AddState("RunningAway", delegate
			{
				this.m_componentPathfinding.SetDestination(new Vector3?(this.FindSafePlace()), 1f, 1f, 0, false, true, false, null);
				this.m_subsystemAudio.PlayRandomSound("Audio/Creatures/Wings", 0.8f, this.m_random.Float(-0.1f, 0.2f), this.m_componentCreature.ComponentBody.Position, 3f, true);
				this.m_componentCreature.ComponentCreatureSounds.PlayPainSound();
				this.m_subsystemNoise.MakeNoise(this.m_componentCreature.ComponentBody, 0.25f, 6f);
			}, delegate
			{
				if (!this.IsActive || this.m_componentPathfinding.Destination == null || this.m_componentPathfinding.IsStuck)
				{
					this.m_stateMachine.TransitionTo("LookingForDanger");
					return;
				}
				if (this.ScoreSafePlace(this.m_componentCreature.ComponentBody.Position, this.m_componentPathfinding.Destination.Value, null) < 4f)
				{
					this.m_componentPathfinding.SetDestination(new Vector3?(this.FindSafePlace()), 1f, 0.5f, 0, false, true, false, null);
				}
			}, delegate
			{
				this.m_importanceLevel = 0f;
			});
			this.m_stateMachine.TransitionTo("LookingForDanger");
		}

		// Token: 0x060012A7 RID: 4775 RVA: 0x000B5BBC File Offset: 0x000B3DBC
		public bool ScanForDanger()
		{
			Matrix matrix = this.m_componentCreature.ComponentBody.Matrix;
			Vector3 translation = matrix.Translation;
			Vector3 forward = matrix.Forward;
			return this.ScoreSafePlace(translation, translation, new Vector3?(forward)) < 7f;
		}

		// Token: 0x060012A8 RID: 4776 RVA: 0x000B5C04 File Offset: 0x000B3E04
		public Vector3 FindSafePlace()
		{
			Vector3 position = this.m_componentCreature.ComponentBody.Position;
			float num = float.NegativeInfinity;
			Vector3 result = position;
			for (int i = 0; i < 20; i++)
			{
				int num2 = Terrain.ToCell(position.X + this.m_random.Float(-20f, 20f));
				int num3 = Terrain.ToCell(position.Z + this.m_random.Float(-20f, 20f));
				int num4 = 255;
				while (num4 >= 0)
				{
					int cellContents = this.m_subsystemTerrain.Terrain.GetCellContents(num2, num4, num3);
					if (BlocksManager.Blocks[cellContents].IsCollidable || cellContents == 18)
					{
						Vector3 vector = new Vector3((float)num2 + 0.5f, (float)num4 + 1.1f, (float)num3 + 0.5f);
						float num5 = this.ScoreSafePlace(position, vector, null);
						if (num5 > num)
						{
							num = num5;
							result = vector;
							break;
						}
						break;
					}
					else
					{
						num4--;
					}
				}
			}
			return result;
		}

		// Token: 0x060012A9 RID: 4777 RVA: 0x000B5D0C File Offset: 0x000B3F0C
		public float ScoreSafePlace(Vector3 currentPosition, Vector3 safePosition, Vector3? lookDirection)
		{
			float num = 16f;
			Vector3 position = this.m_componentCreature.ComponentBody.Position;
			this.m_componentBodies.Clear();
			this.m_subsystemBodies.FindBodiesAroundPoint(new Vector2(position.X, position.Z), 16f, this.m_componentBodies);
			for (int i = 0; i < this.m_componentBodies.Count; i++)
			{
				ComponentBody componentBody = this.m_componentBodies.Array[i];
				if (this.IsPredator(componentBody.Entity))
				{
					Vector3 position2 = componentBody.Position;
					Vector3 v = safePosition - position2;
					if (lookDirection == null || 0f - Vector3.Dot(lookDirection.Value, v) > 0f)
					{
						if (v.Y >= 4f)
						{
							v *= 2f;
						}
						num = MathUtils.Min(num, v.Length());
					}
				}
			}
			float num2 = Vector3.Distance(currentPosition, safePosition);
			if (num2 < 8f)
			{
				return num * 0.5f;
			}
			return num * MathUtils.Lerp(1f, 0.75f, MathUtils.Saturate(num2 / 20f));
		}

		// Token: 0x060012AA RID: 4778 RVA: 0x000B5E34 File Offset: 0x000B4034
		public bool IsPredator(Entity entity)
		{
			if (entity != base.Entity)
			{
				ComponentCreature componentCreature = entity.FindComponent<ComponentCreature>();
				if (componentCreature != null && (componentCreature.Category == CreatureCategory.LandPredator || componentCreature.Category == CreatureCategory.WaterPredator || componentCreature.Category == CreatureCategory.LandOther))
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x04000BBB RID: 3003
		public SubsystemTerrain m_subsystemTerrain;

		// Token: 0x04000BBC RID: 3004
		public SubsystemBodies m_subsystemBodies;

		// Token: 0x04000BBD RID: 3005
		public SubsystemAudio m_subsystemAudio;

		// Token: 0x04000BBE RID: 3006
		public SubsystemTime m_subsystemTime;

		// Token: 0x04000BBF RID: 3007
		public SubsystemNoise m_subsystemNoise;

		// Token: 0x04000BC0 RID: 3008
		public ComponentCreature m_componentCreature;

		// Token: 0x04000BC1 RID: 3009
		public ComponentPathfinding m_componentPathfinding;

		// Token: 0x04000BC2 RID: 3010
		public DynamicArray<ComponentBody> m_componentBodies = new DynamicArray<ComponentBody>();

		// Token: 0x04000BC3 RID: 3011
		public Game.Random m_random = new Game.Random();

		// Token: 0x04000BC4 RID: 3012
		public float m_importanceLevel;

		// Token: 0x04000BC5 RID: 3013
		public double m_nextUpdateTime;
	}
}
