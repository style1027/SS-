using System;
using System.Collections.Generic;
using System.Linq;
using Engine;
using Game.NetWork;
using GameEntitySystem;
using TemplatesDatabase;

namespace Game
{
	// Token: 0x020001DD RID: 477
	public class SubsystemItemsScanner : Subsystem, IUpdateable
	{
		// Token: 0x170000B5 RID: 181
		// (get) Token: 0x06000E13 RID: 3603 RVA: 0x0008BCF3 File Offset: 0x00089EF3
		public UpdateOrder UpdateOrder
		{
			get
			{
				return UpdateOrder.Default;
			}
		}

		// Token: 0x14000005 RID: 5
		// (add) Token: 0x06000E14 RID: 3604 RVA: 0x0008BCF8 File Offset: 0x00089EF8
		// (remove) Token: 0x06000E15 RID: 3605 RVA: 0x0008BD30 File Offset: 0x00089F30
		public event Action<ReadOnlyList<ScannedItemData>> ItemsScanned;

		// Token: 0x06000E16 RID: 3606 RVA: 0x0008BD68 File Offset: 0x00089F68
		public ReadOnlyList<ScannedItemData> ScanItems()
		{
			this.m_items.Clear();
			foreach (Subsystem subsystem in base.Project.Subsystems)
			{
				IInventory inventory = subsystem as IInventory;
				if (inventory != null)
				{
					this.ScanInventory(inventory, this.m_items);
				}
			}
			foreach (Entity entity in base.Project.Entities)
			{
				foreach (Component component in entity.Components)
				{
					IInventory inventory2 = component as IInventory;
					if (inventory2 != null)
					{
						this.ScanInventory(inventory2, this.m_items);
					}
				}
			}
			foreach (Pickable pickable in base.Project.FindSubsystem<SubsystemPickables>(true).Pickables)
			{
				if (pickable.Count > 0 && pickable.Value != 0)
				{
					List<ScannedItemData> items = this.m_items;
					ScannedItemData item = new ScannedItemData
					{
						Container = pickable,
						Value = pickable.Value,
						Count = pickable.Count
					};
					items.Add(item);
				}
			}
			foreach (Projectile projectile in base.Project.FindSubsystem<SubsystemProjectiles>(true).Projectiles)
			{
				if (projectile.Value != 0)
				{
					List<ScannedItemData> items2 = this.m_items;
					ScannedItemData item = new ScannedItemData
					{
						Container = projectile,
						Value = projectile.Value,
						Count = 1
					};
					items2.Add(item);
				}
			}
			foreach (IMovingBlockSet movingBlockSet in base.Project.FindSubsystem<SubsystemMovingBlocks>(true).MovingBlockSets)
			{
				for (int i = 0; i < movingBlockSet.Blocks.Count; i++)
				{
					List<ScannedItemData> items3 = this.m_items;
					ScannedItemData item = new ScannedItemData
					{
						Container = movingBlockSet,
						Value = movingBlockSet.Blocks[i].Value,
						Count = 1,
						IndexInContainer = i
					};
					items3.Add(item);
				}
			}
			return new ReadOnlyList<ScannedItemData>(this.m_items);
		}

		// Token: 0x06000E17 RID: 3607 RVA: 0x0008C074 File Offset: 0x0008A274
		public bool TryModifyItem(ScannedItemData itemData, int newValue)
		{
			IInventory obj = itemData.Container as IInventory;
			if (obj != null)
			{
				obj.RemoveSlotItems(itemData.IndexInContainer, itemData.Count);
				int slotCapacity = obj.GetSlotCapacity(itemData.IndexInContainer, newValue);
				obj.AddSlotItems(itemData.IndexInContainer, newValue, MathUtils.Min(itemData.Count, slotCapacity));
				return true;
			}
			if (itemData.Container is WorldItem)
			{
				((WorldItem)itemData.Container).Value = newValue;
				return true;
			}
			IMovingBlockSet obj2 = itemData.Container as IMovingBlockSet;
			if (obj2 != null)
			{
				MovingBlock movingBlock = obj2.Blocks.ElementAt(itemData.IndexInContainer);
				obj2.SetBlock(movingBlock.Offset, newValue);
				return true;
			}
			return false;
		}

		// Token: 0x06000E18 RID: 3608 RVA: 0x0008C124 File Offset: 0x0008A324
		public void Update(float dt)
		{
			if (CommonLib.WorkType == WorkType.Client)
			{
				return;
			}
			if (Time.FrameStartTime >= this.m_nextAutomaticScanTime)
			{
				this.m_nextAutomaticScanTime = Time.FrameStartTime + 60.0;
				Action<ReadOnlyList<ScannedItemData>> itemsScanned = this.ItemsScanned;
				if (itemsScanned == null)
				{
					return;
				}
				itemsScanned(this.ScanItems());
			}
		}

		// Token: 0x06000E19 RID: 3609 RVA: 0x0008C172 File Offset: 0x0008A372
		public override void Load(ValuesDictionary valuesDictionary)
		{
			this.m_nextAutomaticScanTime = Time.FrameStartTime + 60.0;
		}

		// Token: 0x06000E1A RID: 3610 RVA: 0x0008C18C File Offset: 0x0008A38C
		public void ScanInventory(IInventory inventory, List<ScannedItemData> items)
		{
			for (int i = 0; i < inventory.SlotsCount; i++)
			{
				int slotCount = inventory.GetSlotCount(i);
				if (slotCount > 0)
				{
					int slotValue = inventory.GetSlotValue(i);
					if (slotValue != 0)
					{
						items.Add(new ScannedItemData
						{
							Container = inventory,
							IndexInContainer = i,
							Value = slotValue,
							Count = slotCount
						});
					}
				}
			}
		}

		// Token: 0x04000849 RID: 2121
		public const float m_automaticScanPeriod = 60f;

		// Token: 0x0400084A RID: 2122
		public double m_nextAutomaticScanTime;

		// Token: 0x0400084B RID: 2123
		public List<ScannedItemData> m_items = new List<ScannedItemData>();
	}
}
