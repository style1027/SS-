using System;
using System.Xml.Linq;

namespace Game
{
	// Token: 0x020002B3 RID: 691
	public class EditPistonDialog : Dialog
	{
		// Token: 0x06001861 RID: 6241 RVA: 0x000E3F74 File Offset: 0x000E2174
		public EditPistonDialog(int data, Action<int> handler)
		{
			XElement node = ContentManager.Get<XElement>("Dialogs/EditPistonDialog", null);
			base.LoadContents(this, node);
			this.m_title = this.Children.Find<LabelWidget>("EditPistonDialog.Title", true);
			this.m_slider1 = this.Children.Find<SliderWidget>("EditPistonDialog.Slider1", true);
			this.m_panel2 = this.Children.Find<ContainerWidget>("EditPistonDialog.Panel2", true);
			this.m_slider2 = this.Children.Find<SliderWidget>("EditPistonDialog.Slider2", true);
			this.m_slider3 = this.Children.Find<SliderWidget>("EditPistonDialog.Slider3", true);
			this.m_okButton = this.Children.Find<ButtonWidget>("EditPistonDialog.OK", true);
			this.m_cancelButton = this.Children.Find<ButtonWidget>("EditPistonDialog.Cancel", true);
			this.m_handler = handler;
			this.m_data = data;
			this.m_mode = PistonBlock.GetMode(data);
			this.m_maxExtension = PistonBlock.GetMaxExtension(data);
			this.m_pullCount = PistonBlock.GetPullCount(data);
			this.m_speed = PistonBlock.GetSpeed(data);
			this.m_title.Text = "Edit " + BlocksManager.Blocks[237].GetDisplayName(null, Terrain.MakeBlockValue(237, 0, data));
			this.m_slider1.Granularity = 1f;
			this.m_slider1.MinValue = 1f;
			this.m_slider1.MaxValue = 8f;
			this.m_slider2.Granularity = 1f;
			this.m_slider2.MinValue = 1f;
			this.m_slider2.MaxValue = 8f;
			this.m_slider3.Granularity = 1f;
			this.m_slider3.MinValue = 0f;
			this.m_slider3.MaxValue = 3f;
			this.m_panel2.IsVisible = (this.m_mode > PistonMode.Pushing);
			this.UpdateControls();
		}

		// Token: 0x06001862 RID: 6242 RVA: 0x000E4158 File Offset: 0x000E2358
		public override void Update()
		{
			if (this.m_slider1.IsSliding)
			{
				this.m_maxExtension = (int)this.m_slider1.Value - 1;
			}
			if (this.m_slider2.IsSliding)
			{
				this.m_pullCount = (int)this.m_slider2.Value - 1;
			}
			if (this.m_slider3.IsSliding)
			{
				this.m_speed = (int)this.m_slider3.Value;
			}
			if (this.m_okButton.IsClicked)
			{
				int value = PistonBlock.SetMaxExtension(PistonBlock.SetPullCount(PistonBlock.SetSpeed(this.m_data, this.m_speed), this.m_pullCount), this.m_maxExtension);
				this.Dismiss(new int?(value));
			}
			if (base.Input.Cancel || this.m_cancelButton.IsClicked)
			{
				this.Dismiss(null);
			}
			this.UpdateControls();
		}

		// Token: 0x06001863 RID: 6243 RVA: 0x000E4238 File Offset: 0x000E2438
		public void UpdateControls()
		{
			this.m_slider1.Value = (float)(this.m_maxExtension + 1);
			this.m_slider1.Text = string.Format("{0} blocks", this.m_maxExtension + 1);
			this.m_slider2.Value = (float)(this.m_pullCount + 1);
			this.m_slider2.Text = string.Format("{0} blocks", this.m_pullCount + 1);
			this.m_slider3.Value = (float)this.m_speed;
			this.m_slider3.Text = EditPistonDialog.m_speedNames[this.m_speed];
		}

		// Token: 0x06001864 RID: 6244 RVA: 0x000E42DA File Offset: 0x000E24DA
		public void Dismiss(int? result)
		{
			DialogsManager.HideDialog(this);
			if (this.m_handler != null && result != null)
			{
				this.m_handler(result.Value);
			}
		}

		// Token: 0x04001054 RID: 4180
		public LabelWidget m_title;

		// Token: 0x04001055 RID: 4181
		public SliderWidget m_slider1;

		// Token: 0x04001056 RID: 4182
		public SliderWidget m_slider2;

		// Token: 0x04001057 RID: 4183
		public ContainerWidget m_panel2;

		// Token: 0x04001058 RID: 4184
		public SliderWidget m_slider3;

		// Token: 0x04001059 RID: 4185
		public ButtonWidget m_okButton;

		// Token: 0x0400105A RID: 4186
		public ButtonWidget m_cancelButton;

		// Token: 0x0400105B RID: 4187
		public Action<int> m_handler;

		// Token: 0x0400105C RID: 4188
		public int m_data;

		// Token: 0x0400105D RID: 4189
		public PistonMode m_mode;

		// Token: 0x0400105E RID: 4190
		public int m_maxExtension;

		// Token: 0x0400105F RID: 4191
		public int m_pullCount;

		// Token: 0x04001060 RID: 4192
		public int m_speed;

		// Token: 0x04001061 RID: 4193
		public static string[] m_speedNames = new string[]
		{
			"Fast",
			"Medium",
			"Slow",
			"Very Slow"
		};
	}
}
