using System;
using Engine;
using GameEntitySystem;
using TemplatesDatabase;

namespace Game
{
	// Token: 0x02000219 RID: 537
	public class ComponentBoat : Component, IUpdateable
	{
		// Token: 0x17000149 RID: 329
		// (get) Token: 0x060010E2 RID: 4322 RVA: 0x000A75D3 File Offset: 0x000A57D3
		// (set) Token: 0x060010E3 RID: 4323 RVA: 0x000A75DB File Offset: 0x000A57DB
		public float MoveOrder { get; set; }

		// Token: 0x1700014A RID: 330
		// (get) Token: 0x060010E4 RID: 4324 RVA: 0x000A75E4 File Offset: 0x000A57E4
		// (set) Token: 0x060010E5 RID: 4325 RVA: 0x000A75EC File Offset: 0x000A57EC
		public float TurnOrder { get; set; }

		// Token: 0x1700014B RID: 331
		// (get) Token: 0x060010E6 RID: 4326 RVA: 0x000A75F5 File Offset: 0x000A57F5
		// (set) Token: 0x060010E7 RID: 4327 RVA: 0x000A75FD File Offset: 0x000A57FD
		public float Health { get; set; }

		// Token: 0x1700014C RID: 332
		// (get) Token: 0x060010E8 RID: 4328 RVA: 0x000A7606 File Offset: 0x000A5806
		public UpdateOrder UpdateOrder
		{
			get
			{
				return UpdateOrder.Default;
			}
		}

		// Token: 0x060010E9 RID: 4329 RVA: 0x000A7609 File Offset: 0x000A5809
		public void Injure(float amount, ComponentCreature attacker, bool ignoreInvulnerability)
		{
			if (amount > 0f)
			{
				this.Health = MathUtils.Max(this.Health - amount, 0f);
			}
		}

		// Token: 0x060010EA RID: 4330 RVA: 0x000A762C File Offset: 0x000A582C
		public void Update(float dt)
		{
			if (this.m_componentDamage.Hitpoints < 0.33f)
			{
				this.m_componentBody.Density = 1.15f;
				if (this.m_componentDamage.Hitpoints - this.m_componentDamage.HitpointsChange >= 0.33f && this.m_componentBody.ImmersionFactor > 0f)
				{
					this.m_subsystemAudio.PlaySound("Audio/Sinking", 1f, 0f, this.m_componentBody.Position, 4f, true);
				}
			}
			else if (this.m_componentDamage.Hitpoints < 0.66f)
			{
				this.m_componentBody.Density = 0.7f;
				if (this.m_componentDamage.Hitpoints - this.m_componentDamage.HitpointsChange >= 0.66f && this.m_componentBody.ImmersionFactor > 0f)
				{
					this.m_subsystemAudio.PlaySound("Audio/Sinking", 1f, 0f, this.m_componentBody.Position, 4f, true);
				}
			}
			bool num = this.m_componentBody.ImmersionFactor > 0.95f;
			bool num2 = !num && this.m_componentBody.ImmersionFactor > 0.01f && this.m_componentBody.StandingOnValue == null && this.m_componentBody.StandingOnBody == null;
			this.m_turnSpeed += 2.5f * this.m_subsystemTime.GameTimeDelta * (1f * this.TurnOrder - this.m_turnSpeed);
			Quaternion rotation = this.m_componentBody.Rotation;
			float num3 = MathUtils.Atan2(2f * rotation.Y * rotation.W - 2f * rotation.X * rotation.Z, 1f - 2f * rotation.Y * rotation.Y - 2f * rotation.Z * rotation.Z);
			if (num2)
			{
				num3 -= this.m_turnSpeed * dt;
			}
			this.m_componentBody.Rotation = Quaternion.CreateFromAxisAngle(Vector3.UnitY, num3);
			if (num2 && this.MoveOrder != 0f)
			{
				this.m_componentBody.Velocity += dt * 3f * this.MoveOrder * this.m_componentBody.Matrix.Forward;
			}
			if (num)
			{
				this.m_componentDamage.Damage(0.005f * dt);
				if (this.m_componentMount.Rider != null)
				{
					this.m_componentMount.Rider.StartDismounting();
				}
			}
			this.MoveOrder = 0f;
			this.TurnOrder = 0f;
		}

		// Token: 0x060010EB RID: 4331 RVA: 0x000A78DC File Offset: 0x000A5ADC
		public override void Load(ValuesDictionary valuesDictionary, IdToEntityMap idToEntityMap)
		{
			this.m_subsystemTime = base.Project.FindSubsystem<SubsystemTime>(true);
			this.m_subsystemAudio = base.Project.FindSubsystem<SubsystemAudio>(true);
			this.m_componentMount = base.Entity.FindComponent<ComponentMount>(true);
			this.m_componentBody = base.Entity.FindComponent<ComponentBody>(true);
			this.m_componentDamage = base.Entity.FindComponent<ComponentDamage>(true);
		}

		// Token: 0x04000A2F RID: 2607
		public SubsystemTime m_subsystemTime;

		// Token: 0x04000A30 RID: 2608
		public SubsystemAudio m_subsystemAudio;

		// Token: 0x04000A31 RID: 2609
		public ComponentMount m_componentMount;

		// Token: 0x04000A32 RID: 2610
		public ComponentBody m_componentBody;

		// Token: 0x04000A33 RID: 2611
		public ComponentDamage m_componentDamage;

		// Token: 0x04000A34 RID: 2612
		public float m_turnSpeed;
	}
}
