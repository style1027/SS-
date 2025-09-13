using System;
using Engine;
using GameEntitySystem;

namespace Game.NetWork.Packages
{
	// Token: 0x02000477 RID: 1143
	public class ComponentFluPackage : IPackage
	{
		// Token: 0x1700069C RID: 1692
		// (get) Token: 0x06002799 RID: 10137 RVA: 0x0014BC48 File Offset: 0x00149E48
		public byte ID
		{
			get
			{
				return 21;
			}
		}

		// Token: 0x1700069D RID: 1693
		// (get) Token: 0x0600279A RID: 10138 RVA: 0x0014BC4C File Offset: 0x00149E4C
		// (set) Token: 0x0600279B RID: 10139 RVA: 0x0014BC54 File Offset: 0x00149E54
		public Client To { get; set; }

		// Token: 0x1700069E RID: 1694
		// (get) Token: 0x0600279C RID: 10140 RVA: 0x0014BC5D File Offset: 0x00149E5D
		// (set) Token: 0x0600279D RID: 10141 RVA: 0x0014BC65 File Offset: 0x00149E65
		public Client Except { get; set; }

		// Token: 0x1700069F RID: 1695
		// (get) Token: 0x0600279E RID: 10142 RVA: 0x0014BC6E File Offset: 0x00149E6E
		// (set) Token: 0x0600279F RID: 10143 RVA: 0x0014BC76 File Offset: 0x00149E76
		public Client From { get; set; }

		// Token: 0x170006A0 RID: 1696
		// (get) Token: 0x060027A0 RID: 10144 RVA: 0x0014BC7F File Offset: 0x00149E7F
		public ClientState MinNeedState
		{
			get
			{
				return ClientState.ProjectLoaded;
			}
		}

		// Token: 0x060027A1 RID: 10145 RVA: 0x0014BC82 File Offset: 0x00149E82
		public ComponentFluPackage()
		{
		}

		// Token: 0x060027A2 RID: 10146 RVA: 0x0014BC8C File Offset: 0x00149E8C
		public ComponentFluPackage(ComponentFlu flu, ComponentFluPackage.EventType eventType)
		{
			this.entityId = flu.Entity.EntityId;
			this.m_eventType = eventType;
			this.m_fluOnset = flu.m_fluOnset;
			this.m_fluDuration = flu.m_fluDuration;
			this.m_coughDuration = flu.m_coughDuration;
			this.m_sneezeDuration = flu.m_sneezeDuration;
		}

		// Token: 0x060027A3 RID: 10147 RVA: 0x0014BCE8 File Offset: 0x00149EE8
		public void WriteData(PackageStreamWriter writer)
		{
			writer.Write(this.entityId);
			writer.WriteEnum<ComponentFluPackage.EventType>(this.m_eventType);
			writer.Write(this.m_fluOnset);
			writer.Write(this.m_fluDuration);
			writer.Write(this.m_coughDuration);
			writer.Write(this.m_sneezeDuration);
		}

		// Token: 0x060027A4 RID: 10148 RVA: 0x0014BD40 File Offset: 0x00149F40
		public void ReadData(PackageStreamReader reader)
		{
			this.entityId = reader.ReadUInt16();
			this.m_eventType = reader.ReadEnum<ComponentFluPackage.EventType>();
			this.m_fluOnset = reader.ReadSingle();
			this.m_fluDuration = reader.ReadSingle();
			this.m_coughDuration = reader.ReadSingle();
			this.m_sneezeDuration = reader.ReadSingle();
		}

		// Token: 0x060027A5 RID: 10149 RVA: 0x0014BD98 File Offset: 0x00149F98
		public void Handle(ProjectNet projectNet, NetNode netNode, bool isServer)
		{
			switch (this.m_eventType)
			{
			case ComponentFluPackage.EventType.SyncStat:
				projectNet.FindEntityById(this.entityId, delegate(Entity entity)
				{
					ComponentFlu flu = entity.FindComponent<ComponentFlu>();
					if (flu != null)
					{
						flu.m_fluOnset = this.m_fluOnset;
						flu.m_sneezeDuration = this.m_sneezeDuration;
						flu.m_coughDuration = this.m_coughDuration;
						flu.m_fluDuration = this.m_fluDuration;
					}
				});
				return;
			case ComponentFluPackage.EventType.FluEffect:
				projectNet.FindEntityById(this.entityId, delegate(Entity entity)
				{
					ComponentFlu flu = entity.FindComponent<ComponentFlu>();
					if (flu != null)
					{
						flu.m_fluOnset = this.m_fluOnset;
						flu.m_sneezeDuration = this.m_sneezeDuration;
						flu.m_coughDuration = this.m_coughDuration;
						flu.m_fluDuration = this.m_fluDuration;
						flu.FluEffect();
					}
				});
				return;
			case ComponentFluPackage.EventType.StartFlu:
				projectNet.FindEntityById(this.entityId, delegate(Entity entity)
				{
					ComponentFlu flu = entity.FindComponent<ComponentFlu>();
					if (flu != null)
					{
						flu.m_fluOnset = this.m_fluOnset;
						flu.m_sneezeDuration = this.m_sneezeDuration;
						flu.m_coughDuration = this.m_coughDuration;
						flu.m_fluDuration = this.m_fluDuration;
						flu.StartFlu();
					}
				});
				return;
			case ComponentFluPackage.EventType.Sneeze:
				projectNet.FindEntityById(this.entityId, delegate(Entity entity)
				{
					ComponentFlu flu = entity.FindComponent<ComponentFlu>();
					if (flu != null)
					{
						flu.m_fluOnset = this.m_fluOnset;
						flu.m_sneezeDuration = this.m_sneezeDuration;
						flu.m_coughDuration = this.m_coughDuration;
						flu.m_fluDuration = this.m_fluDuration;
						flu.Sneeze();
					}
				});
				return;
			default:
				return;
			}
		}

		// Token: 0x04001A47 RID: 6727
		public float m_fluDuration;

		// Token: 0x04001A48 RID: 6728
		public float m_coughDuration;

		// Token: 0x04001A49 RID: 6729
		public float m_sneezeDuration;

		// Token: 0x04001A4A RID: 6730
		public float m_fluOnset;

		// Token: 0x04001A4B RID: 6731
		public Vector3 m_Impulse;

		// Token: 0x04001A4C RID: 6732
		public ComponentFluPackage.EventType m_eventType;

		// Token: 0x04001A4D RID: 6733
		public ushort entityId;

		// Token: 0x02000772 RID: 1906
		public enum EventType
		{
			// Token: 0x040024D8 RID: 9432
			SyncStat,
			// Token: 0x040024D9 RID: 9433
			FluEffect,
			// Token: 0x040024DA RID: 9434
			StartFlu,
			// Token: 0x040024DB RID: 9435
			Sneeze
		}
	}
}
