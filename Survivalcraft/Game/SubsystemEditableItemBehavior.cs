using System;
using System.Collections.Generic;
using Engine;
using Engine.Serialization;
using Game.NetWork;
using Game.NetWork.Packages;
using TemplatesDatabase;

namespace Game
{
	// Token: 0x020001C7 RID: 455
	public abstract class SubsystemEditableItemBehavior<T> : SubsystemBlockBehavior where T : IEditableItemData, new()
	{
		// Token: 0x06000D09 RID: 3337 RVA: 0x0008182A File Offset: 0x0007FA2A
		public SubsystemEditableItemBehavior(int contents)
		{
			this.m_contents = contents;
		}

		// Token: 0x06000D0A RID: 3338 RVA: 0x00081850 File Offset: 0x0007FA50
		public T GetBlockData(Point3 point)
		{
			T value;
			this.m_blocksData.TryGetValue(point, out value);
			return value;
		}

		// Token: 0x06000D0B RID: 3339 RVA: 0x0008186D File Offset: 0x0007FA6D
		public void SetBlockData(Point3 point, T t)
		{
			if (t != null)
			{
				this.m_blocksData[point] = t;
				return;
			}
			this.m_blocksData.Remove(point);
		}

		// Token: 0x06000D0C RID: 3340 RVA: 0x00081894 File Offset: 0x0007FA94
		public T GetItemData(int id)
		{
			T value;
			this.m_itemsData.TryGetValue(id, out value);
			return value;
		}

		// Token: 0x06000D0D RID: 3341 RVA: 0x000818B4 File Offset: 0x0007FAB4
		public int StoreItemDataAtUniqueId(T t)
		{
			int num = this.FindFreeItemId();
			this.m_itemsData[num] = t;
			return num;
		}

		// Token: 0x06000D0E RID: 3342 RVA: 0x000818D8 File Offset: 0x0007FAD8
		public override void OnBlockPlaced(ComponentMiner miner, int x, int y, int z, ref BlockPlacementData placementData, int value)
		{
			int id = Terrain.ExtractData(value);
			T itemData = this.GetItemData(id);
			if (itemData != null)
			{
				this.m_blocksData[new Point3(x, y, z)] = (T)((object)itemData.Copy());
			}
		}

		// Token: 0x06000D0F RID: 3343 RVA: 0x00081924 File Offset: 0x0007FB24
		public override void OnItemHarvested(int x, int y, int z, int blockValue, ref BlockDropValue dropValue, ref int newBlockValue)
		{
			T blockData = this.GetBlockData(new Point3(x, y, z));
			if (blockData != null)
			{
				int num = this.FindFreeItemId();
				this.m_itemsData.Add(num, (T)((object)blockData.Copy()));
				dropValue.Value = Terrain.ReplaceData(dropValue.Value, num);
				if (CommonLib.WorkType != WorkType.Client)
				{
					MemoryBankData memory = blockData as MemoryBankData;
					if (memory != null)
					{
						CommonLib.Net.QueuePackage(new EditableBlockPackage(num, memory));
					}
					TruthTableData truthTableData = blockData as TruthTableData;
					if (truthTableData != null)
					{
						CommonLib.Net.QueuePackage(new EditableBlockPackage(num, truthTableData));
					}
				}
			}
		}

		// Token: 0x06000D10 RID: 3344 RVA: 0x000819CC File Offset: 0x0007FBCC
		public override void OnBlockRemoved(int value, int newValue, int x, int y, int z)
		{
			this.m_blocksData.Remove(new Point3(x, y, z));
		}

		// Token: 0x06000D11 RID: 3345 RVA: 0x000819E4 File Offset: 0x0007FBE4
		public override void Load(ValuesDictionary valuesDictionary)
		{
			base.Load(valuesDictionary);
			this.m_subsystemItemsScanner = base.Project.FindSubsystem<SubsystemItemsScanner>(true);
			foreach (KeyValuePair<string, object> item in valuesDictionary.GetValue<ValuesDictionary>("Blocks"))
			{
				Point3 key = HumanReadableConverter.ConvertFromString<Point3>(item.Key);
				T value = Activator.CreateInstance<T>();
				ref T ptr = ref value;
				if (default(T) == null)
				{
					T t = value;
					ptr = ref t;
				}
				ptr.LoadString((string)item.Value);
				this.m_blocksData[key] = value;
			}
			foreach (KeyValuePair<string, object> item2 in valuesDictionary.GetValue<ValuesDictionary>("Items"))
			{
				int key2 = HumanReadableConverter.ConvertFromString<int>(item2.Key);
				T value2 = Activator.CreateInstance<T>();
				ref T ptr2 = ref value2;
				if (default(T) == null)
				{
					T t = value2;
					ptr2 = ref t;
				}
				ptr2.LoadString((string)item2.Value);
				this.m_itemsData[key2] = value2;
			}
			this.m_subsystemItemsScanner.ItemsScanned += this.GarbageCollectItems;
		}

		// Token: 0x06000D12 RID: 3346 RVA: 0x00081B4C File Offset: 0x0007FD4C
		public override void Save(ValuesDictionary valuesDictionary)
		{
			base.Save(valuesDictionary);
			ValuesDictionary valuesDictionary2 = new ValuesDictionary();
			valuesDictionary.SetValue<ValuesDictionary>("Blocks", valuesDictionary2);
			foreach (KeyValuePair<Point3, T> blocksDatum in this.m_blocksData)
			{
				ValuesDictionary valuesDictionary4 = valuesDictionary2;
				string key = HumanReadableConverter.ConvertToString(blocksDatum.Key);
				T value = blocksDatum.Value;
				valuesDictionary4.SetValue<string>(key, value.SaveString());
			}
			ValuesDictionary valuesDictionary3 = new ValuesDictionary();
			valuesDictionary.SetValue<ValuesDictionary>("Items", valuesDictionary3);
			foreach (KeyValuePair<int, T> itemsDatum in this.m_itemsData)
			{
				ValuesDictionary valuesDictionary5 = valuesDictionary3;
				string key2 = HumanReadableConverter.ConvertToString(itemsDatum.Key);
				T value = itemsDatum.Value;
				valuesDictionary5.SetValue<string>(key2, value.SaveString());
			}
		}

		// Token: 0x06000D13 RID: 3347 RVA: 0x00081C5C File Offset: 0x0007FE5C
		public int FindFreeItemId()
		{
			for (int i = 1; i < 1000; i++)
			{
				if (!this.m_itemsData.ContainsKey(i))
				{
					return i;
				}
			}
			return 0;
		}

		// Token: 0x06000D14 RID: 3348 RVA: 0x00081C8C File Offset: 0x0007FE8C
		public void GarbageCollectItems(ReadOnlyList<ScannedItemData> allExistingItems)
		{
			HashSet<int> hashSet = new HashSet<int>();
			foreach (ScannedItemData item in allExistingItems)
			{
				if (Terrain.ExtractContents(item.Value) == this.m_contents)
				{
					hashSet.Add(Terrain.ExtractData(item.Value));
				}
			}
			List<int> list = new List<int>();
			foreach (KeyValuePair<int, T> itemsDatum in this.m_itemsData)
			{
				if (!hashSet.Contains(itemsDatum.Key))
				{
					list.Add(itemsDatum.Key);
				}
			}
			foreach (int item2 in list)
			{
				this.m_itemsData.Remove(item2);
			}
		}

		// Token: 0x040007BF RID: 1983
		public SubsystemItemsScanner m_subsystemItemsScanner;

		// Token: 0x040007C0 RID: 1984
		public int m_contents;

		// Token: 0x040007C1 RID: 1985
		public Dictionary<int, T> m_itemsData = new Dictionary<int, T>();

		// Token: 0x040007C2 RID: 1986
		public Dictionary<Point3, T> m_blocksData = new Dictionary<Point3, T>();
	}
}
