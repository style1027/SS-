using System;
using System.Collections.Generic;
using System.Linq;
using System.Xml.Linq;
using Engine;
using Engine.Graphics;
using Engine.Input;
using Game.NetWork;
using Game.NetWork.Packages;
using GameEntitySystem;
using TemplatesDatabase;

namespace Game
{
	// Token: 0x02000195 RID: 405
	public class PlayerScreen : Screen
	{
		// Token: 0x06000A7C RID: 2684 RVA: 0x0006B06C File Offset: 0x0006926C
		public PlayerScreen()
		{
			XElement node = ContentManager.Get<XElement>("Screens/PlayerScreen", null);
			base.LoadContents(this, node);
			this.m_playerModel = this.Children.Find<PlayerModelWidget>("Model", true);
			this.m_playerClassButton = this.Children.Find<ButtonWidget>("PlayerClassButton", true);
			this.m_nameTextBox = this.Children.Find<TextBoxWidget>("Name", true);
			this.m_characterSkinLabel = this.Children.Find<LabelWidget>("CharacterSkinLabel", true);
			this.m_characterSkinButton = this.Children.Find<ButtonWidget>("CharacterSkinButton", true);
			this.m_controlsLabel = this.Children.Find<LabelWidget>("ControlsLabel", true);
			this.m_controlsButton = this.Children.Find<ButtonWidget>("ControlsButton", true);
			this.m_descriptionLabel = this.Children.Find<LabelWidget>("DescriptionLabel", true);
			this.m_addButton = this.Children.Find<ButtonWidget>("AddButton", true);
			this.m_addAnotherButton = this.Children.Find<ButtonWidget>("AddAnotherButton", true);
			this.m_deleteButton = this.Children.Find<ButtonWidget>("DeleteButton", true);
			this.m_playButton = this.Children.Find<ButtonWidget>("PlayButton", true);
			this.m_characterSkinsCache = new CharacterSkinsCache();
			this.m_playerModel.CharacterSkinsCache = this.m_characterSkinsCache;
			this.m_nameTextBox.FocusLost += delegate(TextBoxWidget <p0>)
			{
				if (this.VerifyName())
				{
					this.m_playerData.Name = this.m_nameTextBox.Text.Trim();
					return;
				}
				this.m_nameWasInvalid = true;
			};
		}

		// Token: 0x06000A7D RID: 2685 RVA: 0x0006B204 File Offset: 0x00069404
		public override void Enter(object[] parameters)
		{
			this.EnterTime = Time.RealTime;
			this.m_mode = (PlayerScreen.Mode)parameters[0];
			this.m_playerData = ((this.m_mode == PlayerScreen.Mode.Edit) ? ((PlayerData)parameters[1]) : new PlayerData((Project)parameters[1]));
			if (this.m_mode == PlayerScreen.Mode.Initial)
			{
				this.m_playerClassButton.IsEnabled = true;
				this.m_addButton.IsVisible = false;
				this.m_deleteButton.IsVisible = false;
				this.m_playButton.IsVisible = true;
				this.m_addAnotherButton.IsVisible = (this.m_playerData.SubsystemPlayers.PlayersData.Count < 3);
			}
			else if (this.m_mode == PlayerScreen.Mode.Add)
			{
				this.m_playerClassButton.IsEnabled = true;
				this.m_addButton.IsVisible = true;
				this.m_deleteButton.IsVisible = false;
				this.m_playButton.IsVisible = false;
				this.m_addAnotherButton.IsVisible = false;
			}
			else if (this.m_mode == PlayerScreen.Mode.Edit)
			{
				this.m_playerClassButton.IsEnabled = false;
				this.m_addButton.IsVisible = false;
				this.m_deleteButton.IsVisible = (this.m_playerData.SubsystemPlayers.PlayersData.Count > 1);
				this.m_playButton.IsVisible = false;
				this.m_addAnotherButton.IsVisible = false;
			}
			this.m_addAnotherButton.IsVisible &= (CommonLib.WorkType == WorkType.Local);
			this.m_deleteButton.IsVisible &= (CommonLib.WorkType != WorkType.Client);
		}

		// Token: 0x06000A7E RID: 2686 RVA: 0x0006B390 File Offset: 0x00069590
		public override void Leave()
		{
			this.m_characterSkinsCache.Clear();
			this.m_playerData = null;
		}

		// Token: 0x06000A7F RID: 2687 RVA: 0x0006B3A4 File Offset: 0x000695A4
		public override void Update()
		{
			if (this.m_mode == PlayerScreen.Mode.Edit && GameManager.Project != null)
			{
				GameManager.UpdateProject();
			}
			if (Time.RealTime - this.EnterTime > 120.0 && CommonLib.WorkType == WorkType.Client && CommonLib.Net.netManager.IsRunning)
			{
				CommonLib.Net.Stop("客户端主动关闭连接");
			}
			if (DialogsManager.Dialogs.Contains(this.m_fetchingPlayerDialog))
			{
				if (this.m_playerData.SubsystemPlayers.FindPlayerData((PlayerData p) => p.IsMainPlayer) != null)
				{
					DialogsManager.HideAllDialogs();
					ScreensManager.SwitchScreen("Game", new object[]
					{
						WorkType.Client
					});
				}
				return;
			}
			this.m_characterSkinsCache.GetTexture(this.m_playerData.CharacterSkinName);
			this.m_playerModel.PlayerClass = this.m_playerData.PlayerClass;
			this.m_playerModel.CharacterSkinName = this.m_playerData.CharacterSkinName;
			this.m_playerClassButton.Text = this.m_playerData.PlayerClass.ToString();
			if (!this.m_nameTextBox.HasFocus)
			{
				this.m_nameTextBox.Text = this.m_playerData.Name;
			}
			if (GameManager.Project != null)
			{
				SubsystemGameInfo gameInfo = GameManager.Project.FindSubsystem<SubsystemGameInfo>();
				if (gameInfo != null && gameInfo.WorldSettings.IsNeedCommunityLogin && !string.IsNullOrEmpty(SettingsManager.CommunityNickName))
				{
					this.m_nameTextBox.Text = SettingsManager.CommunityNickName;
					this.m_nameTextBox.IsEnabled = false;
				}
			}
			this.m_characterSkinLabel.Text = CharacterSkinsManager.GetDisplayName(this.m_playerData.CharacterSkinName);
			this.m_controlsLabel.Text = PlayerScreen.GetDeviceDisplayName((from id in this.m_inputDevices
			where (id & this.m_playerData.InputDevice) > WidgetInputDevice.None
			select id).FirstOrDefault<WidgetInputDevice>());
			ValuesDictionary valuesDictionary = DatabaseManager.FindValuesDictionaryForComponent(DatabaseManager.FindEntityValuesDictionary(this.m_playerData.GetEntityTemplateName(), true), typeof(ComponentCreature));
			string dy = valuesDictionary.GetValue<string>("Description");
			if (dy.StartsWith("[") && dy.EndsWith("]"))
			{
				string[] lp = dy.Substring(1, dy.Length - 2).Split(new string[]
				{
					":"
				}, StringSplitOptions.RemoveEmptyEntries);
				dy = LanguageControl.GetDatabase("Description", lp[1]);
			}
			this.m_descriptionLabel.Text = dy;
			if (this.m_playerClassButton.IsClicked)
			{
				this.m_playerData.PlayerClass = ((this.m_playerData.PlayerClass == PlayerClass.Male) ? PlayerClass.Female : PlayerClass.Male);
				this.m_playerData.RandomizeCharacterSkin();
				if (this.m_playerData.IsDefaultName)
				{
					this.m_playerData.ResetName();
				}
			}
			if (this.m_characterSkinButton.IsClicked)
			{
				CharacterSkinsManager.UpdateCharacterSkinsList();
				IEnumerable<string> items = CharacterSkinsManager.CharacterSkinsNames.Where(delegate(string n)
				{
					PlayerClass? playerClass = CharacterSkinsManager.GetPlayerClass(n);
					PlayerClass playerClass2 = this.m_playerData.PlayerClass;
					return (playerClass.GetValueOrDefault() == playerClass2 & playerClass != null) || CharacterSkinsManager.GetPlayerClass(n) == null;
				});
				ListSelectionDialog dialog = new ListSelectionDialog(LanguageControl.Get(PlayerScreen.fName, 1), items, 64f, delegate(object item)
				{
					XElement node = ContentManager.Get<XElement>("Widgets/CharacterSkinItem", null);
					ContainerWidget obj = (ContainerWidget)Widget.LoadWidget(this, node, null);
					Texture2D texture = this.m_characterSkinsCache.GetTexture((string)item);
					obj.Children.Find<LabelWidget>("CharacterSkinItem.Text", true).Text = CharacterSkinsManager.GetDisplayName((string)item);
					obj.Children.Find<LabelWidget>("CharacterSkinItem.Details", true).Text = string.Format("{0}x{1}", texture.Width, texture.Height);
					PlayerModelWidget playerModelWidget = obj.Children.Find<PlayerModelWidget>("CharacterSkinItem.Model", true);
					playerModelWidget.PlayerClass = this.m_playerData.PlayerClass;
					playerModelWidget.CharacterSkinTexture = texture;
					return obj;
				}, delegate(object item)
				{
					this.m_playerData.CharacterSkinName = (string)item;
					if (this.m_playerData.IsDefaultName)
					{
						this.m_playerData.ResetName();
					}
				});
				DialogsManager.ShowDialog(null, dialog);
			}
			if (this.m_controlsButton.IsClicked)
			{
				DialogsManager.ShowDialog(null, new ListSelectionDialog(LanguageControl.Get(PlayerScreen.fName, 2), this.m_inputDevices, 56f, (object d) => PlayerScreen.GetDeviceDisplayName((WidgetInputDevice)d), delegate(object d)
				{
					WidgetInputDevice widgetInputDevice = (WidgetInputDevice)d;
					this.m_playerData.InputDevice = widgetInputDevice;
					foreach (PlayerData playersDatum in this.m_playerData.SubsystemPlayers.PlayersData)
					{
						if (playersDatum != this.m_playerData && (playersDatum.InputDevice & widgetInputDevice) != WidgetInputDevice.None)
						{
							playersDatum.InputDevice &= ~widgetInputDevice;
						}
					}
				}));
			}
			if (this.m_addButton.IsClicked && this.VerifyName())
			{
				if (CommonLib.WorkType > WorkType.Local)
				{
					DialogsManager.Alert("不可进行操作", null);
				}
				else
				{
					this.m_playerData.SubsystemPlayers.AddPlayerData(this.m_playerData);
					ScreensManager.SwitchScreen("Players", new object[]
					{
						this.m_playerData.SubsystemPlayers
					});
				}
			}
			if (this.m_deleteButton.IsClicked)
			{
				if (CommonLib.WorkType == WorkType.Server)
				{
					DialogsManager.Confirm("你确定要踢出这个玩家吗", delegate(MessageDialogButton btn)
					{
						Client client = CommonLib.Net.GetClientByGUID(new Guid?(this.m_playerData.PlayerGUID));
						if (btn == MessageDialogButton.Button1)
						{
							CommonLib.Net.RemoveClient(client, null);
							return;
						}
						DialogsManager.HideAllDialogs();
					}, null);
				}
				else if (CommonLib.WorkType == WorkType.Client)
				{
					DialogsManager.Alert("不可进行操作", null);
				}
				else
				{
					DialogsManager.Confirm(LanguageControl.Get(PlayerScreen.fName, 3), delegate(MessageDialogButton btn)
					{
						if (btn == MessageDialogButton.Button1)
						{
							this.m_playerData.SubsystemPlayers.RemovePlayerData(this.m_playerData, true);
							ScreensManager.SwitchScreen("Players", new object[]
							{
								this.m_playerData.SubsystemPlayers
							});
						}
					}, null);
				}
			}
			if (this.m_playButton.IsClicked && this.VerifyName() && this.m_mode == PlayerScreen.Mode.Initial)
			{
				if (CommonLib.WorkType == WorkType.Client)
				{
					CommonLib.Net.QueuePackage(new PlayerDataPackage(this.m_playerData, PlayerDataPackage.DataType.Create));
					DialogsManager.ShowDialog(this, this.m_fetchingPlayerDialog);
				}
				else
				{
					this.m_playerData.SetMain();
					this.m_playerData.SubsystemPlayers.AddPlayerData(this.m_playerData);
					ScreensManager.SwitchScreen("Game", Array.Empty<object>());
				}
			}
			if (this.m_addAnotherButton.IsClicked && this.VerifyName())
			{
				this.m_playerData.SubsystemPlayers.AddPlayerData(this.m_playerData);
				ScreensManager.SwitchScreen("Player", new object[]
				{
					PlayerScreen.Mode.Initial,
					this.m_playerData.SubsystemPlayers.Project
				});
			}
			if ((base.Input.Back || base.Input.Cancel || this.Children.Find<ButtonWidget>("TopBar.Back", true).IsClicked) && this.VerifyName())
			{
				if (this.m_mode == PlayerScreen.Mode.Initial)
				{
					GameManager.SaveProject(true, true);
					GameManager.DisposeProject();
					CommonLib.Net.Stop(null);
					ScreensManager.SwitchScreen("MainMenu", Array.Empty<object>());
				}
				else if (this.m_mode == PlayerScreen.Mode.Add || this.m_mode == PlayerScreen.Mode.Edit)
				{
					ScreensManager.SwitchScreen("Players", new object[]
					{
						this.m_playerData.SubsystemPlayers
					});
				}
				if (this.m_mode == PlayerScreen.Mode.Edit)
				{
					CommonLib.Net.QueuePackage(new PlayerDataPackage(this.m_playerData, PlayerDataPackage.DataType.Modify));
				}
			}
			this.m_nameWasInvalid = false;
		}

		// Token: 0x06000A80 RID: 2688 RVA: 0x0006B970 File Offset: 0x00069B70
		public static string GetDeviceDisplayName(WidgetInputDevice device)
		{
			if (device <= WidgetInputDevice.GamePad2)
			{
				if (device == (WidgetInputDevice.Keyboard | WidgetInputDevice.Mouse))
				{
					return LanguageControl.Get(PlayerScreen.fName, 4);
				}
				if (device == WidgetInputDevice.GamePad1)
				{
					return LanguageControl.Get(PlayerScreen.fName, 5) + (GamePad.IsConnected(0) ? "" : LanguageControl.Get(PlayerScreen.fName, 9));
				}
				if (device == WidgetInputDevice.GamePad2)
				{
					return LanguageControl.Get(PlayerScreen.fName, 6) + (GamePad.IsConnected(1) ? "" : LanguageControl.Get(PlayerScreen.fName, 9));
				}
			}
			else
			{
				if (device == WidgetInputDevice.GamePad3)
				{
					return LanguageControl.Get(PlayerScreen.fName, 7) + (GamePad.IsConnected(2) ? "" : LanguageControl.Get(PlayerScreen.fName, 9));
				}
				if (device == WidgetInputDevice.GamePad4)
				{
					return LanguageControl.Get(PlayerScreen.fName, 8) + (GamePad.IsConnected(3) ? "" : LanguageControl.Get(PlayerScreen.fName, 9));
				}
				if (device == WidgetInputDevice.VrControllers)
				{
					return LanguageControl.Get(PlayerScreen.fName, 11) + (VrManager.IsVrAvailable ? "" : LanguageControl.Get(PlayerScreen.fName, 9));
				}
			}
			return LanguageControl.Get(PlayerScreen.fName, 10);
		}

		// Token: 0x06000A81 RID: 2689 RVA: 0x0006BAA5 File Offset: 0x00069CA5
		public bool VerifyName()
		{
			if (this.m_nameWasInvalid)
			{
				return false;
			}
			if (PlayerData.VerifyName(this.m_nameTextBox.Text.Trim()))
			{
				return true;
			}
			DialogsManager.Alert(LanguageControl.Get(PlayerScreen.fName, 12), null);
			return false;
		}

		// Token: 0x04000659 RID: 1625
		public PlayerData m_playerData;

		// Token: 0x0400065A RID: 1626
		public PlayerScreen.Mode m_mode;

		// Token: 0x0400065B RID: 1627
		public CharacterSkinsCache m_characterSkinsCache;

		// Token: 0x0400065C RID: 1628
		public bool m_nameWasInvalid;

		// Token: 0x0400065D RID: 1629
		public PlayerModelWidget m_playerModel;

		// Token: 0x0400065E RID: 1630
		public ButtonWidget m_playerClassButton;

		// Token: 0x0400065F RID: 1631
		public TextBoxWidget m_nameTextBox;

		// Token: 0x04000660 RID: 1632
		public LabelWidget m_characterSkinLabel;

		// Token: 0x04000661 RID: 1633
		public ButtonWidget m_characterSkinButton;

		// Token: 0x04000662 RID: 1634
		public LabelWidget m_controlsLabel;

		// Token: 0x04000663 RID: 1635
		public ButtonWidget m_controlsButton;

		// Token: 0x04000664 RID: 1636
		public LabelWidget m_descriptionLabel;

		// Token: 0x04000665 RID: 1637
		public ButtonWidget m_addButton;

		// Token: 0x04000666 RID: 1638
		public ButtonWidget m_addAnotherButton;

		// Token: 0x04000667 RID: 1639
		public ButtonWidget m_deleteButton;

		// Token: 0x04000668 RID: 1640
		public ButtonWidget m_playButton;

		// Token: 0x04000669 RID: 1641
		public static string fName = "PlayerScreen";

		// Token: 0x0400066A RID: 1642
		public double EnterTime;

		// Token: 0x0400066B RID: 1643
		public WidgetInputDevice[] m_inputDevices = new WidgetInputDevice[]
		{
			WidgetInputDevice.None,
			WidgetInputDevice.GamePad1,
			WidgetInputDevice.GamePad2,
			WidgetInputDevice.GamePad3,
			WidgetInputDevice.GamePad4
		};

		// Token: 0x0400066C RID: 1644
		private BusyDialog m_fetchingPlayerDialog = new BusyDialog("下载玩家...", null);

		// Token: 0x020005A7 RID: 1447
		public enum Mode
		{
			// Token: 0x04001F00 RID: 7936
			Initial,
			// Token: 0x04001F01 RID: 7937
			Add,
			// Token: 0x04001F02 RID: 7938
			Edit
		}
	}
}
