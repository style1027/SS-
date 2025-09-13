using System;
using System.Xml.Linq;
using Engine;
using Engine.Graphics;
using Game.NetWork;
using Game.NetWork.Packages;

namespace Game
{
	// Token: 0x020003DD RID: 989
	public class FurnitureSetItemWidget : CanvasWidget, IDragTargetWidget
	{
		// Token: 0x060020FB RID: 8443 RVA: 0x0012960C File Offset: 0x0012780C
		public FurnitureSetItemWidget(FurnitureInventoryPanel furnitureInventoryWidget, FurnitureSet furnitureSet)
		{
			this.m_furnitureInventoryPanel = furnitureInventoryWidget;
			this.m_furnitureSet = furnitureSet;
			XElement node = ContentManager.Get<XElement>("Widgets/FurnitureSetItemWidget", null);
			base.LoadContents(this, node);
			LabelWidget labelWidget = this.Children.Find<LabelWidget>("FurnitureSetItem.Name", true);
			LabelWidget labelWidget2 = this.Children.Find<LabelWidget>("FurnitureSetItem.DesignsCount", true);
			labelWidget.Text = ((furnitureSet == null) ? LanguageControl.AutoGet(this, 0) : furnitureSet.Name);
			int count = this.CountFurnitureDesigns();
			labelWidget2.Text = string.Format(LanguageControl.AutoGet(this, 1), count);
		}

		// Token: 0x060020FC RID: 8444 RVA: 0x0012969C File Offset: 0x0012789C
		public void DragDrop(Widget dragWidget, object data)
		{
			FurnitureDesign furnitureDesign = this.GetFurnitureDesign(data);
			if (furnitureDesign != null)
			{
				this.m_furnitureInventoryPanel.SubsystemFurnitureBlockBehavior.AddToFurnitureSet(furnitureDesign, this.m_furnitureSet);
				this.m_furnitureInventoryPanel.Invalidate();
				CommonLib.Net.QueuePackage(new FurniturePackage(furnitureDesign, this.m_furnitureSet));
			}
		}

		// Token: 0x060020FD RID: 8445 RVA: 0x001296EC File Offset: 0x001278EC
		public void DragOver(Widget dragWidget, object data)
		{
			this.m_highlighted = (this.GetFurnitureDesign(data) != null);
		}

		// Token: 0x060020FE RID: 8446 RVA: 0x001296FE File Offset: 0x001278FE
		public override void MeasureOverride(Vector2 parentAvailableSize)
		{
			base.IsDrawRequired = this.m_highlighted;
			base.MeasureOverride(parentAvailableSize);
		}

		// Token: 0x060020FF RID: 8447 RVA: 0x00129714 File Offset: 0x00127914
		public override void Draw(Widget.DrawContext dc)
		{
			if (this.m_highlighted)
			{
				FlatBatch2D flatBatch2D = dc.PrimitivesRenderer2D.FlatBatch(100, DepthStencilState.None, null, null);
				int count = flatBatch2D.TriangleVertices.Count;
				flatBatch2D.QueueQuad(Vector2.Zero, base.ActualSize, 0f, new Color(128, 128, 128, 128));
				flatBatch2D.TransformTriangles(base.GlobalTransform, count, -1);
				this.m_highlighted = false;
			}
		}

		// Token: 0x06002100 RID: 8448 RVA: 0x00129790 File Offset: 0x00127990
		public FurnitureDesign GetFurnitureDesign(object dragData)
		{
			InventoryDragData inventoryDragData = dragData as InventoryDragData;
			if (inventoryDragData != null)
			{
				int slotValue = inventoryDragData.Inventory.GetSlotValue(inventoryDragData.SlotIndex);
				if (Terrain.ExtractContents(slotValue) == 227)
				{
					int designIndex = FurnitureBlock.GetDesignIndex(Terrain.ExtractData(slotValue));
					return this.m_furnitureInventoryPanel.SubsystemFurnitureBlockBehavior.GetDesign(designIndex);
				}
			}
			return null;
		}

		// Token: 0x06002101 RID: 8449 RVA: 0x001297E8 File Offset: 0x001279E8
		public int CountFurnitureDesigns()
		{
			int num = 0;
			for (int i = 0; i < this.m_furnitureInventoryPanel.ComponentFurnitureInventory.SlotsCount; i++)
			{
				int slotValue = this.m_furnitureInventoryPanel.ComponentFurnitureInventory.GetSlotValue(i);
				if (Terrain.ExtractContents(slotValue) == 227)
				{
					int designIndex = FurnitureBlock.GetDesignIndex(Terrain.ExtractData(slotValue));
					FurnitureDesign design = this.m_furnitureInventoryPanel.SubsystemFurnitureBlockBehavior.GetDesign(designIndex);
					if (design != null && design.FurnitureSet == this.m_furnitureSet)
					{
						num++;
					}
				}
			}
			return num;
		}

		// Token: 0x06002102 RID: 8450 RVA: 0x00129868 File Offset: 0x00127A68
		public void DragOut(Widget dragWidget, object data)
		{
		}

		// Token: 0x06002103 RID: 8451 RVA: 0x0012986A File Offset: 0x00127A6A
		public void DragIn(Widget dragWidget, object data)
		{
		}

		// Token: 0x040016ED RID: 5869
		public FurnitureInventoryPanel m_furnitureInventoryPanel;

		// Token: 0x040016EE RID: 5870
		public FurnitureSet m_furnitureSet;

		// Token: 0x040016EF RID: 5871
		public bool m_highlighted;
	}
}
