using System;
using System.Collections.Generic;
using System.IO;
using System.Xml.Linq;
using Engine;
using Engine.Graphics;
using Game.NetWork;

namespace Game
{
	// Token: 0x02000190 RID: 400
	public class LoadingScreen : Screen
	{
		// Token: 0x06000A15 RID: 2581 RVA: 0x000677DC File Offset: 0x000659DC
		static LoadingScreen()
		{
			LoadingScreen.LogList.ItemWidgetFactory = delegate(object obj)
			{
				LoadingScreen.LogItem logItem = obj as LoadingScreen.LogItem;
				CanvasWidget canvasWidget = new CanvasWidget
				{
					Size = new Vector2((float)Display.Viewport.Width, 40f),
					Margin = new Vector2(0f, 2f),
					HorizontalAlignment = WidgetAlignment.Near
				};
				FontTextWidget fontTextWidget = new FontTextWidget
				{
					FontScale = 0.6f,
					Text = logItem.Message,
					Color = LoadingScreen.GetColor(logItem.LogType),
					VerticalAlignment = WidgetAlignment.Center,
					HorizontalAlignment = WidgetAlignment.Near
				};
				canvasWidget.Children.Add(fontTextWidget);
				canvasWidget.IsVisible = SettingsManager.DisplayLog;
				LoadingScreen.LogList.IsEnabled = SettingsManager.DisplayLog;
				return canvasWidget;
			};
			LoadingScreen.LogList.ItemSize = 30f;
		}

		// Token: 0x06000A16 RID: 2582 RVA: 0x0006782A File Offset: 0x00065A2A
		public static Color GetColor(LoadingScreen.LogType type)
		{
			switch (type)
			{
			case LoadingScreen.LogType.Info:
				return Color.White;
			case LoadingScreen.LogType.Warning:
				return Color.Yellow;
			case LoadingScreen.LogType.Error:
				return Color.Red;
			case LoadingScreen.LogType.Advice:
				return Color.Cyan;
			default:
				return Color.White;
			}
		}

		// Token: 0x06000A17 RID: 2583 RVA: 0x00067864 File Offset: 0x00065A64
		public LoadingScreen()
		{
			this.Canvas.Size = new Vector2(float.PositiveInfinity);
			this.Canvas.AddChildren(this.Background);
			this.Canvas.AddChildren(LoadingScreen.LogList);
			base.AddChildren(this.Canvas);
			LoadingScreen.Info("Initilizing Mods Manager. Api Version: 1.42");
		}

		// Token: 0x06000A18 RID: 2584 RVA: 0x0006791C File Offset: 0x00065B1C
		public void ContentLoaded()
		{
			if (SettingsManager.DisplayLog)
			{
				return;
			}
			base.ClearChildren();
			RectangleWidget rectangle = new RectangleWidget
			{
				FillColor = Color.White,
				OutlineColor = Color.Transparent,
				Size = new Vector2(256f),
				VerticalAlignment = WidgetAlignment.Center,
				HorizontalAlignment = WidgetAlignment.Center
			};
			rectangle.Subtexture = ContentManager.Get<Subtexture>("Textures/Gui/CandyRufusLogo", null);
			RectangleWidget rectangle2 = new RectangleWidget
			{
				FillColor = Color.White,
				OutlineColor = Color.Transparent,
				Size = new Vector2(80f, 50f),
				VerticalAlignment = WidgetAlignment.Far,
				HorizontalAlignment = WidgetAlignment.Far,
				Margin = new Vector2(10f)
			};
			rectangle2.Subtexture = ContentManager.Get<Subtexture>("Textures/Gui/EngineLogo", null);
			BusyBarWidget busyBar = new BusyBarWidget
			{
				VerticalAlignment = WidgetAlignment.Far,
				HorizontalAlignment = WidgetAlignment.Center,
				Margin = new Vector2(0f, 40f)
			};
			this.Canvas.AddChildren(this.Background);
			this.Canvas.AddChildren(rectangle);
			this.Canvas.AddChildren(rectangle2);
			this.Canvas.AddChildren(busyBar);
			this.Canvas.AddChildren(LoadingScreen.LogList);
			base.AddChildren(this.Canvas);
		}

		// Token: 0x06000A19 RID: 2585 RVA: 0x00067A5C File Offset: 0x00065C5C
		public static void Error(string mesg)
		{
			LoadingScreen.Add(LoadingScreen.LogType.Error, "[Error]" + mesg);
		}

		// Token: 0x06000A1A RID: 2586 RVA: 0x00067A6F File Offset: 0x00065C6F
		public static void Info(string mesg)
		{
			LoadingScreen.Add(LoadingScreen.LogType.Info, "[Info]" + mesg);
		}

		// Token: 0x06000A1B RID: 2587 RVA: 0x00067A82 File Offset: 0x00065C82
		public static void Warning(string mesg)
		{
			LoadingScreen.Add(LoadingScreen.LogType.Warning, "[Warning]" + mesg);
		}

		// Token: 0x06000A1C RID: 2588 RVA: 0x00067A95 File Offset: 0x00065C95
		public static void Advice(string mesg)
		{
			LoadingScreen.Add(LoadingScreen.LogType.Advice, "[Advice]" + mesg);
		}

		// Token: 0x06000A1D RID: 2589 RVA: 0x00067AA8 File Offset: 0x00065CA8
		public static void Add(LoadingScreen.LogType type, string mesg)
		{
			Dispatcher.Dispatch(delegate
			{
				LoadingScreen.LogItem item = new LoadingScreen.LogItem(type, mesg);
				LoadingScreen.LogList.AddItem(item);
				switch (type)
				{
				case LoadingScreen.LogType.Info:
				case LoadingScreen.LogType.Advice:
					Log.Information(mesg);
					break;
				case LoadingScreen.LogType.Warning:
					Log.Warning(mesg);
					break;
				case LoadingScreen.LogType.Error:
					Log.Error(mesg);
					break;
				}
				LoadingScreen.LogList.ScrollToItem(item);
			}, false);
		}

		// Token: 0x06000A1E RID: 2590 RVA: 0x00067ADC File Offset: 0x00065CDC
		private void InitActions()
		{
			this.AddLoadAction(delegate
			{
				ContentManager.Initialize();
				ModsManager.Initialize();
			});
			this.AddLoadAction(new Action(this.ContentLoaded));
			this.AddLoadAction(delegate
			{
				ModsManager.ModList.Clear();
				foreach (ModEntity item in ModsManager.ModListAll)
				{
					if (!item.IsDependencyChecked)
					{
						item.CheckDependencies(ModsManager.ModList);
					}
				}
				foreach (ModEntity item2 in ModsManager.ModListAll)
				{
					item2.IsDependencyChecked = false;
				}
			});
			this.AddLoadAction(delegate
			{
				ReadOnlyList<ContentInfo> axa = ContentManager.List("Lang");
				LanguageControl.LanguageTypes.Clear();
				foreach (ContentInfo contentInfo in axa)
				{
					string px = Path.GetFileNameWithoutExtension(contentInfo.Filename);
					if (!LanguageControl.LanguageTypes.Contains(px))
					{
						LanguageControl.LanguageTypes.Add(px);
					}
				}
				if (ModsManager.Configs.ContainsKey("Language") && LanguageControl.LanguageTypes.Contains(ModsManager.Configs["Language"]))
				{
					LanguageControl.Initialize(ModsManager.Configs["Language"]);
				}
				else
				{
					LanguageControl.Initialize("zh-CN");
				}
				ModsManager.ModListAllDo(delegate(ModEntity modEntity)
				{
					modEntity.LoadLauguage();
				});
			});
			this.AddLoadAction(delegate
			{
				PackageManager.Initialize();
			});
			this.AddLoadAction(delegate
			{
				ModsManager.ModListAllDo(delegate(ModEntity modEntity)
				{
					modEntity.LoadDll();
				});
			});
			this.AddLoadAction(delegate
			{
				LoadingScreen.Info("执行初始化任务");
				List<Action> actions = new List<Action>();
				ModsManager.ModListAllDo(delegate(ModEntity modEntity)
				{
					ModLoader loader = modEntity.Loader;
					if (loader == null)
					{
						return;
					}
					loader.OnLoadingStart(actions);
				});
				foreach (Action ac in actions)
				{
					this.ModLoadingActoins.Add(ac);
				}
			});
			this.AddLoadAction(delegate
			{
				LoadingScreen.Info("初始化纹理地图");
				TextureAtlasManager.Initialize();
			});
			this.AddLoadAction(delegate
			{
				try
				{
					DatabaseManager.Initialize();
					ModsManager.ModListAllDo(delegate(ModEntity modEntity)
					{
						modEntity.LoadXdb(ref DatabaseManager.DatabaseNode);
					});
				}
				catch (Exception e)
				{
					LoadingScreen.Warning(e.Message);
				}
			});
			this.AddLoadAction(delegate
			{
				LoadingScreen.Info("读取数据库");
				try
				{
					DatabaseManager.LoadDataBaseFromXml(DatabaseManager.DatabaseNode);
				}
				catch (Exception e)
				{
					LoadingScreen.Warning(e.Message);
				}
			});
			this.AddLoadAction(delegate
			{
				LoadingScreen.Info("初始化方块管理器");
				BlocksManager.Initialize();
			});
			this.AddLoadAction(delegate
			{
				CraftingRecipesManager.Initialize();
			});
			this.InitScreens();
			this.AddLoadAction(delegate
			{
				BlocksTexturesManager.Initialize();
				CharacterSkinsManager.Initialize();
				CommunityContentManager.Initialize();
				ExternalContentManager.Initialize();
				FurniturePacksManager.Initialize();
				LightingManager.Initialize();
				MotdManager.Initialize();
				VersionsManager.Initialize();
				WorldsManager.Initialize();
				CloudServerConfig.SelectAvailableApiUrl();
			});
			this.AddLoadAction(delegate
			{
				LoadingScreen.Info("初始化Mod设置参数");
				if (Storage.FileExists("app:/ModSettings.xml"))
				{
					using (Stream stream = Storage.OpenFile("app:/ModSettings.xml", OpenFileMode.Read))
					{
						try
						{
							XElement element = XElement.Load(stream);
							ModsManager.LoadModSettings(element);
						}
						catch (Exception e)
						{
							LoadingScreen.Warning(e.Message);
						}
					}
				}
			});
			this.AddLoadAction(delegate
			{
				ModsManager.ModListAllDo(delegate(ModEntity modEntity)
				{
					string str = "等待剩下的任务完成:";
					ModInfo modInfo = modEntity.modInfo;
					LoadingScreen.Info(str + ((modInfo != null) ? modInfo.PackageName : null));
					ModLoader loader = modEntity.Loader;
					if (loader == null)
					{
						return;
					}
					loader.OnLoadingFinished(this.ModLoadingActoins);
				});
			});
			this.AddLoadAction(delegate
			{
				ScreensManager.SwitchScreen("Play", Array.Empty<object>());
			});
		}

		// Token: 0x06000A1F RID: 2591 RVA: 0x00067D08 File Offset: 0x00065F08
		private void InitScreens()
		{
			this.AddLoadAction(delegate
			{
				this.AddScreen("MainMenu", new MainMenuScreen());
			});
			this.AddLoadAction(delegate
			{
				this.AddScreen("Recipaedia", new RecipaediaScreen());
			});
			this.AddLoadAction(delegate
			{
				this.AddScreen("RecipaediaRecipes", new RecipaediaRecipesScreen());
			});
			this.AddLoadAction(delegate
			{
				this.AddScreen("RecipaediaDescription", new RecipaediaDescriptionScreen());
			});
			this.AddLoadAction(delegate
			{
				this.AddScreen("Bestiary", new BestiaryScreen());
			});
			this.AddLoadAction(delegate
			{
				this.AddScreen("BestiaryDescription", new BestiaryDescriptionScreen());
			});
			this.AddLoadAction(delegate
			{
				this.AddScreen("Help", new HelpScreen());
			});
			this.AddLoadAction(delegate
			{
				this.AddScreen("HelpTopic", new HelpTopicScreen());
			});
			this.AddLoadAction(delegate
			{
				this.AddScreen("Settings", new SettingsScreen());
			});
			this.AddLoadAction(delegate
			{
				this.AddScreen("SettingsPerformance", new SettingsPerformanceScreen());
			});
			this.AddLoadAction(delegate
			{
				this.AddScreen("SettingsGraphics", new SettingsGraphicsScreen());
			});
			this.AddLoadAction(delegate
			{
				this.AddScreen("SettingsUi", new SettingsUiScreen());
			});
			this.AddLoadAction(delegate
			{
				this.AddScreen("SettingsCompatibility", new SettingsCompatibilityScreen());
			});
			this.AddLoadAction(delegate
			{
				this.AddScreen("SettingsAudio", new SettingsAudioScreen());
			});
			this.AddLoadAction(delegate
			{
				this.AddScreen("SettingsControls", new SettingsControlsScreen());
			});
			this.AddLoadAction(delegate
			{
				this.AddScreen("Play", new PlayScreen());
			});
			this.AddLoadAction(delegate
			{
				this.AddScreen("NewWorld", new NewWorldScreen());
			});
			this.AddLoadAction(delegate
			{
				this.AddScreen("ModifyWorld", new ModifyWorldScreen());
			});
			this.AddLoadAction(delegate
			{
				this.AddScreen("WorldOptions", new WorldOptionsScreen());
			});
			this.AddLoadAction(delegate
			{
				this.AddScreen("GameLoading", new GameLoadingScreen());
			});
			this.AddLoadAction(delegate
			{
				this.AddScreen("Game", new GameScreen());
			});
			this.AddLoadAction(delegate
			{
				this.AddScreen("ExternalContent", new ExternalContentScreen());
			});
			this.AddLoadAction(delegate
			{
				this.AddScreen("CommunityContent", new CommunityContentScreen());
			});
			this.AddLoadAction(delegate
			{
				this.AddScreen("Content", new ContentScreen());
			});
			this.AddLoadAction(delegate
			{
				this.AddScreen("ManageContent", new ManageContentScreen());
			});
			this.AddLoadAction(delegate
			{
				this.AddScreen("ModsManageContent", new ModsManageContentScreen());
			});
			this.AddLoadAction(delegate
			{
				this.AddScreen("ManageUser", new ManageUserScreen());
			});
			this.AddLoadAction(delegate
			{
				this.AddScreen("Players", new PlayersScreen());
			});
			this.AddLoadAction(delegate
			{
				this.AddScreen("Player", new PlayerScreen());
			});
			this.AddLoadAction(delegate
			{
				this.AddScreen("NetPlay", new NetPlayScreen());
			});
			this.AddLoadAction(delegate
			{
				this.AddScreen("NewNetPlay", new NewNetPlayScreen());
			});
			this.AddLoadAction(delegate
			{
				this.AddScreen("ServerConfig", new ServerConfigScreen());
			});
			this.AddLoadAction(delegate
			{
				this.AddScreen("RoomSettings", new RoomSettingsScreen());
			});
		}

		// Token: 0x06000A20 RID: 2592 RVA: 0x00067F67 File Offset: 0x00066167
		public void AddScreen(string name, Screen screen)
		{
			ScreensManager.AddScreen(name, screen);
		}

		// Token: 0x06000A21 RID: 2593 RVA: 0x00067F70 File Offset: 0x00066170
		private void AddLoadAction(Action action)
		{
			this.LoadingActoins.Add(action);
		}

		// Token: 0x06000A22 RID: 2594 RVA: 0x00067F7E File Offset: 0x0006617E
		public override void Leave()
		{
			LoadingScreen.LogList.ClearItems();
			Window.PresentationInterval = SettingsManager.PresentationInterval;
			ContentManager.Dispose("Textures/Gui/CandyRufusLogo");
			ContentManager.Dispose("Textures/Gui/EngineLogo");
		}

		// Token: 0x06000A23 RID: 2595 RVA: 0x00067FA8 File Offset: 0x000661A8
		public override void Enter(object[] parameters)
		{
			Window.PresentationInterval = 0;
			List<string> remove = new List<string>();
			foreach (KeyValuePair<string, Screen> screen in ScreensManager.m_screens)
			{
				if (screen.Value != this)
				{
					remove.Add(screen.Key);
				}
			}
			foreach (string screen2 in remove)
			{
				ScreensManager.m_screens.Remove(screen2);
			}
			this.InitActions();
			base.Enter(parameters);
		}

		// Token: 0x06000A24 RID: 2596 RVA: 0x00068068 File Offset: 0x00066268
		public override void Update()
		{
			if (base.Input.Back || base.Input.Cancel)
			{
				DialogsManager.ShowDialog(null, new MessageDialog(LanguageControl.Warning, "Quit?", LanguageControl.Ok, LanguageControl.No, delegate(MessageDialogButton vt)
				{
					if (vt == MessageDialogButton.Button1)
					{
						Environment.Exit(0);
						return;
					}
					DialogsManager.HideAllDialogs();
				}));
			}
			if (!ModsManager.GetAllowContinue())
			{
				return;
			}
			if (this.ModLoadingActoins.Count > 0)
			{
				try
				{
					this.ModLoadingActoins[0]();
					return;
				}
				catch (Exception e)
				{
					LoadingScreen.Error(e.Message);
					return;
				}
				finally
				{
					this.ModLoadingActoins.RemoveAt(0);
				}
			}
			if (this.LoadingActoins.Count > 0)
			{
				try
				{
					this.LoadingActoins[0]();
				}
				catch (Exception e2)
				{
					LoadingScreen.Error(e2.Message);
				}
				finally
				{
					this.LoadingActoins.RemoveAt(0);
				}
			}
		}

		// Token: 0x0400061C RID: 1564
		private List<Action> LoadingActoins = new List<Action>();

		// Token: 0x0400061D RID: 1565
		private List<Action> ModLoadingActoins = new List<Action>();

		// Token: 0x0400061E RID: 1566
		private CanvasWidget Canvas = new CanvasWidget();

		// Token: 0x0400061F RID: 1567
		private RectangleWidget Background = new RectangleWidget
		{
			FillColor = (SettingsManager.DisplayLog ? Color.Black : Color.White),
			OutlineThickness = 0f,
			DepthWriteEnabled = true
		};

		// Token: 0x04000620 RID: 1568
		private static ListPanelWidget LogList = new ListPanelWidget
		{
			Direction = LayoutDirection.Vertical,
			PlayClickSound = false
		};

		// Token: 0x0200058F RID: 1423
		public enum LogType
		{
			// Token: 0x04001EA1 RID: 7841
			Info,
			// Token: 0x04001EA2 RID: 7842
			Warning,
			// Token: 0x04001EA3 RID: 7843
			Error,
			// Token: 0x04001EA4 RID: 7844
			Advice
		}

		// Token: 0x02000590 RID: 1424
		private class LogItem
		{
			// Token: 0x06002D24 RID: 11556 RVA: 0x0015EB11 File Offset: 0x0015CD11
			public LogItem(LoadingScreen.LogType type, string log)
			{
				this.LogType = type;
				this.Message = log;
			}

			// Token: 0x04001EA5 RID: 7845
			public LoadingScreen.LogType LogType;

			// Token: 0x04001EA6 RID: 7846
			public string Message;
		}
	}
}
