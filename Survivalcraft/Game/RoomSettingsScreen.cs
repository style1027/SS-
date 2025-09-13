using System;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using System.Xml.Linq;
using Engine;
using Game.NetWork;

namespace Game
{
	// Token: 0x0200016E RID: 366
	public class RoomSettingsScreen : Screen
	{
		// Token: 0x060007DE RID: 2014 RVA: 0x0002F27C File Offset: 0x0002D47C
		public RoomSettingsScreen()
		{
			XElement node = ContentManager.Get<XElement>("Screens/RoomSettingsScreen", null);
			base.LoadContents(this, node);
			this.m_worldNameLabel = this.Children.Find<LabelWidget>("WorldName", true);
			this.m_roomPasswordTextBox = this.Children.Find<TextBoxWidget>("RoomPassword", true);
			this.m_relayServerButton = this.Children.Find<BevelledButtonWidget>("RelayServer", true);
			this.m_publicFindButton = this.Children.Find<BevelledButtonWidget>("PublicFind", true);
			this.m_serverSettingsButton = this.Children.Find<BevelledButtonWidget>("ServerSettings", true);
			this.m_worldSettingsButton = this.Children.Find<BevelledButtonWidget>("WorldSettings", true);
			this.m_createRoomButton = this.Children.Find<BevelledButtonWidget>("CreateRoom", true);
			this.m_backButton = this.Children.Find<BevelledButtonWidget>("TopBar.Back", true);
			this.m_errorLabel = this.Children.Find<LabelWidget>("Error", true);
			this.m_descriptionLabel = this.Children.Find<LabelWidget>("Description", true);
			this.InitializeFrpControls();
			this.UpdateUI();
		}

		// Token: 0x060007DF RID: 2015 RVA: 0x0002F3F4 File Offset: 0x0002D5F4
		public void Initialize(WorldInfo worldInfo)
		{
			this.m_worldInfo = worldInfo;
			this.m_worldNameLabel.Text = worldInfo.WorldSettings.Name;
			this.m_descriptionLabel.Text = "为世界 \"" + worldInfo.WorldSettings.Name + "\" 配置房间设置";
			this.UpdateUI();
		}

		// Token: 0x060007E0 RID: 2016 RVA: 0x0002F44C File Offset: 0x0002D64C
		public override void Update()
		{
			if (this.m_relayServerButton.IsClicked)
			{
				this.OnRelayServerClicked();
			}
			if (this.m_publicFindButton.IsClicked)
			{
				this.OnPublicFindClicked();
			}
			if (this.m_serverSettingsButton.IsClicked)
			{
				this.OnServerSettingsClicked();
			}
			if (this.m_worldSettingsButton.IsClicked)
			{
				this.OnWorldSettingsClicked();
			}
			if (this.m_createRoomButton.IsClicked)
			{
				this.OnCreateRoomClicked();
			}
			BevelledButtonWidget frpNodeButton = this.m_frpNodeButton;
			if (frpNodeButton != null && frpNodeButton.IsClicked)
			{
				this.OnFrpNodeClicked();
			}
			if (this.m_backButton.IsClicked || base.Input.Back || base.Input.Cancel)
			{
				this.OnBackClicked();
			}
		}

		// Token: 0x060007E1 RID: 2017 RVA: 0x0002F500 File Offset: 0x0002D700
		private void UpdateUI()
		{
			this.m_relayServerButton.Text = this.m_selectedRelayServer;
			this.m_publicFindButton.Text = (this.m_isPublic ? "是" : "否");
			if (this.m_frpNodeButton != null)
			{
				ButtonWidget frpNodeButton = this.m_frpNodeButton;
				FrpNode selectedFrpNode = this.m_selectedFrpNode;
				frpNodeButton.Text = (((selectedFrpNode != null) ? selectedFrpNode.Name : null) ?? "选择FRP节点");
			}
			this.m_errorLabel.Text = string.Empty;
		}

		// Token: 0x060007E2 RID: 2018 RVA: 0x0002F57C File Offset: 0x0002D77C
		private void InitializeFrpControls()
		{
			try
			{
				this.m_frpNodeButton = this.Children.Find<BevelledButtonWidget>("FrpNode", false);
				Task.Run(delegate()
				{
					RoomSettingsScreen.<<InitializeFrpControls>b__20_0>d <<InitializeFrpControls>b__20_0>d;
					<<InitializeFrpControls>b__20_0>d.<>t__builder = AsyncTaskMethodBuilder.Create();
					<<InitializeFrpControls>b__20_0>d.<>4__this = this;
					<<InitializeFrpControls>b__20_0>d.<>1__state = -1;
					<<InitializeFrpControls>b__20_0>d.<>t__builder.Start<RoomSettingsScreen.<<InitializeFrpControls>b__20_0>d>(ref <<InitializeFrpControls>b__20_0>d);
					return <<InitializeFrpControls>b__20_0>d.<>t__builder.Task;
				});
			}
			catch (Exception ex)
			{
				Log.Warning("初始化FRP控件失败: " + ex.Message);
			}
		}

		// Token: 0x060007E3 RID: 2019 RVA: 0x0002F5DC File Offset: 0x0002D7DC
		private void OnFrpNodeClicked()
		{
			FrpNode[] availableNodes = FrpNodes.GetAvailableNodes();
			if (availableNodes.Length == 0)
			{
				DialogsManager.ShowDialog(null, new MessageDialog("无可用节点", "当前没有可用的FRP节点，请检查网络连接。", "确定", null, null));
				return;
			}
			string[] nodeNames = (from n in availableNodes
			select n.ToString()).ToArray<string>();
			DialogsManager.ShowDialog(null, new ListSelectionDialog("选择FRP节点", nodeNames, 70f, (object item) => (string)item, delegate(object item)
			{
				string selectedName = (string)item;
				this.m_selectedFrpNode = availableNodes.FirstOrDefault((FrpNode n) => n.ToString() == selectedName);
				this.UpdateUI();
			}));
		}

		// Token: 0x060007E4 RID: 2020 RVA: 0x0002F698 File Offset: 0x0002D898
		private void OnRelayServerClicked()
		{
			DialogsManager.ShowDialog(null, new ListSelectionDialog("选择中转服务器", this.m_relayServerOptions, 70f, (object item) => (string)item, delegate(object item)
			{
				this.m_selectedRelayServer = (string)item;
				this.UpdateUI();
			}));
		}

		// Token: 0x060007E5 RID: 2021 RVA: 0x0002F6EB File Offset: 0x0002D8EB
		private void OnPublicFindClicked()
		{
			this.m_isPublic = !this.m_isPublic;
			this.UpdateUI();
		}

		// Token: 0x060007E6 RID: 2022 RVA: 0x0002F702 File Offset: 0x0002D902
		private void OnServerSettingsClicked()
		{
			if (this.m_worldInfo != null)
			{
				ScreensManager.SwitchScreen("ServerConfig", new object[]
				{
					this.m_worldInfo.DirectoryName,
					this.m_worldInfo.WorldSettings
				});
			}
		}

		// Token: 0x060007E7 RID: 2023 RVA: 0x0002F738 File Offset: 0x0002D938
		private void OnWorldSettingsClicked()
		{
			if (this.m_worldInfo != null)
			{
				try
				{
					ScreensManager.SwitchScreen("WorldOptions", new object[]
					{
						this.m_worldInfo.WorldSettings,
						true
					});
				}
				catch (Exception ex)
				{
					Log.Error("打开世界设置失败: " + ex.Message);
					DialogsManager.ShowDialog(null, new MessageDialog("错误", "无法打开世界设置：" + ex.Message, "确定", null, null));
				}
			}
		}

		// Token: 0x060007E8 RID: 2024 RVA: 0x0002F7C8 File Offset: 0x0002D9C8
		private void OnCreateRoomClicked()
		{
			RoomSettingsScreen.<OnCreateRoomClicked>d__26 <OnCreateRoomClicked>d__;
			<OnCreateRoomClicked>d__.<>t__builder = AsyncVoidMethodBuilder.Create();
			<OnCreateRoomClicked>d__.<>4__this = this;
			<OnCreateRoomClicked>d__.<>1__state = -1;
			<OnCreateRoomClicked>d__.<>t__builder.Start<RoomSettingsScreen.<OnCreateRoomClicked>d__26>(ref <OnCreateRoomClicked>d__);
		}

		// Token: 0x060007E9 RID: 2025 RVA: 0x0002F7FF File Offset: 0x0002D9FF
		private string GetConnectionMethodText(ConnectionMethod method)
		{
			switch (method)
			{
			case ConnectionMethod.Direct:
				return "直连";
			case ConnectionMethod.FRP:
				return "FRP穿透";
			case ConnectionMethod.Relay:
				return "服务器中继";
			default:
				return "未知";
			}
		}

		// Token: 0x060007EA RID: 2026 RVA: 0x0002F82C File Offset: 0x0002DA2C
		private void OnBackClicked()
		{
			ScreensManager.SwitchScreen("NewNetPlay", Array.Empty<object>());
		}

		// Token: 0x0400039B RID: 923
		private LabelWidget m_worldNameLabel;

		// Token: 0x0400039C RID: 924
		private TextBoxWidget m_roomPasswordTextBox;

		// Token: 0x0400039D RID: 925
		private BevelledButtonWidget m_relayServerButton;

		// Token: 0x0400039E RID: 926
		private BevelledButtonWidget m_publicFindButton;

		// Token: 0x0400039F RID: 927
		private BevelledButtonWidget m_serverSettingsButton;

		// Token: 0x040003A0 RID: 928
		private BevelledButtonWidget m_worldSettingsButton;

		// Token: 0x040003A1 RID: 929
		private BevelledButtonWidget m_createRoomButton;

		// Token: 0x040003A2 RID: 930
		private BevelledButtonWidget m_backButton;

		// Token: 0x040003A3 RID: 931
		private LabelWidget m_errorLabel;

		// Token: 0x040003A4 RID: 932
		private LabelWidget m_descriptionLabel;

		// Token: 0x040003A5 RID: 933
		private WorldInfo m_worldInfo;

		// Token: 0x040003A6 RID: 934
		private string m_selectedRelayServer = "自动选择";

		// Token: 0x040003A7 RID: 935
		private bool m_isPublic = true;

		// Token: 0x040003A8 RID: 936
		private BevelledButtonWidget m_frpNodeButton;

		// Token: 0x040003A9 RID: 937
		private FrpNode m_selectedFrpNode;

		// Token: 0x040003AA RID: 938
		private readonly string[] m_relayServerOptions = new string[]
		{
			"自动选择",
			"北京服务器",
			"上海服务器",
			"广州服务器",
			"香港服务器",
			"美国西部",
			"美国东部",
			"欧洲服务器"
		};
	}
}
