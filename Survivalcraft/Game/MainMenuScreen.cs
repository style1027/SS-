using System;
using System.Collections.Generic;
using System.Linq;
using System.Xml.Linq;
using Engine;
using Engine.Input;
using Game.NetWork;

namespace Game
{
	// Token: 0x02000191 RID: 401
	public class MainMenuScreen : Screen
	{
		// Token: 0x06000A49 RID: 2633 RVA: 0x000684A8 File Offset: 0x000666A8
		public MainMenuScreen()
		{
			XElement node = ContentManager.Get<XElement>("Screens/MainMenuScreen", null);
			base.LoadContents(this, node);
			this.m_showBulletinButton = this.Children.Find<ButtonWidget>("BulletinButton", true);
			this.m_bulletinStackPanel = this.Children.Find<StackPanelWidget>("BulletinStackPanel", true);
			this.m_copyrightLabel = this.Children.Find<LabelWidget>("CopyrightLabel", true);
			this.m_languageSwitchButton = this.Children.Find<BevelledButtonWidget>("LanguageButton", true);
			this.m_helpButton = this.Children.Find<BevelledButtonWidget>("LanguageButton", true);
			this.m_languageSwitchButton.m_clickableWidget.ClickAction += MainMenuScreen.OnLanguageButtonClick;
			string languageType = (!ModsManager.Configs.ContainsKey("Language")) ? "zh-CN" : ModsManager.Configs["Language"];
			this.m_bulletinStackPanel.IsVisible = (languageType == "zh-CN");
			this.m_copyrightLabel.IsVisible = (languageType != "zh-CN");
			this.m_versionString = "Version 2.4  Net_x25.01.17";
		}

		// Token: 0x06000A4A RID: 2634 RVA: 0x000685C8 File Offset: 0x000667C8
		public override void Enter(object[] parameters)
		{
			this.Children.Find<MotdWidget>(true).Restart();
			if (SettingsManager.IsolatedStorageMigrationCounter < 3)
			{
				SettingsManager.IsolatedStorageMigrationCounter++;
				VersionConverter126To127.MigrateDataFromIsolatedStorageWithDialog();
			}
			if (CommonLib.Net.CurrentStage == NetNode.Stage.Connected)
			{
				CommonLib.Net.Stop(null);
			}
			if (MotdManager.CanShowBulletin)
			{
				MotdManager.ShowBulletin();
			}
		}

		// Token: 0x06000A4B RID: 2635 RVA: 0x00068623 File Offset: 0x00066823
		public override void Leave()
		{
			Keyboard.BackButtonQuitsApp = false;
		}

		// Token: 0x06000A4C RID: 2636 RVA: 0x0006862C File Offset: 0x0006682C
		public static void OnLanguageButtonClick()
		{
			DialogsManager.ShowDialog(null, new ListSelectionDialog(null, LanguageControl.LanguageTypes, 70f, (object item) => (string)item, delegate(object item)
			{
				SettingsUiScreen.ChangeLanguage((string)item);
			}));
		}

		// Token: 0x06000A4D RID: 2637 RVA: 0x00068690 File Offset: 0x00066890
		public override void Update()
		{
			this.Children.Find<LabelWidget>("Version", true).Text = this.m_versionString;
			RectangleWidget rectangleWidget = this.Children.Find<RectangleWidget>("Logo", true);
			float scale = 1f + 0.02f * MathUtils.Sin(1.5f * (float)MathUtils.Remainder(Time.FrameStartTime, 10000.0));
			rectangleWidget.RenderTransform = Matrix.CreateTranslation((0f - rectangleWidget.ActualSize.X) / 2f, (0f - rectangleWidget.ActualSize.Y) / 2f, 0f) * Matrix.CreateScale(scale, scale, 1f) * Matrix.CreateTranslation(rectangleWidget.ActualSize.X / 2f, rectangleWidget.ActualSize.Y / 2f, 0f);
			if (this.Children.Find<ButtonWidget>("Play", true).IsClicked)
			{
				ScreensManager.SwitchScreen("Play", Array.Empty<object>());
			}
			if (this.Children.Find<ButtonWidget>("Settings", true).IsClicked)
			{
				ScreensManager.SwitchScreen("Settings", Array.Empty<object>());
			}
			if (this.Children.Find<ButtonWidget>("LanguageButton", true).IsClicked)
			{
				Dictionary<string, string> languageMap = new Dictionary<string, string>
				{
					{
						"简体中文",
						"zh-CN"
					},
					{
						"English",
						"en-US"
					},
					{
						"Русский",
						"ru-RU"
					},
					{
						"Português",
						"pt-PT"
					}
				};
				List<string> displayItems = languageMap.Keys.ToList<string>();
				DialogsManager.ShowDialog(null, new ListSelectionDialog(null, displayItems, 70f, (object item) => (string)item, delegate(object item)
				{
					string code;
					if (languageMap.TryGetValue((string)item, out code))
					{
						SettingsUiScreen.ChangeLanguage(code);
					}
				}));
			}
			if (this.Children.Find<ButtonWidget>("HelpButton", true).IsClicked)
			{
				ScreensManager.SwitchScreen("Help", Array.Empty<object>());
			}
			if (this.Children.Find<BevelledButtonWidget>("Manage", true).IsClicked)
			{
				List<string> list = new List<string>
				{
					LanguageControl.Get("ContentScreen", 1),
					LanguageControl.Get("ContentScreen", 2),
					LanguageControl.Get("ContentScreen", 3)
				};
				DialogsManager.ShowDialog(null, new ListSelectionDialog(null, list, 70f, (object item) => (string)item, delegate(object item)
				{
					string selectionResult = (string)item;
					if (selectionResult == LanguageControl.Get("ContentScreen", 1))
					{
						ScreensManager.SwitchScreen("ModsManageContent", Array.Empty<object>());
						return;
					}
					if (selectionResult == LanguageControl.Get("ContentScreen", 2))
					{
						ScreensManager.SwitchScreen("ManageContent", Array.Empty<object>());
						return;
					}
					if (selectionResult == LanguageControl.Get("ContentScreen", 3))
					{
						ScreensManager.SwitchScreen("Content", Array.Empty<object>());
					}
				}));
			}
			if (this.m_showBulletinButton.IsClicked)
			{
				if (MotdManager.m_bulletin != null && MotdManager.m_bulletin.Title.ToLower() != "null")
				{
					MotdManager.ShowBulletin();
				}
				else
				{
					DialogsManager.ShowDialog(null, new MessageDialog("公告获取失败", "当前暂无发布公告，\n或者没有联网获取公告信息", LanguageControl.Ok, null, null));
				}
			}
			if (this.Children.Find<ButtonWidget>("Online", true).IsClicked)
			{
				ScreensManager.SwitchScreen("NewNetPlay", Array.Empty<object>());
			}
			if ((base.Input.Back && !Keyboard.BackButtonQuitsApp) || base.Input.IsKeyDownOnce(Key.Escape))
			{
				Window.Close();
			}
		}

		// Token: 0x04000621 RID: 1569
		public string m_versionString = string.Empty;

		// Token: 0x04000622 RID: 1570
		public bool m_versionStringTrial;

		// Token: 0x04000623 RID: 1571
		public ButtonWidget m_showBulletinButton;

		// Token: 0x04000624 RID: 1572
		public StackPanelWidget m_bulletinStackPanel;

		// Token: 0x04000625 RID: 1573
		public LabelWidget m_copyrightLabel;

		// Token: 0x04000626 RID: 1574
		public BevelledButtonWidget m_languageSwitchButton;

		// Token: 0x04000627 RID: 1575
		public BevelledButtonWidget m_helpButton;
	}
}
