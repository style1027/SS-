using System;
using System.Collections.Generic;
using System.Linq;
using Engine;
using Engine.Graphics;

namespace Game
{
	// Token: 0x020003B4 RID: 948
	public class NetPanelWidget : CanvasWidget
	{
		// Token: 0x06001F36 RID: 7990 RVA: 0x0011C388 File Offset: 0x0011A588
		public NetPanelWidget(GameWidget gameWidget)
		{
			Subtexture st = new Subtexture(ContentManager.Get<Texture2D>("Textures/Gui/Server_Players_Btn", null), Vector2.Zero, Vector2.One);
			Subtexture st2 = new Subtexture(ContentManager.Get<Texture2D>("Textures/Gui/Server_Group_Btn", null), Vector2.Zero, Vector2.One);
			Subtexture st3 = new Subtexture(ContentManager.Get<Texture2D>("Textures/Gui/Server_Black_Btn", null), Vector2.Zero, Vector2.One);
			Subtexture st4 = new Subtexture(ContentManager.Get<Texture2D>("Textures/Gui/Server_Hide_Btn", null), Vector2.Zero, Vector2.One);
			this.GameWidget = gameWidget;
			this.PlayerData = gameWidget.PlayerData;
			this.PlayerListWidget = new NetPlayerListWidget(this.PlayerData, NetPanelWidget.ShowType.OnlinePlayers);
			this.GroupPlayerListWidget = new NetPlayerListWidget(this.PlayerData, NetPanelWidget.ShowType.Team);
			this.BlackPlayerListWidget = new NetPlayerListWidget(this.PlayerData, NetPanelWidget.ShowType.BlackList);
			this.GroupPanelWidget = new NetGroupPanelWidget(this.PlayerData);
			this.OpenOnlinePlayersPanel = new BitmapButtonWidget
			{
				Size = this.IconSize,
				NormalSubtexture = st,
				ClickedSubtexture = st,
				Margin = new Vector2(2f, 4f)
			};
			this.OpenGroupPlayerPanel = new BitmapButtonWidget
			{
				Size = this.IconSize,
				NormalSubtexture = st2,
				ClickedSubtexture = st2,
				Margin = new Vector2(2f, 4f)
			};
			this.OpenBlackPlayerPanel = new BitmapButtonWidget
			{
				Size = this.IconSize,
				NormalSubtexture = st3,
				ClickedSubtexture = st3,
				Margin = new Vector2(2f, 4f)
			};
			this.HideOrOpenPanel = new BitmapButtonWidget
			{
				Size = this.IconSize,
				NormalSubtexture = st4,
				ClickedSubtexture = st4,
				Margin = new Vector2(2f, 4f)
			};
			this.InitWidgets();
		}

		// Token: 0x06001F37 RID: 7991 RVA: 0x0011C59C File Offset: 0x0011A79C
		public void InitWidgets()
		{
			base.Size = this.MaxSize;
			StackPanelWidget vertical_btn_panel = new StackPanelWidget
			{
				Direction = LayoutDirection.Vertical
			};
			StackPanelWidget horizontal_page_panel = new StackPanelWidget();
			vertical_btn_panel.AddChildren(this.OpenOnlinePlayersPanel);
			vertical_btn_panel.AddChildren(new RectangleWidget
			{
				FillColor = Color.White,
				Size = new Vector2(float.PositiveInfinity, 1f)
			});
			vertical_btn_panel.AddChildren(this.OpenGroupPlayerPanel);
			if (this.PlayerData.ServerManager)
			{
				vertical_btn_panel.AddChildren(new RectangleWidget
				{
					FillColor = Color.White,
					Size = new Vector2(float.PositiveInfinity, 1f)
				});
				vertical_btn_panel.AddChildren(this.OpenBlackPlayerPanel);
			}
			vertical_btn_panel.AddChildren(new RectangleWidget
			{
				FillColor = Color.White,
				Size = new Vector2(float.PositiveInfinity, 1f)
			});
			vertical_btn_panel.AddChildren(this.HideOrOpenPanel);
			base.AddChildren(new RectangleWidget
			{
				FillColor = new Color(0, 0, 0, 75)
			});
			base.AddChildren(horizontal_page_panel);
			horizontal_page_panel.AddChildren(vertical_btn_panel);
			horizontal_page_panel.AddChildren(new RectangleWidget
			{
				FillColor = Color.White,
				Size = new Vector2(1f, float.PositiveInfinity)
			});
			horizontal_page_panel.AddChildren(this.RightContoll);
			this.RightContoll.AddChildren(this.GroupPanelWidget);
			this.RightContoll.AddChildren(this.PlayerListWidget);
			this.RightContoll.AddChildren(this.GroupPlayerListWidget);
			this.RightContoll.AddChildren(this.BlackPlayerListWidget);
			this._currentShowList = 0;
			this.SetupOnlinePlayerList();
		}

		// Token: 0x06001F38 RID: 7992 RVA: 0x0011C737 File Offset: 0x0011A937
		public void CycleSwitch()
		{
			this._newShowList = (this._currentShowList + 1) % 3;
		}

		// Token: 0x06001F39 RID: 7993 RVA: 0x0011C749 File Offset: 0x0011A949
		public void CreateTeam()
		{
			this._newShowList = 1;
			this.GroupPanelWidget.CreateTeam();
		}

		// Token: 0x06001F3A RID: 7994 RVA: 0x0011C75D File Offset: 0x0011A95D
		public void JoinTeam()
		{
			this._newShowList = 1;
			this.GroupPanelWidget.JoinTeam();
		}

		// Token: 0x06001F3B RID: 7995 RVA: 0x0011C774 File Offset: 0x0011A974
		public void LeaveTeam()
		{
			if (this._currentShowList != 1)
			{
				this._newShowList = 1;
				return;
			}
			if (this.GroupPlayerListWidget.players.m_widgetsByIndex.Count == 0)
			{
				this.GroupPlayerListWidget.players.CreateListWidgets((float)this.GroupPlayerListWidget.players.m_items.Count);
			}
			PlayerItemWidget widget = this.GroupPlayerListWidget.players.m_widgetsByIndex.Where(delegate(KeyValuePair<int, Widget> pair)
			{
				PlayerItemWidget playerItem = pair.Value as PlayerItemWidget;
				return playerItem != null && this.PlayerData.PlayerGUID == playerItem.m_player.PlayerGUID;
			}).FirstOrDefault<KeyValuePair<int, Widget>>().Value as PlayerItemWidget;
			if (widget != null)
			{
				widget.LeaveTeam();
			}
		}

		// Token: 0x06001F3C RID: 7996 RVA: 0x0011C80C File Offset: 0x0011AA0C
		public void RefreshView()
		{
			this._currentShowList = this._newShowList;
			switch (this._currentShowList)
			{
			case 0:
				this.SetupOnlinePlayerList();
				return;
			case 1:
				if (this.GameWidget.PlayerData.GroupKey != string.Empty)
				{
					this.SetupGroupPlayerList();
					return;
				}
				this.SetupGroupPanelList();
				return;
			case 2:
				this.SetupBlackPlayerList();
				return;
			default:
				return;
			}
		}

		// Token: 0x06001F3D RID: 7997 RVA: 0x0011C878 File Offset: 0x0011AA78
		public void SetupOnlinePlayerList()
		{
			this.GroupPanelWidget.IsVisible = false;
			this.PlayerListWidget.IsVisible = true;
			this.GroupPlayerListWidget.IsVisible = false;
			this.BlackPlayerListWidget.IsVisible = false;
			this.OpenOnlinePlayersPanel.SetImageColor(Color.White);
			this.OpenGroupPlayerPanel.SetImageColor(Color.Gray);
			this.OpenBlackPlayerPanel.SetImageColor(Color.Gray);
			this.HideOrOpenPanel.SetImageColor(Color.Gray);
			this.PlayerListWidget.RefreshList();
		}

		// Token: 0x06001F3E RID: 7998 RVA: 0x0011C900 File Offset: 0x0011AB00
		public void SetupGroupPanelList()
		{
			this.GroupPanelWidget.IsVisible = true;
			this.PlayerListWidget.IsVisible = false;
			this.GroupPlayerListWidget.IsVisible = false;
			this.BlackPlayerListWidget.IsVisible = false;
			this.OpenOnlinePlayersPanel.SetImageColor(Color.Gray);
			this.OpenGroupPlayerPanel.SetImageColor(Color.White);
			this.OpenBlackPlayerPanel.SetImageColor(Color.Gray);
			this.HideOrOpenPanel.SetImageColor(Color.Gray);
		}

		// Token: 0x06001F3F RID: 7999 RVA: 0x0011C980 File Offset: 0x0011AB80
		public void SetupGroupPlayerList()
		{
			this.GroupPanelWidget.IsVisible = false;
			this.PlayerListWidget.IsVisible = false;
			this.GroupPlayerListWidget.IsVisible = true;
			this.BlackPlayerListWidget.IsVisible = false;
			this.OpenOnlinePlayersPanel.SetImageColor(Color.Gray);
			this.OpenGroupPlayerPanel.SetImageColor(Color.White);
			this.OpenBlackPlayerPanel.SetImageColor(Color.Gray);
			this.HideOrOpenPanel.SetImageColor(Color.Gray);
			this.GroupPlayerListWidget.RefreshList();
		}

		// Token: 0x06001F40 RID: 8000 RVA: 0x0011CA08 File Offset: 0x0011AC08
		public void SetupBlackPlayerList()
		{
			this.GroupPanelWidget.IsVisible = false;
			this.PlayerListWidget.IsVisible = false;
			this.GroupPlayerListWidget.IsVisible = false;
			this.BlackPlayerListWidget.IsVisible = true;
			this.OpenOnlinePlayersPanel.SetImageColor(Color.Gray);
			this.OpenGroupPlayerPanel.SetImageColor(Color.Gray);
			this.OpenBlackPlayerPanel.SetImageColor(Color.White);
			this.HideOrOpenPanel.SetImageColor(Color.Gray);
			this.BlackPlayerListWidget.RefreshList();
		}

		// Token: 0x06001F41 RID: 8001 RVA: 0x0011CA90 File Offset: 0x0011AC90
		public override void Update()
		{
			if (this.OpenOnlinePlayersPanel.IsClicked)
			{
				this._newShowList = 0;
			}
			if (this.OpenGroupPlayerPanel.IsClicked)
			{
				this._newShowList = 1;
			}
			if (this.OpenBlackPlayerPanel.IsClicked)
			{
				this._newShowList = 2;
			}
			if (this.HideOrOpenPanel.IsClicked)
			{
				if (this.RightContoll.IsVisible)
				{
					this.OpenBlackPlayerPanel.IsVisible = false;
					this.OpenGroupPlayerPanel.IsVisible = false;
					this.OpenOnlinePlayersPanel.IsVisible = false;
					this.RightContoll.IsVisible = false;
					this.HideOrOpenPanel.SetImageColor(Color.White);
					base.Size = this.MinSize;
				}
				else
				{
					this.OpenBlackPlayerPanel.IsVisible = true;
					this.OpenGroupPlayerPanel.IsVisible = true;
					this.OpenOnlinePlayersPanel.IsVisible = true;
					this.RightContoll.IsVisible = true;
					this.HideOrOpenPanel.SetImageColor(Color.Gray);
					base.Size = this.MaxSize;
				}
			}
			if (this._currentShowList != this._newShowList)
			{
				this.RefreshView();
			}
		}

		// Token: 0x040015CE RID: 5582
		private readonly GameWidget GameWidget;

		// Token: 0x040015CF RID: 5583
		public readonly NetPlayerListWidget PlayerListWidget;

		// Token: 0x040015D0 RID: 5584
		public readonly NetPlayerListWidget GroupPlayerListWidget;

		// Token: 0x040015D1 RID: 5585
		public readonly NetPlayerListWidget BlackPlayerListWidget;

		// Token: 0x040015D2 RID: 5586
		private readonly BitmapButtonWidget OpenGroupPlayerPanel;

		// Token: 0x040015D3 RID: 5587
		private readonly BitmapButtonWidget OpenOnlinePlayersPanel;

		// Token: 0x040015D4 RID: 5588
		private readonly BitmapButtonWidget OpenBlackPlayerPanel;

		// Token: 0x040015D5 RID: 5589
		private readonly BitmapButtonWidget HideOrOpenPanel;

		// Token: 0x040015D6 RID: 5590
		public readonly NetGroupPanelWidget GroupPanelWidget;

		// Token: 0x040015D7 RID: 5591
		public SubsystemPlayers subsystemPlayers;

		// Token: 0x040015D8 RID: 5592
		public PlayerData PlayerData;

		// Token: 0x040015D9 RID: 5593
		private int _currentShowList;

		// Token: 0x040015DA RID: 5594
		private int _newShowList;

		// Token: 0x040015DB RID: 5595
		public CanvasWidget RightContoll = new CanvasWidget();

		// Token: 0x040015DC RID: 5596
		public Vector2 MaxSize = new Vector2(240f, 120f);

		// Token: 0x040015DD RID: 5597
		public Vector2 MinSize = new Vector2(28f, 28f);

		// Token: 0x040015DE RID: 5598
		public Vector2 IconSize = new Vector2(28f, 20f);

		// Token: 0x02000703 RID: 1795
		public enum ShowType
		{
			// Token: 0x04002389 RID: 9097
			OnlinePlayers,
			// Token: 0x0400238A RID: 9098
			Team,
			// Token: 0x0400238B RID: 9099
			BlackList
		}
	}
}
