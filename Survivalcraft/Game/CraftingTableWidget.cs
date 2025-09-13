using System;
using System.Xml.Linq;
using Engine;

namespace Game
{
	// Token: 0x020003D1 RID: 977
	public class CraftingTableWidget : CanvasWidget
	{
		// Token: 0x06002095 RID: 8341 RVA: 0x00125930 File Offset: 0x00123B30
		public CraftingTableWidget(IInventory inventory, ComponentCraftingTable componentCraftingTable)
		{
			this.m_componentCraftingTable = componentCraftingTable;
			XElement node = ContentManager.Get<XElement>("Widgets/CraftingTableWidget", null);
			base.LoadContents(this, node);
			this.m_inventoryGrid = this.Children.Find<GridPanelWidget>("InventoryGrid", true);
			this.m_craftingGrid = this.Children.Find<GridPanelWidget>("CraftingGrid", true);
			this.m_craftingResultSlot = this.Children.Find<InventorySlotWidget>("CraftingResultSlot", true);
			this.m_craftingRemainsSlot = this.Children.Find<InventorySlotWidget>("CraftingRemainsSlot", true);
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
			for (int k = 0; k < this.m_craftingGrid.RowsCount; k++)
			{
				for (int l = 0; l < this.m_craftingGrid.ColumnsCount; l++)
				{
					InventorySlotWidget inventorySlotWidget2 = new InventorySlotWidget();
					inventorySlotWidget2.AssignInventorySlot(this.m_componentCraftingTable, num++);
					this.m_craftingGrid.Children.Add(inventorySlotWidget2);
					this.m_craftingGrid.SetWidgetCell(inventorySlotWidget2, new Point2(l, k));
				}
			}
			this.m_craftingResultSlot.AssignInventorySlot(this.m_componentCraftingTable, this.m_componentCraftingTable.ResultSlotIndex);
			this.m_craftingRemainsSlot.AssignInventorySlot(this.m_componentCraftingTable, this.m_componentCraftingTable.RemainsSlotIndex);
		}

		// Token: 0x06002096 RID: 8342 RVA: 0x00125AD2 File Offset: 0x00123CD2
		public override void Update()
		{
			if (!this.m_componentCraftingTable.IsAddedToProject)
			{
				base.ParentWidget.Children.Remove(this);
			}
		}

		// Token: 0x04001692 RID: 5778
		public GridPanelWidget m_inventoryGrid;

		// Token: 0x04001693 RID: 5779
		public GridPanelWidget m_craftingGrid;

		// Token: 0x04001694 RID: 5780
		public InventorySlotWidget m_craftingResultSlot;

		// Token: 0x04001695 RID: 5781
		public InventorySlotWidget m_craftingRemainsSlot;

		// Token: 0x04001696 RID: 5782
		public ComponentCraftingTable m_componentCraftingTable;
	}
}
