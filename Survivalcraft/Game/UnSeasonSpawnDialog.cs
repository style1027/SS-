using System;
using System.Xml.Linq;

namespace Game
{
	// Token: 0x02000142 RID: 322
	public class UnSeasonSpawnDialog : Dialog
	{
		// Token: 0x17000015 RID: 21
		// (get) Token: 0x06000644 RID: 1604 RVA: 0x00024608 File Offset: 0x00022808
		// (set) Token: 0x06000645 RID: 1605 RVA: 0x00024615 File Offset: 0x00022815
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

		// Token: 0x17000016 RID: 22
		// (get) Token: 0x06000646 RID: 1606 RVA: 0x00024623 File Offset: 0x00022823
		// (set) Token: 0x06000647 RID: 1607 RVA: 0x00024630 File Offset: 0x00022830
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

		// Token: 0x17000017 RID: 23
		// (get) Token: 0x06000648 RID: 1608 RVA: 0x0002463E File Offset: 0x0002283E
		// (set) Token: 0x06000649 RID: 1609 RVA: 0x0002464B File Offset: 0x0002284B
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

		// Token: 0x0600064A RID: 1610 RVA: 0x0002465C File Offset: 0x0002285C
		public UnSeasonSpawnDialog()
		{
			XElement node = ContentManager.Get<XElement>("Dialogs/UnSeasonSpawnDialog", null);
			base.LoadContents(this, node);
			this.m_largeLabelWidget = this.Children.Find<LabelWidget>("UnSeasonSpawnDialog.LargeLabel", true);
			this.m_smallLabelWidget = this.Children.Find<LabelWidget>("UnSeasonSpawnDialog.SmallLabel", true);
			this.m_progressWidget = this.Children.Find<ValueBarWidget>("UnSeasonSpawnDialog.Progress", true);
		}

		// Token: 0x040002EE RID: 750
		public LabelWidget m_largeLabelWidget;

		// Token: 0x040002EF RID: 751
		public LabelWidget m_smallLabelWidget;

		// Token: 0x040002F0 RID: 752
		public ValueBarWidget m_progressWidget;
	}
}
