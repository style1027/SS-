using System;
using System.Collections.Generic;
using System.Xml.Linq;
using TemplatesDatabase;

namespace Game
{
	// Token: 0x02000192 RID: 402
	public class ModifyWorldScreen : Screen
	{
		// Token: 0x06000A4E RID: 2638 RVA: 0x000689F0 File Offset: 0x00066BF0
		public ModifyWorldScreen()
		{
			XElement node = ContentManager.Get<XElement>("Screens/ModifyWorldScreen", null);
			base.LoadContents(this, node);
			this.m_nameTextBox = this.Children.Find<TextBoxWidget>("Name", true);
			this.m_seedLabel = this.Children.Find<LabelWidget>("Seed", true);
			this.m_gameModeButton = this.Children.Find<ButtonWidget>("GameMode", true);
			this.m_worldOptionsButton = this.Children.Find<ButtonWidget>("WorldOptions", true);
			this.m_serverConfigButton = this.Children.Find<ButtonWidget>("ServerConfig", true);
			this.m_errorLabel = this.Children.Find<LabelWidget>("Error", true);
			this.m_descriptionLabel = this.Children.Find<LabelWidget>("Description", true);
			this.m_applyButton = this.Children.Find<ButtonWidget>("Apply", true);
			this.m_deleteButton = this.Children.Find<ButtonWidget>("Delete", true);
			this.m_uploadButton = this.Children.Find<ButtonWidget>("Upload", true);
			this.m_nameTextBox.TextChanged += delegate(TextBoxWidget <p0>)
			{
				this.m_worldSettings.Name = this.m_nameTextBox.Text;
			};
		}

		// Token: 0x06000A4F RID: 2639 RVA: 0x00068B34 File Offset: 0x00066D34
		public override void Enter(object[] parameters)
		{
			if (ScreensManager.PreviousScreen.GetType() != typeof(WorldOptionsScreen) && ScreensManager.PreviousScreen.GetType().Name != "ServerConfigScreen")
			{
				this.m_directoryName = (string)parameters[0];
				this.m_worldSettings = (WorldSettings)parameters[1];
				this.m_originalWorldSettingsData.Clear();
				this.m_worldSettings.Save(this.m_originalWorldSettingsData, true);
				this.m_changingGameModeAllowed = (this.allowGameModeChangeInCruelMode || this.m_worldSettings.GameMode != GameMode.Cruel);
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

		// Token: 0x06000A50 RID: 2640 RVA: 0x00068BEC File Offset: 0x00066DEC
		public override void Update()
		{
			if (this.m_gameModeButton.IsClicked && this.m_changingGameModeAllowed)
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
			this.m_currentWorldSettingsData.Clear();
			this.m_worldSettings.Save(this.m_currentWorldSettingsData, true);
			bool flag = !ModifyWorldScreen.CompareValueDictionaries(this.m_originalWorldSettingsData, this.m_currentWorldSettingsData);
			bool flag2 = WorldsManager.ValidateWorldName(this.m_worldSettings.Name);
			this.m_nameTextBox.Text = this.m_worldSettings.Name;
			this.m_seedLabel.Text = this.m_worldSettings.Seed;
			this.m_gameModeButton.Text = LanguageControl.Get(new string[]
			{
				"GameMode",
				this.m_worldSettings.GameMode.ToString()
			}) + "...";
			this.m_gameModeButton.IsEnabled = this.m_changingGameModeAllowed;
			this.m_errorLabel.IsVisible = !flag2;
			this.m_descriptionLabel.IsVisible = flag2;
			this.m_uploadButton.IsEnabled = (flag2 && !flag);
			this.m_applyButton.IsEnabled = (flag2 && flag);
			this.m_descriptionLabel.Text = StringsManager.GetString("GameMode." + this.m_worldSettings.GameMode.ToString() + ".Description");
			if (this.m_worldOptionsButton.IsClicked)
			{
				ScreensManager.SwitchScreen("WorldOptions", new object[]
				{
					this.m_worldSettings,
					true
				});
			}
			if (this.m_serverConfigButton.IsClicked)
			{
				ScreensManager.SwitchScreen("ServerConfig", new object[]
				{
					this.m_worldSettings
				});
			}
			if (this.m_deleteButton.IsClicked)
			{
				MessageDialog dialog = null;
				dialog = new MessageDialog(LanguageControl.Get(ModifyWorldScreen.fName, 1), LanguageControl.Get(ModifyWorldScreen.fName, 2), LanguageControl.Get(new string[]
				{
					"Usual",
					"yes"
				}), LanguageControl.Get(new string[]
				{
					"Usual",
					"no"
				}), delegate(MessageDialogButton button)
				{
					if (button == MessageDialogButton.Button1)
					{
						WorldsManager.DeleteWorld(this.m_directoryName);
						ScreensManager.SwitchScreen("Play", Array.Empty<object>());
						DialogsManager.HideDialog(dialog);
						return;
					}
					DialogsManager.HideDialog(dialog);
				})
				{
					AutoHide = false
				};
				DialogsManager.ShowDialog(null, dialog);
			}
			if (this.m_uploadButton.IsClicked && flag2 && !flag)
			{
				ExternalContentManager.ShowUploadUi(ExternalContentType.World, this.m_directoryName);
			}
			if (this.m_applyButton.IsClicked && flag2 && flag)
			{
				if (this.m_worldSettings.GameMode != GameMode.Creative && this.m_worldSettings.GameMode != GameMode.Adventure)
				{
					this.m_worldSettings.ResetOptionsForNonCreativeMode();
				}
				WorldsManager.ChangeWorld(this.m_directoryName, this.m_worldSettings);
				ScreensManager.SwitchScreen("Play", Array.Empty<object>());
			}
			if (base.Input.Back || base.Input.Cancel || this.Children.Find<ButtonWidget>("TopBar.Back", true).IsClicked)
			{
				if (flag)
				{
					DialogsManager.ShowDialog(null, new MessageDialog(LanguageControl.Get(ModifyWorldScreen.fName, 3), LanguageControl.Get(ModifyWorldScreen.fName, 4), LanguageControl.Get(new string[]
					{
						"Usual",
						"yes"
					}), LanguageControl.Get(new string[]
					{
						"Usual",
						"no"
					}), delegate(MessageDialogButton button)
					{
						if (button == MessageDialogButton.Button1)
						{
							ScreensManager.SwitchScreen("Play", Array.Empty<object>());
						}
					}));
					return;
				}
				ScreensManager.SwitchScreen("Play", Array.Empty<object>());
			}
		}

		// Token: 0x06000A51 RID: 2641 RVA: 0x00068FD8 File Offset: 0x000671D8
		public static bool CompareValueDictionaries(ValuesDictionary d1, ValuesDictionary d2)
		{
			if (d1.Count != d2.Count)
			{
				return false;
			}
			foreach (KeyValuePair<string, object> item in d1)
			{
				object value = d2.GetValue<object>(item.Key, null);
				ValuesDictionary valuesDictionary = value as ValuesDictionary;
				if (valuesDictionary != null)
				{
					ValuesDictionary valuesDictionary2 = item.Value as ValuesDictionary;
					if (valuesDictionary2 == null || !ModifyWorldScreen.CompareValueDictionaries(valuesDictionary, valuesDictionary2))
					{
						return false;
					}
				}
				else if (!object.Equals(value, item.Value))
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x04000628 RID: 1576
		public TextBoxWidget m_nameTextBox;

		// Token: 0x04000629 RID: 1577
		public LabelWidget m_seedLabel;

		// Token: 0x0400062A RID: 1578
		public ButtonWidget m_gameModeButton;

		// Token: 0x0400062B RID: 1579
		public ButtonWidget m_worldOptionsButton;

		// Token: 0x0400062C RID: 1580
		public ButtonWidget m_serverConfigButton;

		// Token: 0x0400062D RID: 1581
		public LabelWidget m_errorLabel;

		// Token: 0x0400062E RID: 1582
		public LabelWidget m_descriptionLabel;

		// Token: 0x0400062F RID: 1583
		public ButtonWidget m_applyButton;

		// Token: 0x04000630 RID: 1584
		public ButtonWidget m_deleteButton;

		// Token: 0x04000631 RID: 1585
		public ButtonWidget m_uploadButton;

		// Token: 0x04000632 RID: 1586
		public string m_directoryName;

		// Token: 0x04000633 RID: 1587
		public WorldSettings m_worldSettings;

		// Token: 0x04000634 RID: 1588
		public ValuesDictionary m_currentWorldSettingsData = new ValuesDictionary();

		// Token: 0x04000635 RID: 1589
		public ValuesDictionary m_originalWorldSettingsData = new ValuesDictionary();

		// Token: 0x04000636 RID: 1590
		public static string fName = "ModifyWorldScreen";

		// Token: 0x04000637 RID: 1591
		public bool m_changingGameModeAllowed;

		// Token: 0x04000638 RID: 1592
		public bool m_cruelAllowed = true;

		// Token: 0x04000639 RID: 1593
		public bool allowGameModeChangeInCruelMode;
	}
}
