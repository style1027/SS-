using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using Engine;
using Engine.Serialization;
using Game.NetWork.Packages;
using GameEntitySystem;
using TemplatesDatabase;

namespace Game.NetWork
{
	// Token: 0x02000469 RID: 1129
	public class ProjectNet : Project
	{
		// Token: 0x060026CA RID: 9930 RVA: 0x00146A04 File Offset: 0x00144C04
		public ProjectNet(GameDatabase gameDatabase, ProjectData projectData)
		{
			ProjectNet <>4__this = this;
			try
			{
				this.dictionary.Clear();
				this.m_gameDatabase = gameDatabase;
				this.m_projectTemplate = projectData.ValuesDictionary.DatabaseObject;
				IEnumerable<ValuesDictionary> source = from x in projectData.ValuesDictionary.Values
				select x as ValuesDictionary;
				Func<ValuesDictionary, bool> <>9__7;
				Func<ValuesDictionary, bool> predicate;
				if ((predicate = <>9__7) == null)
				{
					predicate = (<>9__7 = ((ValuesDictionary x) => x != null && x.DatabaseObject != null && x.DatabaseObject.Type == gameDatabase.MemberSubsystemTemplateType));
				}
				foreach (ValuesDictionary item in source.Where(predicate))
				{
					bool value = item.GetValue<bool>("IsOptional");
					string value2 = item.GetValue<string>("Class");
					Type type = TypeCache.FindType(value2, false, !value);
					if (type != null)
					{
						object obj2;
						try
						{
							obj2 = Activator.CreateInstance(type);
						}
						catch (TargetInvocationException ex)
						{
							throw ex.InnerException;
						}
						Subsystem subsystem = obj2 as Subsystem;
						if (subsystem == null)
						{
							throw new InvalidOperationException("Type \"" + value2 + "\" cannot be used as a subsystem because it does not inherit from Subsystem class.");
						}
						subsystem.Initialize(this, item);
						this.dictionary.Add(item.DatabaseObject.Name, subsystem);
						this.m_subsystems.Add(subsystem);
					}
				}
				ProjectNet.subsystemPlayers = base.FindSubsystem<SubsystemPlayers>();
				ProjectNet.subsystemTerrain = base.FindSubsystem<SubsystemTerrain>();
				ProjectNet.subsystemPlantBlockBehavior = base.FindSubsystem<SubsystemPlantBlockBehavior>();
				ProjectNet.subsystemGrassBlockBehavior = base.FindSubsystem<SubsystemGrassBlockBehavior>();
				ProjectNet.subsystemPickables = base.FindSubsystem<SubsystemPickables>();
				ProjectNet.subsystemTimeOfDay = base.FindSubsystem<SubsystemTimeOfDay>();
				ProjectNet.subsystemSky = base.FindSubsystem<SubsystemSky>();
				ProjectNet.subsystemAudio = base.FindSubsystem<SubsystemAudio>();
				ProjectNet.subsystemCreatureSpawn = base.FindSubsystem<SubsystemCreatureSpawn>();
				ProjectNet.subsystemSpawn = base.FindSubsystem<SubsystemSpawn>();
				ProjectNet.subsystemGameInfo = base.FindSubsystem<SubsystemGameInfo>();
				ProjectNet.subsystemBodies = base.FindSubsystem<SubsystemBodies>();
				ProjectNet.subsystemTime = base.FindSubsystem<SubsystemTime>();
				ProjectNet.subsystemBlockEntities = base.FindSubsystem<SubsystemBlockEntities>();
				ProjectNet.subsystemElectricity = base.FindSubsystem<SubsystemElectricity>();
				ProjectNet.subsystemBlockBehaviors = base.FindSubsystem<SubsystemBlockBehaviors>();
				ProjectNet.subsystemParticles = base.FindSubsystem<SubsystemParticles>();
				ProjectNet.subsystemExplosions = base.FindSubsystem<SubsystemExplosions>();
				ProjectNet.subsystemAnimatedTextures = base.FindSubsystem<SubsystemAnimatedTextures>();
				ProjectNet.subsystemProjectiles = base.FindSubsystem<SubsystemProjectiles>();
				ProjectNet.inventories = base.FindSubsystem<SubsystemInventories>();
				if (CommonLib.WorkType == WorkType.Client)
				{
					base.BeforeEntityAdded += delegate(object obj, EntityAddRemoveEventArgs arg)
					{
						<>4__this.EntityMaps[(int)arg.Entity.EntityId] = arg.Entity;
					};
					base.EntityRemoved += delegate(object obj, EntityAddRemoveEventArgs arg)
					{
						<>4__this.EntityMaps.Remove((int)arg.Entity.EntityId);
					};
					NetNode net = CommonLib.Net;
					net.OnClientStateChanged = (Action<Client>)Delegate.Combine(net.OnClientStateChanged, new Action<Client>(delegate(Client c)
					{
						if (c.State == ClientState.NotConnected)
						{
							PlayerData playerData = ProjectNet.subsystemPlayers.PlayersData.Find((PlayerData pd) => pd.PlayerGUID == c.GUID);
							if (playerData != null && !playerData.IsMainPlayer)
							{
								ProjectNet.subsystemPlayers.MakePlayerOffline(playerData.PlayerGUID, true);
							}
						}
					}));
					SettingsManager.VisibilityRange = Math.Min(256, SettingsManager.VisibilityRange);
				}
				else
				{
					base.BeforeEntityAdded += delegate(object obj, EntityAddRemoveEventArgs arg)
					{
						if (arg.Entity.EntityId == 0 || <>4__this.EntityMaps.ContainsKey((int)arg.Entity.EntityId))
						{
							<>4__this.GenerateEntityId(arg.Entity);
							return;
						}
						<>4__this.EntityMaps.Add((int)arg.Entity.EntityId, arg.Entity);
					};
					base.EntityRemoved += delegate(object obj, EntityAddRemoveEventArgs arg)
					{
						<>4__this.EntityMaps.Remove((int)arg.Entity.EntityId);
					};
					if (CommonLib.WorkType == WorkType.Server)
					{
						base.EntityAdded += delegate(object obj, EntityAddRemoveEventArgs arg)
						{
							CommonLib.Net.QueuePackage(new EntityPackage(arg.Entity));
						};
						base.EntityRemoved += delegate(object obj, EntityAddRemoveEventArgs arg)
						{
							CommonLib.Net.QueuePackage(new EntityPackage(arg.Entity.EntityId));
						};
						NetNode net2 = CommonLib.Net;
						net2.OnClientStateChanged = (Action<Client>)Delegate.Combine(net2.OnClientStateChanged, new Action<Client>(this.GrantClient));
						NetNode net3 = CommonLib.Net;
						net3.OnClientStateChanged = (Action<Client>)Delegate.Combine(net3.OnClientStateChanged, new Action<Client>(this.OnClientStateChanged));
					}
				}
				this.Load(this.dictionary, projectData);
				if (CommonLib.WorkType == WorkType.Client)
				{
					CommonLib.Net.QueuePackage(new ClientPackage(CommonLib.Net.Self.ID, ClientState.ProjectLoaded));
				}
				CommonLib.Net.TurnOnPackageHanlde(this);
			}
			catch
			{
				try
				{
					this.Dispose();
				}
				catch (Exception e)
				{
					Log.Error(e);
				}
				finally
				{
					if (CommonLib.WorkType == WorkType.Server)
					{
						CommonLib.Net.Stop(null);
					}
				}
				throw;
			}
			ProjectNet.project = this;
		}

		// Token: 0x060026CB RID: 9931 RVA: 0x00146E98 File Offset: 0x00145098
		public override void AddEntity(Entity entity)
		{
			base.AddEntity(entity);
		}

		// Token: 0x060026CC RID: 9932 RVA: 0x00146EA1 File Offset: 0x001450A1
		public override void RemoveEntity(Entity entity, bool disposeEntity)
		{
			base.RemoveEntity(entity, disposeEntity);
		}

		// Token: 0x060026CD RID: 9933 RVA: 0x00146EAC File Offset: 0x001450AC
		public override void GenerateEntityId(Entity entity)
		{
			for (ushort i = 1; i < 65535; i += 1)
			{
				if (!this.EntityMaps.ContainsKey((int)i))
				{
					entity.EntityId = i;
					this.EntityMaps.Add((int)i, entity);
					return;
				}
			}
		}

		// Token: 0x060026CE RID: 9934 RVA: 0x00146EF0 File Offset: 0x001450F0
		public override bool FindEntityById(ushort Id, Action<Entity> action = null)
		{
			Entity entity;
			if (this.EntityMaps.TryGetValue((int)Id, out entity))
			{
				if (action != null)
				{
					action(entity);
				}
				return true;
			}
			return false;
		}

		// Token: 0x060026CF RID: 9935 RVA: 0x00146F1C File Offset: 0x0014511C
		public void OnClientStateChanged(Client c)
		{
			c.SetProjet(this);
			if (CommonLib.WorkType == WorkType.Server)
			{
				CommonLib.Net.QueuePackage(new ClientPackage(c.ID, c.State)
				{
					Except = c
				});
				switch (c.State)
				{
				case ClientState.NotConnected:
					ProjectNet.subsystemPlayers.MakePlayerOffline(c.GUID, true);
					GC.Collect();
					return;
				case ClientState.Connected:
				{
					byte[] textureData = null;
					PlayerData playerData;
					Entity entity;
					if (ProjectNet.subsystemPlayers.MakePlayerOnline(c.GUID, out playerData, out entity))
					{
						c.CachePlayerEntity = entity;
						CommonLib.Net.QueuePackage(new PlayerDataPackage(playerData, PlayerDataPackage.DataType.AddPlayer)
						{
							Except = c
						});
					}
					if (!string.IsNullOrEmpty(ProjectNet.subsystemGameInfo.WorldSettings.BlocksTextureName))
					{
						using (Stream s = Storage.OpenFile(BlocksTexturesManager.GetFileName(ProjectNet.subsystemGameInfo.WorldSettings.BlocksTextureName), OpenFileMode.Read))
						{
							textureData = ModsManager.StreamToBytes(s);
						}
					}
					byte[] data = CommonLib.GetNowProject(this);
					CommonLib.Net.QueuePackage(new ProjectPackage(textureData, data)
					{
						To = c
					});
					return;
				}
				case ClientState.ProjectLoaded:
				{
					List<Entity> sendList = new List<Entity>();
					foreach (Entity obj in this.m_entities.Keys)
					{
						sendList.Add(obj);
					}
					CommonLib.Net.QueuePackage(new EntityPackage(sendList)
					{
						To = c
					});
					if (c.CachePlayerEntity != null)
					{
						this.AddEntity(c.CachePlayerEntity);
						c.CachePlayerEntity = null;
						return;
					}
					break;
				}
				case ClientState.LoadTerrain:
					GC.Collect();
					if (c.PlayerData != null && c.PlayerData.ComponentPlayer != null && base.FindSubsystem<SubsystemGameInfo>().WorldSettings.GameMode != GameMode.Creative)
					{
						c.PlayerData.ComponentPlayer.ComponentHealth.IsInvulnerable = true;
						return;
					}
					break;
				case ClientState.Playing:
					if (c.PlayerData == null)
					{
						CommonLib.Net.RemoveClient(c, "未知错误！该Client没有对应PlayerData");
						return;
					}
					if (c.PlayerData.ComponentPlayer != null && base.FindSubsystem<SubsystemGameInfo>().WorldSettings.GameMode != GameMode.Creative)
					{
						c.PlayerData.ComponentPlayer.ComponentHealth.IsInvulnerable = false;
						return;
					}
					break;
				default:
					return;
				}
			}
			else if (c.State == ClientState.NotConnected)
			{
				ProjectNet.subsystemPlayers.MakePlayerOffline(c.GUID, true);
				GC.Collect();
			}
		}

		// Token: 0x060026D0 RID: 9936 RVA: 0x00147190 File Offset: 0x00145390
		public void GrantClient(Client client)
		{
			if (client.State == ClientState.Playing && ProjectNet.subsystemPlayers.BlackPlayerGuidList.ContainsKey(client.GUID.ToString()))
			{
				CommonLib.Net.RemoveClientImmediate(client, "你被禁止加入该服务器");
			}
		}

		// Token: 0x060026D1 RID: 9937 RVA: 0x001471DC File Offset: 0x001453DC
		public FurnitureInventoryPanel FindFurnitureInventorPanel(Client client)
		{
			PlayerData player = ProjectNet.subsystemPlayers.PlayersData.Find((PlayerData x) => x.Client == client);
			if (player != null && player.ComponentPlayer != null)
			{
				CreativeInventoryWidget creativeWidget = new CreativeInventoryWidget(player.ComponentPlayer.Entity);
				return creativeWidget.furnitureInventoryPanel;
			}
			return null;
		}

		// Token: 0x060026D2 RID: 9938 RVA: 0x0014723C File Offset: 0x0014543C
		public void PlayerAction(byte cid, Action<ComponentPlayer> action)
		{
			Client clientByID = CommonLib.Net.GetClientByID(cid);
			Guid? guid = (clientByID != null) ? new Guid?(clientByID.GUID) : null;
			if (guid != null)
			{
				this.PlayerAction(guid, action);
			}
		}

		// Token: 0x060026D3 RID: 9939 RVA: 0x00147280 File Offset: 0x00145480
		public void PlayerAction(Guid? guid, Action<ComponentPlayer> action)
		{
			ComponentPlayer pl = ProjectNet.subsystemPlayers.ComponentPlayers.FirstOrDefault((ComponentPlayer pll) => pll.PlayerData.PlayerGUID == guid);
			if (pl != null)
			{
				action(pl);
			}
		}

		// Token: 0x060026D4 RID: 9940 RVA: 0x001472C8 File Offset: 0x001454C8
		public override List<Entity> LoadEntities(EntityDataList entityDataList)
		{
			List<Entity> list = new List<Entity>();
			Dictionary<int, Entity> dictionary = new Dictionary<int, Entity>();
			IdToEntityMap idToEntityMap = new IdToEntityMap(dictionary);
			List<EntityData> tmpList = new List<EntityData>();
			List<EntityData> toRemovePlayer = new List<EntityData>();
			for (int i = 0; i < entityDataList.EntitiesData.Count; i++)
			{
				EntityData entitiesDatum = entityDataList.EntitiesData[i];
				try
				{
					if (entitiesDatum.ValuesDictionary.ContainsKey("Player"))
					{
						ValuesDictionary palyerValue = entitiesDatum.ValuesDictionary.GetValue<ValuesDictionary>("Player");
						if (palyerValue.ContainsKey("PlayerGuid"))
						{
							Guid playerGuid = palyerValue.GetValue<Guid>("PlayerGuid");
							if (ProjectNet.subsystemPlayers.PlayersData.Find((PlayerData d) => d.PlayerGUID == playerGuid) == null)
							{
								toRemovePlayer.Add(entitiesDatum);
								goto IL_128;
							}
						}
					}
					Entity entity = new Entity(this, entitiesDatum.ValuesDictionary);
					list.Add(entity);
					if (entitiesDatum.Id != 0)
					{
						entity.EntityId = (ushort)entitiesDatum.Id;
						dictionary.Add(entitiesDatum.Id, entity);
						tmpList.Add(entitiesDatum);
					}
				}
				catch (Exception innerException)
				{
					throw new Exception("Error creating entity from template \"" + entitiesDatum.ValuesDictionary.DatabaseObject.Name + "\".", innerException);
				}
				IL_128:;
			}
			foreach (EntityData rp in toRemovePlayer)
			{
				entityDataList.EntitiesData.Remove(rp);
			}
			int num = 0;
			foreach (EntityData entitiesDatum2 in tmpList)
			{
				list[num].publicLoadEntity(entitiesDatum2.ValuesDictionary, idToEntityMap);
				num++;
			}
			return list;
		}

		// Token: 0x060026D5 RID: 9941 RVA: 0x001474C4 File Offset: 0x001456C4
		public override EntityDataList SaveEntities(IEnumerable<Entity> entities)
		{
			Dictionary<Entity, bool> dictionary = Project.DetermineNotOwnedEntities(entities);
			Dictionary<Entity, int> dictionary2 = new Dictionary<Entity, int>();
			EntityToIdMap entityToIdMap = new EntityToIdMap(dictionary2);
			foreach (Entity key in dictionary.Keys)
			{
				dictionary2.Add(key, (int)key.EntityId);
			}
			EntityDataList entityDataList = new EntityDataList();
			entityDataList.EntitiesData = new List<EntityData>(dictionary.Keys.Count);
			foreach (Entity key2 in dictionary.Keys)
			{
				EntityData entityData = new EntityData();
				entityData.Id = entityToIdMap.FindId(key2);
				entityData.ValuesDictionary = new ValuesDictionary();
				entityData.ValuesDictionary.DatabaseObject = key2.ValuesDictionary.DatabaseObject;
				key2.InternalSaveEntity(entityData.ValuesDictionary, entityToIdMap);
				entityDataList.EntitiesData.Add(entityData);
			}
			return entityDataList;
		}

		// Token: 0x060026D6 RID: 9942 RVA: 0x001475E8 File Offset: 0x001457E8
		public List<Entity> LoadEntitiesAll(EntityDataList entityDataList)
		{
			List<Entity> list = new List<Entity>();
			Dictionary<int, Entity> dictionary = new Dictionary<int, Entity>();
			IdToEntityMap idToEntityMap = new IdToEntityMap(dictionary);
			List<EntityData> tmpList = new List<EntityData>();
			List<EntityData> toRemovePlayer = new List<EntityData>();
			for (int i = 0; i < entityDataList.EntitiesData.Count; i++)
			{
				EntityData entitiesDatum = entityDataList.EntitiesData[i];
				try
				{
					if (entitiesDatum.ValuesDictionary.ContainsKey("Player"))
					{
						ValuesDictionary palyerValue = entitiesDatum.ValuesDictionary.GetValue<ValuesDictionary>("Player");
						if (palyerValue.ContainsKey("PlayerGuid"))
						{
							Guid playerGuid = palyerValue.GetValue<Guid>("PlayerGuid", CommonLib.Net.Self.GUID);
							if (ProjectNet.subsystemPlayers.PlayersData.Find((PlayerData d) => d.PlayerGUID == playerGuid) == null)
							{
								toRemovePlayer.Add(entitiesDatum);
								goto IL_12E;
							}
						}
					}
					Entity entity = new Entity(this, entitiesDatum.ValuesDictionary);
					list.Add(entity);
					entity.EntityId = (ushort)entitiesDatum.Id;
					dictionary.Add(entitiesDatum.Id, entity);
					tmpList.Add(entitiesDatum);
				}
				catch (Exception innerException)
				{
					throw new Exception("Error creating entity from template \"" + entitiesDatum.ValuesDictionary.DatabaseObject.Name + "\".", innerException);
				}
				IL_12E:;
			}
			foreach (EntityData rp in toRemovePlayer)
			{
				entityDataList.EntitiesData.Remove(rp);
			}
			int num = 0;
			foreach (EntityData entitiesDatum2 in tmpList)
			{
				list[num].publicLoadEntity(entitiesDatum2.ValuesDictionary, idToEntityMap);
				num++;
			}
			return list;
		}

		// Token: 0x060026D7 RID: 9943 RVA: 0x001477EC File Offset: 0x001459EC
		public EntityDataList SaveEntitiesAll(IEnumerable<Entity> entities)
		{
			Dictionary<Entity, int> dictionary2 = new Dictionary<Entity, int>();
			EntityToIdMap entityToIdMap = new EntityToIdMap(dictionary2);
			foreach (Entity key in entities)
			{
				dictionary2.Add(key, (int)key.EntityId);
			}
			EntityDataList entityDataList = new EntityDataList();
			entityDataList.EntitiesData = new List<EntityData>(this.dictionary.Keys.Count);
			foreach (Entity key2 in entities)
			{
				EntityData entityData = new EntityData();
				entityData.Id = entityToIdMap.FindId(key2);
				entityData.ValuesDictionary = new ValuesDictionary();
				entityData.ValuesDictionary.DatabaseObject = key2.ValuesDictionary.DatabaseObject;
				key2.InternalSaveEntity(entityData.ValuesDictionary, entityToIdMap);
				entityDataList.EntitiesData.Add(entityData);
			}
			return entityDataList;
		}

		// Token: 0x060026D8 RID: 9944 RVA: 0x001478F8 File Offset: 0x00145AF8
		public void Load(Dictionary<string, Subsystem> dictionary, ProjectData projectData)
		{
			Dictionary<Subsystem, bool> loadedSubsystems = new Dictionary<Subsystem, bool>();
			foreach (Subsystem value3 in dictionary.Values)
			{
				this.LoadSubsystem(value3, dictionary, loadedSubsystems, 0);
			}
			if (projectData.EntityDataList != null && CommonLib.WorkType != WorkType.Client)
			{
				List<Entity> entities = this.LoadEntities(projectData.EntityDataList);
				base.AddEntities(entities);
			}
		}

		// Token: 0x040019D2 RID: 6610
		private Dictionary<string, Subsystem> dictionary = new Dictionary<string, Subsystem>();

		// Token: 0x040019D3 RID: 6611
		public static SubsystemPlayers subsystemPlayers;

		// Token: 0x040019D4 RID: 6612
		public static SubsystemTerrain subsystemTerrain;

		// Token: 0x040019D5 RID: 6613
		public static SubsystemPlantBlockBehavior subsystemPlantBlockBehavior;

		// Token: 0x040019D6 RID: 6614
		public static SubsystemGrassBlockBehavior subsystemGrassBlockBehavior;

		// Token: 0x040019D7 RID: 6615
		public static SubsystemPickables subsystemPickables;

		// Token: 0x040019D8 RID: 6616
		public static SubsystemTimeOfDay subsystemTimeOfDay;

		// Token: 0x040019D9 RID: 6617
		public static SubsystemBlockEntities subsystemBlockEntities;

		// Token: 0x040019DA RID: 6618
		public static SubsystemSky subsystemSky;

		// Token: 0x040019DB RID: 6619
		public static SubsystemAudio subsystemAudio;

		// Token: 0x040019DC RID: 6620
		public static SubsystemCreatureSpawn subsystemCreatureSpawn;

		// Token: 0x040019DD RID: 6621
		public static SubsystemSpawn subsystemSpawn;

		// Token: 0x040019DE RID: 6622
		public static SubsystemGameInfo subsystemGameInfo;

		// Token: 0x040019DF RID: 6623
		public static SubsystemBodies subsystemBodies;

		// Token: 0x040019E0 RID: 6624
		public static SubsystemTime subsystemTime;

		// Token: 0x040019E1 RID: 6625
		public static SubsystemElectricity subsystemElectricity;

		// Token: 0x040019E2 RID: 6626
		public static SubsystemBlockBehaviors subsystemBlockBehaviors;

		// Token: 0x040019E3 RID: 6627
		public static SubsystemParticles subsystemParticles;

		// Token: 0x040019E4 RID: 6628
		public static SubsystemAnimatedTextures subsystemAnimatedTextures;

		// Token: 0x040019E5 RID: 6629
		public static SubsystemExplosions subsystemExplosions;

		// Token: 0x040019E6 RID: 6630
		public static SubsystemProjectiles subsystemProjectiles;

		// Token: 0x040019E7 RID: 6631
		public static SubsystemInventories inventories;

		// Token: 0x040019E8 RID: 6632
		public static ProjectNet project;

		// Token: 0x040019E9 RID: 6633
		public bool SendToClientMode;

		// Token: 0x040019EA RID: 6634
		public const string Server_Version = "x25.01.17";

		// Token: 0x040019EB RID: 6635
		public const bool IsReleaseVersion = true;

		// Token: 0x040019EC RID: 6636
		public Dictionary<int, Entity> EntityMaps = new Dictionary<int, Entity>();
	}
}
