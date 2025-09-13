using System;
using System.Collections.Generic;
using System.Globalization;
using System.Xml.Linq;

namespace Game
{
	// Token: 0x020002F7 RID: 759
	public class LevelFactorDialog : Dialog
	{
		// Token: 0x060019CA RID: 6602 RVA: 0x000EF3FC File Offset: 0x000ED5FC
		public LevelFactorDialog(string title, string description, IEnumerable<ComponentLevel.Factor> factors, float total)
		{
			XElement node = ContentManager.Get<XElement>("Dialogs/LevelFactorDialog", null);
			base.LoadContents(this, node);
			this.m_titleWidget = this.Children.Find<LabelWidget>("LevelFactorDialog.Title", true);
			this.m_descriptionWidget = this.Children.Find<LabelWidget>("LevelFactorDialog.Description", true);
			this.m_namesWidget = this.Children.Find<LabelWidget>("LevelFactorDialog.Names", true);
			this.m_valuesWidget = this.Children.Find<LabelWidget>("LevelFactorDialog.Values", true);
			this.m_totalNameWidget = this.Children.Find<LabelWidget>("LevelFactorDialog.TotalName", true);
			this.m_totalValueWidget = this.Children.Find<LabelWidget>("LevelFactorDialog.TotalValue", true);
			this.m_okWidget = this.Children.Find<ButtonWidget>("LevelFactorDialog.OK", true);
			this.m_titleWidget.Text = title;
			this.m_descriptionWidget.Text = description;
			this.m_namesWidget.Text = string.Empty;
			this.m_valuesWidget.Text = string.Empty;
			foreach (ComponentLevel.Factor factor in factors)
			{
				LabelWidget namesWidget = this.m_namesWidget;
				namesWidget.Text += string.Format("{0,24}\n", factor.Description);
				LabelWidget valuesWidget = this.m_valuesWidget;
				valuesWidget.Text += string.Format(CultureInfo.InvariantCulture, "x {0:0.00}\n", factor.Value);
			}
			this.m_namesWidget.Text = this.m_namesWidget.Text.TrimEnd(Array.Empty<char>());
			this.m_valuesWidget.Text = this.m_valuesWidget.Text.TrimEnd(Array.Empty<char>());
			this.m_totalNameWidget.Text = string.Format("{0,24}", "TOTAL");
			this.m_totalValueWidget.Text = string.Format(CultureInfo.InvariantCulture, "x {0:0.00}", total);
		}

		// Token: 0x060019CB RID: 6603 RVA: 0x000EF604 File Offset: 0x000ED804
		public override void Update()
		{
			if (base.Input.Cancel || this.m_okWidget.IsClicked)
			{
				DialogsManager.HideDialog(this);
			}
		}

		// Token: 0x04001163 RID: 4451
		public LabelWidget m_titleWidget;

		// Token: 0x04001164 RID: 4452
		public LabelWidget m_descriptionWidget;

		// Token: 0x04001165 RID: 4453
		public LabelWidget m_namesWidget;

		// Token: 0x04001166 RID: 4454
		public LabelWidget m_valuesWidget;

		// Token: 0x04001167 RID: 4455
		public LabelWidget m_totalNameWidget;

		// Token: 0x04001168 RID: 4456
		public LabelWidget m_totalValueWidget;

		// Token: 0x04001169 RID: 4457
		public ButtonWidget m_okWidget;
	}
}
