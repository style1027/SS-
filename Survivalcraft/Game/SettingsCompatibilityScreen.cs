using System;
using System.Xml.Linq;

namespace Game
{
	// Token: 0x020001A3 RID: 419
	public class SettingsCompatibilityScreen : Screen
	{
		// Token: 0x06000AEB RID: 2795 RVA: 0x0006F398 File Offset: 0x0006D598
		public SettingsCompatibilityScreen()
		{
			XElement node = ContentManager.Get<XElement>("Screens/SettingsCompatibilityScreen", null);
			base.LoadContents(this, node);
			this.m_singlethreadedTerrainUpdateButton = this.Children.Find<ButtonWidget>("SinglethreadedTerrainUpdateButton", true);
			this.m_useAudioTrackCachingButton = this.Children.Find<ButtonWidget>("UseAudioTrackCachingButton", true);
			this.m_disableAudioTrackCachingContainer = this.Children.Find<ContainerWidget>("DisableAudioTrackCachingContainer", true);
			this.m_useReducedZRangeButton = this.Children.Find<ButtonWidget>("UseReducedZRangeButton", true);
			this.m_enableModButton = this.Children.Find<ButtonWidget>("EnableMod", true);
			this.m_allowLanConnectionButton = this.Children.Find<ButtonWidget>("AllowLanConnectionButton", true);
			this.m_useReducedZRangeContainer = this.Children.Find<ContainerWidget>("UseReducedZRangeContainer", true);
			this.m_viewGameLogButton = this.Children.Find<ButtonWidget>("ViewGameLogButton", true);
			this.m_resetDefaultsButton = this.Children.Find<ButtonWidget>("ResetDefaultsButton", true);
			this.m_descriptionLabel = this.Children.Find<LabelWidget>("Description", true);
			this.AudioCrackPanel = this.Children.Find<UniformSpacingPanelWidget>("DisableAudioTrackCachingContainer", true);
		}

		// Token: 0x06000AEC RID: 2796 RVA: 0x0006F4BC File Offset: 0x0006D6BC
		public override void Enter(object[] parameters)
		{
			this.m_descriptionLabel.Text = string.Empty;
			this.m_useReducedZRangeContainer.IsVisible = false;
		}

		// Token: 0x06000AED RID: 2797 RVA: 0x0006F4DC File Offset: 0x0006D6DC
		public override void Update()
		{
			if (GameManager.Project != null)
			{
				GameManager.UpdateProject();
			}
			if (this.m_singlethreadedTerrainUpdateButton.IsClicked)
			{
				SettingsManager.MultithreadedTerrainUpdate = !SettingsManager.MultithreadedTerrainUpdate;
				this.m_descriptionLabel.Text = StringsManager.GetString("Settings.Compatibility.SinglethreadedTerrainUpdate.Description");
			}
			if (this.m_useReducedZRangeButton.IsClicked)
			{
				SettingsManager.UseReducedZRange = !SettingsManager.UseReducedZRange;
				this.m_descriptionLabel.Text = StringsManager.GetString("Settings.Compatibility.UseReducedZRange.Description");
			}
			if (this.m_enableModButton.IsClicked)
			{
				SettingsManager.EnableMod = !SettingsManager.EnableMod;
			}
			if (this.m_allowLanConnectionButton.IsClicked)
			{
				SettingsManager.AllowLanConnection = !SettingsManager.AllowLanConnection;
				this.m_descriptionLabel.Text = StringsManager.GetString("Settings.Compatibility.AllowLanConnection.Description");
			}
			if (this.m_viewGameLogButton.IsClicked)
			{
				DialogsManager.ShowDialog(null, new ViewGameLogDialog());
			}
			if (this.m_resetDefaultsButton.IsClicked)
			{
				SettingsManager.MultithreadedTerrainUpdate = true;
				SettingsManager.UseReducedZRange = false;
			}
			if (this.m_useAudioTrackCachingButton.IsClicked)
			{
				this.m_descriptionLabel.Text = "更换音频引擎需要重启游戏生效";
				DialogsManager.Confirm(this.m_descriptionLabel.Text, delegate(MessageDialogButton r)
				{
					SettingsManager.UseAudioCrack = !SettingsManager.UseAudioCrack;
					SettingsManager.SaveSettings();
					Environment.Exit(0);
				}, null);
			}
			this.m_useAudioTrackCachingButton.Text = (SettingsManager.UseAudioCrack ? LanguageControl.On : LanguageControl.Off);
			this.m_singlethreadedTerrainUpdateButton.Text = (SettingsManager.MultithreadedTerrainUpdate ? LanguageControl.Off : LanguageControl.On);
			this.m_useReducedZRangeButton.Text = (SettingsManager.UseReducedZRange ? LanguageControl.On : LanguageControl.Off);
			this.m_enableModButton.Text = (SettingsManager.EnableMod ? LanguageControl.On : LanguageControl.Off);
			this.m_allowLanConnectionButton.Text = (SettingsManager.AllowLanConnection ? LanguageControl.On : LanguageControl.Off);
			this.m_resetDefaultsButton.IsEnabled = (!SettingsManager.MultithreadedTerrainUpdate || SettingsManager.UseReducedZRange);
			if (base.Input.Back || base.Input.Cancel || this.Children.Find<ButtonWidget>("TopBar.Back", true).IsClicked)
			{
				ScreensManager.SwitchScreen(ScreensManager.PreviousScreen, Array.Empty<object>());
			}
		}

		// Token: 0x040006C3 RID: 1731
		public ButtonWidget m_singlethreadedTerrainUpdateButton;

		// Token: 0x040006C4 RID: 1732
		public ButtonWidget m_useAudioTrackCachingButton;

		// Token: 0x040006C5 RID: 1733
		public ContainerWidget m_disableAudioTrackCachingContainer;

		// Token: 0x040006C6 RID: 1734
		public ButtonWidget m_useReducedZRangeButton;

		// Token: 0x040006C7 RID: 1735
		public ContainerWidget m_useReducedZRangeContainer;

		// Token: 0x040006C8 RID: 1736
		public ButtonWidget m_viewGameLogButton;

		// Token: 0x040006C9 RID: 1737
		public ButtonWidget m_resetDefaultsButton;

		// Token: 0x040006CA RID: 1738
		public ButtonWidget m_enableModButton;

		// Token: 0x040006CB RID: 1739
		public ButtonWidget m_allowLanConnectionButton;

		// Token: 0x040006CC RID: 1740
		public LabelWidget m_descriptionLabel;

		// Token: 0x040006CD RID: 1741
		public UniformSpacingPanelWidget AudioCrackPanel;
	}
}
