using System;
using System.Xml.Linq;

namespace Game
{
	// Token: 0x020002AF RID: 687
	public class EditBatteryDialog : Dialog
	{
		// Token: 0x06001850 RID: 6224 RVA: 0x000E2D60 File Offset: 0x000E0F60
		public EditBatteryDialog(int voltageLevel, Action<int> handler)
		{
			XElement node = ContentManager.Get<XElement>("Dialogs/EditBatteryDialog", null);
			base.LoadContents(this, node);
			this.m_okButton = this.Children.Find<ButtonWidget>("EditBatteryDialog.OK", true);
			this.m_cancelButton = this.Children.Find<ButtonWidget>("EditBatteryDialog.Cancel", true);
			this.m_voltageSlider = this.Children.Find<SliderWidget>("EditBatteryDialog.VoltageSlider", true);
			this.m_handler = handler;
			this.m_voltageLevel = voltageLevel;
			this.UpdateControls();
		}

		// Token: 0x06001851 RID: 6225 RVA: 0x000E2DE0 File Offset: 0x000E0FE0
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

		// Token: 0x06001852 RID: 6226 RVA: 0x000E2E5C File Offset: 0x000E105C
		public void UpdateControls()
		{
			this.m_voltageSlider.Text = string.Format("{0:0.0}V ({1})", 1.5f * (float)this.m_voltageLevel / 15f, (this.m_voltageLevel < 8) ? "Low" : "High");
			this.m_voltageSlider.Value = (float)this.m_voltageLevel;
		}

		// Token: 0x06001853 RID: 6227 RVA: 0x000E2EBD File Offset: 0x000E10BD
		public void Dismiss(int? result)
		{
			DialogsManager.HideDialog(this);
			if (this.m_handler != null && result != null)
			{
				this.m_handler(result.Value);
			}
		}

		// Token: 0x04001033 RID: 4147
		public Action<int> m_handler;

		// Token: 0x04001034 RID: 4148
		public ButtonWidget m_okButton;

		// Token: 0x04001035 RID: 4149
		public ButtonWidget m_cancelButton;

		// Token: 0x04001036 RID: 4150
		public SliderWidget m_voltageSlider;

		// Token: 0x04001037 RID: 4151
		public int m_voltageLevel;
	}
}
