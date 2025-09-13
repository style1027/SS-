using System;
using System.Collections.Generic;
using Engine;

namespace Game
{
	// Token: 0x020003EE RID: 1006
	public class NetPlayerListWidget : CanvasWidget
	{
		// Token: 0x060021F3 RID: 8691 RVA: 0x00131F8C File Offset: 0x0013018C
		public NetPlayerListWidget(PlayerData main, NetPanelWidget.ShowType showType)
		{
			base.Size = new Vector2(220f, 120f);
			this._showType = showType;
			this.VerticalAlignment = WidgetAlignment.Near;
			this.HorizontalAlignment = WidgetAlignment.Near;
			this.Children.Add(this.players);
			this._mainPlayer = main;
			this.players.ItemSize = 30f;
			this.players.ItemWidgetFactory = ((object obj) => new PlayerItemWidget(obj as PlayerData, this._mainPlayer, this, this._showType));
			this._mainPlayer.SubsystemPlayers.PlayerAdded += this.PlayerDataChange;
			this._mainPlayer.SubsystemPlayers.PlayerRemoved += this.PlayerDataChange;
			this._mainPlayer.EntityRemoved += delegate()
			{
				this._mainPlayer.SubsystemPlayers.PlayerAdded -= this.PlayerDataChange;
				this._mainPlayer.SubsystemPlayers.PlayerRemoved -= this.PlayerDataChange;
			};
			this.RefreshList();
		}

		// Token: 0x060021F4 RID: 8692 RVA: 0x0013206F File Offset: 0x0013026F
		public void PlayerDataChange(PlayerData player)
		{
			this.RefreshList();
		}

		// Token: 0x060021F5 RID: 8693 RVA: 0x00132078 File Offset: 0x00130278
		public void RefreshList()
		{
			switch (this._showType)
			{
			case NetPanelWidget.ShowType.OnlinePlayers:
				this.SortOnlinePlayerList();
				return;
			case NetPanelWidget.ShowType.Team:
				this.SortGroupPlayerList();
				return;
			case NetPanelWidget.ShowType.BlackList:
				this.SortBlackPlayerList();
				return;
			default:
				throw new ArgumentOutOfRangeException();
			}
		}

		// Token: 0x060021F6 RID: 8694 RVA: 0x001320BC File Offset: 0x001302BC
		public void SortGroupPlayerList()
		{
			if (this._mainPlayer.GroupKey == string.Empty)
			{
				return;
			}
			SubsystemPlayers.Group group;
			this._mainPlayer.SubsystemPlayers.ServerGroups.TryGetValue(this._mainPlayer.GroupKey, out group);
			if (group == null)
			{
				this._mainPlayer.GroupKey = string.Empty;
				return;
			}
			this.players.ClearItems();
			this.players.AddItem(this._mainPlayer);
			foreach (PlayerData playerData in this._mainPlayer.SubsystemPlayers.PlayersData)
			{
				if (!playerData.IsMainPlayer && group.members.Contains(playerData.PlayerGUID))
				{
					this.players.AddItem(playerData);
				}
			}
		}

		// Token: 0x060021F7 RID: 8695 RVA: 0x001321A8 File Offset: 0x001303A8
		public void SortBlackPlayerList()
		{
			this.players.ClearItems();
			List<string> i = new List<string>();
			foreach (KeyValuePair<string, string> xc in this._mainPlayer.SubsystemPlayers.BlackPlayerGuidList)
			{
				try
				{
					PlayerData playerData = new PlayerData(new Guid(xc.Key), xc.Value);
					this.players.AddItem(playerData);
				}
				catch
				{
					i.Add(xc.Key);
				}
			}
			foreach (string c in i)
			{
				this._mainPlayer.SubsystemPlayers.BlackPlayerGuidList.Remove(c);
			}
		}

		// Token: 0x060021F8 RID: 8696 RVA: 0x001322A4 File Offset: 0x001304A4
		public void SortOnlinePlayerList()
		{
			this.players.ClearItems();
			foreach (PlayerData playerData in this._mainPlayer.SubsystemPlayers.PlayersData)
			{
				if (!playerData.IsMainPlayer)
				{
					this.players.AddItem(playerData);
				}
			}
		}

		// Token: 0x04001785 RID: 6021
		public readonly ListPanelWidget players = new ListPanelWidget
		{
			Direction = LayoutDirection.Vertical
		};

		// Token: 0x04001786 RID: 6022
		private readonly PlayerData _mainPlayer;

		// Token: 0x04001787 RID: 6023
		private readonly NetPanelWidget.ShowType _showType;
	}
}
