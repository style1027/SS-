using System;
using System.Xml.Linq;

namespace Game
{
	// Token: 0x02000141 RID: 321
	public class EditVoltageLevelDialog : Dialog
	{
		// Token: 0x06000640 RID: 1600 RVA: 0x00024468 File Offset: 0x00022668
		public EditVoltageLevelDialog(int voltageLevel, Action<int> handler)
		{
			XElement node = ContentManager.Get<XElement>("Dialogs/EditVoltageLevelDialog", null);
			base.LoadContents(this, node);
			this.m_okButton = this.Children.Find<ButtonWidget>("EditVoltageLevelDialog.OK", true);
			this.m_cancelButton = this.Children.Find<ButtonWidget>("EditVoltageLevelDialog.Cancel", true);
			this.m_voltageSlider = this.Children.Find<SliderWidget>("EditVoltageLevelDialog.VoltageSlider", true);
			this.m_handler = handler;
			this.m_voltageLevel = voltageLevel;
			this.UpdateControls();
		}

		// Token: 0x06000641 RID: 1601 RVA: 0x000244E8 File Offset: 0x000226E8
		public override void Update()
		{
			if (this.m_voltageSlider.IsSliding)
			{
				this.m_voltageLevel = (int)this.m_voltageSlider.Value;
			}
			if (this.m_okButton.IsClicked)
			{
				this.Dismiss(new int?(this.m_voltageLevel));
			}
			if (base.Input.Cancel || this.m_cancelButton.IsClicked)
			{
				this.Dismiss(null);
			}
			this.UpdateControls();
		}

		// Token: 0x06000642 RID: 1602 RVA: 0x00024564 File Offset: 0x00022764
		public void UpdateControls()
		{
			this.m_voltageSlider.Text = string.Format("{0:0.0}V ({1})", new object[]
			{
				1.5f * (float)this.m_voltageLevel / 15f,
				(this.m_voltageLevel < 8) ? LanguageControl.Get("EditBatteryDialog", 1) : LanguageControl.Get("EditBatteryDialog", 2)
			});
			this.m_voltageSlider.Value = (float)this.m_voltageLevel;
		}

		// Token: 0x06000643 RID: 1603 RVA: 0x000245DD File Offset: 0x000227DD
		public void Dismiss(int? result)
		{
			DialogsManager.HideDialog(this);
			if (this.m_handler != null && result != null)
			{
				this.m_handler(result.Value);
			}
		}

		// Token: 0x040002E9 RID: 745
		public Action<int> m_handler;

		// Token: 0x040002EA RID: 746
		public ButtonWidget m_okButton;

		// Token: 0x040002EB RID: 747
		public ButtonWidget m_cancelButton;

		// Token: 0x040002EC RID: 748
		public SliderWidget m_voltageSlider;

		// Token: 0x040002ED RID: 749
		public int m_voltageLevel;
	}
}
