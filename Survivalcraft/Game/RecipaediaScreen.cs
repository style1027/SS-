using System;
using System.Collections.Generic;
using System.Linq;
using System.Xml.Linq;
using Engine;

namespace Game
{
	// Token: 0x0200019A RID: 410
	public class RecipaediaScreen : Screen
	{
		// Token: 0x06000AA3 RID: 2723 RVA: 0x0006D360 File Offset: 0x0006B560
		public RecipaediaScreen()
		{
			XElement node = ContentManager.Get<XElement>("Screens/RecipaediaScreen", null);
			base.LoadContents(this, node);
			this.m_blocksList = this.Children.Find<ListPanelWidget>("BlocksList", true);
			this.m_categoryLabel = this.Children.Find<LabelWidget>("Category", true);
			this.m_prevCategoryButton = this.Children.Find<ButtonWidget>("PreviousCategory", true);
			this.m_nextCategoryButton = this.Children.Find<ButtonWidget>("NextCategory", true);
			this.m_detailsButton = this.Children.Find<ButtonWidget>("DetailsButton", true);
			this.m_recipesButton = this.Children.Find<ButtonWidget>("RecipesButton", true);
			this.m_categories.Add(null);
			this.m_categories.AddRange(BlocksManager.Categories);
			this.m_blocksList.ItemWidgetFactory = delegate(object item)
			{
				int value = (int)item;
				int num = Terrain.ExtractContents(value);
				Block block = BlocksManager.Blocks[num];
				XElement node2 = ContentManager.Get<XElement>("Widgets/RecipaediaItem", null);
				ContainerWidget obj = (ContainerWidget)Widget.LoadWidget(this, node2, null);
				obj.Children.Find<BlockIconWidget>("RecipaediaItem.Icon", true).Value = value;
				obj.Children.Find<LabelWidget>("RecipaediaItem.Text", true).Text = block.GetDisplayName(null, value);
				obj.Children.Find<LabelWidget>("RecipaediaItem.Details", true).Text = block.GetDescription(value);
				return obj;
			};
			ListPanelWidget blocksList = this.m_blocksList;
			blocksList.ItemClicked = (Action<object>)Delegate.Combine(blocksList.ItemClicked, new Action<object>(delegate(object item)
			{
				if (this.m_blocksList.SelectedItem == item && item is int)
				{
					ScreensManager.SwitchScreen("RecipaediaDescription", new object[]
					{
						item,
						this.m_blocksList.Items.Cast<int>().ToList<int>()
					});
				}
			}));
		}

		// Token: 0x06000AA4 RID: 2724 RVA: 0x0006D482 File Offset: 0x0006B682
		public override void Enter(object[] parameters)
		{
			if (ScreensManager.PreviousScreen != ScreensManager.FindScreen<Screen>("RecipaediaRecipes") && ScreensManager.PreviousScreen != ScreensManager.FindScreen<Screen>("RecipaediaDescription"))
			{
				this.m_previousScreen = ScreensManager.PreviousScreen;
			}
		}

		// Token: 0x06000AA5 RID: 2725 RVA: 0x0006D4B4 File Offset: 0x0006B6B4
		public override void Update()
		{
			if (GameManager.Project != null)
			{
				GameManager.UpdateProject();
			}
			if (this.m_listCategoryIndex != this.m_categoryIndex)
			{
				this.PopulateBlocksList();
			}
			string arg = (this.m_categories[this.m_categoryIndex] == null) ? LanguageControl.Get(new string[]
			{
				"BlocksManager",
				"All Blocks"
			}) : LanguageControl.Get(new string[]
			{
				"BlocksManager",
				this.m_categories[this.m_categoryIndex]
			});
			this.m_categoryLabel.Text = string.Format("{0} ({1})", arg, this.m_blocksList.Items.Count);
			this.m_prevCategoryButton.IsEnabled = (this.m_categoryIndex > 0);
			this.m_nextCategoryButton.IsEnabled = (this.m_categoryIndex < this.m_categories.Count - 1);
			int? value = null;
			int num = 0;
			if (this.m_blocksList.SelectedItem is int)
			{
				value = new int?((int)this.m_blocksList.SelectedItem);
				num = CraftingRecipesManager.Recipes.Count(delegate(CraftingRecipe r)
				{
					int resultValue = r.ResultValue;
					int? value = value;
					return resultValue == value.GetValueOrDefault() & value != null;
				});
			}
			if (num > 0)
			{
				this.m_recipesButton.Text = string.Format("{0} {1}", num, (num == 1) ? LanguageControl.Get(base.GetType().Name, 1) : LanguageControl.Get(base.GetType().Name, 2));
				this.m_recipesButton.IsEnabled = true;
			}
			else
			{
				this.m_recipesButton.Text = LanguageControl.Get(base.GetType().Name, 3);
				this.m_recipesButton.IsEnabled = false;
			}
			this.m_detailsButton.IsEnabled = (value != null);
			if (this.m_prevCategoryButton.IsClicked || base.Input.Left)
			{
				this.m_categoryIndex = MathUtils.Max(this.m_categoryIndex - 1, 0);
			}
			if (this.m_nextCategoryButton.IsClicked || base.Input.Right)
			{
				this.m_categoryIndex = MathUtils.Min(this.m_categoryIndex + 1, this.m_categories.Count - 1);
			}
			if (value != null && this.m_detailsButton.IsClicked)
			{
				ScreensManager.SwitchScreen("RecipaediaDescription", new object[]
				{
					value.Value,
					this.m_blocksList.Items.Cast<int>().ToList<int>()
				});
			}
			if (value != null && this.m_recipesButton.IsClicked)
			{
				ScreensManager.SwitchScreen("RecipaediaRecipes", new object[]
				{
					value.Value
				});
			}
			if (base.Input.Back || base.Input.Cancel || this.Children.Find<ButtonWidget>("TopBar.Back", true).IsClicked)
			{
				ScreensManager.SwitchScreen(this.m_previousScreen, Array.Empty<object>());
			}
		}

		// Token: 0x06000AA6 RID: 2726 RVA: 0x0006D7CC File Offset: 0x0006B9CC
		public void PopulateBlocksList()
		{
			this.m_listCategoryIndex = this.m_categoryIndex;
			string text = this.m_categories[this.m_categoryIndex];
			this.m_blocksList.ScrollPosition = 0f;
			this.m_blocksList.ClearItems();
			List<RecipaediaScreen.Order> orders = new List<RecipaediaScreen.Order>();
			foreach (Block item in BlocksManager.Blocks)
			{
				foreach (int creativeValue in item.GetCreativeValues())
				{
					if (string.IsNullOrEmpty(text) || item.GetCategory(creativeValue) == text)
					{
						orders.Add(new RecipaediaScreen.Order(item, item.GetDisplayOrder(creativeValue), creativeValue));
					}
				}
			}
			IOrderedEnumerable<RecipaediaScreen.Order> orderList = from o in orders
			orderby o.order
			select o;
			foreach (RecipaediaScreen.Order c in orderList)
			{
				this.m_blocksList.AddItem(c.value);
			}
		}

		// Token: 0x04000688 RID: 1672
		public ListPanelWidget m_blocksList;

		// Token: 0x04000689 RID: 1673
		public LabelWidget m_categoryLabel;

		// Token: 0x0400068A RID: 1674
		public ButtonWidget m_prevCategoryButton;

		// Token: 0x0400068B RID: 1675
		public ButtonWidget m_nextCategoryButton;

		// Token: 0x0400068C RID: 1676
		public ButtonWidget m_detailsButton;

		// Token: 0x0400068D RID: 1677
		public ButtonWidget m_recipesButton;

		// Token: 0x0400068E RID: 1678
		public Screen m_previousScreen;

		// Token: 0x0400068F RID: 1679
		public List<string> m_categories = new List<string>();

		// Token: 0x04000690 RID: 1680
		public int m_categoryIndex;

		// Token: 0x04000691 RID: 1681
		public int m_listCategoryIndex = -1;

		// Token: 0x020005AF RID: 1455
		internal class Order
		{
			// Token: 0x06002D84 RID: 11652 RVA: 0x0015F7FE File Offset: 0x0015D9FE
			public Order(Block b, int o, int v)
			{
				this.block = b;
				this.order = o;
				this.value = v;
			}

			// Token: 0x04001F13 RID: 7955
			public Block block;

			// Token: 0x04001F14 RID: 7956
			public int order;

			// Token: 0x04001F15 RID: 7957
			public int value;
		}
	}
}
