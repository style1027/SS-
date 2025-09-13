using System;
using System.Collections.Generic;
using System.Globalization;
using Engine;
using Game.NetWork;
using GameEntitySystem;
using TemplatesDatabase;

namespace Game
{
	// Token: 0x02000241 RID: 577
	public abstract class ComponentInventoryBase : Component, IInventory
	{
		// Token: 0x17000203 RID: 515
		// (get) Token: 0x060013A2 RID: 5026 RVA: 0x000BF7CB File Offset: 0x000BD9CB
		Project IInventory.Project
		{
			get
			{
				return base.Project;
			}
		}

		// Token: 0x17000204 RID: 516
		// (get) Token: 0x060013A3 RID: 5027 RVA: 0x000BF7D3 File Offset: 0x000BD9D3
		// (set) Token: 0x060013A4 RID: 5028 RVA: 0x000BF7DB File Offset: 0x000BD9DB
		public int Id { get; private set; }

		// Token: 0x17000205 RID: 517
		// (get) Token: 0x060013A5 RID: 5029 RVA: 0x000BF7E4 File Offset: 0x000BD9E4
		public virtual int SlotsCount
		{
			get
			{
				return this.m_slots.Count;
			}
		}

		// Token: 0x17000206 RID: 518
		// (get) Token: 0x060013A6 RID: 5030 RVA: 0x000BF7F1 File Offset: 0x000BD9F1
		// (set) Token: 0x060013A7 RID: 5031 RVA: 0x000BF7F9 File Offset: 0x000BD9F9
		public virtual int VisibleSlotsCount
		{
			get
			{
				return this.SlotsCount;
			}
			set
			{
			}
		}

		// Token: 0x17000207 RID: 519
		// (get) Token: 0x060013A8 RID: 5032 RVA: 0x000BF7FB File Offset: 0x000BD9FB
		// (set) Token: 0x060013A9 RID: 5033 RVA: 0x000BF7FE File Offset: 0x000BD9FE
		public virtual int ActiveSlotIndex
		{
			get
			{
				return -1;
			}
			set
			{
			}
		}

		// Token: 0x060013AA RID: 5034 RVA: 0x000BF800 File Offset: 0x000BDA00
		public static int FindAcquireSlotForItem(IInventory inventory, int value)
		{
			for (int i = 0; i < inventory.SlotsCount; i++)
			{
				if (inventory.GetSlotCount(i) > 0 && inventory.GetSlotValue(i) == value && inventory.GetSlotCount(i) < inventory.GetSlotCapacity(i, value))
				{
					return i;
				}
			}
			for (int j = 0; j < inventory.SlotsCount; j++)
			{
				if (inventory.GetSlotCount(j) == 0 && inventory.GetSlotCapacity(j, value) > 0)
				{
					return j;
				}
			}
			return -1;
		}

		// Token: 0x060013AB RID: 5035 RVA: 0x000BF870 File Offset: 0x000BDA70
		public static int AcquireItems(IInventory inventory, int value, int count)
		{
			if (CommonLib.WorkType != WorkType.Client)
			{
				while (count > 0)
				{
					int num = ComponentInventoryBase.FindAcquireSlotForItem(inventory, value);
					if (num < 0)
					{
						break;
					}
					inventory.AddSlotItems(num, value, 1);
					count--;
				}
				return count;
			}
			return 0;
		}

		// Token: 0x060013AC RID: 5036 RVA: 0x000BF8A8 File Offset: 0x000BDAA8
		public ComponentPlayer FindInteractingPlayer()
		{
			ComponentPlayer componentPlayer = base.Entity.FindComponent<ComponentPlayer>();
			if (componentPlayer == null)
			{
				ComponentBlockEntity componentBlockEntity = base.Entity.FindComponent<ComponentBlockEntity>();
				if (componentBlockEntity != null)
				{
					Vector3 position = new Vector3(componentBlockEntity.Coordinates);
					componentPlayer = base.Project.FindSubsystem<SubsystemPlayers>(true).FindNearestPlayer(position);
				}
			}
			return componentPlayer;
		}

		// Token: 0x060013AD RID: 5037 RVA: 0x000BF8F4 File Offset: 0x000BDAF4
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
			int value = valuesDictionary.GetValue<int>("SlotsCount");
			for (int i = 0; i < value; i++)
			{
				this.m_slots.Add(new ComponentInventoryBase.Slot());
			}
			ValuesDictionary value2 = valuesDictionary.GetValue<ValuesDictionary>("Slots");
			for (int j = 0; j < this.m_slots.Count; j++)
			{
				ValuesDictionary value3 = value2.GetValue<ValuesDictionary>("Slot" + j.ToString(CultureInfo.InvariantCulture), null);
				if (value3 != null)
				{
					ComponentInventoryBase.Slot slot = this.m_slots[j];
					slot.Value = value3.GetValue<int>("Contents");
					slot.Count = value3.GetValue<int>("Count");
				}
			}
		}

		// Token: 0x060013AE RID: 5038 RVA: 0x000BF9EC File Offset: 0x000BDBEC
		public override void Save(ValuesDictionary valuesDictionary, EntityToIdMap entityToIdMap)
		{
			ValuesDictionary valuesDictionary2 = new ValuesDictionary();
			valuesDictionary.SetValue<ValuesDictionary>("Slots", valuesDictionary2);
			valuesDictionary.SetValue<int>("Id", this.Id);
			for (int i = 0; i < this.m_slots.Count; i++)
			{
				ComponentInventoryBase.Slot slot = this.m_slots[i];
				if (slot.Count > 0)
				{
					ValuesDictionary valuesDictionary3 = new ValuesDictionary();
					valuesDictionary2.SetValue<ValuesDictionary>("Slot" + i.ToString(CultureInfo.InvariantCulture), valuesDictionary3);
					valuesDictionary3.SetValue<int>("Contents", slot.Value);
					valuesDictionary3.SetValue<int>("Count", slot.Count);
				}
			}
		}

		// Token: 0x060013AF RID: 5039 RVA: 0x000BFA8D File Offset: 0x000BDC8D
		public virtual int GetSlotValue(int slotIndex)
		{
			if (slotIndex < 0 || slotIndex >= this.m_slots.Count)
			{
				return 0;
			}
			if (this.m_slots[slotIndex].Count <= 0)
			{
				return 0;
			}
			return this.m_slots[slotIndex].Value;
		}

		// Token: 0x060013B0 RID: 5040 RVA: 0x000BFACA File Offset: 0x000BDCCA
		public virtual int GetSlotCount(int slotIndex)
		{
			if (slotIndex >= 0 && slotIndex < this.m_slots.Count)
			{
				return this.m_slots[slotIndex].Count;
			}
			return 0;
		}

		// Token: 0x060013B1 RID: 5041 RVA: 0x000BFAF1 File Offset: 0x000BDCF1
		public virtual int GetSlotCapacity(int slotIndex, int value)
		{
			if (slotIndex >= 0 && slotIndex < this.m_slots.Count)
			{
				return BlocksManager.Blocks[Terrain.ExtractContents(value)].GetMaxStacking(value);
			}
			return 0;
		}

		// Token: 0x060013B2 RID: 5042 RVA: 0x000BFB1C File Offset: 0x000BDD1C
		public virtual int GetSlotProcessCapacity(int slotIndex, int value)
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
			return 0;
		}

		// Token: 0x060013B3 RID: 5043 RVA: 0x000BFB8C File Offset: 0x000BDD8C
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
			processedValue = value;
			processedCount = count;
		}

		// Token: 0x060013B4 RID: 5044 RVA: 0x000BFC28 File Offset: 0x000BDE28
		public virtual void SetSlotValue(int slotIndex, object obj)
		{
			ComponentInventoryBase.Slot slot = (ComponentInventoryBase.Slot)obj;
			this.m_slots[slotIndex].Count = slot.Count;
			this.m_slots[slotIndex].Value = slot.Value;
			this.OnSlotChange(slotIndex);
		}

		// Token: 0x060013B5 RID: 5045 RVA: 0x000BFC71 File Offset: 0x000BDE71
		public virtual void AddSlotItems(int slotIndex, int value, int count)
		{
			this.AddNetSlotItems(slotIndex, value, count);
			this.OnSlotChange(slotIndex);
		}

		// Token: 0x060013B6 RID: 5046 RVA: 0x000BFC84 File Offset: 0x000BDE84
		public virtual int RemoveSlotItems(int slotIndex, int count)
		{
			count = this.RemoveNetSlotItems(slotIndex, count);
			this.OnSlotChange(slotIndex);
			return count;
		}

		// Token: 0x060013B7 RID: 5047 RVA: 0x000BFC98 File Offset: 0x000BDE98
		public virtual void OnSlotChange(int slotIndex)
		{
			if (CommonLib.WorkType == WorkType.Server)
			{
				SubsystemInventories.pushSyncItem(this, slotIndex);
			}
		}

		// Token: 0x060013B8 RID: 5048 RVA: 0x000BFCAC File Offset: 0x000BDEAC
		public virtual bool AddNetSlotItems(int slotIndex, int value, int count)
		{
			if (count <= 0 || slotIndex < 0 || slotIndex >= this.m_slots.Count)
			{
				return false;
			}
			ComponentInventoryBase.Slot slot = this.m_slots[slotIndex];
			if ((this.GetSlotCount(slotIndex) != 0 && this.GetSlotValue(slotIndex) != value) || this.GetSlotCount(slotIndex) + count > this.GetSlotCapacity(slotIndex, value))
			{
				return false;
			}
			slot.Value = value;
			slot.Count += count;
			return true;
		}

		// Token: 0x060013B9 RID: 5049 RVA: 0x000BFD1C File Offset: 0x000BDF1C
		public virtual int RemoveNetSlotItems(int slotIndex, int count)
		{
			if (slotIndex >= 0 && slotIndex < this.m_slots.Count)
			{
				ComponentInventoryBase.Slot slot = this.m_slots[slotIndex];
				count = MathUtils.Min(count, this.GetSlotCount(slotIndex));
				slot.Count -= count;
				if (slot.Count == 0)
				{
					slot.Value = 0;
				}
				return count;
			}
			return 0;
		}

		// Token: 0x060013BA RID: 5050 RVA: 0x000BFD78 File Offset: 0x000BDF78
		public virtual void DropAllItems(Vector3 position)
		{
			for (int i = 0; i < this.SlotsCount; i++)
			{
				this.DropSlotItems(i, position, this.m_random.Float(5f, 10f) * Vector3.Normalize(new Vector3(this.m_random.Float(-1f, 1f), this.m_random.Float(1f, 2f), this.m_random.Float(-1f, 1f))));
			}
		}

		// Token: 0x060013BB RID: 5051 RVA: 0x000BFE04 File Offset: 0x000BE004
		public virtual void DropSlotItems(int slotIndex, Vector3 position, Vector3 velocity)
		{
			int slotCount = this.GetSlotCount(slotIndex);
			if (slotCount > 0)
			{
				int slotValue = this.GetSlotValue(slotIndex);
				int num = this.RemoveSlotItems(slotIndex, slotCount);
				if (num > 0)
				{
					base.Project.FindSubsystem<SubsystemPickables>(true).AddPickable(slotValue, num, position, new Vector3?(velocity), null);
				}
			}
		}

		// Token: 0x04000CB8 RID: 3256
		public List<ComponentInventoryBase.Slot> m_slots = new List<ComponentInventoryBase.Slot>();

		// Token: 0x04000CB9 RID: 3257
		public Game.Random m_random = new Game.Random();

		// Token: 0x02000623 RID: 1571
		public sealed class Slot
		{
			// Token: 0x170007DE RID: 2014
			// (get) Token: 0x06002E9C RID: 11932 RVA: 0x0016241B File Offset: 0x0016061B
			// (set) Token: 0x06002E9D RID: 11933 RVA: 0x00162428 File Offset: 0x00160628
			public int Value
			{
				get
				{
					return this.EncodeValue.Get();
				}
				set
				{
					this.EncodeValue.Set(value);
				}
			}

			// Token: 0x170007DF RID: 2015
			// (get) Token: 0x06002E9E RID: 11934 RVA: 0x00162436 File Offset: 0x00160636
			// (set) Token: 0x06002E9F RID: 11935 RVA: 0x00162443 File Offset: 0x00160643
			public int Count
			{
				get
				{
					return this.EncodeCount.Get();
				}
				set
				{
					this.EncodeCount.Set(value);
				}
			}

			// Token: 0x040020AD RID: 8365
			private SafeInt EncodeValue = new SafeInt();

			// Token: 0x040020AE RID: 8366
			private SafeInt EncodeCount = new SafeInt();
		}
	}
}
