using System;
using System.Xml.Linq;

namespace Game
{
	// Token: 0x020002C2 RID: 706
	public class ExternalContentLinkDialog : Dialog
	{
		// Token: 0x060018A1 RID: 6305 RVA: 0x000E57E8 File Offset: 0x000E39E8
		public ExternalContentLinkDialog(string link)
		{
			ClipboardManager.ClipboardString = link;
			XElement node = ContentManager.Get<XElement>("Dialogs/ExternalContentLinkDialog", null);
			base.LoadContents(this, node);
			this.m_textBoxWidget = this.Children.Find<TextBoxWidget>("ExternalContentLinkDialog.TextBox", true);
			this.m_okButtonWidget = this.Children.Find<ButtonWidget>("ExternalContentLinkDialog.OkButton", true);
			this.m_textBoxWidget.Text = link;
		}

		// Token: 0x060018A2 RID: 6306 RVA: 0x000E584F File Offset: 0x000E3A4F
		public override void Update()
		{
			if (base.Input.Cancel || this.m_okButtonWidget.IsClicked)
			{
				DialogsManager.HideDialog(this);
			}
		}

		// Token: 0x040010AB RID: 4267
		public TextBoxWidget m_textBoxWidget;

		// Token: 0x040010AC RID: 4268
		public ButtonWidget m_okButtonWidget;
	}
}
