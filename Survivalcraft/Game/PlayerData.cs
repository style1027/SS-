using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using Engine;
using Game.NetWork;
using Game.NetWork.Packages;
using Game.Server.Event;
using GameEntitySystem;
using TemplatesDatabase;

namespace Game
{
	// Token: 0x02000323 RID: 803
	public class PlayerData : IDisposable
	{
		// Token: 0x17000369 RID: 873
		// (get) Token: 0x06001A89 RID: 6793 RVA: 0x000F5E78 File Offset: 0x000F4078
		public Project Project
		{
			get
			{
				return this.m_project;
			}
		}

		// Token: 0x1700036A RID: 874
		// (get) Token: 0x06001A8A RID: 6794 RVA: 0x000F5E80 File Offset: 0x000F4080
		public Client Client
		{
			get
			{
				return CommonLib.Net.GetClientByGUID(new Guid?(this.PlayerGUID));
			}
		}

		// Token: 0x1700036B RID: 875
		// (get) Token: 0x06001A8B RID: 6795 RVA: 0x000F5E98 File Offset: 0x000F4098
		public byte? ClientId
		{
			get
			{
				Client client = this.Client;
				if (client == null)
				{
					return null;
				}
				return new byte?(client.ID);
			}
		}

		// Token: 0x1700036C RID: 876
		// (get) Token: 0x06001A8C RID: 6796 RVA: 0x000F5EC3 File Offset: 0x000F40C3
		public bool IsMainPlayer
		{
			get
			{
				return this.m_isMainPlayer;
			}
		}

		// Token: 0x1700036D RID: 877
		// (get) Token: 0x06001A8D RID: 6797 RVA: 0x000F5ECB File Offset: 0x000F40CB
		// (set) Token: 0x06001A8E RID: 6798 RVA: 0x000F5ED3 File Offset: 0x000F40D3
		public int PlayerIndex { get; set; }

		// Token: 0x1700036E RID: 878
		// (get) Token: 0x06001A8F RID: 6799 RVA: 0x000F5EDC File Offset: 0x000F40DC
		// (set) Token: 0x06001A90 RID: 6800 RVA: 0x000F5EE4 File Offset: 0x000F40E4
		public SubsystemGameWidgets SubsystemGameWidgets { get; set; }

		// Token: 0x1700036F RID: 879
		// (get) Token: 0x06001A91 RID: 6801 RVA: 0x000F5EED File Offset: 0x000F40ED
		// (set) Token: 0x06001A92 RID: 6802 RVA: 0x000F5EF5 File Offset: 0x000F40F5
		public SubsystemPlayers SubsystemPlayers { get; set; }

		// Token: 0x17000370 RID: 880
		// (get) Token: 0x06001A93 RID: 6803 RVA: 0x000F5EFE File Offset: 0x000F40FE
		// (set) Token: 0x06001A94 RID: 6804 RVA: 0x000F5F06 File Offset: 0x000F4106
		public ComponentPlayer ComponentPlayer { get; set; }

		// Token: 0x17000371 RID: 881
		// (get) Token: 0x06001A95 RID: 6805 RVA: 0x000F5F0F File Offset: 0x000F410F
		// (set) Token: 0x06001A96 RID: 6806 RVA: 0x000F5F17 File Offset: 0x000F4117
		public GameWidget GameWidget { get; set; }

		// Token: 0x17000372 RID: 882
		// (get) Token: 0x06001A97 RID: 6807 RVA: 0x000F5F20 File Offset: 0x000F4120
		// (set) Token: 0x06001A98 RID: 6808 RVA: 0x000F5F28 File Offset: 0x000F4128
		public Vector3 SpawnPosition { get; set; }

		// Token: 0x17000373 RID: 883
		// (get) Token: 0x06001A99 RID: 6809 RVA: 0x000F5F31 File Offset: 0x000F4131
		// (set) Token: 0x06001A9A RID: 6810 RVA: 0x000F5F39 File Offset: 0x000F4139
		public double FirstSpawnTime { get; set; }

		// Token: 0x17000374 RID: 884
		// (get) Token: 0x06001A9B RID: 6811 RVA: 0x000F5F42 File Offset: 0x000F4142
		// (set) Token: 0x06001A9C RID: 6812 RVA: 0x000F5F4A File Offset: 0x000F414A
		public double LastSpawnTime { get; set; }

		// Token: 0x17000375 RID: 885
		// (get) Token: 0x06001A9D RID: 6813 RVA: 0x000F5F53 File Offset: 0x000F4153
		// (set) Token: 0x06001A9E RID: 6814 RVA: 0x000F5F5B File Offset: 0x000F415B
		public int SpawnsCount { get; set; }

		// Token: 0x17000376 RID: 886
		// (get) Token: 0x06001A9F RID: 6815 RVA: 0x000F5F64 File Offset: 0x000F4164
		// (set) Token: 0x06001AA0 RID: 6816 RVA: 0x000F5F6C File Offset: 0x000F416C
		public string Name
		{
			get
			{
				return this.m_name;
			}
			set
			{
				if (value != this.m_name)
				{
					this.m_name = value;
					this.IsDefaultName = false;
				}
			}
		}

		// Token: 0x17000377 RID: 887
		// (get) Token: 0x06001AA1 RID: 6817 RVA: 0x000F5F8A File Offset: 0x000F418A
		// (set) Token: 0x06001AA2 RID: 6818 RVA: 0x000F5F92 File Offset: 0x000F4192
		public bool IsDefaultName { get; set; }

		// Token: 0x17000378 RID: 888
		// (get) Token: 0x06001AA3 RID: 6819 RVA: 0x000F5F9B File Offset: 0x000F419B
		// (set) Token: 0x06001AA4 RID: 6820 RVA: 0x000F5FA4 File Offset: 0x000F41A4
		public PlayerClass PlayerClass
		{
			get
			{
				return this.m_playerClass;
			}
			set
			{
				if (this.SubsystemPlayers.PlayersData.Contains(this))
				{
					throw new InvalidOperationException(LanguageControl.Get(PlayerData.fName, 1));
				}
				this.m_playerClass = value;
			}
		}

		// Token: 0x17000379 RID: 889
		// (get) Token: 0x06001AA5 RID: 6821 RVA: 0x000F5FDF File Offset: 0x000F41DF
		// (set) Token: 0x06001AA6 RID: 6822 RVA: 0x000F5FE7 File Offset: 0x000F41E7
		public float Level { get; set; }

		// Token: 0x1700037A RID: 890
		// (get) Token: 0x06001AA7 RID: 6823 RVA: 0x000F5FF0 File Offset: 0x000F41F0
		// (set) Token: 0x06001AA8 RID: 6824 RVA: 0x000F5FF8 File Offset: 0x000F41F8
		public string CharacterSkinName { get; set; }

		// Token: 0x1700037B RID: 891
		// (get) Token: 0x06001AA9 RID: 6825 RVA: 0x000F6001 File Offset: 0x000F4201
		// (set) Token: 0x06001AAA RID: 6826 RVA: 0x000F6009 File Offset: 0x000F4209
		public WidgetInputDevice InputDevice { get; set; }

		// Token: 0x1700037C RID: 892
		// (get) Token: 0x06001AAB RID: 6827 RVA: 0x000F6012 File Offset: 0x000F4212
		public bool IsReadyForPlaying
		{
			get
			{
				return this.m_stateMachine.CurrentState == "Playing" || this.m_stateMachine.CurrentState == "PlayerDead";
			}
		}

		// Token: 0x1700037D RID: 893
		// (get) Token: 0x06001AAC RID: 6828 RVA: 0x000F6044 File Offset: 0x000F4244
		public bool ServerMaster
		{
			get
			{
				return CommonLib.WorkType == WorkType.Server && CommonLib.Net.Clients != null && CommonLib.Net.Clients.Count > 0 && this.Client == CommonLib.Net.Clients.FirstOrDefault<KeyValuePair<int, Client>>().Value;
			}
		}

		// Token: 0x06001AAD RID: 6829 RVA: 0x000F609C File Offset: 0x000F429C
		public PlayerData(Guid guid, string name)
		{
			this.PlayerGUID = guid;
			this.Name = name;
		}

		// Token: 0x06001AAE RID: 6830 RVA: 0x000F60F4 File Offset: 0x000F42F4
		public PlayerData(Project project)
		{
			this.m_project = project;
			this.SubsystemPlayers = project.FindSubsystem<SubsystemPlayers>(true);
			this.SubsystemGameWidgets = project.FindSubsystem<SubsystemGameWidgets>(true);
			this.m_subsystemTerrain = project.FindSubsystem<SubsystemTerrain>(true);
			this.m_subsystemGameInfo = project.FindSubsystem<SubsystemGameInfo>(true);
			this.m_subsystemSky = project.FindSubsystem<SubsystemSky>(true);
			this.m_playerClass = PlayerClass.Male;
			this.Level = 1f;
			this.FirstSpawnTime = -1.0;
			this.LastSpawnTime = -1.0;
			this.RandomizeCharacterSkin();
			this.ResetName();
			this.InputDevice = WidgetInputDevice.None;
			this.m_stateMachine.AddState("FirstUpdate", null, delegate
			{
				if ((CommonLib.WorkType != WorkType.Local && CommonLib.Net.GetClientByGUID(new Guid?(this.PlayerGUID)) == null) || (CommonLib.WorkType == WorkType.Local && !this.IsMainPlayer))
				{
					this.m_stateMachine.TransitionTo("MakePlayerOffline");
					return;
				}
				if (this.ComponentPlayer != null)
				{
					this.UpdateSpawnDialog(string.Format(LanguageControl.Get(PlayerData.fName, 4), this.Name, MathUtils.Floor(this.Level)), null, 0f, true);
					this.m_stateMachine.TransitionTo("WaitForTerrain");
					return;
				}
				this.m_stateMachine.TransitionTo("PrepareSpawn");
			}, null);
			this.m_stateMachine.AddState("MakePlayerOffline", delegate
			{
				AsyncDispatcher.Dispatch(delegate()
				{
					this.SubsystemPlayers.MakePlayerOffline(this.PlayerGUID, false);
				});
			}, null, null);
			this.m_stateMachine.AddState("PrepareSpawn", delegate
			{
				if (this.SpawnPosition == Vector3.Zero)
				{
					if (CommonLib.WorkType != WorkType.Local && this.m_subsystemGameInfo.WorldSettings.RandomSpawnPosition)
					{
						this.SubsystemPlayers.GlobalSpawnPosition = Vector3.Zero;
					}
					if (this.SubsystemPlayers.GlobalSpawnPosition == Vector3.Zero)
					{
						PlayerData playerData = this.SubsystemPlayers.PlayersData.FirstOrDefault((PlayerData pd) => pd.SpawnPosition != Vector3.Zero);
						if (playerData != null && CommonLib.WorkType == WorkType.Local)
						{
							this.SpawnPosition = playerData.SpawnPosition;
							this.m_spawnMode = PlayerData.SpawnMode.InitialNoIntro;
						}
						else
						{
							this.SpawnPosition = this.m_subsystemTerrain.TerrainContentsGenerator.FindCoarseSpawnPosition();
							this.m_spawnMode = ((CommonLib.WorkType == WorkType.Server) ? PlayerData.SpawnMode.InitialNoIntro : PlayerData.SpawnMode.InitialIntro);
						}
						this.SubsystemPlayers.GlobalSpawnPosition = this.SpawnPosition;
					}
					else
					{
						this.SpawnPosition = this.SubsystemPlayers.GlobalSpawnPosition;
						this.m_spawnMode = PlayerData.SpawnMode.InitialNoIntro;
					}
				}
				else
				{
					this.m_spawnMode = PlayerData.SpawnMode.Respawn;
				}
				if (this.m_spawnMode == PlayerData.SpawnMode.Respawn)
				{
					if (CommonLib.WorkType != WorkType.Client)
					{
						this.UpdateSpawnDialog(string.Format(LanguageControl.Get(PlayerData.fName, 2), this.Name, MathUtils.Floor(this.Level)), LanguageControl.Get(PlayerData.fName, 3), 0f, true);
					}
					else
					{
						this.UpdateSpawnDialog(string.Format("连接{0}的世界中 (等级 {1})", this.Name, MathUtils.Floor(this.Level)), LanguageControl.Get(PlayerData.fName, 3), 0f, true);
					}
				}
				else
				{
					this.UpdateSpawnDialog(string.Format(LanguageControl.Get(PlayerData.fName, 4), this.Name, MathUtils.Floor(this.Level)), null, 0f, true);
				}
				if (CommonLib.WorkType != WorkType.Client || this.IsMainPlayer)
				{
					this.m_subsystemTerrain.TerrainUpdater.SetUpdateLocation(this.PlayerIndex, this.SpawnPosition.XZ, 0f, 64f);
				}
				this.m_terrainWaitStartTime = Time.FrameStartTime;
			}, delegate
			{
				if (Time.PeriodicEvent(0.1, 0.0))
				{
					float updateProgress2 = this.m_subsystemTerrain.TerrainUpdater.GetUpdateProgress(this.PlayerIndex, 0f, 64f);
					this.UpdateSpawnDialog(null, null, 0.5f * updateProgress2, false);
					if (updateProgress2 >= 1f || Time.FrameStartTime - this.m_terrainWaitStartTime >= 15.0)
					{
						switch (this.m_spawnMode)
						{
						case PlayerData.SpawnMode.InitialIntro:
							this.SpawnPosition = this.FindIntroSpawnPosition(this.SpawnPosition.XZ);
							break;
						case PlayerData.SpawnMode.InitialNoIntro:
							this.SpawnPosition = this.FindNoIntroSpawnPosition(this.SpawnPosition, false);
							break;
						case PlayerData.SpawnMode.Respawn:
							this.SpawnPosition = this.FindNoIntroSpawnPosition(this.SpawnPosition, true);
							break;
						default:
							throw new InvalidOperationException(LanguageControl.Get(PlayerData.fName, 5));
						}
						this.m_stateMachine.TransitionTo("WaitForTerrain");
					}
				}
			}, null);
			this.m_stateMachine.AddState("WaitForTerrain", delegate
			{
				this.m_terrainWaitStartTime = Time.FrameStartTime;
				Vector2 center = (this.ComponentPlayer != null) ? this.ComponentPlayer.ComponentBody.Position.XZ : this.SpawnPosition.XZ;
				if (this.ClientCachePosition != null)
				{
					center = this.ClientCachePosition.Value.XZ;
					this.ClientCachePosition = null;
				}
				if (CommonLib.WorkType != WorkType.Client || this.IsMainPlayer)
				{
					this.m_subsystemTerrain.TerrainUpdater.SetUpdateLocation(this.PlayerIndex, center, MathUtils.Min((float)SettingsManager.VisibilityRange, 32f), 0f);
				}
			}, delegate
			{
				if (Time.PeriodicEvent(0.1, 0.0))
				{
					float updateProgress = this.m_subsystemTerrain.TerrainUpdater.GetUpdateProgress(this.PlayerIndex, MathUtils.Min((float)SettingsManager.VisibilityRange, 64f), 0f);
					this.UpdateSpawnDialog(null, null, 0.5f + 0.5f * updateProgress, false);
					if ((updateProgress >= 1f && Time.FrameStartTime - this.m_terrainWaitStartTime > 2.0) || Time.FrameStartTime - this.m_terrainWaitStartTime >= 15.0)
					{
						if (this.ComponentPlayer == null || this.ComponentPlayer.PlayerData.PlayerGUID == Guid.Empty)
						{
							if (CommonLib.WorkType == WorkType.Client)
							{
								this.m_stateMachine.TransitionTo("WaitForPlayerEntity");
								return;
							}
							this.SpawnPlayer(this.SpawnPosition, this.m_spawnMode);
						}
						this.m_stateMachine.TransitionTo("Playing");
					}
				}
			}, null);
			this.m_stateMachine.AddState("WaitForPlayerEntity", null, delegate
			{
				this.UpdateSpawnDialog("等待服务器响应玩家实体", null, 0f, false);
				if (Time.PeriodicEvent(0.1, 0.0) && this.ComponentPlayer != null)
				{
					this.m_stateMachine.TransitionTo("Playing");
				}
			}, null);
			this.m_stateMachine.AddState("Playing", delegate
			{
				this.HideSpawnDialog();
				if (CommonLib.WorkType == WorkType.Client)
				{
					CommonLib.Net.QueuePackage(new ClientPackage(CommonLib.Net.Self.ID, ClientState.Playing));
				}
			}, delegate
			{
				if (this.ComponentPlayer == null)
				{
					this.m_stateMachine.TransitionTo("PrepareSpawn");
				}
				else if (this.m_playerDeathTime != null)
				{
					this.m_stateMachine.TransitionTo("PlayerDead");
				}
				else if (this.ComponentPlayer.ComponentHealth.Health <= 0f)
				{
					this.m_playerDeathTime = new double?(Time.RealTime);
				}
				if (!this.IsMainPlayer && CommonLib.WorkType != WorkType.Client && !this.isSetStatus)
				{
					if (this.Client != null && this.Client.State != ClientState.Playing)
					{
						this.ComponentPlayer.ComponentHealth.IsInvulnerable = true;
						return;
					}
					this.isSetStatus = true;
					if (this.m_subsystemGameInfo.WorldSettings.GameMode != GameMode.Creative)
					{
						this.ComponentPlayer.ComponentHealth.IsInvulnerable = false;
					}
				}
			}, null);
			this.m_stateMachine.AddState("PlayerDead", delegate
			{
				this.isSetStatus = false;
				ModsManager.HookAction("OnPlayerDead", delegate(ModLoader modLoader)
				{
					modLoader.OnPlayerDead(this);
					return false;
				});
			}, delegate
			{
				if (CommonLib.WorkType != WorkType.Client && !this.IsMainPlayer)
				{
					Vector2 vector = (this.ComponentPlayer != null) ? this.ComponentPlayer.ComponentBody.Position.XZ : this.SpawnPosition.XZ;
				}
				if (CommonLib.WorkType == WorkType.Client && !this.IsMainPlayer)
				{
					this.NetRestart();
					this.m_stateMachine.TransitionTo("PrepareSpawn");
					return;
				}
				if (this.ComponentPlayer == null)
				{
					if (this.IsDead && this.readyToRestart)
					{
						this.IsDead = false;
						this.readyToRestart = false;
						this.m_stateMachine.TransitionTo("PrepareSpawn");
						return;
					}
				}
				else if ((this.IsMainPlayer && Time.RealTime - this.m_playerDeathTime.Value > 1.5 && !DialogsManager.HasDialogs(this.ComponentPlayer.GuiWidget) && this.ComponentPlayer.GameWidget.Input.Any) || this.readyToRestart)
				{
					if (CommonLib.WorkType == WorkType.Client && this.IsMainPlayer)
					{
						CommonLib.Net.QueuePackage(new ComponentPlayerPackage(this, ComponentPlayerPackage.PlayerAction.Restart));
					}
					this.IsDead = true;
					this.readyToRestart = true;
					this.NetRestart();
				}
			}, null);
		}

		// Token: 0x06001AAF RID: 6831 RVA: 0x000F62C8 File Offset: 0x000F44C8
		public void NetRestart()
		{
			if (this.m_subsystemGameInfo.WorldSettings.GameMode == GameMode.Cruel)
			{
				this.m_stateMachine.TransitionTo(null);
				DialogsManager.ShowDialog(this.ComponentPlayer.GuiWidget, new MessageDialog("提示", "你已在残酷模式死亡，不可复活！", LanguageControl.Yes, LanguageControl.No, delegate(MessageDialogButton btn)
				{
					CommonLib.Net.StopImmediate();
				}));
				return;
			}
			if (!this.m_subsystemGameInfo.WorldSettings.IsAdventureRespawnAllowed)
			{
				this.m_stateMachine.TransitionTo(null);
				DialogsManager.ShowDialog(this.ComponentPlayer.GuiWidget, new MessageDialog("提示", "服务器禁止了玩家重生！", LanguageControl.Yes, LanguageControl.No, delegate(MessageDialogButton btn)
				{
					CommonLib.Net.StopImmediate();
				}));
				return;
			}
			if (this.m_subsystemGameInfo.WorldSettings.GameMode == GameMode.Adventure && !this.m_subsystemGameInfo.WorldSettings.IsAdventureRespawnAllowed)
			{
				ScreensManager.SwitchScreen("GameLoading", new object[]
				{
					GameManager.WorldInfo,
					"AdventureRestart"
				});
				return;
			}
			this.m_project.RemoveEntity(this.ComponentPlayer.Entity, true);
		}

		// Token: 0x06001AB0 RID: 6832 RVA: 0x000F6401 File Offset: 0x000F4601
		public void ResetState()
		{
			this.ComponentPlayer = null;
			this.m_gameWidget = null;
			this.m_stateMachine.TransitionTo("FirstUpdate");
		}

		// Token: 0x06001AB1 RID: 6833 RVA: 0x000F6421 File Offset: 0x000F4621
		public void SetMain()
		{
			this.m_isMainPlayer = true;
		}

		// Token: 0x06001AB2 RID: 6834 RVA: 0x000F642A File Offset: 0x000F462A
		public void Dispose()
		{
			this.HideSpawnDialog();
		}

		// Token: 0x06001AB3 RID: 6835 RVA: 0x000F6434 File Offset: 0x000F4634
		public void RandomizeCharacterSkin()
		{
			Game.Random random = new Game.Random();
			CharacterSkinsManager.UpdateCharacterSkinsList();
			string[] array = CharacterSkinsManager.CharacterSkinsNames.Where(delegate(string n)
			{
				if (CharacterSkinsManager.IsBuiltIn(n))
				{
					PlayerClass? playerClass = CharacterSkinsManager.GetPlayerClass(n);
					PlayerClass playerClass2 = this.m_playerClass;
					return playerClass.GetValueOrDefault() == playerClass2 & playerClass != null;
				}
				return false;
			}).ToArray<string>();
			string[] second = (from pd in this.SubsystemPlayers.PlayersData
			select pd.CharacterSkinName).ToArray<string>();
			string[] array2 = array.Except(second).ToArray<string>();
			this.CharacterSkinName = ((array2.Length != 0) ? array2[random.Int(0, array2.Length - 1)] : array[random.Int(0, array.Length - 1)]);
		}

		// Token: 0x06001AB4 RID: 6836 RVA: 0x000F64DC File Offset: 0x000F46DC
		public void ResetName()
		{
			this.m_name = CharacterSkinsManager.GetDisplayName(this.CharacterSkinName);
			this.IsDefaultName = true;
		}

		// Token: 0x06001AB5 RID: 6837 RVA: 0x000F64F6 File Offset: 0x000F46F6
		public static bool VerifyName(string name)
		{
			return name.Length != 0;
		}

		// Token: 0x06001AB6 RID: 6838 RVA: 0x000F6503 File Offset: 0x000F4703
		public void Update()
		{
			this.m_stateMachine.Update();
		}

		// Token: 0x06001AB7 RID: 6839 RVA: 0x000F6510 File Offset: 0x000F4710
		public void Load(ValuesDictionary valuesDictionary)
		{
			this.SpawnPosition = valuesDictionary.GetValue<Vector3>("SpawnPosition", Vector3.Zero);
			this.FirstSpawnTime = valuesDictionary.GetValue<double>("FirstSpawnTime", 0.0);
			this.LastSpawnTime = valuesDictionary.GetValue<double>("LastSpawnTime", 0.0);
			this.SpawnsCount = valuesDictionary.GetValue<int>("SpawnsCount", 0);
			this.Name = valuesDictionary.GetValue<string>("Name", "Walter");
			this.PlayerGUID = valuesDictionary.GetValue<Guid>("PlayerGUID", CommonLib.Net.Self.GUID);
			this.PlayerClass = valuesDictionary.GetValue<PlayerClass>("PlayerClass", PlayerClass.Male);
			this.Level = valuesDictionary.GetValue<float>("Level", 1f);
			this.CharacterSkinName = valuesDictionary.GetValue<string>("CharacterSkinName", CharacterSkinsManager.CharacterSkinsNames[0]);
			this.InputDevice = valuesDictionary.GetValue<WidgetInputDevice>("InputDevice", this.InputDevice);
			this.GroupKey = valuesDictionary.GetValue<string>("GroupKey", this.GroupKey);
			this.ServerManager = valuesDictionary.GetValue<bool>("ServerManager", this.ServerManager);
			this.m_stateMachine.TransitionTo("FirstUpdate");
			this.m_isMainPlayer = (this.PlayerGUID == CommonLib.Net.Self.GUID);
			if (this.IsMainPlayer && CommonLib.WorkType == WorkType.Server)
			{
				this.ServerManager = true;
			}
			Client client = this.Client;
			if (client != null && !string.IsNullOrEmpty(client.Nickname))
			{
				this.Name = client.Nickname;
			}
		}

		// Token: 0x06001AB8 RID: 6840 RVA: 0x000F66AC File Offset: 0x000F48AC
		public void Save(ValuesDictionary valuesDictionary)
		{
			valuesDictionary.SetValue<Vector3>("SpawnPosition", this.SpawnPosition);
			valuesDictionary.SetValue<double>("FirstSpawnTime", this.FirstSpawnTime);
			valuesDictionary.SetValue<double>("LastSpawnTime", this.LastSpawnTime);
			valuesDictionary.SetValue<int>("SpawnsCount", this.SpawnsCount);
			valuesDictionary.SetValue<string>("Name", this.Name);
			valuesDictionary.SetValue<Guid>("PlayerGUID", this.PlayerGUID);
			valuesDictionary.SetValue<PlayerClass>("PlayerClass", this.PlayerClass);
			valuesDictionary.SetValue<float>("Level", this.Level);
			valuesDictionary.SetValue<string>("CharacterSkinName", this.CharacterSkinName);
			valuesDictionary.SetValue<WidgetInputDevice>("InputDevice", this.InputDevice);
			valuesDictionary.SetValue<bool>("ServerManager", this.ServerManager);
			valuesDictionary.SetValue<string>("GroupKey", this.GroupKey);
		}

		// Token: 0x06001AB9 RID: 6841 RVA: 0x000F6785 File Offset: 0x000F4985
		public void WaitEntityAdded()
		{
			this.m_stateMachine.TransitionTo("WaitForPlayerEntity");
		}

		// Token: 0x06001ABA RID: 6842 RVA: 0x000F6798 File Offset: 0x000F4998
		public bool IsInGroup(Guid playerGuid)
		{
			SubsystemPlayers.Group v;
			return this.GroupKey != string.Empty && this.Project.FindSubsystem<SubsystemPlayers>().ServerGroups.TryGetValue(this.GroupKey, out v) && v.members.Contains(playerGuid);
		}

		// Token: 0x06001ABB RID: 6843 RVA: 0x000F67E4 File Offset: 0x000F49E4
		public void OnEntityAdded(Entity entity)
		{
			ComponentPlayer componentPlayer = entity.FindComponent<ComponentPlayer>();
			if (componentPlayer != null && componentPlayer.PlayerData == this)
			{
				this.ComponentPlayer = componentPlayer;
				this.GameWidget.ActiveCamera = this.GameWidget.FindCamera<FppCamera>(true);
				this.GameWidget.Target = componentPlayer;
				if (this.FirstSpawnTime < 0.0)
				{
					this.FirstSpawnTime = this.m_subsystemGameInfo.TotalElapsedGameTime;
				}
				if (CommonLib.WorkType == WorkType.Client && this.IsMainPlayer && this.m_stateMachine.CurrentState == "PrepareSpawn")
				{
					this.ClientCachePosition = new Vector3?(this.ComponentPlayer.ComponentBody.Position);
					this.m_stateMachine.TransitionTo("WaitForTerrain");
				}
			}
		}

		// Token: 0x14000019 RID: 25
		// (add) Token: 0x06001ABC RID: 6844 RVA: 0x000F68A8 File Offset: 0x000F4AA8
		// (remove) Token: 0x06001ABD RID: 6845 RVA: 0x000F68E0 File Offset: 0x000F4AE0
		public event Action EntityRemoved;

		// Token: 0x06001ABE RID: 6846 RVA: 0x000F6915 File Offset: 0x000F4B15
		public void OnEntityRemoved(Entity entity)
		{
			if (this.ComponentPlayer != null && entity == this.ComponentPlayer.Entity)
			{
				this.ComponentPlayer = null;
				this.m_playerDeathTime = null;
				Action entityRemoved = this.EntityRemoved;
				if (entityRemoved == null)
				{
					return;
				}
				entityRemoved();
			}
		}

		// Token: 0x06001ABF RID: 6847 RVA: 0x000F6950 File Offset: 0x000F4B50
		public Vector3 FindIntroSpawnPosition(Vector2 desiredSpawnPosition)
		{
			Vector2 vector = Vector2.Zero;
			float num = float.MinValue;
			for (int i = -30; i <= 30; i += 2)
			{
				for (int j = -30; j <= 30; j += 2)
				{
					int num2 = Terrain.ToCell(desiredSpawnPosition.X) + i;
					int num3 = Terrain.ToCell(desiredSpawnPosition.Y) + j;
					float num4 = this.ScoreIntroSpawnPosition(desiredSpawnPosition, num2, num3);
					if (num4 > num)
					{
						num = num4;
						vector = new Vector2((float)num2, (float)num3);
					}
				}
			}
			float num5 = (float)(this.m_subsystemTerrain.Terrain.CalculateTopmostCellHeight(Terrain.ToCell(vector.X), Terrain.ToCell(vector.Y)) + 1);
			return new Vector3(vector.X + 0.5f, num5 + 0.01f, vector.Y + 0.5f);
		}

		// Token: 0x06001AC0 RID: 6848 RVA: 0x000F6A18 File Offset: 0x000F4C18
		public Vector3 FindNoIntroSpawnPosition(Vector3 desiredSpawnPosition, bool respawn)
		{
			Vector3 vector = Vector3.Zero;
			float num = float.MinValue;
			for (int i = -8; i <= 8; i++)
			{
				for (int j = -8; j <= 8; j++)
				{
					for (int k = -8; k <= 8; k++)
					{
						int num2 = Terrain.ToCell(desiredSpawnPosition.X) + i;
						int num3 = Terrain.ToCell(desiredSpawnPosition.Y) + j;
						int num4 = Terrain.ToCell(desiredSpawnPosition.Z) + k;
						float num5 = this.ScoreNoIntroSpawnPosition(desiredSpawnPosition, num2, num3, num4);
						if (num5 > num)
						{
							num = num5;
							vector = new Vector3((float)num2, (float)num3, (float)num4);
						}
					}
				}
			}
			return new Vector3(vector.X + 0.5f, vector.Y + 0.01f, vector.Z + 0.5f);
		}

		// Token: 0x06001AC1 RID: 6849 RVA: 0x000F6ADC File Offset: 0x000F4CDC
		public float ScoreIntroSpawnPosition(Vector2 desiredSpawnPosition, int x, int z)
		{
			float num = -0.01f * Vector2.Distance(new Vector2((float)x, (float)z), desiredSpawnPosition);
			int num2 = this.m_subsystemTerrain.Terrain.CalculateTopmostCellHeight(x, z);
			if (num2 < 64 || num2 > 85)
			{
				num -= 5f;
			}
			if (this.m_subsystemTerrain.Terrain.GetSeasonalTemperature(x, z) < 8)
			{
				num -= 5f;
			}
			int cellContents = this.m_subsystemTerrain.Terrain.GetCellContents(x, num2, z);
			if (BlocksManager.Blocks[cellContents].IsTransparent)
			{
				num -= 5f;
			}
			for (int i = x - 1; i <= x + 1; i++)
			{
				for (int j = z - 1; j <= z + 1; j++)
				{
					if (this.m_subsystemTerrain.Terrain.GetCellContents(i, num2 + 2, j) != 0)
					{
						num -= 1f;
					}
				}
			}
			Vector2 vector = ComponentIntro.FindOceanDirection(this.m_subsystemTerrain.TerrainContentsGenerator, new Vector2((float)x, (float)z));
			Vector3 vector2 = new Vector3((float)x, (float)num2 + 1.5f, (float)z);
			for (int k = -1; k <= 1; k++)
			{
				Vector3 end = vector2 + new Vector3(30f * vector.X, 5f * (float)k, 30f * vector.Y);
				TerrainRaycastResult? terrainRaycastResult = this.m_subsystemTerrain.Raycast(vector2, end, false, true, (int value, float distance) => Terrain.ExtractContents(value) != 0);
				if (terrainRaycastResult != null)
				{
					CellFace cellFace = terrainRaycastResult.Value.CellFace;
					int cellContents2 = this.m_subsystemTerrain.Terrain.GetCellContents(cellFace.X, cellFace.Y, cellFace.Z);
					if (cellContents2 != 18 && cellContents2 != 0)
					{
						num -= 2f;
					}
				}
			}
			return num;
		}

		// Token: 0x06001AC2 RID: 6850 RVA: 0x000F6CAC File Offset: 0x000F4EAC
		public float ScoreNoIntroSpawnPosition(Vector3 desiredSpawnPosition, int x, int y, int z)
		{
			float num = -0.01f * Vector3.Distance(new Vector3((float)x, (float)y, (float)z), desiredSpawnPosition);
			if (y < 1 || y >= 255)
			{
				num -= 100f;
			}
			Block obj = BlocksManager.Blocks[this.m_subsystemTerrain.Terrain.GetCellContents(x, y - 1, z)];
			Block block = BlocksManager.Blocks[this.m_subsystemTerrain.Terrain.GetCellContents(x, y, z)];
			Block block2 = BlocksManager.Blocks[this.m_subsystemTerrain.Terrain.GetCellContents(x, y + 1, z)];
			if (obj.IsTransparent)
			{
				num -= 10f;
			}
			if (!obj.IsCollidable)
			{
				num -= 10f;
			}
			if (block.IsCollidable)
			{
				num -= 10f;
			}
			if (block2.IsCollidable)
			{
				num -= 10f;
			}
			foreach (PlayerData playersDatum in this.SubsystemPlayers.PlayersData)
			{
				if (playersDatum != this && Vector3.DistanceSquared(playersDatum.SpawnPosition, new Vector3((float)x, (float)y, (float)z)) < (float)MathUtils.Sqr(2))
				{
					num -= 1f;
				}
			}
			return num;
		}

		// Token: 0x06001AC3 RID: 6851 RVA: 0x000F6DF4 File Offset: 0x000F4FF4
		public bool CheckIsPointInWater(Point3 p)
		{
			bool result = true;
			for (int i = p.X - 1; i < p.X + 1; i++)
			{
				for (int j = p.Z - 1; j < p.Z + 1; j++)
				{
					for (int num = p.Y; num > 0; num--)
					{
						int cellContents = this.m_subsystemTerrain.Terrain.GetCellContents(p.X, num, p.Z);
						Block block = BlocksManager.Blocks[cellContents];
						if (block.IsCollidable)
						{
							return false;
						}
						if (block is WaterBlock)
						{
							break;
						}
					}
				}
			}
			return result;
		}

		// Token: 0x06001AC4 RID: 6852 RVA: 0x000F6E88 File Offset: 0x000F5088
		public void SpawnPlayer(Vector3 position, PlayerData.SpawnMode spawnMode)
		{
			PlayerData.<>c__DisplayClass118_0 CS$<>8__locals1 = new PlayerData.<>c__DisplayClass118_0();
			CS$<>8__locals1.spawnMode = spawnMode;
			CS$<>8__locals1.position = position;
			ComponentMount componentMount = null;
			if (CS$<>8__locals1.spawnMode != PlayerData.SpawnMode.Respawn && this.CheckIsPointInWater(Terrain.ToCell(CS$<>8__locals1.position)))
			{
				Entity entity = DatabaseManager.CreateEntity(this.m_project, "Boat", true);
				entity.FindComponent<ComponentBody>(true).Position = CS$<>8__locals1.position;
				entity.FindComponent<ComponentBody>(true).Rotation = Quaternion.CreateFromAxisAngle(Vector3.UnitY, MathUtils.DegToRad(45f));
				componentMount = entity.FindComponent<ComponentMount>(true);
				this.m_project.AddEntity(entity);
				PlayerData.<>c__DisplayClass118_0 CS$<>8__locals2 = CS$<>8__locals1;
				CS$<>8__locals2.position.Y = CS$<>8__locals2.position.Y + entity.FindComponent<ComponentBody>(true).BoxSize.Y;
			}
			string value = "";
			string value2 = "";
			string value3 = "";
			string value4 = "";
			int value5 = 0;
			int value6 = 0;
			int dirtCount = 0;
			int stoneCount = 0;
			if (CS$<>8__locals1.spawnMode != PlayerData.SpawnMode.Respawn)
			{
				if (this.PlayerClass == PlayerClass.Female)
				{
					if (CharacterSkinsManager.IsBuiltIn(this.CharacterSkinName) && this.CharacterSkinName.Contains("2"))
					{
						value = "";
						value2 = PlayerData.MakeClothingValue(37, 2);
						value3 = PlayerData.MakeClothingValue(16, 14);
						value4 = PlayerData.MakeClothingValue(26, 6) + ";" + PlayerData.MakeClothingValue(27, 0);
					}
					else if (CharacterSkinsManager.IsBuiltIn(this.CharacterSkinName) && this.CharacterSkinName.Contains("3"))
					{
						value = PlayerData.MakeClothingValue(31, 0);
						value2 = PlayerData.MakeClothingValue(13, 7) + ";" + PlayerData.MakeClothingValue(5, 0);
						value3 = PlayerData.MakeClothingValue(17, 15);
						value4 = PlayerData.MakeClothingValue(29, 0);
					}
					else if (CharacterSkinsManager.IsBuiltIn(this.CharacterSkinName) && this.CharacterSkinName.Contains("4"))
					{
						value = PlayerData.MakeClothingValue(30, 7);
						value2 = PlayerData.MakeClothingValue(14, 6);
						value3 = PlayerData.MakeClothingValue(25, 7);
						value4 = PlayerData.MakeClothingValue(26, 6) + ";" + PlayerData.MakeClothingValue(8, 0);
					}
					else
					{
						value = PlayerData.MakeClothingValue(30, 12);
						value2 = PlayerData.MakeClothingValue(37, 3) + ";" + PlayerData.MakeClothingValue(1, 3);
						value3 = PlayerData.MakeClothingValue(0, 12);
						value4 = PlayerData.MakeClothingValue(26, 6) + ";" + PlayerData.MakeClothingValue(29, 0);
					}
				}
				else if (CharacterSkinsManager.IsBuiltIn(this.CharacterSkinName) && this.CharacterSkinName.Contains("2"))
				{
					value = "";
					value2 = PlayerData.MakeClothingValue(13, 0) + ";" + PlayerData.MakeClothingValue(5, 0);
					value3 = PlayerData.MakeClothingValue(25, 8);
					value4 = PlayerData.MakeClothingValue(26, 6) + ";" + PlayerData.MakeClothingValue(29, 0);
				}
				else if (CharacterSkinsManager.IsBuiltIn(this.CharacterSkinName) && this.CharacterSkinName.Contains("3"))
				{
					value = PlayerData.MakeClothingValue(32, 0);
					value2 = PlayerData.MakeClothingValue(37, 5);
					value3 = PlayerData.MakeClothingValue(0, 15);
					value4 = PlayerData.MakeClothingValue(26, 6) + ";" + PlayerData.MakeClothingValue(8, 0);
				}
				else if (CharacterSkinsManager.IsBuiltIn(this.CharacterSkinName) && this.CharacterSkinName.Contains("4"))
				{
					value = PlayerData.MakeClothingValue(31, 0);
					value2 = PlayerData.MakeClothingValue(15, 14);
					value3 = PlayerData.MakeClothingValue(0, 0);
					value4 = PlayerData.MakeClothingValue(26, 6) + ";" + PlayerData.MakeClothingValue(8, 0);
				}
				else
				{
					value = PlayerData.MakeClothingValue(32, 0);
					value2 = PlayerData.MakeClothingValue(37, 0) + ";" + PlayerData.MakeClothingValue(1, 9);
					value3 = PlayerData.MakeClothingValue(0, 12);
					value4 = PlayerData.MakeClothingValue(26, 6) + ";" + PlayerData.MakeClothingValue(29, 0);
				}
				value5 = ((this.m_subsystemGameInfo.WorldSettings.GameMode <= GameMode.Survival) ? 1 : 0);
				value6 = ((this.m_subsystemGameInfo.WorldSettings.GameMode <= GameMode.Survival && this.m_subsystemGameInfo.WorldSettings.TerrainGenerationMode == TerrainGenerationMode.Cave) ? 1 : 0);
				if (this.m_subsystemGameInfo.WorldSettings.TerrainGenerationMode == TerrainGenerationMode.KD)
				{
					value6 = 1;
					dirtCount = 40;
					stoneCount = 40;
				}
			}
			ValuesDictionary overrides = new ValuesDictionary
			{
				{
					"Player",
					new ValuesDictionary
					{
						{
							"PlayerIndex",
							this.PlayerIndex
						},
						{
							"PlayerGuid",
							this.PlayerGUID
						}
					}
				},
				{
					"Intro",
					new ValuesDictionary
					{
						{
							"PlayIntro",
							CS$<>8__locals1.spawnMode == PlayerData.SpawnMode.InitialIntro
						}
					}
				},
				{
					"Clothing",
					new ValuesDictionary
					{
						{
							"Clothes",
							new ValuesDictionary
							{
								{
									"Feet",
									value4
								},
								{
									"Legs",
									value3
								},
								{
									"Torso",
									value2
								},
								{
									"Head",
									value
								}
							}
						}
					}
				},
				{
					"Inventory",
					new ValuesDictionary
					{
						{
							"Slots",
							new ValuesDictionary
							{
								{
									"Slot1",
									new ValuesDictionary
									{
										{
											"Contents",
											162
										},
										{
											"Count",
											value5
										}
									}
								},
								{
									"Slot2",
									new ValuesDictionary
									{
										{
											"Contents",
											114862
										},
										{
											"Count",
											value6
										}
									}
								},
								{
									"Slot3",
									new ValuesDictionary
									{
										{
											"Contents",
											114861
										},
										{
											"Count",
											value6
										}
									}
								},
								{
									"Slot4",
									new ValuesDictionary
									{
										{
											"Contents",
											98477
										},
										{
											"Count",
											value6
										}
									}
								},
								{
									"Slot5",
									new ValuesDictionary
									{
										{
											"Contents",
											119
										},
										{
											"Count",
											value6
										}
									}
								},
								{
									"Slot6",
									new ValuesDictionary
									{
										{
											"Contents",
											2
										},
										{
											"Count",
											dirtCount
										}
									}
								},
								{
									"Slot12",
									new ValuesDictionary
									{
										{
											"Contents",
											5
										},
										{
											"Count",
											stoneCount
										}
									}
								}
							}
						}
					}
				}
			};
			Vector2 v = ComponentIntro.FindOceanDirection(this.m_subsystemTerrain.TerrainContentsGenerator, CS$<>8__locals1.position.XZ);
			string entityTemplateName = (this.PlayerClass == PlayerClass.Male) ? "MalePlayer" : "FemalePlayer";
			CS$<>8__locals1.entity2 = DatabaseManager.CreateEntity(this.m_project, entityTemplateName, overrides, true);
			ComponentBody body = CS$<>8__locals1.entity2.FindComponent<ComponentBody>(true);
			body.Position = CS$<>8__locals1.position;
			body.Rotation = Quaternion.CreateFromAxisAngle(Vector3.UnitY, Vector2.Angle(v, -Vector2.UnitY));
			if (CommonLib.WorkType != WorkType.Local)
			{
				body.netPosition = new NetPosition(body.Position);
				body.netRotation = new NetRotation(body.Rotation);
			}
			this.m_project.AddEntity(CS$<>8__locals1.entity2);
			if (componentMount != null)
			{
				CS$<>8__locals1.entity2.FindComponent<ComponentRider>(true).StartMounting(componentMount);
			}
			this.LastSpawnTime = this.m_subsystemGameInfo.TotalElapsedGameTime;
			ModsManager.HookAction("OnPlayerSpawned", (ModLoader modLoader) => modLoader.OnPlayerSpawned(CS$<>8__locals1.spawnMode, CS$<>8__locals1.entity2.FindComponent<ComponentPlayer>(), CS$<>8__locals1.position));
			CreatureSpawnEventManager.OnPlayerSpawned(this, CS$<>8__locals1.entity2, CS$<>8__locals1.position);
		}

		// Token: 0x06001AC5 RID: 6853 RVA: 0x000F75C0 File Offset: 0x000F57C0
		public string GetEntityTemplateName()
		{
			if (this.PlayerClass == PlayerClass.Female)
			{
				return "FemalePlayer";
			}
			return "MalePlayer";
		}

		// Token: 0x06001AC6 RID: 6854 RVA: 0x000F75D8 File Offset: 0x000F57D8
		public void UpdateSpawnDialog(string largeMessage, string smallMessage, float progress, bool resetProgress)
		{
			if (resetProgress)
			{
				this.m_progress = 0f;
			}
			this.m_progress = MathUtils.Max(progress, this.m_progress);
			if (this.m_spawnDialog == null)
			{
				this.m_spawnDialog = new SpawnDialog();
				DialogsManager.ShowDialog(this.GameWidget.GuiWidget, this.m_spawnDialog);
			}
			this.m_spawnDialog.TimeOfYear = this.m_subsystemGameInfo.WorldSettings.TimeOfYear;
			if (largeMessage != null)
			{
				this.m_spawnDialog.LargeMessage = largeMessage;
			}
			if (smallMessage != null)
			{
				this.m_spawnDialog.SmallMessage = smallMessage;
			}
			this.m_spawnDialog.Progress = this.m_progress;
		}

		// Token: 0x06001AC7 RID: 6855 RVA: 0x000F7679 File Offset: 0x000F5879
		public void HideSpawnDialog()
		{
			if (this.m_spawnDialog != null)
			{
				DialogsManager.HideDialog(this.m_spawnDialog);
				this.m_spawnDialog = null;
			}
		}

		// Token: 0x06001AC8 RID: 6856 RVA: 0x000F7698 File Offset: 0x000F5898
		public static string MakeClothingValue(int index, int color)
		{
			return Terrain.MakeBlockValue(203, 0, ClothingBlock.SetClothingIndex(ClothingBlock.SetClothingColor(0, color), index)).ToString(CultureInfo.InvariantCulture);
		}

		// Token: 0x06001AC9 RID: 6857 RVA: 0x000F76CC File Offset: 0x000F58CC
		public static string SanitizeName(string input)
		{
			if (string.IsNullOrEmpty(input))
			{
				return input;
			}
			StringBuilder sanitized = new StringBuilder();
			foreach (char c in input)
			{
				if (PlayerData.ValidNameRegex.IsMatch(c.ToString()))
				{
					sanitized.Append(c);
				}
			}
			if (sanitized.Length <= 0)
			{
				return null;
			}
			return sanitized.ToString();
		}

		// Token: 0x06001ACA RID: 6858 RVA: 0x000F7730 File Offset: 0x000F5930
		public static bool IsDuplicateName(string name)
		{
			SubsystemPlayers subsystemPlayers = GameManager.Project.FindSubsystem<SubsystemPlayers>(true);
			foreach (PlayerData playerData in subsystemPlayers.PlayersData)
			{
				if (playerData.Name == name)
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x06001ACB RID: 6859 RVA: 0x000F77A4 File Offset: 0x000F59A4
		public static string CreateNewName(string originName)
		{
			if (string.IsNullOrEmpty(originName))
			{
				originName = string.Empty;
			}
			string randomHex = new System.Random().Next(0, 65536).ToString("X4");
			return originName.Trim() + "_" + randomHex;
		}

		// Token: 0x0400123E RID: 4670
		public static string fName = "PlayerData";

		// Token: 0x0400123F RID: 4671
		private Project m_project;

		// Token: 0x04001240 RID: 4672
		public bool readyToRestart;

		// Token: 0x04001241 RID: 4673
		public bool IsDead;

		// Token: 0x04001242 RID: 4674
		public Guid PlayerGUID = CommonLib.Net.Self.GUID;

		// Token: 0x04001243 RID: 4675
		public SubsystemTerrain m_subsystemTerrain;

		// Token: 0x04001244 RID: 4676
		public bool ServerManager;

		// Token: 0x04001245 RID: 4677
		public SubsystemGameInfo m_subsystemGameInfo;

		// Token: 0x04001246 RID: 4678
		public SubsystemSky m_subsystemSky;

		// Token: 0x04001247 RID: 4679
		public GameWidget m_gameWidget;

		// Token: 0x04001248 RID: 4680
		public StateMachine m_stateMachine = new StateMachine();

		// Token: 0x04001249 RID: 4681
		public PlayerClass m_playerClass;

		// Token: 0x0400124A RID: 4682
		public string m_name;

		// Token: 0x0400124B RID: 4683
		public PlayerData.SpawnMode m_spawnMode;

		// Token: 0x0400124C RID: 4684
		public double? m_playerDeathTime;

		// Token: 0x0400124D RID: 4685
		public double m_terrainWaitStartTime;

		// Token: 0x0400124E RID: 4686
		public SpawnDialog m_spawnDialog;

		// Token: 0x0400124F RID: 4687
		public float m_progress;

		// Token: 0x04001250 RID: 4688
		public List<Guid> BlackList = new List<Guid>();

		// Token: 0x04001251 RID: 4689
		private bool m_isMainPlayer;

		// Token: 0x04001257 RID: 4695
		public Vector3? ClientCachePosition;

		// Token: 0x0400125D RID: 4701
		public string GroupKey = string.Empty;

		// Token: 0x04001261 RID: 4705
		public bool isSetStatus;

		// Token: 0x04001263 RID: 4707
		private static readonly Regex ValidNameRegex = new Regex("^[\\u4E00-\\u9FA5A-Za-z0-9_-]+$", RegexOptions.Compiled);

		// Token: 0x020006B1 RID: 1713
		public enum SpawnMode
		{
			// Token: 0x04002269 RID: 8809
			InitialIntro,
			// Token: 0x0400226A RID: 8810
			InitialNoIntro,
			// Token: 0x0400226B RID: 8811
			Respawn
		}
	}
}
