using System;
using System.Collections.Generic;
using GameEntitySystem;

namespace Game.NetWork.Packages
{
	// Token: 0x0200048C RID: 1164
	public class EntityPackage : IPackage
	{
		// Token: 0x17000705 RID: 1797
		// (get) Token: 0x060028C6 RID: 10438 RVA: 0x0014FE8C File Offset: 0x0014E08C
		public byte ID
		{
			get
			{
				return 27;
			}
		}

		// Token: 0x17000706 RID: 1798
		// (get) Token: 0x060028C7 RID: 10439 RVA: 0x0014FE90 File Offset: 0x0014E090
		// (set) Token: 0x060028C8 RID: 10440 RVA: 0x0014FE98 File Offset: 0x0014E098
		public Client To { get; set; }

		// Token: 0x17000707 RID: 1799
		// (get) Token: 0x060028C9 RID: 10441 RVA: 0x0014FEA1 File Offset: 0x0014E0A1
		// (set) Token: 0x060028CA RID: 10442 RVA: 0x0014FEA9 File Offset: 0x0014E0A9
		public Client Except { get; set; }

		// Token: 0x17000708 RID: 1800
		// (get) Token: 0x060028CB RID: 10443 RVA: 0x0014FEB2 File Offset: 0x0014E0B2
		// (set) Token: 0x060028CC RID: 10444 RVA: 0x0014FEBA File Offset: 0x0014E0BA
		public Client From { get; set; }

		// Token: 0x17000709 RID: 1801
		// (get) Token: 0x060028CD RID: 10445 RVA: 0x0014FEC3 File Offset: 0x0014E0C3
		public ClientState MinNeedState
		{
			get
			{
				return ClientState.ProjectLoaded;
			}
		}

		// Token: 0x060028CE RID: 10446 RVA: 0x0014FEC6 File Offset: 0x0014E0C6
		public EntityPackage()
		{
		}

		// Token: 0x060028CF RID: 10447 RVA: 0x0014FECE File Offset: 0x0014E0CE
		public EntityPackage(ushort id)
		{
			this.m_type = EntityPackage.EventType.Remove;
			this.m_entityId = id;
		}

		// Token: 0x060028D0 RID: 10448 RVA: 0x0014FEE4 File Offset: 0x0014E0E4
		public EntityPackage(List<ushort> idList)
		{
			this.m_type = EntityPackage.EventType.RequestSync;
			this.m_entityIdList = new List<ushort>();
			this.m_entityIdList.AddRange(idList);
		}

		// Token: 0x060028D1 RID: 10449 RVA: 0x0014FF0A File Offset: 0x0014E10A
		public EntityPackage(Entity entity)
		{
			this.m_type = EntityPackage.EventType.LoadOne;
			this.m_entities = new List<Entity>
			{
				entity
			};
		}

		// Token: 0x060028D2 RID: 10450 RVA: 0x0014FF2B File Offset: 0x0014E12B
		public EntityPackage(List<Entity> entities)
		{
			this.m_type = EntityPackage.EventType.LoadList;
			this.m_entities = new List<Entity>();
			this.m_entities.AddRange(entities);
		}

		// Token: 0x060028D3 RID: 10451 RVA: 0x0014FF54 File Offset: 0x0014E154
		public void WriteData(PackageStreamWriter writer)
		{
			writer.WriteEnum<EntityPackage.EventType>(this.m_type);
			switch (this.m_type)
			{
			case EntityPackage.EventType.Remove:
				writer.Write(this.m_entityId);
				return;
			case EntityPackage.EventType.LoadList:
			case EntityPackage.EventType.LoadOne:
				writer.WriteEntityLoadList(this.m_entities);
				return;
			case EntityPackage.EventType.RequestSync:
				writer.Write((ushort)this.m_entityIdList.Count);
				foreach (ushort e in this.m_entityIdList)
				{
					writer.Write(e);
				}
				return;
			default:
				return;
			}
		}

		// Token: 0x060028D4 RID: 10452 RVA: 0x00150000 File Offset: 0x0014E200
		public void ReadData(PackageStreamReader reader)
		{
			this.m_type = reader.ReadEnum<EntityPackage.EventType>();
			switch (this.m_type)
			{
			case EntityPackage.EventType.Remove:
				this.m_entityId = reader.ReadUInt16();
				return;
			case EntityPackage.EventType.LoadList:
			case EntityPackage.EventType.LoadOne:
				this.m_entities = reader.ReadEntityLoadList();
				return;
			case EntityPackage.EventType.RequestSync:
			{
				ushort i = reader.ReadUInt16();
				this.m_entityIdList = new List<ushort>();
				for (int j = 0; j < (int)i; j++)
				{
					this.m_entityIdList.Add(reader.ReadUInt16());
				}
				return;
			}
			default:
				return;
			}
		}

		// Token: 0x060028D5 RID: 10453 RVA: 0x00150080 File Offset: 0x0014E280
		public void Handle(ProjectNet projectNet, NetNode netNode, bool isServer)
		{
			List<Entity> el = new List<Entity>();
			switch (this.m_type)
			{
			case EntityPackage.EventType.Remove:
				projectNet.FindEntityById(this.m_entityId, delegate(Entity entity)
				{
					projectNet.RemoveEntity(entity, true);
				});
				return;
			case EntityPackage.EventType.LoadList:
			case EntityPackage.EventType.LoadOne:
				using (List<Entity>.Enumerator enumerator = this.m_entities.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						Entity e = enumerator.Current;
						if (!projectNet.FindEntityById(e.EntityId, delegate(Entity e2)
						{
							projectNet.RemoveEntity(e2, true);
							projectNet.AddEntity(e);
						}))
						{
							el.Add(e);
						}
					}
				}
				projectNet.AddEntities(el);
				return;
			case EntityPackage.EventType.RequestSync:
			{
				Action<Entity> <>9__2;
				foreach (ushort e3 in this.m_entityIdList)
				{
					Project projectNet2 = projectNet;
					ushort id = e3;
					Action<Entity> action;
					if ((action = <>9__2) == null)
					{
						action = (<>9__2 = delegate(Entity entity)
						{
							el.Add(entity);
						});
					}
					projectNet2.FindEntityById(id, action);
				}
				netNode.QueuePackage(new EntityPackage(el)
				{
					To = this.From
				});
				return;
			}
			default:
				return;
			}
		}

		// Token: 0x04001B09 RID: 6921
		public List<Entity> m_entities;

		// Token: 0x04001B0A RID: 6922
		public EntityPackage.EventType m_type;

		// Token: 0x04001B0B RID: 6923
		public ushort m_entityId;

		// Token: 0x04001B0C RID: 6924
		public List<ushort> m_entityIdList;

		// Token: 0x02000799 RID: 1945
		public enum EventType
		{
			// Token: 0x04002570 RID: 9584
			Remove,
			// Token: 0x04002571 RID: 9585
			LoadList,
			// Token: 0x04002572 RID: 9586
			LoadOne,
			// Token: 0x04002573 RID: 9587
			RequestSync
		}
	}
}
