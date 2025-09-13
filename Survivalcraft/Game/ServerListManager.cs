using System;
using System.Collections.Generic;
using System.Linq;
using Engine;

namespace Game
{
	// Token: 0x02000168 RID: 360
	public class ServerListManager
	{
		// Token: 0x060007A3 RID: 1955 RVA: 0x0002E4CA File Offset: 0x0002C6CA
		public ServerListManager(ListPanelWidget listWidget)
		{
			if (listWidget == null)
			{
				throw new ArgumentNullException("listWidget");
			}
			this.m_listWidget = listWidget;
			this.InitializeBackBuffer();
		}

		// Token: 0x060007A4 RID: 1956 RVA: 0x0002E4F0 File Offset: 0x0002C6F0
		private void InitializeBackBuffer()
		{
			this.m_backBufferWidget = new ListPanelWidget
			{
				Direction = this.m_listWidget.Direction,
				ItemSize = this.m_listWidget.ItemSize,
				ItemWidgetFactory = this.m_listWidget.ItemWidgetFactory,
				SelectionColor = this.m_listWidget.SelectionColor,
				PlayClickSound = this.m_listWidget.PlayClickSound
			};
		}

		// Token: 0x060007A5 RID: 1957 RVA: 0x0002E55D File Offset: 0x0002C75D
		public void UpdateServerListSmart(List<SimpleServer> newServers)
		{
			if (this.m_isUpdating)
			{
				Log.Verbose("正在更新中，跳过本次更新");
				return;
			}
			this.UpdateWithDoubleBuffer(newServers);
		}

		// Token: 0x060007A6 RID: 1958 RVA: 0x0002E57C File Offset: 0x0002C77C
		private void UpdateWithDoubleBuffer(List<SimpleServer> newServers)
		{
			this.m_isUpdating = true;
			try
			{
				SimpleServer selectedServer = this.m_listWidget.SelectedItem as SimpleServer;
				this.PrepareBackBuffer(newServers);
				this.SwapBuffers();
				this.RestoreSelectedServer(selectedServer, newServers);
				Log.Verbose("双缓冲更新完成");
			}
			finally
			{
				this.m_isUpdating = false;
			}
		}

		// Token: 0x060007A7 RID: 1959 RVA: 0x0002E5DC File Offset: 0x0002C7DC
		private void PrepareBackBuffer(List<SimpleServer> newServers)
		{
			this.m_backBufferWidget.ClearItems();
			foreach (SimpleServer server in newServers)
			{
				this.m_backBufferWidget.AddItem(server);
			}
			Log.Verbose(string.Format("后台缓冲区准备完成，包含 {0} 个服务器", newServers.Count));
		}

		// Token: 0x060007A8 RID: 1960 RVA: 0x0002E654 File Offset: 0x0002C854
		private void SwapBuffers()
		{
			float frontScrollPosition = this.m_listWidget.ScrollPosition;
			object frontSelectedItem = this.m_listWidget.SelectedItem;
			ReadOnlyList<object> frontItems = this.m_listWidget.Items;
			ReadOnlyList<object> backItems = this.m_backBufferWidget.Items;
			this.SwapWidgetData(this.m_listWidget, this.m_backBufferWidget);
			this.m_listWidget.ScrollPosition = frontScrollPosition;
			Log.Verbose("缓冲区交换完成");
		}

		// Token: 0x060007A9 RID: 1961 RVA: 0x0002E6BC File Offset: 0x0002C8BC
		private void SwapWidgetData(ListPanelWidget widget1, ListPanelWidget widget2)
		{
			List<object> backItems = widget2.Items.ToList<object>();
			widget1.ClearItems();
			foreach (object item in backItems)
			{
				widget1.AddItem(item);
			}
		}

		// Token: 0x060007AA RID: 1962 RVA: 0x0002E724 File Offset: 0x0002C924
		private void RestoreSelectedServer(SimpleServer selectedServer, List<SimpleServer> newServers)
		{
			if (selectedServer != null)
			{
				SimpleServer restoredServer = newServers.FirstOrDefault((SimpleServer s) => s.HasSameAddress(selectedServer.Address));
				if (restoredServer != null)
				{
					this.m_listWidget.SelectedItem = restoredServer;
				}
			}
		}

		// Token: 0x060007AB RID: 1963 RVA: 0x0002E768 File Offset: 0x0002C968
		public void ClearServerList()
		{
			this.m_listWidget.ClearItems();
		}

		// Token: 0x060007AC RID: 1964 RVA: 0x0002E778 File Offset: 0x0002C978
		public void ForceUpdateServerList(List<SimpleServer> newServers)
		{
			Log.Verbose(string.Format("强制更新服务器列表: {0} 项", newServers.Count));
			SimpleServer selectedServer = this.m_listWidget.SelectedItem as SimpleServer;
			this.m_listWidget.ClearItems();
			foreach (SimpleServer server in newServers)
			{
				this.m_listWidget.AddItem(server);
			}
			this.RestoreSelectedServer(selectedServer, newServers);
		}

		// Token: 0x04000389 RID: 905
		private ListPanelWidget m_listWidget;

		// Token: 0x0400038A RID: 906
		private ListPanelWidget m_backBufferWidget;

		// Token: 0x0400038B RID: 907
		private bool m_isUpdating;
	}
}
