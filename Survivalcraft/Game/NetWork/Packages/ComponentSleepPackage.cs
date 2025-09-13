using System;
using Engine;
using GameEntitySystem;

namespace Game.NetWork.Packages
{
	// Token: 0x0200047E RID: 1150
	public class ComponentSleepPackage : IPackage
	{
		// Token: 0x170006BF RID: 1727
		// (get) Token: 0x06002807 RID: 10247 RVA: 0x0014CF86 File Offset: 0x0014B186
		public byte ID
		{
			get
			{
				return 23;
			}
		}

		// Token: 0x170006C0 RID: 1728
		// (get) Token: 0x06002808 RID: 10248 RVA: 0x0014CF8A File Offset: 0x0014B18A
		// (set) Token: 0x06002809 RID: 10249 RVA: 0x0014CF92 File Offset: 0x0014B192
		public Client To { get; set; }

		// Token: 0x170006C1 RID: 1729
		// (get) Token: 0x0600280A RID: 10250 RVA: 0x0014CF9B File Offset: 0x0014B19B
		// (set) Token: 0x0600280B RID: 10251 RVA: 0x0014CFA3 File Offset: 0x0014B1A3
		public Client Except { get; set; }

		// Token: 0x170006C2 RID: 1730
		// (get) Token: 0x0600280C RID: 10252 RVA: 0x0014CFAC File Offset: 0x0014B1AC
		// (set) Token: 0x0600280D RID: 10253 RVA: 0x0014CFB4 File Offset: 0x0014B1B4
		public Client From { get; set; }

		// Token: 0x170006C3 RID: 1731
		// (get) Token: 0x0600280E RID: 10254 RVA: 0x0014CFBD File Offset: 0x0014B1BD
		public ClientState MinNeedState
		{
			get
			{
				return ClientState.ProjectLoaded;
			}
		}

		// Token: 0x0600280F RID: 10255 RVA: 0x0014CFC0 File Offset: 0x0014B1C0
		public ComponentSleepPackage()
		{
		}

		// Token: 0x06002810 RID: 10256 RVA: 0x0014CFD4 File Offset: 0x0014B1D4
		public ComponentSleepPackage(ComponentSleep sleep, ComponentSleepPackage.EventType eventType, bool allow = false, bool result = false, string msg = "")
		{
			this.reason = msg;
			this.m_entityId = sleep.Entity.EntityId;
			this.m_type = eventType;
			this.allowManualWakeup = allow;
			this.m_result = result;
		}

		// Token: 0x06002811 RID: 10257 RVA: 0x0014D021 File Offset: 0x0014B221
		public void WriteData(PackageStreamWriter writer)
		{
			writer.Write(this.m_entityId);
			writer.WriteEnum<ComponentSleepPackage.EventType>(this.m_type);
			writer.Write(this.allowManualWakeup);
			writer.Write(this.m_result);
			writer.Write(this.reason);
		}

		// Token: 0x06002812 RID: 10258 RVA: 0x0014D05F File Offset: 0x0014B25F
		public void ReadData(PackageStreamReader reader)
		{
			this.m_entityId = reader.ReadUInt16();
			this.m_type = reader.ReadEnum<ComponentSleepPackage.EventType>();
			this.allowManualWakeup = reader.ReadBoolean();
			this.m_result = reader.ReadBoolean();
			this.reason = reader.ReadString();
		}

		// Token: 0x06002813 RID: 10259 RVA: 0x0014D0A0 File Offset: 0x0014B2A0
		public void Handle(ProjectNet projectNet, NetNode netNode, bool isServer)
		{
			projectNet.FindEntityById(this.m_entityId, delegate(Entity e)
			{
				ComponentSleep sleep = e.FindComponent<ComponentSleep>();
				if (sleep == null)
				{
					return;
				}
				switch (this.m_type)
				{
				case ComponentSleepPackage.EventType.SleepRequest:
				{
					string reason2;
					if (sleep.CanSleep(out reason2))
					{
						sleep.Sleep(this.allowManualWakeup);
						return;
					}
					netNode.QueuePackage(new ComponentSleepPackage(sleep, ComponentSleepPackage.EventType.Sleep, this.allowManualWakeup, false, reason2)
					{
						To = this.From
					});
					return;
				}
				case ComponentSleepPackage.EventType.Sleep:
				{
					if (this.m_result)
					{
						sleep.NetSleep(this.allowManualWakeup);
						return;
					}
					ComponentPlayer player = sleep.Entity.FindComponent<ComponentPlayer>();
					player.ComponentGui.DisplaySmallMessage(this.reason, Color.White, false, true);
					return;
				}
				case ComponentSleepPackage.EventType.WakeupRequest:
					sleep.WakeUp();
					return;
				case ComponentSleepPackage.EventType.WakeUp:
					sleep.NetWakeUp();
					return;
				default:
					return;
				}
			});
		}

		// Token: 0x04001A85 RID: 6789
		public ushort m_entityId;

		// Token: 0x04001A86 RID: 6790
		public string reason = "";

		// Token: 0x04001A87 RID: 6791
		public ComponentSleepPackage.EventType m_type;

		// Token: 0x04001A88 RID: 6792
		public bool m_result;

		// Token: 0x04001A89 RID: 6793
		public bool allowManualWakeup;

		// Token: 0x02000785 RID: 1925
		public enum EventType
		{
			// Token: 0x0400251A RID: 9498
			SleepRequest,
			// Token: 0x0400251B RID: 9499
			Sleep,
			// Token: 0x0400251C RID: 9500
			WakeupRequest,
			// Token: 0x0400251D RID: 9501
			WakeUp
		}
	}
}
