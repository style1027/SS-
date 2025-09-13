using System;
using Engine;
using GameEntitySystem;

namespace Game
{
	// Token: 0x020002EA RID: 746
	public interface IInventory
	{
		// Token: 0x17000333 RID: 819
		// (get) Token: 0x06001988 RID: 6536
		Project Project { get; }

		// Token: 0x17000334 RID: 820
		// (get) Token: 0x06001989 RID: 6537
		int SlotsCount { get; }

		// Token: 0x17000335 RID: 821
		// (get) Token: 0x0600198A RID: 6538
		int Id { get; }

		// Token: 0x17000336 RID: 822
		// (get) Token: 0x0600198B RID: 6539
		// (set) Token: 0x0600198C RID: 6540
		int VisibleSlotsCount { get; set; }

		// Token: 0x17000337 RID: 823
		// (get) Token: 0x0600198D RID: 6541
		// (set) Token: 0x0600198E RID: 6542
		int ActiveSlotIndex { get; set; }

		// Token: 0x0600198F RID: 6543
		void SetSlotValue(int slotIndex, object obj);

		// Token: 0x06001990 RID: 6544
		int GetSlotValue(int slotIndex);

		// Token: 0x06001991 RID: 6545
		int GetSlotCount(int slotIndex);

		// Token: 0x06001992 RID: 6546
		void OnSlotChange(int slotIndex);

		// Token: 0x06001993 RID: 6547
		int GetSlotCapacity(int slotIndex, int value);

		// Token: 0x06001994 RID: 6548
		int GetSlotProcessCapacity(int slotIndex, int value);

		// Token: 0x06001995 RID: 6549
		void AddSlotItems(int slotIndex, int value, int count);

		// Token: 0x06001996 RID: 6550
		bool AddNetSlotItems(int slotIndex, int value, int count);

		// Token: 0x06001997 RID: 6551
		void ProcessSlotItems(IInventory sourceInventory, int sourceSlotIndex, int slotIndex, int value, int count, int processCount, out int processedValue, out int processedCount);

		// Token: 0x06001998 RID: 6552
		int RemoveSlotItems(int slotIndex, int count);

		// Token: 0x06001999 RID: 6553
		int RemoveNetSlotItems(int slotIndex, int count);

		// Token: 0x0600199A RID: 6554
		void DropAllItems(Vector3 position);

		// Token: 0x0600199B RID: 6555
		void DropSlotItems(int slotIndex, Vector3 position, Vector3 velocity);
	}
}
