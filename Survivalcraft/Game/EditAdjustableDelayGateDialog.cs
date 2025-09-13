using System;
using System.Xml.Linq;
using Engine;

namespace Game
{
	// Token: 0x020002AE RID: 686
	public class EditAdjustableDelayGateDialog : Dialog
	{
		// Token: 0x0600184C RID: 6220 RVA: 0x000E2B10 File Offset: 0x000E0D10
		public EditAdjustableDelayGateDialog(int delay, Action<int> handler)
		{
			XElement node = ContentManager.Get<XElement>("Dialogs/EditAdjustableDelayGateDialog", null);
			base.LoadContents(this, node);
			this.m_delaySlider = this.Children.Find<SliderWidget>("EditAdjustableDelayGateDialog.DelaySlider", true);
			this.m_plusButton = this.Children.Find<ButtonWidget>("EditAdjustableDelayGateDialog.PlusButton", true);
			this.m_minusButton = this.Children.Find<ButtonWidget>("EditAdjustableDelayGateDialog.MinusButton", true);
			this.m_delayLabel = this.Children.Find<LabelWidget>("EditAdjustableDelayGateDialog.Label", true);
			this.m_okButton = this.Children.Find<ButtonWidget>("EditAdjustableDelayGateDialog.OK", true);
			this.m_cancelButton = this.Children.Find<ButtonWidget>("EditAdjustableDelayGateDialog.Cancel", true);
			this.m_handler = handler;
			this.m_delay = delay;
			this.UpdateControls();
		}

		// Token: 0x0600184D RID: 6221 RVA: 0x000E2BD8 File Offset: 0x000E0DD8
		public override void Update()
		{
			if (this.m_delaySlider.IsSliding)
			{
				this.m_delay = (int)this.m_delaySlider.Value;
			}
			if (this.m_minusButton.IsClicked)
			{
				this.m_delay = MathUtils.Max(this.m_delay - 1, (int)this.m_delaySlider.MinValue);
			}
			if (this.m_plusButton.IsClicked)
			{
				this.m_delay = MathUtils.Min(this.m_delay + 1, (int)this.m_delaySlider.MaxValue);
			}
			if (this.m_okButton.IsClicked)
			{
				this.Dismiss(new int?(this.m_delay));
			}
			if (base.Input.Cancel || this.m_cancelButton.IsClicked)
			{
				this.Dismiss(null);
			}
			this.UpdateControls();
		}

		// Token: 0x0600184E RID: 6222 RVA: 0x000E2CAC File Offset: 0x000E0EAC
		public void UpdateControls()
		{
			this.m_delaySlider.Value = (float)this.m_delay;
			this.m_minusButton.IsEnabled = ((float)this.m_delay > this.m_delaySlider.MinValue);
			this.m_plusButton.IsEnabled = ((float)this.m_delay < this.m_delaySlider.MaxValue);
			this.m_delayLabel.Text = string.Format("{0:0.00} seconds", (float)(this.m_delay + 1) * 0.01f);
		}

		// Token: 0x0600184F RID: 6223 RVA: 0x000E2D32 File Offset: 0x000E0F32
		public void Dismiss(int? result)
		{
			DialogsManager.HideDialog(this);
			if (this.m_handler != null && result != null)
			{
				this.m_handler(result.Value);
			}
		}

		// Token: 0x0400102B RID: 4139
		public Action<int> m_handler;

		// Token: 0x0400102C RID: 4140
		public SliderWidget m_delaySlider;

		// Token: 0x0400102D RID: 4141
		public ButtonWidget m_plusButton;

		// Token: 0x0400102E RID: 4142
		public ButtonWidget m_minusButton;

		// Token: 0x0400102F RID: 4143
		public LabelWidget m_delayLabel;

		// Token: 0x04001030 RID: 4144
		public ButtonWidget m_okButton;

		// Token: 0x04001031 RID: 4145
		public ButtonWidget m_cancelButton;

		// Token: 0x04001032 RID: 4146
		public int m_delay;
	}
}
