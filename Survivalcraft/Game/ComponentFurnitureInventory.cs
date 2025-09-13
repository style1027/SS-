using System;
using System.Collections.Generic;
using System.Linq;
using Engine;
using GameEntitySystem;
using TemplatesDatabase;

namespace Game
{
	// Token: 0x02000236 RID: 566
	public class ComponentFurnitureInventory : Component, IInventory
	{
		// Token: 0x170001CD RID: 461
		// (get) Token: 0x060012D5 RID: 4821 RVA: 0x000B7AFF File Offset: 0x000B5CFF
		// (set) Token: 0x060012D6 RID: 4822 RVA: 0x000B7B07 File Offset: 0x000B5D07
		public int PageIndex { get; set; }

		// Token: 0x170001CE RID: 462
		// (get) Token: 0x060012D7 RID: 4823 RVA: 0x000B7B10 File Offset: 0x000B5D10
		// (set) Token: 0x060012D8 RID: 4824 RVA: 0x000B7B18 File Offset: 0x000B5D18
		public int Id { get; set; }

		// Token: 0x170001CF RID: 463
		// (get) Token: 0x060012D9 RID: 4825 RVA: 0x000B7B21 File Offset: 0x000B5D21
		// (set) Token: 0x060012DA RID: 4826 RVA: 0x000B7B29 File Offset: 0x000B5D29
		public FurnitureSet FurnitureSet { get; set; }

		// Token: 0x170001D0 RID: 464
		// (get) Token: 0x060012DB RID: 4827 RVA: 0x000B7B32 File Offset: 0x000B5D32
		Project IInventory.Project
		{
			get
			{
				return base.Project;
			}
		}

		// Token: 0x170001D1 RID: 465
		// (get) Token: 0x060012DC RID: 4828 RVA: 0x000B7B3A File Offset: 0x000B5D3A
		// (set) Token: 0x060012DD RID: 4829 RVA: 0x000B7B3D File Offset: 0x000B5D3D
		public int ActiveSlotIndex
		{
			get
			{
				return -1;
			}
			set
			{
			}
		}

		// Token: 0x170001D2 RID: 466
		// (get) Token: 0x060012DE RID: 4830 RVA: 0x000B7B3F File Offset: 0x000B5D3F
		public int SlotsCount
		{
			get
			{
				return this.m_slots.Count;
			}
		}

		// Token: 0x170001D3 RID: 467
		// (get) Token: 0x060012DF RID: 4831 RVA: 0x000B7B4C File Offset: 0x000B5D4C
		// (set) Token: 0x060012E0 RID: 4832 RVA: 0x000B7B54 File Offset: 0x000B5D54
		public int VisibleSlotsCount
		{
			get
			{
				return this.SlotsCount;
			}
			set
			{
			}
		}

		// Token: 0x060012E1 RID: 4833 RVA: 0x000B7B58 File Offset: 0x000B5D58
		public void FillSlots()
		{
			this.m_subsystemFurnitureBlockBehavior.GarbageCollectDesigns();
			this.m_slots.Clear();
			for (int i = 0; i < 65535; i++)
			{
				FurnitureDesign design = this.m_subsystemFurnitureBlockBehavior.GetDesign(i);
				if (design != null)
				{
					int num = (from f in design.ListChain()
					select f.Index).Min();
					if (design.Index == num)
					{
						int data = FurnitureBlock.SetDesignIndex(0, i, design.ShadowStrengthFactor, design.IsLightEmitter);
						int item = Terrain.MakeBlockValue(227, 0, data);
						this.m_slots.Add(item);
					}
				}
			}
		}

		// Token: 0x060012E2 RID: 4834 RVA: 0x000B7C06 File Offset: 0x000B5E06
		public virtual void OnSlotChange(int slotIndex)
		{
			SubsystemInventories.pushSyncItem(this, slotIndex);
		}

		// Token: 0x060012E3 RID: 4835 RVA: 0x000B7C0F File Offset: 0x000B5E0F
		public virtual void SetSlotValue(int slotIndex, object obj)
		{
		}

		// Token: 0x060012E4 RID: 4836 RVA: 0x000B7C11 File Offset: 0x000B5E11
		public void ClearSlots()
		{
			this.m_slots.Clear();
		}

		// Token: 0x060012E5 RID: 4837 RVA: 0x000B7C20 File Offset: 0x000B5E20
		public override void Load(ValuesDictionary valuesDictionary, IdToEntityMap idToEntityMap)
		{
			this.Id = valuesDictionary.GetValue<int>("Id", -1);
			SubsystemInventories subInventory = base.Project.FindSubsystem<SubsystemInventories>();
			if (this.Id == -1)
			{
				this.Id = subInventory.ProduceInventoryId(this);
			}
			else
			{
				this.Id = subInventory.RegisterInventory(this);
			}
			this.m_subsystemFurnitureBlockBehavior = base.Project.FindSubsystem<SubsystemFurnitureBlockBehavior>(true);
			string furnitureSetName = valuesDictionary.GetValue<string>("FurnitureSet");
			this.FurnitureSet = this.m_subsystemFurnitureBlockBehavior.FurnitureSets.FirstOrDefault((FurnitureSet f) => f.Name == furnitureSetName);
		}

		// Token: 0x060012E6 RID: 4838 RVA: 0x000B7CC0 File Offset: 0x000B5EC0
		public override void Save(ValuesDictionary valuesDictionary, EntityToIdMap entityToIdMap)
		{
			valuesDictionary.SetValue<string>("FurnitureSet", (this.FurnitureSet != null) ? this.FurnitureSet.Name : string.Empty);
			valuesDictionary.SetValue<int>("Id", this.Id);
		}

		// Token: 0x060012E7 RID: 4839 RVA: 0x000B7CF8 File Offset: 0x000B5EF8
		public int GetSlotValue(int slotIndex)
		{
			if (slotIndex >= 0 && slotIndex < this.m_slots.Count)
			{
				return this.m_slots[slotIndex];
			}
			return 0;
		}

		// Token: 0x060012E8 RID: 4840 RVA: 0x000B7D1A File Offset: 0x000B5F1A
		public int GetSlotCount(int slotIndex)
		{
			if (slotIndex < 0 || slotIndex >= this.m_slots.Count)
			{
				return 0;
			}
			if (this.m_slots[slotIndex] == 0)
			{
				return 0;
			}
			return 9999;
		}

		// Token: 0x060012E9 RID: 4841 RVA: 0x000B7D45 File Offset: 0x000B5F45
		public int GetSlotCapacity(int slotIndex, int value)
		{
			return 99980001;
		}

		// Token: 0x060012EA RID: 4842 RVA: 0x000B7D4C File Offset: 0x000B5F4C
		public int GetSlotProcessCapacity(int slotIndex, int value)
		{
			int slotCount = this.GetSlotCount(slotIndex);
			int slotValue = this.GetSlotValue(slotIndex);
			if (slotCount > 0 && slotValue != 0)
			{
				SubsystemBlockBehavior[] blockBehaviors = base.Project.FindSubsystem<SubsystemBlockBehaviors>(true).GetBlockBehaviors(Terrain.ExtractContents(slotValue), null, null);
				for (int i = 0; i < blockBehaviors.Length; i++)
				{
					int processInventoryItemCapacity = blockBehaviors[i].GetProcessInventoryItemCapacity(this, slotIndex, value);
					if (processInventoryItemCapacity > 0)
					{
						return processInventoryItemCapacity;
					}
				}
			}
			return 9999;
		}

		// Token: 0x060012EB RID: 4843 RVA: 0x000B7DBF File Offset: 0x000B5FBF
		public void AddSlotItems(int slotIndex, int value, int count)
		{
		}

		// Token: 0x060012EC RID: 4844 RVA: 0x000B7DC4 File Offset: 0x000B5FC4
		public virtual void ProcessSlotItems(IInventory sourceInventory, int sourceSlotIndex, int slotIndex, int value, int count, int processCount, out int processedValue, out int processedCount)
		{
			int slotCount = this.GetSlotCount(slotIndex);
			int slotValue = this.GetSlotValue(slotIndex);
			if (slotCount > 0 && slotValue != 0)
			{
				SubsystemBlockBehavior[] blockBehaviors = base.Project.FindSubsystem<SubsystemBlockBehaviors>(true).GetBlockBehaviors(Terrain.ExtractContents(slotValue), null, null);
				foreach (SubsystemBlockBehavior subsystemBlockBehavior in blockBehaviors)
				{
					int processInventoryItemCapacity = subsystemBlockBehavior.GetProcessInventoryItemCapacity(this, slotIndex, value);
					if (processInventoryItemCapacity > 0)
					{
						subsystemBlockBehavior.ProcessInventoryItem(this, slotIndex, value, count, MathUtils.Min(processInventoryItemCapacity, processCount), out processedValue, out processedCount);
						return;
					}
				}
			}
			processedValue = 0;
			processedCount = 0;
		}

		// Token: 0x060012ED RID: 4845 RVA: 0x000B7E5C File Offset: 0x000B605C
		public int RemoveSlotItems(int slotIndex, int count)
		{
			return 1;
		}

		// Token: 0x060012EE RID: 4846 RVA: 0x000B7E5F File Offset: 0x000B605F
		public void DropAllItems(Vector3 position)
		{
		}

		// Token: 0x060012EF RID: 4847 RVA: 0x000B7E61 File Offset: 0x000B6061
		public bool AddNetSlotItems(int slotIndex, int value, int count)
		{
			return false;
		}

		// Token: 0x060012F0 RID: 4848 RVA: 0x000B7E64 File Offset: 0x000B6064
		public int RemoveNetSlotItems(int slotIndex, int count)
		{
			return 0;
		}

		// Token: 0x060012F1 RID: 4849 RVA: 0x000B7E67 File Offset: 0x000B6067
		public void DropSlotItems(int slotIndex, Vector3 position, Vector3 velocity)
		{
		}

		// Token: 0x060012F2 RID: 4850 RVA: 0x000B7E69 File Offset: 0x000B6069
		public void DropNetSlotItems(int slotIndex, Vector3 position, Vector3 velocity)
		{
		}

		// Token: 0x060012F3 RID: 4851 RVA: 0x000B7E6B File Offset: 0x000B606B
		public void DropNetAllItems(Vector3 position)
		{
		}

		// Token: 0x04000BF9 RID: 3065
		public SubsystemFurnitureBlockBehavior m_subsystemFurnitureBlockBehavior;

		// Token: 0x04000BFA RID: 3066
		public List<int> m_slots = new List<int>();

		// Token: 0x04000BFB RID: 3067
		public const int m_largeNumber = 9999;

		// Token: 0x04000BFC RID: 3068
		public const int maxDesign = 65535;
	}
}
