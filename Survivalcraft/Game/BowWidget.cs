using System;
using System.Xml.Linq;
using Engine;

namespace Game
{
	// Token: 0x020003C4 RID: 964
	public class BowWidget : CanvasWidget
	{
		// Token: 0x06002022 RID: 8226 RVA: 0x00123B6C File Offset: 0x00121D6C
		public BowWidget(IInventory inventory, int slotIndex)
		{
			this.m_inventory = inventory;
			this.m_slotIndex = slotIndex;
			XElement node = ContentManager.Get<XElement>("Widgets/BowWidget", null);
			base.LoadContents(this, node);
			this.m_inventoryGrid = this.Children.Find<GridPanelWidget>("InventoryGrid", true);
			this.m_inventorySlotWidget = this.Children.Find<InventorySlotWidget>("InventorySlot", true);
			this.m_instructionsLabel = this.Children.Find<LabelWidget>("InstructionsLabel", true);
			for (int i = 0; i < this.m_inventoryGrid.RowsCount; i++)
			{
				for (int j = 0; j < this.m_inventoryGrid.ColumnsCount; j++)
				{
					InventorySlotWidget widget = new InventorySlotWidget();
					this.m_inventoryGrid.Children.Add(widget);
					this.m_inventoryGrid.SetWidgetCell(widget, new Point2(j, i));
				}
			}
			int num = 10;
			foreach (Widget child in this.m_inventoryGrid.Children)
			{
				InventorySlotWidget inventorySlotWidget = child as InventorySlotWidget;
				if (inventorySlotWidget != null)
				{
					inventorySlotWidget.AssignInventorySlot(inventory, num++);
				}
			}
			this.m_inventorySlotWidget.AssignInventorySlot(inventory, slotIndex);
			this.m_inventorySlotWidget.CustomViewMatrix = new Matrix?(Matrix.CreateLookAt(new Vector3(-1f, 0.2f, 0.6f), new Vector3(0f, 0.2f, 0f), Vector3.UnitY));
		}

		// Token: 0x06002023 RID: 8227 RVA: 0x00123CF0 File Offset: 0x00121EF0
		public override void Update()
		{
			int slotValue = this.m_inventory.GetSlotValue(this.m_slotIndex);
			int slotCount = this.m_inventory.GetSlotCount(this.m_slotIndex);
			int num = Terrain.ExtractContents(slotValue);
			this.m_instructionsLabel.Text = ((BowBlock.GetArrowType(Terrain.ExtractData(slotValue)) == null) ? LanguageControl.Get(BowWidget.fName, 0) : LanguageControl.Get(BowWidget.fName, 1));
			if (num != 191 || slotCount == 0)
			{
				base.ParentWidget.Children.Remove(this);
			}
		}

		// Token: 0x04001650 RID: 5712
		public IInventory m_inventory;

		// Token: 0x04001651 RID: 5713
		public int m_slotIndex;

		// Token: 0x04001652 RID: 5714
		public GridPanelWidget m_inventoryGrid;

		// Token: 0x04001653 RID: 5715
		public InventorySlotWidget m_inventorySlotWidget;

		// Token: 0x04001654 RID: 5716
		public LabelWidget m_instructionsLabel;

		// Token: 0x04001655 RID: 5717
		public static string fName = "BowWidget";
	}
}
