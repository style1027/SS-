using System;
using Engine;
using Game.NetWork;
using Game.NetWork.Packages;
using GameEntitySystem;
using TemplatesDatabase;

namespace Game
{
	// Token: 0x02000225 RID: 549
	public class ComponentDamage : Component, IUpdateable
	{
		// Token: 0x170001A4 RID: 420
		// (get) Token: 0x06001217 RID: 4631 RVA: 0x000B0277 File Offset: 0x000AE477
		// (set) Token: 0x06001218 RID: 4632 RVA: 0x000B027F File Offset: 0x000AE47F
		public float Hitpoints { get; set; }

		// Token: 0x170001A5 RID: 421
		// (get) Token: 0x06001219 RID: 4633 RVA: 0x000B0288 File Offset: 0x000AE488
		// (set) Token: 0x0600121A RID: 4634 RVA: 0x000B0290 File Offset: 0x000AE490
		public float HitpointsChange { get; set; }

		// Token: 0x170001A6 RID: 422
		// (get) Token: 0x0600121B RID: 4635 RVA: 0x000B0299 File Offset: 0x000AE499
		// (set) Token: 0x0600121C RID: 4636 RVA: 0x000B02A1 File Offset: 0x000AE4A1
		public float AttackResilience { get; set; }

		// Token: 0x170001A7 RID: 423
		// (get) Token: 0x0600121D RID: 4637 RVA: 0x000B02AA File Offset: 0x000AE4AA
		// (set) Token: 0x0600121E RID: 4638 RVA: 0x000B02B2 File Offset: 0x000AE4B2
		public string DamageSoundName { get; set; }

		// Token: 0x170001A8 RID: 424
		// (get) Token: 0x0600121F RID: 4639 RVA: 0x000B02BB File Offset: 0x000AE4BB
		public UpdateOrder UpdateOrder
		{
			get
			{
				return UpdateOrder.Default;
			}
		}

		// Token: 0x06001220 RID: 4640 RVA: 0x000B02C0 File Offset: 0x000AE4C0
		public void Damage(float amount)
		{
			if (CommonLib.WorkType == WorkType.Client)
			{
				return;
			}
			if (amount > 0f && this.Hitpoints > 0f)
			{
				this.Hitpoints = MathUtils.Max(this.Hitpoints - amount, 0f);
			}
			CommonLib.Net.QueuePackage(new ComponentHealthPackage(this));
		}

		// Token: 0x06001221 RID: 4641 RVA: 0x000B0314 File Offset: 0x000AE514
		public void Update(float dt)
		{
			Vector3 position = this.m_componentBody.Position;
			if (this.Hitpoints <= 0f)
			{
				if (CommonLib.WorkType != WorkType.Client)
				{
					CommonLib.Net.QueuePackage(new ComponentHealthPackage(this));
				}
				this.m_subsystemParticles.AddParticleSystem(new BlockDebrisParticleSystem(this.m_subsystemTerrain, position + this.m_componentBody.StanceBoxSize.Y / 2f * Vector3.UnitY, this.m_debrisStrength, this.m_debrisScale, Color.White, this.m_debrisTextureSlot));
				this.m_subsystemAudio.PlayRandomSound(this.DamageSoundName, 1f, 0f, this.m_componentBody.Position, 4f, true);
				base.Project.RemoveEntity(base.Entity, true);
			}
			float num = MathUtils.Abs(this.m_componentBody.CollisionVelocityChange.Y);
			if (num > this.m_fallResilience)
			{
				float amount = MathUtils.Sqr(MathUtils.Max(num - this.m_fallResilience, 0f)) / 15f;
				this.Damage(amount);
			}
			if (position.Y < -10f || position.Y > 276f)
			{
				this.Damage(this.Hitpoints);
			}
			if (this.m_componentOnFire != null && (this.m_componentOnFire.IsOnFire || this.m_componentOnFire.TouchesFire))
			{
				this.Damage(dt / this.m_fireResilience);
			}
			this.HitpointsChange = this.Hitpoints - this.m_lastHitpoints;
			this.m_lastHitpoints = this.Hitpoints;
		}

		// Token: 0x06001222 RID: 4642 RVA: 0x000B04A0 File Offset: 0x000AE6A0
		public override void Load(ValuesDictionary valuesDictionary, IdToEntityMap idToEntityMap)
		{
			this.m_subsystemTerrain = base.Project.FindSubsystem<SubsystemTerrain>(true);
			this.m_subsystemAudio = base.Project.FindSubsystem<SubsystemAudio>(true);
			this.m_subsystemParticles = base.Project.FindSubsystem<SubsystemParticles>(true);
			this.m_componentBody = base.Entity.FindComponent<ComponentBody>(true);
			this.m_componentOnFire = base.Entity.FindComponent<ComponentOnFire>();
			this.Hitpoints = valuesDictionary.GetValue<float>("Hitpoints");
			this.AttackResilience = valuesDictionary.GetValue<float>("AttackResilience");
			this.m_fallResilience = valuesDictionary.GetValue<float>("FallResilience");
			this.m_fireResilience = valuesDictionary.GetValue<float>("FireResilience");
			this.m_debrisTextureSlot = valuesDictionary.GetValue<int>("DebrisTextureSlot");
			this.m_debrisStrength = valuesDictionary.GetValue<float>("DebrisStrength");
			this.m_debrisScale = valuesDictionary.GetValue<float>("DebrisScale");
			this.DamageSoundName = valuesDictionary.GetValue<string>("DestructionSoundName");
		}

		// Token: 0x06001223 RID: 4643 RVA: 0x000B058E File Offset: 0x000AE78E
		public override void Save(ValuesDictionary valuesDictionary, EntityToIdMap entityToIdMap)
		{
			valuesDictionary.SetValue<float>("Hitpoints", this.Hitpoints);
		}

		// Token: 0x04000B0B RID: 2827
		public SubsystemTerrain m_subsystemTerrain;

		// Token: 0x04000B0C RID: 2828
		public SubsystemAudio m_subsystemAudio;

		// Token: 0x04000B0D RID: 2829
		public SubsystemParticles m_subsystemParticles;

		// Token: 0x04000B0E RID: 2830
		public ComponentBody m_componentBody;

		// Token: 0x04000B0F RID: 2831
		public ComponentOnFire m_componentOnFire;

		// Token: 0x04000B10 RID: 2832
		public float m_lastHitpoints;

		// Token: 0x04000B11 RID: 2833
		public float m_fallResilience;

		// Token: 0x04000B12 RID: 2834
		public float m_fireResilience;

		// Token: 0x04000B13 RID: 2835
		public int m_debrisTextureSlot;

		// Token: 0x04000B14 RID: 2836
		public float m_debrisStrength;

		// Token: 0x04000B15 RID: 2837
		public float m_debrisScale;
	}
}
