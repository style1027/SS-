using System;
using Engine;
using Engine.Graphics;
using GameEntitySystem;
using TemplatesDatabase;

namespace Game
{
	// Token: 0x02000216 RID: 534
	public class ComponentBirdModel : ComponentCreatureModel
	{
		// Token: 0x17000142 RID: 322
		// (get) Token: 0x060010C3 RID: 4291 RVA: 0x000A5F37 File Offset: 0x000A4137
		// (set) Token: 0x060010C4 RID: 4292 RVA: 0x000A5F3F File Offset: 0x000A413F
		public float FlyPhase { get; set; }

		// Token: 0x060010C5 RID: 4293 RVA: 0x000A5F48 File Offset: 0x000A4148
		public override void Update(float dt)
		{
			float num = Vector3.Dot(this.m_componentCreature.ComponentBody.Velocity, this.m_componentCreature.ComponentBody.Matrix.Forward);
			if (MathUtils.Abs(num) > 0.1f)
			{
				base.MovementAnimationPhase += num * dt * this.m_walkAnimationSpeed;
			}
			else
			{
				float num2 = MathUtils.Floor(base.MovementAnimationPhase);
				if (base.MovementAnimationPhase != num2)
				{
					if (base.MovementAnimationPhase - num2 > 0.5f)
					{
						base.MovementAnimationPhase = MathUtils.Min(base.MovementAnimationPhase + 2f * dt, num2 + 1f);
					}
					else
					{
						base.MovementAnimationPhase = MathUtils.Max(base.MovementAnimationPhase - 2f * dt, num2);
					}
				}
			}
			float num3 = (0f - this.m_walkBobHeight) * MathUtils.Sqr(MathUtils.Sin(6.2831855f * base.MovementAnimationPhase));
			float num4 = MathUtils.Min(12f * this.m_subsystemTime.GameTimeDelta, 1f);
			base.Bob += num4 * (num3 - base.Bob);
			if (this.m_hasWings)
			{
				if (this.m_componentCreature.ComponentLocomotion.LastFlyOrder != null)
				{
					float num5 = (this.m_componentCreature.ComponentLocomotion.LastFlyOrder.Value.LengthSquared() > 0.99f) ? 1.5f : 1f;
					this.FlyPhase = MathUtils.Remainder(this.FlyPhase + this.m_flyAnimationSpeed * num5 * dt, 1f);
					if (this.m_componentCreature.ComponentLocomotion.LastFlyOrder.Value.Y < -0.1f && this.m_componentCreature.ComponentBody.Velocity.Length() > 4f)
					{
						this.FlyPhase = 0.72f;
					}
				}
				else if (this.FlyPhase != 1f)
				{
					this.FlyPhase = MathUtils.Min(this.FlyPhase + this.m_flyAnimationSpeed * dt, 1f);
				}
			}
			if (base.FeedOrder)
			{
				this.m_peckPhase += this.m_peckAnimationSpeed * dt;
				if (this.m_peckPhase > 0.75f)
				{
					this.m_peckPhase -= 0.5f;
				}
			}
			else if (this.m_peckPhase != 0f)
			{
				this.m_peckPhase = MathUtils.Remainder(MathUtils.Min(this.m_peckPhase + this.m_peckAnimationSpeed * dt, 1f), 1f);
			}
			base.FeedOrder = false;
			base.Update(dt);
		}

		// Token: 0x060010C6 RID: 4294 RVA: 0x000A61E8 File Offset: 0x000A43E8
		public override void Animate()
		{
			bool flag = false;
			bool skip = false;
			ModsManager.HookAction("OnModelAnimate", delegate(ModLoader loader)
			{
				loader.OnModelAnimate(this, out skip);
				flag |= skip;
				return false;
			});
			if (flag)
			{
				base.Animate();
				return;
			}
			float num = 0f;
			if (this.m_hasWings)
			{
				num += 1.2f * MathUtils.Sin(6.2831855f * (this.FlyPhase + 0.75f));
				if (this.m_componentCreature.ComponentBody.StandingOnValue != null)
				{
					num += 0.3f * MathUtils.Sin(6.2831855f * base.MovementAnimationPhase);
				}
			}
			float num2;
			float num3;
			if (this.m_componentCreature.ComponentBody.StandingOnValue != null || this.m_componentCreature.ComponentBody.ImmersionFactor > 0f || this.m_componentCreature.ComponentLocomotion.FlySpeed == 0f)
			{
				num2 = 0.6f * MathUtils.Sin(6.2831855f * base.MovementAnimationPhase);
				num3 = 0f - num2;
			}
			else
			{
				num3 = (num2 = 0f - MathUtils.DegToRad(60f));
			}
			Vector3 vector = this.m_componentCreature.ComponentBody.Rotation.ToYawPitchRoll();
			if (this.m_componentCreature.ComponentHealth.Health > 0f)
			{
				float yaw = this.m_componentCreature.ComponentLocomotion.LookAngles.X / 2f;
				float yaw2 = this.m_componentCreature.ComponentLocomotion.LookAngles.X / 2f;
				float num4 = 0f;
				float num5 = 0f;
				if (this.m_componentCreature.ComponentBody.StandingOnValue != null || this.m_componentCreature.ComponentBody.ImmersionFactor > 0f)
				{
					num4 = 0.5f * MathUtils.Sin(6.2831855f * base.MovementAnimationPhase / 2f);
					num5 = 0f - num4;
				}
				float num6 = MathUtils.Cos(6.2831855f * this.m_peckPhase);
				num4 -= 1.25f * (1f - ((num6 >= 0f) ? num6 : (-0.5f * num6)));
				num4 += this.m_componentCreature.ComponentLocomotion.LookAngles.Y;
				base.SetBoneTransform(this.m_bodyBone.Index, new Matrix?(Matrix.CreateFromYawPitchRoll(vector.X, 0f, 0f) * Matrix.CreateTranslation(this.m_componentCreature.ComponentBody.Position + new Vector3(0f, base.Bob, 0f))));
				base.SetBoneTransform(this.m_neckBone.Index, new Matrix?(Matrix.CreateFromYawPitchRoll(yaw2, num4, 0f)));
				base.SetBoneTransform(this.m_headBone.Index, new Matrix?(Matrix.CreateFromYawPitchRoll(yaw, num5 + MathUtils.Clamp(vector.Y, -0.7853982f, 0.7853982f), vector.Z)));
				if (this.m_hasWings)
				{
					base.SetBoneTransform(this.m_wing1Bone.Index, new Matrix?(Matrix.CreateRotationY(num)));
					base.SetBoneTransform(this.m_wing2Bone.Index, new Matrix?(Matrix.CreateRotationY(0f - num)));
				}
				base.SetBoneTransform(this.m_leg1Bone.Index, new Matrix?(Matrix.CreateRotationX(num2)));
				base.SetBoneTransform(this.m_leg2Bone.Index, new Matrix?(Matrix.CreateRotationX(num3)));
			}
			else
			{
				float num7 = 1f - base.DeathPhase;
				float num8 = this.m_componentCreature.ComponentBody.BoundingBox.Max.Y - this.m_componentCreature.ComponentBody.BoundingBox.Min.Y;
				Vector3 position = this.m_componentCreature.ComponentBody.Position + 0.5f * num8 * Vector3.Normalize(this.m_componentCreature.ComponentBody.Matrix.Forward * new Vector3(1f, 0f, 1f));
				base.SetBoneTransform(this.m_bodyBone.Index, new Matrix?(Matrix.CreateFromYawPitchRoll(vector.X, 1.5707964f * base.DeathPhase, 0f) * Matrix.CreateTranslation(position)));
				base.SetBoneTransform(this.m_neckBone.Index, new Matrix?(Matrix.Identity));
				base.SetBoneTransform(this.m_headBone.Index, new Matrix?(Matrix.Identity));
				if (this.m_hasWings)
				{
					base.SetBoneTransform(this.m_wing1Bone.Index, new Matrix?(Matrix.CreateRotationY(num * num7)));
					base.SetBoneTransform(this.m_wing2Bone.Index, new Matrix?(Matrix.CreateRotationY((0f - num) * num7)));
				}
				base.SetBoneTransform(this.m_leg1Bone.Index, new Matrix?(Matrix.CreateRotationX(num2 * num7)));
				base.SetBoneTransform(this.m_leg2Bone.Index, new Matrix?(Matrix.CreateRotationX(num3 * num7)));
			}
			base.Animate();
		}

		// Token: 0x060010C7 RID: 4295 RVA: 0x000A6734 File Offset: 0x000A4934
		public override void Load(ValuesDictionary valuesDictionary, IdToEntityMap idToEntityMap)
		{
			base.Load(valuesDictionary, idToEntityMap);
			this.m_flyAnimationSpeed = valuesDictionary.GetValue<float>("FlyAnimationSpeed");
			this.m_walkAnimationSpeed = valuesDictionary.GetValue<float>("WalkAnimationSpeed");
			this.m_peckAnimationSpeed = valuesDictionary.GetValue<float>("PeckAnimationSpeed");
			this.m_walkBobHeight = valuesDictionary.GetValue<float>("WalkBobHeight");
		}

		// Token: 0x060010C8 RID: 4296 RVA: 0x000A6790 File Offset: 0x000A4990
		public override void SetModel(Model model)
		{
			base.SetModel(model);
			if (base.Model != null)
			{
				this.m_bodyBone = base.Model.FindBone("Body", true);
				this.m_neckBone = base.Model.FindBone("Neck", true);
				this.m_headBone = base.Model.FindBone("Head", true);
				this.m_leg1Bone = base.Model.FindBone("Leg1", true);
				this.m_leg2Bone = base.Model.FindBone("Leg2", true);
				this.m_wing1Bone = base.Model.FindBone("Wing1", false);
				this.m_wing2Bone = base.Model.FindBone("Wing2", false);
			}
			else
			{
				this.m_bodyBone = null;
				this.m_neckBone = null;
				this.m_headBone = null;
				this.m_leg1Bone = null;
				this.m_leg2Bone = null;
				this.m_wing1Bone = null;
				this.m_wing2Bone = null;
			}
			this.m_hasWings = (this.m_wing1Bone != null && this.m_wing2Bone != null);
		}

		// Token: 0x04000A13 RID: 2579
		private bool m_hasWings;

		// Token: 0x04000A14 RID: 2580
		private ModelBone m_bodyBone;

		// Token: 0x04000A15 RID: 2581
		private ModelBone m_neckBone;

		// Token: 0x04000A16 RID: 2582
		private ModelBone m_headBone;

		// Token: 0x04000A17 RID: 2583
		private ModelBone m_leg1Bone;

		// Token: 0x04000A18 RID: 2584
		private ModelBone m_leg2Bone;

		// Token: 0x04000A19 RID: 2585
		private ModelBone m_wing1Bone;

		// Token: 0x04000A1A RID: 2586
		private ModelBone m_wing2Bone;

		// Token: 0x04000A1B RID: 2587
		private float m_flyAnimationSpeed;

		// Token: 0x04000A1C RID: 2588
		private float m_walkAnimationSpeed;

		// Token: 0x04000A1D RID: 2589
		private float m_peckAnimationSpeed;

		// Token: 0x04000A1E RID: 2590
		private float m_walkBobHeight;

		// Token: 0x04000A1F RID: 2591
		private float m_peckPhase;
	}
}
