using System;
using System.Xml.Linq;
using Engine.Input;

namespace Game
{
	// Token: 0x020002DC RID: 732
	public class GamepadHelpDialog : Dialog
	{
		// Token: 0x06001962 RID: 6498 RVA: 0x000EE0B8 File Offset: 0x000EC2B8
		public GamepadHelpDialog()
		{
			XElement node = ContentManager.Get<XElement>("Dialogs/GamepadHelpDialog", null);
			base.LoadContents(this, node);
			this.m_okButton = this.Children.Find<ButtonWidget>("OkButton", true);
			this.m_helpButton = this.Children.Find<ButtonWidget>("HelpButton", true);
		}

		// Token: 0x06001963 RID: 6499 RVA: 0x000EE110 File Offset: 0x000EC310
		public override void Update()
		{
			this.m_helpButton.IsVisible = !(ScreensManager.CurrentScreen is HelpScreen);
			if (this.m_okButton.IsClicked || base.Input.Cancel || base.Input.IsPadButtonDownOnce(GamePadButton.Start))
			{
				DialogsManager.HideDialog(this);
			}
			if (this.m_helpButton.IsClicked)
			{
				DialogsManager.HideDialog(this);
				ScreensManager.SwitchScreen("Help", Array.Empty<object>());
			}
		}

		// Token: 0x0400112F RID: 4399
		public ButtonWidget m_okButton;

		// Token: 0x04001130 RID: 4400
		public ButtonWidget m_helpButton;
	}
}
