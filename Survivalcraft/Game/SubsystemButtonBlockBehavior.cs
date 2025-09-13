using System;
using Game.NetWork;
using Game.NetWork.Packages;

namespace Game
{
	// Token: 0x02000173 RID: 371
	public class SubsystemButtonBlockBehavior : SubsystemBlockBehavior
	{
		// Token: 0x1700003C RID: 60
		// (get) Token: 0x06000811 RID: 2065 RVA: 0x00031109 File Offset: 0x0002F309
		public override int[] HandledBlocks
		{
			get
			{
				return new int[]
				{
					142
				};
			}
		}

		// Token: 0x06000812 RID: 2066 RVA: 0x0003111C File Offset: 0x0002F31C
		public override bool OnEditInventoryItem(IInventory inventory, int slotIndex, ComponentPlayer componentPlayer)
		{
			int value = inventory.GetSlotValue(slotIndex);
			int count = inventory.GetSlotCount(slotIndex);
			int data = Terrain.ExtractData(value);
			int voltageLevel = ButtonBlock.GetVoltageLevel(data);
			DialogsManager.ShowDialog(componentPlayer.GuiWidget, new EditVoltageLevelDialog(voltageLevel, delegate(int newVoltageLevel)
			{
				int data2 = ButtonBlock.SetVoltageLevel(data, newVoltageLevel);
				int num = Terrain.ReplaceData(value, data2);
				if (num != value)
				{
					EditableBlockPackage p = new EditableBlockPackage(EditableItemType.Button, default(CellFace), true, inventory.Id, slotIndex, newVoltageLevel);
					CommonLib.Net.QueuePackage(p);
					if (CommonLib.WorkType != WorkType.Client)
					{
						p.Handle(ProjectNet.project, CommonLib.Net, false);
					}
				}
			}));
			return true;
		}

		// Token: 0x06000813 RID: 2067 RVA: 0x000311A4 File Offset: 0x0002F3A4
		public override bool OnEditBlock(int x, int y, int z, int value, ComponentPlayer componentPlayer)
		{
			int data = Terrain.ExtractData(value);
			int voltageLevel = ButtonBlock.GetVoltageLevel(data);
			DialogsManager.ShowDialog(componentPlayer.GuiWidget, new EditVoltageLevelDialog(voltageLevel, delegate(int newVoltageLevel)
			{
				int num = ButtonBlock.SetVoltageLevel(data, newVoltageLevel);
				if (num != data)
				{
					int face = 4;
					CellFace cell = new CellFace(x, y, z, face);
					EditableBlockPackage p = new EditableBlockPackage(EditableItemType.Button, cell, false, 0, 0, newVoltageLevel);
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
