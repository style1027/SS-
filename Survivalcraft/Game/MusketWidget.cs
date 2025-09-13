using System;
using System.Xml.Linq;
using Engine;

namespace Game
{
	// Token: 0x020003EC RID: 1004
	public class MusketWidget : CanvasWidget
	{
		// Token: 0x060021E5 RID: 8677 RVA: 0x00131028 File Offset: 0x0012F228
		public MusketWidget(IInventory inventory, int slotIndex)
		{
			this.m_inventory = inventory;
			this.m_slotIndex = slotIndex;
			XElement node = ContentManager.Get<XElement>("Widgets/MusketWidget", null);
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
			this.m_inventorySlotWidget.CustomViewMatrix = new Matrix?(Matrix.CreateLookAt(new Vector3(1f, 0f, 0f), new Vector3(0f, 0f, 0f), -Vector3.UnitZ));
		}

		// Token: 0x060021E6 RID: 8678 RVA: 0x001311B0 File Offset: 0x0012F3B0
		public override void Update()
		{
			int slotValue = this.m_inventory.GetSlotValue(this.m_slotIndex);
			int slotCount = this.m_inventory.GetSlotCount(this.m_slotIndex);
			if (Terrain.ExtractContents(slotValue) != 212 || slotCount <= 0)
			{
				base.ParentWidget.Children.Remove(this);
				return;
			}
			switch (MusketBlock.GetLoadState(Terrain.ExtractData(slotValue)))
			{
			case MusketBlock.LoadState.Empty:
				this.m_instructionsLabel.Text = LanguageControl.Get(MusketWidget.fName, 0);
				return;
			case MusketBlock.LoadState.Gunpowder:
				this.m_instructionsLabel.Text = LanguageControl.Get(MusketWidget.fName, 1);
				return;
			case MusketBlock.LoadState.Wad:
				this.m_instructionsLabel.Text = LanguageControl.Get(MusketWidget.fName, 2);
				return;
			case MusketBlock.LoadState.Loaded:
				this.m_instructionsLabel.Text = LanguageControl.Get(MusketWidget.fName, 3);
				return;
			default:
				this.m_instructionsLabel.Text = string.Empty;
				return;
			}
		}

		// Token: 0x0400176C RID: 5996
		public IInventory m_inventory;

		// Token: 0x0400176D RID: 5997
		public int m_slotIndex;

		// Token: 0x0400176E RID: 5998
		public GridPanelWidget m_inventoryGrid;

		// Token: 0x0400176F RID: 5999
		public InventorySlotWidget m_inventorySlotWidget;

		// Token: 0x04001770 RID: 6000
		public LabelWidget m_instructionsLabel;

		// Token: 0x04001771 RID: 6001
		public static string fName = "MusketWidget";
	}
}
