using System;
using System.Xml.Linq;
using Engine;

namespace Game
{
	// Token: 0x020001A2 RID: 418
	public class SettingsAudioScreen : Screen
	{
		// Token: 0x06000AE9 RID: 2793 RVA: 0x0006F244 File Offset: 0x0006D444
		public SettingsAudioScreen()
		{
			XElement node = ContentManager.Get<XElement>("Screens/SettingsAudioScreen", null);
			base.LoadContents(this, node);
			this.m_soundsVolumeSlider = this.Children.Find<SliderWidget>("SoundsVolumeSlider", true);
			this.m_musicVolumeSlider = this.Children.Find<SliderWidget>("MusicVolumeSlider", true);
		}

		// Token: 0x06000AEA RID: 2794 RVA: 0x0006F29C File Offset: 0x0006D49C
		public override void Update()
		{
			if (GameManager.Project != null)
			{
				GameManager.UpdateProject();
			}
			if (this.m_soundsVolumeSlider.IsSliding)
			{
				SettingsManager.SoundsVolume = this.m_soundsVolumeSlider.Value;
			}
			if (this.m_musicVolumeSlider.IsSliding)
			{
				SettingsManager.MusicVolume = this.m_musicVolumeSlider.Value;
			}
			this.m_soundsVolumeSlider.Value = SettingsManager.SoundsVolume;
			this.m_soundsVolumeSlider.Text = MathUtils.Round(SettingsManager.SoundsVolume * 10f).ToString();
			this.m_musicVolumeSlider.Value = SettingsManager.MusicVolume;
			this.m_musicVolumeSlider.Text = MathUtils.Round(SettingsManager.MusicVolume * 10f).ToString();
			if (base.Input.Back || base.Input.Cancel || this.Children.Find<ButtonWidget>("TopBar.Back", true).IsClicked)
			{
				ScreensManager.SwitchScreen(ScreensManager.PreviousScreen, Array.Empty<object>());
			}
		}

		// Token: 0x040006C1 RID: 1729
		public SliderWidget m_soundsVolumeSlider;

		// Token: 0x040006C2 RID: 1730
		public SliderWidget m_musicVolumeSlider;
	}
}
