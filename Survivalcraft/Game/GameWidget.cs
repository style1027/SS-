using System;
using System.Collections.Generic;
using System.Linq;
using System.Xml.Linq;
using Engine;
using Engine.Input;
using Game.NetWork;
using GameEntitySystem;

namespace Game
{
	// Token: 0x020003DF RID: 991
	public class GameWidget : CanvasWidget
	{
		// Token: 0x170004D3 RID: 1235
		// (get) Token: 0x06002108 RID: 8456 RVA: 0x0012B60E File Offset: 0x0012980E
		// (set) Token: 0x06002109 RID: 8457 RVA: 0x0012B616 File Offset: 0x00129816
		public ViewWidget ViewWidget { get; set; }

		// Token: 0x170004D4 RID: 1236
		// (get) Token: 0x0600210A RID: 8458 RVA: 0x0012B61F File Offset: 0x0012981F
		// (set) Token: 0x0600210B RID: 8459 RVA: 0x0012B627 File Offset: 0x00129827
		public ContainerWidget GuiWidget { get; set; }

		// Token: 0x170004D5 RID: 1237
		// (get) Token: 0x0600210C RID: 8460 RVA: 0x0012B630 File Offset: 0x00129830
		// (set) Token: 0x0600210D RID: 8461 RVA: 0x0012B638 File Offset: 0x00129838
		public int GameWidgetIndex { get; set; }

		// Token: 0x170004D6 RID: 1238
		// (get) Token: 0x0600210E RID: 8462 RVA: 0x0012B641 File Offset: 0x00129841
		// (set) Token: 0x0600210F RID: 8463 RVA: 0x0012B649 File Offset: 0x00129849
		public SubsystemGameWidgets SubsystemGameWidgets { get; set; }

		// Token: 0x170004D7 RID: 1239
		// (get) Token: 0x06002110 RID: 8464 RVA: 0x0012B652 File Offset: 0x00129852
		// (set) Token: 0x06002111 RID: 8465 RVA: 0x0012B65A File Offset: 0x0012985A
		public PlayerData PlayerData { get; set; }

		// Token: 0x170004D8 RID: 1240
		// (get) Token: 0x06002112 RID: 8466 RVA: 0x0012B663 File Offset: 0x00129863
		public ReadOnlyList<Camera> Cameras
		{
			get
			{
				return new ReadOnlyList<Camera>(this.m_cameras);
			}
		}

		// Token: 0x170004D9 RID: 1241
		// (get) Token: 0x06002113 RID: 8467 RVA: 0x0012B670 File Offset: 0x00129870
		// (set) Token: 0x06002114 RID: 8468 RVA: 0x0012B678 File Offset: 0x00129878
		public Camera ActiveCamera
		{
			get
			{
				return this.m_activeCamera;
			}
			set
			{
				if (value == null || value.GameWidget != this)
				{
					throw new InvalidOperationException("Invalid camera.");
				}
				if (!this.IsCameraAllowed(value))
				{
					value = this.FindCamera<FppCamera>(true);
				}
				if (value != this.m_activeCamera)
				{
					Camera activeCamera = this.m_activeCamera;
					this.m_activeCamera = value;
					this.m_activeCamera.Activate(activeCamera);
				}
			}
		}

		// Token: 0x170004DA RID: 1242
		// (get) Token: 0x06002115 RID: 8469 RVA: 0x0012B6D1 File Offset: 0x001298D1
		// (set) Token: 0x06002116 RID: 8470 RVA: 0x0012B6D9 File Offset: 0x001298D9
		public ComponentCreature Target { get; set; }

		// Token: 0x06002117 RID: 8471 RVA: 0x0012B6E4 File Offset: 0x001298E4
		public GameWidget(PlayerData playerData, int gameViewIndex)
		{
			this.PlayerData = playerData;
			this.GameWidgetIndex = gameViewIndex;
			this.SubsystemGameWidgets = playerData.SubsystemGameWidgets;
			this.subsystemTime = this.SubsystemGameWidgets.Project.FindSubsystem<SubsystemTime>();
			base.LoadContents(this, ContentManager.Get<XElement>("Widgets/GameWidget", null));
			this.bitmapButtonWidget = this.Children.Find<BitmapButtonWidget>("MsgButton", true);
			this.NetPlayerlistButton = this.Children.Find<BitmapButtonWidget>("PlayerlistButton", true);
			this.bitmapButtonWidget.Text = "";
			this.ViewWidget = this.Children.Find<ViewWidget>("View", true);
			this.GuiWidget = this.Children.Find<ContainerWidget>("Gui", true);
			this.ControlsWidget = this.GuiWidget.Children.Find<CanvasWidget>("ControlsContainer", true);
			if (CommonLib.Net.IsConnected && playerData.IsMainPlayer)
			{
				this.NetPanelWidget = new NetPanelWidget(this);
				this.NetPlayerlistButton.IsChecked = true;
				this.NetPanelWidget.Margin = new Vector2(68f, 5f);
				this.messageWidget = new NetMessageWidget(playerData, this.NetPanelWidget)
				{
					IsVisible = false
				};
				this.ControlsWidget.Children.Insert(0, this.NetPanelWidget);
				this.ControlsWidget.Children.Add(this.messageWidget);
			}
			this.m_cameras.Add(new FppCamera(this));
			this.m_cameras.Add(new DeathCamera(this));
			this.m_cameras.Add(new IntroCamera(this));
			this.m_cameras.Add(new TppCamera(this));
			this.m_cameras.Add(new OrbitCamera(this));
			this.m_cameras.Add(new FixedCamera(this));
			this.m_cameras.Add(new LoadingCamera(this));
			this.m_cameras.Add(new DebugCamera(this));
			this.m_activeCamera = this.FindCamera<LoadingCamera>(true);
		}

		// Token: 0x06002118 RID: 8472 RVA: 0x0012B8F0 File Offset: 0x00129AF0
		public T FindCamera<T>(bool throwOnError = true) where T : Camera
		{
			T val = (T)((object)this.m_cameras.FirstOrDefault((Camera c) => c is T));
			if (val != null || !throwOnError)
			{
				return val;
			}
			throw new InvalidOperationException("Camera with type \"" + typeof(T).Name + "\" not found.");
		}

		// Token: 0x06002119 RID: 8473 RVA: 0x0012B95D File Offset: 0x00129B5D
		public bool IsEntityTarget(Entity entity)
		{
			return this.Target != null && this.Target.Entity == entity;
		}

		// Token: 0x0600211A RID: 8474 RVA: 0x0012B977 File Offset: 0x00129B77
		public bool IsEntityFirstPersonTarget(Entity entity)
		{
			return this.IsEntityTarget(entity) && this.ActiveCamera is FppCamera;
		}

		// Token: 0x0600211B RID: 8475 RVA: 0x0012B992 File Offset: 0x00129B92
		public override void MeasureOverride(Vector2 parentAvailableSize)
		{
			this.IsVisible = false;
			base.MeasureOverride(parentAvailableSize);
		}

		// Token: 0x0600211C RID: 8476 RVA: 0x0012B9A4 File Offset: 0x00129BA4
		public override void Update()
		{
			ComponentPlayer player = this.PlayerData.ComponentPlayer;
			if (player != null)
			{
				if (player.ComponentSleep.IsSleeping && this.ControlsWidget.Children.Contains(this.NetPanelWidget))
				{
					this.ControlsWidget.Children.Remove(this.NetPanelWidget);
					this.ControlsWidget.Children.Remove(this.messageWidget);
					this.GuiWidget.Children.Add(this.NetPanelWidget);
					this.GuiWidget.Children.Add(this.messageWidget);
				}
				if (!player.ComponentSleep.IsSleeping && this.GuiWidget.Children.Contains(this.NetPanelWidget))
				{
					this.GuiWidget.Children.Remove(this.NetPanelWidget);
					this.GuiWidget.Children.Remove(this.messageWidget);
					this.ControlsWidget.Children.Insert(0, this.NetPanelWidget);
					this.ControlsWidget.Children.Add(this.messageWidget);
				}
			}
			if (this.NetPlayerlistButton.IsClicked)
			{
				if (this.NetPanelWidget == null)
				{
					return;
				}
				this.NetPanelWidget.IsVisible = !this.NetPanelWidget.IsVisible;
				this.NetPlayerlistButton.IsChecked = this.NetPanelWidget.IsVisible;
			}
			if (this.bitmapButtonWidget.IsClicked)
			{
				if (this.messageWidget == null)
				{
					return;
				}
				this.messageWidget.IsVisible = !this.messageWidget.IsVisible;
				if (this.PlayerData != null && this.PlayerData.ComponentPlayer.ComponentGui != null)
				{
					this.PlayerData.ComponentPlayer.ComponentGui.ModalPanelWidget = (this.messageWidget.IsVisible ? new CanvasWidget() : null);
				}
			}
			if (base.Input.IsKeyDownOnce(Key.Tab))
			{
				if (this.messageWidget == null)
				{
					return;
				}
				if (this.PlayerData != null && this.PlayerData.ComponentPlayer != null && this.PlayerData.ComponentPlayer.ComponentGui != null)
				{
					this.messageWidget.IsVisible = !this.messageWidget.IsVisible;
					this.messageWidget.EditText.HasFocus = this.messageWidget.IsVisible;
					base.Input.IsMouseCursorVisible = this.messageWidget.IsVisible;
					this.PlayerData.ComponentPlayer.ComponentInput.AllowHandleInput = !this.messageWidget.EditText.HasFocus;
					this.PlayerData.ComponentPlayer.ComponentGui.ModalPanelWidget = (this.messageWidget.IsVisible ? new CanvasWidget() : null);
				}
			}
			if (base.Input.IsKeyDownOnce(Key.Enter))
			{
				if (this.messageWidget == null)
				{
					return;
				}
				if (this.messageWidget.EditText.Text.Length == 0)
				{
					this.messageWidget.IsVisible = !this.messageWidget.IsVisible;
					this.messageWidget.EditText.HasFocus = this.messageWidget.IsVisible;
					base.Input.IsMouseCursorVisible = this.messageWidget.IsVisible;
					this.PlayerData.ComponentPlayer.ComponentInput.AllowHandleInput = !this.messageWidget.EditText.HasFocus;
					this.PlayerData.ComponentPlayer.ComponentGui.ModalPanelWidget = (this.messageWidget.IsVisible ? new CanvasWidget() : null);
				}
			}
			if (this.messageWidget != null && !this.messageWidget.IsVisible)
			{
				this.messageWidget.EditText.HasFocus = false;
			}
			WidgetInputDevice widgetInputDevice = this.DetermineInputDevices();
			if (base.WidgetsHierarchyInput == null || base.WidgetsHierarchyInput.Devices != widgetInputDevice)
			{
				base.WidgetsHierarchyInput = new WidgetInput(widgetInputDevice);
			}
			if (this.GuiWidget.ParentWidget == null)
			{
				Widget.UpdateWidgetsHierarchy(this.GuiWidget);
			}
		}

		// Token: 0x0600211D RID: 8477 RVA: 0x0012BD98 File Offset: 0x00129F98
		public WidgetInputDevice DetermineInputDevices()
		{
			if ((this.PlayerData.SubsystemPlayers.PlayersData.Count > 0 && this.PlayerData.IsMainPlayer) || (CommonLib.WorkType == WorkType.Local && this.PlayerData == this.PlayerData.SubsystemPlayers.PlayersData[0]))
			{
				WidgetInputDevice widgetInputDevice = WidgetInputDevice.None;
				foreach (PlayerData playersDatum in this.PlayerData.SubsystemPlayers.PlayersData)
				{
					if (playersDatum != this.PlayerData)
					{
						widgetInputDevice |= playersDatum.InputDevice;
					}
				}
				return (WidgetInputDevice.All & ~widgetInputDevice) | WidgetInputDevice.Touch | this.PlayerData.InputDevice;
			}
			WidgetInputDevice widgetInputDevice2 = WidgetInputDevice.None;
			foreach (PlayerData playersDatum2 in this.PlayerData.SubsystemPlayers.PlayersData)
			{
				if (playersDatum2 == this.PlayerData)
				{
					break;
				}
				widgetInputDevice2 |= playersDatum2.InputDevice;
			}
			return (this.PlayerData.InputDevice & ~widgetInputDevice2) | WidgetInputDevice.Touch;
		}

		// Token: 0x0600211E RID: 8478 RVA: 0x0012BEE4 File Offset: 0x0012A0E4
		public bool IsCameraAllowed(Camera camera)
		{
			ComponentPlayer componentPlayer = this.PlayerData.ComponentPlayer;
			return componentPlayer == null || !componentPlayer.ComponentInput.IsControlledByVr || camera is FppCamera || camera is LoadingCamera || camera is DeathCamera;
		}

		// Token: 0x040016F2 RID: 5874
		public List<Camera> m_cameras = new List<Camera>();

		// Token: 0x040016F3 RID: 5875
		public Camera m_activeCamera;

		// Token: 0x040016FA RID: 5882
		public SubsystemTime subsystemTime;

		// Token: 0x040016FB RID: 5883
		public NetMessageWidget messageWidget;

		// Token: 0x040016FC RID: 5884
		public BitmapButtonWidget bitmapButtonWidget;

		// Token: 0x040016FD RID: 5885
		public NetPanelWidget NetPanelWidget;

		// Token: 0x040016FE RID: 5886
		public BitmapButtonWidget NetPlayerlistButton;

		// Token: 0x040016FF RID: 5887
		public CanvasWidget ControlsWidget;
	}
}
