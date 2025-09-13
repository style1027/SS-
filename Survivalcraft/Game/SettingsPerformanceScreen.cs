using System;
using System.Collections.Generic;
using System.Xml.Linq;
using Engine;
using Game.NetWork;

namespace Game
{
	// Token: 0x020001A6 RID: 422
	public class SettingsPerformanceScreen : Screen
	{
		// Token: 0x06000AF3 RID: 2803 RVA: 0x0006FFE8 File Offset: 0x0006E1E8
		public SettingsPerformanceScreen()
		{
			this.fName = base.GetType().Name;
			XElement node = ContentManager.Get<XElement>("Screens/SettingsPerformanceScreen", null);
			base.LoadContents(this, node);
			this.m_resolutionButton = this.Children.Find<ButtonWidget>("ResolutionButton", true);
			this.m_visibilityRangeSlider = this.Children.Find<SliderWidget>("VisibilityRangeSlider", true);
			this.m_visibilityRangeWarningLabel = this.Children.Find<LabelWidget>("VisibilityRangeWarningLabel", true);
			this.m_terrainMipmapsButton = this.Children.Find<ButtonWidget>("TerrainMipmapsButton", true);
			this.m_skyRenderingModeButton = this.Children.Find<ButtonWidget>("SkyRenderingModeButton", true);
			this.m_objectShadowsButton = this.Children.Find<ButtonWidget>("ObjectShadowsButton", true);
			this.m_framerateLimitSlider = this.Children.Find<SliderWidget>("FramerateLimitSlider", true);
			this.m_displayFpsCounterButton = this.Children.Find<ButtonWidget>("DisplayFpsCounterButton", true);
			this.m_displayFpsRibbonButton = this.Children.Find<ButtonWidget>("DisplayFpsRibbonButton", true);
			this.m_displayLogOnScreenButton = this.Children.Find<ButtonWidget>("DisplayLogOnScreenButton", true);
			this.m_displayLogInConsoleButton = this.Children.Find<ButtonWidget>("DisplayLogInConsoleButton", true);
			this.m_visibilityRangeSlider.MinValue = 0f;
			this.m_visibilityRangeSlider.MaxValue = (float)(SettingsPerformanceScreen.m_visibilityRanges.Count - 1);
		}

		// Token: 0x06000AF4 RID: 2804 RVA: 0x00070145 File Offset: 0x0006E345
		public override void Enter(object[] parameters)
		{
			this.m_enterVisibilityRange = SettingsManager.VisibilityRange;
			if (CommonLib.WorkType == WorkType.Client)
			{
				this.m_visibilityRangeSlider.MaxValue = 10f;
			}
		}

		// Token: 0x06000AF5 RID: 2805 RVA: 0x0007016C File Offset: 0x0006E36C
		public override void Update()
		{
			if (GameManager.Project != null)
			{
				GameManager.UpdateProject();
			}
			if (this.m_resolutionButton.IsClicked)
			{
				IList<int> enumValues = EnumUtils.GetEnumValues(typeof(ResolutionMode));
				SettingsManager.ResolutionMode = (ResolutionMode)((enumValues.IndexOf((int)SettingsManager.ResolutionMode) + 1) % enumValues.Count);
			}
			if (this.m_visibilityRangeSlider.IsSliding)
			{
				SettingsManager.VisibilityRange = SettingsPerformanceScreen.m_visibilityRanges[MathUtils.Clamp((int)this.m_visibilityRangeSlider.Value, 0, SettingsPerformanceScreen.m_visibilityRanges.Count - 1)];
			}
			if (this.m_terrainMipmapsButton.IsClicked)
			{
				SettingsManager.TerrainMipmapsEnabled = !SettingsManager.TerrainMipmapsEnabled;
			}
			if (this.m_skyRenderingModeButton.IsClicked)
			{
				IList<int> enumValues2 = EnumUtils.GetEnumValues(typeof(SkyRenderingMode));
				SettingsManager.SkyRenderingMode = (SkyRenderingMode)((enumValues2.IndexOf((int)SettingsManager.SkyRenderingMode) + 1) % enumValues2.Count);
			}
			if (this.m_objectShadowsButton.IsClicked)
			{
				SettingsManager.ObjectsShadowsEnabled = !SettingsManager.ObjectsShadowsEnabled;
			}
			if (this.m_framerateLimitSlider.IsSliding)
			{
				SettingsManager.PresentationInterval = SettingsPerformanceScreen.m_presentationIntervals[MathUtils.Clamp((int)this.m_framerateLimitSlider.Value, 0, SettingsPerformanceScreen.m_presentationIntervals.Count - 1)];
			}
			if (this.m_displayFpsCounterButton.IsClicked)
			{
				SettingsManager.DisplayFpsCounter = !SettingsManager.DisplayFpsCounter;
			}
			if (this.m_displayFpsRibbonButton.IsClicked)
			{
				SettingsManager.DisplayFpsRibbon = !SettingsManager.DisplayFpsRibbon;
			}
			if (this.m_displayLogOnScreenButton.IsClicked)
			{
				SettingsManager.DisplayLogOnScreen = !SettingsManager.DisplayLogOnScreen;
			}
			if (this.m_displayLogInConsoleButton.IsClicked)
			{
				SettingsManager.DisplayLogInConsole = !SettingsManager.DisplayLogInConsole;
				if (SettingsManager.DisplayLogInConsole)
				{
					ConsoleManager.EnableConsoleLogging();
				}
				else
				{
					ConsoleManager.DisableConsoleLogging();
				}
			}
			this.m_resolutionButton.Text = LanguageControl.Get(new string[]
			{
				"ResolutionMode",
				SettingsManager.ResolutionMode.ToString()
			});
			this.m_visibilityRangeSlider.Value = (float)((SettingsPerformanceScreen.m_visibilityRanges.IndexOf(SettingsManager.VisibilityRange) >= 0) ? SettingsPerformanceScreen.m_visibilityRanges.IndexOf(SettingsManager.VisibilityRange) : 64);
			this.m_visibilityRangeSlider.Text = string.Format(LanguageControl.Get(this.fName, 1), SettingsManager.VisibilityRange);
			if (SettingsManager.VisibilityRange <= 48)
			{
				this.m_visibilityRangeWarningLabel.IsVisible = true;
				this.m_visibilityRangeWarningLabel.Text = LanguageControl.Get(this.fName, 2);
			}
			else if (SettingsManager.VisibilityRange <= 64)
			{
				this.m_visibilityRangeWarningLabel.IsVisible = false;
			}
			else if (SettingsManager.VisibilityRange <= 112)
			{
				this.m_visibilityRangeWarningLabel.IsVisible = true;
				this.m_visibilityRangeWarningLabel.Text = LanguageControl.Get(this.fName, 3);
			}
			else if (SettingsManager.VisibilityRange <= 224)
			{
				this.m_visibilityRangeWarningLabel.IsVisible = true;
				this.m_visibilityRangeWarningLabel.Text = LanguageControl.Get(this.fName, 4);
			}
			else if (SettingsManager.VisibilityRange <= 384)
			{
				this.m_visibilityRangeWarningLabel.IsVisible = true;
				this.m_visibilityRangeWarningLabel.Text = LanguageControl.Get(this.fName, 5);
			}
			else if (SettingsManager.VisibilityRange <= 512)
			{
				this.m_visibilityRangeWarningLabel.IsVisible = true;
				this.m_visibilityRangeWarningLabel.Text = LanguageControl.Get(this.fName, 6);
			}
			else
			{
				this.m_visibilityRangeWarningLabel.IsVisible = true;
				this.m_visibilityRangeWarningLabel.Text = LanguageControl.Get(this.fName, 7);
			}
			this.m_terrainMipmapsButton.Text = (SettingsManager.TerrainMipmapsEnabled ? LanguageControl.Enable : LanguageControl.Disable);
			this.m_skyRenderingModeButton.Text = LanguageControl.Get(new string[]
			{
				"SkyRenderingMode",
				SettingsManager.SkyRenderingMode.ToString()
			});
			this.m_objectShadowsButton.Text = (SettingsManager.ObjectsShadowsEnabled ? LanguageControl.Enable : LanguageControl.Disable);
			this.m_framerateLimitSlider.Value = (float)((SettingsPerformanceScreen.m_presentationIntervals.IndexOf(SettingsManager.PresentationInterval) >= 0) ? SettingsPerformanceScreen.m_presentationIntervals.IndexOf(SettingsManager.PresentationInterval) : (SettingsPerformanceScreen.m_presentationIntervals.Count - 1));
			this.m_framerateLimitSlider.Text = ((SettingsManager.PresentationInterval != 0) ? string.Format(LanguageControl.Get(this.fName, 8), SettingsManager.PresentationInterval) : LanguageControl.Get(this.fName, 9));
			this.m_displayFpsCounterButton.Text = (SettingsManager.DisplayFpsCounter ? LanguageControl.Yes : LanguageControl.No);
			this.m_displayFpsRibbonButton.Text = (SettingsManager.DisplayFpsRibbon ? LanguageControl.Yes : LanguageControl.No);
			this.m_displayLogOnScreenButton.Text = (SettingsManager.DisplayLogOnScreen ? LanguageControl.Yes : LanguageControl.No);
			this.m_displayLogInConsoleButton.Text = (SettingsManager.DisplayLogInConsole ? LanguageControl.Yes : LanguageControl.No);
			if (base.Input.Back || base.Input.Cancel || this.Children.Find<ButtonWidget>("TopBar.Back", true).IsClicked)
			{
				bool flag = SettingsManager.VisibilityRange > 128;
				if (SettingsManager.VisibilityRange > this.m_enterVisibilityRange && flag)
				{
					DialogsManager.ShowDialog(null, new MessageDialog(LanguageControl.Get(this.fName, 10), LanguageControl.Get(this.fName, 11), LanguageControl.Ok, LanguageControl.Back, delegate(MessageDialogButton button)
					{
						if (button == MessageDialogButton.Button1)
						{
							ScreensManager.SwitchScreen(ScreensManager.PreviousScreen, Array.Empty<object>());
						}
					}));
					return;
				}
				ScreensManager.SwitchScreen(ScreensManager.PreviousScreen, Array.Empty<object>());
			}
		}

		// Token: 0x040006E2 RID: 1762
		public static List<int> m_presentationIntervals = new List<int>
		{
			2,
			1,
			0
		};

		// Token: 0x040006E3 RID: 1763
		public static List<int> m_visibilityRanges = new List<int>
		{
			32,
			48,
			64,
			80,
			96,
			112,
			128,
			160,
			192,
			224,
			256,
			320,
			384,
			448,
			512,
			576,
			640,
			704,
			768,
			832,
			896,
			960,
			1024
		};

		// Token: 0x040006E4 RID: 1764
		public ButtonWidget m_resolutionButton;

		// Token: 0x040006E5 RID: 1765
		public SliderWidget m_visibilityRangeSlider;

		// Token: 0x040006E6 RID: 1766
		public LabelWidget m_visibilityRangeWarningLabel;

		// Token: 0x040006E7 RID: 1767
		public ButtonWidget m_terrainMipmapsButton;

		// Token: 0x040006E8 RID: 1768
		public ButtonWidget m_skyRenderingModeButton;

		// Token: 0x040006E9 RID: 1769
		public ButtonWidget m_objectShadowsButton;

		// Token: 0x040006EA RID: 1770
		public SliderWidget m_framerateLimitSlider;

		// Token: 0x040006EB RID: 1771
		public ButtonWidget m_displayFpsCounterButton;

		// Token: 0x040006EC RID: 1772
		public ButtonWidget m_displayFpsRibbonButton;

		// Token: 0x040006ED RID: 1773
		public ButtonWidget m_displayLogOnScreenButton;

		// Token: 0x040006EE RID: 1774
		public ButtonWidget m_displayLogInConsoleButton;

		// Token: 0x040006EF RID: 1775
		public int m_enterVisibilityRange;

		// Token: 0x040006F0 RID: 1776
		public string fName;
	}
}
