using System;
using Engine;
using GameEntitySystem;
using TemplatesDatabase;

namespace Game.NetWork.Packages
{
	// Token: 0x0200048F RID: 1167
	public class PlayerDataPackage : IPackage
	{
		// Token: 0x17000714 RID: 1812
		// (get) Token: 0x060028F3 RID: 10483 RVA: 0x00150F7C File Offset: 0x0014F17C
		public byte ID
		{
			get
			{
				return 25;
			}
		}

		// Token: 0x17000715 RID: 1813
		// (get) Token: 0x060028F4 RID: 10484 RVA: 0x00150F80 File Offset: 0x0014F180
		// (set) Token: 0x060028F5 RID: 10485 RVA: 0x00150F88 File Offset: 0x0014F188
		public Client To { get; set; }

		// Token: 0x17000716 RID: 1814
		// (get) Token: 0x060028F6 RID: 10486 RVA: 0x00150F91 File Offset: 0x0014F191
		// (set) Token: 0x060028F7 RID: 10487 RVA: 0x00150F99 File Offset: 0x0014F199
		public Client Except { get; set; }

		// Token: 0x17000717 RID: 1815
		// (get) Token: 0x060028F8 RID: 10488 RVA: 0x00150FA2 File Offset: 0x0014F1A2
		// (set) Token: 0x060028F9 RID: 10489 RVA: 0x00150FAA File Offset: 0x0014F1AA
		public Client From { get; set; }

		// Token: 0x17000718 RID: 1816
		// (get) Token: 0x060028FA RID: 10490 RVA: 0x00150FB3 File Offset: 0x0014F1B3
		public ClientState MinNeedState
		{
			get
			{
				return ClientState.Connected;
			}
		}

		// Token: 0x060028FB RID: 10491 RVA: 0x00150FB6 File Offset: 0x0014F1B6
		public PlayerDataPackage()
		{
		}

		// Token: 0x060028FC RID: 10492 RVA: 0x00150FC0 File Offset: 0x0014F1C0
		public PlayerDataPackage(PlayerData playerData, PlayerDataPackage.DataType dataType)
		{
			this.m_vd = new ValuesDictionary();
			this.m_type = dataType;
			this.m_playerName = playerData.Name;
			this.m_skinName = playerData.CharacterSkinName;
			this.m_playerGuid = playerData.PlayerGUID;
			this.m_playerClass = playerData.m_playerClass;
			playerData.Save(this.m_vd);
		}

		// Token: 0x060028FD RID: 10493 RVA: 0x00151021 File Offset: 0x0014F221
		public PlayerDataPackage(Guid guid, bool add)
		{
			this.m_type = (add ? PlayerDataPackage.DataType.AddNoMsg : PlayerDataPackage.DataType.RemoveNoMsg);
			this.m_playerGuid = guid;
		}

		// Token: 0x060028FE RID: 10494 RVA: 0x0015103D File Offset: 0x0014F23D
		public PlayerDataPackage(int time, string msg)
		{
			this.m_playerName = msg;
			this.m_type = PlayerDataPackage.DataType.CloseTime;
			this.m_visibility = time;
		}

		// Token: 0x060028FF RID: 10495 RVA: 0x0015105A File Offset: 0x0014F25A
		public PlayerDataPackage(TerrainUpdater.UpdateLocation updateLocation)
		{
			this.m_updateLocation = updateLocation;
			this.m_type = PlayerDataPackage.DataType.SetUpdateLocation;
		}

		// Token: 0x06002900 RID: 10496 RVA: 0x00151070 File Offset: 0x0014F270
		public void WriteData(PackageStreamWriter writer)
		{
			writer.WriteEnum<PlayerDataPackage.DataType>(this.m_type);
			switch (this.m_type)
			{
			case PlayerDataPackage.DataType.Create:
			case PlayerDataPackage.DataType.AddPlayer:
			{
				byte[] messagePack = this.m_vd.ToMessagePack();
				writer.WriteBuff(messagePack);
				return;
			}
			case PlayerDataPackage.DataType.Modify:
				writer.Write(this.m_playerGuid);
				writer.Write(this.m_playerName);
				writer.Write(this.m_skinName);
				writer.WriteEnum<PlayerClass>(this.m_playerClass);
				return;
			case PlayerDataPackage.DataType.Delete:
				break;
			case PlayerDataPackage.DataType.ClientKnownPlayer:
				writer.Write(this.m_playerGuid);
				return;
			case PlayerDataPackage.DataType.SetUpdateLocation:
				writer.Write(this.m_updateLocation.Center);
				writer.Write((ushort)this.m_updateLocation.ContentDistance);
				writer.Write((ushort)this.m_updateLocation.VisibilityDistance);
				writer.Write(this.m_updateLocation.LastChunksUpdateCenter);
				return;
			case PlayerDataPackage.DataType.CloseTime:
				writer.Write(this.m_visibility);
				writer.Write(this.m_playerName);
				return;
			case PlayerDataPackage.DataType.AddNoMsg:
			case PlayerDataPackage.DataType.RemoveNoMsg:
				writer.Write(this.m_playerGuid);
				break;
			case PlayerDataPackage.DataType.Bugle:
				writer.Write(this.m_bugleTitle);
				writer.Write(this.m_bugleContent);
				return;
			case PlayerDataPackage.DataType.Count:
				writer.Write(this.m_playerCount);
				return;
			default:
				return;
			}
		}

		// Token: 0x06002901 RID: 10497 RVA: 0x001511AC File Offset: 0x0014F3AC
		public void ReadData(PackageStreamReader reader)
		{
			this.m_type = reader.ReadEnum<PlayerDataPackage.DataType>();
			switch (this.m_type)
			{
			case PlayerDataPackage.DataType.Create:
			case PlayerDataPackage.DataType.AddPlayer:
			{
				byte[] messagePack = reader.ReadBuff();
				this.m_vd = new ValuesDictionary();
				this.m_vd.ApplyOverridesUseMessagePack(messagePack);
				return;
			}
			case PlayerDataPackage.DataType.Modify:
				this.m_playerGuid = reader.ReadGuid();
				this.m_playerName = reader.ReadString();
				this.m_skinName = reader.ReadString();
				this.m_playerClass = reader.ReadEnum<PlayerClass>();
				return;
			case PlayerDataPackage.DataType.Delete:
				break;
			case PlayerDataPackage.DataType.ClientKnownPlayer:
				this.m_playerGuid = reader.ReadGuid();
				return;
			case PlayerDataPackage.DataType.SetUpdateLocation:
				this.m_updateLocation = default(TerrainUpdater.UpdateLocation);
				this.m_updateLocation.Center = reader.ReadVector2();
				this.m_updateLocation.ContentDistance = (float)reader.ReadUInt16();
				this.m_updateLocation.VisibilityDistance = (float)reader.ReadUInt16();
				this.m_updateLocation.LastChunksUpdateCenter = reader.ReadVector2Nullable();
				return;
			case PlayerDataPackage.DataType.CloseTime:
				this.m_visibility = reader.ReadInt32();
				this.m_playerName = reader.ReadString();
				return;
			case PlayerDataPackage.DataType.AddNoMsg:
			case PlayerDataPackage.DataType.RemoveNoMsg:
				this.m_playerGuid = reader.ReadGuid();
				break;
			case PlayerDataPackage.DataType.Bugle:
				this.m_bugleTitle = reader.ReadString();
				this.m_bugleContent = reader.ReadString();
				return;
			case PlayerDataPackage.DataType.Count:
				this.m_playerCount = reader.ReadInt32();
				return;
			default:
				return;
			}
		}

		// Token: 0x06002902 RID: 10498 RVA: 0x001512FC File Offset: 0x0014F4FC
		public void Handle(ProjectNet projectNet, NetNode netNode, bool isServer)
		{
			SubsystemPlayers subsystemPlayers = projectNet.FindSubsystem<SubsystemPlayers>();
			switch (this.m_type)
			{
			case PlayerDataPackage.DataType.Create:
			{
				PlayerData playerData = new PlayerData(projectNet);
				playerData.Load(this.m_vd);
				subsystemPlayers.AddPlayerData(playerData);
				playerData.Name = PlayerData.CreateNewName(playerData.Name);
				netNode.QueuePackage(new PlayerDataPackage(playerData, PlayerDataPackage.DataType.AddPlayer));
				return;
			}
			case PlayerDataPackage.DataType.Modify:
			{
				PlayerData playerData2 = subsystemPlayers.FindPlayerData((PlayerData p) => p.PlayerGUID == this.m_playerGuid);
				if (playerData2 != null)
				{
					Client client = this.From;
					string name = PlayerData.SanitizeName(this.m_playerName);
					if (client != null && !string.IsNullOrEmpty(client.Nickname))
					{
						playerData2.Name = client.Nickname;
					}
					else if (!PlayerData.IsDuplicateName(name))
					{
						playerData2.Name = name;
					}
					playerData2.CharacterSkinName = this.m_skinName;
					playerData2.m_playerClass = this.m_playerClass;
					if (isServer)
					{
						netNode.QueuePackage(this);
						return;
					}
				}
				break;
			}
			case PlayerDataPackage.DataType.Delete:
				netNode.RemoveClient(this.From, null);
				return;
			case PlayerDataPackage.DataType.ClientKnownPlayer:
				break;
			case PlayerDataPackage.DataType.AddPlayer:
			{
				PlayerData playerData = new PlayerData(projectNet);
				playerData.Load(this.m_vd);
				subsystemPlayers.AddPlayerData(playerData);
				netNode.QueuePackage(new PlayerDataPackage(playerData, PlayerDataPackage.DataType.ClientKnownPlayer));
				return;
			}
			case PlayerDataPackage.DataType.SetUpdateLocation:
			{
				PlayerData player = subsystemPlayers.PlayersData.Find((PlayerData x) => x.Client == this.From);
				if (player != null)
				{
					TerrainUpdater updater = projectNet.FindSubsystem<SubsystemTerrain>().TerrainUpdater;
					updater.SetLastChunksUpdateCenter(player.PlayerIndex, this.m_updateLocation.LastChunksUpdateCenter);
					updater.SetUpdateLocation(player.PlayerIndex, this.m_updateLocation.Center, this.m_updateLocation.VisibilityDistance, this.m_updateLocation.ContentDistance);
					return;
				}
				break;
			}
			case PlayerDataPackage.DataType.CloseTime:
			{
				ComponentPlayer p3 = projectNet.FindSubsystem<SubsystemPlayers>().MainPlayer;
				if (p3 != null)
				{
					p3.ComponentGui.CloseTime = this.m_visibility;
					DialogsManager.ShowDialog(null, new MessageDialog("服务器关闭提醒", this.m_playerName, LanguageControl.Yes, LanguageControl.No, delegate(MessageDialogButton btn)
					{
						DialogsManager.HideAllDialogs();
					}));
					return;
				}
				break;
			}
			case PlayerDataPackage.DataType.AddNoMsg:
				projectNet.FindSubsystem<SubsystemPlayers>().NoMsgPlayerGuidList.Add(this.m_playerGuid.ToString());
				return;
			case PlayerDataPackage.DataType.RemoveNoMsg:
				projectNet.FindSubsystem<SubsystemPlayers>().NoMsgPlayerGuidList.Remove(this.m_playerGuid.ToString());
				break;
			case PlayerDataPackage.DataType.Bugle:
			{
				ComponentPlayer mainPlayer = projectNet.FindSubsystem<SubsystemPlayers>().MainPlayer;
				if (mainPlayer != null && (this.m_playerGuid == Guid.Empty || (this.m_playerGuid != Guid.Empty && mainPlayer.PlayerData.PlayerGUID == this.m_playerGuid)))
				{
					DialogsManager.HideAllDialogs();
					mainPlayer.ComponentHealth.IsInvulnerable = true;
					this.m_bugleContent = this.m_bugleContent.Replace("[n]", "\n").Replace("[e]", " ");
					DialogsManager.ShowDialog(null, new MessageDialog(this.m_bugleTitle, this.m_bugleContent, LanguageControl.Ok, null, delegate(MessageDialogButton btn)
					{
						DialogsManager.HideAllDialogs();
						mainPlayer.ComponentHealth.IsInvulnerable = false;
					}));
					return;
				}
				break;
			}
			case PlayerDataPackage.DataType.Count:
			{
				ComponentPlayer mainPlayer2 = projectNet.FindSubsystem<SubsystemPlayers>().MainPlayer;
				if (mainPlayer2 != null)
				{
					int clientPlayerCount = projectNet.FindSubsystem<SubsystemPlayers>().PlayersData.Count;
					Log.Information(string.Format("隐身测试，服务端人数：{0}; 客户端人数：{1}", this.m_playerCount, clientPlayerCount));
					if (clientPlayerCount != this.m_playerCount)
					{
						ScreensManager.SwitchScreen("NetPlay", Array.Empty<object>());
						GameManager.DisposeProject();
						CommonLib.Net.Stop(null);
						DialogsManager.ShowDialog(null, new MessageDialog("连接异常", "检测到玩家人数异常，请重新连接服务器", LanguageControl.Ok, null, delegate(MessageDialogButton btn)
						{
						}));
						return;
					}
				}
				break;
			}
			default:
				return;
			}
		}

		// Token: 0x04001B2C RID: 6956
		public int m_visibility;

		// Token: 0x04001B2D RID: 6957
		public ValuesDictionary m_vd;

		// Token: 0x04001B2E RID: 6958
		public Guid m_playerGuid;

		// Token: 0x04001B2F RID: 6959
		public string m_playerName;

		// Token: 0x04001B30 RID: 6960
		public string m_skinName;

		// Token: 0x04001B31 RID: 6961
		public PlayerClass m_playerClass;

		// Token: 0x04001B32 RID: 6962
		public PlayerDataPackage.DataType m_type;

		// Token: 0x04001B33 RID: 6963
		public EntityDataList m_entity;

		// Token: 0x04001B34 RID: 6964
		public TerrainUpdater.UpdateLocation m_updateLocation;

		// Token: 0x04001B35 RID: 6965
		public string m_bugleTitle;

		// Token: 0x04001B36 RID: 6966
		public string m_bugleContent;

		// Token: 0x04001B37 RID: 6967
		public int m_playerCount;

		// Token: 0x020007A1 RID: 1953
		public enum DataType
		{
			// Token: 0x0400258C RID: 9612
			Create,
			// Token: 0x0400258D RID: 9613
			Modify,
			// Token: 0x0400258E RID: 9614
			Delete,
			// Token: 0x0400258F RID: 9615
			ClientKnownPlayer,
			// Token: 0x04002590 RID: 9616
			AddPlayer,
			// Token: 0x04002591 RID: 9617
			SetUpdateLocation,
			// Token: 0x04002592 RID: 9618
			CloseTime,
			// Token: 0x04002593 RID: 9619
			AddNoMsg,
			// Token: 0x04002594 RID: 9620
			RemoveNoMsg,
			// Token: 0x04002595 RID: 9621
			Bugle,
			// Token: 0x04002596 RID: 9622
			Count
		}
	}
}
