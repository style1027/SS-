using System;
using Engine;
using Game.NetWork;
using Game.NetWork.Packages;

namespace Game
{
	// Token: 0x020001E3 RID: 483
	public class SubsystemMemoryBankBlockBehavior : SubsystemEditableItemBehavior<MemoryBankData>
	{
		// Token: 0x170000BE RID: 190
		// (get) Token: 0x06000E3C RID: 3644 RVA: 0x0008CC8F File Offset: 0x0008AE8F
		public override int[] HandledBlocks
		{
			get
			{
				return new int[]
				{
					186
				};
			}
		}

		// Token: 0x06000E3D RID: 3645 RVA: 0x0008CC9F File Offset: 0x0008AE9F
		public SubsystemMemoryBankBlockBehavior() : base(186)
		{
		}

		// Token: 0x06000E3E RID: 3646 RVA: 0x0008CCAC File Offset: 0x0008AEAC
		public override bool OnEditInventoryItem(IInventory inventory, int slotIndex, ComponentPlayer componentPlayer)
		{
			int value = inventory.GetSlotValue(slotIndex);
			int count = inventory.GetSlotCount(slotIndex);
			int id = Terrain.ExtractData(value);
			MemoryBankData memoryBankData = base.GetItemData(id);
			memoryBankData = ((memoryBankData != null) ? ((MemoryBankData)memoryBankData.Copy()) : new MemoryBankData());
			DialogsManager.ShowDialog(componentPlayer.GuiWidget, new EditMemoryBankDialogAPI(memoryBankData, delegate()
			{
				EditableBlockPackage p = new EditableBlockPackage(default(CellFace), true, inventory.Id, slotIndex, memoryBankData);
				CommonLib.Net.QueuePackage(p);
				if (CommonLib.WorkType != WorkType.Client)
				{
					p.Handle(ProjectNet.project, CommonLib.Net, false);
				}
			}));
			return true;
		}

		// Token: 0x06000E3F RID: 3647 RVA: 0x0008CD50 File Offset: 0x0008AF50
		public override bool OnEditBlock(int x, int y, int z, int value, ComponentPlayer componentPlayer)
		{
			MemoryBankData memoryBankData = base.GetBlockData(new Point3(x, y, z)) ?? new MemoryBankData();
			DialogsManager.ShowDialog(componentPlayer.GuiWidget, new EditMemoryBankDialogAPI(memoryBankData, delegate()
			{
				int face = ((MemoryBankBlock)BlocksManager.Blocks[186]).GetFace(value);
				CellFace cell = new CellFace(x, y, z, face);
				EditableBlockPackage p = new EditableBlockPackage(cell, false, 0, 0, memoryBankData);
				CommonLib.Net.QueuePackage(p);
				if (CommonLib.WorkType != WorkType.Client)
				{
					p.Handle(ProjectNet.project, CommonLib.Net, false);
				}
			}));
			return true;
		}
	}
}
