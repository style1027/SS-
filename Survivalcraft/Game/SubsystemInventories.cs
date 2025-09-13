using System;
using System.Collections.Generic;
using Game.NetWork;
using Game.NetWork.Packages;
using GameEntitySystem;

namespace Game
{
	// Token: 0x02000186 RID: 390
	public class SubsystemInventories : Subsystem
	{
		// Token: 0x060009C3 RID: 2499 RVA: 0x00063B54 File Offset: 0x00061D54
		public int ProduceInventoryId(IInventory inventory)
		{
			for (int i = 1; i < 2147483647; i++)
			{
				if (!this.inventories.ContainsKey(i))
				{
					this.inventories.Add(i, inventory);
					return i;
				}
			}
			throw new Exception("新增Inventory失败");
		}

		// Token: 0x060009C4 RID: 2500 RVA: 0x00063B98 File Offset: 0x00061D98
		public int RegisterInventory(IInventory inventory)
		{
			if (!this.inventories.ContainsKey(inventory.Id))
			{
				this.inventories.Add(inventory.Id, inventory);
				return inventory.Id;
			}
			if (CommonLib.WorkType == WorkType.Client)
			{
				this.inventories[inventory.Id] = inventory;
				return inventory.Id;
			}
			return this.ProduceInventoryId(inventory);
		}

		// Token: 0x060009C5 RID: 2501 RVA: 0x00063BFC File Offset: 0x00061DFC
		public bool FindInventoryById(int id, Action<IInventory> action = null)
		{
			IInventory inventory;
			if (this.inventories.TryGetValue(id, out inventory))
			{
				if (action != null)
				{
					action(inventory);
				}
				return true;
			}
			return false;
		}

		// Token: 0x060009C6 RID: 2502 RVA: 0x00063C28 File Offset: 0x00061E28
		public IInventory GetInventoryById(int id)
		{
			IInventory inventory;
			if (this.inventories.TryGetValue(id, out inventory))
			{
				return inventory;
			}
			return null;
		}

		// Token: 0x060009C7 RID: 2503 RVA: 0x00063C48 File Offset: 0x00061E48
		public static void pushSyncItem(IInventory inventory, int slotIndex)
		{
			List<int> list;
			if (!SubsystemInventories.syncItems.TryGetValue(inventory, out list))
			{
				list = new List<int>();
				SubsystemInventories.syncItems.Add(inventory, list);
			}
			if (!list.Contains(slotIndex))
			{
				list.Add(slotIndex);
			}
		}

		// Token: 0x060009C8 RID: 2504 RVA: 0x00063C86 File Offset: 0x00061E86
		public static void flushSyncItems()
		{
			if (SubsystemInventories.syncItems.Count > 0)
			{
				if (CommonLib.WorkType == WorkType.Server)
				{
					CommonLib.Net.QueuePackage(new ComponentInventoryPackage(SubsystemInventories.syncItems));
				}
				SubsystemInventories.syncItems.Clear();
			}
		}

		// Token: 0x060009C9 RID: 2505 RVA: 0x00063CBC File Offset: 0x00061EBC
		public override void OnEntityRemoved(Entity entity)
		{
			foreach (IInventory i in entity.FindComponents<IInventory>())
			{
				this.inventories.Remove(i.Id);
			}
		}

		// Token: 0x040005C9 RID: 1481
		private static Dictionary<IInventory, List<int>> syncItems = new Dictionary<IInventory, List<int>>();

		// Token: 0x040005CA RID: 1482
		private Dictionary<int, IInventory> inventories = new Dictionary<int, IInventory>();
	}
}
