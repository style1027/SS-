using System;
using Game.NetWork;
using Game.NetWork.Packages;

namespace Game
{
	// Token: 0x02000178 RID: 376
	public class SubsystemSwitchBlockBehavior : SubsystemBlockBehavior
	{
		// Token: 0x17000044 RID: 68
		// (get) Token: 0x0600083B RID: 2107 RVA: 0x00031C65 File Offset: 0x0002FE65
		public override int[] HandledBlocks
		{
			get
			{
				return new int[]
				{
					141
				};
			}
		}

		// Token: 0x0600083C RID: 2108 RVA: 0x00031C78 File Offset: 0x0002FE78
		public override bool OnEditInventoryItem(IInventory inventory, int slotIndex, ComponentPlayer componentPlayer)
		{
			int value = inventory.GetSlotValue(slotIndex);
			int count = inventory.GetSlotCount(slotIndex);
			int data = Terrain.ExtractData(value);
			int voltageLevel = SwitchBlock.GetVoltageLevel(data);
			DialogsManager.ShowDialog(componentPlayer.GuiWidget, new EditVoltageLevelDialog(voltageLevel, delegate(int newVoltageLevel)
			{
				int data2 = SwitchBlock.SetVoltageLevel(data, newVoltageLevel);
				int num = Terrain.ReplaceData(value, data2);
				if (num != value)
				{
					EditableBlockPackage p = new EditableBlockPackage(EditableItemType.Switch, default(CellFace), true, inventory.Id, slotIndex, newVoltageLevel);
					CommonLib.Net.QueuePackage(p);
					if (CommonLib.WorkType != WorkType.Client)
					{
						p.Handle(ProjectNet.project, CommonLib.Net, false);
					}
				}
			}));
			return true;
		}

		// Token: 0x0600083D RID: 2109 RVA: 0x00031D00 File Offset: 0x0002FF00
		public override bool OnEditBlock(int x, int y, int z, int value, ComponentPlayer componentPlayer)
		{
			int data = Terrain.ExtractData(value);
			int voltageLevel = SwitchBlock.GetVoltageLevel(data);
			DialogsManager.ShowDialog(componentPlayer.GuiWidget, new EditVoltageLevelDialog(voltageLevel, delegate(int newVoltageLevel)
			{
				int num = SwitchBlock.SetVoltageLevel(data, newVoltageLevel);
				if (num != data)
				{
					int face = 4;
					CellFace cell = new CellFace(x, y, z, face);
					EditableBlockPackage p = new EditableBlockPackage(EditableItemType.Switch, cell, false, 0, 0, newVoltageLevel);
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
