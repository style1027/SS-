using System;
using GameEntitySystem;

namespace Game.NetWork.Packages
{
	// Token: 0x0200047C RID: 1148
	public class ComponentOnFirePackage : IPackage
	{
		// Token: 0x170006B5 RID: 1717
		// (get) Token: 0x060027EA RID: 10218 RVA: 0x0014CBC4 File Offset: 0x0014ADC4
		public byte ID
		{
			get
			{
				return 22;
			}
		}

		// Token: 0x170006B6 RID: 1718
		// (get) Token: 0x060027EB RID: 10219 RVA: 0x0014CBC8 File Offset: 0x0014ADC8
		// (set) Token: 0x060027EC RID: 10220 RVA: 0x0014CBD0 File Offset: 0x0014ADD0
		public Client To { get; set; }

		// Token: 0x170006B7 RID: 1719
		// (get) Token: 0x060027ED RID: 10221 RVA: 0x0014CBD9 File Offset: 0x0014ADD9
		// (set) Token: 0x060027EE RID: 10222 RVA: 0x0014CBE1 File Offset: 0x0014ADE1
		public Client Except { get; set; }

		// Token: 0x170006B8 RID: 1720
		// (get) Token: 0x060027EF RID: 10223 RVA: 0x0014CBEA File Offset: 0x0014ADEA
		// (set) Token: 0x060027F0 RID: 10224 RVA: 0x0014CBF2 File Offset: 0x0014ADF2
		public Client From { get; set; }

		// Token: 0x170006B9 RID: 1721
		// (get) Token: 0x060027F1 RID: 10225 RVA: 0x0014CBFB File Offset: 0x0014ADFB
		public ClientState MinNeedState
		{
			get
			{
				return ClientState.ProjectLoaded;
			}
		}

		// Token: 0x060027F2 RID: 10226 RVA: 0x0014CBFE File Offset: 0x0014ADFE
		public ComponentOnFirePackage()
		{
		}

		// Token: 0x060027F3 RID: 10227 RVA: 0x0014CC06 File Offset: 0x0014AE06
		public ComponentOnFirePackage(ComponentOnFire target, ComponentCreature attacker, float duration)
		{
			this.m_type = ComponentOnFirePackage.EventType.ComponentOnFire;
			this.m_duration = duration;
			if (attacker != null)
			{
				this.m_attackerEntityId = attacker.Entity.EntityId;
			}
			this.m_entityId = target.Entity.EntityId;
		}

		// Token: 0x060027F4 RID: 10228 RVA: 0x0014CC41 File Offset: 0x0014AE41
		public ComponentOnFirePackage(int x, int y, int z, float expandability)
		{
			this.m_type = ComponentOnFirePackage.EventType.BlockOnFireAdd;
			this.x = x;
			this.y = y;
			this.z = z;
			this.m_duration = expandability;
		}

		// Token: 0x060027F5 RID: 10229 RVA: 0x0014CC6D File Offset: 0x0014AE6D
		public ComponentOnFirePackage(int x, int y, int z)
		{
			this.m_type = ComponentOnFirePackage.EventType.BlockOnFireRemove;
			this.x = x;
			this.y = y;
			this.z = z;
		}

		// Token: 0x060027F6 RID: 10230 RVA: 0x0014CC94 File Offset: 0x0014AE94
		public void WriteData(PackageStreamWriter writer)
		{
			writer.WriteEnum<ComponentOnFirePackage.EventType>(this.m_type);
			switch (this.m_type)
			{
			case ComponentOnFirePackage.EventType.ComponentOnFire:
				writer.Write(this.m_entityId);
				writer.Write(this.m_attackerEntityId);
				writer.Write(this.m_duration);
				return;
			case ComponentOnFirePackage.EventType.BlockOnFireAdd:
				writer.Write(this.x);
				writer.Write(this.y);
				writer.Write(this.z);
				writer.Write(this.m_duration);
				return;
			case ComponentOnFirePackage.EventType.BlockOnFireRemove:
				writer.Write(this.x);
				writer.Write(this.y);
				writer.Write(this.z);
				return;
			default:
				return;
			}
		}

		// Token: 0x060027F7 RID: 10231 RVA: 0x0014CD44 File Offset: 0x0014AF44
		public void ReadData(PackageStreamReader reader)
		{
			this.m_type = reader.ReadEnum<ComponentOnFirePackage.EventType>();
			switch (this.m_type)
			{
			case ComponentOnFirePackage.EventType.ComponentOnFire:
				this.m_entityId = reader.ReadUInt16();
				this.m_attackerEntityId = reader.ReadUInt16();
				this.m_duration = reader.ReadSingle();
				return;
			case ComponentOnFirePackage.EventType.BlockOnFireAdd:
				this.x = reader.ReadInt32();
				this.y = reader.ReadInt32();
				this.z = reader.ReadInt32();
				this.m_duration = reader.ReadSingle();
				return;
			case ComponentOnFirePackage.EventType.BlockOnFireRemove:
				this.x = reader.ReadInt32();
				this.y = reader.ReadInt32();
				this.z = reader.ReadInt32();
				return;
			default:
				return;
			}
		}

		// Token: 0x060027F8 RID: 10232 RVA: 0x0014CDF4 File Offset: 0x0014AFF4
		public void Handle(ProjectNet projectNet, NetNode netNode, bool isServer)
		{
			switch (this.m_type)
			{
			case ComponentOnFirePackage.EventType.ComponentOnFire:
				projectNet.FindEntityById(this.m_entityId, delegate(Entity e)
				{
					ComponentOnFire onFire = e.FindComponent<ComponentOnFire>();
					if (onFire != null)
					{
						if (this.m_attackerEntityId == 0)
						{
							onFire.SetOnFireNet(null, this.m_duration);
							return;
						}
						projectNet.FindEntityById(this.m_attackerEntityId, delegate(Entity e2)
						{
							ComponentCreature creature = e2.FindComponent<ComponentCreature>();
							onFire.SetOnFireNet(creature, this.m_duration);
						});
					}
				});
				return;
			case ComponentOnFirePackage.EventType.BlockOnFireAdd:
				projectNet.FindSubsystem<SubsystemFireBlockBehavior>().AddFireNet(this.x, this.y, this.z, this.m_duration);
				return;
			case ComponentOnFirePackage.EventType.BlockOnFireRemove:
				projectNet.FindSubsystem<SubsystemFireBlockBehavior>().RemoveFireNet(this.x, this.y, this.z);
				return;
			default:
				return;
			}
		}

		// Token: 0x04001A74 RID: 6772
		public ushort m_entityId;

		// Token: 0x04001A75 RID: 6773
		public ushort m_attackerEntityId;

		// Token: 0x04001A76 RID: 6774
		public float m_duration;

		// Token: 0x04001A77 RID: 6775
		public int x;

		// Token: 0x04001A78 RID: 6776
		public int y;

		// Token: 0x04001A79 RID: 6777
		public int z;

		// Token: 0x04001A7A RID: 6778
		public ComponentOnFirePackage.EventType m_type;

		// Token: 0x02000781 RID: 1921
		public enum EventType
		{
			// Token: 0x0400250F RID: 9487
			ComponentOnFire,
			// Token: 0x04002510 RID: 9488
			BlockOnFireAdd,
			// Token: 0x04002511 RID: 9489
			BlockOnFireRemove
		}
	}
}
