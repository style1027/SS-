using System;
using System.Xml.Linq;

namespace Game
{
	// Token: 0x0200013D RID: 317
	public class ManipulateOfflineTokenDialog : Dialog
	{
		// Token: 0x06000631 RID: 1585 RVA: 0x00023BF0 File Offset: 0x00021DF0
		public ManipulateOfflineTokenDialog()
		{
			XElement node = ContentManager.Get<XElement>("Dialogs/ManipulateOfflineTokenDialog", null);
			base.LoadContents(this, node);
			this.m_tokenTextBoxWidget = this.Children.Find<TextBoxWidget>("ManipulateOfflineTokenDialog.Token", true);
			this.m_createButtonWidget = this.Children.Find<ButtonWidget>("ManipulateOfflineTokenDialog.Create", true);
			this.m_copyButtonWidget = this.Children.Find<ButtonWidget>("ManipulateOfflineTokenDialog.Copy", true);
			this.m_pasteButtonWidget = this.Children.Find<ButtonWidget>("ManipulateOfflineTokenDialog.Paste", true);
			this.m_saveButtonWidget = this.Children.Find<ButtonWidget>("ManipulateOfflineTokenDialog.Save", true);
			this.m_cancelButtonWidget = this.Children.Find<ButtonWidget>("ManipulateOfflineTokenDialog.Cancel", true);
			this.m_tokenTextBoxWidget.Text = SettingsManager.OnlineAccessToken;
		}

		// Token: 0x06000632 RID: 1586 RVA: 0x00023CB4 File Offset: 0x00021EB4
		public override void Update()
		{
			string text = this.m_tokenTextBoxWidget.Text;
			string clipboardString = ClipboardManager.ClipboardString;
			ButtonWidget copyButtonWidget = this.m_copyButtonWidget;
			bool isEnabled = this.m_saveButtonWidget.IsEnabled = this.IsOfflineToken(text);
			copyButtonWidget.IsEnabled = isEnabled;
			this.m_pasteButtonWidget.IsEnabled = this.IsOfflineToken(clipboardString);
			if (this.m_createButtonWidget.IsClicked)
			{
				this.m_tokenTextBoxWidget.Text = Guid.NewGuid().ToString();
			}
			if (this.m_copyButtonWidget.IsClicked)
			{
				ClipboardManager.ClipboardString = text;
			}
			if (this.m_pasteButtonWidget.IsClicked)
			{
				this.m_tokenTextBoxWidget.Text = clipboardString;
			}
			if (this.m_saveButtonWidget.IsClicked)
			{
				try
				{
					SettingsManager.SetOnlineAccessToken(text);
					DialogsManager.HideDialog(this);
				}
				catch (InvalidOperationException ex)
				{
					DialogsManager.Alert("Error", ex.Message, null);
				}
			}
			if (base.Input.Cancel || this.m_cancelButtonWidget.IsClicked)
			{
				DialogsManager.HideDialog(this);
			}
		}

		// Token: 0x06000633 RID: 1587 RVA: 0x00023DC4 File Offset: 0x00021FC4
		private bool IsOfflineToken(string text)
		{
			if (string.IsNullOrEmpty(text))
			{
				return false;
			}
			if (text.Length != 36 || text[8] != '-' || text[13] != '-' || text[18] != '-' || text[23] != '-')
			{
				return false;
			}
			int num = 0;
			for (int i = 0; i < text.Length; i++)
			{
				if ("0123456789ABCDEFabcdef".Contains(text[i].ToString()))
				{
					num++;
				}
			}
			return num == 32;
		}

		// Token: 0x040002CE RID: 718
		public TextBoxWidget m_tokenTextBoxWidget;

		// Token: 0x040002CF RID: 719
		public ButtonWidget m_createButtonWidget;

		// Token: 0x040002D0 RID: 720
		public ButtonWidget m_copyButtonWidget;

		// Token: 0x040002D1 RID: 721
		public ButtonWidget m_pasteButtonWidget;

		// Token: 0x040002D2 RID: 722
		public ButtonWidget m_saveButtonWidget;

		// Token: 0x040002D3 RID: 723
		public ButtonWidget m_cancelButtonWidget;
	}
}
