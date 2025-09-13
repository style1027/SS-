using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Engine;
using GameEntitySystem;
using TemplatesDatabase;

namespace Game
{
	// Token: 0x02000221 RID: 545
	public class ComponentCreativeInventory : Component, IInventory
	{
		// Token: 0x17000180 RID: 384
		// (get) Token: 0x060011A4 RID: 4516 RVA: 0x000AEAB6 File Offset: 0x000ACCB6
		// (set) Token: 0x060011A5 RID: 4517 RVA: 0x000AEABE File Offset: 0x000ACCBE
		public int Id { get; private set; }

		// Token: 0x17000181 RID: 385
		// (get) Token: 0x060011A6 RID: 4518 RVA: 0x000AEAC7 File Offset: 0x000ACCC7
		// (set) Token: 0x060011A7 RID: 4519 RVA: 0x000AEACF File Offset: 0x000ACCCF
		public int OpenSlotsCount { get; set; }

		// Token: 0x17000182 RID: 386
		// (get) Token: 0x060011A8 RID: 4520 RVA: 0x000AEAD8 File Offset: 0x000ACCD8
		// (set) Token: 0x060011A9 RID: 4521 RVA: 0x000AEAE0 File Offset: 0x000ACCE0
		public int CategoryIndex { get; set; }

		// Token: 0x17000183 RID: 387
		// (get) Token: 0x060011AA RID: 4522 RVA: 0x000AEAE9 File Offset: 0x000ACCE9
		// (set) Token: 0x060011AB RID: 4523 RVA: 0x000AEAF1 File Offset: 0x000ACCF1
		public int PageIndex { get; set; }

		// Token: 0x17000184 RID: 388
		// (get) Token: 0x060011AC RID: 4524 RVA: 0x000AEAFA File Offset: 0x000ACCFA
		// (set) Token: 0x060011AD RID: 4525 RVA: 0x000AEB02 File Offset: 0x000ACD02
		public int ActiveSlotIndex
		{
			get
			{
				return this.m_activeSlotIndex;
			}
			set
			{
				this.m_activeSlotIndex = MathUtils.Clamp(value, 0, this.VisibleSlotsCount - 1);
			}
		}

		// Token: 0x17000185 RID: 389
		// (get) Token: 0x060011AE RID: 4526 RVA: 0x000AEB19 File Offset: 0x000ACD19
		public int SlotsCount
		{
			get
			{
				return this.m_slots.Count;
			}
		}

		// Token: 0x060011AF RID: 4527 RVA: 0x000AEB26 File Offset: 0x000ACD26
		public void DropAllItems(Vector3 position)
		{
		}

		// Token: 0x17000186 RID: 390
		// (get) Token: 0x060011B0 RID: 4528 RVA: 0x000AEB28 File Offset: 0x000ACD28
		// (set) Token: 0x060011B1 RID: 4529 RVA: 0x000AEB30 File Offset: 0x000ACD30
		public int VisibleSlotsCount
		{
			get
			{
				return this.m_visibleSlotsCount;
			}
			set
			{
				value = MathUtils.Clamp(value, 0, 10);
				if (value == this.m_visibleSlotsCount)
				{
					return;
				}
				this.m_visibleSlotsCount = value;
				this.ActiveSlotIndex = this.ActiveSlotIndex;
				ComponentFrame componentFrame = base.Entity.FindComponent<ComponentFrame>();
				if (componentFrame != null)
				{
					Vector3 position = componentFrame.Position + new Vector3(0f, 0.5f, 0f);
					Vector3 velocity = 1f * componentFrame.Rotation.GetForwardVector();
					for (int i = this.m_visibleSlotsCount; i < 10; i++)
					{
						this.DropSlotItems(i, position, velocity);
					}
				}
			}
		}

		// Token: 0x060011B2 RID: 4530 RVA: 0x000AEBD0 File Offset: 0x000ACDD0
		public virtual void SetSlotValue(int slotIndex, object obj)
		{
			ComponentInventoryBase.Slot slot = (ComponentInventoryBase.Slot)obj;
			this.m_slots[slotIndex] = slot.Value;
		}

		// Token: 0x060011B3 RID: 4531 RVA: 0x000AEBF6 File Offset: 0x000ACDF6
		public virtual void OnSlotChange(int slotIndex)
		{
			SubsystemInventories.pushSyncItem(this, slotIndex);
		}

		// Token: 0x060011B4 RID: 4532 RVA: 0x000AEC00 File Offset: 0x000ACE00
		public override void Load(ValuesDictionary valuesDictionary, IdToEntityMap idToEntityMap)
		{
			this.m_activeSlotIndex = valuesDictionary.GetValue<int>("ActiveSlotIndex");
			this.OpenSlotsCount = valuesDictionary.GetValue<int>("OpenSlotsCount");
			this.CategoryIndex = valuesDictionary.GetValue<int>("CategoryIndex");
			this.PageIndex = valuesDictionary.GetValue<int>("PageIndex");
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
			for (int i = 0; i < this.OpenSlotsCount; i++)
			{
				this.m_slots.Add(0);
			}
			if (base.Project.FindSubsystem<SubsystemGameInfo>().WorldSettings.GameMode == GameMode.Creative)
			{
				foreach (Block item in from b in BlocksManager.Blocks
				orderby b.DisplayOrder
				select b)
				{
					foreach (int creativeValue in item.GetCreativeValues())
					{
						this.m_slots.Add(creativeValue);
					}
				}
				ValuesDictionary value = valuesDictionary.GetValue<ValuesDictionary>("Slots", null);
				if (value == null)
				{
					return;
				}
				for (int j = 0; j < this.OpenSlotsCount; j++)
				{
					ValuesDictionary value2 = value.GetValue<ValuesDictionary>("Slot" + j.ToString(CultureInfo.InvariantCulture), null);
					if (value2 != null)
					{
						this.m_slots[j] = value2.GetValue<int>("Contents");
					}
				}
			}
		}

		// Token: 0x060011B5 RID: 4533 RVA: 0x000AEDD4 File Offset: 0x000ACFD4
		public override void Save(ValuesDictionary valuesDictionary, EntityToIdMap entityToIdMap)
		{
			valuesDictionary.SetValue<int>("ActiveSlotIndex", this.m_activeSlotIndex);
			valuesDictionary.SetValue<int>("CategoryIndex", this.CategoryIndex);
			valuesDictionary.SetValue<int>("PageIndex", this.PageIndex);
			valuesDictionary.SetValue<int>("Id", this.Id);
			ValuesDictionary valuesDictionary2 = new ValuesDictionary();
			valuesDictionary.SetValue<ValuesDictionary>("Slots", valuesDictionary2);
			for (int i = 0; i < this.OpenSlotsCount; i++)
			{
				if (this.m_slots[i] != 0)
				{
					ValuesDictionary valuesDictionary3 = new ValuesDictionary();
					valuesDictionary2.SetValue<ValuesDictionary>("Slot" + i.ToString(CultureInfo.InvariantCulture), valuesDictionary3);
					valuesDictionary3.SetValue<int>("Contents", this.m_slots[i]);
				}
			}
		}

		// Token: 0x060011B6 RID: 4534 RVA: 0x000AEE90 File Offset: 0x000AD090
		public int GetSlotValue(int slotIndex)
		{
			if (slotIndex >= 0 && slotIndex < this.m_slots.Count)
			{
				return this.m_slots[slotIndex];
			}
			return 0;
		}

		// Token: 0x060011B7 RID: 4535 RVA: 0x000AEEB2 File Offset: 0x000AD0B2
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

		// Token: 0x060011B8 RID: 4536 RVA: 0x000AEEE0 File Offset: 0x000AD0E0
		public int GetSlotCapacity(int slotIndex, int value)
		{
			if (slotIndex >= this.VisibleSlotsCount && slotIndex < 10)
			{
				return 0;
			}
			if (slotIndex >= 0 && slotIndex < this.OpenSlotsCount)
			{
				return 99980001;
			}
			if (BlocksManager.Blocks[Terrain.ExtractContents(value)].IsNonDuplicable)
			{
				return 9999;
			}
			return 99980001;
		}

		// Token: 0x060011B9 RID: 4537 RVA: 0x000AEF30 File Offset: 0x000AD130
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
			if (slotIndex < this.OpenSlotsCount)
			{
				return 0;
			}
			return 9999;
		}

		// Token: 0x060011BA RID: 4538 RVA: 0x000AEFAE File Offset: 0x000AD1AE
		public void AddSlotItems(int slotIndex, int value, int count)
		{
			this.AddNetSlotItems(slotIndex, value, count);
			this.OnSlotChange(slotIndex);
		}

		// Token: 0x060011BB RID: 4539 RVA: 0x000AEFC1 File Offset: 0x000AD1C1
		public bool AddNetSlotItems(int slotIndex, int value, int count)
		{
			if (slotIndex >= 0 && slotIndex < this.OpenSlotsCount && this.m_slots[slotIndex] != value)
			{
				this.m_slots[slotIndex] = value;
				return true;
			}
			return false;
		}

		// Token: 0x060011BC RID: 4540 RVA: 0x000AEFEF File Offset: 0x000AD1EF
		public int RemoveSlotItems(int slotIndex, int count)
		{
			count = this.RemoveNetSlotItems(slotIndex, count);
			this.OnSlotChange(slotIndex);
			return count;
		}

		// Token: 0x060011BD RID: 4541 RVA: 0x000AF004 File Offset: 0x000AD204
		public int RemoveNetSlotItems(int slotIndex, int count)
		{
			if (slotIndex >= 0 && slotIndex < this.OpenSlotsCount)
			{
				int num = Terrain.ExtractContents(this.m_slots[slotIndex]);
				if (BlocksManager.Blocks[num].IsNonDuplicable)
				{
					this.m_slots[slotIndex] = 0;
				}
				if (count >= 9999)
				{
					this.m_slots[slotIndex] = 0;
				}
			}
			return 1;
		}

		// Token: 0x060011BE RID: 4542 RVA: 0x000AF064 File Offset: 0x000AD264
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
			if (slotIndex >= this.OpenSlotsCount)
			{
				processedValue = 0;
				processedCount = 0;
				return;
			}
			processedValue = value;
			processedCount = count;
		}

		// Token: 0x060011BF RID: 4543 RVA: 0x000AF110 File Offset: 0x000AD310
		public void DropSlotItems(int slotIndex, Vector3 position, Vector3 velocity)
		{
		}

		// Token: 0x060011C0 RID: 4544 RVA: 0x000AF112 File Offset: 0x000AD312
		public void DropNetSlotItems(int slotIndex, Vector3 position, Vector3 velocity)
		{
		}

		// Token: 0x060011C1 RID: 4545 RVA: 0x000AF114 File Offset: 0x000AD314
		public void DropNetAllItems(Vector3 position)
		{
		}

		// Token: 0x060011C3 RID: 4547 RVA: 0x000AF131 File Offset: 0x000AD331
		Project IInventory.get_Project()
		{
			return base.Project;
		}

		// Token: 0x04000AC9 RID: 2761
		public List<int> m_slots = new List<int>();

		// Token: 0x04000ACA RID: 2762
		public int m_activeSlotIndex;

		// Token: 0x04000ACB RID: 2763
		public int m_visibleSlotsCount = 10;

		// Token: 0x04000ACC RID: 2764
		public const int m_largeNumber = 9999;
	}
}
