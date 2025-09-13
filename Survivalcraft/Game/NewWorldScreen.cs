using System;
using System.Collections.Generic;
using System.Xml.Linq;
using Game.NetWork;

namespace Game
{
	// Token: 0x02000194 RID: 404
	public class NewWorldScreen : Screen
	{
		// Token: 0x06000A74 RID: 2676 RVA: 0x0006AA50 File Offset: 0x00068C50
		private bool IsFromMultiplayerFlow()
		{
			return ScreensManager.PreviousScreen is NewNetPlayScreen;
		}

		// Token: 0x06000A75 RID: 2677 RVA: 0x0006AA60 File Offset: 0x00068C60
		public NewWorldScreen()
		{
			XElement node = ContentManager.Get<XElement>("Screens/NewWorldScreen", null);
			base.LoadContents(this, node);
			this.m_nameTextBox = this.Children.Find<TextBoxWidget>("Name", true);
			this.m_seedTextBox = this.Children.Find<TextBoxWidget>("Seed", true);
			this.m_gameModeButton = this.Children.Find<ButtonWidget>("GameMode", true);
			this.m_startingPositionButton = this.Children.Find<ButtonWidget>("StartingPosition", true);
			this.m_worldOptionsButton = this.Children.Find<ButtonWidget>("WorldOptions", true);
			this.m_serverConfigButton = this.Children.Find<ButtonWidget>("ServerConfig", true);
			this.m_blankSeedLabel = this.Children.Find<LabelWidget>("BlankSeed", true);
			this.m_descriptionLabel = this.Children.Find<LabelWidget>("Description", true);
			this.m_errorLabel = this.Children.Find<LabelWidget>("Error", true);
			this.m_playButton = this.Children.Find<ButtonWidget>("Play", true);
			this.m_nameTextBox.TextChanged += delegate(TextBoxWidget <p0>)
			{
				this.m_worldSettings.Name = this.m_nameTextBox.Text;
			};
			this.m_seedTextBox.TextChanged += delegate(TextBoxWidget <p0>)
			{
				this.m_worldSettings.Seed = this.m_seedTextBox.Text;
			};
		}

		// Token: 0x06000A76 RID: 2678 RVA: 0x0006ABA8 File Offset: 0x00068DA8
		public override void Enter(object[] parameters)
		{
			if (ScreensManager.PreviousScreen.GetType() != typeof(WorldOptionsScreen) && ScreensManager.PreviousScreen.GetType().Name != "ServerConfigScreen")
			{
				this.m_worldSettings = new WorldSettings
				{
					Name = WorldsManager.NewWorldNames[this.m_random.Int(0, WorldsManager.NewWorldNames.Count - 1)],
					OriginalSerializationVersion = VersionsManager.SerializationVersion
				};
				this.m_worldSettings.RunServer = true;
				this.m_worldSettings.IsNeedCommunityLogin = true;
				return;
			}
			if (parameters.Length != 0)
			{
				WorldSettings worldSettings = parameters[0] as WorldSettings;
				if (worldSettings != null)
				{
					this.m_worldSettings = worldSettings;
				}
			}
		}

		// Token: 0x06000A77 RID: 2679 RVA: 0x0006AC60 File Offset: 0x00068E60
		public override void Update()
		{
			if (this.m_gameModeButton.IsClicked)
			{
				List<GameMode> gameModeList = new List<GameMode>
				{
					GameMode.Creative,
					GameMode.Survival,
					GameMode.Challenging,
					GameMode.Harmless,
					GameMode.Cruel,
					GameMode.Adventure
				};
				DialogsManager.ShowDialog(null, new ListSelectionDialog(string.Empty, gameModeList, 60f, (object item) => LanguageControl.Get(new string[]
				{
					"GameMode",
					((GameMode)item).ToString()
				}), delegate(object item)
				{
					this.m_worldSettings.GameMode = (GameMode)item;
				}));
			}
			if (this.m_startingPositionButton.IsClicked)
			{
				IList<int> enumValues2 = EnumUtils.GetEnumValues(typeof(StartingPositionMode));
				this.m_worldSettings.StartingPositionMode = (StartingPositionMode)((enumValues2.IndexOf((int)this.m_worldSettings.StartingPositionMode) + 1) % enumValues2.Count);
			}
			bool flag = WorldsManager.ValidateWorldName(this.m_worldSettings.Name);
			this.m_nameTextBox.Text = this.m_worldSettings.Name;
			this.m_seedTextBox.Text = this.m_worldSettings.Seed;
			this.m_gameModeButton.Text = LanguageControl.Get(new string[]
			{
				"GameMode",
				this.m_worldSettings.GameMode.ToString()
			}) + "...";
			this.m_startingPositionButton.Text = LanguageControl.Get(new string[]
			{
				"StartingPositionMode",
				this.m_worldSettings.StartingPositionMode.ToString()
			}) + "...";
			this.m_playButton.IsVisible = flag;
			this.m_errorLabel.IsVisible = !flag;
			this.m_blankSeedLabel.IsVisible = (this.m_worldSettings.Seed.Length == 0 && !this.m_seedTextBox.HasFocus);
			this.m_descriptionLabel.Text = StringsManager.GetString("GameMode." + this.m_worldSettings.GameMode.ToString() + ".Description");
			if (this.m_worldOptionsButton.IsClicked)
			{
				ScreensManager.SwitchScreen("WorldOptions", new object[]
				{
					this.m_worldSettings,
					false
				});
			}
			if (this.m_serverConfigButton.IsClicked)
			{
				ScreensManager.SwitchScreen("ServerConfig", new object[]
				{
					this.m_worldSettings
				});
			}
			if (this.m_playButton.IsClicked && WorldsManager.ValidateWorldName(this.m_nameTextBox.Text))
			{
				WorldInfo worldInfo = WorldsManager.CreateWorld(this.m_worldSettings);
				if (this.m_worldSettings.GameMode != GameMode.Creative)
				{
					this.m_worldSettings.ResetOptionsForNonCreativeMode();
				}
				if (this.IsFromMultiplayerFlow())
				{
					RoomSettingsScreen roomSettingsScreen = ScreensManager.FindScreen<RoomSettingsScreen>("RoomSettings");
					if (roomSettingsScreen != null)
					{
						roomSettingsScreen.Initialize(worldInfo);
						ScreensManager.SwitchScreen("RoomSettings", Array.Empty<object>());
					}
					else
					{
						ScreensManager.SwitchScreen("NewNetPlay", Array.Empty<object>());
					}
				}
				else if (SettingsManager.AllowLanConnection)
				{
					if (CommonLib.StartServer())
					{
						string name = "GameLoading";
						object[] array = new object[2];
						array[0] = worldInfo;
						ScreensManager.SwitchScreen(name, array);
					}
					else
					{
						DialogsManager.ShowDialog(this, new MessageDialog("提示", "创建服务器失败，端口已被占用", "确定", null, delegate(MessageDialogButton txt)
						{
							CommonLib.Net.StopImmediate();
							DialogsManager.HideAllDialogs();
						}));
					}
				}
				else
				{
					string name2 = "GameLoading";
					object[] array2 = new object[2];
					array2[0] = worldInfo;
					ScreensManager.SwitchScreen(name2, array2);
				}
			}
			if (base.Input.Back || base.Input.Cancel || this.Children.Find<ButtonWidget>("TopBar.Back", true).IsClicked)
			{
				if (this.IsFromMultiplayerFlow())
				{
					ScreensManager.SwitchScreen("NewNetPlay", Array.Empty<object>());
					return;
				}
				ScreensManager.SwitchScreen("Play", Array.Empty<object>());
			}
		}

		// Token: 0x0400064C RID: 1612
		public TextBoxWidget m_nameTextBox;

		// Token: 0x0400064D RID: 1613
		public TextBoxWidget m_seedTextBox;

		// Token: 0x0400064E RID: 1614
		public ButtonWidget m_gameModeButton;

		// Token: 0x0400064F RID: 1615
		public ButtonWidget m_startingPositionButton;

		// Token: 0x04000650 RID: 1616
		public ButtonWidget m_worldOptionsButton;

		// Token: 0x04000651 RID: 1617
		public ButtonWidget m_serverConfigButton;

		// Token: 0x04000652 RID: 1618
		public LabelWidget m_blankSeedLabel;

		// Token: 0x04000653 RID: 1619
		public LabelWidget m_descriptionLabel;

		// Token: 0x04000654 RID: 1620
		public LabelWidget m_errorLabel;

		// Token: 0x04000655 RID: 1621
		public static string fName = "NewWorldScreen";

		// Token: 0x04000656 RID: 1622
		public ButtonWidget m_playButton;

		// Token: 0x04000657 RID: 1623
		public Random m_random = new Random();

		// Token: 0x04000658 RID: 1624
		public WorldSettings m_worldSettings;
	}
}
