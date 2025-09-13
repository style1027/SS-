using System;
using System.Linq;

namespace Game.NetWork.Packages
{
	// Token: 0x02000471 RID: 1137
	public class EditableBlockPackage : IPackage
	{
		// Token: 0x1700067E RID: 1662
		// (get) Token: 0x0600272A RID: 10026 RVA: 0x001492FE File Offset: 0x001474FE
		public byte ID
		{
			get
			{
				return 36;
			}
		}

		// Token: 0x1700067F RID: 1663
		// (get) Token: 0x0600272B RID: 10027 RVA: 0x00149302 File Offset: 0x00147502
		// (set) Token: 0x0600272C RID: 10028 RVA: 0x0014930A File Offset: 0x0014750A
		public Client To { get; set; }

		// Token: 0x17000680 RID: 1664
		// (get) Token: 0x0600272D RID: 10029 RVA: 0x00149313 File Offset: 0x00147513
		// (set) Token: 0x0600272E RID: 10030 RVA: 0x0014931B File Offset: 0x0014751B
		public Client Except { get; set; }

		// Token: 0x17000681 RID: 1665
		// (get) Token: 0x0600272F RID: 10031 RVA: 0x00149324 File Offset: 0x00147524
		// (set) Token: 0x06002730 RID: 10032 RVA: 0x0014932C File Offset: 0x0014752C
		public Client From { get; set; }

		// Token: 0x17000682 RID: 1666
		// (get) Token: 0x06002731 RID: 10033 RVA: 0x00149335 File Offset: 0x00147535
		public ClientState MinNeedState
		{
			get
			{
				return ClientState.ProjectLoaded;
			}
		}

		// Token: 0x06002732 RID: 10034 RVA: 0x00149338 File Offset: 0x00147538
		public EditableBlockPackage()
		{
		}

		// Token: 0x06002733 RID: 10035 RVA: 0x00149340 File Offset: 0x00147540
		public EditableBlockPackage(EditableItemType itemType, CellFace cell, bool eidtAsItem, int indentoryId, int slotIndex, int delay)
		{
			this.m_itemType = itemType;
			this.m_inventoryId = indentoryId;
			this.m_cellFace = cell;
			this.m_editAsItem = eidtAsItem;
			this.m_slotIndex = slotIndex;
			this.m_delay = delay;
		}

		// Token: 0x06002734 RID: 10036 RVA: 0x00149375 File Offset: 0x00147575
		public EditableBlockPackage(CellFace cell, bool eidtAsItem, int indentoryId, int slotIndex, TruthTableData truthTableData)
		{
			this.m_itemType = EditableItemType.TruthTable;
			this.m_cellFace = cell;
			this.m_editAsItem = eidtAsItem;
			this.m_inventoryId = indentoryId;
			this.m_slotIndex = slotIndex;
			this.m_Data = truthTableData.Data.ToArray<byte>();
		}

		// Token: 0x06002735 RID: 10037 RVA: 0x001493B3 File Offset: 0x001475B3
		public EditableBlockPackage(CellFace cell, bool eidtAsItem, int indentoryId, int slotIndex, MemoryBankData memoryBankData)
		{
			this.m_itemType = EditableItemType.MemoryBank;
			this.m_cellFace = cell;
			this.m_editAsItem = eidtAsItem;
			this.m_inventoryId = indentoryId;
			this.m_slotIndex = slotIndex;
			this.m_Data = memoryBankData.Data.ToArray<byte>();
		}

		// Token: 0x06002736 RID: 10038 RVA: 0x001493F1 File Offset: 0x001475F1
		public EditableBlockPackage(int id, TruthTableData truthTableData)
		{
			this.m_itemType = EditableItemType.TruthTable;
			this.m_Data = truthTableData.Data.ToArray<byte>();
			this.m_slotIndex = id;
			this.syncItem = true;
		}

		// Token: 0x06002737 RID: 10039 RVA: 0x0014941F File Offset: 0x0014761F
		public EditableBlockPackage(int id, MemoryBankData memoryBankData)
		{
			this.m_itemType = EditableItemType.MemoryBank;
			this.m_Data = memoryBankData.Data.ToArray<byte>();
			this.syncItem = true;
			this.m_slotIndex = id;
		}

		// Token: 0x06002738 RID: 10040 RVA: 0x00149450 File Offset: 0x00147650
		public void Handle(ProjectNet projectNet, NetNode netNode, bool isServer)
		{
			SubsystemInventories subInventory = projectNet.FindSubsystem<SubsystemInventories>();
			switch (this.m_itemType)
			{
			case EditableItemType.MemoryBank:
			{
				SubsystemMemoryBankBlockBehavior behavior = projectNet.FindSubsystem<SubsystemMemoryBankBlockBehavior>();
				MemoryBankData data = new MemoryBankData();
				data.Data.AddRange(this.m_Data);
				if (this.syncItem)
				{
					behavior.m_itemsData[this.m_slotIndex] = data;
				}
				else if (this.m_editAsItem)
				{
					subInventory.FindInventoryById(this.m_inventoryId, delegate(IInventory inventory)
					{
						if (this.m_id == null)
						{
							this.m_id = new int?(behavior.StoreItemDataAtUniqueId(data));
							this.ReplaceDataAtSlot(inventory, this.m_slotIndex, (int d) => this.m_id.Value);
							return;
						}
						behavior.m_itemsData[this.m_id.Value] = data;
					});
				}
				else
				{
					behavior.SetBlockData(this.m_cellFace.Point, data);
				}
				break;
			}
			case EditableItemType.TruthTable:
			{
				SubsystemTruthTableCircuitBlockBehavior truthBehavior = projectNet.FindSubsystem<SubsystemTruthTableCircuitBlockBehavior>();
				TruthTableData truthData = new TruthTableData();
				truthData.Data = this.m_Data;
				if (this.syncItem)
				{
					truthBehavior.m_itemsData[this.m_slotIndex] = truthData;
				}
				else if (this.m_editAsItem)
				{
					subInventory.FindInventoryById(this.m_inventoryId, delegate(IInventory inventory)
					{
						if (this.m_id != null)
						{
							this.m_id = new int?(truthBehavior.StoreItemDataAtUniqueId(truthData));
							this.ReplaceDataAtSlot(inventory, this.m_slotIndex, (int d) => this.m_id.Value);
							return;
						}
						truthBehavior.m_itemsData[this.m_id.Value] = truthData;
					});
				}
				else
				{
					truthBehavior.SetBlockData(this.m_cellFace.Point, truthData);
				}
				break;
			}
			case EditableItemType.AdjustableDelayGate:
				if (this.m_editAsItem)
				{
					subInventory.FindInventoryById(this.m_inventoryId, delegate(IInventory inventory)
					{
						this.ReplaceDataAtSlot(inventory, this.m_slotIndex, (int d) => AdjustableDelayGateBlock.SetDelay(d, this.m_delay));
					});
				}
				else
				{
					SubsystemTerrain st = projectNet.FindSubsystem<SubsystemTerrain>();
					int value = st.Terrain.GetCellValue(this.m_cellFace.X, this.m_cellFace.Y, this.m_cellFace.Z);
					int newValue = Terrain.ReplaceData(value, AdjustableDelayGateBlock.SetDelay(Terrain.ExtractData(value), this.m_delay));
					st.ChangeCell(this.m_cellFace.X, this.m_cellFace.Y, this.m_cellFace.Z, newValue, true, null);
				}
				break;
			case EditableItemType.Battery:
				if (this.m_editAsItem)
				{
					subInventory.FindInventoryById(this.m_inventoryId, delegate(IInventory inventory)
					{
						this.ReplaceDataAtSlot(inventory, this.m_slotIndex, (int d) => BatteryBlock.SetVoltageLevel(d, this.m_delay));
					});
				}
				else
				{
					SubsystemTerrain st2 = projectNet.FindSubsystem<SubsystemTerrain>();
					int value2 = st2.Terrain.GetCellValue(this.m_cellFace.X, this.m_cellFace.Y, this.m_cellFace.Z);
					int newValue2 = Terrain.ReplaceData(value2, BatteryBlock.SetVoltageLevel(Terrain.ExtractData(value2), this.m_delay));
					st2.ChangeCell(this.m_cellFace.X, this.m_cellFace.Y, this.m_cellFace.Z, newValue2, true, null);
				}
				break;
			case EditableItemType.Piston:
				if (this.m_editAsItem)
				{
					subInventory.FindInventoryById(this.m_inventoryId, delegate(IInventory inventory)
					{
						this.ReplaceDataAtSlot(inventory, this.m_slotIndex, (int d) => this.m_delay);
					});
				}
				else
				{
					SubsystemTerrain st3 = projectNet.FindSubsystem<SubsystemTerrain>();
					int value3 = st3.Terrain.GetCellValue(this.m_cellFace.X, this.m_cellFace.Y, this.m_cellFace.Z);
					int newValue3 = Terrain.ReplaceData(value3, this.m_delay);
					st3.ChangeCell(this.m_cellFace.X, this.m_cellFace.Y, this.m_cellFace.Z, newValue3, true, null);
				}
				break;
			case EditableItemType.Switch:
				if (this.m_editAsItem)
				{
					subInventory.FindInventoryById(this.m_inventoryId, delegate(IInventory inventory)
					{
						this.ReplaceDataAtSlot(inventory, this.m_slotIndex, (int d) => SwitchBlock.SetVoltageLevel(d, this.m_delay));
					});
				}
				else
				{
					SubsystemTerrain st4 = projectNet.FindSubsystem<SubsystemTerrain>();
					int value4 = st4.Terrain.GetCellValue(this.m_cellFace.X, this.m_cellFace.Y, this.m_cellFace.Z);
					int newValue4 = Terrain.ReplaceData(value4, SwitchBlock.SetVoltageLevel(Terrain.ExtractData(value4), this.m_delay));
					st4.ChangeCell(this.m_cellFace.X, this.m_cellFace.Y, this.m_cellFace.Z, newValue4, true, null);
				}
				break;
			case EditableItemType.Button:
				if (this.m_editAsItem)
				{
					subInventory.FindInventoryById(this.m_inventoryId, delegate(IInventory inventory)
					{
						this.ReplaceDataAtSlot(inventory, this.m_slotIndex, (int d) => ButtonBlock.SetVoltageLevel(d, this.m_delay));
					});
				}
				else
				{
					SubsystemTerrain st5 = projectNet.FindSubsystem<SubsystemTerrain>();
					int value5 = st5.Terrain.GetCellValue(this.m_cellFace.X, this.m_cellFace.Y, this.m_cellFace.Z);
					int newValue5 = Terrain.ReplaceData(value5, ButtonBlock.SetVoltageLevel(Terrain.ExtractData(value5), this.m_delay));
					st5.ChangeCell(this.m_cellFace.X, this.m_cellFace.Y, this.m_cellFace.Z, newValue5, true, null);
				}
				break;
			}
			if (isServer)
			{
				netNode.QueuePackage(this);
			}
		}

		// Token: 0x06002739 RID: 10041 RVA: 0x00149914 File Offset: 0x00147B14
		public int ReplaceDataAtSlot(IInventory inventory, int slotIndex, Func<int, int> newData)
		{
			int value = inventory.GetSlotValue(slotIndex);
			int count = inventory.GetSlotCount(slotIndex);
			inventory.RemoveSlotItems(slotIndex, count);
			int newValue = Terrain.ReplaceData(value, newData(Terrain.ExtractData(value)));
			inventory.AddSlotItems(slotIndex, newValue, count);
			return newValue;
		}

		// Token: 0x0600273A RID: 10042 RVA: 0x00149958 File Offset: 0x00147B58
		public void ReadData(PackageStreamReader reader)
		{
			this.m_itemType = reader.ReadEnum<EditableItemType>();
			this.syncItem = reader.ReadBoolean();
			if (this.syncItem)
			{
				this.m_slotIndex = reader.ReadInt32();
			}
			else
			{
				this.m_editAsItem = reader.ReadBoolean();
				if (this.m_editAsItem)
				{
					this.m_inventoryId = reader.ReadInt32();
					this.m_slotIndex = reader.ReadInt32();
				}
				else
				{
					this.m_cellFace = reader.ReadCellFace();
				}
			}
			EditableItemType itemType = this.m_itemType;
			if (itemType <= EditableItemType.TruthTable)
			{
				if (reader.ReadBoolean())
				{
					this.m_id = new int?(reader.ReadInt32());
				}
				ushort count = reader.ReadUInt16();
				this.m_Data = new byte[(int)count];
				this.m_Data = reader.ReadBytes((int)count);
				return;
			}
			this.m_delay = reader.ReadInt32();
		}

		// Token: 0x0600273B RID: 10043 RVA: 0x00149A20 File Offset: 0x00147C20
		public void WriteData(PackageStreamWriter writer)
		{
			writer.WriteEnum<EditableItemType>(this.m_itemType);
			writer.Write(this.syncItem);
			if (this.syncItem)
			{
				writer.Write(this.m_slotIndex);
			}
			else
			{
				writer.Write(this.m_editAsItem);
				if (this.m_editAsItem)
				{
					writer.Write(this.m_inventoryId);
					writer.Write(this.m_slotIndex);
				}
				else
				{
					writer.Write(this.m_cellFace);
				}
			}
			EditableItemType itemType = this.m_itemType;
			if (itemType <= EditableItemType.TruthTable)
			{
				writer.Write(this.m_id != null);
				if (this.m_id != null)
				{
					writer.Write(this.m_id.Value);
				}
				writer.Write((ushort)this.m_Data.Length);
				writer.Write(this.m_Data);
				return;
			}
			writer.Write(this.m_delay);
		}

		// Token: 0x04001A11 RID: 6673
		private EditableItemType m_itemType;

		// Token: 0x04001A12 RID: 6674
		private bool m_editAsItem;

		// Token: 0x04001A13 RID: 6675
		private int m_slotIndex;

		// Token: 0x04001A14 RID: 6676
		private int m_inventoryId;

		// Token: 0x04001A15 RID: 6677
		private int m_delay;

		// Token: 0x04001A16 RID: 6678
		private int? m_id;

		// Token: 0x04001A17 RID: 6679
		private CellFace m_cellFace;

		// Token: 0x04001A18 RID: 6680
		private byte[] m_Data;

		// Token: 0x04001A19 RID: 6681
		private bool syncItem;
	}
}
