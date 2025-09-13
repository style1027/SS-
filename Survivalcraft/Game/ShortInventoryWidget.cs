using System;
using System.Xml.Linq;
using Engine;

namespace Game
{
	// Token: 0x020003F6 RID: 1014
	public class ShortInventoryWidget : CanvasWidget
	{
		// Token: 0x06002276 RID: 8822 RVA: 0x00135EB0 File Offset: 0x001340B0
		public ShortInventoryWidget()
		{
			XElement node = ContentManager.Get<XElement>("Widgets/ShortInventoryWidget", null);
			base.LoadContents(this, node);
			this.m_inventoryGrid = this.Children.Find<GridPanelWidget>("InventoryGrid", true);
		}

		// Token: 0x06002277 RID: 8823 RVA: 0x00135EEE File Offset: 0x001340EE
		public void AssignComponents(IInventory inventory)
		{
			if (inventory != this.m_inventory)
			{
				this.m_inventory = inventory;
				this.m_inventoryGrid.Children.Clear();
			}
		}

		// Token: 0x06002278 RID: 8824 RVA: 0x00135F10 File Offset: 0x00134110
		public override void MeasureOverride(Vector2 parentAvailableSize)
		{
			if (this.m_inventory == null)
			{
				return;
			}
			int max = (this.m_inventory is ComponentCreativeInventory) ? 10 : 7;
			this.m_inventory.VisibleSlotsCount = MathUtils.Clamp((int)((parentAvailableSize.X - 320f - 25f) / 72f), 7, max);
			if (this.m_inventory.VisibleSlotsCount != this.m_inventoryGrid.Children.Count)
			{
				this.m_inventoryGrid.Children.Clear();
				this.m_inventoryGrid.RowsCount = 1;
				this.m_inventoryGrid.ColumnsCount = this.m_inventory.VisibleSlotsCount;
				for (int i = 0; i < this.m_inventoryGrid.ColumnsCount; i++)
				{
					InventorySlotWidget inventorySlotWidget = new InventorySlotWidget();
					inventorySlotWidget.AssignInventorySlot(this.m_inventory, i);
					inventorySlotWidget.BevelColor = new Color(181, 172, 154) * 0.6f;
					inventorySlotWidget.CenterColor = new Color(181, 172, 154) * 0.33f;
					this.m_inventoryGrid.Children.Add(inventorySlotWidget);
					this.m_inventoryGrid.SetWidgetCell(inventorySlotWidget, new Point2(i, 0));
				}
			}
			base.MeasureOverride(parentAvailableSize);
		}

		// Token: 0x040017D8 RID: 6104
		public GridPanelWidget m_inventoryGrid;

		// Token: 0x040017D9 RID: 6105
		public IInventory m_inventory;
	}
}
