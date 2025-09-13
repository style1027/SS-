using System;
using System.IO;
using System.Xml.Linq;
using Engine;

namespace Game
{
	// Token: 0x020002AA RID: 682
	public class DownloadContentFromLinkDialog : Dialog
	{
		// Token: 0x0600182F RID: 6191 RVA: 0x000E1E30 File Offset: 0x000E0030
		public DownloadContentFromLinkDialog()
		{
			XElement node = ContentManager.Get<XElement>("Dialogs/DownloadContentFromLinkDialog", null);
			base.LoadContents(this, node);
			this.m_linkTextBoxWidget = this.Children.Find<TextBoxWidget>("DownloadContentFromLinkDialog.Link", true);
			this.m_nameTextBoxWidget = this.Children.Find<TextBoxWidget>("DownloadContentFromLinkDialog.Name", true);
			this.m_typeIconWidget = this.Children.Find<RectangleWidget>("DownloadContentFromLinkDialog.TypeIcon", true);
			this.m_typeLabelWidget = this.Children.Find<LabelWidget>("DownloadContentFromLinkDialog.Type", true);
			this.m_changeTypeButtonWidget = this.Children.Find<ButtonWidget>("DownloadContentFromLinkDialog.ChangeType", true);
			this.m_downloadButtonWidget = this.Children.Find<ButtonWidget>("DownloadContentFromLinkDialog.Download", true);
			this.m_cancelButtonWidget = this.Children.Find<ButtonWidget>("DownloadContentFromLinkDialog.Cancel", true);
			this.m_linkTextBoxWidget.TextChanged += delegate(TextBoxWidget <p0>)
			{
				this.m_updateContentName = true;
				this.m_updateContentType = true;
			};
		}

		// Token: 0x06001830 RID: 6192 RVA: 0x000E1F10 File Offset: 0x000E0110
		public override void Update()
		{
			string text = this.m_linkTextBoxWidget.Text.Trim();
			string name = this.m_nameTextBoxWidget.Text.Trim();
			this.m_typeLabelWidget.Text = ExternalContentManager.GetEntryTypeDescription(this.m_type);
			this.m_typeIconWidget.Subtexture = ExternalContentManager.GetEntryTypeIcon(this.m_type);
			if (ExternalContentManager.DoesEntryTypeRequireName(this.m_type))
			{
				this.m_nameTextBoxWidget.IsEnabled = true;
				this.m_downloadButtonWidget.IsEnabled = (text.Length > 0 && name.Length > 0 && this.m_type > ExternalContentType.Unknown);
				if (this.m_updateContentName)
				{
					this.m_nameTextBoxWidget.Text = DownloadContentFromLinkDialog.GetNameFromLink(this.m_linkTextBoxWidget.Text);
					this.m_updateContentName = false;
				}
			}
			else
			{
				this.m_nameTextBoxWidget.IsEnabled = false;
				this.m_nameTextBoxWidget.Text = string.Empty;
				this.m_downloadButtonWidget.IsEnabled = (text.Length > 0 && this.m_type > ExternalContentType.Unknown);
			}
			if (this.m_updateContentType)
			{
				this.m_type = DownloadContentFromLinkDialog.GetTypeFromLink(this.m_linkTextBoxWidget.Text);
				this.m_updateContentType = false;
			}
			if (this.m_changeTypeButtonWidget.IsClicked)
			{
				DialogsManager.ShowDialog(base.ParentWidget, new SelectExternalContentTypeDialog("Select Content Type", delegate(ExternalContentType item)
				{
					this.m_type = item;
					this.m_updateContentName = true;
				}));
				return;
			}
			if (base.Input.Cancel || this.m_cancelButtonWidget.IsClicked)
			{
				DialogsManager.HideDialog(this);
				return;
			}
			if (this.m_downloadButtonWidget.IsClicked)
			{
				CancellableBusyDialog busyDialog = new CancellableBusyDialog("Downloading", false, false);
				DialogsManager.ShowDialog(base.ParentWidget, busyDialog);
				WebManager.Get(text, null, null, busyDialog.Progress, delegate(byte[] data)
				{
					ExternalContentManager.ImportExternalContent(new MemoryStream(data), this.m_type, name, delegate
					{
						DialogsManager.HideDialog(busyDialog);
						DialogsManager.HideDialog(this);
					}, delegate(Exception error)
					{
						DialogsManager.HideDialog(busyDialog);
						DialogsManager.Alert(error.Message, null);
					});
				}, delegate(Exception error)
				{
					DialogsManager.HideDialog(busyDialog);
					DialogsManager.Alert(error.Message, null);
				});
			}
		}

		// Token: 0x06001831 RID: 6193 RVA: 0x000E210C File Offset: 0x000E030C
		public static string UnclutterLink(string address)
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
				result = Uri.UnescapeDataString(text);
			}
			catch (Exception)
			{
				result = string.Empty;
			}
			return result;
		}

		// Token: 0x06001832 RID: 6194 RVA: 0x000E2168 File Offset: 0x000E0368
		public static string GetNameFromLink(string address)
		{
			string result;
			try
			{
				result = Storage.GetFileNameWithoutExtension(DownloadContentFromLinkDialog.UnclutterLink(address));
			}
			catch (Exception)
			{
				result = string.Empty;
			}
			return result;
		}

		// Token: 0x06001833 RID: 6195 RVA: 0x000E21A0 File Offset: 0x000E03A0
		public static ExternalContentType GetTypeFromLink(string address)
		{
			ExternalContentType result;
			try
			{
				result = ExternalContentManager.ExtensionToType(Storage.GetExtension(DownloadContentFromLinkDialog.UnclutterLink(address)));
			}
			catch (Exception)
			{
				result = ExternalContentType.Unknown;
			}
			return result;
		}

		// Token: 0x04001012 RID: 4114
		public TextBoxWidget m_linkTextBoxWidget;

		// Token: 0x04001013 RID: 4115
		public TextBoxWidget m_nameTextBoxWidget;

		// Token: 0x04001014 RID: 4116
		public RectangleWidget m_typeIconWidget;

		// Token: 0x04001015 RID: 4117
		public LabelWidget m_typeLabelWidget;

		// Token: 0x04001016 RID: 4118
		public ButtonWidget m_changeTypeButtonWidget;

		// Token: 0x04001017 RID: 4119
		public ButtonWidget m_downloadButtonWidget;

		// Token: 0x04001018 RID: 4120
		public ButtonWidget m_cancelButtonWidget;

		// Token: 0x04001019 RID: 4121
		public bool m_updateContentName;

		// Token: 0x0400101A RID: 4122
		public bool m_updateContentType;

		// Token: 0x0400101B RID: 4123
		public ExternalContentType m_type;
	}
}
