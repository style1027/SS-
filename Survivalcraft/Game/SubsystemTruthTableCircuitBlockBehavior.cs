using System;
using Engine;
using Game.NetWork;
using Game.NetWork.Packages;

namespace Game
{
	// Token: 0x02000209 RID: 521
	public class SubsystemTruthTableCircuitBlockBehavior : SubsystemEditableItemBehavior<TruthTableData>
	{
		// Token: 0x1700011E RID: 286
		// (get) Token: 0x0600103E RID: 4158 RVA: 0x000A228B File Offset: 0x000A048B
		public override int[] HandledBlocks
		{
			get
			{
				return new int[]
				{
					188
				};
			}
		}

		// Token: 0x0600103F RID: 4159 RVA: 0x000A229B File Offset: 0x000A049B
		public SubsystemTruthTableCircuitBlockBehavior() : base(188)
		{
		}

		// Token: 0x06001040 RID: 4160 RVA: 0x000A22A8 File Offset: 0x000A04A8
		public override bool OnEditInventoryItem(IInventory inventory, int slotIndex, ComponentPlayer componentPlayer)
		{
			int value = inventory.GetSlotValue(slotIndex);
			int count = inventory.GetSlotCount(slotIndex);
			int id = Terrain.ExtractData(value);
			TruthTableData truthTableData = base.GetItemData(id);
			truthTableData = ((truthTableData != null) ? ((TruthTableData)truthTableData.Copy()) : new TruthTableData());
			DialogsManager.ShowDialog(componentPlayer.GuiWidget, new EditTruthTableDialog(truthTableData, delegate(bool <p0>)
			{
				EditableBlockPackage p = new EditableBlockPackage(default(CellFace), true, inventory.Id, slotIndex, truthTableData);
				CommonLib.Net.QueuePackage(p);
				if (CommonLib.WorkType != WorkType.Client)
				{
					p.Handle(ProjectNet.project, CommonLib.Net, false);
				}
			}));
			return true;
		}

		// Token: 0x06001041 RID: 4161 RVA: 0x000A234C File Offset: 0x000A054C
		public override bool OnEditBlock(int x, int y, int z, int value, ComponentPlayer componentPlayer)
		{
			TruthTableData truthTableData = base.GetBlockData(new Point3(x, y, z)) ?? new TruthTableData();
			DialogsManager.ShowDialog(componentPlayer.GuiWidget, new EditTruthTableDialog(truthTableData, delegate(bool <p0>)
			{
				int face = ((TruthTableCircuitBlock)BlocksManager.Blocks[188]).GetFace(value);
				CellFace cell = new CellFace(x, y, z, face);
				EditableBlockPackage p = new EditableBlockPackage(cell, false, 0, 0, truthTableData);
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
