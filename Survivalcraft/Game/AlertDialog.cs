using System;
using System.Xml.Linq;
using Engine;

namespace Game
{
	// Token: 0x0200013F RID: 319
	public class AlertDialog : Dialog
	{
		// Token: 0x17000014 RID: 20
		// (get) Token: 0x06000636 RID: 1590 RVA: 0x00023EE4 File Offset: 0x000220E4
		// (set) Token: 0x06000637 RID: 1591 RVA: 0x00023EEC File Offset: 0x000220EC
		public bool AutoHide { get; set; }

		// Token: 0x06000638 RID: 1592 RVA: 0x00023EF8 File Offset: 0x000220F8
		public AlertDialog(string largeMessage, string smallMessage, string button1Text, string button2Text, Action ok = null, Action dismiss = null)
		{
			this.ok_handler = ok;
			this.dismiss_handler = dismiss;
			if (string.IsNullOrEmpty(button2Text) && dismiss != null && ok == null)
			{
				this.ok_handler = dismiss;
			}
			XElement node = ContentManager.Get<XElement>("Dialogs/MessageDialog", null);
			base.LoadContents(this, node);
			Vector2 size = new Vector2(-1f);
			base.Size = new Vector2((size.X >= 0f) ? size.X : base.Size.X, (size.Y >= 0f) ? size.Y : base.Size.Y);
			this.CanvasWidget.Size = new Vector2(size.X, 80f);
			this.m_largeLabelWidget = this.Children.Find<LabelWidget>("MessageDialog.LargeLabel", true);
			this.m_smallLabelWidget = this.Children.Find<LabelWidget>("MessageDialog.SmallLabel", true);
			this.m_button1Widget = this.Children.Find<ButtonWidget>("MessageDialog.Button1", true);
			this.m_button2Widget = this.Children.Find<ButtonWidget>("MessageDialog.Button2", true);
			this.scrollPanel = this.Children.Find<ScrollPanelWidget>(true);
			this.m_largeLabelWidget.IsVisible = !string.IsNullOrEmpty(largeMessage);
			this.m_largeLabelWidget.Text = (largeMessage ?? string.Empty);
			this.m_smallLabelWidget.IsVisible = !string.IsNullOrEmpty(smallMessage);
			this.m_smallLabelWidget.Text = (smallMessage ?? string.Empty);
			this.m_button1Widget.IsVisible = !string.IsNullOrEmpty(button1Text);
			this.m_button1Widget.Text = (button1Text ?? string.Empty);
			this.m_button2Widget.IsVisible = !string.IsNullOrEmpty(button2Text);
			this.m_button2Widget.Text = (button2Text ?? string.Empty);
			if (!this.m_button1Widget.IsVisible && !this.m_button2Widget.IsVisible)
			{
				throw new InvalidOperationException("MessageDialog must have at least one button.");
			}
			this.m_smallLabelWidget.HorizontalAlignment = WidgetAlignment.Center;
			this.scrollPanel.Children.Clear();
			this.scrollPanel.Children.Add(this.CanvasWidget);
			this.SetContent(smallMessage);
			this.AutoHide = true;
		}

		// Token: 0x06000639 RID: 1593 RVA: 0x0002413E File Offset: 0x0002233E
		public void SetContent(Widget widget)
		{
			this.CanvasWidget.Children.Clear();
			this.CanvasWidget.Children.Add(this.m_smallLabelWidget);
			this.CanvasWidget.Children.Add(widget);
		}

		// Token: 0x0600063A RID: 1594 RVA: 0x00024177 File Offset: 0x00022377
		public void SetContent(string text)
		{
			this.CanvasWidget.Children.Clear();
			this.m_smallLabelWidget.Text = text;
			this.CanvasWidget.Children.Add(this.m_smallLabelWidget);
		}

		// Token: 0x0600063B RID: 1595 RVA: 0x000241AC File Offset: 0x000223AC
		public override void Update()
		{
			if (base.Input.Cancel)
			{
				this.Dismiss();
				return;
			}
			if (base.Input.Ok || this.m_button1Widget.IsClicked)
			{
				this.Ok();
				return;
			}
			if (this.m_button2Widget.IsClicked)
			{
				this.Dismiss();
			}
		}

		// Token: 0x0600063C RID: 1596 RVA: 0x00024201 File Offset: 0x00022401
		public void Ok()
		{
			Action action = this.ok_handler;
			if (action == null)
			{
				return;
			}
			action();
		}

		// Token: 0x0600063D RID: 1597 RVA: 0x00024213 File Offset: 0x00022413
		public void Dismiss()
		{
			if (this.AutoHide)
			{
				DialogsManager.HideDialog(this);
			}
			Action action = this.dismiss_handler;
			if (action == null)
			{
				return;
			}
			action();
		}

		// Token: 0x040002D4 RID: 724
		public Action dismiss_handler;

		// Token: 0x040002D5 RID: 725
		public Action ok_handler;

		// Token: 0x040002D6 RID: 726
		public LabelWidget m_largeLabelWidget;

		// Token: 0x040002D7 RID: 727
		public LabelWidget m_smallLabelWidget;

		// Token: 0x040002D8 RID: 728
		public ButtonWidget m_button1Widget;

		// Token: 0x040002D9 RID: 729
		public ButtonWidget m_button2Widget;

		// Token: 0x040002DA RID: 730
		public ScrollPanelWidget scrollPanel;

		// Token: 0x040002DB RID: 731
		public CanvasWidget CanvasWidget = new CanvasWidget();
	}
}
