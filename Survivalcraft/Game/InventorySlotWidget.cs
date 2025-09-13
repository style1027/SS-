using System;
using System.Linq;
using System.Xml.Linq;
using Engine;
using Engine.Graphics;
using Engine.Media;
using Game.NetWork;
using Game.NetWork.Packages;
using GameEntitySystem;

namespace Game
{
	// Token: 0x020003E3 RID: 995
	public class InventorySlotWidget : CanvasWidget, IDragTargetWidget
	{
		// Token: 0x170004E1 RID: 1249
		// (get) Token: 0x06002138 RID: 8504 RVA: 0x0012C5CD File Offset: 0x0012A7CD
		// (set) Token: 0x06002139 RID: 8505 RVA: 0x0012C5D5 File Offset: 0x0012A7D5
		public bool HideBlockIcon { get; set; }

		// Token: 0x170004E2 RID: 1250
		// (get) Token: 0x0600213A RID: 8506 RVA: 0x0012C5DE File Offset: 0x0012A7DE
		// (set) Token: 0x0600213B RID: 8507 RVA: 0x0012C5E6 File Offset: 0x0012A7E6
		public bool HideEditOverlay { get; set; }

		// Token: 0x170004E3 RID: 1251
		// (get) Token: 0x0600213C RID: 8508 RVA: 0x0012C5EF File Offset: 0x0012A7EF
		// (set) Token: 0x0600213D RID: 8509 RVA: 0x0012C5F7 File Offset: 0x0012A7F7
		public bool HideInteractiveOverlay { get; set; }

		// Token: 0x170004E4 RID: 1252
		// (get) Token: 0x0600213E RID: 8510 RVA: 0x0012C600 File Offset: 0x0012A800
		// (set) Token: 0x0600213F RID: 8511 RVA: 0x0012C608 File Offset: 0x0012A808
		public bool HideFoodOverlay { get; set; }

		// Token: 0x170004E5 RID: 1253
		// (get) Token: 0x06002140 RID: 8512 RVA: 0x0012C611 File Offset: 0x0012A811
		// (set) Token: 0x06002141 RID: 8513 RVA: 0x0012C619 File Offset: 0x0012A819
		public bool HideHighlightRectangle { get; set; }

		// Token: 0x170004E6 RID: 1254
		// (get) Token: 0x06002142 RID: 8514 RVA: 0x0012C622 File Offset: 0x0012A822
		// (set) Token: 0x06002143 RID: 8515 RVA: 0x0012C62A File Offset: 0x0012A82A
		public bool HideHealthBar { get; set; }

		// Token: 0x170004E7 RID: 1255
		// (get) Token: 0x06002144 RID: 8516 RVA: 0x0012C633 File Offset: 0x0012A833
		// (set) Token: 0x06002145 RID: 8517 RVA: 0x0012C63B File Offset: 0x0012A83B
		public bool ProcessingOnly { get; set; }

		// Token: 0x170004E8 RID: 1256
		// (get) Token: 0x06002146 RID: 8518 RVA: 0x0012C644 File Offset: 0x0012A844
		// (set) Token: 0x06002147 RID: 8519 RVA: 0x0012C651 File Offset: 0x0012A851
		public Color CenterColor
		{
			get
			{
				return this.m_rectangleWidget.CenterColor;
			}
			set
			{
				this.m_rectangleWidget.CenterColor = value;
			}
		}

		// Token: 0x170004E9 RID: 1257
		// (get) Token: 0x06002148 RID: 8520 RVA: 0x0012C65F File Offset: 0x0012A85F
		// (set) Token: 0x06002149 RID: 8521 RVA: 0x0012C66C File Offset: 0x0012A86C
		public Color BevelColor
		{
			get
			{
				return this.m_rectangleWidget.BevelColor;
			}
			set
			{
				this.m_rectangleWidget.BevelColor = value;
			}
		}

		// Token: 0x170004EA RID: 1258
		// (get) Token: 0x0600214A RID: 8522 RVA: 0x0012C67A File Offset: 0x0012A87A
		// (set) Token: 0x0600214B RID: 8523 RVA: 0x0012C687 File Offset: 0x0012A887
		public Matrix? CustomViewMatrix
		{
			get
			{
				return this.m_blockIconWidget.CustomViewMatrix;
			}
			set
			{
				this.m_blockIconWidget.CustomViewMatrix = value;
			}
		}

		// Token: 0x170004EB RID: 1259
		// (get) Token: 0x0600214C RID: 8524 RVA: 0x0012C698 File Offset: 0x0012A898
		public GameWidget GameWidget
		{
			get
			{
				if (this.m_gameWidget == null)
				{
					for (ContainerWidget parentWidget = base.ParentWidget; parentWidget != null; parentWidget = parentWidget.ParentWidget)
					{
						GameWidget gameWidget = parentWidget as GameWidget;
						if (gameWidget != null)
						{
							this.m_gameWidget = gameWidget;
							break;
						}
					}
				}
				return this.m_gameWidget;
			}
		}

		// Token: 0x170004EC RID: 1260
		// (get) Token: 0x0600214D RID: 8525 RVA: 0x0012C6D9 File Offset: 0x0012A8D9
		public DragHostWidget DragHostWidget
		{
			get
			{
				if (this.m_dragHostWidget == null)
				{
					this.m_dragHostWidget = ((this.GameWidget != null) ? this.GameWidget.Children.Find<DragHostWidget>(false) : null);
				}
				return this.m_dragHostWidget;
			}
		}

		// Token: 0x0600214E RID: 8526 RVA: 0x0012C70C File Offset: 0x0012A90C
		public InventorySlotWidget()
		{
			base.Size = new Vector2(72f, 72f);
			WidgetsList children = this.Children;
			Widget[] array = new Widget[7];
			BevelledRectangleWidget obj = new BevelledRectangleWidget
			{
				BevelSize = -2f,
				DirectionalLight = 0.15f,
				CenterColor = Color.Transparent
			};
			BevelledRectangleWidget bevelledRectangleWidget = obj;
			this.m_rectangleWidget = obj;
			array[0] = bevelledRectangleWidget;
			RectangleWidget obj2 = new RectangleWidget
			{
				FillColor = Color.Transparent,
				OutlineColor = Color.Transparent
			};
			RectangleWidget rectangleWidget = obj2;
			this.m_highlightWidget = obj2;
			array[1] = rectangleWidget;
			BlockIconWidget obj3 = new BlockIconWidget
			{
				HorizontalAlignment = WidgetAlignment.Center,
				VerticalAlignment = WidgetAlignment.Center,
				Margin = new Vector2(2f, 2f)
			};
			BlockIconWidget blockIconWidget = obj3;
			this.m_blockIconWidget = obj3;
			array[2] = blockIconWidget;
			LabelWidget obj4 = new LabelWidget
			{
				Font = ContentManager.Get<BitmapFont>("Fonts/Pericles", null),
				FontScale = 1f,
				HorizontalAlignment = WidgetAlignment.Far,
				VerticalAlignment = WidgetAlignment.Far,
				Margin = new Vector2(6f, 2f)
			};
			LabelWidget labelWidget = obj4;
			this.m_countWidget = obj4;
			array[3] = labelWidget;
			ValueBarWidget obj5 = new ValueBarWidget
			{
				LayoutDirection = LayoutDirection.Vertical,
				HorizontalAlignment = WidgetAlignment.Near,
				VerticalAlignment = WidgetAlignment.Far,
				BarsCount = 3,
				FlipDirection = true,
				LitBarColor = new Color(32, 128, 0),
				UnlitBarColor = new Color(24, 24, 24, 64),
				BarSize = new Vector2(12f, 12f),
				BarSubtexture = ContentManager.Get<Subtexture>("Textures/Atlas/ProgressBar", null),
				Margin = new Vector2(4f, 4f)
			};
			ValueBarWidget valueBarWidget = obj5;
			this.m_healthBarWidget = obj5;
			array[4] = valueBarWidget;
			StackPanelWidget obj6 = new StackPanelWidget
			{
				Direction = LayoutDirection.Horizontal,
				HorizontalAlignment = WidgetAlignment.Far,
				Margin = new Vector2(3f, 3f)
			};
			WidgetsList children2 = obj6.Children;
			RectangleWidget obj7 = new RectangleWidget
			{
				Subtexture = ContentManager.Get<Subtexture>("Textures/Atlas/InteractiveItemOverlay", null),
				Size = new Vector2(13f, 14f),
				FillColor = new Color(160, 160, 160),
				OutlineColor = Color.Transparent
			};
			rectangleWidget = obj7;
			this.m_interactiveOverlayWidget = obj7;
			children2.Add(rectangleWidget);
			WidgetsList children3 = obj6.Children;
			RectangleWidget obj8 = new RectangleWidget
			{
				Subtexture = ContentManager.Get<Subtexture>("Textures/Atlas/EditItemOverlay", null),
				Size = new Vector2(12f, 14f),
				FillColor = new Color(160, 160, 160),
				OutlineColor = Color.Transparent
			};
			rectangleWidget = obj8;
			this.m_editOverlayWidget = obj8;
			children3.Add(rectangleWidget);
			WidgetsList children4 = obj6.Children;
			RectangleWidget obj9 = new RectangleWidget
			{
				Subtexture = ContentManager.Get<Subtexture>("Textures/Atlas/FoodItemOverlay", null),
				Size = new Vector2(11f, 14f),
				FillColor = new Color(160, 160, 160),
				OutlineColor = Color.Transparent
			};
			rectangleWidget = obj9;
			this.m_foodOverlayWidget = obj9;
			children4.Add(rectangleWidget);
			array[5] = obj6;
			LabelWidget obj10 = new LabelWidget
			{
				Text = "Split",
				Font = ContentManager.Get<BitmapFont>("Fonts/Pericles", null),
				Color = new Color(255, 64, 0),
				HorizontalAlignment = WidgetAlignment.Near,
				VerticalAlignment = WidgetAlignment.Near,
				Margin = new Vector2(2f, 0f)
			};
			labelWidget = obj10;
			this.m_splitLabelWidget = obj10;
			array[6] = labelWidget;
			children.Add(array);
		}

		// Token: 0x0600214F RID: 8527 RVA: 0x0012CACC File Offset: 0x0012ACCC
		public void AssignInventorySlot(IInventory inventory, int slotIndex)
		{
			this.m_inventory = inventory;
			this.m_slotIndex = slotIndex;
			this.m_subsystemTerrain = ((inventory != null) ? inventory.Project.FindSubsystem<SubsystemTerrain>(true) : null);
			this.m_componentPlayer = ((inventory is Component) ? ((Component)inventory).Entity.FindComponent<ComponentPlayer>() : null);
			this.m_blockIconWidget.DrawBlockEnvironmentData.SubsystemTerrain = this.m_subsystemTerrain;
			this.UpdateEnvironmentData(this.m_blockIconWidget.DrawBlockEnvironmentData);
		}

		// Token: 0x06002150 RID: 8528 RVA: 0x0012CB48 File Offset: 0x0012AD48
		public override void Update()
		{
			if (this.m_inventory == null || this.DragHostWidget == null)
			{
				return;
			}
			WidgetInput input = base.Input;
			ComponentPlayer viewPlayer = this.GetViewPlayer();
			int slotValue = this.m_inventory.GetSlotValue(this.m_slotIndex);
			int num = Terrain.ExtractContents(slotValue);
			Block block = BlocksManager.Blocks[num];
			this.UpdateEnvironmentData(this.m_blockIconWidget.DrawBlockEnvironmentData);
			if (this.m_componentPlayer != null)
			{
				this.m_blockIconWidget.DrawBlockEnvironmentData.InWorldMatrix = this.m_componentPlayer.ComponentBody.Matrix;
			}
			if (this.m_focus && input.Press == null)
			{
				this.m_focus = false;
			}
			else if (input.Tap != null && base.HitTestGlobal(input.Tap.Value, null) == this)
			{
				this.m_focus = true;
			}
			if (input.SpecialClick != null && base.HitTestGlobal(input.SpecialClick.Value.Start, null) == this && base.HitTestGlobal(input.SpecialClick.Value.End, null) == this)
			{
				IInventory inventory = null;
				foreach (InventorySlotWidget item in ((ContainerWidget)base.RootWidget).AllChildren.OfType<InventorySlotWidget>())
				{
					if (item.m_inventory != null && item.m_inventory != this.m_inventory && item.Input == base.Input && item.IsEnabledGlobal && item.IsVisibleGlobal)
					{
						inventory = item.m_inventory;
						break;
					}
				}
				if (inventory != null)
				{
					int num2 = ComponentInventoryBase.FindAcquireSlotForItem(inventory, slotValue);
					if (num2 >= 0)
					{
						InventorySlotWidget.HandleMoveItem(this.m_inventory, this.m_slotIndex, inventory, num2, this.m_inventory.GetSlotCount(this.m_slotIndex));
					}
				}
			}
			if (input.Click != null && base.HitTestGlobal(input.Click.Value.Start, null) == this && base.HitTestGlobal(input.Click.Value.End, null) == this)
			{
				bool flag = false;
				if (viewPlayer != null)
				{
					if (viewPlayer.ComponentInput.SplitSourceInventory == this.m_inventory && viewPlayer.ComponentInput.SplitSourceSlotIndex == this.m_slotIndex)
					{
						viewPlayer.ComponentInput.SetSplitSourceInventoryAndSlot(null, -1);
						flag = true;
					}
					else if (viewPlayer.ComponentInput.SplitSourceInventory != null)
					{
						flag = InventorySlotWidget.HandleMoveItem(viewPlayer.ComponentInput.SplitSourceInventory, viewPlayer.ComponentInput.SplitSourceSlotIndex, this.m_inventory, this.m_slotIndex, 1);
						AudioManager.PlaySound("Audio/UI/ButtonClick", 1f, 0f, 0f);
					}
				}
				if (!flag && this.m_inventory.ActiveSlotIndex != this.m_slotIndex && this.m_slotIndex < 10)
				{
					this.m_inventory.ActiveSlotIndex = this.m_slotIndex;
					if (this.m_inventory.ActiveSlotIndex == this.m_slotIndex)
					{
						AudioManager.PlaySound("Audio/UI/ButtonClick", 1f, 0f, 0f);
					}
				}
			}
			if (!this.m_focus || this.ProcessingOnly || viewPlayer == null)
			{
				return;
			}
			Vector2? hold = input.Hold;
			if (hold != null && base.HitTestGlobal(hold.Value, null) == this && !this.DragHostWidget.IsDragInProgress && this.m_inventory.GetSlotCount(this.m_slotIndex) > 0 && (viewPlayer.ComponentInput.SplitSourceInventory != this.m_inventory || viewPlayer.ComponentInput.SplitSourceSlotIndex != this.m_slotIndex))
			{
				input.Clear();
				viewPlayer.ComponentInput.SetSplitSourceInventoryAndSlot(this.m_inventory, this.m_slotIndex);
				AudioManager.PlaySound("Audio/UI/ButtonClick", 1f, 0f, 0f);
			}
			Vector2? drag = input.Drag;
			if (drag == null || base.HitTestGlobal(drag.Value, null) != this || this.DragHostWidget.IsDragInProgress)
			{
				return;
			}
			int slotCount = this.m_inventory.GetSlotCount(this.m_slotIndex);
			if (slotCount > 0)
			{
				DragMode dragMode = input.DragMode;
				if (viewPlayer.ComponentInput.SplitSourceInventory == this.m_inventory && viewPlayer.ComponentInput.SplitSourceSlotIndex == this.m_slotIndex)
				{
					dragMode = DragMode.SingleItem;
				}
				int num3 = (dragMode != DragMode.AllItems) ? 1 : slotCount;
				SubsystemTerrain subsystemTerrain = this.m_inventory.Project.FindSubsystem<SubsystemTerrain>();
				ContainerWidget containerWidget = (ContainerWidget)Widget.LoadWidget(null, ContentManager.Get<XElement>("Widgets/InventoryDragWidget", null), null);
				containerWidget.Children.Find<BlockIconWidget>("InventoryDragWidget.Icon", true).Value = Terrain.ReplaceLight(slotValue, 15);
				containerWidget.Children.Find<BlockIconWidget>("InventoryDragWidget.Icon", true).DrawBlockEnvironmentData.SubsystemTerrain = subsystemTerrain;
				containerWidget.Children.Find<LabelWidget>("InventoryDragWidget.Name", true).Text = block.GetDisplayName(subsystemTerrain, slotValue);
				containerWidget.Children.Find<LabelWidget>("InventoryDragWidget.Count", true).Text = num3.ToString();
				containerWidget.Children.Find<LabelWidget>("InventoryDragWidget.Count", true).IsVisible = (!(this.m_inventory is ComponentCreativeInventory) && !(this.m_inventory is ComponentFurnitureInventory));
				this.UpdateEnvironmentData(containerWidget.Children.Find<BlockIconWidget>("InventoryDragWidget.Icon", true).DrawBlockEnvironmentData);
				this.DragHostWidget.BeginDrag(containerWidget, new InventoryDragData
				{
					Inventory = this.m_inventory,
					SlotIndex = this.m_slotIndex,
					DragMode = dragMode
				}, delegate
				{
					this.m_dragMode = null;
				});
				this.m_dragMode = new DragMode?(dragMode);
			}
		}

		// Token: 0x06002151 RID: 8529 RVA: 0x0012D110 File Offset: 0x0012B310
		public override void MeasureOverride(Vector2 parentAvailableSize)
		{
			if (this.m_inventory != null)
			{
				bool flag = this.m_inventory is ComponentCreativeInventory || this.m_inventory is ComponentFurnitureInventory;
				int num = this.m_inventory.GetSlotCount(this.m_slotIndex);
				if (!flag && this.m_dragMode != null)
				{
					num = ((this.m_dragMode.Value != DragMode.AllItems) ? MathUtils.Max(num - 1, 0) : 0);
				}
				this.m_rectangleWidget.IsVisible = true;
				if (num > 0)
				{
					int slotValue = this.m_inventory.GetSlotValue(this.m_slotIndex);
					int num2 = Terrain.ExtractContents(slotValue);
					Block block = BlocksManager.Blocks[num2];
					bool flag2 = block.GetRotPeriod(slotValue) > 0 && block.GetDamage(slotValue) > 0;
					this.m_blockIconWidget.Value = Terrain.ReplaceLight(slotValue, 15);
					this.m_blockIconWidget.IsVisible = !this.HideBlockIcon;
					if (num != this.m_lastCount)
					{
						this.m_countWidget.Text = num.ToString();
						this.m_lastCount = num;
					}
					this.m_countWidget.IsVisible = (num > 1 && !flag);
					this.m_editOverlayWidget.IsVisible = (!this.HideEditOverlay && block.IsEditable);
					this.m_interactiveOverlayWidget.IsVisible = (!this.HideInteractiveOverlay && ((this.m_subsystemTerrain != null) ? block.IsInteractive(this.m_subsystemTerrain, slotValue) : block.DefaultIsInteractive));
					this.m_foodOverlayWidget.IsVisible = (!this.HideFoodOverlay && block.GetRotPeriod(slotValue) > 0);
					this.m_foodOverlayWidget.FillColor = (flag2 ? new Color(128, 64, 0) : new Color(160, 160, 160));
					if (!flag && !this.HideHealthBar && block.Durability >= 0)
					{
						int damage = block.GetDamage(slotValue);
						this.m_healthBarWidget.IsVisible = true;
						this.m_healthBarWidget.Value = (float)(block.Durability - damage) / (float)block.Durability;
					}
					else
					{
						this.m_healthBarWidget.IsVisible = false;
					}
				}
				else
				{
					this.m_blockIconWidget.IsVisible = false;
					this.m_countWidget.IsVisible = false;
					this.m_healthBarWidget.IsVisible = false;
					this.m_editOverlayWidget.IsVisible = false;
					this.m_interactiveOverlayWidget.IsVisible = false;
					this.m_foodOverlayWidget.IsVisible = false;
				}
				this.m_highlightWidget.IsVisible = !this.HideHighlightRectangle;
				this.m_highlightWidget.OutlineColor = Color.Transparent;
				this.m_highlightWidget.FillColor = Color.Transparent;
				this.m_splitLabelWidget.IsVisible = false;
				if (this.m_slotIndex == this.m_inventory.ActiveSlotIndex)
				{
					this.m_highlightWidget.OutlineColor = new Color(0, 0, 0);
					this.m_highlightWidget.FillColor = new Color(0, 0, 0, 80);
				}
				if (this.IsSplitMode())
				{
					this.m_highlightWidget.OutlineColor = new Color(255, 64, 0);
					this.m_splitLabelWidget.IsVisible = true;
				}
			}
			else
			{
				this.m_rectangleWidget.IsVisible = false;
				this.m_highlightWidget.IsVisible = false;
				this.m_blockIconWidget.IsVisible = false;
				this.m_countWidget.IsVisible = false;
				this.m_healthBarWidget.IsVisible = false;
				this.m_editOverlayWidget.IsVisible = false;
				this.m_interactiveOverlayWidget.IsVisible = false;
				this.m_foodOverlayWidget.IsVisible = false;
				this.m_splitLabelWidget.IsVisible = false;
			}
			base.IsDrawRequired = (this.m_inventoryDragData != null);
			base.MeasureOverride(parentAvailableSize);
		}

		// Token: 0x06002152 RID: 8530 RVA: 0x0012D4A8 File Offset: 0x0012B6A8
		public override void Draw(Widget.DrawContext dc)
		{
			if (this.m_inventory != null && this.m_inventoryDragData != null)
			{
				int slotValue = this.m_inventoryDragData.Inventory.GetSlotValue(this.m_inventoryDragData.SlotIndex);
				if (this.m_inventory.GetSlotProcessCapacity(this.m_slotIndex, slotValue) >= 0 || this.m_inventory.GetSlotCapacity(this.m_slotIndex, slotValue) > 0)
				{
					float num = 80f * base.GlobalTransform.Right.Length();
					Vector2 center = Vector2.Transform(base.ActualSize / 2f, base.GlobalTransform);
					FlatBatch2D flatBatch2D = dc.PrimitivesRenderer2D.FlatBatch(100, null, null, null);
					flatBatch2D.QueueEllipse(center, new Vector2(num), 0f, new Color(0, 0, 0, 96) * base.GlobalColorTransform, 64, 0f, 6.2831855f);
					flatBatch2D.QueueEllipse(center, new Vector2(num - 0.5f), 0f, new Color(0, 0, 0, 64) * base.GlobalColorTransform, 64, 0f, 6.2831855f);
					flatBatch2D.QueueEllipse(center, new Vector2(num + 0.5f), 0f, new Color(0, 0, 0, 48) * base.GlobalColorTransform, 64, 0f, 6.2831855f);
					flatBatch2D.QueueDisc(center, new Vector2(num), 0f, new Color(0, 0, 0, 48) * base.GlobalColorTransform, 64, 0f, 6.2831855f);
				}
			}
			this.m_inventoryDragData = null;
		}

		// Token: 0x06002153 RID: 8531 RVA: 0x0012D63F File Offset: 0x0012B83F
		public void DragOver(Widget dragWidget, object data)
		{
			this.m_inventoryDragData = (data as InventoryDragData);
		}

		// Token: 0x06002154 RID: 8532 RVA: 0x0012D650 File Offset: 0x0012B850
		public void DragDrop(Widget dragWidget, object data)
		{
			InventoryDragData inventoryDragData = data as InventoryDragData;
			if (this.m_inventory != null && inventoryDragData != null)
			{
				InventorySlotWidget.HandleDragDrop(inventoryDragData.Inventory, inventoryDragData.SlotIndex, inventoryDragData.DragMode, this.m_inventory, this.m_slotIndex, this.ProcessingOnly, this.m_componentPlayer);
			}
		}

		// Token: 0x06002155 RID: 8533 RVA: 0x0012D69F File Offset: 0x0012B89F
		public ComponentPlayer GetViewPlayer()
		{
			if (this.GameWidget == null)
			{
				return null;
			}
			return this.GameWidget.PlayerData.ComponentPlayer;
		}

		// Token: 0x06002156 RID: 8534 RVA: 0x0012D6BC File Offset: 0x0012B8BC
		public bool IsSplitMode()
		{
			ComponentPlayer viewPlayer = this.GetViewPlayer();
			return viewPlayer != null && (this.m_inventory != null && this.m_inventory == viewPlayer.ComponentInput.SplitSourceInventory) && this.m_slotIndex == viewPlayer.ComponentInput.SplitSourceSlotIndex;
		}

		// Token: 0x06002157 RID: 8535 RVA: 0x0012D708 File Offset: 0x0012B908
		public static bool HandleMoveItem(IInventory sourceInventory, int sourceSlotIndex, IInventory targetInventory, int targetSlotIndex, int count)
		{
			int slotValue = sourceInventory.GetSlotValue(sourceSlotIndex);
			int slotValue2 = targetInventory.GetSlotValue(targetSlotIndex);
			int slotCount = sourceInventory.GetSlotCount(sourceSlotIndex);
			int slotCount2 = targetInventory.GetSlotCount(targetSlotIndex);
			bool flag = sourceInventory.Project.FindSubsystem<SubsystemGameInfo>().WorldSettings.IsBlockDiable(slotValue);
			if (flag)
			{
				Component component = sourceInventory as Component;
				if (component != null)
				{
					ComponentPlayer player = component.Entity.FindComponent<ComponentPlayer>();
					if (player != null)
					{
						player.ComponentGui.DisplaySmallMessage("此物品已被禁用", Color.Red, false, true);
					}
				}
				return false;
			}
			InventorySlot sourceInventorySlot = new InventorySlot();
			sourceInventorySlot.inventoryId = sourceInventory.Id;
			sourceInventorySlot.slotIndex = sourceSlotIndex;
			InventorySlot targetInventorySlot = new InventorySlot();
			targetInventorySlot.inventoryId = targetInventory.Id;
			targetInventorySlot.slotIndex = targetSlotIndex;
			targetInventorySlot.count = count;
			if (CommonLib.WorkType == WorkType.Client)
			{
				IPackage package = new ComponentInventoryPackage(sourceInventorySlot, targetInventorySlot, ComponentInventoryPackage.EventType.HandleMoveItem);
				CommonLib.Net.QueuePackage(package);
			}
			if (slotCount2 == 0 || slotValue == slotValue2)
			{
				int num = MathUtils.Min(targetInventory.GetSlotCapacity(targetSlotIndex, slotValue) - slotCount2, slotCount, count);
				if (num > 0)
				{
					int count2 = sourceInventory.RemoveSlotItems(sourceSlotIndex, num);
					targetInventory.AddSlotItems(targetSlotIndex, slotValue, count2);
					return true;
				}
			}
			return false;
		}

		// Token: 0x06002158 RID: 8536 RVA: 0x0012D824 File Offset: 0x0012BA24
		public static bool HandleDragDrop(IInventory sourceInventory, int sourceSlotIndex, DragMode dragMode, IInventory targetInventory, int targetSlotIndex, bool processingOnly, ComponentPlayer componentPlayer = null)
		{
			int sourceValue = sourceInventory.GetSlotValue(sourceSlotIndex);
			int targetValue = targetInventory.GetSlotValue(targetSlotIndex);
			int sourceCount = sourceInventory.GetSlotCount(sourceSlotIndex);
			int targetCount = targetInventory.GetSlotCount(targetSlotIndex);
			int slotCapacity = targetInventory.GetSlotCapacity(targetSlotIndex, sourceValue);
			int slotProcessCapacity = targetInventory.GetSlotProcessCapacity(targetSlotIndex, sourceValue);
			bool flagx = sourceInventory.Project.FindSubsystem<SubsystemGameInfo>().WorldSettings.IsBlockDiable(sourceValue);
			if (flagx)
			{
				Component component = sourceInventory as Component;
				if (component != null)
				{
					ComponentPlayer player = component.Entity.FindComponent<ComponentPlayer>();
					if (player != null)
					{
						player.ComponentGui.DisplaySmallMessage("此物品已被禁用", Color.Red, false, true);
					}
				}
				return false;
			}
			InventorySlot sourceInventorySlot = new InventorySlot();
			sourceInventorySlot.inventoryId = sourceInventory.Id;
			sourceInventorySlot.slotIndex = sourceSlotIndex;
			InventorySlot targetInventorySlot = new InventorySlot();
			targetInventorySlot.inventoryId = targetInventory.Id;
			targetInventorySlot.slotIndex = targetSlotIndex;
			if (CommonLib.WorkType == WorkType.Client)
			{
				ComponentInventoryPackage package = new ComponentInventoryPackage(sourceInventorySlot, targetInventorySlot, ComponentInventoryPackage.EventType.HandleDragDrop);
				package.m_dragMode = dragMode;
				package.m_processingOnly = processingOnly;
				CommonLib.Net.QueuePackage(package);
			}
			if (dragMode == DragMode.SingleItem)
			{
				sourceCount = MathUtils.Min(sourceCount, 1);
			}
			bool flag = false;
			if (slotProcessCapacity > 0)
			{
				int num6 = MathUtils.Min(sourceCount, slotProcessCapacity);
				int processCount = sourceInventory.RemoveSlotItems(sourceSlotIndex, num6);
				int processedValue;
				int processedCount;
				targetInventory.ProcessSlotItems(sourceInventory, sourceSlotIndex, targetSlotIndex, sourceValue, sourceCount, processCount, out processedValue, out processedCount);
				if (processedValue != 0 && processedCount != 0)
				{
					int count = MathUtils.Min(sourceInventory.GetSlotCapacity(sourceSlotIndex, processedValue), processedCount);
					sourceInventory.AddSlotItems(sourceSlotIndex, processedValue, count);
				}
				flag = true;
			}
			else if (!processingOnly && (targetCount == 0 || sourceValue == targetValue) && targetCount < slotCapacity)
			{
				int num7 = MathUtils.Min(slotCapacity - targetCount, sourceCount);
				if (num7 > 0)
				{
					int count2 = sourceInventory.RemoveSlotItems(sourceSlotIndex, num7);
					targetInventory.AddSlotItems(targetSlotIndex, sourceValue, count2);
					flag = true;
				}
			}
			else if (!processingOnly && targetInventory.GetSlotCapacity(targetSlotIndex, sourceValue) >= sourceCount && sourceInventory.GetSlotCapacity(sourceSlotIndex, targetValue) >= targetCount && sourceInventory.GetSlotCount(sourceSlotIndex) == sourceCount)
			{
				int count3 = targetInventory.RemoveSlotItems(targetSlotIndex, targetCount);
				int count4 = sourceInventory.RemoveSlotItems(sourceSlotIndex, sourceCount);
				targetInventory.AddSlotItems(targetSlotIndex, sourceValue, count4);
				sourceInventory.AddSlotItems(sourceSlotIndex, targetValue, count3);
				flag = true;
			}
			if (flag && componentPlayer != null && componentPlayer.PlayerData.IsMainPlayer)
			{
				AudioManager.PlaySound("Audio/UI/ItemMoved", 1f, 0f, 0f);
			}
			return flag;
		}

		// Token: 0x06002159 RID: 8537 RVA: 0x0012DA4E File Offset: 0x0012BC4E
		public void DragOut(Widget dragWidget, object data)
		{
		}

		// Token: 0x0600215A RID: 8538 RVA: 0x0012DA50 File Offset: 0x0012BC50
		public void DragIn(Widget dragWidget, object data)
		{
		}

		// Token: 0x0600215B RID: 8539 RVA: 0x0012DA54 File Offset: 0x0012BC54
		private void UpdateEnvironmentData(DrawBlockEnvironmentData environmentData)
		{
			environmentData.SubsystemTerrain = this.m_subsystemTerrain;
			if (!(this.m_inventory is Component))
			{
				return;
			}
			Component component = (Component)this.m_inventory;
			ComponentFrame componentFrame = component.Entity.FindComponent<ComponentFrame>();
			if (componentFrame != null)
			{
				Point3 point = Terrain.ToCell(componentFrame.Position);
				environmentData.InWorldMatrix = componentFrame.Matrix;
				environmentData.Temperature = this.m_subsystemTerrain.Terrain.GetSeasonalTemperature(point.X, point.Z);
				environmentData.Humidity = this.m_subsystemTerrain.Terrain.GetSeasonalHumidity(point.X, point.Z);
				return;
			}
			ComponentBlockEntity componentBlockEntity = component.Entity.FindComponent<ComponentBlockEntity>();
			if (componentBlockEntity != null)
			{
				Point3 coordinates = componentBlockEntity.Coordinates;
				environmentData.InWorldMatrix = Matrix.Identity;
				environmentData.Temperature = this.m_subsystemTerrain.Terrain.GetSeasonalTemperature(coordinates.X, coordinates.Z);
				environmentData.Humidity = this.m_subsystemTerrain.Terrain.GetSeasonalHumidity(coordinates.X, coordinates.Z);
			}
		}

		// Token: 0x0400170A RID: 5898
		public BevelledRectangleWidget m_rectangleWidget;

		// Token: 0x0400170B RID: 5899
		public RectangleWidget m_highlightWidget;

		// Token: 0x0400170C RID: 5900
		public BlockIconWidget m_blockIconWidget;

		// Token: 0x0400170D RID: 5901
		public LabelWidget m_countWidget;

		// Token: 0x0400170E RID: 5902
		public ValueBarWidget m_healthBarWidget;

		// Token: 0x0400170F RID: 5903
		public RectangleWidget m_editOverlayWidget;

		// Token: 0x04001710 RID: 5904
		public RectangleWidget m_interactiveOverlayWidget;

		// Token: 0x04001711 RID: 5905
		public RectangleWidget m_foodOverlayWidget;

		// Token: 0x04001712 RID: 5906
		public LabelWidget m_splitLabelWidget;

		// Token: 0x04001713 RID: 5907
		public GameWidget m_gameWidget;

		// Token: 0x04001714 RID: 5908
		public DragHostWidget m_dragHostWidget;

		// Token: 0x04001715 RID: 5909
		public IInventory m_inventory;

		// Token: 0x04001716 RID: 5910
		public int m_slotIndex;

		// Token: 0x04001717 RID: 5911
		public DragMode? m_dragMode;

		// Token: 0x04001718 RID: 5912
		public bool m_focus;

		// Token: 0x04001719 RID: 5913
		public int m_lastCount = -1;

		// Token: 0x0400171A RID: 5914
		public InventoryDragData m_inventoryDragData;

		// Token: 0x0400171B RID: 5915
		public SubsystemTerrain m_subsystemTerrain;

		// Token: 0x0400171C RID: 5916
		public ComponentPlayer m_componentPlayer;
	}
}
