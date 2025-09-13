using System;
using GameEntitySystem;

namespace Game.NetWork.Packages
{
	// Token: 0x0200047D RID: 1149
	public class ComponentSicknessPackage : IPackage
	{
		// Token: 0x170006BA RID: 1722
		// (get) Token: 0x060027F9 RID: 10233 RVA: 0x0014CE99 File Offset: 0x0014B099
		public byte ID
		{
			get
			{
				return 20;
			}
		}

		// Token: 0x170006BB RID: 1723
		// (get) Token: 0x060027FA RID: 10234 RVA: 0x0014CE9D File Offset: 0x0014B09D
		// (set) Token: 0x060027FB RID: 10235 RVA: 0x0014CEA5 File Offset: 0x0014B0A5
		public Client To { get; set; }

		// Token: 0x170006BC RID: 1724
		// (get) Token: 0x060027FC RID: 10236 RVA: 0x0014CEAE File Offset: 0x0014B0AE
		// (set) Token: 0x060027FD RID: 10237 RVA: 0x0014CEB6 File Offset: 0x0014B0B6
		public Client Except { get; set; }

		// Token: 0x170006BD RID: 1725
		// (get) Token: 0x060027FE RID: 10238 RVA: 0x0014CEBF File Offset: 0x0014B0BF
		// (set) Token: 0x060027FF RID: 10239 RVA: 0x0014CEC7 File Offset: 0x0014B0C7
		public Client From { get; set; }

		// Token: 0x170006BE RID: 1726
		// (get) Token: 0x06002800 RID: 10240 RVA: 0x0014CED0 File Offset: 0x0014B0D0
		public ClientState MinNeedState
		{
			get
			{
				return ClientState.ProjectLoaded;
			}
		}

		// Token: 0x06002801 RID: 10241 RVA: 0x0014CED3 File Offset: 0x0014B0D3
		public ComponentSicknessPackage()
		{
		}

		// Token: 0x06002802 RID: 10242 RVA: 0x0014CEDB File Offset: 0x0014B0DB
		public ComponentSicknessPackage(ComponentSickness sickness)
		{
			this.entityId = sickness.Entity.EntityId;
			this.m_sicknessDuration = sickness.m_sicknessDuration;
		}

		// Token: 0x06002803 RID: 10243 RVA: 0x0014CF00 File Offset: 0x0014B100
		public void WriteData(PackageStreamWriter writer)
		{
			writer.Write(this.entityId);
			writer.Write(this.m_sicknessDuration);
		}

		// Token: 0x06002804 RID: 10244 RVA: 0x0014CF1A File Offset: 0x0014B11A
		public void ReadData(PackageStreamReader reader)
		{
			this.entityId = reader.ReadUInt16();
			this.m_sicknessDuration = reader.ReadSingle();
		}

		// Token: 0x06002805 RID: 10245 RVA: 0x0014CF34 File Offset: 0x0014B134
		public void Handle(ProjectNet projectNet, NetNode netNode, bool isServer)
		{
			projectNet.FindEntityById(this.entityId, delegate(Entity entity)
			{
				ComponentSickness sickness = entity.FindComponent<ComponentSickness>();
				if (sickness != null)
				{
					sickness.m_sicknessDuration = this.m_sicknessDuration;
					if (this.m_sicknessDuration > 0f)
					{
						sickness.NauseaEffect();
					}
				}
			});
		}

		// Token: 0x04001A7E RID: 6782
		public float m_sicknessDuration;

		// Token: 0x04001A7F RID: 6783
		public bool m_isNausea;

		// Token: 0x04001A80 RID: 6784
		public ComponentSicknessPackage.EventType m_eventType;

		// Token: 0x04001A81 RID: 6785
		public ushort entityId;

		// Token: 0x02000784 RID: 1924
		public enum EventType
		{
			// Token: 0x04002517 RID: 9495
			SyncStat,
			// Token: 0x04002518 RID: 9496
			NauseaEffect
		}
	}
}
