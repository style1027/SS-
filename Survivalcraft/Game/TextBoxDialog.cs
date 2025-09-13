using System;
using System.Xml.Linq;

namespace Game
{
	// Token: 0x02000371 RID: 881
	public class TextBoxDialog : Dialog
	{
		// Token: 0x17000405 RID: 1029
		// (get) Token: 0x06001DD0 RID: 7632 RVA: 0x00112BA0 File Offset: 0x00110DA0
		// (set) Token: 0x06001DD1 RID: 7633 RVA: 0x00112BA8 File Offset: 0x00110DA8
		public bool AutoHide { get; set; }

		// Token: 0x06001DD2 RID: 7634 RVA: 0x00112BB4 File Offset: 0x00110DB4
		public TextBoxDialog(string title, string text, int maximumLength, Action<string> handler)
		{
			this.m_handler = handler;
			XElement node = ContentManager.Get<XElement>("Dialogs/TextBoxDialog", null);
			base.LoadContents(this, node);
			this.m_titleWidget = this.Children.Find<LabelWidget>("TextBoxDialog.Title", true);
			this.m_textBoxWidget = this.Children.Find<TextBoxWidget>("TextBoxDialog.TextBox", true);
			this.m_okButtonWidget = this.Children.Find<ButtonWidget>("TextBoxDialog.OkButton", true);
			this.m_cancelButtonWidget = this.Children.Find<ButtonWidget>("TextBoxDialog.CancelButton", true);
			this.m_titleWidget.IsVisible = !string.IsNullOrEmpty(title);
			this.m_titleWidget.Text = (title ?? string.Empty);
			this.m_textBoxWidget.MaximumLength = maximumLength;
			this.m_textBoxWidget.Text = (text ?? string.Empty);
			this.m_textBoxWidget.HasFocus = true;
			this.m_textBoxWidget.Enter += delegate(TextBoxWidget <p0>)
			{
				this.Dismiss(this.m_textBoxWidget.Text);
			};
			this.AutoHide = true;
		}

		// Token: 0x06001DD3 RID: 7635 RVA: 0x00112CB4 File Offset: 0x00110EB4
		public TextBoxDialog(string title, string text, int maximumLength, Action<string> handler, Action<TextBoxWidget> handler2)
		{
			this.m_handler = handler;
			this.m_handler2 = handler2;
			XElement node = ContentManager.Get<XElement>("Dialogs/TextBoxDialog", null);
			base.LoadContents(this, node);
			this.m_titleWidget = this.Children.Find<LabelWidget>("TextBoxDialog.Title", true);
			this.m_textBoxWidget = this.Children.Find<TextBoxWidget>("TextBoxDialog.TextBox", true);
			this.m_okButtonWidget = this.Children.Find<ButtonWidget>("TextBoxDialog.OkButton", true);
			this.m_cancelButtonWidget = this.Children.Find<ButtonWidget>("TextBoxDialog.CancelButton", true);
			this.m_titleWidget.IsVisible = !string.IsNullOrEmpty(title);
			this.m_titleWidget.Text = (title ?? string.Empty);
			this.m_textBoxWidget.MaximumLength = maximumLength;
			this.m_textBoxWidget.Text = (text ?? string.Empty);
			this.m_textBoxWidget.HasFocus = true;
			this.m_textBoxWidget.Enter += delegate(TextBoxWidget <p0>)
			{
				this.Dismiss(this.m_textBoxWidget.Text);
			};
			if (this.m_handler2 != null)
			{
				this.m_textBoxWidget.TextChanged += delegate(TextBoxWidget textBox)
				{
					this.m_handler2(textBox);
				};
			}
			this.AutoHide = true;
		}

		// Token: 0x06001DD4 RID: 7636 RVA: 0x00112DDC File Offset: 0x00110FDC
		public override void Update()
		{
			if (base.Input.Cancel)
			{
				this.Dismiss(null);
				return;
			}
			if (base.Input.Ok)
			{
				this.Dismiss(this.m_textBoxWidget.Text);
				return;
			}
			if (this.m_okButtonWidget.IsClicked)
			{
				this.Dismiss(this.m_textBoxWidget.Text);
				return;
			}
			if (this.m_cancelButtonWidget.IsClicked)
			{
				this.Dismiss(null);
			}
		}

		// Token: 0x06001DD5 RID: 7637 RVA: 0x00112E50 File Offset: 0x00111050
		public void Dismiss(string result)
		{
			if (this.AutoHide)
			{
				DialogsManager.HideDialog(this);
			}
			Action<string> handler = this.m_handler;
			if (handler == null)
			{
				return;
			}
			handler(result);
		}

		// Token: 0x04001520 RID: 5408
		public Action<string> m_handler;

		// Token: 0x04001521 RID: 5409
		public Action<TextBoxWidget> m_handler2;

		// Token: 0x04001522 RID: 5410
		public LabelWidget m_titleWidget;

		// Token: 0x04001523 RID: 5411
		public TextBoxWidget m_textBoxWidget;

		// Token: 0x04001524 RID: 5412
		public ButtonWidget m_okButtonWidget;

		// Token: 0x04001525 RID: 5413
		public ButtonWidget m_cancelButtonWidget;
	}
}
