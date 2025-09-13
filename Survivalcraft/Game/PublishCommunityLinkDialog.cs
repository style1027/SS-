using System;
using System.Xml.Linq;
using Engine;

namespace Game
{
	// Token: 0x02000331 RID: 817
	public class PublishCommunityLinkDialog : Dialog
	{
		// Token: 0x06001B11 RID: 6929 RVA: 0x000F9D78 File Offset: 0x000F7F78
		public PublishCommunityLinkDialog(string user, string address, string name)
		{
			XElement node = ContentManager.Get<XElement>("Dialogs/PublishCommunityLinkDialog", null);
			base.LoadContents(this, node);
			this.m_linkTextBoxWidget = this.Children.Find<TextBoxWidget>("PublishCommunityLinkDialog.Link", true);
			this.m_nameTextBoxWidget = this.Children.Find<TextBoxWidget>("PublishCommunityLinkDialog.Name", true);
			this.m_typeIconWidget = this.Children.Find<RectangleWidget>("PublishCommunityLinkDialog.TypeIcon", true);
			this.m_typeLabelWidget = this.Children.Find<LabelWidget>("PublishCommunityLinkDialog.Type", true);
			this.m_changeTypeButtonWidget = this.Children.Find<ButtonWidget>("PublishCommunityLinkDialog.ChangeType", true);
			this.m_publishButtonWidget = this.Children.Find<ButtonWidget>("PublishCommunityLinkDialog.Publish", true);
			this.m_cancelButtonWidget = this.Children.Find<ButtonWidget>("PublishCommunityLinkDialog.Cancel", true);
			this.m_linkTextBoxWidget.TextChanged += delegate(TextBoxWidget <p0>)
			{
				this.m_nameTextBoxWidget.Text = Storage.GetFileNameWithoutExtension(PublishCommunityLinkDialog.GetFilenameFromLink(this.m_linkTextBoxWidget.Text));
			};
			if (!string.IsNullOrEmpty(address))
			{
				this.m_linkTextBoxWidget.Text = address;
			}
			if (!string.IsNullOrEmpty(name))
			{
				this.m_nameTextBoxWidget.Text = name;
			}
			this.m_user = user;
		}

		// Token: 0x06001B12 RID: 6930 RVA: 0x000F9E90 File Offset: 0x000F8090
		public override void Update()
		{
			string text = this.m_linkTextBoxWidget.Text.Trim();
			string text2 = this.m_nameTextBoxWidget.Text.Trim();
			this.m_typeLabelWidget.Text = ExternalContentManager.GetEntryTypeDescription(this.m_type);
			this.m_typeIconWidget.Subtexture = ExternalContentManager.GetEntryTypeIcon(this.m_type);
			this.m_publishButtonWidget.IsEnabled = (text.Length > 0 && text2.Length > 0);
			if (this.m_changeTypeButtonWidget.IsClicked)
			{
				DialogsManager.ShowDialog(base.ParentWidget, new SelectExternalContentTypeDialog("Select Content Type", delegate(ExternalContentType item)
				{
					this.m_type = item;
				}));
				return;
			}
			if (base.Input.Cancel || this.m_cancelButtonWidget.IsClicked)
			{
				DialogsManager.HideDialog(this);
				return;
			}
			if (this.m_publishButtonWidget.IsClicked)
			{
				CancellableBusyDialog busyDialog = new CancellableBusyDialog("Publishing", false, false);
				DialogsManager.ShowDialog(base.ParentWidget, busyDialog);
				CommunityContentManager.Publish(text, text2, this.m_type, this.m_user, busyDialog.Progress, delegate
				{
					DialogsManager.HideDialog(busyDialog);
					DialogsManager.ShowDialog(this.ParentWidget, new MessageDialog("Link Published Successfully", "It should start appearing in the listings after it is moderated. Please keep the file accessible through this link, so that other community members can download it.", "OK", null, delegate(MessageDialogButton <p0>)
					{
						DialogsManager.HideDialog(this);
					}));
				}, delegate(Exception error)
				{
					DialogsManager.HideDialog(busyDialog);
					DialogsManager.ShowDialog(this.ParentWidget, new MessageDialog("Error", error.Message, "OK", null, null));
				});
			}
		}

		// Token: 0x06001B13 RID: 6931 RVA: 0x000F9FD0 File Offset: 0x000F81D0
		public static string GetFilenameFromLink(string address)
		{
			string result;
			try
			{
				string text = address;
				int num = text.IndexOf('&');
				if (num > 0)
				{
					text = text.Remove(num);
				}
				int num2 = text.IndexOf('?');
				if (num2 > 0)
				{
					text = text.Remove(num2);
				}
				text = Uri.UnescapeDataString(text);
				result = Storage.GetFileName(text);
			}
			catch (Exception)
			{
				result = string.Empty;
			}
			return result;
		}

		// Token: 0x040012EF RID: 4847
		public TextBoxWidget m_linkTextBoxWidget;

		// Token: 0x040012F0 RID: 4848
		public TextBoxWidget m_nameTextBoxWidget;

		// Token: 0x040012F1 RID: 4849
		public RectangleWidget m_typeIconWidget;

		// Token: 0x040012F2 RID: 4850
		public LabelWidget m_typeLabelWidget;

		// Token: 0x040012F3 RID: 4851
		public ButtonWidget m_changeTypeButtonWidget;

		// Token: 0x040012F4 RID: 4852
		public ButtonWidget m_publishButtonWidget;

		// Token: 0x040012F5 RID: 4853
		public ButtonWidget m_cancelButtonWidget;

		// Token: 0x040012F6 RID: 4854
		public string m_user;

		// Token: 0x040012F7 RID: 4855
		public ExternalContentType m_type = ExternalContentType.BlocksTexture;
	}
}
