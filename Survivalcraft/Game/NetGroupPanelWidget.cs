using System;
using Engine;
using Engine.Graphics;
using Game.NetWork;
using Game.NetWork.Packages;

namespace Game
{
	// Token: 0x020003B3 RID: 947
	public class NetGroupPanelWidget : CanvasWidget
	{
		// Token: 0x06001F2E RID: 7982 RVA: 0x0011BFA0 File Offset: 0x0011A1A0
		public NetGroupPanelWidget(PlayerData playerData)
		{
			this.PlayerData = playerData;
			Subtexture st2 = new Subtexture(ContentManager.Get<Texture2D>("Textures/Gui/Server_Group_Btn", null), Vector2.Zero, Vector2.One);
			this.Create = new BitmapButtonWidget
			{
				Text = "创建队伍",
				ClickedSubtexture = st2,
				NormalSubtexture = st2,
				Margin = new Vector2(10f, 0f)
			};
			this.Join = new BitmapButtonWidget
			{
				Text = "加入队伍",
				ClickedSubtexture = st2,
				NormalSubtexture = st2,
				Margin = new Vector2(10f, 0f)
			};
			this.Create.m_rectangleWidget.VerticalAlignment = WidgetAlignment.Center;
			this.Join.m_rectangleWidget.VerticalAlignment = WidgetAlignment.Center;
			this.InitPanel();
			base.Size = new Vector2(220f, 120f);
		}

		// Token: 0x06001F2F RID: 7983 RVA: 0x0011C084 File Offset: 0x0011A284
		private void InitPanel()
		{
			StackPanelWidget verticalPanel = new StackPanelWidget
			{
				Direction = LayoutDirection.Vertical
			};
			base.AddChildren(verticalPanel);
			verticalPanel.AddChildren(this.Create);
			verticalPanel.AddChildren(new RectangleWidget
			{
				Size = new Vector2(float.PositiveInfinity, 1f),
				FillColor = Color.White
			});
			verticalPanel.AddChildren(this.Join);
			this.Create.SetImageSize(new Vector2(16f));
			this.Join.SetImageSize(new Vector2(16f));
			this.Create.SetFontScale(0.7f);
			this.Join.SetFontScale(0.7f);
		}

		// Token: 0x06001F30 RID: 7984 RVA: 0x0011C132 File Offset: 0x0011A332
		public void CreateTeam()
		{
			this._createTeam = true;
		}

		// Token: 0x06001F31 RID: 7985 RVA: 0x0011C13B File Offset: 0x0011A33B
		public void JoinTeam()
		{
			this._joinTeam = true;
		}

		// Token: 0x06001F32 RID: 7986 RVA: 0x0011C144 File Offset: 0x0011A344
		public override void Update()
		{
			if (this.Create.IsClicked || this._createTeam)
			{
				DialogsManager.Promit("输入队伍名称", string.Empty, delegate(string text)
				{
					if (text == null)
					{
						return;
					}
					if (string.IsNullOrEmpty(text))
					{
						DialogsManager.Alert("队伍名称不能为空", this.PlayerData.GameWidget.GuiWidget);
						return;
					}
					if (!string.IsNullOrEmpty(this.PlayerData.GroupKey))
					{
						DialogsManager.Alert("你已在队伍中", this.PlayerData.GameWidget.GuiWidget);
						return;
					}
					DialogsManager.Loading("创建中...");
					if (CommonLib.WorkType == WorkType.Client)
					{
						CommonLib.Net.QueuePackage(new GroupManagePackage(this.PlayerData.PlayerGUID, text, false));
						return;
					}
					GroupManagePackage.CreateGroup(true, this.PlayerData.SubsystemPlayers, CommonLib.Net, this.PlayerData.PlayerGUID, text);
				}, 64, this.PlayerData.GameWidget.GuiWidget);
			}
			if (this.Join.IsClicked || this._joinTeam)
			{
				ListSelectionDialog list = new ListSelectionDialog("选择队伍", this.PlayerData.SubsystemPlayers.ServerGroups.Keys, 48f, delegate(object obj)
				{
					SubsystemPlayers.Group group;
					if (this.PlayerData.SubsystemPlayers.ServerGroups.TryGetValue(obj.ToString() ?? string.Empty, out group))
					{
						return group.Name;
					}
					return "oops!不存在的队伍";
				}, delegate(object obj)
				{
					SubsystemPlayers.Group group;
					if (this.PlayerData.SubsystemPlayers.ServerGroups.TryGetValue(obj.ToString() ?? string.Empty, out group))
					{
						DialogsManager.Confirm("请求加入" + group.Name + "的队伍?", delegate(MessageDialogButton button)
						{
							if (button == MessageDialogButton.Button1)
							{
								int time = (int)(Time.RealTime - this.LastSendTime);
								if (Time.RealTime >= 30.0 && time <= 30)
								{
									DialogsManager.Alert(string.Format("你已经发送过请求了，{0}s后可再次发送", 30 - time), this.PlayerData.GameWidget.GuiWidget);
									return;
								}
								this.LastSendTime = Time.RealTime;
								Guid g = new Guid(obj.ToString() ?? string.Empty);
								CommonLib.Net.QueuePackage(new GroupManagePackage(g, this.PlayerData.PlayerGUID, g, false));
								DialogsManager.Alert("加入请求已发送", this.PlayerData.GameWidget.GuiWidget);
							}
						}, this.PlayerData.GameWidget.GuiWidget);
					}
				});
				DialogsManager.ShowDialog(this.PlayerData.GameWidget.GuiWidget, list);
			}
			this._createTeam = false;
			this._joinTeam = false;
		}

		// Token: 0x040015C7 RID: 5575
		private BitmapButtonWidget Create;

		// Token: 0x040015C8 RID: 5576
		private BitmapButtonWidget Join;

		// Token: 0x040015C9 RID: 5577
		private PlayerData PlayerData;

		// Token: 0x040015CA RID: 5578
		private double LastSendTime;

		// Token: 0x040015CB RID: 5579
		private bool _createTeam;

		// Token: 0x040015CC RID: 5580
		private bool _joinTeam;

		// Token: 0x040015CD RID: 5581
		private const int AddFriendPeriod = 30;
	}
}
