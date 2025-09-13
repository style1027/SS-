using System;
using Game.NetWork;
using Game.NetWork.Packages;

namespace Game
{
	// Token: 0x020001AF RID: 431
	public class SubsystemBatteryBlockBehavior : SubsystemBlockBehavior
	{
		// Token: 0x1700006E RID: 110
		// (get) Token: 0x06000B41 RID: 2881 RVA: 0x00073FCD File Offset: 0x000721CD
		public override int[] HandledBlocks
		{
			get
			{
				return new int[]
				{
					138
				};
			}
		}

		// Token: 0x06000B42 RID: 2882 RVA: 0x00073FE0 File Offset: 0x000721E0
		public override bool OnEditInventoryItem(IInventory inventory, int slotIndex, ComponentPlayer componentPlayer)
		{
			int value = inventory.GetSlotValue(slotIndex);
			int count = inventory.GetSlotCount(slotIndex);
			int data = Terrain.ExtractData(value);
			int voltageLevel = BatteryBlock.GetVoltageLevel(data);
			DialogsManager.ShowDialog(componentPlayer.GuiWidget, new EditBatteryDialog(voltageLevel, delegate(int newVoltageLevel)
			{
				int data2 = BatteryBlock.SetVoltageLevel(data, newVoltageLevel);
				int num = Terrain.ReplaceData(value, data2);
				if (num != value)
				{
					EditableBlockPackage p = new EditableBlockPackage(EditableItemType.Battery, default(CellFace), true, inventory.Id, slotIndex, newVoltageLevel);
					CommonLib.Net.QueuePackage(p);
					if (CommonLib.WorkType != WorkType.Client)
					{
						p.Handle(ProjectNet.project, CommonLib.Net, false);
					}
				}
			}));
			return true;
		}

		// Token: 0x06000B43 RID: 2883 RVA: 0x00074068 File Offset: 0x00072268
		public override bool OnEditBlock(int x, int y, int z, int value, ComponentPlayer componentPlayer)
		{
			int data = Terrain.ExtractData(value);
			int voltageLevel = BatteryBlock.GetVoltageLevel(data);
			DialogsManager.ShowDialog(componentPlayer.GuiWidget, new EditBatteryDialog(voltageLevel, delegate(int newVoltageLevel)
			{
				int num = BatteryBlock.SetVoltageLevel(data, newVoltageLevel);
				if (num != data)
				{
					int face = 4;
					CellFace cell = new CellFace(x, y, z, face);
					EditableBlockPackage p = new EditableBlockPackage(EditableItemType.Battery, cell, false, 0, 0, newVoltageLevel);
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
