using System;

namespace Game
{
	// Token: 0x020003CB RID: 971
	public class ClickableWidget : Widget
	{
		// Token: 0x14000023 RID: 35
		// (add) Token: 0x06002068 RID: 8296 RVA: 0x00124840 File Offset: 0x00122A40
		// (remove) Token: 0x06002069 RID: 8297 RVA: 0x00124878 File Offset: 0x00122A78
		public event Action ClickAction;

		// Token: 0x170004B3 RID: 1203
		// (get) Token: 0x0600206A RID: 8298 RVA: 0x001248AD File Offset: 0x00122AAD
		// (set) Token: 0x0600206B RID: 8299 RVA: 0x001248B5 File Offset: 0x00122AB5
		public string SoundName { get; set; }

		// Token: 0x170004B4 RID: 1204
		// (get) Token: 0x0600206C RID: 8300 RVA: 0x001248BE File Offset: 0x00122ABE
		// (set) Token: 0x0600206D RID: 8301 RVA: 0x001248C6 File Offset: 0x00122AC6
		public bool IsPressed { get; set; }

		// Token: 0x170004B5 RID: 1205
		// (get) Token: 0x0600206E RID: 8302 RVA: 0x001248CF File Offset: 0x00122ACF
		// (set) Token: 0x0600206F RID: 8303 RVA: 0x001248D7 File Offset: 0x00122AD7
		public bool IsClicked { get; set; }

		// Token: 0x170004B6 RID: 1206
		// (get) Token: 0x06002070 RID: 8304 RVA: 0x001248E0 File Offset: 0x00122AE0
		// (set) Token: 0x06002071 RID: 8305 RVA: 0x001248E8 File Offset: 0x00122AE8
		public bool IsTapped { get; set; }

		// Token: 0x170004B7 RID: 1207
		// (get) Token: 0x06002072 RID: 8306 RVA: 0x001248F1 File Offset: 0x00122AF1
		// (set) Token: 0x06002073 RID: 8307 RVA: 0x001248F9 File Offset: 0x00122AF9
		public bool IsChecked { get; set; }

		// Token: 0x170004B8 RID: 1208
		// (get) Token: 0x06002074 RID: 8308 RVA: 0x00124902 File Offset: 0x00122B02
		// (set) Token: 0x06002075 RID: 8309 RVA: 0x0012490A File Offset: 0x00122B0A
		public bool IsAutoCheckingEnabled { get; set; }

		// Token: 0x06002076 RID: 8310 RVA: 0x00124913 File Offset: 0x00122B13
		public override void UpdateCeases()
		{
			base.UpdateCeases();
			this.IsPressed = false;
			this.IsClicked = false;
			this.IsTapped = false;
		}

		// Token: 0x06002077 RID: 8311 RVA: 0x00124930 File Offset: 0x00122B30
		public override void Update()
		{
			WidgetInput input = base.Input;
			this.IsPressed = false;
			this.IsTapped = false;
			this.IsClicked = false;
			if (input.Press != null && base.HitTestGlobal(input.Press.Value, null) == this)
			{
				this.IsPressed = true;
			}
			if (input.Tap != null && base.HitTestGlobal(input.Tap.Value, null) == this)
			{
				this.IsTapped = true;
			}
			if (input.Click != null && base.HitTestGlobal(input.Click.Value.Start, null) == this && base.HitTestGlobal(input.Click.Value.End, null) == this)
			{
				this.IsClicked = true;
				Action onClick = this.OnClick;
				if (onClick != null)
				{
					onClick();
				}
				if (this.IsAutoCheckingEnabled)
				{
					this.IsChecked = !this.IsChecked;
				}
				if (!string.IsNullOrEmpty(this.SoundName))
				{
					AudioManager.PlaySound(this.SoundName, 1f, 0f, 0f);
				}
			}
		}

		// Token: 0x04001678 RID: 5752
		public Action OnClick;
	}
}
