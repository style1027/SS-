using System;
using System.Xml.Linq;
using Engine;

namespace Game
{
	// Token: 0x020003DB RID: 987
	public class FurnaceWidget : CanvasWidget
	{
		// Token: 0x060020EC RID: 8428 RVA: 0x001288B0 File Offset: 0x00126AB0
		public FurnaceWidget(IInventory inventory, ComponentFurnace componentFurnace)
		{
			this.m_componentFurnace = componentFurnace;
			XElement node = ContentManager.Get<XElement>("Widgets/FurnaceWidget", null);
			base.LoadContents(this, node);
			this.m_inventoryGrid = this.Children.Find<GridPanelWidget>("InventoryGrid", true);
			this.m_furnaceGrid = this.Children.Find<GridPanelWidget>("FurnaceGrid", true);
			this.m_fire = this.Children.Find<FireWidget>("Fire", true);
			this.m_progress = this.Children.Find<ValueBarWidget>("Progress", true);
			this.m_resultSlot = this.Children.Find<InventorySlotWidget>("ResultSlot", true);
			this.m_remainsSlot = this.Children.Find<InventorySlotWidget>("RemainsSlot", true);
			this.m_fuelSlot = this.Children.Find<InventorySlotWidget>("FuelSlot", true);
			int num = 10;
			for (int i = 0; i < this.m_inventoryGrid.RowsCount; i++)
			{
				for (int j = 0; j < this.m_inventoryGrid.ColumnsCount; j++)
				{
					InventorySlotWidget inventorySlotWidget = new InventorySlotWidget();
					inventorySlotWidget.AssignInventorySlot(inventory, num++);
					this.m_inventoryGrid.Children.Add(inventorySlotWidget);
					this.m_inventoryGrid.SetWidgetCell(inventorySlotWidget, new Point2(j, i));
				}
			}
			num = 0;
			for (int k = 0; k < this.m_furnaceGrid.RowsCount; k++)
			{
				for (int l = 0; l < this.m_furnaceGrid.ColumnsCount; l++)
				{
					InventorySlotWidget inventorySlotWidget2 = new InventorySlotWidget();
					inventorySlotWidget2.AssignInventorySlot(componentFurnace, num++);
					this.m_furnaceGrid.Children.Add(inventorySlotWidget2);
					this.m_furnaceGrid.SetWidgetCell(inventorySlotWidget2, new Point2(l, k));
				}
			}
			this.m_fuelSlot.AssignInventorySlot(componentFurnace, componentFurnace.FuelSlotIndex);
			this.m_resultSlot.AssignInventorySlot(componentFurnace, componentFurnace.ResultSlotIndex);
			this.m_remainsSlot.AssignInventorySlot(componentFurnace, componentFurnace.RemainsSlotIndex);
		}

		// Token: 0x060020ED RID: 8429 RVA: 0x00128A90 File Offset: 0x00126C90
		public override void Update()
		{
			this.m_fire.ParticlesPerSecond = (float)((this.m_componentFurnace.HeatLevel > 0f) ? 24 : 0);
			this.m_progress.Value = this.m_componentFurnace.SmeltingProgress;
			if (!this.m_componentFurnace.IsAddedToProject)
			{
				base.ParentWidget.Children.Remove(this);
			}
		}

		// Token: 0x040016DB RID: 5851
		public GridPanelWidget m_inventoryGrid;

		// Token: 0x040016DC RID: 5852
		public GridPanelWidget m_furnaceGrid;

		// Token: 0x040016DD RID: 5853
		public InventorySlotWidget m_fuelSlot;

		// Token: 0x040016DE RID: 5854
		public InventorySlotWidget m_resultSlot;

		// Token: 0x040016DF RID: 5855
		public InventorySlotWidget m_remainsSlot;

		// Token: 0x040016E0 RID: 5856
		public FireWidget m_fire;

		// Token: 0x040016E1 RID: 5857
		public ValueBarWidget m_progress;

		// Token: 0x040016E2 RID: 5858
		public ComponentFurnace m_componentFurnace;
	}
}
