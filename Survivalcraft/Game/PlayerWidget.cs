using System;
using System.Xml.Linq;
using Engine;
using Game.NetWork;

namespace Game
{
	// Token: 0x020003F2 RID: 1010
	public class PlayerWidget : CanvasWidget
	{
		// Token: 0x06002226 RID: 8742 RVA: 0x00134014 File Offset: 0x00132214
		public PlayerWidget(PlayerData playerData, CharacterSkinsCache characterSkinsCache)
		{
			XElement node = ContentManager.Get<XElement>("Widgets/PlayerWidget", null);
			base.LoadContents(this, node);
			this.m_playerModel = this.Children.Find<PlayerModelWidget>("PlayerModel", true);
			this.m_nameLabel = this.Children.Find<LabelWidget>("Name", true);
			this.m_detailsLabel = this.Children.Find<LabelWidget>("Details", true);
			this.m_editButton = this.Children.Find<ButtonWidget>("EditButton", true);
			this.m_playerModel.CharacterSkinsCache = characterSkinsCache;
			this.m_playerData = playerData;
			if (CommonLib.WorkType == WorkType.Client)
			{
				this.m_editButton.IsEnabled = this.m_playerData.IsMainPlayer;
			}
		}

		// Token: 0x06002227 RID: 8743 RVA: 0x001340C8 File Offset: 0x001322C8
		public override void Update()
		{
			SubsystemGameInfo subsystemGameInfo = this.m_playerData.SubsystemPlayers.Project.FindSubsystem<SubsystemGameInfo>(true);
			this.m_playerModel.PlayerClass = this.m_playerData.PlayerClass;
			this.m_playerModel.CharacterSkinName = this.m_playerData.CharacterSkinName;
			this.m_nameLabel.Text = this.m_playerData.Name;
			this.m_detailsLabel.Text = string.Format("{0}已在游戏生存{1:N1}天", this.m_playerData.Name, (subsystemGameInfo.TotalElapsedGameTime - this.m_playerData.LastSpawnTime) / 1200.0);
			if (this.m_playerData.IsMainPlayer)
			{
				this.m_nameLabel.Color = Color.Green;
				this.m_detailsLabel.Color = Color.Green;
			}
			if (this.m_editButton.IsClicked)
			{
				if (CommonLib.WorkType == WorkType.Local && !this.m_playerData.IsMainPlayer)
				{
					DialogsManager.ShowDialog(this, new MessageDialog("提示", "只能对自己进行操作", "确定", "取消", delegate(MessageDialogButton a)
					{
						DialogsManager.HideAllDialogs();
					}));
					return;
				}
				ScreensManager.SwitchScreen("Player", new object[]
				{
					PlayerScreen.Mode.Edit,
					this.m_playerData
				});
			}
		}

		// Token: 0x040017B0 RID: 6064
		public PlayerData m_playerData;

		// Token: 0x040017B1 RID: 6065
		public PlayerModelWidget m_playerModel;

		// Token: 0x040017B2 RID: 6066
		public LabelWidget m_nameLabel;

		// Token: 0x040017B3 RID: 6067
		public LabelWidget m_detailsLabel;

		// Token: 0x040017B4 RID: 6068
		public ButtonWidget m_editButton;

		// Token: 0x040017B5 RID: 6069
		public static string fName = "PlayerWidget";
	}
}
