using System;
using Game.NetWork;
using Game.NetWork.Packages;

namespace Game
{
	// Token: 0x020001AA RID: 426
	public class SubsystemAdjustableDelayGateBlockBehavior : SubsystemBlockBehavior
	{
		// Token: 0x17000063 RID: 99
		// (get) Token: 0x06000B0C RID: 2828 RVA: 0x000725D3 File Offset: 0x000707D3
		public override int[] HandledBlocks
		{
			get
			{
				return new int[]
				{
					224
				};
			}
		}

		// Token: 0x06000B0D RID: 2829 RVA: 0x000725E4 File Offset: 0x000707E4
		public override bool OnEditInventoryItem(IInventory inventory, int slotIndex, ComponentPlayer componentPlayer)
		{
			int value = inventory.GetSlotValue(slotIndex);
			int count = inventory.GetSlotCount(slotIndex);
			int data = Terrain.ExtractData(value);
			int delay = AdjustableDelayGateBlock.GetDelay(data);
			DialogsManager.ShowDialog(componentPlayer.GuiWidget, new EditAdjustableDelayGateDialog(delay, delegate(int newDelay)
			{
				int data2 = AdjustableDelayGateBlock.SetDelay(data, newDelay);
				int num = Terrain.ReplaceData(value, data2);
				if (num != value)
				{
					EditableBlockPackage p = new EditableBlockPackage(EditableItemType.AdjustableDelayGate, default(CellFace), true, inventory.Id, slotIndex, newDelay);
					CommonLib.Net.QueuePackage(p);
					if (CommonLib.WorkType != WorkType.Client)
					{
						p.Handle(ProjectNet.project, CommonLib.Net, false);
					}
				}
			}));
			return true;
		}

		// Token: 0x06000B0E RID: 2830 RVA: 0x0007266C File Offset: 0x0007086C
		public override bool OnEditBlock(int x, int y, int z, int value, ComponentPlayer componentPlayer)
		{
			int data = Terrain.ExtractData(value);
			int delay = AdjustableDelayGateBlock.GetDelay(data);
			DialogsManager.ShowDialog(componentPlayer.GuiWidget, new EditAdjustableDelayGateDialog(delay, delegate(int newDelay)
			{
				int num = AdjustableDelayGateBlock.SetDelay(data, newDelay);
				if (num != data)
				{
					int face = ((AdjustableDelayGateBlock)BlocksManager.Blocks[224]).GetFace(value);
					CellFace cell = new CellFace(x, y, z, face);
					EditableBlockPackage p = new EditableBlockPackage(EditableItemType.AdjustableDelayGate, cell, false, 0, 0, newDelay);
					CommonLib.Net.QueuePackage(p);
					if (CommonLib.WorkType != WorkType.Client)
					{
						p.Handle(ProjectNet.project, CommonLib.Net, false);
					}
				}
			}));
			return true;
		}
	}
}
