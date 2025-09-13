using System;
using System.Collections.Generic;
using System.Xml.Linq;
using Engine;

namespace Game
{
	// Token: 0x020001A8 RID: 424
	public class SettingsUiScreen : Screen
	{
		// Token: 0x06000AFA RID: 2810 RVA: 0x000709DC File Offset: 0x0006EBDC
		public SettingsUiScreen()
		{
			XElement node = ContentManager.Get<XElement>("Screens/SettingsUiScreen", null);
			base.LoadContents(this, node);
			this.m_windowModeContainer = this.Children.Find<ContainerWidget>("WindowModeContainer", true);
			this.m_languageButton = this.Children.Find<BevelledButtonWidget>("LanguageButton", true);
			this.m_displayLogButton = this.Children.Find<ButtonWidget>("DisplayLogButton", true);
			this.m_windowModeButton = this.Children.Find<ButtonWidget>("WindowModeButton", true);
			this.m_uiScaleSlider = this.Children.Find<SliderWidget>("UIScaleSlider", true);
			this.m_upsideDownButton = this.Children.Find<ButtonWidget>("UpsideDownButton", true);
			this.m_hideMoveLookPadsButton = this.Children.Find<ButtonWidget>("HideMoveLookPads", true);
			this.m_showGuiInScreenshotsButton = this.Children.Find<ButtonWidget>("ShowGuiInScreenshotsButton", true);
			this.m_showLogoInScreenshotsButton = this.Children.Find<ButtonWidget>("ShowLogoInScreenshotsButton", true);
			this.m_screenshotSizeButton = this.Children.Find<ButtonWidget>("ScreenshotSizeButton", true);
			this.m_communityContentModeButton = this.Children.Find<ButtonWidget>("CommunityContentModeButton", true);
		}

		// Token: 0x06000AFB RID: 2811 RVA: 0x00070B00 File Offset: 0x0006ED00
		public override void Enter(object[] parameters)
		{
			this.m_windowModeContainer.IsVisible = true;
		}

		// Token: 0x06000AFC RID: 2812 RVA: 0x00070B10 File Offset: 0x0006ED10
		public override void Update()
		{
			if (GameManager.Project != null)
			{
				GameManager.UpdateProject();
			}
			if (this.m_windowModeButton.IsClicked)
			{
				SettingsManager.WindowMode = (SettingsManager.WindowMode + 1) % (WindowMode)EnumUtils.GetEnumValues(typeof(WindowMode)).Count;
			}
			if (this.m_uiScaleSlider.SlidingCompleted)
			{
				SettingsManager.UIScale = this.m_uiScaleSlider.Value;
			}
			if (this.m_languageButton.IsClicked)
			{
				SettingsUiScreen.OnLanguageButtonClick();
			}
			if (this.m_displayLogButton.IsClicked)
			{
				SettingsManager.DisplayLog = !SettingsManager.DisplayLog;
			}
			if (!this.m_uiScaleSlider.IsSliding)
			{
				this.m_uiScaleSlider.Value = SettingsManager.UIScale;
			}
			this.m_uiScaleSlider.Text = string.Format("{0:0}%", this.m_uiScaleSlider.Value * 100f);
			if (this.m_upsideDownButton.IsClicked)
			{
				SettingsManager.UpsideDownLayout = !SettingsManager.UpsideDownLayout;
			}
			if (this.m_hideMoveLookPadsButton.IsClicked)
			{
				SettingsManager.HideMoveLookPads = !SettingsManager.HideMoveLookPads;
			}
			if (this.m_showGuiInScreenshotsButton.IsClicked)
			{
				SettingsManager.ShowGuiInScreenshots = !SettingsManager.ShowGuiInScreenshots;
			}
			if (this.m_showLogoInScreenshotsButton.IsClicked)
			{
				SettingsManager.ShowLogoInScreenshots = !SettingsManager.ShowLogoInScreenshots;
			}
			if (this.m_screenshotSizeButton.IsClicked)
			{
				SettingsManager.ScreenshotSize = (SettingsManager.ScreenshotSize + 1) % (ScreenshotSize)EnumUtils.GetEnumValues(typeof(ScreenshotSize)).Count;
			}
			if (this.m_communityContentModeButton.IsClicked)
			{
				SettingsManager.CommunityContentMode = (SettingsManager.CommunityContentMode + 1) % (CommunityContentMode)EnumUtils.GetEnumValues(typeof(CommunityContentMode)).Count;
			}
			this.m_windowModeButton.Text = LanguageControl.Get(new string[]
			{
				"WindowMode",
				SettingsManager.WindowMode.ToString()
			});
			this.m_languageButton.Text = LanguageControl.Get(new string[]
			{
				"Language",
				"Name"
			});
			this.m_displayLogButton.Text = (SettingsManager.DisplayLog ? LanguageControl.Yes : LanguageControl.No);
			this.m_upsideDownButton.Text = (SettingsManager.UpsideDownLayout ? LanguageControl.Yes : LanguageControl.No);
			this.m_hideMoveLookPadsButton.Text = (SettingsManager.HideMoveLookPads ? LanguageControl.Yes : LanguageControl.No);
			this.m_showGuiInScreenshotsButton.Text = (SettingsManager.ShowGuiInScreenshots ? LanguageControl.Yes : LanguageControl.No);
			this.m_showLogoInScreenshotsButton.Text = (SettingsManager.ShowLogoInScreenshots ? LanguageControl.Yes : LanguageControl.No);
			this.m_screenshotSizeButton.Text = LanguageControl.Get(new string[]
			{
				"ScreenshotSize",
				SettingsManager.ScreenshotSize.ToString()
			});
			this.m_communityContentModeButton.Text = LanguageControl.Get(new string[]
			{
				"CommunityContentMode",
				SettingsManager.CommunityContentMode.ToString()
			});
			if (base.Input.Back || base.Input.Cancel || this.Children.Find<ButtonWidget>("TopBar.Back", true).IsClicked)
			{
				ScreensManager.SwitchScreen(ScreensManager.PreviousScreen, Array.Empty<object>());
			}
		}

		// Token: 0x06000AFD RID: 2813 RVA: 0x00070E48 File Offset: 0x0006F048
		public static void OnLanguageButtonClick()
		{
			DialogsManager.ShowDialog(null, new ListSelectionDialog(null, LanguageControl.LanguageTypes, 70f, (object item) => (string)item, delegate(object item)
			{
				SettingsUiScreen.ChangeLanguage((string)item);
			}));
		}

		// Token: 0x06000AFE RID: 2814 RVA: 0x00070EAC File Offset: 0x0006F0AC
		public static void ChangeLanguage(string languageType)
		{
			if (string.IsNullOrEmpty(languageType))
			{
				Console.WriteLine("无效的语言类型: " + languageType);
				return;
			}
			LanguageControl.Initialize(languageType);
			foreach (ModEntity mod in ModsManager.ModList)
			{
				mod.LoadLauguage();
			}
			Dictionary<string, object> objs = new Dictionary<string, object>();
			foreach (KeyValuePair<string, Screen> screen in ScreensManager.m_screens)
			{
				Type type = screen.Value.GetType();
				try
				{
					object obj = Activator.CreateInstance(type);
					objs.Add(screen.Key, obj);
				}
				catch (Exception ex)
				{
					Console.WriteLine("无法实例化屏幕对象,语言文件错误 " + type.FullName + ": " + ex.Message);
				}
			}
			foreach (KeyValuePair<string, object> obj2 in objs)
			{
				ScreensManager.m_screens[obj2.Key] = (obj2.Value as Screen);
			}
			CraftingRecipesManager.Initialize();
			ScreensManager.SwitchScreen("MainMenu", Array.Empty<object>());
		}

		// Token: 0x040006F8 RID: 1784
		public ContainerWidget m_windowModeContainer;

		// Token: 0x040006F9 RID: 1785
		public ButtonWidget m_windowModeButton;

		// Token: 0x040006FA RID: 1786
		public ButtonWidget m_languageButton;

		// Token: 0x040006FB RID: 1787
		public ButtonWidget m_displayLogButton;

		// Token: 0x040006FC RID: 1788
		public SliderWidget m_uiScaleSlider;

		// Token: 0x040006FD RID: 1789
		public ButtonWidget m_upsideDownButton;

		// Token: 0x040006FE RID: 1790
		public ButtonWidget m_hideMoveLookPadsButton;

		// Token: 0x040006FF RID: 1791
		public ButtonWidget m_showGuiInScreenshotsButton;

		// Token: 0x04000700 RID: 1792
		public ButtonWidget m_showLogoInScreenshotsButton;

		// Token: 0x04000701 RID: 1793
		public ButtonWidget m_screenshotSizeButton;

		// Token: 0x04000702 RID: 1794
		public ButtonWidget m_communityContentModeButton;

		// Token: 0x04000703 RID: 1795
		public static string fName = "SettingsUiScreen";
	}
}
