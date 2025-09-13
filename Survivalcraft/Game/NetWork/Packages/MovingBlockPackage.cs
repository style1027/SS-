using System;
using Engine;
using TemplatesDatabase;

namespace Game.NetWork.Packages
{
	// Token: 0x02000476 RID: 1142
	public class MovingBlockPackage : IPackage
	{
		// Token: 0x17000697 RID: 1687
		// (get) Token: 0x0600278B RID: 10123 RVA: 0x0014B9C9 File Offset: 0x00149BC9
		public byte ID
		{
			get
			{
				return 32;
			}
		}

		// Token: 0x17000698 RID: 1688
		// (get) Token: 0x0600278C RID: 10124 RVA: 0x0014B9CD File Offset: 0x00149BCD
		// (set) Token: 0x0600278D RID: 10125 RVA: 0x0014B9D5 File Offset: 0x00149BD5
		public Client To { get; set; }

		// Token: 0x17000699 RID: 1689
		// (get) Token: 0x0600278E RID: 10126 RVA: 0x0014B9DE File Offset: 0x00149BDE
		// (set) Token: 0x0600278F RID: 10127 RVA: 0x0014B9E6 File Offset: 0x00149BE6
		public Client Except { get; set; }

		// Token: 0x1700069A RID: 1690
		// (get) Token: 0x06002790 RID: 10128 RVA: 0x0014B9EF File Offset: 0x00149BEF
		// (set) Token: 0x06002791 RID: 10129 RVA: 0x0014B9F7 File Offset: 0x00149BF7
		public Client From { get; set; }

		// Token: 0x1700069B RID: 1691
		// (get) Token: 0x06002792 RID: 10130 RVA: 0x0014BA00 File Offset: 0x00149C00
		public ClientState MinNeedState
		{
			get
			{
				return ClientState.ProjectLoaded;
			}
		}

		// Token: 0x06002793 RID: 10131 RVA: 0x0014BA03 File Offset: 0x00149C03
		public MovingBlockPackage()
		{
		}

		// Token: 0x06002794 RID: 10132 RVA: 0x0014BA0B File Offset: 0x00149C0B
		public MovingBlockPackage(SubsystemMovingBlocks.MovingBlockSet movingSet)
		{
			this.m_type = MovingBlockPackage.EventType.Add;
			this.AddData = SubsystemMovingBlocks.SaveMovingItem(movingSet);
		}

		// Token: 0x06002795 RID: 10133 RVA: 0x0014BA28 File Offset: 0x00149C28
		public MovingBlockPackage(IMovingBlockSet movingSet, bool stop)
		{
			this.m_type = MovingBlockPackage.EventType.Remove;
			this.movingBlockId = movingSet.Id;
			if (stop)
			{
				this.m_type |= MovingBlockPackage.EventType.Stopped;
			}
			if (movingSet.Tag != null)
			{
				this.m_type |= MovingBlockPackage.EventType.HagTag;
				this.m_position = (movingSet.Tag as Point3?).Value;
			}
		}

		// Token: 0x06002796 RID: 10134 RVA: 0x0014BA94 File Offset: 0x00149C94
		public void WriteData(PackageStreamWriter writer)
		{
			writer.WriteEnum<MovingBlockPackage.EventType>(this.m_type);
			MovingBlockPackage.EventType type = this.m_type;
			if (type == MovingBlockPackage.EventType.Add)
			{
				writer.Write(this.AddData);
				return;
			}
			writer.Write(this.movingBlockId);
			if (this.m_type.HasFlag(MovingBlockPackage.EventType.HagTag))
			{
				writer.Write(this.m_position);
			}
		}

		// Token: 0x06002797 RID: 10135 RVA: 0x0014BAF8 File Offset: 0x00149CF8
		public void ReadData(PackageStreamReader reader)
		{
			this.m_type = reader.ReadEnum<MovingBlockPackage.EventType>();
			MovingBlockPackage.EventType type = this.m_type;
			if (type == MovingBlockPackage.EventType.Add)
			{
				this.AddData = reader.ReadValuesDictionary();
				return;
			}
			this.movingBlockId = reader.ReadString();
			if (this.m_type.HasFlag(MovingBlockPackage.EventType.HagTag))
			{
				this.m_position = reader.ReadPoint3();
			}
		}

		// Token: 0x06002798 RID: 10136 RVA: 0x0014BB5C File Offset: 0x00149D5C
		public void Handle(ProjectNet projectNet, NetNode netNode, bool isServer)
		{
			SubsystemMovingBlocks obj = projectNet.FindSubsystem<SubsystemMovingBlocks>();
			MovingBlockPackage.EventType type = this.m_type;
			if (type == MovingBlockPackage.EventType.Add)
			{
				SubsystemMovingBlocks.MovingBlockSet i = obj.LoadAndAddMovingItem(this.AddData) as SubsystemMovingBlocks.MovingBlockSet;
				SubsystemAudio m_subsystemAudio = projectNet.FindSubsystem<SubsystemAudio>();
				obj.m_movingBlockSets.Add(i);
				if (i.Id == "Piston")
				{
					m_subsystemAudio.PlaySound("Audio/Piston", 1f, 0f, i.Position, 2f, true);
					return;
				}
			}
			else
			{
				IMovingBlockSet mm;
				if (this.m_type.HasFlag(MovingBlockPackage.EventType.HagTag))
				{
					mm = obj.FindMovingBlocks(this.movingBlockId, this.m_position);
				}
				else
				{
					mm = obj.FindMovingBlocks(this.movingBlockId, null);
				}
				if (mm != null)
				{
					if (this.m_type.HasFlag(MovingBlockPackage.EventType.Stopped))
					{
						obj.DoStop(mm as SubsystemMovingBlocks.MovingBlockSet);
						return;
					}
					obj.RemoveMovingBlockSetLogic(mm);
				}
			}
		}

		// Token: 0x04001A40 RID: 6720
		public MovingBlockPackage.EventType m_type;

		// Token: 0x04001A41 RID: 6721
		public ValuesDictionary AddData;

		// Token: 0x04001A42 RID: 6722
		public string movingBlockId;

		// Token: 0x04001A43 RID: 6723
		public Point3 m_position;

		// Token: 0x02000771 RID: 1905
		public enum EventType
		{
			// Token: 0x040024D3 RID: 9427
			Add = 1,
			// Token: 0x040024D4 RID: 9428
			Remove,
			// Token: 0x040024D5 RID: 9429
			HagTag = 4,
			// Token: 0x040024D6 RID: 9430
			Stopped = 8
		}
	}
}
