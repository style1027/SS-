using System;
using System.Xml.Linq;

namespace Game
{
	// Token: 0x02000286 RID: 646
	public class BusyDialog : Dialog
	{
		// Token: 0x170002D9 RID: 729
		// (get) Token: 0x0600174C RID: 5964 RVA: 0x000DD20B File Offset: 0x000DB40B
		// (set) Token: 0x0600174D RID: 5965 RVA: 0x000DD218 File Offset: 0x000DB418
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

		// Token: 0x170002DA RID: 730
		// (get) Token: 0x0600174E RID: 5966 RVA: 0x000DD243 File Offset: 0x000DB443
		// (set) Token: 0x0600174F RID: 5967 RVA: 0x000DD250 File Offset: 0x000DB450
		public string SmallMessage
		{
			get
			{
				return this.m_smallLabelWidget.Text;
			}
			set
			{
				this.m_smallLabelWidget.Text = (value ?? string.Empty);
				this.m_smallLabelWidget.IsVisible = !string.IsNullOrEmpty(value);
			}
		}

		// Token: 0x06001750 RID: 5968 RVA: 0x000DD27C File Offset: 0x000DB47C
		public BusyDialog(string largeMessage, string smallMessage)
		{
			XElement node = ContentManager.Get<XElement>("Dialogs/BusyDialog", null);
			base.LoadContents(this, node);
			this.m_largeLabelWidget = this.Children.Find<LabelWidget>("BusyDialog.LargeLabel", true);
			this.m_smallLabelWidget = this.Children.Find<LabelWidget>("BusyDialog.SmallLabel", true);
			this.LargeMessage = largeMessage;
			this.SmallMessage = smallMessage;
		}

		// Token: 0x06001751 RID: 5969 RVA: 0x000DD2DF File Offset: 0x000DB4DF
		public override void Update()
		{
			if (base.Input.Back)
			{
				base.Input.Clear();
			}
		}

		// Token: 0x04000F85 RID: 3973
		public LabelWidget m_largeLabelWidget;

		// Token: 0x04000F86 RID: 3974
		public LabelWidget m_smallLabelWidget;
	}
}
