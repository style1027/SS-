using System;
using System.Collections.Generic;
using System.Globalization;
using System.Xml.Linq;
using Engine;
using Game.NetWork;
using Game.NetWork.Packages;

namespace Game
{
	// Token: 0x02000401 RID: 1025
	public class VitalStatsWidget : CanvasWidget
	{
		// Token: 0x0600232B RID: 9003 RVA: 0x001396E8 File Offset: 0x001378E8
		public VitalStatsWidget(ComponentPlayer componentPlayer)
		{
			this.m_componentPlayer = componentPlayer;
			XElement node = ContentManager.Get<XElement>("Widgets/VitalStatsWidget", null);
			base.LoadContents(this, node);
			this.m_titleLabel = this.Children.Find<LabelWidget>("TitleLabel", true);
			this.m_healthLink = this.Children.Find<LinkWidget>("HealthLink", true);
			this.m_healthValueBar = this.Children.Find<ValueBarWidget>("HealthValueBar", true);
			this.m_staminaLink = this.Children.Find<LinkWidget>("StaminaLink", true);
			this.m_staminaValueBar = this.Children.Find<ValueBarWidget>("StaminaValueBar", true);
			this.m_foodLink = this.Children.Find<LinkWidget>("FoodLink", true);
			this.m_foodValueBar = this.Children.Find<ValueBarWidget>("FoodValueBar", true);
			this.m_sleepLink = this.Children.Find<LinkWidget>("SleepLink", true);
			this.m_sleepValueBar = this.Children.Find<ValueBarWidget>("SleepValueBar", true);
			this.m_temperatureLink = this.Children.Find<LinkWidget>("TemperatureLink", true);
			this.m_temperatureValueBar = this.Children.Find<ValueBarWidget>("TemperatureValueBar", true);
			this.m_wetnessLink = this.Children.Find<LinkWidget>("WetnessLink", true);
			this.m_wetnessValueBar = this.Children.Find<ValueBarWidget>("WetnessValueBar", true);
			this.m_chokeButton = this.Children.Find<ButtonWidget>("ChokeButton", true);
			this.m_strengthLink = this.Children.Find<LinkWidget>("StrengthLink", true);
			this.m_strengthLabel = this.Children.Find<LabelWidget>("StrengthLabel", true);
			this.m_resilienceLink = this.Children.Find<LinkWidget>("ResilienceLink", true);
			this.m_resilienceLabel = this.Children.Find<LabelWidget>("ResilienceLabel", true);
			this.m_speedLink = this.Children.Find<LinkWidget>("SpeedLink", true);
			this.m_speedLabel = this.Children.Find<LabelWidget>("SpeedLabel", true);
			this.m_hungerLink = this.Children.Find<LinkWidget>("HungerLink", true);
			this.m_hungerLabel = this.Children.Find<LabelWidget>("HungerLabel", true);
			this.m_experienceLink = this.Children.Find<LinkWidget>("ExperienceLink", true);
			this.m_experienceValueBar = this.Children.Find<ValueBarWidget>("ExperienceValueBar", true);
			this.m_insulationLink = this.Children.Find<LinkWidget>("InsulationLink", true);
			this.m_insulationLabel = this.Children.Find<LabelWidget>("InsulationLabel", true);
		}

		// Token: 0x0600232C RID: 9004 RVA: 0x0013996C File Offset: 0x00137B6C
		public override void Update()
		{
			this.m_titleLabel.Text = string.Format("{0}, Level {1} {2}", this.m_componentPlayer.PlayerData.Name, MathUtils.Floor(this.m_componentPlayer.PlayerData.Level), this.m_componentPlayer.PlayerData.PlayerClass.ToString());
			this.m_healthValueBar.Value = this.m_componentPlayer.ComponentHealth.Health;
			this.m_staminaValueBar.Value = this.m_componentPlayer.ComponentVitalStats.Stamina;
			this.m_foodValueBar.Value = this.m_componentPlayer.ComponentVitalStats.Food;
			this.m_sleepValueBar.Value = this.m_componentPlayer.ComponentVitalStats.Sleep;
			this.m_temperatureValueBar.Value = this.m_componentPlayer.ComponentVitalStats.Temperature / 24f;
			this.m_wetnessValueBar.Value = this.m_componentPlayer.ComponentVitalStats.Wetness;
			this.m_experienceValueBar.Value = this.m_componentPlayer.PlayerData.Level - MathUtils.Floor(this.m_componentPlayer.PlayerData.Level);
			this.m_strengthLabel.Text = string.Format(CultureInfo.InvariantCulture, "x {0:0.00}", this.m_componentPlayer.ComponentLevel.StrengthFactor);
			this.m_resilienceLabel.Text = string.Format(CultureInfo.InvariantCulture, "x {0:0.00}", this.m_componentPlayer.ComponentLevel.ResilienceFactor);
			this.m_speedLabel.Text = string.Format(CultureInfo.InvariantCulture, "x {0:0.00}", this.m_componentPlayer.ComponentLevel.SpeedFactor);
			this.m_hungerLabel.Text = string.Format(CultureInfo.InvariantCulture, "x {0:0.00}", this.m_componentPlayer.ComponentLevel.HungerFactor);
			this.m_insulationLabel.Text = string.Format(CultureInfo.InvariantCulture, "{0:0.00} clo", this.m_componentPlayer.ComponentClothing.Insulation);
			if (this.m_healthLink.IsClicked)
			{
				HelpTopic topic = ScreensManager.FindScreen<HelpScreen>("Help").GetTopic("Health");
				DialogsManager.ShowDialog(this.m_componentPlayer.GuiWidget, new MessageDialog(topic.Title, topic.Text, LanguageControl.Get(new string[]
				{
					"Usual",
					"ok"
				}), null, new Vector2(700f, 360f), null));
			}
			if (this.m_staminaLink.IsClicked)
			{
				HelpTopic topic2 = ScreensManager.FindScreen<HelpScreen>("Help").GetTopic("Stamina");
				DialogsManager.ShowDialog(this.m_componentPlayer.GuiWidget, new MessageDialog(topic2.Title, topic2.Text, LanguageControl.Get(new string[]
				{
					"Usual",
					"ok"
				}), null, new Vector2(700f, 360f), null));
			}
			if (this.m_foodLink.IsClicked)
			{
				HelpTopic topic3 = ScreensManager.FindScreen<HelpScreen>("Help").GetTopic("Hunger");
				DialogsManager.ShowDialog(this.m_componentPlayer.GuiWidget, new MessageDialog(topic3.Title, topic3.Text, LanguageControl.Get(new string[]
				{
					"Usual",
					"ok"
				}), null, new Vector2(700f, 360f), null));
			}
			if (this.m_sleepLink.IsClicked)
			{
				HelpTopic topic4 = ScreensManager.FindScreen<HelpScreen>("Help").GetTopic("Sleep");
				DialogsManager.ShowDialog(this.m_componentPlayer.GuiWidget, new MessageDialog(topic4.Title, topic4.Text, LanguageControl.Get(new string[]
				{
					"Usual",
					"ok"
				}), null, new Vector2(700f, 360f), null));
			}
			if (this.m_temperatureLink.IsClicked)
			{
				HelpTopic topic5 = ScreensManager.FindScreen<HelpScreen>("Help").GetTopic("Temperature");
				DialogsManager.ShowDialog(this.m_componentPlayer.GuiWidget, new MessageDialog(topic5.Title, topic5.Text, LanguageControl.Get(new string[]
				{
					"Usual",
					"ok"
				}), null, new Vector2(700f, 360f), null));
			}
			if (this.m_wetnessLink.IsClicked)
			{
				HelpTopic topic6 = ScreensManager.FindScreen<HelpScreen>("Help").GetTopic("Wetness");
				DialogsManager.ShowDialog(this.m_componentPlayer.GuiWidget, new MessageDialog(topic6.Title, topic6.Text, LanguageControl.Get(new string[]
				{
					"Usual",
					"ok"
				}), null, new Vector2(700f, 360f), null));
			}
			if (this.m_strengthLink.IsClicked)
			{
				List<ComponentLevel.Factor> factors = new List<ComponentLevel.Factor>();
				float total = this.m_componentPlayer.ComponentLevel.CalculateStrengthFactor(factors);
				DialogsManager.ShowDialog(this.m_componentPlayer.GuiWidget, new LevelFactorDialog(LanguageControl.GetContentWidgets(VitalStatsWidget.fName, "Strength"), LanguageControl.GetContentWidgets(VitalStatsWidget.fName, 16), factors, total));
			}
			if (this.m_resilienceLink.IsClicked)
			{
				List<ComponentLevel.Factor> factors2 = new List<ComponentLevel.Factor>();
				float total2 = this.m_componentPlayer.ComponentLevel.CalculateResilienceFactor(factors2);
				DialogsManager.ShowDialog(this.m_componentPlayer.GuiWidget, new LevelFactorDialog(LanguageControl.GetContentWidgets(VitalStatsWidget.fName, "Resilience"), LanguageControl.GetContentWidgets(VitalStatsWidget.fName, 17), factors2, total2));
			}
			if (this.m_speedLink.IsClicked)
			{
				List<ComponentLevel.Factor> factors3 = new List<ComponentLevel.Factor>();
				float total3 = this.m_componentPlayer.ComponentLevel.CalculateSpeedFactor(factors3);
				DialogsManager.ShowDialog(this.m_componentPlayer.GuiWidget, new LevelFactorDialog(LanguageControl.GetContentWidgets(VitalStatsWidget.fName, "Speed"), LanguageControl.GetContentWidgets(VitalStatsWidget.fName, 18), factors3, total3));
			}
			if (this.m_hungerLink.IsClicked)
			{
				List<ComponentLevel.Factor> factors4 = new List<ComponentLevel.Factor>();
				float total4 = this.m_componentPlayer.ComponentLevel.CalculateHungerFactor(factors4);
				DialogsManager.ShowDialog(this.m_componentPlayer.GuiWidget, new LevelFactorDialog(LanguageControl.GetContentWidgets(VitalStatsWidget.fName, "Hunger"), LanguageControl.GetContentWidgets(VitalStatsWidget.fName, 19), factors4, total4));
			}
			if (this.m_experienceLink.IsClicked)
			{
				HelpTopic topic7 = ScreensManager.FindScreen<HelpScreen>("Help").GetTopic("Levels");
				DialogsManager.ShowDialog(this.m_componentPlayer.GuiWidget, new MessageDialog(topic7.Title, topic7.Text, LanguageControl.Get(new string[]
				{
					"Usual",
					"ok"
				}), null, new Vector2(700f, 360f), null));
			}
			if (this.m_insulationLink.IsClicked)
			{
				HelpTopic topic8 = ScreensManager.FindScreen<HelpScreen>("Help").GetTopic("Clothing");
				DialogsManager.ShowDialog(this.m_componentPlayer.GuiWidget, new MessageDialog(topic8.Title, topic8.Text, LanguageControl.Get(new string[]
				{
					"Usual",
					"ok"
				}), null, new Vector2(700f, 360f), null));
			}
			if (this.m_chokeButton.IsClicked)
			{
				if (CommonLib.WorkType == WorkType.Client)
				{
					CommonLib.Net.QueuePackage(new ComponentHealthPackage(this.m_componentPlayer.ComponentHealth, null, 0.1f, LanguageControl.GetContentWidgets(VitalStatsWidget.fName, "Choked"), true, true, ComponentHealthPackage.RequestInjureType.Choke));
					return;
				}
				this.m_componentPlayer.ComponentHealth.Injure(0.1f, null, true, LanguageControl.GetContentWidgets(VitalStatsWidget.fName, "Choked"));
			}
		}

		// Token: 0x04001836 RID: 6198
		public ComponentPlayer m_componentPlayer;

		// Token: 0x04001837 RID: 6199
		public ButtonWidget m_chokeButton;

		// Token: 0x04001838 RID: 6200
		public LabelWidget m_titleLabel;

		// Token: 0x04001839 RID: 6201
		public LinkWidget m_healthLink;

		// Token: 0x0400183A RID: 6202
		public ValueBarWidget m_healthValueBar;

		// Token: 0x0400183B RID: 6203
		public LinkWidget m_staminaLink;

		// Token: 0x0400183C RID: 6204
		public ValueBarWidget m_staminaValueBar;

		// Token: 0x0400183D RID: 6205
		public LinkWidget m_foodLink;

		// Token: 0x0400183E RID: 6206
		public ValueBarWidget m_foodValueBar;

		// Token: 0x0400183F RID: 6207
		public LinkWidget m_sleepLink;

		// Token: 0x04001840 RID: 6208
		public ValueBarWidget m_sleepValueBar;

		// Token: 0x04001841 RID: 6209
		public LinkWidget m_temperatureLink;

		// Token: 0x04001842 RID: 6210
		public ValueBarWidget m_temperatureValueBar;

		// Token: 0x04001843 RID: 6211
		public LinkWidget m_wetnessLink;

		// Token: 0x04001844 RID: 6212
		public ValueBarWidget m_wetnessValueBar;

		// Token: 0x04001845 RID: 6213
		public LinkWidget m_strengthLink;

		// Token: 0x04001846 RID: 6214
		public LabelWidget m_strengthLabel;

		// Token: 0x04001847 RID: 6215
		public LinkWidget m_resilienceLink;

		// Token: 0x04001848 RID: 6216
		public LabelWidget m_resilienceLabel;

		// Token: 0x04001849 RID: 6217
		public LinkWidget m_speedLink;

		// Token: 0x0400184A RID: 6218
		public LabelWidget m_speedLabel;

		// Token: 0x0400184B RID: 6219
		public LinkWidget m_hungerLink;

		// Token: 0x0400184C RID: 6220
		public LabelWidget m_hungerLabel;

		// Token: 0x0400184D RID: 6221
		public LinkWidget m_experienceLink;

		// Token: 0x0400184E RID: 6222
		public ValueBarWidget m_experienceValueBar;

		// Token: 0x0400184F RID: 6223
		public LinkWidget m_insulationLink;

		// Token: 0x04001850 RID: 6224
		public LabelWidget m_insulationLabel;

		// Token: 0x04001851 RID: 6225
		public static string fName = "VitalStatsWidget";
	}
}
