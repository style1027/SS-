using System;
using System.Xml.Linq;
using Engine;

namespace Game
{
	// Token: 0x02000302 RID: 770
	public class MessageDialog : Dialog
	{
		// Token: 0x17000346 RID: 838
		// (get) Token: 0x060019F9 RID: 6649 RVA: 0x000F0F98 File Offset: 0x000EF198
		// (set) Token: 0x060019FA RID: 6650 RVA: 0x000F0FA0 File Offset: 0x000EF1A0
		public bool AutoHide { get; set; }

		// Token: 0x060019FB RID: 6651 RVA: 0x000F0FAC File Offset: 0x000EF1AC
		public MessageDialog(string largeMessage, string smallMessage, string button1Text, string button2Text, Vector2 size, Action<MessageDialogButton> handler)
		{
			this.m_handler = handler;
			XElement node = ContentManager.Get<XElement>("Dialogs/MessageDialog", null);
			base.LoadContents(this, node);
			base.Size = new Vector2((size.X >= 0f) ? size.X : base.Size.X, (size.Y >= 0f) ? size.Y : base.Size.Y);
			this.m_largeLabelWidget = this.Children.Find<LabelWidget>("MessageDialog.LargeLabel", true);
			this.m_smallLabelWidget = this.Children.Find<LabelWidget>("MessageDialog.SmallLabel", true);
			this.m_button1Widget = this.Children.Find<ButtonWidget>("MessageDialog.Button1", true);
			this.m_button2Widget = this.Children.Find<ButtonWidget>("MessageDialog.Button2", true);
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
			this.AutoHide = true;
		}

		// Token: 0x060019FC RID: 6652 RVA: 0x000F1158 File Offset: 0x000EF358
		public MessageDialog(string largeMessage, string smallMessage, string button1Text, string button2Text, Action<MessageDialogButton> handler) : this(largeMessage, smallMessage, button1Text, button2Text, new Vector2(-1f), handler)
		{
		}

		// Token: 0x060019FD RID: 6653 RVA: 0x000F1174 File Offset: 0x000EF374
		public override void Update()
		{
			if (base.Input.Cancel)
			{
				if (this.m_button2Widget.IsVisible)
				{
					this.Dismiss(MessageDialogButton.Button2);
					return;
				}
				this.Dismiss(MessageDialogButton.Button1);
				return;
			}
			else
			{
				if (base.Input.Ok || this.m_button1Widget.IsClicked)
				{
					this.Dismiss(MessageDialogButton.Button1);
					return;
				}
				if (this.m_button2Widget.IsClicked)
				{
					this.Dismiss(MessageDialogButton.Button2);
				}
				return;
			}
		}

		// Token: 0x060019FE RID: 6654 RVA: 0x000F11E1 File Offset: 0x000EF3E1
		public void Dismiss(MessageDialogButton button)
		{
			if (this.AutoHide)
			{
				DialogsManager.HideDialog(this);
			}
			Action<MessageDialogButton> handler = this.m_handler;
			if (handler == null)
			{
				return;
			}
			handler(button);
		}

		// Token: 0x04001191 RID: 4497
		public Action<MessageDialogButton> m_handler;

		// Token: 0x04001192 RID: 4498
		public LabelWidget m_largeLabelWidget;

		// Token: 0x04001193 RID: 4499
		public LabelWidget m_smallLabelWidget;

		// Token: 0x04001194 RID: 4500
		public ButtonWidget m_button1Widget;

		// Token: 0x04001195 RID: 4501
		public ButtonWidget m_button2Widget;
	}
}
