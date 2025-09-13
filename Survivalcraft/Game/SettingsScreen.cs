using System;
using System.Xml.Linq;

namespace Game
{
	// Token: 0x020001A7 RID: 423
	public class SettingsScreen : Screen
	{
		// Token: 0x06000AF7 RID: 2807 RVA: 0x00070808 File Offset: 0x0006EA08
		public SettingsScreen()
		{
			XElement node = ContentManager.Get<XElement>("Screens/SettingsScreen", null);
			base.LoadContents(this, node);
			this.m_performanceButton = this.Children.Find<ButtonWidget>("Performance", true);
			this.m_graphicsButton = this.Children.Find<ButtonWidget>("Graphics", true);
			this.m_uiButton = this.Children.Find<ButtonWidget>("Ui", true);
			this.m_compatibilityButton = this.Children.Find<ButtonWidget>("Compatibility", true);
			this.m_audioButton = this.Children.Find<ButtonWidget>("Audio", true);
			this.m_controlsButton = this.Children.Find<ButtonWidget>("Controls", true);
		}

		// Token: 0x06000AF8 RID: 2808 RVA: 0x000708B9 File Offset: 0x0006EAB9
		public override void Enter(object[] parameters)
		{
			if (this.m_previousScreen == null)
			{
				this.m_previousScreen = ScreensManager.PreviousScreen;
			}
		}

		// Token: 0x06000AF9 RID: 2809 RVA: 0x000708D0 File Offset: 0x0006EAD0
		public override void Update()
		{
			if (GameManager.Project != null)
			{
				GameManager.UpdateProject();
			}
			if (this.m_performanceButton.IsClicked)
			{
				ScreensManager.SwitchScreen("SettingsPerformance", Array.Empty<object>());
			}
			if (this.m_graphicsButton.IsClicked)
			{
				ScreensManager.SwitchScreen("SettingsGraphics", Array.Empty<object>());
			}
			if (this.m_uiButton.IsClicked)
			{
				ScreensManager.SwitchScreen("SettingsUi", Array.Empty<object>());
			}
			if (this.m_compatibilityButton.IsClicked)
			{
				ScreensManager.SwitchScreen("SettingsCompatibility", Array.Empty<object>());
			}
			if (this.m_audioButton.IsClicked)
			{
				ScreensManager.SwitchScreen("SettingsAudio", Array.Empty<object>());
			}
			if (this.m_controlsButton.IsClicked)
			{
				ScreensManager.SwitchScreen("SettingsControls", Array.Empty<object>());
			}
			if (base.Input.Back || base.Input.Cancel || this.Children.Find<ButtonWidget>("TopBar.Back", true).IsClicked)
			{
				ScreensManager.SwitchScreen(this.m_previousScreen, Array.Empty<object>());
				this.m_previousScreen = null;
			}
		}

		// Token: 0x040006F1 RID: 1777
		public Screen m_previousScreen;

		// Token: 0x040006F2 RID: 1778
		public ButtonWidget m_performanceButton;

		// Token: 0x040006F3 RID: 1779
		public ButtonWidget m_graphicsButton;

		// Token: 0x040006F4 RID: 1780
		public ButtonWidget m_uiButton;

		// Token: 0x040006F5 RID: 1781
		public ButtonWidget m_compatibilityButton;

		// Token: 0x040006F6 RID: 1782
		public ButtonWidget m_audioButton;

		// Token: 0x040006F7 RID: 1783
		public ButtonWidget m_controlsButton;
	}
}
