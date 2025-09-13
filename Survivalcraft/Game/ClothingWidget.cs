using System;
using System.Xml.Linq;
using Engine;
using Game.NetWork;
using Game.NetWork.Packages;

namespace Game
{
	// Token: 0x020003CD RID: 973
	public class ClothingWidget : CanvasWidget
	{
		// Token: 0x0600207C RID: 8316 RVA: 0x00124D04 File Offset: 0x00122F04
		public ClothingWidget(ComponentPlayer componentPlayer)
		{
			this.m_componentPlayer = componentPlayer;
			XElement node = ContentManager.Get<XElement>("Widgets/ClothingWidget", null);
			base.LoadContents(this, node);
			this.m_clothingStack = this.Children.Find<StackPanelWidget>("ClothingStack", true);
			this.m_inventoryGrid = this.Children.Find<GridPanelWidget>("InventoryGrid", true);
			this.m_vitalStatsButton = this.Children.Find<ButtonWidget>("VitalStatsButton", true);
			this.m_sleepButton = this.Children.Find<ButtonWidget>("SleepButton", true);
			this.m_innerClothingModelWidget = this.Children.Find<PlayerModelWidget>("InnerClothingModel", true);
			this.m_outerClothingModelWidget = this.Children.Find<PlayerModelWidget>("OuterClothingModel", true);
			for (int i = 0; i < 4; i++)
			{
				InventorySlotWidget inventorySlotWidget = new InventorySlotWidget();
				float y = float.PositiveInfinity;
				if (i == 0)
				{
					y = 68f;
				}
				if (i == 3)
				{
					y = 54f;
				}
				inventorySlotWidget.Size = new Vector2(float.PositiveInfinity, y);
				inventorySlotWidget.BevelColor = Color.Transparent;
				inventorySlotWidget.CenterColor = Color.Transparent;
				inventorySlotWidget.AssignInventorySlot(this.m_componentPlayer.ComponentClothing, i);
				inventorySlotWidget.HideEditOverlay = true;
				inventorySlotWidget.HideInteractiveOverlay = true;
				inventorySlotWidget.HideFoodOverlay = true;
				inventorySlotWidget.HideHighlightRectangle = true;
				inventorySlotWidget.HideBlockIcon = true;
				inventorySlotWidget.HideHealthBar = (this.m_componentPlayer.Project.FindSubsystem<SubsystemGameInfo>(true).WorldSettings.GameMode == GameMode.Creative);
				this.m_clothingStack.Children.Add(inventorySlotWidget);
			}
			int num = 10;
			for (int j = 0; j < this.m_inventoryGrid.RowsCount; j++)
			{
				for (int k = 0; k < this.m_inventoryGrid.ColumnsCount; k++)
				{
					InventorySlotWidget inventorySlotWidget2 = new InventorySlotWidget();
					inventorySlotWidget2.AssignInventorySlot(componentPlayer.ComponentMiner.Inventory, num++);
					this.m_inventoryGrid.Children.Add(inventorySlotWidget2);
					this.m_inventoryGrid.SetWidgetCell(inventorySlotWidget2, new Point2(k, j));
				}
			}
			this.m_innerClothingModelWidget.PlayerClass = componentPlayer.PlayerData.PlayerClass;
			this.m_innerClothingModelWidget.CharacterSkinTexture = this.m_componentPlayer.ComponentClothing.InnerClothedTexture;
			this.m_outerClothingModelWidget.PlayerClass = componentPlayer.PlayerData.PlayerClass;
			this.m_outerClothingModelWidget.OuterClothingTexture = this.m_componentPlayer.ComponentClothing.OuterClothedTexture;
		}

		// Token: 0x0600207D RID: 8317 RVA: 0x00124F64 File Offset: 0x00123164
		public override void Update()
		{
			if (this.m_vitalStatsButton.IsClicked && this.m_componentPlayer != null)
			{
				this.m_componentPlayer.ComponentGui.ModalPanelWidget = new VitalStatsWidget(this.m_componentPlayer);
			}
			if (this.m_sleepButton.IsClicked && this.m_componentPlayer != null)
			{
				if (CommonLib.WorkType == WorkType.Client)
				{
					CommonLib.Net.QueuePackage(new ComponentSleepPackage(this.m_componentPlayer.ComponentSleep, ComponentSleepPackage.EventType.SleepRequest, true, false, ""));
					return;
				}
				string reason;
				if (!this.m_componentPlayer.ComponentSleep.CanSleep(out reason))
				{
					this.m_componentPlayer.ComponentGui.DisplaySmallMessage(reason, Color.White, false, false);
					return;
				}
				this.m_componentPlayer.ComponentSleep.Sleep(true);
			}
		}

		// Token: 0x0400167E RID: 5758
		public GridPanelWidget m_inventoryGrid;

		// Token: 0x0400167F RID: 5759
		public StackPanelWidget m_clothingStack;

		// Token: 0x04001680 RID: 5760
		public ButtonWidget m_vitalStatsButton;

		// Token: 0x04001681 RID: 5761
		public ButtonWidget m_sleepButton;

		// Token: 0x04001682 RID: 5762
		public PlayerModelWidget m_innerClothingModelWidget;

		// Token: 0x04001683 RID: 5763
		public PlayerModelWidget m_outerClothingModelWidget;

		// Token: 0x04001684 RID: 5764
		public ComponentPlayer m_componentPlayer;
	}
}
