using System;
using Engine;
using Game.NetWork;
using Game.NetWork.Packages;

namespace Game
{
	// Token: 0x020003F0 RID: 1008
	public class PlayerItemWidget : CanvasWidget
	{
		// Token: 0x06002202 RID: 8706 RVA: 0x001327B8 File Offset: 0x001309B8
		public PlayerItemWidget(PlayerData playerData, PlayerData main, NetPlayerListWidget listWidget, NetPanelWidget.ShowType showType)
		{
			base.Size = new Vector2(220f, 30f);
			this._listWidget = listWidget;
			this._rectangleWhite.Size = new Vector2(220f, 1f);
			this._rectangleRed.Size = new Vector2(220f, 1f);
			this.m_main = main;
			this.m_player = playerData;
			this._playerDirectionImage.SubTexture = PlayerItemWidget.Arrow;
			this._playerDirectionImage.Size = new Vector2(12f, 14f);
			this._playerDirectionImage.ColorTransForm = Color.LightGreen;
			this._sleepImage.Size = new Vector2(14f);
			this._sleepImage.SubTexture = PlayerItemWidget.Sleep;
			this._joinGroupBtn.NormalSubtexture = PlayerItemWidget.Plus;
			this._joinGroupBtn.ClickedSubtexture = this._joinGroupBtn.NormalSubtexture;
			this._manageUserBtn.NormalSubtexture = PlayerItemWidget.ManageUser;
			this._manageUserBtn.ClickedSubtexture = PlayerItemWidget.ManageUser;
			this._distanceText.Color = Color.Yellow;
			this._subsystemPlayers = this.m_main.Project.FindSubsystem<SubsystemPlayers>();
			this._showType = showType;
			switch (showType)
			{
			case NetPanelWidget.ShowType.OnlinePlayers:
				this._container.Children.Add(this._sleepImage);
				if (this.m_main.ServerManager)
				{
					this._container.Children.Add(this._manageUserBtn);
				}
				this._rectangleRed.IsVisible = false;
				this._joinGroupBtn.NormalSubtexture = PlayerItemWidget.Plus;
				this._labelWidget.Color = Color.White;
				this._distanceText.IsVisible = false;
				this._playerDirectionImage.IsVisible = false;
				if (this.m_player.GroupKey == string.Empty)
				{
					this._container.Children.Add(this._joinGroupBtn);
				}
				break;
			case NetPanelWidget.ShowType.Team:
				this._container.Children.Add(this._distanceText);
				this._container.Children.Add(this._playerDirectionImage);
				this._container.Children.Add(this._sleepImage);
				this._rectangleRed.IsVisible = true;
				this._rectangleRed.IsVisible = true;
				if (this.m_player == this.m_main)
				{
					this._joinGroupBtn.NormalSubtexture = PlayerItemWidget.ExitGroup;
					this._joinGroupBtn.ClickedSubtexture = PlayerItemWidget.ExitGroup;
					this._container.Children.Add(this._joinGroupBtn);
				}
				break;
			case NetPanelWidget.ShowType.BlackList:
				this._container.Children.Add(this._distanceText);
				this._container.Children.Add(this._manageUserBtn);
				break;
			}
			this.Children.Add(this._rectangleWhite);
			this.Children.Add(this._rectangleRed);
			this.Children.Add(this._labelWidget);
			this.Children.Add(this._container);
		}

		// Token: 0x06002203 RID: 8707 RVA: 0x00132C54 File Offset: 0x00130E54
		public float GetAngle(Vector3 direction, Vector3 start, Vector3 desc)
		{
			Vector2 e = new Vector2(desc.X, desc.Z);
			Vector2 s = new Vector2(start.X, start.Z);
			return Vector2.Angle(new Vector2(direction.X, direction.Z), e - s);
		}

		// Token: 0x06002204 RID: 8708 RVA: 0x00132CA5 File Offset: 0x00130EA5
		public void LeaveTeam()
		{
			this._leaveTeam = true;
		}

		// Token: 0x06002205 RID: 8709 RVA: 0x00132CB0 File Offset: 0x00130EB0
		public override void Update()
		{
			this._labelWidget.Text = this.m_player.Name;
			if (this._manageUserBtn.IsClicked)
			{
				switch (this._showType)
				{
				case NetPanelWidget.ShowType.OnlinePlayers:
				{
					ListSelectionDialog listSelection = new ListSelectionDialog("操作", new int[]
					{
						0,
						1
					}, 48f, (object obj) => new LabelWidget
					{
						Text = this.opt_list[(int)obj]
					}, delegate(object obj)
					{
						int p = (int)obj;
						string text = this.opt_list[p];
						if (p != 0)
						{
							if (p != 1)
							{
								return;
							}
							DialogsManager.Confirm("是否将" + this.m_player.Name + "加入黑名单?", delegate(MessageDialogButton btn)
							{
								DialogsManager.HideDialog(this.dialog);
								if (btn == MessageDialogButton.Button1)
								{
									this._subsystemPlayers.AddBlackList(this.m_player);
									Log.Information(this.m_main.Name + "将" + this.m_player.Name + "加入黑名单");
								}
							}, this.m_main.GameWidget.GuiWidget);
							return;
						}
						else
						{
							if (this.m_main.GameWidget.ActiveCamera is DebugCamera)
							{
								this.m_main.GameWidget.ActiveCamera = this.m_main.GameWidget.FindCamera<FppCamera>(true);
								return;
							}
							DebugCamera debugCamera = this.m_main.GameWidget.FindCamera<DebugCamera>(true);
							this.m_main.GameWidget.ActiveCamera = debugCamera;
							debugCamera.m_position = this.m_player.ComponentPlayer.ComponentBody.Position;
							return;
						}
					});
					DialogsManager.ShowDialog(this.m_main.GameWidget.GuiWidget, listSelection);
					break;
				}
				case NetPanelWidget.ShowType.Team:
				{
					SubsystemPlayers.Group g;
					if (this.m_main.GroupKey == string.Empty)
					{
						DialogsManager.Alert("你不在队伍中!", this.m_main.GameWidget.GuiWidget);
					}
					else if (this._subsystemPlayers.ServerGroups.TryGetValue(this.m_main.GroupKey, out g))
					{
						DialogsManager.Confirm("是否将[" + g.Name + "]加入黑名单?", delegate(MessageDialogButton btn)
						{
							DialogsManager.HideDialog(this.dialog);
							if (btn != MessageDialogButton.Button1)
							{
								return;
							}
							this._subsystemPlayers.AddBlackList(this.m_player);
							Log.Information(this.m_main.Name + "将" + this.m_player.Name + "加入黑名单");
						}, this.m_main.GameWidget.GuiWidget);
					}
					break;
				}
				case NetPanelWidget.ShowType.BlackList:
					if (this._subsystemPlayers.BlackPlayerGuidList.ContainsKey(this.m_player.PlayerGUID.ToString()))
					{
						DialogsManager.Confirm("是否将" + this.m_player.Name + "移出黑名单?", delegate(MessageDialogButton btn)
						{
							DialogsManager.HideDialog(this.dialog);
							if (btn != MessageDialogButton.Button1)
							{
								return;
							}
							this._subsystemPlayers.BlackPlayerGuidList.Remove(this.m_player.PlayerGUID.ToString());
							this._listWidget.RefreshList();
							Log.Information(this.m_main.Name + "将" + this.m_player.Name + "移出黑名单");
						}, null);
					}
					break;
				}
			}
			if (this._leaveTeam)
			{
				SubsystemPlayers.Group group;
				if (this.m_main.SubsystemPlayers.ServerGroups.TryGetValue(this.m_main.GroupKey, out group))
				{
					DialogsManager.Confirm("退出" + group.Name + "的队伍?", delegate(MessageDialogButton btn)
					{
						if (btn != MessageDialogButton.Button1)
						{
							return;
						}
						int time = (int)(Time.RealTime - this._lastSendTime);
						if (Time.RealTime >= 15.0 && time <= 15)
						{
							DialogsManager.Alert(string.Format("你已经发送过请求了，{0}s后可再次发送", 15 - time), this.m_main.GameWidget.GuiWidget);
							return;
						}
						DialogsManager.Loading("退出中...");
						this._lastSendTime = Time.RealTime;
						if (CommonLib.WorkType == WorkType.Client)
						{
							CommonLib.Net.QueuePackage(new GroupManagePackage(new Guid(this.m_main.GroupKey), this.m_main.PlayerGUID, false));
							return;
						}
						GroupManagePackage.ExitGroup(CommonLib.WorkType != WorkType.Client, this.m_main.SubsystemPlayers, CommonLib.Net, this.m_main.PlayerGUID, new Guid(this.m_main.GroupKey));
					}, this.m_main.GameWidget.GuiWidget);
				}
				this._leaveTeam = false;
			}
			if (this.m_player.ComponentPlayer == null || this.m_main.ComponentPlayer == null)
			{
				if (this._subsystemPlayers.BlackPlayerGuidList.ContainsKey(this.m_player.PlayerGUID.ToString()))
				{
					this._labelWidget.Color = Color.Purple;
					return;
				}
				this._labelWidget.Color = Color.DarkGray;
				return;
			}
			else
			{
				if (this._joinGroupBtn.IsClicked)
				{
					if (this.m_main.GroupKey == string.Empty && this.m_player.GroupKey == string.Empty)
					{
						DialogsManager.Alert("请先创建队伍后再邀请加入", this.m_main.GameWidget.GuiWidget);
					}
					else
					{
						byte type = (!(this.m_player.GroupKey == string.Empty)) ? 1 : 0;
						bool isInGroup = this.m_main.IsInGroup(this.m_player.PlayerGUID);
						if (isInGroup)
						{
							type = 2;
						}
						switch (type)
						{
						case 0:
							DialogsManager.Confirm("邀请" + this.m_player.Name + "加入队伍?", delegate(MessageDialogButton btn)
							{
								if (btn != MessageDialogButton.Button1)
								{
									return;
								}
								int time = (int)(Time.RealTime - this._lastSendTime);
								if (Time.RealTime >= 15.0 && time <= 15)
								{
									DialogsManager.Alert(string.Format("你已经发送过请求了，{0}s后可再次发送", 15 - time), this.m_main.GameWidget.GuiWidget);
									return;
								}
								this._lastSendTime = Time.RealTime;
								CommonLib.Net.QueuePackage(new GroupManagePackage(new Guid(this.m_main.GroupKey), this.m_main.PlayerGUID, this.m_player.PlayerGUID, true));
								DialogsManager.Alert("邀请加入请求已发送", this.m_main.GameWidget.GuiWidget);
							}, this.m_main.GameWidget.GuiWidget);
							break;
						case 1:
						{
							SubsystemPlayers.Group group2;
							if (this.m_player.GroupKey == string.Empty)
							{
								DialogsManager.Alert("该玩家不在队伍中，不能申请加入", this.m_main.GameWidget.GuiWidget);
							}
							else if (this.m_main.SubsystemPlayers.ServerGroups.TryGetValue(this.m_player.GroupKey, out group2))
							{
								DialogsManager.Confirm("请求加入" + group2.Name + "的队伍?", delegate(MessageDialogButton btn)
								{
									if (btn != MessageDialogButton.Button1)
									{
										return;
									}
									int time = (int)(Time.RealTime - this._lastSendTime);
									if (Time.RealTime >= 15.0 && time <= 15)
									{
										DialogsManager.Alert(string.Format("你已经发送过请求了，{0}s后可再次发送", 15 - time), this.m_main.GameWidget.GuiWidget);
										return;
									}
									this._lastSendTime = Time.RealTime;
									CommonLib.Net.QueuePackage(new GroupManagePackage(new Guid(this.m_player.GroupKey), this.m_main.PlayerGUID, this.m_player.PlayerGUID, true));
									DialogsManager.Alert("加入请求已发送", this.m_main.GameWidget.GuiWidget);
								}, this.m_main.GameWidget.GuiWidget);
							}
							break;
						}
						case 2:
						{
							SubsystemPlayers.Group group3;
							if (this.m_main.GroupKey == string.Empty)
							{
								DialogsManager.Alert("你不在队伍中", this.m_main.GameWidget.GuiWidget);
							}
							else if (this.m_main.SubsystemPlayers.ServerGroups.TryGetValue(this.m_main.GroupKey, out group3))
							{
								DialogsManager.Confirm("退出" + group3.Name + "的队伍?", delegate(MessageDialogButton btn)
								{
									if (btn != MessageDialogButton.Button1)
									{
										return;
									}
									int time = (int)(Time.RealTime - this._lastSendTime);
									if (Time.RealTime >= 15.0 && time <= 15)
									{
										DialogsManager.Alert(string.Format("你已经发送过请求了，{0}s后可再次发送", 15 - time), this.m_main.GameWidget.GuiWidget);
										return;
									}
									DialogsManager.Loading("退出中...");
									this._lastSendTime = Time.RealTime;
									if (CommonLib.WorkType == WorkType.Client)
									{
										CommonLib.Net.QueuePackage(new GroupManagePackage(new Guid(this.m_main.GroupKey), this.m_main.PlayerGUID, false));
										return;
									}
									GroupManagePackage.ExitGroup(CommonLib.WorkType != WorkType.Client, this.m_main.SubsystemPlayers, CommonLib.Net, this.m_main.PlayerGUID, new Guid(this.m_main.GroupKey));
								}, null);
							}
							break;
						}
						}
					}
				}
				this._sleepImage.IsVisible = this.m_player.ComponentPlayer.ComponentSleep.IsSleeping;
				if (this._sleepImage.IsVisible)
				{
					this._sleepImage.Padding = new Vector2(2f);
					this._sleepImage.IsVisible = true;
					this._sleepImage.Background = new Color?(Color.White);
					this._distanceText.IsVisible = false;
					return;
				}
				switch (this._showType)
				{
				case NetPanelWidget.ShowType.OnlinePlayers:
					this._labelWidget.Color = Color.White;
					if (this.m_player.GroupKey != string.Empty && this.m_player.GroupKey == this.m_main.GroupKey)
					{
						this._labelWidget.Color = Color.Green;
						return;
					}
					break;
				case NetPanelWidget.ShowType.Team:
				{
					float dis = Vector2.Distance(this.m_main.ComponentPlayer.ComponentBody.Position.XZ, this.m_player.ComponentPlayer.ComponentBody.Position.XZ);
					float angle = this.GetAngle(this.m_main.ComponentPlayer.GameWidget.ActiveCamera.ViewDirection, this.m_main.ComponentPlayer.ComponentBody.Position, this.m_player.ComponentPlayer.ComponentBody.Position);
					if (this.m_player == this.m_main)
					{
						this._labelWidget.Color = Color.Orange;
						this._playerDirectionImage.IsVisible = false;
						this._distanceText.IsVisible = false;
					}
					else
					{
						this._labelWidget.Color = Color.Green;
						this._playerDirectionImage.IsVisible = true;
						this._playerDirectionImage.RotateAngle = angle;
						this._distanceText.IsVisible = true;
						this._distanceText.Text = string.Format("{0:0.0}m", dis);
					}
					this._rectangleRed.Size = new Vector2(220f * this.m_player.ComponentPlayer.ComponentHealth.Health, 1f);
					return;
				}
				case NetPanelWidget.ShowType.BlackList:
					this._labelWidget.Color = Color.Purple;
					break;
				default:
					return;
				}
				return;
			}
		}

		// Token: 0x0400178B RID: 6027
		private static readonly Subtexture Plus = TextureAtlasManager.GetSubtexture("Textures/Atlas/Plus");

		// Token: 0x0400178C RID: 6028
		private static readonly Subtexture ExitGroup = TextureAtlasManager.GetSubtexture("Textures/Gui/exit_group");

		// Token: 0x0400178D RID: 6029
		private static readonly Subtexture Sleep = TextureAtlasManager.GetSubtexture("Textures/Atlas/Sleep");

		// Token: 0x0400178E RID: 6030
		private static readonly Subtexture ManageUser = TextureAtlasManager.GetSubtexture("Textures/Gui/manageUser");

		// Token: 0x0400178F RID: 6031
		private static readonly Subtexture Arrow = TextureAtlasManager.GetSubtexture("Textures/Gui/Arrow");

		// Token: 0x04001790 RID: 6032
		public readonly PlayerData m_player;

		// Token: 0x04001791 RID: 6033
		public readonly PlayerData m_main;

		// Token: 0x04001792 RID: 6034
		private readonly LabelWidget _labelWidget = new LabelWidget
		{
			FontScale = 0.7f
		};

		// Token: 0x04001793 RID: 6035
		private readonly BitmapButtonWidget _joinGroupBtn = new BitmapButtonWidget
		{
			Size = new Vector2(16f),
			HorizontalAlignment = WidgetAlignment.Center,
			VerticalAlignment = WidgetAlignment.Center
		};

		// Token: 0x04001794 RID: 6036
		private readonly BitmapButtonWidget _manageUserBtn = new BitmapButtonWidget
		{
			Size = new Vector2(14f),
			Margin = new Vector2(5f, 0f),
			HorizontalAlignment = WidgetAlignment.Center,
			VerticalAlignment = WidgetAlignment.Center
		};

		// Token: 0x04001795 RID: 6037
		private readonly LabelWidget _distanceText = new LabelWidget
		{
			FontScale = 0.7f
		};

		// Token: 0x04001796 RID: 6038
		private readonly ImageWidget _playerDirectionImage = new ImageWidget
		{
			HorizontalAlignment = WidgetAlignment.Center,
			VerticalAlignment = WidgetAlignment.Center,
			Margin = new Vector2(5f, 0f)
		};

		// Token: 0x04001797 RID: 6039
		private readonly ImageWidget _sleepImage = new ImageWidget
		{
			HorizontalAlignment = WidgetAlignment.Center,
			VerticalAlignment = WidgetAlignment.Center,
			Margin = new Vector2(5f, 0f)
		};

		// Token: 0x04001798 RID: 6040
		private readonly RectangleWidget _rectangleWhite = new RectangleWidget
		{
			FillColor = Color.White,
			OutlineThickness = 0f,
			VerticalAlignment = WidgetAlignment.Far
		};

		// Token: 0x04001799 RID: 6041
		private readonly RectangleWidget _rectangleRed = new RectangleWidget
		{
			FillColor = Color.Red,
			OutlineThickness = 0f,
			VerticalAlignment = WidgetAlignment.Far
		};

		// Token: 0x0400179A RID: 6042
		private readonly StackPanelWidget _container = new StackPanelWidget
		{
			Direction = LayoutDirection.Horizontal,
			HorizontalAlignment = WidgetAlignment.Far,
			VerticalAlignment = WidgetAlignment.Stretch
		};

		// Token: 0x0400179B RID: 6043
		private double _lastSendTime;

		// Token: 0x0400179C RID: 6044
		private const int AddFriendPeriod = 15;

		// Token: 0x0400179D RID: 6045
		private readonly NetPlayerListWidget _listWidget;

		// Token: 0x0400179E RID: 6046
		private readonly NetPanelWidget.ShowType _showType;

		// Token: 0x0400179F RID: 6047
		private readonly SubsystemPlayers _subsystemPlayers;

		// Token: 0x040017A0 RID: 6048
		private bool _leaveTeam;

		// Token: 0x040017A1 RID: 6049
		private Dialog dialog;

		// Token: 0x040017A2 RID: 6050
		private string[] opt_list = new string[]
		{
			"移动视角到该玩家(再次点击恢复)",
			"拉黑"
		};
	}
}
