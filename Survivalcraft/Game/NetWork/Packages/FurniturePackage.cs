using System;
using System.Collections.Generic;
using System.Linq;
using Engine;
using TemplatesDatabase;

namespace Game.NetWork.Packages
{
	// Token: 0x02000473 RID: 1139
	public class FurniturePackage : IPackage
	{
		// Token: 0x17000688 RID: 1672
		// (get) Token: 0x06002756 RID: 10070 RVA: 0x00149F78 File Offset: 0x00148178
		public byte ID
		{
			get
			{
				return 30;
			}
		}

		// Token: 0x17000689 RID: 1673
		// (get) Token: 0x06002757 RID: 10071 RVA: 0x00149F7C File Offset: 0x0014817C
		// (set) Token: 0x06002758 RID: 10072 RVA: 0x00149F84 File Offset: 0x00148184
		public Client To { get; set; }

		// Token: 0x1700068A RID: 1674
		// (get) Token: 0x06002759 RID: 10073 RVA: 0x00149F8D File Offset: 0x0014818D
		// (set) Token: 0x0600275A RID: 10074 RVA: 0x00149F95 File Offset: 0x00148195
		public Client Except { get; set; }

		// Token: 0x1700068B RID: 1675
		// (get) Token: 0x0600275B RID: 10075 RVA: 0x00149F9E File Offset: 0x0014819E
		// (set) Token: 0x0600275C RID: 10076 RVA: 0x00149FA6 File Offset: 0x001481A6
		public Client From { get; set; }

		// Token: 0x1700068C RID: 1676
		// (get) Token: 0x0600275D RID: 10077 RVA: 0x00149FAF File Offset: 0x001481AF
		public ClientState MinNeedState
		{
			get
			{
				return ClientState.ProjectLoaded;
			}
		}

		// Token: 0x0600275E RID: 10078 RVA: 0x00149FB2 File Offset: 0x001481B2
		public FurniturePackage()
		{
		}

		// Token: 0x0600275F RID: 10079 RVA: 0x00149FD0 File Offset: 0x001481D0
		public FurniturePackage(FurnitureSet furnitureSet)
		{
			this.eventType = FurniturePackage.EventType.NewFurnitureSet;
			this.addXml = furnitureSet.Name;
			this.fromName = furnitureSet.ImportedFrom;
		}

		// Token: 0x06002760 RID: 10080 RVA: 0x0014A00D File Offset: 0x0014820D
		public FurniturePackage(List<int> list)
		{
			this.eventType = FurniturePackage.EventType.RemoveFurnitureDesigns;
			this.toRemoveList.AddRange(list);
		}

		// Token: 0x06002761 RID: 10081 RVA: 0x0014A03E File Offset: 0x0014823E
		public FurniturePackage(string designName)
		{
			this.eventType = FurniturePackage.EventType.DeleteFurnitureSet;
			this.addXml = designName;
		}

		// Token: 0x06002762 RID: 10082 RVA: 0x0014A06A File Offset: 0x0014826A
		public FurniturePackage(string oldName, string newName)
		{
			this.eventType = FurniturePackage.EventType.RenameFurnitureSet;
			this.addXml = oldName;
			this.fromName = newName;
		}

		// Token: 0x06002763 RID: 10083 RVA: 0x0014A09D File Offset: 0x0014829D
		public FurniturePackage(FurnitureSet furnitureSet, int move)
		{
			this.eventType = FurniturePackage.EventType.MoveFurnitureSet;
			this.furnitureIndex = move;
			this.addXml = furnitureSet.Name;
		}

		// Token: 0x06002764 RID: 10084 RVA: 0x0014A0D5 File Offset: 0x001482D5
		public FurniturePackage(FurnitureDesign design, FurnitureSet furnitureSet)
		{
			this.eventType = FurniturePackage.EventType.AddToFurnitureSet;
			this.furnitureIndex = design.Index;
			this.addXml = furnitureSet.Name;
		}

		// Token: 0x06002765 RID: 10085 RVA: 0x0014A114 File Offset: 0x00148314
		public FurniturePackage(FurnitureDesign design, bool garbageCollectIfNeeded)
		{
			this.eventType = FurniturePackage.EventType.TryAddDesignChain;
			this.furnitureIndex = design.Index;
			ValuesDictionary dict = design.Save();
			this.addXml = CommonLib.SerializeVDict(dict);
			this.startValue = ((garbageCollectIfNeeded > false) ? 1 : 0);
		}

		// Token: 0x06002766 RID: 10086 RVA: 0x0014A170 File Offset: 0x00148370
		public FurniturePackage(FurnitureDesign design, Dictionary<Point3, int> m_list, CellFace cellFace_, int value, bool isRequest = false)
		{
			this.eventType = (isRequest ? FurniturePackage.EventType.RequestAdd : FurniturePackage.EventType.Add);
			this.furnitureIndex = design.Index;
			ValuesDictionary dict = design.Save();
			this.addXml = CommonLib.SerializeVDict(dict);
			foreach (KeyValuePair<Point3, int> i in m_list)
			{
				this.list.Add(i.Key, i.Value);
			}
			this.cellFace = cellFace_;
			this.startValue = value;
		}

		// Token: 0x06002767 RID: 10087 RVA: 0x0014A228 File Offset: 0x00148428
		public void WriteData(PackageStreamWriter writer)
		{
			writer.WriteEnum<FurniturePackage.EventType>(this.eventType);
			switch (this.eventType)
			{
			case FurniturePackage.EventType.RequestAdd:
			case FurniturePackage.EventType.Add:
				break;
			case FurniturePackage.EventType.NewFurnitureSet:
				writer.Write(this.addXml);
				writer.Write(this.fromName != null);
				if (this.fromName != null)
				{
					writer.Write(this.fromName);
					return;
				}
				return;
			case FurniturePackage.EventType.DeleteFurnitureSet:
				writer.Write(this.addXml);
				return;
			case FurniturePackage.EventType.RenameFurnitureSet:
				writer.Write(this.addXml);
				writer.Write(this.fromName);
				return;
			case FurniturePackage.EventType.MoveFurnitureSet:
			case FurniturePackage.EventType.AddToFurnitureSet:
				writer.Write(this.addXml);
				writer.Write(this.furnitureIndex);
				return;
			case FurniturePackage.EventType.TryAddDesignChain:
				writer.Write(this.addXml);
				writer.Write(this.furnitureIndex);
				writer.Write(this.startValue);
				return;
			case FurniturePackage.EventType.RemoveFurnitureDesigns:
				writer.Write(this.toRemoveList.Count);
				using (List<int>.Enumerator enumerator = this.toRemoveList.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						int item = enumerator.Current;
						writer.Write(item);
					}
					return;
				}
				break;
			default:
				return;
			}
			writer.Write(this.furnitureIndex);
			writer.Write(this.addXml);
			writer.Write(this.list.Count);
			foreach (KeyValuePair<Point3, int> i in this.list)
			{
				writer.Write(i.Key);
				writer.Write(i.Value);
			}
			writer.Write(this.cellFace);
			writer.Write(this.startValue);
		}

		// Token: 0x06002768 RID: 10088 RVA: 0x0014A3FC File Offset: 0x001485FC
		public void ReadData(PackageStreamReader reader)
		{
			this.eventType = reader.ReadEnum<FurniturePackage.EventType>();
			switch (this.eventType)
			{
			case FurniturePackage.EventType.RequestAdd:
			case FurniturePackage.EventType.Add:
			{
				this.furnitureIndex = reader.ReadInt32();
				this.addXml = reader.ReadString();
				int count = reader.ReadInt32();
				for (int i = 0; i < count; i++)
				{
					this.list.Add(reader.ReadPoint3(), reader.ReadInt32());
				}
				this.cellFace = reader.ReadCellFace();
				this.startValue = reader.ReadInt32();
				break;
			}
			case FurniturePackage.EventType.NewFurnitureSet:
				this.addXml = reader.ReadString();
				if (reader.ReadBoolean())
				{
					this.fromName = reader.ReadString();
					return;
				}
				break;
			case FurniturePackage.EventType.DeleteFurnitureSet:
				this.addXml = reader.ReadString();
				return;
			case FurniturePackage.EventType.RenameFurnitureSet:
				this.addXml = reader.ReadString();
				this.fromName = reader.ReadString();
				return;
			case FurniturePackage.EventType.MoveFurnitureSet:
			case FurniturePackage.EventType.AddToFurnitureSet:
				this.addXml = reader.ReadString();
				this.furnitureIndex = reader.ReadInt32();
				return;
			case FurniturePackage.EventType.TryAddDesignChain:
				this.addXml = reader.ReadString();
				this.startValue = reader.ReadInt32();
				this.furnitureIndex = reader.ReadInt32();
				return;
			case FurniturePackage.EventType.RemoveFurnitureDesigns:
			{
				int c = reader.ReadInt32();
				for (int j = 0; j < c; j++)
				{
					this.toRemoveList.Add(reader.ReadInt32());
				}
				return;
			}
			default:
				return;
			}
		}

		// Token: 0x06002769 RID: 10089 RVA: 0x0014A554 File Offset: 0x00148754
		public void Handle(ProjectNet projectNet, NetNode netNode, bool isServer)
		{
			FurnitureDesign furniture = null;
			SubsystemPlayers subsystemPlayers = projectNet.FindSubsystem<SubsystemPlayers>();
			FurnitureInventoryPanel furnitureInventoryPanel = projectNet.FindFurnitureInventorPanel(this.From);
			if (furnitureInventoryPanel == null)
			{
				return;
			}
			SubsystemTerrain subsystemTerrain = projectNet.FindSubsystem<SubsystemTerrain>();
			SubsystemFurnitureBlockBehavior subsystemFurnitureBlockBehavior = projectNet.FindSubsystem<SubsystemFurnitureBlockBehavior>();
			switch (this.eventType)
			{
			case FurniturePackage.EventType.RequestAdd:
			{
				ValuesDictionary vdict = CommonLib.ReadVDict(this.addXml);
				furniture = new FurnitureDesign(0, subsystemTerrain, vdict);
				subsystemPlayers.FindPlayerByClientId(this.From.ID, delegate(ComponentPlayer player)
				{
					furniture = subsystemFurnitureBlockBehavior.CreateDesign(player.ComponentMiner, furniture, this.list, this.cellFace, this.startValue, true);
					netNode.QueuePackage(new FurniturePackage(furniture, this.list, this.cellFace, this.startValue, false));
				});
				return;
			}
			case FurniturePackage.EventType.Add:
			{
				ValuesDictionary vdict = CommonLib.ReadVDict(this.addXml);
				furniture = new FurnitureDesign(this.furnitureIndex, subsystemTerrain, vdict);
				SubsystemFurnitureBlockBehavior subsystemFurnitureBlockBehavior2 = subsystemFurnitureBlockBehavior;
				ComponentPlayer mainPlayer = subsystemPlayers.MainPlayer;
				subsystemFurnitureBlockBehavior2.CreateDesign((mainPlayer != null) ? mainPlayer.ComponentMiner : null, furniture, this.list, this.cellFace, this.startValue, false);
				return;
			}
			case FurniturePackage.EventType.NewFurnitureSet:
				if (furnitureInventoryPanel != null)
				{
					furnitureInventoryPanel.NewFurnitueSetLogic(this.addXml, this.fromName);
				}
				if (isServer)
				{
					this.Except = this.From;
					netNode.QueuePackage(this);
					return;
				}
				break;
			case FurniturePackage.EventType.DeleteFurnitureSet:
			{
				FurnitureSet furnitureSet = subsystemFurnitureBlockBehavior.m_furnitureSets.Find((FurnitureSet f) => f.Name == this.addXml);
				if (furnitureSet != null)
				{
					int num = subsystemFurnitureBlockBehavior.FurnitureSets.IndexOf(furnitureSet);
					subsystemFurnitureBlockBehavior.DeleteFurnitureSet(furnitureSet);
					subsystemFurnitureBlockBehavior.GarbageCollectDesigns();
					if (furnitureInventoryPanel != null)
					{
						FurnitureSet furnitureSet2 = furnitureInventoryPanel.ComponentFurnitureInventory.FurnitureSet;
						if (((furnitureSet2 != null) ? furnitureSet2.Name : null) == this.addXml)
						{
							furnitureInventoryPanel.ComponentFurnitureInventory.FurnitureSet = ((num > 0) ? subsystemFurnitureBlockBehavior.FurnitureSets[num - 1] : null);
						}
						furnitureInventoryPanel.Invalidate();
					}
				}
				if (isServer)
				{
					this.Except = this.From;
					netNode.QueuePackage(this);
					return;
				}
				break;
			}
			case FurniturePackage.EventType.RenameFurnitureSet:
			{
				FurnitureSet furnitureSet = subsystemFurnitureBlockBehavior.m_furnitureSets.Find((FurnitureSet f) => f.Name == this.addXml);
				if (furnitureSet != null)
				{
					furnitureSet.Name = this.addXml;
					if (furnitureInventoryPanel != null)
					{
						furnitureInventoryPanel.Invalidate();
					}
				}
				if (isServer)
				{
					this.Except = this.From;
					netNode.QueuePackage(this);
					return;
				}
				break;
			}
			case FurniturePackage.EventType.MoveFurnitureSet:
			{
				FurnitureSet furnitureSet = subsystemFurnitureBlockBehavior.m_furnitureSets.Find((FurnitureSet f) => f.Name == this.addXml);
				if (furnitureSet != null)
				{
					subsystemFurnitureBlockBehavior.MoveFurnitureSet(furnitureSet, this.furnitureIndex);
					if (furnitureInventoryPanel != null)
					{
						furnitureInventoryPanel.Invalidate();
					}
				}
				if (isServer)
				{
					this.Except = this.From;
					netNode.QueuePackage(this);
					return;
				}
				break;
			}
			case FurniturePackage.EventType.AddToFurnitureSet:
			{
				FurnitureSet furnitureSet = subsystemFurnitureBlockBehavior.m_furnitureSets.Find((FurnitureSet f) => f.Name == this.addXml);
				furniture = subsystemFurnitureBlockBehavior.m_furnitureDesigns.FirstOrDefault((FurnitureDesign f) => f.Index == this.furnitureIndex);
				if (furniture != null)
				{
					subsystemFurnitureBlockBehavior.AddToFurnitureSet(furniture, furnitureSet);
					if (furnitureInventoryPanel != null)
					{
						furnitureInventoryPanel.Invalidate();
					}
				}
				if (isServer)
				{
					this.Except = this.From;
					netNode.QueuePackage(this);
					return;
				}
				break;
			}
			case FurniturePackage.EventType.TryAddDesignChain:
			{
				ValuesDictionary vdict = CommonLib.ReadVDict(this.addXml);
				furniture = new FurnitureDesign(this.furnitureIndex, subsystemTerrain, vdict);
				subsystemFurnitureBlockBehavior.TryAddDesignChain(furniture, this.startValue == 1);
				if (isServer)
				{
					this.Except = this.From;
					netNode.QueuePackage(this);
					return;
				}
				break;
			}
			case FurniturePackage.EventType.RemoveFurnitureDesigns:
				for (int i = 0; i < subsystemFurnitureBlockBehavior.m_furnitureDesigns.Length; i++)
				{
					FurnitureDesign obj = subsystemFurnitureBlockBehavior.m_furnitureDesigns[i];
					if (obj != null)
					{
						foreach (int item in this.toRemoveList)
						{
							if (obj.Index == item)
							{
								obj.Index = -1;
								subsystemFurnitureBlockBehavior.m_furnitureDesigns[i] = null;
								break;
							}
						}
					}
				}
				break;
			default:
				return;
			}
		}

		// Token: 0x04001A25 RID: 6693
		public FurniturePackage.EventType eventType;

		// Token: 0x04001A26 RID: 6694
		public string addXml;

		// Token: 0x04001A27 RID: 6695
		public string fromName;

		// Token: 0x04001A28 RID: 6696
		public int furnitureIndex;

		// Token: 0x04001A29 RID: 6697
		public CellFace cellFace;

		// Token: 0x04001A2A RID: 6698
		public int startValue;

		// Token: 0x04001A2B RID: 6699
		public Dictionary<Point3, int> list = new Dictionary<Point3, int>();

		// Token: 0x04001A2C RID: 6700
		public List<int> toRemoveList = new List<int>();

		// Token: 0x02000765 RID: 1893
		public enum EventType
		{
			// Token: 0x040024A9 RID: 9385
			RequestAdd,
			// Token: 0x040024AA RID: 9386
			Add,
			// Token: 0x040024AB RID: 9387
			NewFurnitureSet,
			// Token: 0x040024AC RID: 9388
			DeleteFurnitureSet,
			// Token: 0x040024AD RID: 9389
			RenameFurnitureSet,
			// Token: 0x040024AE RID: 9390
			MoveFurnitureSet,
			// Token: 0x040024AF RID: 9391
			AddToFurnitureSet,
			// Token: 0x040024B0 RID: 9392
			TryAddDesignChain,
			// Token: 0x040024B1 RID: 9393
			RemoveFurnitureDesigns
		}
	}
}
