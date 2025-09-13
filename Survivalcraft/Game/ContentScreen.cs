using System;
using System.Collections.Generic;
using System.Xml.Linq;

namespace Game
{
	// Token: 0x0200018A RID: 394
	public class ContentScreen : Screen
	{
		// Token: 0x060009E3 RID: 2531 RVA: 0x0006604C File Offset: 0x0006424C
		public ContentScreen()
		{
			XElement node = ContentManager.Get<XElement>("Screens/ContentScreen", null);
			base.LoadContents(this, node);
			this.m_externalContentButton = this.Children.Find<ButtonWidget>("External", true);
			this.m_communityContentButton = this.Children.Find<ButtonWidget>("Community", true);
			this.m_linkButton = this.Children.Find<ButtonWidget>("Link", true);
			this.m_manageButton = this.Children.Find<BevelledButtonWidget>("Manage", true);
		}

		// Token: 0x060009E4 RID: 2532 RVA: 0x000660CF File Offset: 0x000642CF
		public override void Enter(object[] parameters)
		{
			base.Enter(parameters);
			CommunityContentManager.IsAdmin(new CancellableProgress(), delegate(bool isAdmin)
			{
				this.m_isAdmin = isAdmin;
			}, delegate(Exception e)
			{
			});
		}

		// Token: 0x060009E5 RID: 2533 RVA: 0x00066110 File Offset: 0x00064310
		public void OpenManageSelectDialog()
		{
			List<string> list = new List<string>
			{
				LanguageControl.Get(ContentScreen.fName, 1),
				LanguageControl.Get(ContentScreen.fName, 2)
			};
			if (this.m_isAdmin)
			{
				list.Add("用户管理");
			}
			DialogsManager.ShowDialog(null, new ListSelectionDialog(null, list, 70f, (object item) => (string)item, delegate(object item)
			{
				string selectionResult = (string)item;
				if (selectionResult == LanguageControl.Get(ContentScreen.fName, 1))
				{
					ScreensManager.SwitchScreen("ModsManageContent", Array.Empty<object>());
					return;
				}
				if (selectionResult == LanguageControl.Get(ContentScreen.fName, 2))
				{
					ScreensManager.SwitchScreen("ManageContent", Array.Empty<object>());
					return;
				}
				ScreensManager.SwitchScreen("ManageUser", Array.Empty<object>());
			}));
		}

		// Token: 0x060009E6 RID: 2534 RVA: 0x000661A8 File Offset: 0x000643A8
		public override void Update()
		{
			this.m_communityContentButton.IsEnabled = (SettingsManager.CommunityContentMode > CommunityContentMode.Disabled);
			if (this.m_externalContentButton.IsClicked)
			{
				ScreensManager.SwitchScreen("ExternalContent", Array.Empty<object>());
			}
			if (this.m_communityContentButton.IsClicked)
			{
				ScreensManager.SwitchScreen("CommunityContent", Array.Empty<object>());
			}
			if (this.m_linkButton.IsClicked)
			{
				DialogsManager.ShowDialog(null, new DownloadContentFromLinkDialog());
			}
			if (this.m_manageButton.IsClicked)
			{
				this.OpenManageSelectDialog();
			}
			if (base.Input.Back || base.Input.Cancel || this.Children.Find<ButtonWidget>("TopBar.Back", true).IsClicked)
			{
				ScreensManager.SwitchScreen("MainMenu", Array.Empty<object>());
			}
		}

		// Token: 0x040005F2 RID: 1522
		public static string fName = "ContentScreen";

		// Token: 0x040005F3 RID: 1523
		public ButtonWidget m_externalContentButton;

		// Token: 0x040005F4 RID: 1524
		public ButtonWidget m_communityContentButton;

		// Token: 0x040005F5 RID: 1525
		public ButtonWidget m_linkButton;

		// Token: 0x040005F6 RID: 1526
		public ButtonWidget m_manageButton;

		// Token: 0x040005F7 RID: 1527
		public bool m_isAdmin;
	}
}
