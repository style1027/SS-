using System;
using System.Xml.Linq;
using Engine;

namespace Game
{
	// Token: 0x02000140 RID: 320
	public class BulletinDialog : Dialog
	{
		// Token: 0x0600063E RID: 1598 RVA: 0x00024234 File Offset: 0x00022434
		public BulletinDialog(string title, string content, string time, Action action, Action<LabelWidget, LabelWidget> action2, Action<LabelWidget, LabelWidget> action3)
		{
			XElement node = ContentManager.Get<XElement>("Dialogs/BulletinDialog", null);
			base.LoadContents(this, node);
			this.m_okButton = this.Children.Find<ButtonWidget>("OkButton", true);
			this.m_editButton = this.Children.Find<ButtonWidget>("EditButton", true);
			this.m_updateButton = this.Children.Find<ButtonWidget>("UpdateButton", true);
			this.m_titleLabel = this.Children.Find<LabelWidget>("Title", true);
			this.m_contentLabel = this.Children.Find<LabelWidget>("Content", true);
			this.m_timeLabel = this.Children.Find<LabelWidget>("Time", true);
			this.m_buttonLabel = this.Children.Find<LabelWidget>("ButtonLabel", true);
			this.m_scrollPanel = this.Children.Find<ScrollPanelWidget>("ScrollPanel", true);
			this.m_buttonLabel.Text = LanguageControl.Ok;
			this.m_okButton.IsVisible = false;
			this.m_titleLabel.Text = title;
			this.m_contentLabel.Text = content;
			this.m_timeLabel.Text = time;
			this.Action = action;
			this.Action2 = action2;
			this.Action3 = action3;
			this.m_editButton.IsVisible = false;
			this.m_updateButton.IsVisible = false;
		}

		// Token: 0x0600063F RID: 1599 RVA: 0x00024384 File Offset: 0x00022584
		public override void Update()
		{
			float length = MathUtils.Max(this.m_scrollPanel.m_scrollAreaLength - this.m_scrollPanel.ActualSize.Y, 0f);
			if (this.m_scrollPanel.ScrollPosition >= length * 0.8f && this.m_scrollPanel.m_scrollAreaLength != 0f)
			{
				this.m_okButton.IsVisible = true;
			}
			if (this.m_okButton.IsClicked)
			{
				Action action = this.Action;
				if (action != null)
				{
					action();
				}
				DialogsManager.HideDialog(this);
			}
			if (this.m_editButton.IsClicked)
			{
				Action<LabelWidget, LabelWidget> action2 = this.Action2;
				if (action2 != null)
				{
					action2(this.m_titleLabel, this.m_contentLabel);
				}
			}
			if (this.m_updateButton.IsClicked)
			{
				Action<LabelWidget, LabelWidget> action3 = this.Action3;
				if (action3 != null)
				{
					action3(this.m_titleLabel, this.m_contentLabel);
				}
				DialogsManager.HideDialog(this);
			}
		}

		// Token: 0x040002DD RID: 733
		public LabelWidget m_titleLabel;

		// Token: 0x040002DE RID: 734
		public LabelWidget m_contentLabel;

		// Token: 0x040002DF RID: 735
		public LabelWidget m_timeLabel;

		// Token: 0x040002E0 RID: 736
		public LabelWidget m_buttonLabel;

		// Token: 0x040002E1 RID: 737
		public ButtonWidget m_okButton;

		// Token: 0x040002E2 RID: 738
		public ButtonWidget m_editButton;

		// Token: 0x040002E3 RID: 739
		public ButtonWidget m_updateButton;

		// Token: 0x040002E4 RID: 740
		public ScrollPanelWidget m_scrollPanel;

		// Token: 0x040002E5 RID: 741
		public float m_areaLength;

		// Token: 0x040002E6 RID: 742
		public Action Action;

		// Token: 0x040002E7 RID: 743
		public Action<LabelWidget, LabelWidget> Action2;

		// Token: 0x040002E8 RID: 744
		public Action<LabelWidget, LabelWidget> Action3;
	}
}
