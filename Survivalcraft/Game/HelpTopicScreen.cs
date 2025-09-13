using System;
using System.Xml.Linq;

namespace Game
{
	// Token: 0x0200018F RID: 399
	public class HelpTopicScreen : Screen
	{
		// Token: 0x06000A12 RID: 2578 RVA: 0x000676CC File Offset: 0x000658CC
		public HelpTopicScreen()
		{
			XElement node = ContentManager.Get<XElement>("Screens/HelpTopicScreen", null);
			base.LoadContents(this, node);
			this.m_titleLabel = this.Children.Find<LabelWidget>("Title", true);
			this.m_textLabel = this.Children.Find<LabelWidget>("Text", true);
			this.m_scrollPanel = this.Children.Find<ScrollPanelWidget>("ScrollPanel", true);
		}

		// Token: 0x06000A13 RID: 2579 RVA: 0x00067738 File Offset: 0x00065938
		public override void Enter(object[] parameters)
		{
			HelpTopic helpTopic = (HelpTopic)parameters[0];
			this.m_titleLabel.Text = helpTopic.Title;
			this.m_textLabel.Text = helpTopic.Text;
			this.m_scrollPanel.ScrollPosition = 0f;
		}

		// Token: 0x06000A14 RID: 2580 RVA: 0x00067780 File Offset: 0x00065980
		public override void Update()
		{
			if (GameManager.Project != null)
			{
				GameManager.UpdateProject();
			}
			if (base.Input.Back || base.Input.Cancel || this.Children.Find<ButtonWidget>("TopBar.Back", true).IsClicked)
			{
				ScreensManager.SwitchScreen(ScreensManager.PreviousScreen, Array.Empty<object>());
			}
		}

		// Token: 0x04000619 RID: 1561
		public LabelWidget m_titleLabel;

		// Token: 0x0400061A RID: 1562
		public LabelWidget m_textLabel;

		// Token: 0x0400061B RID: 1563
		public ScrollPanelWidget m_scrollPanel;
	}
}
