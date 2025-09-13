using System;
using System.Collections.Generic;
using System.Linq;
using System.Xml.Linq;
using Engine;

namespace Game
{
	// Token: 0x0200033B RID: 827
	public class SearchAndAddDialog : Dialog
	{
		// Token: 0x06001B4D RID: 6989 RVA: 0x000FB87C File Offset: 0x000F9A7C
		public SearchAndAddDialog(List<SimpleServer> allServers, Action<string> onAddServer, Action<SimpleServer> onConnectServer)
		{
			this.m_allServers = (allServers ?? new List<SimpleServer>());
			this.m_filteredServers = new List<SimpleServer>();
			this.m_onAddServer = onAddServer;
			this.m_onConnectServer = onConnectServer;
			XElement node = ContentManager.Get<XElement>("Dialogs/SearchAndAddDialog", null);
			base.LoadContents(this, node);
			this.m_searchTextBox = this.Children.Find<TextBoxWidget>("SearchAndAdd.SearchTextBox", true);
			this.m_searchResultsList = this.Children.Find<ListPanelWidget>("SearchAndAdd.ResultsList", true);
			this.m_addServerTextBox = this.Children.Find<TextBoxWidget>("SearchAndAdd.AddServerTextBox", true);
			this.m_searchButton = this.Children.Find<ButtonWidget>("SearchAndAdd.SearchButton", true);
			this.m_addButton = this.Children.Find<ButtonWidget>("SearchAndAdd.AddButton", true);
			this.m_connectButton = this.Children.Find<ButtonWidget>("SearchAndAdd.ConnectButton", true);
			this.m_cancelButton = this.Children.Find<ButtonWidget>("SearchAndAdd.CancelButton", true);
			this.m_searchResultsList.ItemWidgetFactory = new Func<object, Widget>(this.CreateServerWidget);
			ListPanelWidget searchResultsList = this.m_searchResultsList;
			searchResultsList.ItemClicked = (Action<object>)Delegate.Combine(searchResultsList.ItemClicked, new Action<object>(this.OnServerClicked));
			this.ShowAllServers();
			this.m_searchTextBox.HasFocus = true;
		}

		// Token: 0x06001B4E RID: 6990 RVA: 0x000FB9C0 File Offset: 0x000F9BC0
		private void ShowAllServers()
		{
			this.m_filteredServers = new List<SimpleServer>(this.m_allServers);
			this.m_searchResultsList.ClearItems();
			foreach (SimpleServer server in this.m_filteredServers)
			{
				this.m_searchResultsList.AddItem(server);
			}
		}

		// Token: 0x06001B4F RID: 6991 RVA: 0x000FBA34 File Offset: 0x000F9C34
		private void UpdateSearchResults()
		{
			SearchAndAddDialog.<>c__DisplayClass13_0 CS$<>8__locals1 = new SearchAndAddDialog.<>c__DisplayClass13_0();
			SearchAndAddDialog.<>c__DisplayClass13_0 CS$<>8__locals2 = CS$<>8__locals1;
			string text = this.m_searchTextBox.Text;
			CS$<>8__locals2.searchText = (((text != null) ? text.Trim().ToLower() : null) ?? "");
			if (string.IsNullOrEmpty(CS$<>8__locals1.searchText))
			{
				this.m_filteredServers = new List<SimpleServer>(this.m_allServers);
			}
			else
			{
				this.m_filteredServers = (from server in this.m_allServers
				where server.Name.ToLower().Contains(CS$<>8__locals1.searchText) || server.Address.ToLower().Contains(CS$<>8__locals1.searchText)
				select server).ToList<SimpleServer>();
			}
			this.m_searchResultsList.ClearItems();
			foreach (SimpleServer server2 in this.m_filteredServers)
			{
				this.m_searchResultsList.AddItem(server2);
			}
		}

		// Token: 0x06001B50 RID: 6992 RVA: 0x000FBB0C File Offset: 0x000F9D0C
		private Widget CreateServerWidget(object item)
		{
			SimpleServer server = (SimpleServer)item;
			StackPanelWidget stackPanel = new StackPanelWidget
			{
				Direction = LayoutDirection.Horizontal,
				HorizontalAlignment = WidgetAlignment.Stretch,
				VerticalAlignment = WidgetAlignment.Center,
				Margin = new Vector2(5f, 0f)
			};
			string displayName = ServerDisplayHelper.TruncateServerName(server.Name);
			LabelWidget nameLabel = new LabelWidget
			{
				Text = displayName,
				Color = Color.White,
				VerticalAlignment = WidgetAlignment.Center,
				HorizontalAlignment = WidgetAlignment.Near,
				Size = new Vector2(300f, 30f),
				Margin = new Vector2(5f, 0f)
			};
			LabelWidget statusLabel = new LabelWidget
			{
				Text = this.GetServerStatusText(server),
				Color = this.GetServerStatusColor(server),
				VerticalAlignment = WidgetAlignment.Center,
				HorizontalAlignment = WidgetAlignment.Far,
				Size = new Vector2(50f, 0f),
				Margin = new Vector2(5f, 0f)
			};
			stackPanel.Children.Add(nameLabel);
			stackPanel.Children.Add(new CanvasWidget
			{
				Size = new Vector2(float.PositiveInfinity, 0f)
			});
			stackPanel.Children.Add(statusLabel);
			return stackPanel;
		}

		// Token: 0x06001B51 RID: 6993 RVA: 0x000FBC44 File Offset: 0x000F9E44
		private string GetServerStatusText(SimpleServer server)
		{
			switch (server.State)
			{
			case ServerState.Checking:
				return "检查中...";
			case ServerState.Online:
				return "在线";
			case ServerState.Offline:
				return "离线";
			default:
				return "未知";
			}
		}

		// Token: 0x06001B52 RID: 6994 RVA: 0x000FBC88 File Offset: 0x000F9E88
		private Color GetServerStatusColor(SimpleServer server)
		{
			switch (server.State)
			{
			case ServerState.Checking:
				return Color.Yellow;
			case ServerState.Online:
				return Color.Green;
			case ServerState.Offline:
				return Color.Red;
			default:
				return Color.Gray;
			}
		}

		// Token: 0x06001B53 RID: 6995 RVA: 0x000FBCCC File Offset: 0x000F9ECC
		private void OnServerClicked(object item)
		{
			SimpleServer server = (SimpleServer)item;
			if (server != null)
			{
				this.m_connectButton.IsEnabled = (server.State == ServerState.Online);
				return;
			}
			this.m_connectButton.IsEnabled = false;
		}

		// Token: 0x06001B54 RID: 6996 RVA: 0x000FBD04 File Offset: 0x000F9F04
		public override void Update()
		{
			if (this.m_cancelButton.IsClicked || base.Input.Cancel)
			{
				DialogsManager.HideDialog(this);
				return;
			}
			if (this.m_searchButton.IsClicked)
			{
				this.OnSearchButtonClicked();
				return;
			}
			if (this.m_addButton.IsClicked)
			{
				this.OnAddButtonClicked();
				return;
			}
			if (this.m_connectButton.IsClicked)
			{
				this.OnConnectButtonClicked();
			}
		}

		// Token: 0x06001B55 RID: 6997 RVA: 0x000FBD6D File Offset: 0x000F9F6D
		private void OnSearchButtonClicked()
		{
			this.UpdateSearchResults();
		}

		// Token: 0x06001B56 RID: 6998 RVA: 0x000FBD78 File Offset: 0x000F9F78
		private void OnAddButtonClicked()
		{
			string text = this.m_addServerTextBox.Text;
			string address = (text != null) ? text.Trim() : null;
			if (string.IsNullOrEmpty(address))
			{
				DialogsManager.ShowDialog(null, new MessageDialog("错误", "请输入服务器地址", "确定", null, null));
				return;
			}
			if (!address.Contains(":"))
			{
				address += ":28887";
			}
			DialogsManager.HideDialog(this);
			Action<string> onAddServer = this.m_onAddServer;
			if (onAddServer == null)
			{
				return;
			}
			onAddServer(address);
		}

		// Token: 0x06001B57 RID: 6999 RVA: 0x000FBDF4 File Offset: 0x000F9FF4
		private void OnConnectButtonClicked()
		{
			SimpleServer selectedServer = this.m_searchResultsList.SelectedItem as SimpleServer;
			if (selectedServer != null && selectedServer.State == ServerState.Online)
			{
				DialogsManager.HideDialog(this);
				Action<SimpleServer> onConnectServer = this.m_onConnectServer;
				if (onConnectServer == null)
				{
					return;
				}
				onConnectServer(selectedServer);
			}
		}

		// Token: 0x04001321 RID: 4897
		private TextBoxWidget m_searchTextBox;

		// Token: 0x04001322 RID: 4898
		private ListPanelWidget m_searchResultsList;

		// Token: 0x04001323 RID: 4899
		private TextBoxWidget m_addServerTextBox;

		// Token: 0x04001324 RID: 4900
		private ButtonWidget m_searchButton;

		// Token: 0x04001325 RID: 4901
		private ButtonWidget m_addButton;

		// Token: 0x04001326 RID: 4902
		private ButtonWidget m_connectButton;

		// Token: 0x04001327 RID: 4903
		private ButtonWidget m_cancelButton;

		// Token: 0x04001328 RID: 4904
		private List<SimpleServer> m_allServers;

		// Token: 0x04001329 RID: 4905
		private List<SimpleServer> m_filteredServers;

		// Token: 0x0400132A RID: 4906
		private Action<string> m_onAddServer;

		// Token: 0x0400132B RID: 4907
		private Action<SimpleServer> m_onConnectServer;
	}
}
