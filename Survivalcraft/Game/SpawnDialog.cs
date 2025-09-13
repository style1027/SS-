using System;
using System.Xml.Linq;

namespace Game
{
	// Token: 0x02000351 RID: 849
	public class SpawnDialog : Dialog
	{
		// Token: 0x170003F3 RID: 1011
		// (get) Token: 0x06001C6C RID: 7276 RVA: 0x000FFDF4 File Offset: 0x000FDFF4
		// (set) Token: 0x06001C6D RID: 7277 RVA: 0x000FFE01 File Offset: 0x000FE001
		public string LargeMessage
		{
			get
			{
				return this.m_largeLabelWidget.Text;
			}
			set
			{
				this.m_largeLabelWidget.Text = value;
			}
		}

		// Token: 0x170003F4 RID: 1012
		// (set) Token: 0x06001C6E RID: 7278 RVA: 0x000FFE0F File Offset: 0x000FE00F
		public float TimeOfYear
		{
			set
			{
				this.m_seasonLabelWidget.Text = SubsystemSeasons.GetTimeOfYearName(value);
				this.m_seasonLabelWidget.Color = SubsystemSeasons.GetTimeOfYearColor(value);
				this.m_progressWidget.LitBarColor = SubsystemSeasons.GetTimeOfYearColor(value);
			}
		}

		// Token: 0x170003F5 RID: 1013
		// (get) Token: 0x06001C6F RID: 7279 RVA: 0x000FFE44 File Offset: 0x000FE044
		// (set) Token: 0x06001C70 RID: 7280 RVA: 0x000FFE51 File Offset: 0x000FE051
		public string SmallMessage
		{
			get
			{
				return this.m_smallLabelWidget.Text;
			}
			set
			{
				this.m_smallLabelWidget.Text = value;
			}
		}

		// Token: 0x170003F6 RID: 1014
		// (get) Token: 0x06001C71 RID: 7281 RVA: 0x000FFE5F File Offset: 0x000FE05F
		// (set) Token: 0x06001C72 RID: 7282 RVA: 0x000FFE6C File Offset: 0x000FE06C
		public float Progress
		{
			get
			{
				return this.m_progressWidget.Value;
			}
			set
			{
				this.m_progressWidget.Value = value;
			}
		}

		// Token: 0x06001C73 RID: 7283 RVA: 0x000FFE7C File Offset: 0x000FE07C
		public SpawnDialog()
		{
			XElement node = ContentManager.Get<XElement>("Dialogs/SpawnDialog", null);
			base.LoadContents(this, node);
			this.m_seasonLabelWidget = this.Children.Find<LabelWidget>("SpawnDialog.SeasonLabel", true);
			this.m_largeLabelWidget = this.Children.Find<LabelWidget>("SpawnDialog.LargeLabel", true);
			this.m_smallLabelWidget = this.Children.Find<LabelWidget>("SpawnDialog.SmallLabel", true);
			this.m_progressWidget = this.Children.Find<ValueBarWidget>("SpawnDialog.Progress", true);
		}

		// Token: 0x040013D6 RID: 5078
		public LabelWidget m_seasonLabelWidget;

		// Token: 0x040013D7 RID: 5079
		public LabelWidget m_largeLabelWidget;

		// Token: 0x040013D8 RID: 5080
		public LabelWidget m_smallLabelWidget;

		// Token: 0x040013D9 RID: 5081
		public ValueBarWidget m_progressWidget;
	}
}
