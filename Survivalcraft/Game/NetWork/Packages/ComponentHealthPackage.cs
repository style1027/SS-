using System;
using Engine;
using GameEntitySystem;

namespace Game.NetWork.Packages
{
	// Token: 0x02000479 RID: 1145
	public class ComponentHealthPackage : IPackage
	{
		// Token: 0x170006A6 RID: 1702
		// (get) Token: 0x060027B8 RID: 10168 RVA: 0x0014C21C File Offset: 0x0014A41C
		public byte ID
		{
			get
			{
				return 18;
			}
		}

		// Token: 0x170006A7 RID: 1703
		// (get) Token: 0x060027B9 RID: 10169 RVA: 0x0014C220 File Offset: 0x0014A420
		// (set) Token: 0x060027BA RID: 10170 RVA: 0x0014C228 File Offset: 0x0014A428
		public Client To { get; set; }

		// Token: 0x170006A8 RID: 1704
		// (get) Token: 0x060027BB RID: 10171 RVA: 0x0014C231 File Offset: 0x0014A431
		// (set) Token: 0x060027BC RID: 10172 RVA: 0x0014C239 File Offset: 0x0014A439
		public Client Except { get; set; }

		// Token: 0x170006A9 RID: 1705
		// (get) Token: 0x060027BD RID: 10173 RVA: 0x0014C242 File Offset: 0x0014A442
		// (set) Token: 0x060027BE RID: 10174 RVA: 0x0014C24A File Offset: 0x0014A44A
		public Client From { get; set; }

		// Token: 0x170006AA RID: 1706
		// (get) Token: 0x060027BF RID: 10175 RVA: 0x0014C253 File Offset: 0x0014A453
		public ClientState MinNeedState
		{
			get
			{
				return ClientState.ProjectLoaded;
			}
		}

		// Token: 0x060027C0 RID: 10176 RVA: 0x0014C256 File Offset: 0x0014A456
		public ComponentHealthPackage()
		{
		}

		// Token: 0x060027C1 RID: 10177 RVA: 0x0014C25E File Offset: 0x0014A45E
		public ComponentHealthPackage(ComponentHealth health)
		{
			this.m_targetId = health.Entity.EntityId;
			this.m_health = health.Health;
			this.m_type = ComponentHealthPackage.EventType.SyncHealth;
		}

		// Token: 0x060027C2 RID: 10178 RVA: 0x0014C28A File Offset: 0x0014A48A
		public ComponentHealthPackage(ComponentDamage health)
		{
			this.m_targetId = health.Entity.EntityId;
			this.m_health = health.Hitpoints;
			this.m_type = ComponentHealthPackage.EventType.Damage;
		}

		// Token: 0x060027C3 RID: 10179 RVA: 0x0014C2B8 File Offset: 0x0014A4B8
		public ComponentHealthPackage(ComponentHealth target, ComponentCreature attacker, float amount, string cuase, bool ignoreInvulnerability = false, bool isRequest = false, ComponentHealthPackage.RequestInjureType requestInjureType = ComponentHealthPackage.RequestInjureType.Unkonw)
		{
			this.m_type = (isRequest ? ComponentHealthPackage.EventType.RequestInjure : ComponentHealthPackage.EventType.Injure);
			this.m_amount = amount;
			this.m_attackerId = ((attacker == null) ? 0 : attacker.Entity.EntityId);
			this.m_health = target.Health;
			this.m_targetId = target.Entity.EntityId;
			this.m_cuase = cuase;
			this.m_ignoreInvulnerability = ignoreInvulnerability;
			this.m_requestInjureType = requestInjureType;
		}

		// Token: 0x060027C4 RID: 10180 RVA: 0x0014C32C File Offset: 0x0014A52C
		public ComponentHealthPackage(Vector3 position, Vector3 velocity, Color color, string text)
		{
			this.m_position = position;
			this.m_velocity = velocity;
			this.m_color = color;
			this.m_text = text;
			this.m_type = ComponentHealthPackage.EventType.HitResult;
		}

		// Token: 0x060027C5 RID: 10181 RVA: 0x0014C358 File Offset: 0x0014A558
		public void WriteData(PackageStreamWriter writer)
		{
			writer.WriteEnum<ComponentHealthPackage.EventType>(this.m_type);
			switch (this.m_type)
			{
			case ComponentHealthPackage.EventType.HitResult:
				writer.Write(this.m_position);
				writer.Write(this.m_velocity);
				writer.Write(this.m_color);
				writer.Write(this.m_text);
				return;
			case ComponentHealthPackage.EventType.Injure:
				writer.Write(this.m_targetId);
				writer.Write(this.m_attackerId);
				writer.Write(this.m_health);
				writer.Write(this.m_ignoreInvulnerability);
				writer.Write(this.m_amount);
				writer.Write(this.m_cuase);
				return;
			case ComponentHealthPackage.EventType.RequestInjure:
				writer.Write(this.m_targetId);
				writer.Write(this.m_attackerId);
				writer.Write(this.m_health);
				writer.Write(this.m_ignoreInvulnerability);
				writer.Write(this.m_amount);
				writer.Write(this.m_cuase);
				writer.WriteEnum<ComponentHealthPackage.RequestInjureType>(this.m_requestInjureType);
				return;
			case ComponentHealthPackage.EventType.SyncHealth:
				writer.Write(this.m_targetId);
				writer.Write(this.m_health);
				return;
			case ComponentHealthPackage.EventType.Damage:
				writer.Write(this.m_targetId);
				writer.Write(this.m_health);
				return;
			default:
				return;
			}
		}

		// Token: 0x060027C6 RID: 10182 RVA: 0x0014C494 File Offset: 0x0014A694
		public void ReadData(PackageStreamReader reader)
		{
			this.m_type = reader.ReadEnum<ComponentHealthPackage.EventType>();
			switch (this.m_type)
			{
			case ComponentHealthPackage.EventType.HitResult:
				this.m_position = reader.ReadVector3();
				this.m_velocity = reader.ReadVector3();
				this.m_color = reader.ReadColor();
				this.m_text = reader.ReadString();
				return;
			case ComponentHealthPackage.EventType.Injure:
				this.m_targetId = reader.ReadUInt16();
				this.m_attackerId = reader.ReadUInt16();
				this.m_health = reader.ReadSingle();
				this.m_ignoreInvulnerability = reader.ReadBoolean();
				this.m_amount = reader.ReadSingle();
				this.m_cuase = reader.ReadString();
				return;
			case ComponentHealthPackage.EventType.RequestInjure:
				this.m_targetId = reader.ReadUInt16();
				this.m_attackerId = reader.ReadUInt16();
				this.m_health = reader.ReadSingle();
				this.m_ignoreInvulnerability = reader.ReadBoolean();
				this.m_amount = reader.ReadSingle();
				this.m_cuase = reader.ReadString();
				this.m_requestInjureType = reader.ReadEnum<ComponentHealthPackage.RequestInjureType>();
				return;
			case ComponentHealthPackage.EventType.SyncHealth:
				this.m_targetId = reader.ReadUInt16();
				this.m_health = reader.ReadSingle();
				return;
			case ComponentHealthPackage.EventType.Damage:
				this.m_targetId = reader.ReadUInt16();
				this.m_health = reader.ReadSingle();
				return;
			default:
				return;
			}
		}

		// Token: 0x060027C7 RID: 10183 RVA: 0x0014C5D0 File Offset: 0x0014A7D0
		public void Handle(ProjectNet projectNet, NetNode netNode, bool isServer)
		{
			switch (this.m_type)
			{
			case ComponentHealthPackage.EventType.HitResult:
			{
				HitValueParticleSystem particleSystem = new HitValueParticleSystem(this.m_position, this.m_velocity, this.m_color, this.m_text);
				float pitch = new Game.Random().Float(-0.2f, 0.2f);
				projectNet.FindSubsystem<SubsystemParticles>(true).AddParticleSystem(particleSystem);
				projectNet.FindSubsystem<SubsystemAudio>().PlaySound("Audio/Swoosh", 1f, pitch, this.m_position, 3f, false);
				return;
			}
			case ComponentHealthPackage.EventType.Injure:
				projectNet.FindEntityById(this.m_targetId, delegate(Entity entity)
				{
					ComponentHealth health = entity.FindComponent<ComponentHealth>();
					ComponentCreature attacker = null;
					if (health != null)
					{
						if (this.m_attackerId == 0)
						{
							health.NetInjure(this.m_amount, null, this.m_cuase);
							health.Health = this.m_health;
							return;
						}
						projectNet.FindEntityById(this.m_attackerId, delegate(Entity entity2)
						{
							attacker = entity2.FindComponent<ComponentCreature>();
							health.NetInjure(this.m_amount, attacker, this.m_cuase);
							health.Health = this.m_health;
						});
					}
				});
				return;
			case ComponentHealthPackage.EventType.RequestInjure:
				projectNet.FindEntityById(this.m_targetId, delegate(Entity entity)
				{
					ComponentHealth health = entity.FindComponent<ComponentHealth>();
					if (health != null)
					{
						if (this.m_attackerId == 0)
						{
							health.Injure(this.m_amount, null, this.m_ignoreInvulnerability, this.m_cuase);
							return;
						}
						projectNet.FindEntityById(this.m_attackerId, delegate(Entity entity2)
						{
							ComponentCreature attacker = entity2.FindComponent<ComponentCreature>();
							health.Injure(this.m_amount, attacker, this.m_ignoreInvulnerability, this.m_cuase);
						});
					}
				});
				return;
			case ComponentHealthPackage.EventType.SyncHealth:
				projectNet.FindEntityById(this.m_targetId, delegate(Entity e)
				{
					ComponentHealth h = e.FindComponent<ComponentHealth>();
					if (h != null)
					{
						h.Health = this.m_health;
					}
				});
				return;
			case ComponentHealthPackage.EventType.Damage:
				projectNet.FindEntityById(this.m_targetId, delegate(Entity e)
				{
					ComponentDamage h = e.FindComponent<ComponentDamage>();
					if (h != null)
					{
						h.Hitpoints = this.m_health;
					}
				});
				return;
			default:
				return;
			}
		}

		// Token: 0x04001A55 RID: 6741
		public float m_amount;

		// Token: 0x04001A56 RID: 6742
		public ushort m_attackerId;

		// Token: 0x04001A57 RID: 6743
		public string m_cuase;

		// Token: 0x04001A58 RID: 6744
		public ushort m_targetId;

		// Token: 0x04001A59 RID: 6745
		public bool m_ignoreInvulnerability;

		// Token: 0x04001A5A RID: 6746
		public Vector3 m_position;

		// Token: 0x04001A5B RID: 6747
		public Vector3 m_velocity;

		// Token: 0x04001A5C RID: 6748
		public Color m_color;

		// Token: 0x04001A5D RID: 6749
		public string m_text;

		// Token: 0x04001A5E RID: 6750
		public float m_health;

		// Token: 0x04001A5F RID: 6751
		public ComponentHealthPackage.EventType m_type;

		// Token: 0x04001A60 RID: 6752
		public ComponentHealthPackage.RequestInjureType m_requestInjureType;

		// Token: 0x02000775 RID: 1909
		public enum EventType
		{
			// Token: 0x040024E2 RID: 9442
			HitResult,
			// Token: 0x040024E3 RID: 9443
			Injure,
			// Token: 0x040024E4 RID: 9444
			RequestInjure,
			// Token: 0x040024E5 RID: 9445
			SyncHealth,
			// Token: 0x040024E6 RID: 9446
			Damage
		}

		// Token: 0x02000776 RID: 1910
		public enum RequestInjureType
		{
			// Token: 0x040024E8 RID: 9448
			Unkonw,
			// Token: 0x040024E9 RID: 9449
			Choke,
			// Token: 0x040024EA RID: 9450
			Cactus,
			// Token: 0x040024EB RID: 9451
			Fall,
			// Token: 0x040024EC RID: 9452
			Fire
		}
	}
}
