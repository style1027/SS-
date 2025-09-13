using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using Engine;
using Engine.Serialization;
using Game.NetWork;
using GameEntitySystem;
using TemplatesDatabase;

namespace Game
{
	// Token: 0x020001FF RID: 511
	public class SubsystemSpawn : Subsystem, IUpdateable
	{
		// Token: 0x170000F5 RID: 245
		// (get) Token: 0x06000FB3 RID: 4019 RVA: 0x0009DAE6 File Offset: 0x0009BCE6
		public Dictionary<ComponentSpawn, bool>.KeyCollection Spawns
		{
			get
			{
				return this.m_spawns.Keys;
			}
		}

		// Token: 0x170000F6 RID: 246
		// (get) Token: 0x06000FB4 RID: 4020 RVA: 0x0009DAF3 File Offset: 0x0009BCF3
		public UpdateOrder UpdateOrder
		{
			get
			{
				return UpdateOrder.Default;
			}
		}

		// Token: 0x1400000E RID: 14
		// (add) Token: 0x06000FB5 RID: 4021 RVA: 0x0009DAF8 File Offset: 0x0009BCF8
		// (remove) Token: 0x06000FB6 RID: 4022 RVA: 0x0009DB30 File Offset: 0x0009BD30
		public event Action<SpawnChunk> SpawningChunk;

		// Token: 0x06000FB7 RID: 4023 RVA: 0x0009DB68 File Offset: 0x0009BD68
		public SpawnChunk GetSpawnChunk(Point2 point)
		{
			SpawnChunk value;
			this.m_chunks.TryGetValue(point, out value);
			return value;
		}

		// Token: 0x06000FB8 RID: 4024 RVA: 0x0009DB88 File Offset: 0x0009BD88
		public void Update(float dt)
		{
			if (this.m_subsystemTime.GameTime >= this.m_nextDiscardOldChunksTime)
			{
				this.m_nextDiscardOldChunksTime = this.m_subsystemTime.GameTime + 60.0;
				this.DiscardOldChunks();
			}
			if (this.m_subsystemTime.GameTime >= this.m_nextVisitedTime)
			{
				this.m_nextVisitedTime = this.m_subsystemTime.GameTime + 5.0;
				this.UpdateLastVisitedTime();
			}
			if (this.m_subsystemTime.GameTime >= this.m_nextChunkSpawnTime)
			{
				this.m_nextChunkSpawnTime = this.m_subsystemTime.GameTime + 4.0;
				this.SpawnChunks();
			}
			if (this.m_subsystemTime.GameTime >= this.m_nextDespawnTime)
			{
				this.m_nextDespawnTime = this.m_subsystemTime.GameTime + 2.0;
				this.DespawnChunks();
			}
		}

		// Token: 0x06000FB9 RID: 4025 RVA: 0x0009DC68 File Offset: 0x0009BE68
		public override void Load(ValuesDictionary valuesDictionary)
		{
			this.m_subsystemGameInfo = base.Project.FindSubsystem<SubsystemGameInfo>(true);
			this.m_subsystemPlayers = base.Project.FindSubsystem<SubsystemPlayers>(true);
			this.m_subsystemViews = base.Project.FindSubsystem<SubsystemGameWidgets>(true);
			this.m_subsystemTerrain = base.Project.FindSubsystem<SubsystemTerrain>(true);
			this.m_subsystemTime = base.Project.FindSubsystem<SubsystemTime>(true);
			foreach (KeyValuePair<string, object> item in valuesDictionary.GetValue<ValuesDictionary>("Chunks"))
			{
				ValuesDictionary valuesDictionary2 = (ValuesDictionary)item.Value;
				SpawnChunk spawnChunk = new SpawnChunk
				{
					Point = HumanReadableConverter.ConvertFromString<Point2>(item.Key),
					IsSpawned = valuesDictionary2.GetValue<bool>("IsSpawned"),
					LastVisitedTime = new double?(valuesDictionary2.GetValue<double>("LastVisitedTime"))
				};
				try
				{
					string value = valuesDictionary2.GetValue<string>("SpawnsData", string.Empty);
					if (!string.IsNullOrEmpty(value))
					{
						this.LoadSpawnsData(value, spawnChunk.SpawnsData);
					}
					this.m_chunks[spawnChunk.Point] = spawnChunk;
				}
				catch (Exception e)
				{
					Log.Warning("SubsystemSpawn:" + e.Message);
				}
			}
		}

		// Token: 0x06000FBA RID: 4026 RVA: 0x0009DDC4 File Offset: 0x0009BFC4
		public override void Save(ValuesDictionary valuesDictionary)
		{
			ValuesDictionary valuesDictionary2 = new ValuesDictionary();
			valuesDictionary.SetValue<ValuesDictionary>("Chunks", valuesDictionary2);
			foreach (SpawnChunk value2 in this.m_chunks.Values)
			{
				if (value2.LastVisitedTime != null)
				{
					ValuesDictionary valuesDictionary3 = new ValuesDictionary();
					valuesDictionary2.SetValue<ValuesDictionary>(HumanReadableConverter.ConvertToString(value2.Point), valuesDictionary3);
					valuesDictionary3.SetValue<bool>("IsSpawned", value2.IsSpawned);
					valuesDictionary3.SetValue<double>("LastVisitedTime", value2.LastVisitedTime.Value);
					string value3 = this.SaveSpawnsData(value2.SpawnsData);
					if (!string.IsNullOrEmpty(value3))
					{
						valuesDictionary3.SetValue<string>("SpawnsData", value3);
					}
				}
			}
		}

		// Token: 0x06000FBB RID: 4027 RVA: 0x0009DEA0 File Offset: 0x0009C0A0
		public override void OnEntityAdded(Entity entity)
		{
			foreach (ComponentSpawn item in entity.FindComponents<ComponentSpawn>())
			{
				this.m_spawns.Add(item, true);
			}
		}

		// Token: 0x06000FBC RID: 4028 RVA: 0x0009DEFC File Offset: 0x0009C0FC
		public override void OnEntityRemoved(Entity entity)
		{
			foreach (ComponentSpawn item in entity.FindComponents<ComponentSpawn>())
			{
				this.m_spawns.Remove(item);
			}
		}

		// Token: 0x06000FBD RID: 4029 RVA: 0x0009DF58 File Offset: 0x0009C158
		public SpawnChunk GetOrCreateSpawnChunk(Point2 point)
		{
			SpawnChunk spawnChunk = this.GetSpawnChunk(point);
			if (spawnChunk == null)
			{
				spawnChunk = new SpawnChunk
				{
					Point = point
				};
				this.m_chunks.Add(point, spawnChunk);
			}
			return spawnChunk;
		}

		// Token: 0x06000FBE RID: 4030 RVA: 0x0009DF8C File Offset: 0x0009C18C
		public void DiscardOldChunks()
		{
			List<Point2> list = new List<Point2>();
			foreach (SpawnChunk value in this.m_chunks.Values)
			{
				if (value.LastVisitedTime == null || this.m_subsystemGameInfo.TotalElapsedGameTime - value.LastVisitedTime.Value > 76800.0)
				{
					list.Add(value.Point);
				}
			}
			foreach (Point2 item in list)
			{
				this.m_chunks.Remove(item);
			}
		}

		// Token: 0x06000FBF RID: 4031 RVA: 0x0009E064 File Offset: 0x0009C264
		public void UpdateLastVisitedTime()
		{
			foreach (ComponentPlayer componentPlayer in this.m_subsystemPlayers.ComponentPlayers)
			{
				Vector2 v = new Vector2(componentPlayer.ComponentBody.Position.X, componentPlayer.ComponentBody.Position.Z);
				Vector2 p = v - new Vector2(8f);
				Vector2 p2 = v + new Vector2(8f);
				Point2 point = Terrain.ToChunk(p);
				Point2 point2 = Terrain.ToChunk(p2);
				for (int i = point.X; i <= point2.X; i++)
				{
					for (int j = point.Y; j <= point2.Y; j++)
					{
						SpawnChunk spawnChunk = this.GetSpawnChunk(new Point2(i, j));
						if (spawnChunk != null)
						{
							spawnChunk.LastVisitedTime = new double?(this.m_subsystemGameInfo.TotalElapsedGameTime);
						}
					}
				}
			}
		}

		// Token: 0x06000FC0 RID: 4032 RVA: 0x0009E180 File Offset: 0x0009C380
		public void SpawnChunks()
		{
			List<SpawnChunk> list = new List<SpawnChunk>();
			foreach (GameWidget gameWidget in this.m_subsystemViews.GameWidgets)
			{
				Vector2 v = new Vector2(gameWidget.ActiveCamera.ViewPosition.X, gameWidget.ActiveCamera.ViewPosition.Z);
				Vector2 p = v - new Vector2(40f);
				Vector2 p2 = v + new Vector2(40f);
				Point2 point = Terrain.ToChunk(p);
				Point2 point2 = Terrain.ToChunk(p2);
				for (int i = point.X; i <= point2.X; i++)
				{
					for (int j = point.Y; j <= point2.Y; j++)
					{
						Vector2 v2 = new Vector2(((float)i + 0.5f) * 16f, ((float)j + 0.5f) * 16f);
						if (Vector2.DistanceSquared(v, v2) < 1600f)
						{
							TerrainChunk chunkAtCell = this.m_subsystemTerrain.Terrain.GetChunkAtCell(Terrain.ToCell(v2.X), Terrain.ToCell(v2.Y));
							if (chunkAtCell != null && chunkAtCell.State > TerrainChunkState.InvalidPropagatedLight)
							{
								Point2 point3 = new Point2(i, j);
								SpawnChunk orCreateSpawnChunk = this.GetOrCreateSpawnChunk(point3);
								foreach (SpawnEntityData spawnsDatum in orCreateSpawnChunk.SpawnsData)
								{
									this.SpawnEntity(spawnsDatum);
								}
								orCreateSpawnChunk.SpawnsData.Clear();
								Action<SpawnChunk> spawningChunk = this.SpawningChunk;
								if (spawningChunk != null)
								{
									spawningChunk(orCreateSpawnChunk);
								}
								orCreateSpawnChunk.IsSpawned = true;
							}
						}
					}
				}
			}
			foreach (SpawnChunk item in list)
			{
				foreach (SpawnEntityData spawnsDatum2 in item.SpawnsData)
				{
					this.SpawnEntity(spawnsDatum2);
				}
				item.SpawnsData.Clear();
			}
		}

		// Token: 0x06000FC1 RID: 4033 RVA: 0x0009E434 File Offset: 0x0009C634
		public void DespawnChunks()
		{
			if (CommonLib.WorkType == WorkType.Client)
			{
				return;
			}
			List<ComponentSpawn> list = new List<ComponentSpawn>();
			foreach (ComponentSpawn key in this.m_spawns.Keys)
			{
				if (key.AutoDespawn && !key.IsDespawning)
				{
					bool flag = true;
					Vector3 position = key.ComponentFrame.Position;
					Vector2 v = new Vector2(position.X, position.Z);
					foreach (ComponentPlayer componentPlayer in this.m_subsystemPlayers.ComponentPlayers)
					{
						Vector3 viewPosition = componentPlayer.ComponentBody.Position;
						Vector2 v2 = new Vector2(viewPosition.X, viewPosition.Z);
						if (Vector2.DistanceSquared(v, v2) <= 2704f)
						{
							flag = false;
							break;
						}
					}
					if (flag)
					{
						list.Add(key);
					}
				}
			}
			foreach (ComponentSpawn item in list)
			{
				Point2 point = Terrain.ToChunk(item.ComponentFrame.Position.XZ);
				List<SpawnEntityData> spawnsData = this.GetOrCreateSpawnChunk(point).SpawnsData;
				SpawnEntityData spawnEntityData = new SpawnEntityData();
				spawnEntityData.TemplateName = item.Entity.ValuesDictionary.DatabaseObject.Name;
				spawnEntityData.Position = item.ComponentFrame.Position;
				ComponentCreature componentCreature = item.ComponentCreature;
				spawnEntityData.ConstantSpawn = (componentCreature != null && componentCreature.ConstantSpawn);
				spawnsData.Add(spawnEntityData);
				item.Despawn();
			}
		}

		// Token: 0x06000FC2 RID: 4034 RVA: 0x0009E61C File Offset: 0x0009C81C
		public void SpawnEntity(SpawnEntityData data)
		{
			if (CommonLib.WorkType == WorkType.Client)
			{
				return;
			}
			try
			{
				Entity entity = DatabaseManager.CreateEntity(base.Project, data.TemplateName, true);
				ComponentBody componentBody = entity.FindComponent<ComponentBody>(true);
				componentBody.Position = data.Position;
				componentBody.Rotation = Quaternion.CreateFromAxisAngle(Vector3.UnitY, this.m_random.Float(0f, 6.2831855f));
				ComponentCreature componentCreature = entity.FindComponent<ComponentCreature>();
				if (componentCreature != null)
				{
					componentCreature.ConstantSpawn = data.ConstantSpawn;
				}
				base.Project.AddEntity(entity);
			}
			catch (Exception ex)
			{
				Log.Error("未能生成实体 \"" + data.TemplateName + "\". 原因: " + ex.Message);
			}
		}

		// Token: 0x06000FC3 RID: 4035 RVA: 0x0009E6D8 File Offset: 0x0009C8D8
		public void LoadSpawnsData(string data, List<SpawnEntityData> creaturesData)
		{
			string[] array = data.Split(new char[]
			{
				';'
			}, StringSplitOptions.RemoveEmptyEntries);
			for (int num = 0; num < array.Length; num++)
			{
				string[] array2 = array[num].Split(new char[]
				{
					','
				}, StringSplitOptions.RemoveEmptyEntries);
				if (array2.Length < 4)
				{
					throw new InvalidOperationException("Invalid spawn data string.");
				}
				SpawnEntityData spawnEntityData = new SpawnEntityData
				{
					TemplateName = array2[0],
					Position = new Vector3
					{
						X = float.Parse(array2[1], CultureInfo.InvariantCulture),
						Y = float.Parse(array2[2], CultureInfo.InvariantCulture),
						Z = float.Parse(array2[3], CultureInfo.InvariantCulture)
					}
				};
				if (array2.Length >= 5)
				{
					spawnEntityData.ConstantSpawn = bool.Parse(array2[4]);
				}
				creaturesData.Add(spawnEntityData);
			}
		}

		// Token: 0x06000FC4 RID: 4036 RVA: 0x0009E7AC File Offset: 0x0009C9AC
		public string SaveSpawnsData(List<SpawnEntityData> spawnsData)
		{
			StringBuilder stringBuilder = new StringBuilder();
			foreach (SpawnEntityData spawnsDatum in spawnsData)
			{
				stringBuilder.Append(spawnsDatum.TemplateName);
				stringBuilder.Append(',');
				stringBuilder.Append((MathUtils.Round(spawnsDatum.Position.X * 10f) / 10f).ToString(CultureInfo.InvariantCulture));
				stringBuilder.Append(',');
				stringBuilder.Append((MathUtils.Round(spawnsDatum.Position.Y * 10f) / 10f).ToString(CultureInfo.InvariantCulture));
				stringBuilder.Append(',');
				stringBuilder.Append((MathUtils.Round(spawnsDatum.Position.Z * 10f) / 10f).ToString(CultureInfo.InvariantCulture));
				stringBuilder.Append(',');
				stringBuilder.Append(spawnsDatum.ConstantSpawn.ToString());
				stringBuilder.Append(';');
			}
			return stringBuilder.ToString();
		}

		// Token: 0x04000964 RID: 2404
		public SubsystemGameInfo m_subsystemGameInfo;

		// Token: 0x04000965 RID: 2405
		public SubsystemPlayers m_subsystemPlayers;

		// Token: 0x04000966 RID: 2406
		public SubsystemGameWidgets m_subsystemViews;

		// Token: 0x04000967 RID: 2407
		public SubsystemTerrain m_subsystemTerrain;

		// Token: 0x04000968 RID: 2408
		public SubsystemTime m_subsystemTime;

		// Token: 0x04000969 RID: 2409
		public Game.Random m_random = new Game.Random();

		// Token: 0x0400096A RID: 2410
		public double m_nextDiscardOldChunksTime = 1.0;

		// Token: 0x0400096B RID: 2411
		public double m_nextVisitedTime = 1.0;

		// Token: 0x0400096C RID: 2412
		public double m_nextChunkSpawnTime = 1.0;

		// Token: 0x0400096D RID: 2413
		public double m_nextDespawnTime = 1.0;

		// Token: 0x0400096E RID: 2414
		public Dictionary<Point2, SpawnChunk> m_chunks = new Dictionary<Point2, SpawnChunk>();

		// Token: 0x0400096F RID: 2415
		public Dictionary<ComponentSpawn, bool> m_spawns = new Dictionary<ComponentSpawn, bool>();

		// Token: 0x04000970 RID: 2416
		public const float MaxChunkAge = 76800f;

		// Token: 0x04000971 RID: 2417
		public const float VisitedRadius = 8f;

		// Token: 0x04000972 RID: 2418
		public const float SpawnRadius = 40f;

		// Token: 0x04000973 RID: 2419
		public const float DespawnRadius = 52f;
	}
}
