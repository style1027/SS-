using System;
using System.Xml.Linq;
using Engine;
using TemplatesDatabase;

namespace Game
{
	// Token: 0x0200016F RID: 367
	public class ServerConfigScreen : Screen
	{
		// Token: 0x060007EF RID: 2031 RVA: 0x0002F8C0 File Offset: 0x0002DAC0
		public ServerConfigScreen()
		{
			XElement node = ContentManager.Get<XElement>("Screens/ServerConfigScreen", null);
			base.LoadContents(this, node);
			this.InitializeComponents();
		}

		// Token: 0x060007F0 RID: 2032 RVA: 0x0002F92C File Offset: 0x0002DB2C
		private void InitializeComponents()
		{
			this.m_basicConfigPanel = this.Children.Find<Widget>("BasicConfig", true);
			this.m_advancedConfigPanel = this.Children.Find<Widget>("AdvancedConfig", true);
			this.m_passwordButton = this.Children.Find<ButtonWidget>("PasswordButton", true);
			this.m_maxPlayersButton = this.Children.Find<ButtonWidget>("MaxPlayersButton", true);
			this.m_needLoginButton = this.Children.Find<ButtonWidget>("NeedLoginButton", true);
			this.m_randomSpawnButton = this.Children.Find<ButtonWidget>("RandomSpawnButton", true);
			this.m_daySpeedButton = this.Children.Find<ButtonWidget>("DaySpeedButton", true);
			this.m_recoverySpeedButton = this.Children.Find<ButtonWidget>("RecoverySpeedButton", true);
			this.m_disableBlocksButton = this.Children.Find<ButtonWidget>("DisableBlocksButton", true);
			this.m_keywordBlockingButton = this.Children.Find<ButtonWidget>("KeywordBlockingButton", true);
			this.m_descriptionLabel = this.Children.Find<LabelWidget>("Description", true);
		}

		// Token: 0x060007F1 RID: 2033 RVA: 0x0002FA38 File Offset: 0x0002DC38
		public override void Enter(object[] parameters)
		{
			if (parameters.Length != 0)
			{
				WorldSettings worldSettings = parameters[0] as WorldSettings;
				if (worldSettings != null)
				{
					this.m_worldSettings = worldSettings;
					this.m_originalWorldSettings = new WorldSettings();
					ValuesDictionary tempData = new ValuesDictionary();
					this.m_worldSettings.Save(tempData, false);
					this.m_originalWorldSettings.Load(tempData);
					this.LoadSettingsIntoUI();
					goto IL_65;
				}
			}
			this.m_worldSettings = new WorldSettings();
			this.m_originalWorldSettings = new WorldSettings();
			this.LoadSettingsIntoUI();
			IL_65:
			this.m_descriptionLabel.Text = StringsManager.GetString("ServerConfig.Password.Description");
		}

		// Token: 0x060007F2 RID: 2034 RVA: 0x0002FAC0 File Offset: 0x0002DCC0
		private void LoadSettingsIntoUI()
		{
			this.m_password = (this.m_worldSettings.Password ?? "");
			this.m_maxPlayers = (int)this.m_worldSettings.MaxOnlinePlayerCount;
			this.m_needLogin = this.m_worldSettings.IsNeedCommunityLogin;
			this.m_randomSpawn = this.m_worldSettings.RandomSpawnPosition;
			this.m_daySpeed = this.m_worldSettings.DaySpeed;
			this.m_recoverySpeed = this.m_worldSettings.RecoverFator;
			this.m_disableBlocks = (this.m_worldSettings.DisableBlocks ?? "");
			this.m_keywordBlocking = (this.m_worldSettings.KeywordBlocking ?? "");
		}

		// Token: 0x060007F3 RID: 2035 RVA: 0x0002FB70 File Offset: 0x0002DD70
		private void SaveUIIntoSettings()
		{
			this.m_worldSettings.Password = this.m_password;
			this.m_worldSettings.MaxOnlinePlayerCount = (ushort)MathUtils.Max(this.m_maxPlayers, 1);
			this.m_worldSettings.IsNeedCommunityLogin = this.m_needLogin;
			this.m_worldSettings.RandomSpawnPosition = this.m_randomSpawn;
			this.m_worldSettings.DaySpeed = MathUtils.Clamp(this.m_daySpeed, 0.1f, 1f);
			this.m_worldSettings.RecoverFator = MathUtils.Max(this.m_recoverySpeed, 0.1f);
			this.m_worldSettings.DisableBlocks = this.m_disableBlocks;
			this.m_worldSettings.KeywordBlocking = this.m_keywordBlocking;
		}

		// Token: 0x060007F4 RID: 2036 RVA: 0x0002FC28 File Offset: 0x0002DE28
		public override void Update()
		{
			this.m_basicConfigPanel.IsVisible = true;
			this.m_advancedConfigPanel.IsVisible = true;
			if (this.m_passwordButton != null && this.m_passwordButton.IsClicked)
			{
				DialogsManager.ShowDialog(null, new TextBoxDialog(LanguageControl.Get(new string[]
				{
					ServerConfigScreen.fName,
					"3"
				}), this.m_password, 16, delegate(string text)
				{
					if (text != null)
					{
						this.m_password = text;
						if (this.m_descriptionLabel != null)
						{
							this.m_descriptionLabel.Text = StringsManager.GetString("ServerConfig.Password.Description");
						}
					}
				}));
			}
			if (this.m_maxPlayersButton != null && this.m_maxPlayersButton.IsClicked)
			{
				DialogsManager.ShowDialog(null, new TextBoxDialog(LanguageControl.Get(new string[]
				{
					ServerConfigScreen.fName,
					"4"
				}), this.m_maxPlayers.ToString(), 3, delegate(string text)
				{
					int value;
					if (text != null && int.TryParse(text, out value) && value >= 1 && value <= 999)
					{
						this.m_maxPlayers = value;
						if (this.m_descriptionLabel != null)
						{
							this.m_descriptionLabel.Text = StringsManager.GetString("ServerConfig.MaxPlayers.Description");
						}
					}
				}));
			}
			if (this.m_needLoginButton != null && this.m_needLoginButton.IsClicked)
			{
				this.m_needLogin = !this.m_needLogin;
				if (this.m_descriptionLabel != null)
				{
					this.m_descriptionLabel.Text = StringsManager.GetString("ServerConfig.NeedLogin.Description");
				}
			}
			if (this.m_randomSpawnButton != null && this.m_randomSpawnButton.IsClicked)
			{
				this.m_randomSpawn = !this.m_randomSpawn;
				if (this.m_descriptionLabel != null)
				{
					this.m_descriptionLabel.Text = StringsManager.GetString("ServerConfig.RandomSpawn.Description");
				}
			}
			if (this.m_daySpeedButton != null && this.m_daySpeedButton.IsClicked)
			{
				DialogsManager.ShowDialog(null, new TextBoxDialog(LanguageControl.Get(new string[]
				{
					ServerConfigScreen.fName,
					"8"
				}), this.m_daySpeed.ToString("F1"), 5, delegate(string text)
				{
					float value;
					if (text != null && float.TryParse(text, out value) && value >= 0.1f && value <= 1f)
					{
						this.m_daySpeed = value;
						if (this.m_descriptionLabel != null)
						{
							this.m_descriptionLabel.Text = StringsManager.GetString("ServerConfig.DaySpeed.Description");
						}
					}
				}));
			}
			if (this.m_recoverySpeedButton != null && this.m_recoverySpeedButton.IsClicked)
			{
				DialogsManager.ShowDialog(null, new TextBoxDialog(LanguageControl.Get(new string[]
				{
					ServerConfigScreen.fName,
					"9"
				}), this.m_recoverySpeed.ToString("F1"), 5, delegate(string text)
				{
					float value;
					if (text != null && float.TryParse(text, out value) && value >= 0.1f)
					{
						this.m_recoverySpeed = value;
						if (this.m_descriptionLabel != null)
						{
							this.m_descriptionLabel.Text = StringsManager.GetString("ServerConfig.RecoverySpeed.Description");
						}
					}
				}));
			}
			if (this.m_disableBlocksButton != null && this.m_disableBlocksButton.IsClicked)
			{
				DialogsManager.ShowDialog(null, new TextBoxDialog(LanguageControl.Get(new string[]
				{
					ServerConfigScreen.fName,
					"10"
				}), this.m_disableBlocks, 1000, delegate(string text)
				{
					if (text != null)
					{
						this.m_disableBlocks = text;
						if (this.m_descriptionLabel != null)
						{
							this.m_descriptionLabel.Text = StringsManager.GetString("ServerConfig.DisableBlocks.Description");
						}
					}
				}));
			}
			if (this.m_keywordBlockingButton != null && this.m_keywordBlockingButton.IsClicked)
			{
				DialogsManager.ShowDialog(null, new TextBoxDialog(LanguageControl.Get(new string[]
				{
					ServerConfigScreen.fName,
					"12"
				}), this.m_keywordBlocking, 1000, delegate(string text)
				{
					if (text != null)
					{
						this.m_keywordBlocking = text;
						if (this.m_descriptionLabel != null)
						{
							this.m_descriptionLabel.Text = StringsManager.GetString("ServerConfig.KeywordBlocking.Description");
						}
					}
				}));
			}
			if (this.m_passwordButton != null)
			{
				this.m_passwordButton.Text = (string.IsNullOrEmpty(this.m_password) ? LanguageControl.Get(new string[]
				{
					"Usual",
					"none"
				}) : "***");
			}
			if (this.m_maxPlayersButton != null)
			{
				this.m_maxPlayersButton.Text = this.m_maxPlayers.ToString();
			}
			if (this.m_needLoginButton != null)
			{
				this.m_needLoginButton.Text = (this.m_needLogin ? LanguageControl.Get(new string[]
				{
					"Usual",
					"yes"
				}) : LanguageControl.Get(new string[]
				{
					"Usual",
					"no"
				}));
			}
			if (this.m_randomSpawnButton != null)
			{
				this.m_randomSpawnButton.Text = (this.m_randomSpawn ? LanguageControl.Get(new string[]
				{
					"Usual",
					"yes"
				}) : LanguageControl.Get(new string[]
				{
					"Usual",
					"no"
				}));
			}
			if (this.m_daySpeedButton != null)
			{
				this.m_daySpeedButton.Text = this.m_daySpeed.ToString("F1");
			}
			if (this.m_recoverySpeedButton != null)
			{
				this.m_recoverySpeedButton.Text = this.m_recoverySpeed.ToString("F1");
			}
			if (this.m_disableBlocksButton != null)
			{
				this.m_disableBlocksButton.Text = (string.IsNullOrEmpty(this.m_disableBlocks) ? LanguageControl.Get(new string[]
				{
					"Usual",
					"none"
				}) : ((this.m_disableBlocks.Length > 20) ? (this.m_disableBlocks.Substring(0, 20) + "...") : this.m_disableBlocks));
			}
			if (this.m_keywordBlockingButton != null)
			{
				this.m_keywordBlockingButton.Text = (string.IsNullOrEmpty(this.m_keywordBlocking) ? LanguageControl.Get(new string[]
				{
					"Usual",
					"none"
				}) : ((this.m_keywordBlocking.Length > 20) ? (this.m_keywordBlocking.Substring(0, 20) + "...") : this.m_keywordBlocking));
			}
			if (base.Input.Back || base.Input.Cancel || this.Children.Find<ButtonWidget>("TopBar.Back", true).IsClicked)
			{
				this.SaveUIIntoSettings();
				ScreensManager.SwitchScreen(ScreensManager.PreviousScreen, new object[]
				{
					this.m_worldSettings
				});
			}
		}

		// Token: 0x040003AB RID: 939
		public WorldSettings m_worldSettings;

		// Token: 0x040003AC RID: 940
		public WorldSettings m_originalWorldSettings;

		// Token: 0x040003AD RID: 941
		public Widget m_basicConfigPanel;

		// Token: 0x040003AE RID: 942
		public Widget m_advancedConfigPanel;

		// Token: 0x040003AF RID: 943
		public ButtonWidget m_passwordButton;

		// Token: 0x040003B0 RID: 944
		public ButtonWidget m_maxPlayersButton;

		// Token: 0x040003B1 RID: 945
		public ButtonWidget m_needLoginButton;

		// Token: 0x040003B2 RID: 946
		public ButtonWidget m_randomSpawnButton;

		// Token: 0x040003B3 RID: 947
		public ButtonWidget m_daySpeedButton;

		// Token: 0x040003B4 RID: 948
		public ButtonWidget m_recoverySpeedButton;

		// Token: 0x040003B5 RID: 949
		public ButtonWidget m_disableBlocksButton;

		// Token: 0x040003B6 RID: 950
		public ButtonWidget m_keywordBlockingButton;

		// Token: 0x040003B7 RID: 951
		public LabelWidget m_descriptionLabel;

		// Token: 0x040003B8 RID: 952
		public string m_password = "";

		// Token: 0x040003B9 RID: 953
		public int m_maxPlayers = 20;

		// Token: 0x040003BA RID: 954
		public bool m_needLogin;

		// Token: 0x040003BB RID: 955
		public bool m_randomSpawn;

		// Token: 0x040003BC RID: 956
		public float m_daySpeed = 1f;

		// Token: 0x040003BD RID: 957
		public float m_recoverySpeed = 1f;

		// Token: 0x040003BE RID: 958
		public string m_disableBlocks = "";

		// Token: 0x040003BF RID: 959
		public string m_keywordBlocking = "";

		// Token: 0x040003C0 RID: 960
		public static string fName = "ServerConfigScreen";
	}
}
