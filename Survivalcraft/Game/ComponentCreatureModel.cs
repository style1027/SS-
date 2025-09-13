using System;
using Engine;
using GameEntitySystem;
using TemplatesDatabase;

namespace Game
{
	// Token: 0x02000223 RID: 547
	public class ComponentCreatureModel : ComponentModel, IUpdateable
	{
		// Token: 0x17000192 RID: 402
		// (get) Token: 0x060011DB RID: 4571 RVA: 0x000AF393 File Offset: 0x000AD593
		// (set) Token: 0x060011DC RID: 4572 RVA: 0x000AF39B File Offset: 0x000AD59B
		public float Bob { get; set; }

		// Token: 0x17000193 RID: 403
		// (get) Token: 0x060011DD RID: 4573 RVA: 0x000AF3A4 File Offset: 0x000AD5A4
		// (set) Token: 0x060011DE RID: 4574 RVA: 0x000AF3AC File Offset: 0x000AD5AC
		public float MovementAnimationPhase { get; set; }

		// Token: 0x17000194 RID: 404
		// (get) Token: 0x060011DF RID: 4575 RVA: 0x000AF3B5 File Offset: 0x000AD5B5
		// (set) Token: 0x060011E0 RID: 4576 RVA: 0x000AF3BD File Offset: 0x000AD5BD
		public float DeathPhase { get; set; }

		// Token: 0x17000195 RID: 405
		// (get) Token: 0x060011E1 RID: 4577 RVA: 0x000AF3C6 File Offset: 0x000AD5C6
		// (set) Token: 0x060011E2 RID: 4578 RVA: 0x000AF3CE File Offset: 0x000AD5CE
		public Vector3 DeathCauseOffset { get; set; }

		// Token: 0x17000196 RID: 406
		// (get) Token: 0x060011E3 RID: 4579 RVA: 0x000AF3D7 File Offset: 0x000AD5D7
		// (set) Token: 0x060011E4 RID: 4580 RVA: 0x000AF3DF File Offset: 0x000AD5DF
		public float HeadShakeOrder { get; set; }

		// Token: 0x17000197 RID: 407
		// (get) Token: 0x060011E5 RID: 4581 RVA: 0x000AF3E8 File Offset: 0x000AD5E8
		// (set) Token: 0x060011E6 RID: 4582 RVA: 0x000AF3F0 File Offset: 0x000AD5F0
		public bool RowLeftOrder { get; set; }

		// Token: 0x17000198 RID: 408
		// (get) Token: 0x060011E7 RID: 4583 RVA: 0x000AF3F9 File Offset: 0x000AD5F9
		// (set) Token: 0x060011E8 RID: 4584 RVA: 0x000AF401 File Offset: 0x000AD601
		public bool RowRightOrder { get; set; }

		// Token: 0x17000199 RID: 409
		// (get) Token: 0x060011E9 RID: 4585 RVA: 0x000AF40A File Offset: 0x000AD60A
		// (set) Token: 0x060011EA RID: 4586 RVA: 0x000AF412 File Offset: 0x000AD612
		public float AimHandAngleOrder { get; set; }

		// Token: 0x1700019A RID: 410
		// (get) Token: 0x060011EB RID: 4587 RVA: 0x000AF41B File Offset: 0x000AD61B
		// (set) Token: 0x060011EC RID: 4588 RVA: 0x000AF423 File Offset: 0x000AD623
		public Vector3 InHandItemOffsetOrder { get; set; }

		// Token: 0x1700019B RID: 411
		// (get) Token: 0x060011ED RID: 4589 RVA: 0x000AF42C File Offset: 0x000AD62C
		// (set) Token: 0x060011EE RID: 4590 RVA: 0x000AF434 File Offset: 0x000AD634
		public Vector3 InHandItemRotationOrder { get; set; }

		// Token: 0x1700019C RID: 412
		// (get) Token: 0x060011EF RID: 4591 RVA: 0x000AF43D File Offset: 0x000AD63D
		// (set) Token: 0x060011F0 RID: 4592 RVA: 0x000AF445 File Offset: 0x000AD645
		public bool IsAttackHitMoment { get; set; }

		// Token: 0x1700019D RID: 413
		// (get) Token: 0x060011F1 RID: 4593 RVA: 0x000AF44E File Offset: 0x000AD64E
		// (set) Token: 0x060011F2 RID: 4594 RVA: 0x000AF456 File Offset: 0x000AD656
		public Vector3? LookAtOrder { get; set; }

		// Token: 0x1700019E RID: 414
		// (get) Token: 0x060011F3 RID: 4595 RVA: 0x000AF45F File Offset: 0x000AD65F
		// (set) Token: 0x060011F4 RID: 4596 RVA: 0x000AF467 File Offset: 0x000AD667
		public bool LookRandomOrder { get; set; }

		// Token: 0x1700019F RID: 415
		// (get) Token: 0x060011F5 RID: 4597 RVA: 0x000AF470 File Offset: 0x000AD670
		// (set) Token: 0x060011F6 RID: 4598 RVA: 0x000AF478 File Offset: 0x000AD678
		public bool AttackOrder
		{
			get
			{
				return this.m_attackOrder;
			}
			set
			{
				this.m_attackOrder = value;
			}
		}

		// Token: 0x170001A0 RID: 416
		// (get) Token: 0x060011F7 RID: 4599 RVA: 0x000AF481 File Offset: 0x000AD681
		// (set) Token: 0x060011F8 RID: 4600 RVA: 0x000AF489 File Offset: 0x000AD689
		public bool FeedOrder
		{
			get
			{
				return this.m_feedOrder;
			}
			set
			{
				this.m_feedOrder = value;
			}
		}

		// Token: 0x170001A1 RID: 417
		// (get) Token: 0x060011F9 RID: 4601 RVA: 0x000AF492 File Offset: 0x000AD692
		public Vector3 EyePosition
		{
			get
			{
				if (this.m_eyePosition == null)
				{
					this.m_eyePosition = new Vector3?(this.CalculateEyePosition());
				}
				return this.m_eyePosition.Value;
			}
		}

		// Token: 0x170001A2 RID: 418
		// (get) Token: 0x060011FA RID: 4602 RVA: 0x000AF4BD File Offset: 0x000AD6BD
		public Quaternion EyeRotation
		{
			get
			{
				if (this.m_eyeRotation == null)
				{
					this.m_eyeRotation = new Quaternion?(this.CalculateEyeRotation());
				}
				return this.m_eyeRotation.Value;
			}
		}

		// Token: 0x170001A3 RID: 419
		// (get) Token: 0x060011FB RID: 4603 RVA: 0x000AF4E8 File Offset: 0x000AD6E8
		public UpdateOrder UpdateOrder
		{
			get
			{
				ComponentBody parentBody = this.m_componentCreature.ComponentBody.ParentBody;
				if (parentBody != null)
				{
					ComponentCreatureModel componentCreatureModel = parentBody.Entity.FindComponent<ComponentCreatureModel>();
					if (componentCreatureModel != null)
					{
						return componentCreatureModel.UpdateOrder + 1;
					}
				}
				return UpdateOrder.CreatureModels;
			}
		}

		// Token: 0x060011FC RID: 4604 RVA: 0x000AF524 File Offset: 0x000AD724
		public override void Animate()
		{
			base.Opacity = new float?((this.m_componentCreature.ComponentSpawn.SpawnDuration > 0f) ? ((float)MathUtils.Saturate((this.m_subsystemGameInfo.TotalElapsedGameTime - this.m_componentCreature.ComponentSpawn.SpawnTime) / (double)this.m_componentCreature.ComponentSpawn.SpawnDuration)) : 1f);
			if (this.m_componentCreature.ComponentSpawn.DespawnTime != null)
			{
				base.Opacity = new float?(MathUtils.Min(base.Opacity.Value, (float)MathUtils.Saturate(1.0 - (this.m_subsystemGameInfo.TotalElapsedGameTime - this.m_componentCreature.ComponentSpawn.DespawnTime.Value) / (double)this.m_componentCreature.ComponentSpawn.DespawnDuration)));
			}
			base.DiffuseColor = new Vector3?(Vector3.Lerp(Vector3.One, new Vector3(1f, 0f, 0f), this.m_injuryColorFactor));
			if (base.Opacity != null && base.Opacity.Value < 1f)
			{
				bool num = this.m_componentCreature.ComponentBody.ImmersionFactor >= 1f;
				bool flag = this.m_subsystemSky.ViewUnderWaterDepth > 0f;
				this.RenderingMode = ((num == flag) ? ModelRenderingMode.TransparentAfterWater : ModelRenderingMode.TransparentBeforeWater);
				return;
			}
			this.RenderingMode = ModelRenderingMode.Solid;
		}

		// Token: 0x060011FD RID: 4605 RVA: 0x000AF6A4 File Offset: 0x000AD8A4
		public override void Load(ValuesDictionary valuesDictionary, IdToEntityMap idToEntityMap)
		{
			base.Load(valuesDictionary, idToEntityMap);
			this.m_subsystemTime = base.Project.FindSubsystem<SubsystemTime>(true);
			this.m_subsystemSky = base.Project.FindSubsystem<SubsystemSky>(true);
			this.m_subsystemGameInfo = base.Project.FindSubsystem<SubsystemGameInfo>(true);
			this.m_componentCreature = base.Entity.FindComponent<ComponentCreature>(true);
			this.m_componentCreature.ComponentHealth.Attacked += delegate(ComponentCreature attacker)
			{
				if (this.DeathPhase == 0f && this.m_componentCreature.ComponentHealth.Health == 0f)
				{
					this.DeathCauseOffset = attacker.ComponentBody.BoundingBox.Center() - this.m_componentCreature.ComponentBody.BoundingBox.Center();
				}
			};
		}

		// Token: 0x060011FE RID: 4606 RVA: 0x000AF71D File Offset: 0x000AD91D
		public override void OnEntityAdded()
		{
			this.m_componentCreature.ComponentBody.PositionChanged += delegate(ComponentFrame <p0>)
			{
				this.m_eyePosition = null;
			};
			this.m_componentCreature.ComponentBody.RotationChanged += delegate(ComponentFrame <p0>)
			{
				this.m_eyeRotation = null;
			};
		}

		// Token: 0x060011FF RID: 4607 RVA: 0x000AF758 File Offset: 0x000AD958
		public virtual void Update(float dt)
		{
			if (this.LookRandomOrder)
			{
				Matrix matrix = this.m_componentCreature.ComponentBody.Matrix;
				Vector3 v = Vector3.Normalize(this.m_randomLookPoint - this.m_componentCreature.ComponentCreatureModel.EyePosition);
				if (this.m_random.Float(0f, 1f) < 0.25f * dt || Vector3.Dot(matrix.Forward, v) < 0.2f)
				{
					float s = this.m_random.Float(-5f, 5f);
					float s2 = this.m_random.Float(-1f, 1f);
					float s3 = this.m_random.Float(3f, 8f);
					this.m_randomLookPoint = this.m_componentCreature.ComponentCreatureModel.EyePosition + s3 * matrix.Forward + s2 * matrix.Up + s * matrix.Right;
				}
				this.LookAtOrder = new Vector3?(this.m_randomLookPoint);
			}
			if (this.LookAtOrder != null)
			{
				Vector3 forward = this.m_componentCreature.ComponentBody.Matrix.Forward;
				Vector3 v2 = this.LookAtOrder.Value - this.m_componentCreature.ComponentCreatureModel.EyePosition;
				float x = Vector2.Angle(new Vector2(forward.X, forward.Z), new Vector2(v2.X, v2.Z));
				float y = MathUtils.Asin(0.99f * Vector3.Normalize(v2).Y);
				this.m_componentCreature.ComponentLocomotion.LookOrder = new Vector2(x, y) - this.m_componentCreature.ComponentLocomotion.LookAngles;
			}
			if (this.HeadShakeOrder > 0f)
			{
				this.HeadShakeOrder = MathUtils.Max(this.HeadShakeOrder - dt, 0f);
				float num = 1f * MathUtils.Saturate(4f * this.HeadShakeOrder);
				this.m_componentCreature.ComponentLocomotion.LookOrder = new Vector2(num * (float)MathUtils.Sin(16.0 * this.m_subsystemTime.GameTime + (double)(0.01f * (float)this.GetHashCode())), 0f) - this.m_componentCreature.ComponentLocomotion.LookAngles;
			}
			if (this.m_componentCreature.ComponentHealth.Health == 0f)
			{
				this.DeathPhase = MathUtils.Min(this.DeathPhase + 3f * dt, 1f);
			}
			if (this.m_componentCreature.ComponentHealth.HealthChange < 0f)
			{
				this.m_injuryColorFactor = 1f;
			}
			this.m_injuryColorFactor = MathUtils.Saturate(this.m_injuryColorFactor - 3f * dt);
			this.m_eyePosition = null;
			this.m_eyeRotation = null;
			this.LookRandomOrder = false;
			this.LookAtOrder = null;
		}

		// Token: 0x06001200 RID: 4608 RVA: 0x000AFA80 File Offset: 0x000ADC80
		public virtual Vector3 CalculateEyePosition()
		{
			Matrix matrix = this.m_componentCreature.ComponentBody.Matrix;
			return this.m_componentCreature.ComponentBody.Position + matrix.Up * 0.95f * this.m_componentCreature.ComponentBody.BoxSize.Y + matrix.Forward * 0.45f * this.m_componentCreature.ComponentBody.BoxSize.Z;
		}

		// Token: 0x06001201 RID: 4609 RVA: 0x000AFB10 File Offset: 0x000ADD10
		public virtual Quaternion CalculateEyeRotation()
		{
			return this.m_componentCreature.ComponentBody.Rotation * Quaternion.CreateFromYawPitchRoll(0f - this.m_componentCreature.ComponentLocomotion.LookAngles.X, this.m_componentCreature.ComponentLocomotion.LookAngles.Y, 0f);
		}

		// Token: 0x04000ADC RID: 2780
		public SubsystemTime m_subsystemTime;

		// Token: 0x04000ADD RID: 2781
		public SubsystemGameInfo m_subsystemGameInfo;

		// Token: 0x04000ADE RID: 2782
		public ComponentCreature m_componentCreature;

		// Token: 0x04000ADF RID: 2783
		public Vector3? m_eyePosition;

		// Token: 0x04000AE0 RID: 2784
		public Quaternion? m_eyeRotation;

		// Token: 0x04000AE1 RID: 2785
		public float m_injuryColorFactor;

		// Token: 0x04000AE2 RID: 2786
		public Vector3 m_randomLookPoint;

		// Token: 0x04000AE3 RID: 2787
		public Game.Random m_random = new Game.Random();

		// Token: 0x04000AE9 RID: 2793
		public bool LastAttackOrder;

		// Token: 0x04000AEA RID: 2794
		public bool LastFeedOrder;

		// Token: 0x04000AF3 RID: 2803
		public bool m_feedOrder;

		// Token: 0x04000AF4 RID: 2804
		public bool m_attackOrder;
	}
}
