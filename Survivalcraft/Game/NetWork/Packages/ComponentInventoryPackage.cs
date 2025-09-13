using System;
using System.Collections.Generic;
using System.Linq;
using Engine;
using Game.Server.PlayerEvent;

namespace Game.NetWork.Packages
{
	// Token: 0x02000488 RID: 1160
	public class ComponentInventoryPackage : IPackage
	{
		// Token: 0x170006F6 RID: 1782
		// (get) Token: 0x06002895 RID: 10389 RVA: 0x0014E2C8 File Offset: 0x0014C4C8
		public byte ID
		{
			get
			{
				return 14;
			}
		}

		// Token: 0x170006F7 RID: 1783
		// (get) Token: 0x06002896 RID: 10390 RVA: 0x0014E2CC File Offset: 0x0014C4CC
		// (set) Token: 0x06002897 RID: 10391 RVA: 0x0014E2D4 File Offset: 0x0014C4D4
		public Client To { get; set; }

		// Token: 0x170006F8 RID: 1784
		// (get) Token: 0x06002898 RID: 10392 RVA: 0x0014E2DD File Offset: 0x0014C4DD
		// (set) Token: 0x06002899 RID: 10393 RVA: 0x0014E2E5 File Offset: 0x0014C4E5
		public Client Except { get; set; }

		// Token: 0x170006F9 RID: 1785
		// (get) Token: 0x0600289A RID: 10394 RVA: 0x0014E2EE File Offset: 0x0014C4EE
		// (set) Token: 0x0600289B RID: 10395 RVA: 0x0014E2F6 File Offset: 0x0014C4F6
		public Client From { get; set; }

		// Token: 0x170006FA RID: 1786
		// (get) Token: 0x0600289C RID: 10396 RVA: 0x0014E2FF File Offset: 0x0014C4FF
		public ClientState MinNeedState
		{
			get
			{
				return ClientState.ProjectLoaded;
			}
		}

		// Token: 0x0600289D RID: 10397 RVA: 0x0014E302 File Offset: 0x0014C502
		public ComponentInventoryPackage()
		{
		}

		// Token: 0x0600289E RID: 10398 RVA: 0x0014E30A File Offset: 0x0014C50A
		public ComponentInventoryPackage(IInventory inventory, int activeSlot)
		{
			this.m_inventory_id = inventory.Id;
			this.m_activeSlot = activeSlot;
			this.m_eventType = ComponentInventoryPackage.EventType.ActiveSlotChange;
		}

		// Token: 0x0600289F RID: 10399 RVA: 0x0014E32C File Offset: 0x0014C52C
		public ComponentInventoryPackage(int inventory_id, ComponentInventoryPackage.EventType eventType)
		{
			this.m_inventory_id = inventory_id;
			this.m_eventType = eventType;
		}

		// Token: 0x060028A0 RID: 10400 RVA: 0x0014E342 File Offset: 0x0014C542
		public ComponentInventoryPackage(InventorySlot sourceInventorySlot, InventorySlot targetInventorySlot, ComponentInventoryPackage.EventType type)
		{
			this.m_sourceInventorySlot = sourceInventorySlot;
			this.m_targetInventorySlot = targetInventorySlot;
			this.m_eventType = type;
		}

		// Token: 0x060028A1 RID: 10401 RVA: 0x0014E35F File Offset: 0x0014C55F
		public ComponentInventoryPackage(InventorySlot inventorySlot)
		{
			this.m_sourceInventorySlot = inventorySlot;
			this.m_eventType = ComponentInventoryPackage.EventType.SetSlotsItem;
		}

		// Token: 0x060028A2 RID: 10402 RVA: 0x0014E378 File Offset: 0x0014C578
		public ComponentInventoryPackage(Dictionary<IInventory, List<int>> syncItems)
		{
			this.m_slots = new Dictionary<int, List<ComponentInventoryPackage.Slot>>();
			this.m_syncItems = new Dictionary<IInventory, List<int>>();
			this.m_eventType = ComponentInventoryPackage.EventType.InventorySync;
			foreach (KeyValuePair<IInventory, List<int>> c in syncItems)
			{
				List<ComponentInventoryPackage.Slot> slots;
				if (!this.m_slots.TryGetValue(c.Key.Id, out slots))
				{
					slots = new List<ComponentInventoryPackage.Slot>();
					this.m_slots.Add(c.Key.Id, slots);
				}
				ComponentClothing clothing = c.Key as ComponentClothing;
				if (clothing != null)
				{
					using (List<int>.Enumerator enumerator2 = c.Value.GetEnumerator())
					{
						while (enumerator2.MoveNext())
						{
							int index = enumerator2.Current;
							ComponentInventoryPackage.Slot slot = new ComponentInventoryPackage.Slot();
							slot.type = 1;
							slot.slotIndex = index;
							slot.clothingList = clothing.GetClothes((ClothingSlot)index).ToList<int>();
							ComponentInventoryPackage.Slot tmp = slots.Find((ComponentInventoryPackage.Slot x) => x.slotIndex == index);
							if (tmp == null)
							{
								slots.Add(slot);
							}
							else
							{
								int p = slots.IndexOf(tmp);
								slots[p] = slot;
							}
						}
						continue;
					}
				}
				using (List<int>.Enumerator enumerator3 = c.Value.GetEnumerator())
				{
					while (enumerator3.MoveNext())
					{
						int index = enumerator3.Current;
						ComponentInventoryPackage.Slot slot2 = new ComponentInventoryPackage.Slot();
						slot2.type = 0;
						slot2.slotIndex = index;
						slot2.SlotItem = new ComponentInventoryBase.Slot
						{
							Count = c.Key.GetSlotCount(index),
							Value = c.Key.GetSlotValue(index)
						};
						ComponentInventoryPackage.Slot tmp2 = slots.Find((ComponentInventoryPackage.Slot x) => x.slotIndex == index);
						if (tmp2 == null)
						{
							slots.Add(slot2);
						}
						else
						{
							int p2 = slots.IndexOf(tmp2);
							slots[p2] = slot2;
						}
					}
				}
			}
		}

		// Token: 0x060028A3 RID: 10403 RVA: 0x0014E600 File Offset: 0x0014C800
		public void WriteData(PackageStreamWriter writer)
		{
			writer.WriteEnum<ComponentInventoryPackage.EventType>(this.m_eventType);
			switch (this.m_eventType)
			{
			case ComponentInventoryPackage.EventType.ActiveSlotChange:
				writer.Write(this.m_inventory_id);
				writer.Write(this.m_activeSlot);
				return;
			case ComponentInventoryPackage.EventType.InventorySync:
				writer.Write(this.m_slots.Count);
				using (Dictionary<int, List<ComponentInventoryPackage.Slot>>.Enumerator enumerator = this.m_slots.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						KeyValuePair<int, List<ComponentInventoryPackage.Slot>> item = enumerator.Current;
						writer.Write(item.Key);
						writer.Write(item.Value.Count);
						foreach (ComponentInventoryPackage.Slot item2 in item.Value)
						{
							writer.Write(item2.slotIndex);
							writer.Write(item2.type);
							if (item2.type == 0)
							{
								writer.Write(item2.SlotItem.Count);
								writer.Write(item2.SlotItem.Value);
							}
							else
							{
								writer.Write((byte)item2.clothingList.Count);
								foreach (int item3 in item2.clothingList)
								{
									writer.Write(item3);
								}
							}
						}
					}
					return;
				}
				break;
			case ComponentInventoryPackage.EventType.QueryErrorInventoryInfo:
				writer.Write(this.m_inventory_id);
				return;
			case ComponentInventoryPackage.EventType.FurnaceSync:
			case ComponentInventoryPackage.EventType.SetInventory:
				return;
			case ComponentInventoryPackage.EventType.SetSlotsItem:
				writer.Write(this.m_sourceInventorySlot.inventoryId);
				writer.Write(this.m_sourceInventorySlot.slotIndex);
				writer.Write(this.m_sourceInventorySlot.value);
				writer.Write(this.m_sourceInventorySlot.count);
				return;
			case ComponentInventoryPackage.EventType.HandleMoveItem:
				break;
			case ComponentInventoryPackage.EventType.HandleDragDrop:
				writer.Write(this.m_sourceInventorySlot.inventoryId);
				writer.Write(this.m_sourceInventorySlot.slotIndex);
				writer.WriteEnum<DragMode>(this.m_dragMode);
				writer.Write(this.m_targetInventorySlot.inventoryId);
				writer.Write(this.m_targetInventorySlot.slotIndex);
				writer.Write(this.m_processingOnly);
				return;
			default:
				return;
			}
			writer.Write(this.m_sourceInventorySlot.inventoryId);
			writer.Write(this.m_sourceInventorySlot.slotIndex);
			writer.Write(this.m_targetInventorySlot.inventoryId);
			writer.Write(this.m_targetInventorySlot.slotIndex);
			writer.Write(this.m_targetInventorySlot.count);
		}

		// Token: 0x060028A4 RID: 10404 RVA: 0x0014E8E8 File Offset: 0x0014CAE8
		public void ReadData(PackageStreamReader reader)
		{
			this.m_eventType = reader.ReadEnum<ComponentInventoryPackage.EventType>();
			switch (this.m_eventType)
			{
			case ComponentInventoryPackage.EventType.ActiveSlotChange:
				this.m_inventory_id = reader.ReadInt32();
				this.m_activeSlot = reader.ReadInt32();
				return;
			case ComponentInventoryPackage.EventType.InventorySync:
			{
				this.m_slots = new Dictionary<int, List<ComponentInventoryPackage.Slot>>();
				int count = reader.ReadInt32();
				for (int i = 0; i < count; i++)
				{
					int inventoryId = reader.ReadInt32();
					int listCount = reader.ReadInt32();
					List<ComponentInventoryPackage.Slot> slots = new List<ComponentInventoryPackage.Slot>();
					for (int j = 0; j < listCount; j++)
					{
						ComponentInventoryPackage.Slot slot = new ComponentInventoryPackage.Slot();
						slot.slotIndex = reader.ReadInt32();
						slot.type = reader.ReadByte();
						if (slot.type == 0)
						{
							slot.SlotItem = new ComponentInventoryBase.Slot
							{
								Count = reader.ReadInt32(),
								Value = reader.ReadInt32()
							};
						}
						else
						{
							slot.clothingList = new List<int>();
							int listCount2 = (int)reader.ReadByte();
							for (int k = 0; k < listCount2; k++)
							{
								slot.clothingList.Add(reader.ReadInt32());
							}
						}
						slots.Add(slot);
					}
					this.m_slots.Add(inventoryId, slots);
				}
				return;
			}
			case ComponentInventoryPackage.EventType.QueryErrorInventoryInfo:
				this.m_inventory_id = reader.ReadInt32();
				return;
			case ComponentInventoryPackage.EventType.FurnaceSync:
			case ComponentInventoryPackage.EventType.SetInventory:
				break;
			case ComponentInventoryPackage.EventType.SetSlotsItem:
				this.m_sourceInventorySlot = new InventorySlot();
				this.m_sourceInventorySlot.inventoryId = reader.ReadInt32();
				this.m_sourceInventorySlot.slotIndex = reader.ReadInt32();
				this.m_sourceInventorySlot.value = reader.ReadInt32();
				this.m_sourceInventorySlot.count = reader.ReadInt32();
				break;
			case ComponentInventoryPackage.EventType.HandleMoveItem:
				this.m_sourceInventorySlot = new InventorySlot();
				this.m_sourceInventorySlot.inventoryId = reader.ReadInt32();
				this.m_sourceInventorySlot.slotIndex = reader.ReadInt32();
				this.m_targetInventorySlot = new InventorySlot();
				this.m_targetInventorySlot.inventoryId = reader.ReadInt32();
				this.m_targetInventorySlot.slotIndex = reader.ReadInt32();
				this.m_targetInventorySlot.count = reader.ReadInt32();
				return;
			case ComponentInventoryPackage.EventType.HandleDragDrop:
				this.m_sourceInventorySlot = new InventorySlot();
				this.m_sourceInventorySlot.inventoryId = reader.ReadInt32();
				this.m_sourceInventorySlot.slotIndex = reader.ReadInt32();
				this.m_dragMode = reader.ReadEnum<DragMode>();
				this.m_targetInventorySlot = new InventorySlot();
				this.m_targetInventorySlot.inventoryId = reader.ReadInt32();
				this.m_targetInventorySlot.slotIndex = reader.ReadInt32();
				this.m_processingOnly = reader.ReadBoolean();
				return;
			default:
				return;
			}
		}

		// Token: 0x060028A5 RID: 10405 RVA: 0x0014EB74 File Offset: 0x0014CD74
		public void Handle(ProjectNet projectNet, NetNode netNode, bool isServer)
		{
			SubsystemInventories subsystemInventories = projectNet.FindSubsystem<SubsystemInventories>();
			switch (this.m_eventType)
			{
			case ComponentInventoryPackage.EventType.ActiveSlotChange:
				subsystemInventories.FindInventoryById(this.m_inventory_id, delegate(IInventory m_inventory)
				{
					m_inventory.ActiveSlotIndex = this.m_activeSlot;
					if (isServer)
					{
						this.Except = this.From;
						netNode.QueuePackage(this);
					}
				});
				return;
			case ComponentInventoryPackage.EventType.InventorySync:
				if (isServer)
				{
					return;
				}
				using (Dictionary<int, List<ComponentInventoryPackage.Slot>>.Enumerator enumerator = this.m_slots.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						KeyValuePair<int, List<ComponentInventoryPackage.Slot>> item = enumerator.Current;
						subsystemInventories.FindInventoryById(item.Key, delegate(IInventory inventory)
						{
							foreach (ComponentInventoryPackage.Slot item2 in item.Value)
							{
								if (item2.type == 0)
								{
									inventory.SetSlotValue(item2.slotIndex, item2.SlotItem);
								}
								else
								{
									inventory.SetSlotValue(item2.slotIndex, item2.clothingList);
								}
							}
						});
					}
					return;
				}
				break;
			case ComponentInventoryPackage.EventType.QueryErrorInventoryInfo:
				break;
			case ComponentInventoryPackage.EventType.FurnaceSync:
			case ComponentInventoryPackage.EventType.SetInventory:
				return;
			case ComponentInventoryPackage.EventType.SetSlotsItem:
			{
				if (isServer)
				{
					Log.Information(this.From.PlayerData.Name + " 疑似开怪 ：要求服务器修改背包物品");
					return;
				}
				IInventory sourceInventoryObject = subsystemInventories.GetInventoryById(this.m_sourceInventorySlot.inventoryId);
				if (sourceInventoryObject == null)
				{
					return;
				}
				ComponentInventoryBase componentInventoryBase = sourceInventoryObject as ComponentInventoryBase;
				if (componentInventoryBase != null)
				{
					ComponentInventoryBase.Slot slot = new ComponentInventoryBase.Slot();
					slot.Value = this.m_sourceInventorySlot.value;
					slot.Count = this.m_sourceInventorySlot.count;
					componentInventoryBase.SetSlotValue(this.m_sourceInventorySlot.slotIndex, slot);
					return;
				}
				return;
			}
			case ComponentInventoryPackage.EventType.HandleMoveItem:
			{
				IInventory sourceInventoryObject = subsystemInventories.GetInventoryById(this.m_sourceInventorySlot.inventoryId);
				IInventory targetInventoryObject = subsystemInventories.GetInventoryById(this.m_targetInventorySlot.inventoryId);
				if (sourceInventoryObject == null || sourceInventoryObject == null)
				{
					Log.Information(string.Format("{0} 提交了个服务器没有的背包 {1} 或 {2}  的物品移动", this.From.PlayerData.Name, sourceInventoryObject.Id, targetInventoryObject.Id));
					return;
				}
				if (!PlayerInventoryEventManager.PlayerHandleMoveItem(this.From.PlayerData.ComponentPlayer, sourceInventoryObject, this.m_sourceInventorySlot.slotIndex, targetInventoryObject, this.m_targetInventorySlot.slotIndex, this.m_targetInventorySlot.count))
				{
					this.m_sourceInventorySlot.value = sourceInventoryObject.GetSlotValue(this.m_sourceInventorySlot.slotIndex);
					this.m_sourceInventorySlot.count = sourceInventoryObject.GetSlotCount(this.m_sourceInventorySlot.slotIndex);
					this.m_targetInventorySlot.value = targetInventoryObject.GetSlotValue(this.m_targetInventorySlot.slotIndex);
					this.m_targetInventorySlot.count = targetInventoryObject.GetSlotCount(this.m_targetInventorySlot.slotIndex);
					ComponentInventoryPackage package = new ComponentInventoryPackage(this.m_sourceInventorySlot);
					package.To = this.From;
					ComponentInventoryPackage package2 = new ComponentInventoryPackage(this.m_targetInventorySlot);
					package2.To = this.From;
					CommonLib.Net.QueuePackage(package);
					CommonLib.Net.QueuePackage(package2);
					return;
				}
				InventorySlotWidget.HandleMoveItem(sourceInventoryObject, this.m_sourceInventorySlot.slotIndex, targetInventoryObject, this.m_targetInventorySlot.slotIndex, this.m_targetInventorySlot.count);
				return;
			}
			case ComponentInventoryPackage.EventType.HandleDragDrop:
			{
				IInventory sourceInventoryObject = subsystemInventories.GetInventoryById(this.m_sourceInventorySlot.inventoryId);
				IInventory targetInventoryObject = subsystemInventories.GetInventoryById(this.m_targetInventorySlot.inventoryId);
				if (sourceInventoryObject == null || sourceInventoryObject == null)
				{
					Log.Information(string.Format("{0} 提交了个服务器没有的背包 {1} 或 {2}  的物品处理", this.From.PlayerData.Name, sourceInventoryObject.Id, targetInventoryObject.Id));
					return;
				}
				if (!PlayerInventoryEventManager.PlayerHandleDragDrop(this.From.PlayerData.ComponentPlayer, sourceInventoryObject, this.m_sourceInventorySlot.slotIndex, this.m_dragMode, targetInventoryObject, this.m_targetInventorySlot.slotIndex, this.m_processingOnly))
				{
					this.m_sourceInventorySlot.value = sourceInventoryObject.GetSlotValue(this.m_sourceInventorySlot.slotIndex);
					this.m_sourceInventorySlot.count = sourceInventoryObject.GetSlotCount(this.m_sourceInventorySlot.slotIndex);
					this.m_targetInventorySlot.value = targetInventoryObject.GetSlotValue(this.m_targetInventorySlot.slotIndex);
					this.m_targetInventorySlot.count = targetInventoryObject.GetSlotCount(this.m_targetInventorySlot.slotIndex);
					ComponentInventoryPackage package3 = new ComponentInventoryPackage(this.m_sourceInventorySlot);
					package3.To = this.From;
					ComponentInventoryPackage package4 = new ComponentInventoryPackage(this.m_targetInventorySlot);
					package4.To = this.From;
					CommonLib.Net.QueuePackage(package3);
					CommonLib.Net.QueuePackage(package4);
					return;
				}
				InventorySlotWidget.HandleDragDrop(sourceInventoryObject, this.m_sourceInventorySlot.slotIndex, this.m_dragMode, targetInventoryObject, this.m_targetInventorySlot.slotIndex, this.m_processingOnly, null);
				return;
			}
			default:
				return;
			}
			if (isServer)
			{
				subsystemInventories.FindInventoryById(this.m_inventory_id, delegate(IInventory m_inventory)
				{
					string extra = "";
					ComponentCraftingTable t = m_inventory as ComponentCraftingTable;
					if (t != null)
					{
						extra = t.Entity.ValuesDictionary.DatabaseObject.Name;
					}
					Log.Information(string.Format("请求错误的箱子ID[{0}]来自[{1}][{2}]", this.m_inventory_id, m_inventory.GetType().Name, extra));
				});
				return;
			}
		}

		// Token: 0x04001ACA RID: 6858
		public ComponentInventoryPackage.EventType m_eventType;

		// Token: 0x04001ACB RID: 6859
		public int m_inventory_id;

		// Token: 0x04001ACC RID: 6860
		public int m_activeSlot;

		// Token: 0x04001ACD RID: 6861
		public InventorySlot m_sourceInventorySlot;

		// Token: 0x04001ACE RID: 6862
		public InventorySlot m_targetInventorySlot;

		// Token: 0x04001ACF RID: 6863
		public DragMode m_dragMode;

		// Token: 0x04001AD0 RID: 6864
		public bool m_processingOnly;

		// Token: 0x04001AD1 RID: 6865
		public Dictionary<int, List<ComponentInventoryPackage.Slot>> m_slots;

		// Token: 0x04001AD2 RID: 6866
		public Dictionary<IInventory, List<int>> m_syncItems;

		// Token: 0x0200078B RID: 1931
		public enum EventType
		{
			// Token: 0x04002534 RID: 9524
			ActiveSlotChange,
			// Token: 0x04002535 RID: 9525
			InventorySync,
			// Token: 0x04002536 RID: 9526
			QueryErrorInventoryInfo,
			// Token: 0x04002537 RID: 9527
			FurnaceSync,
			// Token: 0x04002538 RID: 9528
			SetSlotsItem,
			// Token: 0x04002539 RID: 9529
			SetInventory,
			// Token: 0x0400253A RID: 9530
			HandleMoveItem,
			// Token: 0x0400253B RID: 9531
			HandleDragDrop
		}

		// Token: 0x0200078C RID: 1932
		public class Slot
		{
			// Token: 0x0400253C RID: 9532
			public int slotIndex;

			// Token: 0x0400253D RID: 9533
			public byte type;

			// Token: 0x0400253E RID: 9534
			public ComponentInventoryBase.Slot SlotItem;

			// Token: 0x0400253F RID: 9535
			public List<int> clothingList;
		}
	}
}
