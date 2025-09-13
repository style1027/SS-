using System;
using System.Xml.Linq;
using Engine;
using Game.NetWork;
using Game.NetWork.Packages;

namespace Game
{
	// Token: 0x020003D4 RID: 980
	public class DispenserWidget : CanvasWidget
	{
		// Token: 0x060020A6 RID: 8358 RVA: 0x0012651C File Offset: 0x0012471C
		public DispenserWidget(IInventory inventory, ComponentDispenser componentDispenser)
		{
			this.m_componentDispenser = componentDispenser;
			this.m_componentBlockEntity = componentDispenser.Entity.FindComponent<ComponentBlockEntity>(true);
			this.m_subsystemTerrain = componentDispenser.Project.FindSubsystem<SubsystemTerrain>(true);
			XElement node = ContentManager.Get<XElement>("Widgets/DispenserWidget", null);
			base.LoadContents(this, node);
			this.m_inventoryGrid = this.Children.Find<GridPanelWidget>("InventoryGrid", true);
			this.m_dispenserGrid = this.Children.Find<GridPanelWidget>("DispenserGrid", true);
			this.m_dispenseButton = this.Children.Find<ButtonWidget>("DispenseButton", true);
			this.m_shootButton = this.Children.Find<ButtonWidget>("ShootButton", true);
			this.m_acceptsDropsBox = this.Children.Find<CheckboxWidget>("AcceptsDropsBox", true);
			int num = 0;
			for (int i = 0; i < this.m_dispenserGrid.RowsCount; i++)
			{
				for (int j = 0; j < this.m_dispenserGrid.ColumnsCount; j++)
				{
					InventorySlotWidget inventorySlotWidget = new InventorySlotWidget();
					inventorySlotWidget.AssignInventorySlot(componentDispenser, num++);
					this.m_dispenserGrid.Children.Add(inventorySlotWidget);
					this.m_dispenserGrid.SetWidgetCell(inventorySlotWidget, new Point2(j, i));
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

		// Token: 0x060020A7 RID: 8359 RVA: 0x001266BC File Offset: 0x001248BC
		public override void Update()
		{
			int value = this.m_subsystemTerrain.Terrain.GetCellValue(this.m_componentBlockEntity.Coordinates.X, this.m_componentBlockEntity.Coordinates.Y, this.m_componentBlockEntity.Coordinates.Z);
			int data = Terrain.ExtractData(value);
			bool flag = false;
			if (this.m_dispenseButton.IsClicked)
			{
				data = DispenserBlock.SetMode(data, DispenserBlock.Mode.Dispense);
				value = Terrain.ReplaceData(value, data);
				flag = true;
				this.m_subsystemTerrain.ChangeCell(this.m_componentBlockEntity.Coordinates.X, this.m_componentBlockEntity.Coordinates.Y, this.m_componentBlockEntity.Coordinates.Z, value, true, null);
			}
			if (this.m_shootButton.IsClicked)
			{
				data = DispenserBlock.SetMode(data, DispenserBlock.Mode.Shoot);
				value = Terrain.ReplaceData(value, data);
				flag = true;
				this.m_subsystemTerrain.ChangeCell(this.m_componentBlockEntity.Coordinates.X, this.m_componentBlockEntity.Coordinates.Y, this.m_componentBlockEntity.Coordinates.Z, value, true, null);
			}
			if (this.m_acceptsDropsBox.IsClicked)
			{
				data = DispenserBlock.SetAcceptsDrops(data, !DispenserBlock.GetAcceptsDrops(data));
				value = Terrain.ReplaceData(value, data);
				flag = true;
				this.m_subsystemTerrain.ChangeCell(this.m_componentBlockEntity.Coordinates.X, this.m_componentBlockEntity.Coordinates.Y, this.m_componentBlockEntity.Coordinates.Z, value, true, null);
			}
			DispenserBlock.Mode mode = DispenserBlock.GetMode(data);
			if (flag && CommonLib.WorkType == WorkType.Client)
			{
				byte tmp = (byte)(((mode == DispenserBlock.Mode.Shoot) ? 1 : 0) | (DispenserBlock.GetAcceptsDrops(data) ? 2 : 0));
				DispenserPackage p = new DispenserPackage(this.m_componentBlockEntity.Coordinates, tmp);
				CommonLib.Net.QueuePackage(p);
				if (CommonLib.WorkType != WorkType.Client)
				{
					p.Handle(ProjectNet.project, CommonLib.Net, false);
				}
			}
			this.m_dispenseButton.IsChecked = (mode == DispenserBlock.Mode.Dispense);
			this.m_shootButton.IsChecked = (mode == DispenserBlock.Mode.Shoot);
			this.m_acceptsDropsBox.IsChecked = DispenserBlock.GetAcceptsDrops(data);
			if (!this.m_componentDispenser.IsAddedToProject)
			{
				base.ParentWidget.Children.Remove(this);
			}
		}

		// Token: 0x040016AC RID: 5804
		public SubsystemTerrain m_subsystemTerrain;

		// Token: 0x040016AD RID: 5805
		public ComponentDispenser m_componentDispenser;

		// Token: 0x040016AE RID: 5806
		public ComponentBlockEntity m_componentBlockEntity;

		// Token: 0x040016AF RID: 5807
		public GridPanelWidget m_inventoryGrid;

		// Token: 0x040016B0 RID: 5808
		public GridPanelWidget m_dispenserGrid;

		// Token: 0x040016B1 RID: 5809
		public ButtonWidget m_dispenseButton;

		// Token: 0x040016B2 RID: 5810
		public ButtonWidget m_shootButton;

		// Token: 0x040016B3 RID: 5811
		public CheckboxWidget m_acceptsDropsBox;
	}
}
