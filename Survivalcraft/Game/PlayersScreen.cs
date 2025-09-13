using System;
using System.Xml.Linq;
using Engine;
using Engine.Media;
using Game.NetWork;

namespace Game
{
	// Token: 0x02000196 RID: 406
	public class PlayersScreen : Screen
	{
		// Token: 0x06000A8B RID: 2699 RVA: 0x0006BD60 File Offset: 0x00069F60
		public PlayersScreen()
		{
			XElement node = ContentManager.Get<XElement>("Screens/PlayersScreen", null);
			base.LoadContents(this, node);
			this.m_playersPanel = this.Children.Find<StackPanelWidget>("PlayersPanel", true);
			this.m_addPlayerButton = this.Children.Find<ButtonWidget>("AddPlayerButton", true);
			this.m_screenLayoutButton = this.Children.Find<ButtonWidget>("ScreenLayoutButton", true);
		}

		// Token: 0x06000A8C RID: 2700 RVA: 0x0006BDD7 File Offset: 0x00069FD7
		public override void Enter(object[] parameters)
		{
			this.m_subsystemPlayers = (SubsystemPlayers)parameters[0];
			this.UpdatePlayersPanel();
			this.m_addPlayerButton.IsVisible = (CommonLib.WorkType == WorkType.Local);
			this.m_screenLayoutButton.IsVisible = (CommonLib.WorkType == WorkType.Local);
		}

		// Token: 0x06000A8D RID: 2701 RVA: 0x0006BE13 File Offset: 0x0006A013
		public override void Leave()
		{
			this.m_subsystemPlayers = null;
			this.m_characterSkinsCache.Clear();
			this.m_playersPanel.Children.Clear();
		}

		// Token: 0x06000A8E RID: 2702 RVA: 0x0006BE38 File Offset: 0x0006A038
		public override void Update()
		{
			if (GameManager.Project != null)
			{
				GameManager.UpdateProject();
			}
			if (this.m_addPlayerButton.IsClicked)
			{
				if (CommonLib.WorkType != WorkType.Local)
				{
					DialogsManager.Alert("不可进行操作", null);
				}
				else
				{
					SubsystemGameInfo subsystemGameInfo = this.m_subsystemPlayers.Project.FindSubsystem<SubsystemGameInfo>(true);
					if (subsystemGameInfo.WorldSettings.GameMode == GameMode.Cruel)
					{
						DialogsManager.ShowDialog(null, new MessageDialog(LanguageControl.Unavailable, "不可在参考模式添加玩家", LanguageControl.Ok, null, null));
					}
					else if (subsystemGameInfo.WorldSettings.GameMode == GameMode.Adventure)
					{
						DialogsManager.ShowDialog(null, new MessageDialog(LanguageControl.Unavailable, "不可在冒险模式添加玩家", LanguageControl.Ok, null, null));
					}
					else if (this.m_subsystemPlayers.PlayersData.Count >= (int)ProjectNet.subsystemGameInfo.WorldSettings.MaxOnlinePlayerCount)
					{
						DialogsManager.ShowDialog(null, new MessageDialog(LanguageControl.Unavailable, string.Format("超出最大玩家数量{0}", ProjectNet.subsystemGameInfo.WorldSettings.MaxOnlinePlayerCount), LanguageControl.Ok, null, null));
					}
					else
					{
						ScreensManager.SwitchScreen("Player", new object[]
						{
							PlayerScreen.Mode.Add,
							this.m_subsystemPlayers.Project
						});
					}
				}
			}
			if (this.m_screenLayoutButton.IsClicked)
			{
				ScreenLayout[] array = null;
				if (this.m_subsystemPlayers.PlayersData.Count == 1)
				{
					array = new ScreenLayout[1];
				}
				else if (this.m_subsystemPlayers.PlayersData.Count == 2)
				{
					array = new ScreenLayout[]
					{
						ScreenLayout.DoubleVertical,
						ScreenLayout.DoubleHorizontal,
						ScreenLayout.DoubleOpposite
					};
				}
				else if (this.m_subsystemPlayers.PlayersData.Count == 3)
				{
					array = new ScreenLayout[]
					{
						ScreenLayout.TripleVertical,
						ScreenLayout.TripleHorizontal,
						ScreenLayout.TripleEven,
						ScreenLayout.TripleOpposite
					};
				}
				else if (this.m_subsystemPlayers.PlayersData.Count == 4)
				{
					array = new ScreenLayout[]
					{
						ScreenLayout.Quadruple,
						ScreenLayout.QuadrupleOpposite
					};
				}
				if (array != null)
				{
					DialogsManager.ShowDialog(null, new ListSelectionDialog("Select Screen Layout", array, 80f, delegate(object o)
					{
						string str = o.ToString();
						string name = "Textures/Atlas/ScreenLayout" + str;
						return new StackPanelWidget
						{
							Direction = LayoutDirection.Horizontal,
							VerticalAlignment = WidgetAlignment.Center,
							Children = 
							{
								new RectangleWidget
								{
									Size = new Vector2(98f, 56f),
									Subtexture = ContentManager.Get<Subtexture>(name, null),
									FillColor = Color.White,
									OutlineColor = Color.Transparent,
									Margin = new Vector2(10f, 0f)
								},
								new StackPanelWidget
								{
									Direction = LayoutDirection.Vertical,
									VerticalAlignment = WidgetAlignment.Center,
									Margin = new Vector2(10f, 0f),
									Children = 
									{
										new LabelWidget
										{
											Text = StringsManager.GetString("ScreenLayout." + str + ".Name"),
											Font = ContentManager.Get<BitmapFont>("Fonts/Pericles", null)
										},
										new LabelWidget
										{
											Text = StringsManager.GetString("ScreenLayout." + str + ".Description"),
											Font = ContentManager.Get<BitmapFont>("Fonts/Pericles", null),
											Color = Color.Gray
										}
									}
								}
							}
						};
					}, delegate(object o)
					{
						if (o != null)
						{
							if (this.m_subsystemPlayers.PlayersData.Count == 1)
							{
								SettingsManager.ScreenLayout1 = (ScreenLayout)o;
							}
							if (this.m_subsystemPlayers.PlayersData.Count == 2)
							{
								SettingsManager.ScreenLayout2 = (ScreenLayout)o;
							}
							if (this.m_subsystemPlayers.PlayersData.Count == 3)
							{
								SettingsManager.ScreenLayout3 = (ScreenLayout)o;
							}
							if (this.m_subsystemPlayers.PlayersData.Count == 4)
							{
								SettingsManager.ScreenLayout4 = (ScreenLayout)o;
							}
						}
					}));
				}
			}
			if (base.Input.Back || base.Input.Cancel || this.Children.Find<ButtonWidget>("TopBar.Back", true).IsClicked)
			{
				ScreensManager.SwitchScreen("Game", Array.Empty<object>());
			}
		}

		// Token: 0x06000A8F RID: 2703 RVA: 0x0006C09C File Offset: 0x0006A29C
		public void UpdatePlayersPanel()
		{
			this.m_playersPanel.Children.Clear();
			foreach (PlayerData playersDatum in this.m_subsystemPlayers.PlayersData)
			{
				if (this.m_characterSkinsCache != null)
				{
					this.m_playersPanel.Children.Add(new PlayerWidget(playersDatum, this.m_characterSkinsCache));
				}
			}
		}

		// Token: 0x06000A90 RID: 2704 RVA: 0x0006C124 File Offset: 0x0006A324
		public void PlayersChanged(PlayerData playerData)
		{
			this.UpdatePlayersPanel();
		}

		// Token: 0x0400066D RID: 1645
		public StackPanelWidget m_playersPanel;

		// Token: 0x0400066E RID: 1646
		public ButtonWidget m_addPlayerButton;

		// Token: 0x0400066F RID: 1647
		public ButtonWidget m_screenLayoutButton;

		// Token: 0x04000670 RID: 1648
		public SubsystemPlayers m_subsystemPlayers;

		// Token: 0x04000671 RID: 1649
		public CharacterSkinsCache m_characterSkinsCache = new CharacterSkinsCache();
	}
}
