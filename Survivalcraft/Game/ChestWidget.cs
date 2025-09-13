using System;
using System.Xml.Linq;
using Engine;

namespace Game
{
	// Token: 0x020003C9 RID: 969
	public class ChestWidget : CanvasWidget
	{
		// Token: 0x06002057 RID: 8279 RVA: 0x001245B4 File Offset: 0x001227B4
		public ChestWidget(IInventory inventory, ComponentChest componentChest)
		{
			this.m_componentChest = componentChest;
			XElement node = ContentManager.Get<XElement>("Widgets/ChestWidget", null);
			base.LoadContents(this, node);
			this.m_inventoryGrid = this.Children.Find<GridPanelWidget>("InventoryGrid", true);
			this.m_chestGrid = this.Children.Find<GridPanelWidget>("ChestGrid", true);
			int num = 0;
			for (int i = 0; i < this.m_chestGrid.RowsCount; i++)
			{
				for (int j = 0; j < this.m_chestGrid.ColumnsCount; j++)
				{
					InventorySlotWidget inventorySlotWidget = new InventorySlotWidget();
					inventorySlotWidget.AssignInventorySlot(componentChest, num++);
					this.m_chestGrid.Children.Add(inventorySlotWidget);
					this.m_chestGrid.SetWidgetCell(inventorySlotWidget, new Point2(j, i));
				}
			}
			num = 10;
			for (int k = 0; k < this.m_inventoryGrid.RowsCount; k++)
			{
				for (int l = 0; l < this.m_inventoryGrid.ColumnsCount; l++)
				{
					InventorySlotWidget inventorySlotWidget2 = new InventorySlotWidget();
					inventorySlotWidget2.AssignInventorySlot(inventory, num++);
					this.m_inventoryGrid.Children.Add(inventorySlotWidget2);
					this.m_inventoryGrid.SetWidgetCell(inventorySlotWidget2, new Point2(l, k));
				}
			}
		}

		// Token: 0x06002058 RID: 8280 RVA: 0x001246EB File Offset: 0x001228EB
		public override void Update()
		{
			if (!this.m_componentChest.IsAddedToProject)
			{
				base.ParentWidget.Children.Remove(this);
			}
		}

		// Token: 0x04001668 RID: 5736
		public ComponentChest m_componentChest;

		// Token: 0x04001669 RID: 5737
		public GridPanelWidget m_inventoryGrid;

		// Token: 0x0400166A RID: 5738
		public GridPanelWidget m_chestGrid;
	}
}
