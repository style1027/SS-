using System;
using System.Xml.Linq;
using Engine.Input;

namespace Game
{
	// Token: 0x020002F3 RID: 755
	public class KeyboardHelpDialog : Dialog
	{
		// Token: 0x060019C1 RID: 6593 RVA: 0x000EEDF0 File Offset: 0x000ECFF0
		public KeyboardHelpDialog()
		{
			XElement node = ContentManager.Get<XElement>("Dialogs/KeyboardHelpDialog", null);
			base.LoadContents(this, node);
			this.m_okButton = this.Children.Find<ButtonWidget>("OkButton", true);
			this.m_helpButton = this.Children.Find<ButtonWidget>("HelpButton", true);
		}

		// Token: 0x060019C2 RID: 6594 RVA: 0x000EEE48 File Offset: 0x000ED048
		public override void Update()
		{
			this.m_helpButton.IsVisible = !(ScreensManager.CurrentScreen is HelpScreen);
			if (this.m_okButton.IsClicked || base.Input.Cancel || base.Input.IsKeyDownOnce(Key.H))
			{
				DialogsManager.HideDialog(this);
			}
			if (this.m_helpButton.IsClicked)
			{
				DialogsManager.HideDialog(this);
				ScreensManager.SwitchScreen("Help", Array.Empty<object>());
			}
		}

		// Token: 0x04001159 RID: 4441
		public ButtonWidget m_okButton;

		// Token: 0x0400115A RID: 4442
		public ButtonWidget m_helpButton;
	}
}
