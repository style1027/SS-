using System;
using Engine;
using GameEntitySystem;

namespace Game.NetWork.Packages
{
	// Token: 0x0200047F RID: 1151
	public class ProjectilePackage : IPackage
	{
		// Token: 0x170006C4 RID: 1732
		// (get) Token: 0x06002814 RID: 10260 RVA: 0x0014D0DA File Offset: 0x0014B2DA
		public byte ID
		{
			get
			{
				return 28;
			}
		}

		// Token: 0x170006C5 RID: 1733
		// (get) Token: 0x06002815 RID: 10261 RVA: 0x0014D0DE File Offset: 0x0014B2DE
		// (set) Token: 0x06002816 RID: 10262 RVA: 0x0014D0E6 File Offset: 0x0014B2E6
		public Client To { get; set; }

		// Token: 0x170006C6 RID: 1734
		// (get) Token: 0x06002817 RID: 10263 RVA: 0x0014D0EF File Offset: 0x0014B2EF
		// (set) Token: 0x06002818 RID: 10264 RVA: 0x0014D0F7 File Offset: 0x0014B2F7
		public Client Except { get; set; }

		// Token: 0x170006C7 RID: 1735
		// (get) Token: 0x06002819 RID: 10265 RVA: 0x0014D100 File Offset: 0x0014B300
		// (set) Token: 0x0600281A RID: 10266 RVA: 0x0014D108 File Offset: 0x0014B308
		public Client From { get; set; }

		// Token: 0x170006C8 RID: 1736
		// (get) Token: 0x0600281B RID: 10267 RVA: 0x0014D111 File Offset: 0x0014B311
		public ClientState MinNeedState
		{
			get
			{
				return ClientState.ProjectLoaded;
			}
		}

		// Token: 0x0600281C RID: 10268 RVA: 0x0014D114 File Offset: 0x0014B314
		public ProjectilePackage()
		{
		}

		// Token: 0x0600281D RID: 10269 RVA: 0x0014D11C File Offset: 0x0014B31C
		public ProjectilePackage(Projectile projectile)
		{
			this.m_value = projectile.Value;
			this.m_position = projectile.Position;
			this.m_velocity = projectile.Velocity;
			this.m_trailOfffset = projectile.TrailOffset;
			this.m_angularVelocity = projectile.AngularVelocity;
			this.m_ownerId = ((projectile.Owner == null) ? 0 : projectile.Owner.Entity.EntityId);
			this.m_isFireProjectile = projectile.IsFireProjectile;
		}

		// Token: 0x0600281E RID: 10270 RVA: 0x0014D198 File Offset: 0x0014B398
		public void WriteData(PackageStreamWriter writer)
		{
			writer.Write(this.m_value);
			writer.Write(this.m_position);
			writer.Write(this.m_velocity);
			writer.Write(this.m_trailOfffset);
			writer.Write(this.m_angularVelocity);
			writer.Write(this.m_ownerId);
			writer.Write(this.m_isFireProjectile);
		}

		// Token: 0x0600281F RID: 10271 RVA: 0x0014D1FC File Offset: 0x0014B3FC
		public void ReadData(PackageStreamReader reader)
		{
			this.m_value = reader.ReadInt32();
			this.m_position = reader.ReadVector3();
			this.m_velocity = reader.ReadVector3();
			this.m_trailOfffset = reader.ReadVector3();
			this.m_angularVelocity = reader.ReadVector3();
			this.m_ownerId = reader.ReadUInt16();
			this.m_isFireProjectile = reader.ReadBoolean();
		}

		// Token: 0x06002820 RID: 10272 RVA: 0x0014D260 File Offset: 0x0014B460
		public void Handle(ProjectNet projectNet, NetNode netNode, bool isServer)
		{
			SubsystemProjectiles subsystem = projectNet.FindSubsystem<SubsystemProjectiles>();
			ComponentCreature creature = null;
			if (this.m_ownerId != 0)
			{
				projectNet.FindEntityById(this.m_ownerId, delegate(Entity entity)
				{
					creature = entity.FindComponent<ComponentCreature>();
				});
			}
			Projectile projectile = this.m_isFireProjectile ? subsystem.FireProjectileNet(this.m_value, this.m_position, this.m_velocity, this.m_angularVelocity, creature) : subsystem.AddProjectileNet(this.m_value, this.m_position, this.m_velocity, this.m_angularVelocity, creature);
			if (isServer)
			{
				netNode.QueuePackage(this);
			}
		}

		// Token: 0x04001A8D RID: 6797
		public int m_value;

		// Token: 0x04001A8E RID: 6798
		public Vector3 m_position;

		// Token: 0x04001A8F RID: 6799
		public Vector3 m_velocity;

		// Token: 0x04001A90 RID: 6800
		public Vector3 m_angularVelocity;

		// Token: 0x04001A91 RID: 6801
		public Vector3 m_trailOfffset;

		// Token: 0x04001A92 RID: 6802
		public ushort m_ownerId;

		// Token: 0x04001A93 RID: 6803
		public bool m_isFireProjectile;

		// Token: 0x02000787 RID: 1927
		public enum ProjectileTailInfo : byte
		{
			// Token: 0x04002521 RID: 9505
			None,
			// Token: 0x04002522 RID: 9506
			Smoke,
			// Token: 0x04002523 RID: 9507
			Fireworks,
			// Token: 0x04002524 RID: 9508
			IsOffsetZero = 4
		}
	}
}
