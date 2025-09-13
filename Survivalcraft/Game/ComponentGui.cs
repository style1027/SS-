using System;
using Engine;
using Game.NetWork;
using Game.NetWork.Packages;
using GameEntitySystem;
using TemplatesDatabase;

namespace Game
{
	// Token: 0x02000238 RID: 568
	public class ComponentGui : Component, IUpdateable, IDrawable
	{
		// Token: 0x170001D7 RID: 471
		// (get) Token: 0x06001300 RID: 4864 RVA: 0x000B82CA File Offset: 0x000B64CA
		// (set) Token: 0x06001301 RID: 4865 RVA: 0x000B82D2 File Offset: 0x000B64D2
		public ContainerWidget ControlsContainerWidget { get; set; }

		// Token: 0x170001D8 RID: 472
		// (get) Token: 0x06001302 RID: 4866 RVA: 0x000B82DB File Offset: 0x000B64DB
		// (set) Token: 0x06001303 RID: 4867 RVA: 0x000B82E3 File Offset: 0x000B64E3
		public TouchInputWidget ViewWidget { get; set; }

		// Token: 0x170001D9 RID: 473
		// (get) Token: 0x06001304 RID: 4868 RVA: 0x000B82EC File Offset: 0x000B64EC
		// (set) Token: 0x06001305 RID: 4869 RVA: 0x000B82F4 File Offset: 0x000B64F4
		public TouchInputWidget MoveWidget { get; set; }

		// Token: 0x170001DA RID: 474
		// (get) Token: 0x06001306 RID: 4870 RVA: 0x000B82FD File Offset: 0x000B64FD
		// (set) Token: 0x06001307 RID: 4871 RVA: 0x000B8305 File Offset: 0x000B6505
		public MoveRoseWidget MoveRoseWidget { get; set; }

		// Token: 0x170001DB RID: 475
		// (get) Token: 0x06001308 RID: 4872 RVA: 0x000B830E File Offset: 0x000B650E
		// (set) Token: 0x06001309 RID: 4873 RVA: 0x000B8316 File Offset: 0x000B6516
		public TouchInputWidget LookWidget { get; set; }

		// Token: 0x170001DC RID: 476
		// (get) Token: 0x0600130A RID: 4874 RVA: 0x000B831F File Offset: 0x000B651F
		// (set) Token: 0x0600130B RID: 4875 RVA: 0x000B8327 File Offset: 0x000B6527
		public ShortInventoryWidget ShortInventoryWidget { get; set; }

		// Token: 0x170001DD RID: 477
		// (get) Token: 0x0600130C RID: 4876 RVA: 0x000B8330 File Offset: 0x000B6530
		// (set) Token: 0x0600130D RID: 4877 RVA: 0x000B8338 File Offset: 0x000B6538
		public ValueBarWidget HealthBarWidget { get; set; }

		// Token: 0x170001DE RID: 478
		// (get) Token: 0x0600130E RID: 4878 RVA: 0x000B8341 File Offset: 0x000B6541
		// (set) Token: 0x0600130F RID: 4879 RVA: 0x000B8349 File Offset: 0x000B6549
		public ValueBarWidget FoodBarWidget { get; set; }

		// Token: 0x170001DF RID: 479
		// (get) Token: 0x06001310 RID: 4880 RVA: 0x000B8352 File Offset: 0x000B6552
		// (set) Token: 0x06001311 RID: 4881 RVA: 0x000B835A File Offset: 0x000B655A
		public ValueBarWidget TemperatureBarWidget { get; set; }

		// Token: 0x170001E0 RID: 480
		// (get) Token: 0x06001312 RID: 4882 RVA: 0x000B8363 File Offset: 0x000B6563
		// (set) Token: 0x06001313 RID: 4883 RVA: 0x000B836B File Offset: 0x000B656B
		public LabelWidget LevelLabelWidget { get; set; }

		// Token: 0x170001E1 RID: 481
		// (get) Token: 0x06001314 RID: 4884 RVA: 0x000B8374 File Offset: 0x000B6574
		// (set) Token: 0x06001315 RID: 4885 RVA: 0x000B839C File Offset: 0x000B659C
		public Widget ModalPanelWidget
		{
			get
			{
				if (this.m_modalPanelContainerWidget.Children.Count <= 0)
				{
					return null;
				}
				return this.m_modalPanelContainerWidget.Children[0];
			}
			set
			{
				if (value != this.ModalPanelWidget)
				{
					if (this.m_modalPanelAnimationData != null)
					{
						this.EndModalPanelAnimation();
					}
					this.m_modalPanelAnimationData = new ComponentGui.ModalPanelAnimationData
					{
						OldWidget = this.ModalPanelWidget,
						NewWidget = value
					};
					if (value != null)
					{
						value.HorizontalAlignment = WidgetAlignment.Center;
						this.m_modalPanelContainerWidget.Children.Insert(0, value);
					}
					this.UpdateModalPanelAnimation();
					this.m_componentPlayer.GameWidget.Input.Clear();
					this.m_componentPlayer.ComponentInput.SetSplitSourceInventoryAndSlot(null, -1);
					ModsManager.HookAction("OnModalPanelWidgetSet", delegate(ModLoader loader)
					{
						loader.OnModalPanelWidgetSet(this, this.ModalPanelWidget, value);
						return false;
					});
				}
			}
		}

		// Token: 0x170001E2 RID: 482
		// (get) Token: 0x06001316 RID: 4886 RVA: 0x000B846D File Offset: 0x000B666D
		public UpdateOrder UpdateOrder
		{
			get
			{
				return UpdateOrder.Default;
			}
		}

		// Token: 0x170001E3 RID: 483
		// (get) Token: 0x06001317 RID: 4887 RVA: 0x000B8470 File Offset: 0x000B6670
		public int[] DrawOrders
		{
			get
			{
				return new int[]
				{
					9
				};
			}
		}

		// Token: 0x06001318 RID: 4888 RVA: 0x000B847D File Offset: 0x000B667D
		public void DisplayLargeMessage(string largeText, string smallText, float duration, float delay)
		{
			this.m_message = new ComponentGui.Message
			{
				LargeText = largeText,
				SmallText = smallText,
				Duration = duration,
				StartTime = Time.RealTime + (double)delay
			};
		}

		// Token: 0x06001319 RID: 4889 RVA: 0x000B84B0 File Offset: 0x000B66B0
		public void DisplaySmallMessage(string text, Color color, bool blinking, bool playNotificationSound)
		{
			this.m_messageWidget.DisplayMessage(text, color, blinking);
			if (CommonLib.WorkType != WorkType.Local)
			{
				playNotificationSound = this.m_componentPlayer.PlayerData.IsMainPlayer;
			}
			if (playNotificationSound)
			{
				this.m_subsystemAudio.PlaySound("Audio/UI/Message", 1f, 0f, this.m_componentPlayer.ComponentBody.Position, 2f, false);
			}
		}

		// Token: 0x0600131A RID: 4890 RVA: 0x000B8518 File Offset: 0x000B6718
		public bool IsGameMenuDialogVisible()
		{
			return false;
		}

		// Token: 0x0600131B RID: 4891 RVA: 0x000B851C File Offset: 0x000B671C
		public void Update(float dt)
		{
			if (this.CloseTime > 0)
			{
				this.CloseTimeLable.IsVisible = true;
				this.CloseTimeLable.Text = "距离服务器关闭还有" + this.CloseTime.ToString() + "秒";
			}
			if (Time.PeriodicEvent(1.0, 0.9))
			{
				this.CloseTime--;
			}
			if (this.CloseTimeLable.IsVisible && this.CloseTime == 0)
			{
				CommonLib.Net.StopImmediate();
			}
			this.HandleInput();
			this.UpdateWidgets();
			ModsManager.HookAction("GuiUpdate", delegate(ModLoader modLoader)
			{
				modLoader.GuiUpdate(this);
				return false;
			});
		}

		// Token: 0x0600131C RID: 4892 RVA: 0x000B85CC File Offset: 0x000B67CC
		public void Draw(Camera camera, int drawOrder)
		{
			ModsManager.HookAction("GuiDraw", delegate(ModLoader modloader)
			{
				modloader.GuiDraw(this, camera, drawOrder);
				return false;
			});
		}

		// Token: 0x0600131D RID: 4893 RVA: 0x000B860C File Offset: 0x000B680C
		public override void Load(ValuesDictionary valuesDictionary, IdToEntityMap idToEntityMap)
		{
			this.m_subsystemGameInfo = base.Project.FindSubsystem<SubsystemGameInfo>(true);
			this.m_subsystemAudio = base.Project.FindSubsystem<SubsystemAudio>(true);
			this.m_subsystemTimeOfDay = base.Project.FindSubsystem<SubsystemTimeOfDay>(true);
			this.m_subsystemTerrain = base.Project.FindSubsystem<SubsystemTerrain>(true);
			this.m_subsystemBlockBehaviors = base.Project.FindSubsystem<SubsystemBlockBehaviors>(true);
			this.m_componentPlayer = base.Entity.FindComponent<ComponentPlayer>(true);
			this.m_subsystemSky = base.Project.FindSubsystem<SubsystemSky>(true);
			this.m_subsystemWeather = base.Project.FindSubsystem<SubsystemWeather>(true);
			ContainerWidget guiWidget = this.m_componentPlayer.GuiWidget;
			guiWidget.Children.Insert(0, this.CloseTimeLable);
			this.m_backButtonWidget = guiWidget.Children.Find<ButtonWidget>("BackButton", true);
			this.m_inventoryButtonWidget = guiWidget.Children.Find<ButtonWidget>("InventoryButton", true);
			this.m_clothingButtonWidget = guiWidget.Children.Find<ButtonWidget>("ClothingButton", true);
			this.m_moreButtonWidget = guiWidget.Children.Find<ButtonWidget>("MoreButton", true);
			this.m_moreContentsWidget = guiWidget.Children.Find<Widget>("MoreContents", true);
			this.m_helpButtonWidget = guiWidget.Children.Find<ButtonWidget>("HelpButton", true);
			this.m_photoButtonWidget = guiWidget.Children.Find<ButtonWidget>("PhotoButton", true);
			this.m_lightningButtonWidget = guiWidget.Children.Find<ButtonWidget>("LightningButton", true);
			this.m_precipitationButtonWidget = guiWidget.Children.Find<ButtonWidget>("PrecipitationButton", true);
			this.m_fogButtonWidget = guiWidget.Children.Find<ButtonWidget>("FogButton", true);
			this.m_timeOfDayButtonWidget = guiWidget.Children.Find<ButtonWidget>("TimeOfDayButton", true);
			this.m_cameraButtonWidget = guiWidget.Children.Find<ButtonWidget>("CameraButton", true);
			this.m_creativeFlyButtonWidget = guiWidget.Children.Find<ButtonWidget>("CreativeFlyButton", true);
			this.m_crouchButtonWidget = guiWidget.Children.Find<ButtonWidget>("CrouchButton", true);
			this.m_mountButtonWidget = guiWidget.Children.Find<ButtonWidget>("MountButton", true);
			this.m_editItemButton = guiWidget.Children.Find<ButtonWidget>("EditItemButton", true);
			this.MoveWidget = guiWidget.Children.Find<TouchInputWidget>("Move", true);
			this.MoveRoseWidget = guiWidget.Children.Find<MoveRoseWidget>("MoveRose", true);
			this.LookWidget = guiWidget.Children.Find<TouchInputWidget>("Look", true);
			this.ViewWidget = this.m_componentPlayer.ViewWidget;
			this.HealthBarWidget = guiWidget.Children.Find<ValueBarWidget>("HealthBar", true);
			this.FoodBarWidget = guiWidget.Children.Find<ValueBarWidget>("FoodBar", true);
			this.TemperatureBarWidget = guiWidget.Children.Find<ValueBarWidget>("TemperatureBar", true);
			this.LevelLabelWidget = guiWidget.Children.Find<LabelWidget>("LevelLabel", true);
			this.m_modalPanelContainerWidget = guiWidget.Children.Find<ContainerWidget>("ModalPanelContainer", true);
			this.ControlsContainerWidget = guiWidget.Children.Find<ContainerWidget>("ControlsContainer", true);
			this.m_leftControlsContainerWidget = guiWidget.Children.Find<ContainerWidget>("LeftControlsContainer", true);
			this.m_rightControlsContainerWidget = guiWidget.Children.Find<ContainerWidget>("RightControlsContainer", true);
			this.m_moveContainerWidget = guiWidget.Children.Find<ContainerWidget>("MoveContainer", true);
			this.m_lookContainerWidget = guiWidget.Children.Find<ContainerWidget>("LookContainer", true);
			this.m_moveRectangleWidget = guiWidget.Children.Find<RectangleWidget>("MoveRectangle", true);
			this.m_lookRectangleWidget = guiWidget.Children.Find<RectangleWidget>("LookRectangle", true);
			this.m_moveRectangleContainerWidget = guiWidget.Children.Find<ContainerWidget>("MoveRectangleContainer", true);
			this.m_lookRectangleContainerWidget = guiWidget.Children.Find<ContainerWidget>("LookRectangleContainer", true);
			this.m_moveRectangleWidget = guiWidget.Children.Find<RectangleWidget>("MoveRectangle", true);
			this.m_lookRectangleWidget = guiWidget.Children.Find<RectangleWidget>("LookRectangle", true);
			this.m_movePadContainerWidget = guiWidget.Children.Find<ContainerWidget>("MovePadContainer", true);
			this.m_lookPadContainerWidget = guiWidget.Children.Find<ContainerWidget>("LookPadContainer", true);
			this.m_moveButtonsContainerWidget = guiWidget.Children.Find<ContainerWidget>("MoveButtonsContainer", true);
			this.ShortInventoryWidget = guiWidget.Children.Find<ShortInventoryWidget>("ShortInventory", true);
			this.m_largeMessageWidget = guiWidget.Children.Find<ContainerWidget>("LargeMessage", true);
			this.m_messageWidget = guiWidget.Children.Find<MessageWidget>("Message", true);
			this.m_keyboardHelpMessageShown = valuesDictionary.GetValue<bool>("KeyboardHelpMessageShown");
			this.m_keyboardHelpMessageShown = valuesDictionary.GetValue<bool>("KeyboardHelpMessageShown");
			this.m_gamepadHelpMessageShown = valuesDictionary.GetValue<bool>("GamepadHelpMessageShown");
		}

		// Token: 0x0600131E RID: 4894 RVA: 0x000B8ABA File Offset: 0x000B6CBA
		public override void Save(ValuesDictionary valuesDictionary, EntityToIdMap entityToIdMap)
		{
			valuesDictionary.SetValue<bool>("KeyboardHelpMessageShown", this.m_keyboardHelpMessageShown);
			valuesDictionary.SetValue<bool>("GamepadHelpMessageShown", this.m_gamepadHelpMessageShown);
		}

		// Token: 0x0600131F RID: 4895 RVA: 0x000B8ADE File Offset: 0x000B6CDE
		public override void OnEntityAdded()
		{
			this.ShortInventoryWidget.AssignComponents(this.m_componentPlayer.ComponentMiner.Inventory);
		}

		// Token: 0x06001320 RID: 4896 RVA: 0x000B8AFB File Offset: 0x000B6CFB
		public override void OnEntityRemoved()
		{
			this.ShortInventoryWidget.AssignComponents(null);
			this.m_message = null;
		}

		// Token: 0x06001321 RID: 4897 RVA: 0x000B8B10 File Offset: 0x000B6D10
		public override void Dispose()
		{
			this.m_componentPlayer.GuiWidget.Children.Remove(this.CloseTimeLable);
			this.ModalPanelWidget = null;
			this.m_keyboardHelpDialog = null;
			if (this.ShortInventoryWidget != null)
			{
				this.ShortInventoryWidget.AssignComponents(null);
			}
		}

		// Token: 0x06001322 RID: 4898 RVA: 0x000B8B50 File Offset: 0x000B6D50
		public void UpdateSidePanelsAnimation()
		{
			float num = MathUtils.Min(Time.FrameDuration, 0.1f);
			bool flag = this.ModalPanelWidget != null && (this.m_modalPanelAnimationData == null || this.m_modalPanelAnimationData.NewWidget != null);
			float num2 = (float)((!this.m_componentPlayer.ComponentInput.IsControlledByTouch && !flag) ? 1 : 0);
			float x = num2 - this.m_sidePanelsFactor;
			if (MathUtils.Abs(x) > 0.01f)
			{
				this.m_sidePanelsFactor += MathUtils.Clamp(12f * MathUtils.PowSign(x, 0.75f) * num, 0f - MathUtils.Abs(x), MathUtils.Abs(x));
			}
			else
			{
				this.m_sidePanelsFactor = num2;
			}
			this.m_leftControlsContainerWidget.RenderTransform = Matrix.CreateTranslation(this.m_leftControlsContainerWidget.ActualSize.X * (0f - this.m_sidePanelsFactor), 0f, 0f);
			this.m_rightControlsContainerWidget.RenderTransform = Matrix.CreateTranslation(this.m_rightControlsContainerWidget.ActualSize.X * this.m_sidePanelsFactor, 0f, 0f);
		}

		// Token: 0x06001323 RID: 4899 RVA: 0x000B8C6C File Offset: 0x000B6E6C
		public void UpdateModalPanelAnimation()
		{
			this.m_modalPanelAnimationData.Factor += 6f * MathUtils.Min(Time.FrameDuration, 0.1f);
			if (this.m_modalPanelAnimationData.Factor < 1f)
			{
				float factor = this.m_modalPanelAnimationData.Factor;
				float num = 0.5f + 0.5f * MathUtils.Pow(1f - factor, 0.1f);
				float num2 = 0.5f + 0.5f * MathUtils.Pow(factor, 0.1f);
				float s = 1f - factor;
				float s2 = factor;
				if (this.m_modalPanelAnimationData.OldWidget != null)
				{
					Vector2 actualSize = this.m_modalPanelAnimationData.OldWidget.ActualSize;
					this.m_modalPanelAnimationData.OldWidget.ColorTransform = Color.White * s;
					this.m_modalPanelAnimationData.OldWidget.RenderTransform = Matrix.CreateTranslation((0f - actualSize.X) / 2f, (0f - actualSize.Y) / 2f, 0f) * Matrix.CreateScale(num, num, 1f) * Matrix.CreateTranslation(actualSize.X / 2f, actualSize.Y / 2f, 0f);
				}
				if (this.m_modalPanelAnimationData.NewWidget != null)
				{
					Vector2 actualSize2 = this.m_modalPanelAnimationData.NewWidget.ActualSize;
					this.m_modalPanelAnimationData.NewWidget.ColorTransform = Color.White * s2;
					this.m_modalPanelAnimationData.NewWidget.RenderTransform = Matrix.CreateTranslation((0f - actualSize2.X) / 2f, (0f - actualSize2.Y) / 2f, 0f) * Matrix.CreateScale(num2, num2, 1f) * Matrix.CreateTranslation(actualSize2.X / 2f, actualSize2.Y / 2f, 0f);
					return;
				}
			}
			else
			{
				this.EndModalPanelAnimation();
			}
		}

		// Token: 0x06001324 RID: 4900 RVA: 0x000B8E78 File Offset: 0x000B7078
		public void EndModalPanelAnimation()
		{
			if (this.m_modalPanelAnimationData.OldWidget != null)
			{
				this.m_modalPanelContainerWidget.Children.Remove(this.m_modalPanelAnimationData.OldWidget);
			}
			if (this.m_modalPanelAnimationData.NewWidget != null)
			{
				this.m_modalPanelAnimationData.NewWidget.ColorTransform = Color.White;
				this.m_modalPanelAnimationData.NewWidget.RenderTransform = Matrix.Identity;
			}
			this.m_modalPanelAnimationData = null;
		}

		// Token: 0x06001325 RID: 4901 RVA: 0x000B8EEC File Offset: 0x000B70EC
		public void UpdateWidgets()
		{
			ComponentRider componentRider = this.m_componentPlayer.ComponentRider;
			ComponentSleep componentSleep = this.m_componentPlayer.ComponentSleep;
			ComponentInput componentInput = this.m_componentPlayer.ComponentInput;
			WorldSettings worldSettings = this.m_subsystemGameInfo.WorldSettings;
			GameMode gameMode = worldSettings.GameMode;
			this.UpdateSidePanelsAnimation();
			if (this.m_modalPanelAnimationData != null)
			{
				this.UpdateModalPanelAnimation();
			}
			if (this.m_message != null)
			{
				double realTime = Time.RealTime;
				this.m_largeMessageWidget.IsVisible = true;
				LabelWidget labelWidget = this.m_largeMessageWidget.Children.Find<LabelWidget>("LargeLabel", true);
				LabelWidget labelWidget2 = this.m_largeMessageWidget.Children.Find<LabelWidget>("SmallLabel", true);
				labelWidget.Text = this.m_message.LargeText;
				labelWidget2.Text = this.m_message.SmallText;
				labelWidget.IsVisible = !string.IsNullOrEmpty(this.m_message.LargeText);
				labelWidget2.IsVisible = !string.IsNullOrEmpty(this.m_message.SmallText);
				float num = (float)MathUtils.Min(MathUtils.Saturate(2.0 * (realTime - this.m_message.StartTime)), MathUtils.Saturate(2.0 * (this.m_message.StartTime + (double)this.m_message.Duration - realTime)));
				labelWidget.Color = new Color(num, num, num, num);
				labelWidget2.Color = new Color(num, num, num, num);
				if (Time.RealTime > this.m_message.StartTime + (double)this.m_message.Duration)
				{
					this.m_message = null;
				}
			}
			else
			{
				this.m_largeMessageWidget.IsVisible = false;
			}
			this.ControlsContainerWidget.IsVisible = (this.m_componentPlayer.PlayerData.IsReadyForPlaying && this.m_componentPlayer.GameWidget.ActiveCamera.IsEntityControlEnabled && componentSleep.SleepFactor <= 0f);
			this.m_moveRectangleContainerWidget.IsVisible = (!SettingsManager.HideMoveLookPads && componentInput.IsControlledByTouch);
			this.m_lookRectangleContainerWidget.IsVisible = (!SettingsManager.HideMoveLookPads && componentInput.IsControlledByTouch && (SettingsManager.LookControlMode != LookControlMode.EntireScreen || SettingsManager.MoveControlMode != MoveControlMode.Buttons));
			this.m_lookPadContainerWidget.IsVisible = (SettingsManager.LookControlMode != LookControlMode.SplitTouch);
			this.MoveRoseWidget.IsVisible = componentInput.IsControlledByTouch;
			this.m_moreContentsWidget.IsVisible = this.m_moreButtonWidget.IsChecked;
			this.HealthBarWidget.IsVisible = (gameMode > GameMode.Creative);
			this.FoodBarWidget.IsVisible = (gameMode != GameMode.Creative && worldSettings.AreAdventureSurvivalMechanicsEnabled);
			this.TemperatureBarWidget.IsVisible = (gameMode != GameMode.Creative && worldSettings.AreAdventureSurvivalMechanicsEnabled);
			this.LevelLabelWidget.IsVisible = (gameMode != GameMode.Creative && worldSettings.AreAdventureSurvivalMechanicsEnabled);
			this.m_creativeFlyButtonWidget.IsVisible = (gameMode == GameMode.Creative);
			this.m_timeOfDayButtonWidget.IsVisible = (gameMode == GameMode.Creative);
			this.m_lightningButtonWidget.IsVisible = (gameMode == GameMode.Creative);
			this.m_precipitationButtonWidget.IsVisible = (gameMode == GameMode.Creative && worldSettings.AreWeatherEffectsEnabled);
			this.m_fogButtonWidget.IsVisible = (gameMode == GameMode.Creative && worldSettings.AreWeatherEffectsEnabled);
			this.m_moveButtonsContainerWidget.IsVisible = (SettingsManager.MoveControlMode == MoveControlMode.Buttons);
			this.m_movePadContainerWidget.IsVisible = (SettingsManager.MoveControlMode == MoveControlMode.Pad);
			if (SettingsManager.LeftHandedLayout)
			{
				this.m_moveContainerWidget.HorizontalAlignment = WidgetAlignment.Far;
				this.m_lookContainerWidget.HorizontalAlignment = WidgetAlignment.Near;
				this.m_moveRectangleWidget.FlipHorizontal = true;
				this.m_lookRectangleWidget.FlipHorizontal = false;
			}
			else
			{
				this.m_moveContainerWidget.HorizontalAlignment = WidgetAlignment.Near;
				this.m_lookContainerWidget.HorizontalAlignment = WidgetAlignment.Far;
				this.m_moveRectangleWidget.FlipHorizontal = false;
				this.m_lookRectangleWidget.FlipHorizontal = true;
			}
			this.m_precipitationButtonWidget.IsChecked = this.m_subsystemWeather.IsPrecipitationStarted;
			this.m_fogButtonWidget.IsChecked = this.m_subsystemWeather.IsFogStarted;
			this.m_crouchButtonWidget.IsChecked = (this.m_componentPlayer.ComponentBody.TargetCrouchFactor > 0f);
			this.m_creativeFlyButtonWidget.IsChecked = this.m_componentPlayer.ComponentLocomotion.IsCreativeFlyEnabled;
			this.m_inventoryButtonWidget.IsChecked = this.IsInventoryVisible();
			this.m_clothingButtonWidget.IsChecked = this.IsClothingVisible();
			if (this.IsActiveSlotEditable() || this.m_componentPlayer.ComponentBlockHighlight.NearbyEditableCell != null)
			{
				this.m_crouchButtonWidget.IsVisible = false;
				this.m_mountButtonWidget.IsVisible = false;
				this.m_editItemButton.IsVisible = true;
			}
			else if (componentRider != null && componentRider.Mount != null)
			{
				this.m_crouchButtonWidget.IsVisible = false;
				this.m_mountButtonWidget.IsChecked = true;
				this.m_mountButtonWidget.IsVisible = true;
				this.m_editItemButton.IsVisible = false;
			}
			else
			{
				this.m_mountButtonWidget.IsChecked = false;
				if (componentRider != null && Time.FrameStartTime - this.m_lastMountableCreatureSearchTime > 0.5)
				{
					this.m_lastMountableCreatureSearchTime = Time.FrameStartTime;
					if (componentRider.FindNearestMount() != null)
					{
						this.m_crouchButtonWidget.IsVisible = false;
						this.m_mountButtonWidget.IsVisible = true;
						this.m_editItemButton.IsVisible = false;
					}
					else
					{
						this.m_crouchButtonWidget.IsVisible = true;
						this.m_mountButtonWidget.IsVisible = false;
						this.m_editItemButton.IsVisible = false;
					}
				}
			}
			if (!this.m_componentPlayer.IsAddedToProject || this.m_componentPlayer.ComponentHealth.Health == 0f || componentSleep.IsSleeping || this.m_componentPlayer.ComponentSickness.IsPuking)
			{
				this.ModalPanelWidget = null;
			}
			if (this.m_componentPlayer.ComponentSickness.IsSick)
			{
				this.m_componentPlayer.ComponentGui.HealthBarWidget.LitBarColor = new Color(166, 175, 103);
				return;
			}
			this.m_componentPlayer.ComponentGui.HealthBarWidget.LitBarColor = (this.m_componentPlayer.ComponentFlu.HasFlu ? new Color(0, 48, 255) : new Color(224, 24, 0));
		}

		// Token: 0x06001326 RID: 4902 RVA: 0x000B950C File Offset: 0x000B770C
		public void HandleInput()
		{
			WidgetInput input = this.m_componentPlayer.GameWidget.Input;
			PlayerInput playerInput = this.m_componentPlayer.ComponentInput.PlayerInput;
			ComponentRider componentRider = this.m_componentPlayer.ComponentRider;
			if (this.m_componentPlayer.GameWidget.ActiveCamera.IsEntityControlEnabled)
			{
				if (!this.m_keyboardHelpMessageShown && (this.m_componentPlayer.PlayerData.InputDevice & WidgetInputDevice.Keyboard) != WidgetInputDevice.None && Time.PeriodicEvent(7.0, 0.0))
				{
					this.m_keyboardHelpMessageShown = true;
					this.DisplaySmallMessage(LanguageControl.Get(ComponentGui.fName, 1), Color.White, true, true);
				}
				else if (!this.m_gamepadHelpMessageShown && (this.m_componentPlayer.PlayerData.InputDevice & WidgetInputDevice.Gamepads) != WidgetInputDevice.None && Time.PeriodicEvent(7.0, 0.0))
				{
					this.m_gamepadHelpMessageShown = true;
					this.DisplaySmallMessage(LanguageControl.Get(ComponentGui.fName, 2), Color.White, true, true);
				}
			}
			if (playerInput.KeyboardHelp)
			{
				if (this.m_keyboardHelpDialog == null)
				{
					this.m_keyboardHelpDialog = new KeyboardHelpDialog();
				}
				if (this.m_keyboardHelpDialog.ParentWidget != null)
				{
					DialogsManager.HideDialog(this.m_keyboardHelpDialog);
				}
				else
				{
					DialogsManager.ShowDialog(this.m_componentPlayer.GuiWidget, this.m_keyboardHelpDialog);
				}
			}
			if (playerInput.CreateTeam)
			{
				NetPanelWidget netPanelWidget = this.m_componentPlayer.GuiWidget.Children.Find<NetPanelWidget>(null, false);
				if (netPanelWidget != null)
				{
					netPanelWidget.CreateTeam();
				}
			}
			if (playerInput.JoinTeam)
			{
				NetPanelWidget netPanelWidget2 = this.m_componentPlayer.GuiWidget.Children.Find<NetPanelWidget>(null, false);
				if (netPanelWidget2 != null)
				{
					netPanelWidget2.JoinTeam();
				}
			}
			if (playerInput.LeaveTeam)
			{
				NetPanelWidget netPanelWidget3 = this.m_componentPlayer.GuiWidget.Children.Find<NetPanelWidget>(null, false);
				if (netPanelWidget3 != null)
				{
					netPanelWidget3.LeaveTeam();
				}
			}
			if (playerInput.TogglePlayerShowType)
			{
				NetPanelWidget netPanelWidget4 = this.m_componentPlayer.GuiWidget.Children.Find<NetPanelWidget>(null, false);
				if (netPanelWidget4 != null)
				{
					netPanelWidget4.CycleSwitch();
				}
			}
			if (playerInput.GamepadHelp)
			{
				if (this.m_gamepadHelpDialog == null)
				{
					this.m_gamepadHelpDialog = new GamepadHelpDialog();
				}
				if (this.m_gamepadHelpDialog.ParentWidget != null)
				{
					DialogsManager.HideDialog(this.m_gamepadHelpDialog);
				}
				else
				{
					DialogsManager.ShowDialog(this.m_componentPlayer.GuiWidget, this.m_gamepadHelpDialog);
				}
			}
			if (this.m_helpButtonWidget.IsClicked)
			{
				ScreensManager.SwitchScreen("Help", Array.Empty<object>());
			}
			if (playerInput.ToggleInventory || this.m_inventoryButtonWidget.IsClicked)
			{
				if (this.IsInventoryVisible())
				{
					this.ModalPanelWidget = null;
				}
				else
				{
					this.ModalPanelWidget = ((this.m_componentPlayer.ComponentMiner.Inventory is ComponentCreativeInventory) ? new CreativeInventoryWidget(this.m_componentPlayer.Entity) : new FullInventoryWidget(this.m_componentPlayer.ComponentMiner.Inventory, this.m_componentPlayer.Entity.FindComponent<ComponentCraftingTable>(true)));
				}
			}
			if (playerInput.ToggleClothing || this.m_clothingButtonWidget.IsClicked)
			{
				ClothingWidget clothing = new ClothingWidget(this.m_componentPlayer);
				ModsManager.HookAction("", delegate(ModLoader l)
				{
					l.ClothingWidgetOpen(this, clothing);
					return false;
				});
				this.ModalPanelWidget = (this.IsClothingVisible() ? null : clothing);
			}
			if (this.m_crouchButtonWidget.IsClicked || playerInput.ToggleSneak)
			{
				if (this.m_componentPlayer.ComponentBody.TargetCrouchFactor == 0f)
				{
					if (this.m_componentPlayer.ComponentBody.StandingOnValue != null)
					{
						this.m_componentPlayer.ComponentBody.TargetCrouchFactor = 1f;
						this.DisplaySmallMessage(LanguageControl.Get(ComponentGui.fName, 4), Color.White, false, false);
					}
				}
				else
				{
					this.m_componentPlayer.ComponentBody.TargetCrouchFactor = 0f;
					this.DisplaySmallMessage(LanguageControl.Get(ComponentGui.fName, 3), Color.White, false, false);
				}
			}
			if (componentRider != null && (this.m_mountButtonWidget.IsClicked || playerInput.ToggleMount))
			{
				bool flag = componentRider.Mount != null;
				if (flag)
				{
					componentRider.StartDismounting();
				}
				else
				{
					ComponentMount componentMount = componentRider.FindNearestMount();
					if (componentMount != null)
					{
						componentRider.StartMounting(componentMount);
					}
				}
				if (componentRider.Mount != null != flag)
				{
					if (componentRider.Mount != null)
					{
						this.DisplaySmallMessage(LanguageControl.Get(ComponentGui.fName, 5), Color.White, false, false);
					}
					else
					{
						this.DisplaySmallMessage(LanguageControl.Get(ComponentGui.fName, 6), Color.White, false, false);
					}
				}
			}
			if ((this.m_editItemButton.IsClicked || playerInput.EditItem) && this.m_componentPlayer.ComponentBlockHighlight.NearbyEditableCell != null)
			{
				Point3 value = this.m_componentPlayer.ComponentBlockHighlight.NearbyEditableCell.Value;
				int cellValue = this.m_subsystemTerrain.Terrain.GetCellValue(value.X, value.Y, value.Z);
				int contents = Terrain.ExtractContents(cellValue);
				SubsystemBlockBehavior[] blockBehaviors = this.m_subsystemBlockBehaviors.GetBlockBehaviors(contents, this.m_componentPlayer.ComponentMiner, new Point3?(value));
				for (int i = 0; i < blockBehaviors.Length; i++)
				{
					if (blockBehaviors[i].OnEditBlock(value.X, value.Y, value.Z, cellValue, this.m_componentPlayer))
					{
						break;
					}
				}
			}
			else if ((this.m_editItemButton.IsClicked || playerInput.EditItem) && this.IsActiveSlotEditable())
			{
				IInventory inventory = this.m_componentPlayer.ComponentMiner.Inventory;
				if (inventory != null)
				{
					int activeSlotIndex = inventory.ActiveSlotIndex;
					int num = Terrain.ExtractContents(inventory.GetSlotValue(activeSlotIndex));
					if (BlocksManager.Blocks[num].IsEditable)
					{
						SubsystemBlockBehavior[] blockBehaviors2 = this.m_subsystemBlockBehaviors.GetBlockBehaviors(num, null, null);
						int j = 0;
						while (j < blockBehaviors2.Length && !blockBehaviors2[j].OnEditInventoryItem(inventory, activeSlotIndex, this.m_componentPlayer))
						{
							j++;
						}
					}
				}
			}
			if (this.m_subsystemGameInfo.WorldSettings.GameMode == GameMode.Creative && (this.m_creativeFlyButtonWidget.IsClicked || playerInput.ToggleCreativeFly) && componentRider.Mount == null)
			{
				bool isCreativeFlyEnabled = this.m_componentPlayer.ComponentLocomotion.IsCreativeFlyEnabled;
				this.m_componentPlayer.ComponentLocomotion.IsCreativeFlyEnabled = !isCreativeFlyEnabled;
				if (this.m_componentPlayer.ComponentLocomotion.IsCreativeFlyEnabled != isCreativeFlyEnabled)
				{
					if (this.m_componentPlayer.ComponentLocomotion.IsCreativeFlyEnabled)
					{
						this.m_componentPlayer.ComponentLocomotion.JumpOrder = 1f;
						this.DisplaySmallMessage(LanguageControl.Get(ComponentGui.fName, 7), Color.White, false, false);
					}
					else
					{
						this.DisplaySmallMessage(LanguageControl.Get(ComponentGui.fName, 8), Color.White, false, false);
					}
				}
				CommonLib.Net.QueuePackage(new ComponentPlayerPackage(this.m_componentPlayer, ComponentPlayerPackage.PlayerAction.CreativeFlyChange));
			}
			if (!this.m_componentPlayer.ComponentInput.IsControlledByVr && (this.m_cameraButtonWidget.IsClicked || playerInput.SwitchCameraMode))
			{
				ModsManager.HookAction("OnCameraChange", delegate(ModLoader modLoader)
				{
					modLoader.OnCameraChange(this.m_componentPlayer, this);
					return false;
				});
			}
			if (this.m_photoButtonWidget.IsClicked || playerInput.TakeScreenshot)
			{
				ScreenCaptureManager.CapturePhoto(delegate
				{
					this.DisplaySmallMessage(LanguageControl.Get(ComponentGui.fName, 13), Color.White, false, false);
				}, delegate
				{
					this.DisplaySmallMessage(LanguageControl.Get(ComponentGui.fName, 14), Color.White, false, false);
				});
			}
			if (this.m_subsystemGameInfo.WorldSettings.GameMode == GameMode.Creative && (this.m_lightningButtonWidget.IsClicked || playerInput.Lighting))
			{
				Matrix matrix = Matrix.CreateFromQuaternion(this.m_componentPlayer.ComponentCreatureModel.EyeRotation);
				if (CommonLib.WorkType != WorkType.Client)
				{
					base.Project.FindSubsystem<SubsystemWeather>(true).ManualLightingStrike(this.m_componentPlayer.ComponentCreatureModel.EyePosition, matrix.Forward);
					this.m_subsystemWeather.ManualLightingStrike(this.m_componentPlayer.ComponentCreatureModel.EyePosition, matrix.Forward);
				}
				else
				{
					CommonLib.Net.QueuePackage(new SubsystemSkyPackage(this.m_componentPlayer.ComponentCreatureModel.EyePosition, matrix.Forward));
				}
			}
			if (this.m_subsystemGameInfo.WorldSettings.GameMode == GameMode.Creative && (this.m_precipitationButtonWidget.IsClicked || playerInput.Precipitation))
			{
				if (this.m_subsystemWeather.IsPrecipitationStarted)
				{
					this.m_subsystemWeather.ManualPrecipitationEnd();
					this.DisplaySmallMessage(LanguageControl.Get(ComponentGui.fName, 20), Color.White, false, false);
					CommonLib.Net.QueuePackage(new SubsystemWeatherPackage(1));
				}
				else
				{
					this.m_subsystemWeather.ManualPrecipitationStart();
					this.DisplaySmallMessage(LanguageControl.Get(ComponentGui.fName, 21), Color.White, false, false);
					CommonLib.Net.QueuePackage(new SubsystemWeatherPackage(2));
				}
			}
			if (this.m_subsystemGameInfo.WorldSettings.GameMode == GameMode.Creative && (this.m_fogButtonWidget.IsClicked || playerInput.Fog))
			{
				if (this.m_subsystemWeather.IsFogStarted)
				{
					this.m_subsystemWeather.ManualFogEnd();
					this.DisplaySmallMessage(LanguageControl.Get(ComponentGui.fName, 22), Color.White, false, false);
					CommonLib.Net.QueuePackage(new SubsystemWeatherPackage(3));
				}
				else
				{
					this.m_subsystemWeather.ManualFogStart();
					this.DisplaySmallMessage(LanguageControl.Get(ComponentGui.fName, 23), Color.White, false, false);
					CommonLib.Net.QueuePackage(new SubsystemWeatherPackage(4));
				}
			}
			if (this.m_subsystemGameInfo.WorldSettings.GameMode == GameMode.Creative && (this.m_timeOfDayButtonWidget.IsClicked || playerInput.TimeOfDay))
			{
				float num2 = IntervalUtils.Interval(this.m_subsystemTimeOfDay.TimeOfDay, this.m_subsystemTimeOfDay.Middawn);
				float num3 = IntervalUtils.Interval(this.m_subsystemTimeOfDay.TimeOfDay, this.m_subsystemTimeOfDay.Midday);
				float num4 = IntervalUtils.Interval(this.m_subsystemTimeOfDay.TimeOfDay, this.m_subsystemTimeOfDay.Middusk);
				float num5 = IntervalUtils.Interval(this.m_subsystemTimeOfDay.TimeOfDay, this.m_subsystemTimeOfDay.Midnight);
				float num6 = MathUtils.Min(num2, num3, num4, num5);
				byte? type = null;
				if (num2 == num6)
				{
					this.m_subsystemTimeOfDay.TimeOfDayOffset += (double)num2;
					this.DisplaySmallMessage(LanguageControl.Get(ComponentGui.fName, 15), Color.White, false, false);
					type = new byte?(0);
				}
				else if (num3 == num6)
				{
					this.m_subsystemTimeOfDay.TimeOfDayOffset += (double)num3;
					this.DisplaySmallMessage(LanguageControl.Get(ComponentGui.fName, 16), Color.White, false, false);
					type = new byte?((byte)1);
				}
				else if (num4 == num6)
				{
					this.m_subsystemTimeOfDay.TimeOfDayOffset += (double)num4;
					this.m_subsystemTerrain.TerrainUpdater.DowngradeAllChunksState(TerrainChunkState.InvalidPropagatedLight, true);
					this.DisplaySmallMessage(LanguageControl.Get(ComponentGui.fName, 17), Color.White, false, false);
					type = new byte?((byte)2);
				}
				else if (num5 == num6)
				{
					this.m_subsystemTimeOfDay.TimeOfDayOffset += (double)num5;
					this.DisplaySmallMessage(LanguageControl.Get(ComponentGui.fName, 18), Color.White, false, false);
					type = new byte?((byte)3);
				}
				if (type != null)
				{
					CommonLib.Net.QueuePackage(new SubsystemTimePackage(this.m_subsystemTimeOfDay.m_subsystemGameInfo.TotalElapsedGameTime, this.m_subsystemTimeOfDay.TimeOfDayOffset));
				}
			}
			if (this.ModalPanelWidget != null)
			{
				if (input.Cancel || input.Back || this.m_backButtonWidget.IsClicked)
				{
					this.ModalPanelWidget = null;
					return;
				}
			}
			else if (input.Back || this.m_backButtonWidget.IsClicked)
			{
				DialogsManager.ShowDialog(this.m_componentPlayer.GuiWidget, new GameMenuDialog(this.m_componentPlayer));
			}
		}

		// Token: 0x06001327 RID: 4903 RVA: 0x000BA0B2 File Offset: 0x000B82B2
		public bool IsClothingVisible()
		{
			return this.ModalPanelWidget is ClothingWidget;
		}

		// Token: 0x06001328 RID: 4904 RVA: 0x000BA0C2 File Offset: 0x000B82C2
		public bool IsInventoryVisible()
		{
			return this.ModalPanelWidget != null && !this.IsClothingVisible();
		}

		// Token: 0x06001329 RID: 4905 RVA: 0x000BA0D8 File Offset: 0x000B82D8
		public bool IsActiveSlotEditable()
		{
			IInventory inventory = this.m_componentPlayer.ComponentMiner.Inventory;
			if (inventory != null)
			{
				int activeSlotIndex = inventory.ActiveSlotIndex;
				int num = Terrain.ExtractContents(inventory.GetSlotValue(activeSlotIndex));
				if (BlocksManager.Blocks[num].IsEditable)
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x04000C07 RID: 3079
		public static string fName = "ComponentGui";

		// Token: 0x04000C08 RID: 3080
		public SubsystemGameInfo m_subsystemGameInfo;

		// Token: 0x04000C09 RID: 3081
		public SubsystemAudio m_subsystemAudio;

		// Token: 0x04000C0A RID: 3082
		public SubsystemTimeOfDay m_subsystemTimeOfDay;

		// Token: 0x04000C0B RID: 3083
		public SubsystemTerrain m_subsystemTerrain;

		// Token: 0x04000C0C RID: 3084
		public SubsystemBlockBehaviors m_subsystemBlockBehaviors;

		// Token: 0x04000C0D RID: 3085
		public ComponentPlayer m_componentPlayer;

		// Token: 0x04000C0E RID: 3086
		public ContainerWidget m_leftControlsContainerWidget;

		// Token: 0x04000C0F RID: 3087
		public int CloseTime;

		// Token: 0x04000C10 RID: 3088
		public ContainerWidget m_rightControlsContainerWidget;

		// Token: 0x04000C11 RID: 3089
		public ContainerWidget m_moveContainerWidget;

		// Token: 0x04000C12 RID: 3090
		public ContainerWidget m_lookContainerWidget;

		// Token: 0x04000C13 RID: 3091
		public RectangleWidget m_moveRectangleWidget;

		// Token: 0x04000C14 RID: 3092
		public RectangleWidget m_lookRectangleWidget;

		// Token: 0x04000C15 RID: 3093
		public ContainerWidget m_moveRectangleContainerWidget;

		// Token: 0x04000C16 RID: 3094
		public ContainerWidget m_lookRectangleContainerWidget;

		// Token: 0x04000C17 RID: 3095
		public ContainerWidget m_movePadContainerWidget;

		// Token: 0x04000C18 RID: 3096
		public ContainerWidget m_lookPadContainerWidget;

		// Token: 0x04000C19 RID: 3097
		public ContainerWidget m_moveButtonsContainerWidget;

		// Token: 0x04000C1A RID: 3098
		public ContainerWidget m_modalPanelContainerWidget;

		// Token: 0x04000C1B RID: 3099
		public ContainerWidget m_largeMessageWidget;

		// Token: 0x04000C1C RID: 3100
		public MessageWidget m_messageWidget;

		// Token: 0x04000C1D RID: 3101
		public ButtonWidget m_backButtonWidget;

		// Token: 0x04000C1E RID: 3102
		public ButtonWidget m_inventoryButtonWidget;

		// Token: 0x04000C1F RID: 3103
		public ButtonWidget m_clothingButtonWidget;

		// Token: 0x04000C20 RID: 3104
		public ButtonWidget m_moreButtonWidget;

		// Token: 0x04000C21 RID: 3105
		public Widget m_moreContentsWidget;

		// Token: 0x04000C22 RID: 3106
		public ButtonWidget m_lightningButtonWidget;

		// Token: 0x04000C23 RID: 3107
		public ButtonWidget m_photoButtonWidget;

		// Token: 0x04000C24 RID: 3108
		public ButtonWidget m_helpButtonWidget;

		// Token: 0x04000C25 RID: 3109
		public ButtonWidget m_timeOfDayButtonWidget;

		// Token: 0x04000C26 RID: 3110
		public ButtonWidget m_cameraButtonWidget;

		// Token: 0x04000C27 RID: 3111
		public ButtonWidget m_creativeFlyButtonWidget;

		// Token: 0x04000C28 RID: 3112
		public ButtonWidget m_crouchButtonWidget;

		// Token: 0x04000C29 RID: 3113
		public ButtonWidget m_mountButtonWidget;

		// Token: 0x04000C2A RID: 3114
		public ButtonWidget m_editItemButton;

		// Token: 0x04000C2B RID: 3115
		public float m_sidePanelsFactor;

		// Token: 0x04000C2C RID: 3116
		public ComponentGui.ModalPanelAnimationData m_modalPanelAnimationData;

		// Token: 0x04000C2D RID: 3117
		public ComponentGui.Message m_message;

		// Token: 0x04000C2E RID: 3118
		public KeyboardHelpDialog m_keyboardHelpDialog;

		// Token: 0x04000C2F RID: 3119
		public GamepadHelpDialog m_gamepadHelpDialog;

		// Token: 0x04000C30 RID: 3120
		public double m_lastMountableCreatureSearchTime;

		// Token: 0x04000C31 RID: 3121
		public bool m_keyboardHelpMessageShown;

		// Token: 0x04000C32 RID: 3122
		public bool m_gamepadHelpMessageShown;

		// Token: 0x04000C33 RID: 3123
		public SubsystemSky m_subsystemSky;

		// Token: 0x04000C34 RID: 3124
		public SubsystemWeather m_subsystemWeather;

		// Token: 0x04000C35 RID: 3125
		private ButtonWidget m_precipitationButtonWidget;

		// Token: 0x04000C36 RID: 3126
		private ButtonWidget m_fogButtonWidget;

		// Token: 0x04000C41 RID: 3137
		public LabelWidget CloseTimeLable = new LabelWidget
		{
			Name = "CloseTime",
			HorizontalAlignment = WidgetAlignment.Center,
			VerticalAlignment = WidgetAlignment.Near,
			IsVisible = false
		};

		// Token: 0x02000618 RID: 1560
		public class ModalPanelAnimationData
		{
			// Token: 0x0400208B RID: 8331
			public Widget NewWidget;

			// Token: 0x0400208C RID: 8332
			public Widget OldWidget;

			// Token: 0x0400208D RID: 8333
			public float Factor;
		}

		// Token: 0x02000619 RID: 1561
		public class Message
		{
			// Token: 0x0400208E RID: 8334
			public string LargeText;

			// Token: 0x0400208F RID: 8335
			public string SmallText;

			// Token: 0x04002090 RID: 8336
			public double StartTime;

			// Token: 0x04002091 RID: 8337
			public float Duration;
		}
	}
}
