using System;
using GameEntitySystem;

namespace Game.NetWork.Packages
{
	// Token: 0x0200048B RID: 1163
	public class ComponentVitalStatPackage : IPackage
	{
		// Token: 0x17000700 RID: 1792
		// (get) Token: 0x060028B9 RID: 10425 RVA: 0x0014FCC6 File Offset: 0x0014DEC6
		public byte ID
		{
			get
			{
				return 15;
			}
		}

		// Token: 0x17000701 RID: 1793
		// (get) Token: 0x060028BA RID: 10426 RVA: 0x0014FCCA File Offset: 0x0014DECA
		// (set) Token: 0x060028BB RID: 10427 RVA: 0x0014FCD2 File Offset: 0x0014DED2
		public Client To { get; set; }

		// Token: 0x17000702 RID: 1794
		// (get) Token: 0x060028BC RID: 10428 RVA: 0x0014FCDB File Offset: 0x0014DEDB
		// (set) Token: 0x060028BD RID: 10429 RVA: 0x0014FCE3 File Offset: 0x0014DEE3
		public Client Except { get; set; }

		// Token: 0x17000703 RID: 1795
		// (get) Token: 0x060028BE RID: 10430 RVA: 0x0014FCEC File Offset: 0x0014DEEC
		// (set) Token: 0x060028BF RID: 10431 RVA: 0x0014FCF4 File Offset: 0x0014DEF4
		public Client From { get; set; }

		// Token: 0x17000704 RID: 1796
		// (get) Token: 0x060028C0 RID: 10432 RVA: 0x0014FCFD File Offset: 0x0014DEFD
		public ClientState MinNeedState
		{
			get
			{
				return ClientState.Playing;
			}
		}

		// Token: 0x060028C1 RID: 10433 RVA: 0x0014FD00 File Offset: 0x0014DF00
		public ComponentVitalStatPackage()
		{
		}

		// Token: 0x060028C2 RID: 10434 RVA: 0x0014FD08 File Offset: 0x0014DF08
		public ComponentVitalStatPackage(ComponentVitalStats vitalStats)
		{
			this.m_eventType = ComponentVitalStatPackage.EventType.SyncStat;
			this.m_entityId = vitalStats.Entity.EntityId;
			this.Food = vitalStats.Food;
			this.Sleep = vitalStats.Sleep;
			this.Stamina = vitalStats.Stamina;
			this.Wetness = vitalStats.Wetness;
			this.Temperature = vitalStats.Temperature;
		}

		// Token: 0x060028C3 RID: 10435 RVA: 0x0014FD70 File Offset: 0x0014DF70
		public void WriteData(PackageStreamWriter writer)
		{
			writer.Write(this.m_entityId);
			writer.WriteEnum<ComponentVitalStatPackage.EventType>(this.m_eventType);
			if (this.m_eventType == ComponentVitalStatPackage.EventType.SyncStat)
			{
				writer.Write(this.Food);
				writer.Write(this.Sleep);
				writer.Write(this.Wetness);
				writer.Write(this.Temperature);
				writer.Write(this.Stamina);
			}
		}

		// Token: 0x060028C4 RID: 10436 RVA: 0x0014FDDC File Offset: 0x0014DFDC
		public void ReadData(PackageStreamReader reader)
		{
			this.m_entityId = reader.ReadUInt16();
			this.m_eventType = reader.ReadEnum<ComponentVitalStatPackage.EventType>();
			if (this.m_eventType == ComponentVitalStatPackage.EventType.SyncStat)
			{
				this.Food = reader.ReadSingle();
				this.Sleep = reader.ReadSingle();
				this.Wetness = reader.ReadSingle();
				this.Temperature = reader.ReadSingle();
				this.Stamina = reader.ReadSingle();
			}
		}

		// Token: 0x060028C5 RID: 10437 RVA: 0x0014FE48 File Offset: 0x0014E048
		public void Handle(ProjectNet projectNet, NetNode netNode, bool isServer)
		{
			if (this.m_eventType == ComponentVitalStatPackage.EventType.SyncStat)
			{
				projectNet.FindEntityById(this.m_entityId, delegate(Entity entity)
				{
					ComponentVitalStats m_vitalStats = entity.FindComponent<ComponentVitalStats>();
					if (m_vitalStats != null)
					{
						if (isServer)
						{
							m_vitalStats.Stamina = this.Stamina;
							return;
						}
						m_vitalStats.Food = this.Food;
						m_vitalStats.Sleep = this.Sleep;
						m_vitalStats.Wetness = this.Wetness;
						m_vitalStats.Temperature = this.Temperature;
					}
				});
			}
		}

		// Token: 0x04001AFC RID: 6908
		public int m_inventoryId;

		// Token: 0x04001AFD RID: 6909
		public int m_slotIndex;

		// Token: 0x04001AFE RID: 6910
		public int m_foodValue;

		// Token: 0x04001AFF RID: 6911
		public ComponentVitalStatPackage.EventType m_eventType;

		// Token: 0x04001B00 RID: 6912
		public ushort m_entityId;

		// Token: 0x04001B01 RID: 6913
		public float Food;

		// Token: 0x04001B02 RID: 6914
		public float Stamina;

		// Token: 0x04001B03 RID: 6915
		public float Sleep;

		// Token: 0x04001B04 RID: 6916
		public float Wetness;

		// Token: 0x04001B05 RID: 6917
		public float Temperature;

		// Token: 0x02000797 RID: 1943
		public enum EventType
		{
			// Token: 0x0400256B RID: 9579
			SyncStat,
			// Token: 0x0400256C RID: 9580
			RequestEat
		}
	}
}
