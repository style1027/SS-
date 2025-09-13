using System;
using System.Collections.Generic;
using System.Xml.Linq;
using Engine;
using GameEntitySystem;

namespace Game
{
	// Token: 0x020003D2 RID: 978
	public class CreativeInventoryWidget : CanvasWidget
	{
		// Token: 0x170004BC RID: 1212
		// (get) Token: 0x06002097 RID: 8343 RVA: 0x00125AF2 File Offset: 0x00123CF2
		public Entity Entity
		{
			get
			{
				return this.m_componentCreativeInventory.Entity;
			}
		}

		// Token: 0x170004BD RID: 1213
		// (get) Token: 0x06002098 RID: 8344 RVA: 0x00125AFF File Offset: 0x00123CFF
		public ButtonWidget PageDownButton
		{
			get
			{
				return this.m_pageDownButton;
			}
		}

		// Token: 0x170004BE RID: 1214
		// (get) Token: 0x06002099 RID: 8345 RVA: 0x00125B07 File Offset: 0x00123D07
		public ButtonWidget PageUpButton
		{
			get
			{
				return this.m_pageUpButton;
			}
		}

		// Token: 0x170004BF RID: 1215
		// (get) Token: 0x0600209A RID: 8346 RVA: 0x00125B0F File Offset: 0x00123D0F
		public LabelWidget PageLabel
		{
			get
			{
				return this.m_pageLabel;
			}
		}

		// Token: 0x0600209B RID: 8347 RVA: 0x00125B18 File Offset: 0x00123D18
		public CreativeInventoryWidget(Entity entity)
		{
			this.m_componentCreativeInventory = entity.FindComponent<ComponentCreativeInventory>(true);
			XElement node = ContentManager.Get<XElement>("Widgets/CreativeInventoryWidget", null);
			base.LoadContents(this, node);
			this.m_categoryLeftButton = this.Children.Find<ButtonWidget>("CategoryLeftButton", true);
			this.m_categoryRightButton = this.Children.Find<ButtonWidget>("CategoryRightButton", true);
			this.m_categoryButton = this.Children.Find<ButtonWidget>("CategoryButton", true);
			this.m_pageUpButton = this.Children.Find<ButtonWidget>("PageUpButton", true);
			this.m_pageDownButton = this.Children.Find<ButtonWidget>("PageDownButton", true);
			this.m_pageLabel = this.Children.Find<LabelWidget>("PageLabel", true);
			this.m_panelContainer = this.Children.Find<ContainerWidget>("PanelContainer", true);
			this.creativeInventoryPanel = new CreativeInventoryPanel(this)
			{
				IsVisible = false
			};
			this.furnitureInventoryPanel = new FurnitureInventoryPanel(this)
			{
				IsVisible = false
			};
			this.m_panelContainer.Children.Add(this.creativeInventoryPanel);
			this.m_panelContainer.Children.Add(this.furnitureInventoryPanel);
			foreach (string category in BlocksManager.Categories)
			{
				this.m_categories.Add(new CreativeInventoryWidget.Category
				{
					Name = category,
					Panel = this.creativeInventoryPanel
				});
			}
			this.m_categories.Add(new CreativeInventoryWidget.Category
			{
				Name = LanguageControl.Get(CreativeInventoryWidget.fName, 1),
				Panel = this.furnitureInventoryPanel
			});
			this.m_categories.Add(new CreativeInventoryWidget.Category
			{
				Name = LanguageControl.Get(CreativeInventoryWidget.fName, 2),
				Panel = this.creativeInventoryPanel
			});
			for (int i = 0; i < this.m_categories.Count; i++)
			{
				if (this.m_categories[i].Name == "Electrics")
				{
					this.m_categories[i].Color = new Color(128, 140, 255);
				}
				if (this.m_categories[i].Name == "Plants")
				{
					this.m_categories[i].Color = new Color(64, 160, 64);
				}
				if (this.m_categories[i].Name == "Weapons")
				{
					this.m_categories[i].Color = new Color(255, 128, 112);
				}
			}
		}

		// Token: 0x0600209C RID: 8348 RVA: 0x00125DF4 File Offset: 0x00123FF4
		public string GetCategoryName(int index)
		{
			return this.m_categories[index].Name;
		}

		// Token: 0x0600209D RID: 8349 RVA: 0x00125E08 File Offset: 0x00124008
		public override void Update()
		{
			if (this.m_categoryLeftButton.IsClicked || base.Input.Left)
			{
				ComponentCreativeInventory componentCreativeInventory = this.m_componentCreativeInventory;
				int categoryIndex = componentCreativeInventory.CategoryIndex - 1;
				componentCreativeInventory.CategoryIndex = categoryIndex;
			}
			if (this.m_categoryRightButton.IsClicked || base.Input.Right)
			{
				ComponentCreativeInventory componentCreativeInventory2 = this.m_componentCreativeInventory;
				int categoryIndex = componentCreativeInventory2.CategoryIndex + 1;
				componentCreativeInventory2.CategoryIndex = categoryIndex;
			}
			if (this.m_categoryButton.IsClicked)
			{
				ComponentPlayer componentPlayer = this.Entity.FindComponent<ComponentPlayer>();
				if (componentPlayer != null)
				{
					DialogsManager.ShowDialog(componentPlayer.GuiWidget, new ListSelectionDialog(string.Empty, this.m_categories, 56f, (object c) => new LabelWidget
					{
						Text = LanguageControl.Get(new string[]
						{
							"BlocksManager",
							((CreativeInventoryWidget.Category)c).Name
						}),
						Color = ((CreativeInventoryWidget.Category)c).Color,
						HorizontalAlignment = WidgetAlignment.Center,
						VerticalAlignment = WidgetAlignment.Center
					}, delegate(object c)
					{
						if (c != null)
						{
							this.m_componentCreativeInventory.CategoryIndex = this.m_categories.IndexOf((CreativeInventoryWidget.Category)c);
						}
					}));
				}
			}
			this.m_componentCreativeInventory.CategoryIndex = MathUtils.Clamp(this.m_componentCreativeInventory.CategoryIndex, 0, this.m_categories.Count - 1);
			this.m_categoryButton.Text = LanguageControl.Get(new string[]
			{
				"BlocksManager",
				this.m_categories[this.m_componentCreativeInventory.CategoryIndex].Name
			});
			this.m_categoryLeftButton.IsEnabled = (this.m_componentCreativeInventory.CategoryIndex > 0);
			this.m_categoryRightButton.IsEnabled = (this.m_componentCreativeInventory.CategoryIndex < this.m_categories.Count - 1);
			if (this.m_componentCreativeInventory.CategoryIndex != this.m_activeCategoryIndex)
			{
				foreach (CreativeInventoryWidget.Category category in this.m_categories)
				{
					category.Panel.IsVisible = false;
				}
				this.m_categories[this.m_componentCreativeInventory.CategoryIndex].Panel.IsVisible = true;
				this.m_activeCategoryIndex = this.m_componentCreativeInventory.CategoryIndex;
			}
		}

		// Token: 0x04001697 RID: 5783
		public List<CreativeInventoryWidget.Category> m_categories = new List<CreativeInventoryWidget.Category>();

		// Token: 0x04001698 RID: 5784
		public int m_activeCategoryIndex = -1;

		// Token: 0x04001699 RID: 5785
		public ComponentCreativeInventory m_componentCreativeInventory;

		// Token: 0x0400169A RID: 5786
		public ButtonWidget m_pageUpButton;

		// Token: 0x0400169B RID: 5787
		public ButtonWidget m_pageDownButton;

		// Token: 0x0400169C RID: 5788
		public LabelWidget m_pageLabel;

		// Token: 0x0400169D RID: 5789
		public ButtonWidget m_categoryLeftButton;

		// Token: 0x0400169E RID: 5790
		public ButtonWidget m_categoryRightButton;

		// Token: 0x0400169F RID: 5791
		public static string fName = "CreativeInventoryWidget";

		// Token: 0x040016A0 RID: 5792
		public ButtonWidget m_categoryButton;

		// Token: 0x040016A1 RID: 5793
		public ContainerWidget m_panelContainer;

		// Token: 0x040016A2 RID: 5794
		public FurnitureInventoryPanel furnitureInventoryPanel;

		// Token: 0x040016A3 RID: 5795
		public CreativeInventoryPanel creativeInventoryPanel;

		// Token: 0x02000717 RID: 1815
		public class Category
		{
			// Token: 0x040023C4 RID: 9156
			public string Name;

			// Token: 0x040023C5 RID: 9157
			public Color Color = Color.White;

			// Token: 0x040023C6 RID: 9158
			public ContainerWidget Panel;
		}
	}
}
