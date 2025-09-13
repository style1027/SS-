using System;
using System.Collections.Generic;
using System.Linq;
using System.Xml.Linq;
using SimpleJson;

namespace Game
{
	// Token: 0x0200018E RID: 398
	public class HelpScreen : Screen
	{
		// Token: 0x06000A0A RID: 2570 RVA: 0x00067270 File Offset: 0x00065470
		public HelpScreen()
		{
			XElement node = ContentManager.Get<XElement>("Screens/HelpScreen", null);
			base.LoadContents(this, node);
			this.m_topicsList = this.Children.Find<ListPanelWidget>("TopicsList", true);
			this.m_recipaediaButton = this.Children.Find<ButtonWidget>("RecipaediaButton", true);
			this.m_bestiaryButton = this.Children.Find<ButtonWidget>("BestiaryButton", true);
			this.m_topicsList.ItemWidgetFactory = delegate(object item)
			{
				HelpTopic helpTopic2 = (HelpTopic)item;
				XElement node2 = ContentManager.Get<XElement>("Widgets/HelpTopicItem", null);
				ContainerWidget obj = (ContainerWidget)Widget.LoadWidget(this, node2, null);
				obj.Children.Find<LabelWidget>("HelpTopicItem.Title", true).Text = helpTopic2.Title;
				return obj;
			};
			ListPanelWidget topicsList = this.m_topicsList;
			topicsList.ItemClicked = (Action<object>)Delegate.Combine(topicsList.ItemClicked, new Action<object>(delegate(object item)
			{
				HelpTopic helpTopic2 = item as HelpTopic;
				if (helpTopic2 != null)
				{
					this.ShowTopic(helpTopic2);
				}
			}));
			JsonObject kvs = LanguageControl.KeyWords["Help"] as JsonObject;
			foreach (KeyValuePair<string, object> item3 in kvs)
			{
				JsonObject item2 = item3.Value as JsonObject;
				if (item2.ContainsKey("DisabledPlatforms"))
				{
					object displa;
					item2.TryGetValue("DisabledPlatforms", out displa);
					if (((string)displa).Split(new string[]
					{
						","
					}, StringSplitOptions.None).FirstOrDefault((string s) => s.Trim().ToLower() == VersionsManager.Platform.ToString().ToLower()) == null)
					{
						continue;
					}
				}
				object Title;
				item2.TryGetValue("Title", out Title);
				object Name;
				item2.TryGetValue("Name", out Name);
				object value;
				item2.TryGetValue("value", out value);
				string attributeValue = Name as string;
				string attributeValue2 = Title as string;
				string text = string.Empty;
				string[] array = ((string)value).Split(new string[]
				{
					"\n"
				}, StringSplitOptions.None);
				foreach (string text2 in array)
				{
					text = text + text2.Trim() + " ";
				}
				text = text.Replace("\r", "");
				text = text.Replace("’", "'");
				text = text.Replace("\\n", "\n");
				HelpTopic helpTopic = new HelpTopic
				{
					Name = attributeValue,
					Title = attributeValue2,
					Text = text
				};
				if (!string.IsNullOrEmpty(helpTopic.Name))
				{
					this.m_topics.Add(helpTopic.Name, helpTopic);
				}
				this.m_topicsList.AddItem(helpTopic);
			}
		}

		// Token: 0x06000A0B RID: 2571 RVA: 0x0006750C File Offset: 0x0006570C
		public override void Enter(object[] parameters)
		{
			if (ScreensManager.PreviousScreen != ScreensManager.FindScreen<Screen>("HelpTopic") && ScreensManager.PreviousScreen != ScreensManager.FindScreen<Screen>("Recipaedia") && ScreensManager.PreviousScreen != ScreensManager.FindScreen<Screen>("Bestiary"))
			{
				this.m_previousScreen = ScreensManager.PreviousScreen;
			}
		}

		// Token: 0x06000A0C RID: 2572 RVA: 0x0006754C File Offset: 0x0006574C
		public override void Leave()
		{
			this.m_topicsList.SelectedItem = null;
		}

		// Token: 0x06000A0D RID: 2573 RVA: 0x0006755C File Offset: 0x0006575C
		public override void Update()
		{
			if (GameManager.Project != null)
			{
				GameManager.UpdateProject();
			}
			if (this.m_recipaediaButton.IsClicked)
			{
				ScreensManager.SwitchScreen("Recipaedia", Array.Empty<object>());
			}
			if (this.m_bestiaryButton.IsClicked)
			{
				ScreensManager.SwitchScreen("Bestiary", Array.Empty<object>());
			}
			if (base.Input.Back || base.Input.Cancel || this.Children.Find<ButtonWidget>("TopBar.Back", true).IsClicked)
			{
				ScreensManager.SwitchScreen(this.m_previousScreen, Array.Empty<object>());
			}
		}

		// Token: 0x06000A0E RID: 2574 RVA: 0x000675EF File Offset: 0x000657EF
		public HelpTopic GetTopic(string name)
		{
			return this.m_topics[name];
		}

		// Token: 0x06000A0F RID: 2575 RVA: 0x00067600 File Offset: 0x00065800
		public void ShowTopic(HelpTopic helpTopic)
		{
			if (helpTopic.Name == "Keyboard")
			{
				DialogsManager.ShowDialog(null, new KeyboardHelpDialog());
				return;
			}
			if (helpTopic.Name == "Gamepad")
			{
				DialogsManager.ShowDialog(null, new GamepadHelpDialog());
				return;
			}
			ScreensManager.SwitchScreen("HelpTopic", new object[]
			{
				helpTopic
			});
		}

		// Token: 0x04000614 RID: 1556
		public ListPanelWidget m_topicsList;

		// Token: 0x04000615 RID: 1557
		public ButtonWidget m_recipaediaButton;

		// Token: 0x04000616 RID: 1558
		public ButtonWidget m_bestiaryButton;

		// Token: 0x04000617 RID: 1559
		public Screen m_previousScreen;

		// Token: 0x04000618 RID: 1560
		public Dictionary<string, HelpTopic> m_topics = new Dictionary<string, HelpTopic>();
	}
}
