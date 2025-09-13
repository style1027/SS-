using System;
using System.Xml.Linq;
using Engine;
using Game.NetWork;
using Game.NetWork.Packages;

namespace Game
{
	// Token: 0x020003D3 RID: 979
	public class CrossbowWidget : CanvasWidget
	{
		// Token: 0x060020A0 RID: 8352 RVA: 0x00126044 File Offset: 0x00124244
		public CrossbowWidget(IInventory inventory, int slotIndex)
		{
			this.m_inventory = inventory;
			this.m_slotIndex = slotIndex;
			XElement node = ContentManager.Get<XElement>("Widgets/CrossbowWidget", null);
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
			this.m_inventorySlotWidget.CustomViewMatrix = new Matrix?(Matrix.CreateLookAt(new Vector3(0f, 1f, 0.2f), new Vector3(0f, 0f, 0.2f), -Vector3.UnitZ));
		}

		// Token: 0x060020A1 RID: 8353 RVA: 0x001261D8 File Offset: 0x001243D8
		public override void Update()
		{
			int slotValue = this.m_inventory.GetSlotValue(this.m_slotIndex);
			int slotCount = this.m_inventory.GetSlotCount(this.m_slotIndex);
			int num = Terrain.ExtractContents(slotValue);
			int data = Terrain.ExtractData(slotValue);
			int draw = CrossbowBlock.GetDraw(data);
			ArrowBlock.ArrowType? arrowType = CrossbowBlock.GetArrowType(data);
			if (num == 200 && slotCount > 0)
			{
				if (draw < 15)
				{
					this.m_instructionsLabel.Text = LanguageControl.Get(CrossbowWidget.fName, 0);
				}
				else
				{
					this.m_instructionsLabel.Text = ((arrowType == null) ? LanguageControl.Get(CrossbowWidget.fName, 1) : LanguageControl.Get(CrossbowWidget.fName, 2));
				}
				if ((draw < 15 || arrowType == null) && base.Input.Tap != null && base.HitTestGlobal(base.Input.Tap.Value, null) == this.m_inventorySlotWidget)
				{
					Vector2 vector = this.m_inventorySlotWidget.ScreenToWidget(base.Input.Press.Value);
					float num2 = vector.Y - CrossbowWidget.DrawToPosition(draw);
					if (MathUtils.Abs(vector.X - this.m_inventorySlotWidget.ActualSize.X / 2f) < 25f && MathUtils.Abs(num2) < 25f)
					{
						this.m_dragStartOffset = new float?(num2);
					}
				}
				if (this.m_dragStartOffset == null)
				{
					return;
				}
				if (base.Input.Press != null)
				{
					int num3 = CrossbowWidget.PositionToDraw(this.m_inventorySlotWidget.ScreenToWidget(base.Input.Press.Value).Y - this.m_dragStartOffset.Value);
					this.SetDraw(num3);
					if (draw <= 9 && num3 > 9)
					{
						AudioManager.PlaySound("Audio/CrossbowDraw", 1f, this.m_random.Float(-0.2f, 0.2f), 0f);
						return;
					}
				}
				else
				{
					this.m_dragStartOffset = null;
					if (draw == 15)
					{
						CommonLib.Net.QueuePackage(new BlockEditPackage(this.m_inventory, this.m_slotIndex, BlockEditPackage.EventType.CrossbowPull));
						AudioManager.PlaySound("Audio/UI/ItemMoved", 1f, 0f, 0f);
						return;
					}
					this.SetDraw(0);
					AudioManager.PlaySound("Audio/CrossbowBoing", MathUtils.Saturate((float)(draw - 3) / 10f), this.m_random.Float(-0.1f, 0.1f), 0f);
					return;
				}
			}
			else
			{
				base.ParentWidget.Children.Remove(this);
			}
		}

		// Token: 0x060020A2 RID: 8354 RVA: 0x0012647C File Offset: 0x0012467C
		public void SetDraw(int draw)
		{
			int data = Terrain.ExtractData(this.m_inventory.GetSlotValue(this.m_slotIndex));
			int value = Terrain.MakeBlockValue(200, 0, CrossbowBlock.SetDraw(data, draw));
			this.m_inventory.RemoveSlotItems(this.m_slotIndex, 1);
			this.m_inventory.AddSlotItems(this.m_slotIndex, value, 1);
		}

		// Token: 0x060020A3 RID: 8355 RVA: 0x001264D9 File Offset: 0x001246D9
		public static float DrawToPosition(int draw)
		{
			return (float)draw * 5.4f + 85f;
		}

		// Token: 0x060020A4 RID: 8356 RVA: 0x001264E9 File Offset: 0x001246E9
		public static int PositionToDraw(float position)
		{
			return (int)MathUtils.Clamp(MathUtils.Round((position - 85f) / 5.4f), 0f, 15f);
		}

		// Token: 0x040016A4 RID: 5796
		public IInventory m_inventory;

		// Token: 0x040016A5 RID: 5797
		public int m_slotIndex;

		// Token: 0x040016A6 RID: 5798
		public float? m_dragStartOffset;

		// Token: 0x040016A7 RID: 5799
		public GridPanelWidget m_inventoryGrid;

		// Token: 0x040016A8 RID: 5800
		public InventorySlotWidget m_inventorySlotWidget;

		// Token: 0x040016A9 RID: 5801
		public LabelWidget m_instructionsLabel;

		// Token: 0x040016AA RID: 5802
		public Game.Random m_random = new Game.Random();

		// Token: 0x040016AB RID: 5803
		public static string fName = "CrossbowWidget";
	}
}
