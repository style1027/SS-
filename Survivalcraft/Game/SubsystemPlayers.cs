using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Engine;
using Game.NetWork;
using Game.NetWork.Packages;
using Game.Server.PlayerEvent;
using GameEntitySystem;
using TemplatesDatabase;

namespace Game
{
	// Token: 0x020001F0 RID: 496
	public class SubsystemPlayers : Subsystem, IUpdateable
	{
		// Token: 0x170000D0 RID: 208
		// (get) Token: 0x06000EEC RID: 3820 RVA: 0x000951C5 File Offset: 0x000933C5
		public ReadOnlyList<PlayerData> PlayersData
		{
			get
			{
				return new ReadOnlyList<PlayerData>(this.m_playersData);
			}
		}

		// Token: 0x170000D1 RID: 209
		// (get) Token: 0x06000EED RID: 3821 RVA: 0x000951D2 File Offset: 0x000933D2
		public ReadOnlyList<ComponentPlayer> ComponentPlayers
		{
			get
			{
				return new ReadOnlyList<ComponentPlayer>(this.m_componentPlayers);
			}
		}

		// Token: 0x170000D2 RID: 210
		// (get) Token: 0x06000EEE RID: 3822 RVA: 0x000951DF File Offset: 0x000933DF
		// (set) Token: 0x06000EEF RID: 3823 RVA: 0x000951E7 File Offset: 0x000933E7
		public Vector3 GlobalSpawnPosition { get; set; }

		// Token: 0x170000D3 RID: 211
		// (get) Token: 0x06000EF0 RID: 3824 RVA: 0x000951F0 File Offset: 0x000933F0
		public UpdateOrder UpdateOrder
		{
			get
			{
				return UpdateOrder.SubsystemPlayers;
			}
		}

		// Token: 0x1400000A RID: 10
		// (add) Token: 0x06000EF1 RID: 3825 RVA: 0x000951F4 File Offset: 0x000933F4
		// (remove) Token: 0x06000EF2 RID: 3826 RVA: 0x0009522C File Offset: 0x0009342C
		public event Action<PlayerData> PlayerAdded;

		// Token: 0x1400000B RID: 11
		// (add) Token: 0x06000EF3 RID: 3827 RVA: 0x00095264 File Offset: 0x00093464
		// (remove) Token: 0x06000EF4 RID: 3828 RVA: 0x0009529C File Offset: 0x0009349C
		public event Action<PlayerData> PlayerRemoved;

		// Token: 0x170000D4 RID: 212
		// (get) Token: 0x06000EF5 RID: 3829 RVA: 0x000952D4 File Offset: 0x000934D4
		public PlayerData MainPlayerData
		{
			get
			{
				if (this.m_mainPlayer == null)
				{
					this.m_mainPlayer = this.PlayersData.FirstOrDefault((PlayerData p) => p.IsMainPlayer);
				}
				return this.m_mainPlayer;
			}
		}

		// Token: 0x170000D5 RID: 213
		// (get) Token: 0x06000EF6 RID: 3830 RVA: 0x00095324 File Offset: 0x00093524
		public ComponentPlayer MainPlayer
		{
			get
			{
				PlayerData mainPlayerData = this.MainPlayerData;
				if (mainPlayerData == null)
				{
					return null;
				}
				return mainPlayerData.ComponentPlayer;
			}
		}

		// Token: 0x06000EF7 RID: 3831 RVA: 0x00095338 File Offset: 0x00093538
		public bool IsPlayer(Entity entity)
		{
			foreach (ComponentPlayer componentPlayer in this.m_componentPlayers)
			{
				if (entity == componentPlayer.Entity)
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x06000EF8 RID: 3832 RVA: 0x00095394 File Offset: 0x00093594
		public ComponentPlayer FindNearestPlayer(Vector3 position)
		{
			ComponentPlayer result = null;
			float num = float.MaxValue;
			foreach (ComponentPlayer componentPlayer in this.ComponentPlayers)
			{
				float num2 = Vector3.DistanceSquared(componentPlayer.ComponentBody.Position, position);
				if (num2 < num)
				{
					num = num2;
					result = componentPlayer;
				}
			}
			return result;
		}

		// Token: 0x06000EF9 RID: 3833 RVA: 0x0009540C File Offset: 0x0009360C
		public void FindUnusedIndex(PlayerData playerData)
		{
			for (int i = 0; i < 2147483647; i++)
			{
				if (!this.usedIndies.ContainsKey(i))
				{
					this.usedIndies.Add(i, playerData);
					playerData.PlayerIndex = i;
					return;
				}
			}
		}

		// Token: 0x06000EFA RID: 3834 RVA: 0x0009544C File Offset: 0x0009364C
		public void AddPlayerData(PlayerData playerData)
		{
			if (this.m_playersData.Contains(playerData) || this.m_playersData.Any((PlayerData pd) => pd.PlayerGUID == playerData.PlayerGUID))
			{
				throw new InvalidOperationException("Player already added.");
			}
			this.m_playersData.Add(playerData);
			this.FindUnusedIndex(playerData);
			Action<PlayerData> playerAdded = this.PlayerAdded;
			if (playerAdded != null)
			{
				playerAdded(playerData);
			}
			if (playerData.m_stateMachine.CurrentState == null)
			{
				playerData.m_stateMachine.TransitionTo("FirstUpdate");
			}
			if (CommonLib.WorkType == WorkType.Server)
			{
				Client client = playerData.Client;
				if (client != null && !string.IsNullOrEmpty(client.Nickname))
				{
					playerData.Name = client.Nickname;
				}
				PlayerEnterGameEventManager.PlayerEnter(playerData);
				base.Project.FindSubsystem<SubsystemGameWidgets>().AddMessage(playerData.Name + " 加入游戏", null, 0, null);
			}
			if (SettingsManager.AutoGarbageCollect)
			{
				GC.Collect();
			}
			this.m_subsystemTerrain.TerrainUpdater.SetLastChunksUpdateCenter(-1, null);
		}

		// Token: 0x06000EFB RID: 3835 RVA: 0x0009558C File Offset: 0x0009378C
		public void RemovePlayerData(PlayerData playerData, bool disposeEntity = true)
		{
			if (!this.m_playersData.Contains(playerData))
			{
				throw new InvalidOperationException("Player does not exist.");
			}
			this.m_playersData.Remove(playerData);
			if (this.usedIndies.ContainsKey(playerData.PlayerIndex))
			{
				this.usedIndies.Remove(playerData.PlayerIndex);
			}
			if (playerData.ComponentPlayer != null)
			{
				try
				{
					base.Project.RemoveEntity(playerData.ComponentPlayer.Entity, disposeEntity);
				}
				catch
				{
				}
			}
			Action<PlayerData> playerRemoved = this.PlayerRemoved;
			if (playerRemoved != null)
			{
				playerRemoved(playerData);
			}
			playerData.Dispose();
			if (SettingsManager.AutoGarbageCollect)
			{
				GC.Collect();
			}
			this.m_subsystemTerrain.TerrainUpdater.SetLastChunksUpdateCenter(-1, null);
		}

		// Token: 0x06000EFC RID: 3836 RVA: 0x00095658 File Offset: 0x00093858
		public void Update(float dt)
		{
			foreach (PlayerData playersDatum in this.m_playersData)
			{
				if (CommonLib.WorkType == WorkType.Server && playersDatum.Client == null)
				{
					this.toRemove.Add(playersDatum);
				}
				else
				{
					playersDatum.Update();
				}
			}
			foreach (PlayerData playerData in this.toRemove)
			{
				this.MakePlayerOffline(playerData.PlayerGUID, true);
			}
			this.toRemove.Clear();
		}

		// Token: 0x06000EFD RID: 3837 RVA: 0x00095724 File Offset: 0x00093924
		public override void Dispose()
		{
			foreach (PlayerData playersDatum in this.m_playersData)
			{
				playersDatum.Dispose();
			}
		}

		// Token: 0x06000EFE RID: 3838 RVA: 0x00095778 File Offset: 0x00093978
		public void FindPlayerByClient(Client client, Action<ComponentPlayer> action)
		{
			PlayerData playerData = this.m_playersData.Find((PlayerData p) => p.PlayerGUID == client.GUID);
			if (playerData != null)
			{
				action(playerData.ComponentPlayer);
			}
		}

		// Token: 0x06000EFF RID: 3839 RVA: 0x000957BC File Offset: 0x000939BC
		public void FindPlayerByClientId(byte id, Action<ComponentPlayer> action)
		{
			PlayerData playerData = this.m_playersData.Find(delegate(PlayerData p)
			{
				byte? clientId = p.ClientId;
				int? num = (clientId != null) ? new int?((int)clientId.GetValueOrDefault()) : null;
				int id2 = (int)id;
				return num.GetValueOrDefault() == id2 & num != null;
			});
			if (playerData != null)
			{
				action(playerData.ComponentPlayer);
			}
		}

		// Token: 0x06000F00 RID: 3840 RVA: 0x00095800 File Offset: 0x00093A00
		public void CreateGroup(PlayerData Main, string name)
		{
			string key = Main.PlayerGUID.ToString();
			SubsystemPlayers.Group v;
			if (!this.ServerGroups.TryGetValue(key, out v))
			{
				v = new SubsystemPlayers.Group
				{
					Name = name
				};
				this.ServerGroups.Add(key, v);
				Main.GroupKey = key;
				v.members.Add(Main.PlayerGUID);
			}
		}

		// Token: 0x06000F01 RID: 3841 RVA: 0x00095864 File Offset: 0x00093A64
		public override void Load(ValuesDictionary valuesDictionary)
		{
			this.m_subsystemGameInfo = base.Project.FindSubsystem<SubsystemGameInfo>();
			this.m_subsystemTerrain = base.Project.FindSubsystem<SubsystemTerrain>();
			this.m_subsystemTime = base.Project.FindSubsystem<SubsystemTime>(true);
			this.m_nextPlayerIndex = valuesDictionary.GetValue<int>("NextPlayerIndex");
			this.GlobalSpawnPosition = valuesDictionary.GetValue<Vector3>("GlobalSpawnPosition");
			ValuesDictionary blackPlayers = valuesDictionary.GetValue<ValuesDictionary>("BlackPlayerGuidList", new ValuesDictionary());
			foreach (KeyValuePair<string, object> item in blackPlayers)
			{
				this.BlackPlayerGuidList[item.Key] = (string)item.Value;
			}
			ValuesDictionary noMsgPlayers = valuesDictionary.GetValue<ValuesDictionary>("NoMsgPlayerGuidList", new ValuesDictionary());
			foreach (object obj in noMsgPlayers.Values)
			{
				string item2 = (string)obj;
				this.NoMsgPlayerGuidList.Add(item2);
			}
			foreach (object obj2 in valuesDictionary.GetValue<ValuesDictionary>("Players", new ValuesDictionary()).Values)
			{
				ValuesDictionary item3 = (ValuesDictionary)obj2;
				PlayerData playerData = new PlayerData(base.Project);
				playerData.Load(item3);
				this.AddPlayerData(playerData);
			}
			foreach (KeyValuePair<string, object> item4 in valuesDictionary.GetValue<ValuesDictionary>("ServerGroups", new ValuesDictionary()))
			{
				SubsystemPlayers.Group group = new SubsystemPlayers.Group();
				ValuesDictionary vd = item4.Value as ValuesDictionary;
				group.Name = vd.GetValue<string>("Name", group.Name);
				foreach (object obj3 in vd.GetValue<ValuesDictionary>("Members").Values)
				{
					Guid item5 = (Guid)obj3;
					group.members.Add(item5);
				}
				this.ServerGroups.Add(item4.Key, group);
			}
			foreach (KeyValuePair<string, object> item6 in valuesDictionary.GetValue<ValuesDictionary>("OfflinePlayerEntities", new ValuesDictionary()))
			{
				Guid res;
				if (Guid.TryParseExact(item6.Key, "N", out res))
				{
					EntityData entityData = new EntityData(base.Project.GameDatabase, (ValuesDictionary)item6.Value);
					this.m_offlinePlayerEntities.Add(res, entityData);
				}
			}
		}

		// Token: 0x06000F02 RID: 3842 RVA: 0x00095B64 File Offset: 0x00093D64
		public override void Save(ValuesDictionary valuesDictionary)
		{
			ValuesDictionary OnlinePlayersListVD = new ValuesDictionary();
			int num = 0;
			foreach (PlayerData playersDatum in this.m_playersData)
			{
				ValuesDictionary valuesDictionary2 = new ValuesDictionary();
				playersDatum.Save(valuesDictionary2);
				OnlinePlayersListVD.SetValue<ValuesDictionary>(num++.ToString(), valuesDictionary2);
			}
			ValuesDictionary blackPlayers = new ValuesDictionary();
			foreach (KeyValuePair<string, string> bpgl in this.BlackPlayerGuidList)
			{
				blackPlayers.SetValue<string>(bpgl.Key, bpgl.Value);
			}
			valuesDictionary.SetValue<ValuesDictionary>("BlackPlayerGuidList", blackPlayers);
			ValuesDictionary noMsgPlayers = new ValuesDictionary();
			for (int i = 0; i < this.NoMsgPlayerGuidList.Count; i++)
			{
				blackPlayers.SetValue<string>(i.ToString(), this.NoMsgPlayerGuidList[i]);
			}
			valuesDictionary.SetValue<ValuesDictionary>("NoMsgPlayerGuidList", noMsgPlayers);
			valuesDictionary.SetValue<Vector3>("GlobalSpawnPosition", this.GlobalSpawnPosition);
			valuesDictionary.SetValue<ValuesDictionary>("Players", OnlinePlayersListVD);
			ValuesDictionary offlines = new ValuesDictionary();
			valuesDictionary.SetValue<ValuesDictionary>("OfflinePlayerEntities", offlines);
			ValuesDictionary groupValues = new ValuesDictionary();
			valuesDictionary.SetValue<ValuesDictionary>("ServerGroups", groupValues);
			foreach (KeyValuePair<string, SubsystemPlayers.Group> obj in this.ServerGroups)
			{
				ValuesDictionary vd = new ValuesDictionary();
				ValuesDictionary ml = new ValuesDictionary();
				groupValues.SetValue<ValuesDictionary>(obj.Key, vd);
				vd.SetValue<string>("Name", obj.Value.Name);
				vd.SetValue<ValuesDictionary>("Members", ml);
				int dd = 0;
				foreach (Guid obj2 in obj.Value.members)
				{
					ml.SetValue<Guid>(dd++.ToString(), obj2);
				}
			}
			ProjectNet net = base.Project as ProjectNet;
			if (net != null)
			{
				bool sendToClientMode = net.SendToClientMode;
				return;
			}
		}

		// Token: 0x06000F03 RID: 3843 RVA: 0x00095DD0 File Offset: 0x00093FD0
		public override void OnEntityAdded(Entity entity)
		{
			foreach (PlayerData playersDatum in this.m_playersData)
			{
				playersDatum.OnEntityAdded(entity);
			}
			this.UpdateComponentPlayers();
		}

		// Token: 0x06000F04 RID: 3844 RVA: 0x00095E2C File Offset: 0x0009402C
		public override void OnEntityRemoved(Entity entity)
		{
			foreach (PlayerData playersDatum in this.m_playersData)
			{
				playersDatum.OnEntityRemoved(entity);
			}
			this.UpdateComponentPlayers();
		}

		// Token: 0x06000F05 RID: 3845 RVA: 0x00095E88 File Offset: 0x00094088
		public void UpdateComponentPlayers()
		{
			this.m_componentPlayers.Clear();
			foreach (PlayerData playersDatum in this.m_playersData)
			{
				if (playersDatum.ComponentPlayer != null)
				{
					this.m_componentPlayers.Add(playersDatum.ComponentPlayer);
				}
			}
		}

		// Token: 0x06000F06 RID: 3846 RVA: 0x00095EF8 File Offset: 0x000940F8
		public void MakePlayerOffline(Guid playerGuid, bool showMsg = true)
		{
			PlayerData pd = this.m_playersData.Find((PlayerData p) => p.PlayerGUID == playerGuid);
			if (pd != null)
			{
				TerrainUpdater updater = this.m_subsystemTerrain.TerrainUpdater;
				if (pd.Client != null && updater.waitChunkList.ContainsKey(pd.Client))
				{
					updater.waitChunkList.Remove(pd.Client);
				}
				ComponentPlayer componentPlayer = pd.ComponentPlayer;
				EntityData entityDataPlayer;
				if (componentPlayer == null && this.m_offlinePlayerEntities.TryGetValue(playerGuid, out entityDataPlayer))
				{
					EntityDataList list = new EntityDataList
					{
						EntitiesData = new List<EntityData>(1)
					};
					list.EntitiesData.Add(entityDataPlayer);
					this.m_offlinePlayerEntities.Remove(playerGuid);
					Entity e = base.Project.LoadEntities(list)[0];
					componentPlayer = e.FindComponent<ComponentPlayer>();
				}
				if (componentPlayer != null)
				{
					base.Project.RemoveEntity(componentPlayer.Entity, true);
					if (showMsg && CommonLib.WorkType == WorkType.Server)
					{
						base.Project.FindSubsystem<SubsystemGameWidgets>().AddMessage(pd.Name + " 退出游戏", null, 0, null);
					}
					if (CommonLib.WorkType == WorkType.Server)
					{
						PlayerEnterGameEventManager.PlayerLeave(pd);
						EntityDataList list2 = base.Project.SaveEntities(new Entity[]
						{
							componentPlayer.Entity
						});
						ValuesDictionary dict = new ValuesDictionary();
						ValuesDictionary vdict = new ValuesDictionary();
						ValuesDictionary pdict = new ValuesDictionary();
						list2.EntitiesData[0].Save(vdict);
						pd.Save(pdict);
						EntityData entityData = new EntityData(base.Project.GameDatabase, vdict);
						string entityFileDir = Storage.CombinePaths(new string[]
						{
							this.m_subsystemGameInfo.DirectoryName,
							"PlayerEntities/"
						});
						if (!Storage.DirectoryExists(entityFileDir))
						{
							Storage.CreateDirectory(entityFileDir);
						}
						dict.SetValue<ValuesDictionary>("Entity", vdict);
						dict.SetValue<ValuesDictionary>("Data", pdict);
						using (Stream stream = Storage.OpenFile(Storage.CombinePaths(new string[]
						{
							entityFileDir,
							string.Format("{0}.json", pd.PlayerGUID)
						}), OpenFileMode.Create))
						{
							StreamWriter streamWriter = new StreamWriter(stream);
							streamWriter.Write(dict.ToJsonText());
							streamWriter.Flush();
							streamWriter.Dispose();
						}
					}
				}
				this.m_subsystemTerrain.TerrainUpdater.RemoveUpdateLocation(pd.PlayerIndex);
				this.RemovePlayerData(pd, true);
			}
		}

		// Token: 0x06000F07 RID: 3847 RVA: 0x00096178 File Offset: 0x00094378
		public bool CheckPlayerDataExists(Guid playerGuid, out string entityFilePath)
		{
			string entityFileDir = Storage.CombinePaths(new string[]
			{
				this.m_subsystemGameInfo.DirectoryName,
				"PlayerEntities/"
			});
			entityFilePath = Storage.CombinePaths(new string[]
			{
				entityFileDir,
				string.Format("{0}.json", playerGuid)
			});
			if (!Storage.FileExists(entityFilePath))
			{
				entityFilePath = Storage.CombinePaths(new string[]
				{
					entityFileDir,
					string.Format("{0}.dat", playerGuid)
				});
			}
			return Storage.FileExists(entityFilePath);
		}

		// Token: 0x06000F08 RID: 3848 RVA: 0x00096200 File Offset: 0x00094400
		public bool MakePlayerOnline(Guid playerGuid, out PlayerData playerData, out Entity entity)
		{
			string entityFilePath;
			if (this.CheckPlayerDataExists(playerGuid, out entityFilePath) && CommonLib.WorkType == WorkType.Server)
			{
				playerData = new PlayerData(base.Project);
				ValuesDictionary dict = new ValuesDictionary();
				using (Stream s = Storage.OpenFile(entityFilePath, OpenFileMode.Read))
				{
					if (entityFilePath.EndsWith(".json"))
					{
						StreamReader reader = new StreamReader(s);
						string jsonText = reader.ReadToEnd();
						reader.Dispose();
						byte[] data;
						dict.ApplyOverridesUseJson(jsonText, out data);
					}
					else if (entityFilePath.EndsWith(".dat"))
					{
						byte[] d = new byte[s.Length];
						s.Read(d, 0, d.Length);
						dict.ApplyOverridesUseMessagePack(d);
						Storage.DeleteFile(entityFilePath);
					}
				}
				EntityData entityData = new EntityData(base.Project.GameDatabase, dict.GetValue<ValuesDictionary>("Entity"));
				playerData.Load(dict.GetValue<ValuesDictionary>("Data"));
				this.AddPlayerData(playerData);
				playerData.WaitEntityAdded();
				if (!this.ServerGroups.ContainsKey(playerData.GroupKey))
				{
					playerData.GroupKey = string.Empty;
				}
				EntityDataList list = new EntityDataList
				{
					EntitiesData = new List<EntityData>(1)
				};
				list.EntitiesData.Add(entityData);
				List<Entity> elist = base.Project.LoadEntities(list);
				if (elist.Count > 0)
				{
					entity = elist[0];
					entity.EntityId = 0;
					if (entity.FindComponent<ComponentPlayer>().PlayerData.PlayerGUID != playerGuid)
					{
						throw new Exception("缓存PlayerData与实际PlayerData不对应?");
					}
				}
				else
				{
					entity = null;
				}
				return true;
			}
			playerData = null;
			entity = null;
			return false;
		}

		// Token: 0x06000F09 RID: 3849 RVA: 0x000963A0 File Offset: 0x000945A0
		public void AddNoMsgList(PlayerData playerData)
		{
			string guid = playerData.PlayerGUID.ToString();
			if (!this.NoMsgPlayerGuidList.Contains(guid))
			{
				this.NoMsgPlayerGuidList.Add(guid);
				DialogsManager.Alert("已成功将" + playerData.Name + "禁言", null);
				CommonLib.Net.QueuePackage(new MessagePackage(null, "你已被管理员禁言", 0, new List<byte>
				{
					playerData.ClientId.Value
				}));
				CommonLib.Net.QueuePackage(new PlayerDataPackage(playerData.PlayerGUID, true));
			}
		}

		// Token: 0x06000F0A RID: 3850 RVA: 0x0009643C File Offset: 0x0009463C
		public void RemoveNoMsgList(PlayerData playerData)
		{
			string guid = playerData.PlayerGUID.ToString();
			if (this.NoMsgPlayerGuidList.Contains(guid))
			{
				this.NoMsgPlayerGuidList.Remove(guid);
				DialogsManager.Alert("已成功将" + playerData.Name + "解除禁言", null);
				CommonLib.Net.QueuePackage(new MessagePackage(null, "你已被管理员解除禁言", 0, new List<byte>
				{
					playerData.ClientId.Value
				}));
				CommonLib.Net.QueuePackage(new PlayerDataPackage(playerData.PlayerGUID, false));
			}
		}

		// Token: 0x06000F0B RID: 3851 RVA: 0x000964D8 File Offset: 0x000946D8
		public void AddBlackList(PlayerData playerData)
		{
			string guid = playerData.PlayerGUID.ToString();
			if (!this.BlackPlayerGuidList.ContainsKey(guid))
			{
				this.BlackPlayerGuidList.Add(guid, playerData.Name);
				if (playerData.Client != null)
				{
					CommonLib.Net.RemoveClientImmediate(playerData.Client, "服务器管理已将你拉入黑名单");
				}
				DialogsManager.Alert("已成功将" + playerData.Name + "拉入黑名单", null);
			}
		}

		// Token: 0x06000F0C RID: 3852 RVA: 0x00096555 File Offset: 0x00094755
		public PlayerData FindPlayerData(Func<PlayerData, bool> f)
		{
			return this.m_playersData.FirstOrDefault(f);
		}

		// Token: 0x06000F0D RID: 3853 RVA: 0x00096564 File Offset: 0x00094764
		public static bool IsMainPlayer(Entity e)
		{
			ComponentPlayer player = e.FindComponent<ComponentPlayer>();
			return player != null && player.PlayerData.IsMainPlayer;
		}

		// Token: 0x040008CB RID: 2251
		public int MaxGroup = 100;

		// Token: 0x040008CC RID: 2252
		public Dictionary<string, SubsystemPlayers.Group> ServerGroups = new Dictionary<string, SubsystemPlayers.Group>();

		// Token: 0x040008CD RID: 2253
		public SubsystemTime m_subsystemTime;

		// Token: 0x040008CE RID: 2254
		public List<PlayerData> m_playersData = new List<PlayerData>();

		// Token: 0x040008CF RID: 2255
		public List<ComponentPlayer> m_componentPlayers = new List<ComponentPlayer>();

		// Token: 0x040008D0 RID: 2256
		public int m_nextPlayerIndex;

		// Token: 0x040008D1 RID: 2257
		public bool ShouldEnterCreate;

		// Token: 0x040008D5 RID: 2261
		private PlayerData m_mainPlayer;

		// Token: 0x040008D6 RID: 2262
		private Dictionary<int, PlayerData> usedIndies = new Dictionary<int, PlayerData>();

		// Token: 0x040008D7 RID: 2263
		public Dictionary<string, string> BlackPlayerGuidList = new Dictionary<string, string>();

		// Token: 0x040008D8 RID: 2264
		public List<string> NoMsgPlayerGuidList = new List<string>();

		// Token: 0x040008D9 RID: 2265
		private Dictionary<Guid, EntityData> m_offlinePlayerEntities = new Dictionary<Guid, EntityData>();

		// Token: 0x040008DA RID: 2266
		public SubsystemTerrain m_subsystemTerrain;

		// Token: 0x040008DB RID: 2267
		public SubsystemGameInfo m_subsystemGameInfo;

		// Token: 0x040008DC RID: 2268
		public string PlayerEntitiesDir = string.Empty;

		// Token: 0x040008DD RID: 2269
		private List<PlayerData> toRemove = new List<PlayerData>();

		// Token: 0x020005EA RID: 1514
		public class Group
		{
			// Token: 0x04001FFA RID: 8186
			public List<Guid> members = new List<Guid>();

			// Token: 0x04001FFB RID: 8187
			public string Name;
		}
	}
}
