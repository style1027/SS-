using System;
using System.Xml.Linq;

namespace Game
{
	// Token: 0x02000337 RID: 823
	public class RateCommunityContentDialog : Dialog
	{
		// Token: 0x06001B44 RID: 6980 RVA: 0x000FB104 File Offset: 0x000F9304
		public RateCommunityContentDialog(string address, string displayName, string userId)
		{
			this.m_address = address;
			this.m_displayName = displayName;
			this.m_userId = userId;
			XElement node = ContentManager.Get<XElement>("Dialogs/RateCommunityContentDialog", null);
			base.LoadContents(this, node);
			this.m_nameLabel = this.Children.Find<LabelWidget>("RateCommunityContentDialog.Name", true);
			this.m_starRating = this.Children.Find<StarRatingWidget>("RateCommunityContentDialog.StarRating", true);
			this.m_rateButton = this.Children.Find<ButtonWidget>("RateCommunityContentDialog.Rate", true);
			this.m_reportLink = this.Children.Find<LinkWidget>("RateCommunityContentDialog.Report", true);
			this.m_cancelButton = this.Children.Find<ButtonWidget>("RateCommunityContentDialog.Cancel", true);
			this.m_nameLabel.Text = displayName;
			this.m_rateButton.IsEnabled = false;
		}

		// Token: 0x06001B45 RID: 6981 RVA: 0x000FB1CC File Offset: 0x000F93CC
		public override void Update()
		{
			this.m_rateButton.IsEnabled = (this.m_starRating.Rating != 0f);
			if (this.m_rateButton.IsClicked)
			{
				DialogsManager.HideDialog(this);
				CancellableBusyDialog busyDialog = new CancellableBusyDialog("Sending Rating", false, false);
				DialogsManager.ShowDialog(base.ParentWidget, busyDialog);
				CommunityContentManager.Rate(this.m_address, this.m_userId, (int)this.m_starRating.Rating, busyDialog.Progress, delegate
				{
					DialogsManager.HideDialog(busyDialog);
				}, delegate
				{
					DialogsManager.HideDialog(busyDialog);
				});
			}
			if (this.m_reportLink.IsClicked && UserManager.ActiveUser != null)
			{
				DialogsManager.HideDialog(this);
				DialogsManager.ShowDialog(base.ParentWidget, new ReportCommunityContentDialog(this.m_address, this.m_displayName, UserManager.ActiveUser.UniqueId));
			}
			if (base.Input.Cancel || this.m_cancelButton.IsClicked)
			{
				DialogsManager.HideDialog(this);
			}
		}

		// Token: 0x0400130B RID: 4875
		public string m_address;

		// Token: 0x0400130C RID: 4876
		public string m_displayName;

		// Token: 0x0400130D RID: 4877
		public string m_userId;

		// Token: 0x0400130E RID: 4878
		public LabelWidget m_nameLabel;

		// Token: 0x0400130F RID: 4879
		public StarRatingWidget m_starRating;

		// Token: 0x04001310 RID: 4880
		public ButtonWidget m_rateButton;

		// Token: 0x04001311 RID: 4881
		public LinkWidget m_reportLink;

		// Token: 0x04001312 RID: 4882
		public ButtonWidget m_cancelButton;
	}
}
