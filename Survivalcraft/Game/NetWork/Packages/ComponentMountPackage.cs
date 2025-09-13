using System;
using GameEntitySystem;

namespace Game.NetWork.Packages
{
	// Token: 0x0200047B RID: 1147
	public class ComponentMountPackage : IPackage
	{
		// Token: 0x170006B0 RID: 1712
		// (get) Token: 0x060027DC RID: 10204 RVA: 0x0014CA05 File Offset: 0x0014AC05
		public byte ID
		{
			get
			{
				return 19;
			}
		}

		// Token: 0x170006B1 RID: 1713
		// (get) Token: 0x060027DD RID: 10205 RVA: 0x0014CA09 File Offset: 0x0014AC09
		// (set) Token: 0x060027DE RID: 10206 RVA: 0x0014CA11 File Offset: 0x0014AC11
		public Client To { get; set; }

		// Token: 0x170006B2 RID: 1714
		// (get) Token: 0x060027DF RID: 10207 RVA: 0x0014CA1A File Offset: 0x0014AC1A
		// (set) Token: 0x060027E0 RID: 10208 RVA: 0x0014CA22 File Offset: 0x0014AC22
		public Client Except { get; set; }

		// Token: 0x170006B3 RID: 1715
		// (get) Token: 0x060027E1 RID: 10209 RVA: 0x0014CA2B File Offset: 0x0014AC2B
		// (set) Token: 0x060027E2 RID: 10210 RVA: 0x0014CA33 File Offset: 0x0014AC33
		public Client From { get; set; }

		// Token: 0x170006B4 RID: 1716
		// (get) Token: 0x060027E3 RID: 10211 RVA: 0x0014CA3C File Offset: 0x0014AC3C
		public ClientState MinNeedState
		{
			get
			{
				return ClientState.ProjectLoaded;
			}
		}

		// Token: 0x060027E4 RID: 10212 RVA: 0x0014CA3F File Offset: 0x0014AC3F
		public ComponentMountPackage()
		{
		}

		// Token: 0x060027E5 RID: 10213 RVA: 0x0014CA47 File Offset: 0x0014AC47
		public ComponentMountPackage(ComponentRider rider, ComponentMount mount, bool isRequest = false)
		{
			this.m_type = (isRequest ? ComponentMountPackage.EventType.MountRequest : ComponentMountPackage.EventType.Mount);
			this.m_fromId = rider.Entity.EntityId;
			this.m_targetId = mount.Entity.EntityId;
		}

		// Token: 0x060027E6 RID: 10214 RVA: 0x0014CA7E File Offset: 0x0014AC7E
		public ComponentMountPackage(ComponentRider rider, bool isRequest = false)
		{
			this.m_type = (isRequest ? ComponentMountPackage.EventType.DismountRequest : ComponentMountPackage.EventType.Dismount);
			this.m_fromId = rider.Entity.EntityId;
		}

		// Token: 0x060027E7 RID: 10215 RVA: 0x0014CAA4 File Offset: 0x0014ACA4
		public void WriteData(PackageStreamWriter writer)
		{
			writer.WriteEnum<ComponentMountPackage.EventType>(this.m_type);
			writer.Write(this.m_fromId);
			writer.Write(this.m_targetId);
		}

		// Token: 0x060027E8 RID: 10216 RVA: 0x0014CACA File Offset: 0x0014ACCA
		public void ReadData(PackageStreamReader reader)
		{
			this.m_type = reader.ReadEnum<ComponentMountPackage.EventType>();
			this.m_fromId = reader.ReadUInt16();
			this.m_targetId = reader.ReadUInt16();
		}

		// Token: 0x060027E9 RID: 10217 RVA: 0x0014CAF0 File Offset: 0x0014ACF0
		public void Handle(ProjectNet projectNet, NetNode netNode, bool isServer)
		{
			switch (this.m_type)
			{
			case ComponentMountPackage.EventType.Mount:
				projectNet.FindEntityById(this.m_fromId, delegate(Entity entity)
				{
					ComponentRider rider = entity.FindComponent<ComponentRider>();
					projectNet.FindEntityById(this.m_targetId, delegate(Entity entity2)
					{
						ComponentMount mount = entity2.FindComponent<ComponentMount>();
						if (mount != null && rider != null)
						{
							rider.StartNetMounting(mount);
							if (!isServer)
							{
								ComponentBehaviorSelector select = rider.Mount.Entity.FindComponent<ComponentBehaviorSelector>();
								if (select != null)
								{
									select.IsDisableBehavior = false;
								}
							}
						}
					});
				});
				return;
			case ComponentMountPackage.EventType.Dismount:
				projectNet.FindEntityById(this.m_fromId, delegate(Entity entity)
				{
					ComponentRider rider = entity.FindComponent<ComponentRider>();
					if (rider != null)
					{
						rider.StartNetDismounting();
					}
					if (!isServer && rider.Mount != null)
					{
						ComponentBehaviorSelector select = rider.Mount.Entity.FindComponent<ComponentBehaviorSelector>();
						if (select != null)
						{
							select.IsDisableBehavior = true;
						}
					}
				});
				return;
			case ComponentMountPackage.EventType.MountRequest:
				projectNet.FindEntityById(this.m_fromId, delegate(Entity entity)
				{
					ComponentRider rider = entity.FindComponent<ComponentRider>();
					projectNet.FindEntityById(this.m_targetId, delegate(Entity entity2)
					{
						ComponentMount mount = entity2.FindComponent<ComponentMount>();
						if (mount != null && rider != null)
						{
							rider.StartMounting(mount);
						}
					});
				});
				return;
			case ComponentMountPackage.EventType.DismountRequest:
				projectNet.FindEntityById(this.m_fromId, delegate(Entity entity)
				{
					ComponentRider rider = entity.FindComponent<ComponentRider>();
					if (rider != null)
					{
						rider.StartDismounting();
					}
				});
				return;
			default:
				return;
			}
		}

		// Token: 0x04001A6E RID: 6766
		public ushort m_targetId;

		// Token: 0x04001A6F RID: 6767
		public ushort m_fromId;

		// Token: 0x04001A70 RID: 6768
		public ComponentMountPackage.EventType m_type;

		// Token: 0x0200077C RID: 1916
		public enum EventType
		{
			// Token: 0x04002502 RID: 9474
			Mount,
			// Token: 0x04002503 RID: 9475
			Dismount,
			// Token: 0x04002504 RID: 9476
			MountRequest,
			// Token: 0x04002505 RID: 9477
			DismountRequest
		}
	}
}
