using System;
using System.Xml.Linq;
using Engine;

namespace Game
{
	// Token: 0x020003F8 RID: 1016
	public class SmeltingRecipeWidget : CanvasWidget
	{
		// Token: 0x1700054B RID: 1355
		// (get) Token: 0x06002297 RID: 8855 RVA: 0x0013669A File Offset: 0x0013489A
		// (set) Token: 0x06002298 RID: 8856 RVA: 0x001366A2 File Offset: 0x001348A2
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

		// Token: 0x1700054C RID: 1356
		// (get) Token: 0x06002299 RID: 8857 RVA: 0x001366C0 File Offset: 0x001348C0
		// (set) Token: 0x0600229A RID: 8858 RVA: 0x001366C8 File Offset: 0x001348C8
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

		// Token: 0x0600229B RID: 8859 RVA: 0x001366E4 File Offset: 0x001348E4
		public SmeltingRecipeWidget()
		{
			XElement node = ContentManager.Get<XElement>("Widgets/SmeltingRecipe", null);
			base.LoadContents(this, node);
			this.m_nameWidget = this.Children.Find<LabelWidget>("SmeltingRecipeWidget.Name", true);
			this.m_descriptionWidget = this.Children.Find<LabelWidget>("SmeltingRecipeWidget.Description", true);
			this.m_gridWidget = this.Children.Find<GridPanelWidget>("SmeltingRecipeWidget.Ingredients", true);
			this.m_fireWidget = this.Children.Find<FireWidget>("SmeltingRecipeWidget.Fire", true);
			this.m_resultWidget = this.Children.Find<CraftingRecipeSlotWidget>("SmeltingRecipeWidget.Result", true);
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

		// Token: 0x0600229C RID: 8860 RVA: 0x001367DB File Offset: 0x001349DB
		public override void MeasureOverride(Vector2 parentAvailableSize)
		{
			if (this.m_dirty)
			{
				this.UpdateWidgets();
			}
			base.MeasureOverride(parentAvailableSize);
		}

		// Token: 0x0600229D RID: 8861 RVA: 0x001367F4 File Offset: 0x001349F4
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
				this.m_fireWidget.ParticlesPerSecond = 40f;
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
			this.m_fireWidget.ParticlesPerSecond = 0f;
		}

		// Token: 0x040017E7 RID: 6119
		public LabelWidget m_nameWidget;

		// Token: 0x040017E8 RID: 6120
		public LabelWidget m_descriptionWidget;

		// Token: 0x040017E9 RID: 6121
		public GridPanelWidget m_gridWidget;

		// Token: 0x040017EA RID: 6122
		public FireWidget m_fireWidget;

		// Token: 0x040017EB RID: 6123
		public CraftingRecipeSlotWidget m_resultWidget;

		// Token: 0x040017EC RID: 6124
		public CraftingRecipe m_recipe;

		// Token: 0x040017ED RID: 6125
		public string m_nameSuffix;

		// Token: 0x040017EE RID: 6126
		public bool m_dirty = true;
	}
}
