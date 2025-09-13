using System;
using System.Xml.Linq;
using Engine;

namespace Game
{
	// Token: 0x020003D0 RID: 976
	public class CraftingRecipeWidget : CanvasWidget
	{
		// Token: 0x170004BA RID: 1210
		// (get) Token: 0x0600208E RID: 8334 RVA: 0x00125640 File Offset: 0x00123840
		// (set) Token: 0x0600208F RID: 8335 RVA: 0x00125648 File Offset: 0x00123848
		public string NameSuffix
		{
			get
			{
				return this.m_nameSuffix;
			}
			set
			{
				if (value != this.m_nameSuffix)
				{
					this.m_nameSuffix = value;
					this.m_dirty = true;
				}
			}
		}

		// Token: 0x170004BB RID: 1211
		// (get) Token: 0x06002090 RID: 8336 RVA: 0x00125666 File Offset: 0x00123866
		// (set) Token: 0x06002091 RID: 8337 RVA: 0x0012566E File Offset: 0x0012386E
		public CraftingRecipe Recipe
		{
			get
			{
				return this.m_recipe;
			}
			set
			{
				if (value != this.m_recipe)
				{
					this.m_recipe = value;
					this.m_dirty = true;
				}
			}
		}

		// Token: 0x06002092 RID: 8338 RVA: 0x00125688 File Offset: 0x00123888
		public CraftingRecipeWidget()
		{
			XElement node = ContentManager.Get<XElement>("Widgets/CraftingRecipe", null);
			base.LoadContents(this, node);
			this.m_nameWidget = this.Children.Find<LabelWidget>("CraftingRecipeWidget.Name", true);
			this.m_descriptionWidget = this.Children.Find<LabelWidget>("CraftingRecipeWidget.Description", true);
			this.m_gridWidget = this.Children.Find<GridPanelWidget>("CraftingRecipeWidget.Ingredients", true);
			this.m_resultWidget = this.Children.Find<CraftingRecipeSlotWidget>("CraftingRecipeWidget.Result", true);
			for (int i = 0; i < this.m_gridWidget.RowsCount; i++)
			{
				for (int j = 0; j < this.m_gridWidget.ColumnsCount; j++)
				{
					CraftingRecipeSlotWidget widget = new CraftingRecipeSlotWidget();
					this.m_gridWidget.Children.Add(widget);
					this.m_gridWidget.SetWidgetCell(widget, new Point2(j, i));
				}
			}
		}

		// Token: 0x06002093 RID: 8339 RVA: 0x00125768 File Offset: 0x00123968
		public override void MeasureOverride(Vector2 parentAvailableSize)
		{
			if (this.m_dirty)
			{
				this.UpdateWidgets();
			}
			base.MeasureOverride(parentAvailableSize);
		}

		// Token: 0x06002094 RID: 8340 RVA: 0x00125780 File Offset: 0x00123980
		public void UpdateWidgets()
		{
			this.m_dirty = false;
			if (this.m_recipe != null)
			{
				Block block = BlocksManager.Blocks[Terrain.ExtractContents(this.m_recipe.ResultValue)];
				this.m_nameWidget.Text = block.GetDisplayName(null, this.m_recipe.ResultValue) + ((!string.IsNullOrEmpty(this.NameSuffix)) ? this.NameSuffix : string.Empty);
				this.m_descriptionWidget.Text = this.m_recipe.Description;
				this.m_nameWidget.IsVisible = true;
				this.m_descriptionWidget.IsVisible = true;
				foreach (Widget widget in this.m_gridWidget.Children)
				{
					CraftingRecipeSlotWidget child = (CraftingRecipeSlotWidget)widget;
					Point2 widgetCell = this.m_gridWidget.GetWidgetCell(child);
					child.SetIngredient(this.m_recipe.Ingredients[widgetCell.X + widgetCell.Y * 3]);
				}
				this.m_resultWidget.SetResult(this.m_recipe.ResultValue, this.m_recipe.ResultCount);
				return;
			}
			this.m_nameWidget.IsVisible = false;
			this.m_descriptionWidget.IsVisible = false;
			foreach (Widget widget2 in this.m_gridWidget.Children)
			{
				CraftingRecipeSlotWidget child2 = (CraftingRecipeSlotWidget)widget2;
				child2.SetIngredient(null);
			}
			this.m_resultWidget.SetResult(0, 0);
		}

		// Token: 0x0400168B RID: 5771
		public LabelWidget m_nameWidget;

		// Token: 0x0400168C RID: 5772
		public LabelWidget m_descriptionWidget;

		// Token: 0x0400168D RID: 5773
		public GridPanelWidget m_gridWidget;

		// Token: 0x0400168E RID: 5774
		public CraftingRecipeSlotWidget m_resultWidget;

		// Token: 0x0400168F RID: 5775
		public CraftingRecipe m_recipe;

		// Token: 0x04001690 RID: 5776
		public string m_nameSuffix;

		// Token: 0x04001691 RID: 5777
		public bool m_dirty = true;
	}
}
