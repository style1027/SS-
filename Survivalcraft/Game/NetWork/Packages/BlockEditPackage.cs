using System;
using Engine;
using Game.Server.Event;
using Game.Server.PlayerEvent;

namespace Game.NetWork.Packages
{
	// Token: 0x02000474 RID: 1140
	public class BlockEditPackage : IPackage
	{
		// Token: 0x1700068D RID: 1677
		// (get) Token: 0x0600276A RID: 10090 RVA: 0x0014A99C File Offset: 0x00148B9C
		public byte ID
		{
			get
			{
				return 33;
			}
		}

		// Token: 0x1700068E RID: 1678
		// (get) Token: 0x0600276B RID: 10091 RVA: 0x0014A9A0 File Offset: 0x00148BA0
		// (set) Token: 0x0600276C RID: 10092 RVA: 0x0014A9A8 File Offset: 0x00148BA8
		public Client To { get; set; }

		// Token: 0x1700068F RID: 1679
		// (get) Token: 0x0600276D RID: 10093 RVA: 0x0014A9B1 File Offset: 0x00148BB1
		// (set) Token: 0x0600276E RID: 10094 RVA: 0x0014A9B9 File Offset: 0x00148BB9
		public Client Except { get; set; }

		// Token: 0x17000690 RID: 1680
		// (get) Token: 0x0600276F RID: 10095 RVA: 0x0014A9C2 File Offset: 0x00148BC2
		// (set) Token: 0x06002770 RID: 10096 RVA: 0x0014A9CA File Offset: 0x00148BCA
		public Client From { get; set; }

		// Token: 0x17000691 RID: 1681
		// (get) Token: 0x06002771 RID: 10097 RVA: 0x0014A9D3 File Offset: 0x00148BD3
		public ClientState MinNeedState
		{
			get
			{
				return ClientState.ProjectLoaded;
			}
		}

		// Token: 0x06002772 RID: 10098 RVA: 0x0014A9D6 File Offset: 0x00148BD6
		public BlockEditPackage()
		{
		}

		// Token: 0x06002773 RID: 10099 RVA: 0x0014A9DE File Offset: 0x00148BDE
		public BlockEditPackage(IInventory inventory)
		{
			this.m_inventoryId = inventory.Id;
			this.m_type = BlockEditPackage.EventType.OpenInventoryByID;
		}

		// Token: 0x06002774 RID: 10100 RVA: 0x0014A9F9 File Offset: 0x00148BF9
		public BlockEditPackage(Point3 point3, BlockEditPackage.EventType type)
		{
			this.m_point3 = point3;
			this.m_type = type;
		}

		// Token: 0x06002775 RID: 10101 RVA: 0x0014AA0F File Offset: 0x00148C0F
		public BlockEditPackage(IInventory inventory, int slotIndex, BlockEditPackage.EventType type)
		{
			this.m_inventoryId = inventory.Id;
			this.m_slotIndex = slotIndex;
			this.m_type = type;
		}

		// Token: 0x06002776 RID: 10102 RVA: 0x0014AA34 File Offset: 0x00148C34
		public void WriteData(PackageStreamWriter writer)
		{
			writer.WriteEnum<BlockEditPackage.EventType>(this.m_type);
			switch (this.m_type)
			{
			case BlockEditPackage.EventType.OpenInventoryByID:
				writer.Write(this.m_inventoryId);
				return;
			case BlockEditPackage.EventType.OpenInventoryByPoint:
				writer.Write(this.m_point3);
				return;
			case BlockEditPackage.EventType.CrossbowPull:
				writer.Write(this.m_inventoryId);
				writer.Write(this.m_slotIndex);
				return;
			case BlockEditPackage.EventType.EditSign:
				writer.Write(this.m_point3);
				return;
			default:
				return;
			}
		}

		// Token: 0x06002777 RID: 10103 RVA: 0x0014AAAC File Offset: 0x00148CAC
		public void ReadData(PackageStreamReader reader)
		{
			this.m_type = reader.ReadEnum<BlockEditPackage.EventType>();
			switch (this.m_type)
			{
			case BlockEditPackage.EventType.OpenInventoryByID:
				this.m_inventoryId = reader.ReadInt32();
				return;
			case BlockEditPackage.EventType.OpenInventoryByPoint:
				this.m_point3 = reader.ReadPoint3();
				return;
			case BlockEditPackage.EventType.CrossbowPull:
				this.m_inventoryId = reader.ReadInt32();
				this.m_slotIndex = reader.ReadInt32();
				return;
			case BlockEditPackage.EventType.EditSign:
				this.m_point3 = reader.ReadPoint3();
				return;
			default:
				return;
			}
		}

		// Token: 0x06002778 RID: 10104 RVA: 0x0014AB24 File Offset: 0x00148D24
		public void Handle(ProjectNet projectNet, NetNode netNode, bool isServer)
		{
			if (this.From == null)
			{
				Log.Information("出现空玩家打开背包");
				return;
			}
			SubsystemInventories subsystemInventories = projectNet.FindSubsystem<SubsystemInventories>();
			switch (this.m_type)
			{
			case BlockEditPackage.EventType.OpenInventoryByID:
				if (isServer)
				{
					IInventory inventory = subsystemInventories.GetInventoryById(this.m_inventoryId);
					if (inventory != null)
					{
						if (!PlayerInventoryOpenEventManager.PlayerOpenInventoryEvent(this.From.PlayerData, inventory))
						{
							return;
						}
						IPackage package = new BlockEditPackage(inventory);
						package.To = this.From;
						CommonLib.Net.QueuePackage(package);
						return;
					}
				}
				else
				{
					IInventory inventory2 = subsystemInventories.GetInventoryById(this.m_inventoryId);
					if (inventory2 != null)
					{
						ComponentPlayer player = CommonLib.MainPlayer;
						ComponentChest componentChest = inventory2 as ComponentChest;
						if (componentChest != null)
						{
							player.ComponentGui.ModalPanelWidget = new ChestWidget(player.ComponentMiner.Inventory, componentChest);
							AudioManager.PlaySound("Audio/UI/ButtonClick", 1f, 0f, 0f);
							return;
						}
						ComponentFurnace componentFurnace = inventory2 as ComponentFurnace;
						if (componentFurnace != null)
						{
							player.ComponentGui.ModalPanelWidget = new FurnaceWidget(player.ComponentMiner.Inventory, componentFurnace);
							AudioManager.PlaySound("Audio/UI/ButtonClick", 1f, 0f, 0f);
							return;
						}
						ComponentDispenser componentDispenser = inventory2 as ComponentDispenser;
						if (componentDispenser != null)
						{
							player.ComponentMiner.ComponentPlayer.ComponentGui.ModalPanelWidget = new DispenserWidget(player.ComponentMiner.Inventory, componentDispenser);
							AudioManager.PlaySound("Audio/UI/ButtonClick", 1f, 0f, 0f);
							return;
						}
						ComponentCraftingTable componentCraftingTable = inventory2 as ComponentCraftingTable;
						if (componentCraftingTable != null)
						{
							player.ComponentMiner.ComponentPlayer.ComponentGui.ModalPanelWidget = new CraftingTableWidget(player.ComponentMiner.Inventory, componentCraftingTable);
							AudioManager.PlaySound("Audio/UI/ButtonClick", 1f, 0f, 0f);
							return;
						}
					}
				}
				break;
			case BlockEditPackage.EventType.OpenInventoryByPoint:
				if (isServer)
				{
					SubsystemBlockEntities subsystemBlockEntities = projectNet.FindSubsystem<SubsystemBlockEntities>();
					ComponentBlockEntity blockEntity = subsystemBlockEntities.GetBlockEntity(this.m_point3.X, this.m_point3.Y, this.m_point3.Z);
					if (blockEntity != null)
					{
						IInventory inventory3 = blockEntity.Entity.FindComponent<IInventory>(false);
						if (inventory3 != null)
						{
							if (!PlayerInventoryOpenEventManager.PlayerOpenPointInventoryEvent(this.From.PlayerData, this.m_point3, inventory3))
							{
								return;
							}
							IPackage package2 = new BlockEditPackage(inventory3);
							package2.To = this.From;
							CommonLib.Net.QueuePackage(package2);
							return;
						}
					}
				}
				break;
			case BlockEditPackage.EventType.CrossbowPull:
				if (isServer)
				{
					IInventory inventory4 = subsystemInventories.GetInventoryById(this.m_inventoryId);
					int theItemValue = inventory4.GetSlotValue(this.m_slotIndex);
					if (Terrain.ExtractContents(theItemValue) == 200)
					{
						int data = Terrain.ExtractData(theItemValue);
						int value = Terrain.MakeBlockValue(200, 0, CrossbowBlock.SetDraw(data, 15));
						inventory4.RemoveSlotItems(this.m_slotIndex, 1);
						inventory4.AddSlotItems(this.m_slotIndex, value, 1);
						return;
					}
				}
				break;
			case BlockEditPackage.EventType.EditSign:
				if (isServer)
				{
					Point3 point = this.m_point3;
					Client from = this.From;
					if (!MessageEventManager.EditSignMessage(point, (from != null) ? from.PlayerData.ComponentPlayer : null))
					{
						return;
					}
					this.To = this.From;
					CommonLib.Net.QueuePackage(this);
					return;
				}
				else
				{
					DialogsManager.ShowDialog(CommonLib.MainPlayer.GuiWidget, new EditSignDialog(projectNet.FindSubsystem<SubsystemSignBlockBehavior>(), this.m_point3));
				}
				break;
			default:
				return;
			}
		}

		// Token: 0x04001A30 RID: 6704
		public int m_inventoryId;

		// Token: 0x04001A31 RID: 6705
		public int m_slotIndex;

		// Token: 0x04001A32 RID: 6706
		public BlockEditPackage.EventType m_type;

		// Token: 0x04001A33 RID: 6707
		public Point3 m_point3;

		// Token: 0x02000767 RID: 1895
		public enum EventType
		{
			// Token: 0x040024B7 RID: 9399
			OpenInventoryByID,
			// Token: 0x040024B8 RID: 9400
			OpenInventoryByPoint,
			// Token: 0x040024B9 RID: 9401
			CrossbowPull,
			// Token: 0x040024BA RID: 9402
			EditSign
		}
	}
}
