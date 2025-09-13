using System;
using System.Xml.Linq;
using Engine;

namespace Game
{
	// Token: 0x0200028A RID: 650
	public class CancellableBusyDialog : Dialog
	{
		// Token: 0x170002EC RID: 748
		// (get) Token: 0x06001777 RID: 6007 RVA: 0x000DD6C3 File Offset: 0x000DB8C3
		// (set) Token: 0x06001778 RID: 6008 RVA: 0x000DD6CB File Offset: 0x000DB8CB
		public CancellableProgress Progress { get; set; }

		// Token: 0x170002ED RID: 749
		// (get) Token: 0x06001779 RID: 6009 RVA: 0x000DD6D4 File Offset: 0x000DB8D4
		// (set) Token: 0x0600177A RID: 6010 RVA: 0x000DD6E1 File Offset: 0x000DB8E1
		public string LargeMessage
		{
			get
			{
				return this.m_largeLabelWidget.Text;
			}
			set
			{
				this.m_largeLabelWidget.Text = (value ?? string.Empty);
				this.m_largeLabelWidget.IsVisible = !string.IsNullOrEmpty(value);
			}
		}

		// Token: 0x170002EE RID: 750
		// (get) Token: 0x0600177B RID: 6011 RVA: 0x000DD70C File Offset: 0x000DB90C
		// (set) Token: 0x0600177C RID: 6012 RVA: 0x000DD719 File Offset: 0x000DB919
		public string SmallMessage
		{
			get
			{
				return this.m_smallLabelWidget.Text;
			}
			set
			{
				this.m_smallLabelWidget.Text = (value ?? string.Empty);
			}
		}

		// Token: 0x170002EF RID: 751
		// (get) Token: 0x0600177D RID: 6013 RVA: 0x000DD730 File Offset: 0x000DB930
		// (set) Token: 0x0600177E RID: 6014 RVA: 0x000DD73D File Offset: 0x000DB93D
		public bool IsCancelButtonEnabled
		{
			get
			{
				return this.m_cancelButtonWidget.IsEnabled;
			}
			set
			{
				this.m_cancelButtonWidget.IsEnabled = value;
			}
		}

		// Token: 0x170002F0 RID: 752
		// (get) Token: 0x0600177F RID: 6015 RVA: 0x000DD74B File Offset: 0x000DB94B
		// (set) Token: 0x06001780 RID: 6016 RVA: 0x000DD753 File Offset: 0x000DB953
		public bool ShowProgressMessage { get; set; }

		// Token: 0x06001781 RID: 6017 RVA: 0x000DD75C File Offset: 0x000DB95C
		public CancellableBusyDialog(string largeMessage, bool autoHideOnCancel, bool CanHideDialog = false)
		{
			XElement node = ContentManager.Get<XElement>("Dialogs/CancellableBusyDialog", null);
			base.LoadContents(this, node);
			this.m_largeLabelWidget = this.Children.Find<LabelWidget>("CancellableBusyDialog.LargeLabel", true);
			this.m_smallLabelWidget = this.Children.Find<LabelWidget>("CancellableBusyDialog.SmallLabel", true);
			this.m_cancelButtonWidget = this.Children.Find<ButtonWidget>("CancellableBusyDialog.CancelButton", true);
			this.m_hideButtonWidget = this.Children.Find<ButtonWidget>("CancellableBusyDialog.HideButton", true);
			this.m_hideButtonWidget.IsVisible = false;
			if (CanHideDialog)
			{
				this.m_hideButtonWidget.IsVisible = true;
				this.m_cancelButtonWidget.Size = new Vector2(160f, 60f);
				this.m_hideButtonWidget.Size = new Vector2(160f, 60f);
			}
			this.Progress = new CancellableProgress();
			this.m_autoHideOnCancel = autoHideOnCancel;
			this.LargeMessage = largeMessage;
			this.ShowProgressMessage = true;
		}

		// Token: 0x06001782 RID: 6018 RVA: 0x000DD850 File Offset: 0x000DBA50
		public CancellableBusyDialog(string largeMessage, string hideButtonName, bool autoHideOnCancel)
		{
			XElement node = ContentManager.Get<XElement>("Dialogs/CancellableBusyDialog", null);
			base.LoadContents(this, node);
			this.m_largeLabelWidget = this.Children.Find<LabelWidget>("CancellableBusyDialog.LargeLabel", true);
			this.m_smallLabelWidget = this.Children.Find<LabelWidget>("CancellableBusyDialog.SmallLabel", true);
			this.m_cancelButtonWidget = this.Children.Find<ButtonWidget>("CancellableBusyDialog.CancelButton", true);
			this.m_hideButtonWidget = this.Children.Find<ButtonWidget>("CancellableBusyDialog.HideButton", true);
			this.m_hideButtonWidget.IsVisible = true;
			this.m_hideButtonWidget.Text = hideButtonName;
			this.m_cancelButtonWidget.Size = new Vector2(160f, 60f);
			this.m_hideButtonWidget.Size = new Vector2(160f, 60f);
			this.Progress = new CancellableProgress();
			this.m_autoHideOnCancel = autoHideOnCancel;
			this.LargeMessage = largeMessage;
			this.ShowProgressMessage = true;
		}

		// Token: 0x06001783 RID: 6019 RVA: 0x000DD940 File Offset: 0x000DBB40
		public override void Update()
		{
			if (this.ShowProgressMessage)
			{
				this.SmallMessage = ((this.Progress.Completed > 0f && this.Progress.Total > 0f) ? string.Format("{0:0}%", this.Progress.Completed / this.Progress.Total * 100f) : string.Empty);
			}
			if (this.m_cancelButtonWidget.IsClicked)
			{
				this.Progress.Cancel();
				if (this.m_autoHideOnCancel)
				{
					DialogsManager.HideDialog(this);
				}
			}
			if (this.m_hideButtonWidget.IsClicked)
			{
				DialogsManager.HideDialog(this);
			}
			if (base.Input.Cancel)
			{
				base.Input.Clear();
			}
		}

		// Token: 0x04000F8E RID: 3982
		public LabelWidget m_largeLabelWidget;

		// Token: 0x04000F8F RID: 3983
		public LabelWidget m_smallLabelWidget;

		// Token: 0x04000F90 RID: 3984
		public ButtonWidget m_cancelButtonWidget;

		// Token: 0x04000F91 RID: 3985
		public ButtonWidget m_hideButtonWidget;

		// Token: 0x04000F92 RID: 3986
		public bool m_autoHideOnCancel;
	}
}
