using System;
using System.Collections.Generic;
using System.Linq;
using Engine;
using Game.NetWork;
using Game.Server.Event;
using GameEntitySystem;
using TemplatesDatabase;

namespace Game
{
	// Token: 0x020001C2 RID: 450
	public class SubsystemCreatureSpawn : Subsystem, IUpdateable
	{
		// Token: 0x17000086 RID: 134
		// (get) Token: 0x06000BE2 RID: 3042 RVA: 0x00077BA8 File Offset: 0x00075DA8
		public static int m_totalLimit
		{
			get
			{
				return SettingsManager.Creature_TotalLimit;
			}
		}

		// Token: 0x17000087 RID: 135
		// (get) Token: 0x06000BE3 RID: 3043 RVA: 0x00077BAF File Offset: 0x00075DAF
		public Dictionary<ComponentCreature, bool>.KeyCollection Creatures
		{
			get
			{
				return this.m_creatures.Keys;
			}
		}

		// Token: 0x17000088 RID: 136
		// (get) Token: 0x06000BE4 RID: 3044 RVA: 0x00077BBC File Offset: 0x00075DBC
		public UpdateOrder UpdateOrder
		{
			get
			{
				return UpdateOrder.Default;
			}
		}

		// Token: 0x06000BE5 RID: 3045 RVA: 0x00077BC0 File Offset: 0x00075DC0
		public void Update(float dt)
		{
			if (CommonLib.WorkType == WorkType.Client)
			{
				return;
			}
			if (!CreatureSpawnEventManager.Update(this, dt))
			{
				return;
			}
			if (this.m_subsystemGameInfo.WorldSettings.EnvironmentBehaviorMode == EnvironmentBehaviorMode.Living)
			{
				if (this.m_subsystemTime.PeriodicGameTimeEvent((double)SubsystemCreatureSpawn.m_constantSpawnIntervalTime, 0.0))
				{
					if (this.m_newSpawnChunks.Count > 0)
					{
						this.m_newSpawnChunks.RandomShuffle((int max) => this.m_random.Int(0, max - 1));
						foreach (SpawnChunk newSpawnChunk in this.m_newSpawnChunks)
						{
							this.SpawnChunkCreatures(newSpawnChunk, this.GetSpawnFactorByPlayerCount(), false);
						}
						this.m_newSpawnChunks.Clear();
					}
					if (this.m_spawnChunks.Count > 0)
					{
						this.m_spawnChunks.RandomShuffle((int max) => this.m_random.Int(0, max - 1));
						foreach (SpawnChunk spawnChunk in this.m_spawnChunks)
						{
							this.SpawnChunkCreatures(spawnChunk, 2, true);
						}
						this.m_spawnChunks.Clear();
					}
				}
				if (this.m_subsystemTime.PeriodicGameTimeEvent((double)SubsystemCreatureSpawn.m_spawnIntervalTime, 2.0))
				{
					this.SpawnRandomCreature();
				}
			}
		}

		// Token: 0x06000BE6 RID: 3046 RVA: 0x00077D28 File Offset: 0x00075F28
		public override void Load(ValuesDictionary valuesDictionary)
		{
			this.m_subsystemGameInfo = base.Project.FindSubsystem<SubsystemGameInfo>(true);
			this.m_subsystemSpawn = base.Project.FindSubsystem<SubsystemSpawn>(true);
			this.m_subsystemTerrain = base.Project.FindSubsystem<SubsystemTerrain>(true);
			this.m_subsystemTime = base.Project.FindSubsystem<SubsystemTime>(true);
			this.m_subsystemSky = base.Project.FindSubsystem<SubsystemSky>(true);
			this.m_subsystemBodies = base.Project.FindSubsystem<SubsystemBodies>(true);
			this.m_subsystemViews = base.Project.FindSubsystem<SubsystemGameWidgets>(true);
			this.m_subsystemPlayers = base.Project.FindSubsystem<SubsystemPlayers>(true);
			TerrainGenerationMode terrainGenerationMode = this.m_subsystemGameInfo.WorldSettings.TerrainGenerationMode;
			if (terrainGenerationMode == TerrainGenerationMode.Cave)
			{
				this.InitializeCreatureTypesCave();
			}
			else
			{
				this.InitializeCreatureTypes();
			}
			this.m_subsystemSpawn.SpawningChunk += delegate(SpawnChunk chunk)
			{
				this.m_spawnChunks.Add(chunk);
				if (!chunk.IsSpawned)
				{
					this.m_newSpawnChunks.Add(chunk);
				}
			};
		}

		// Token: 0x06000BE7 RID: 3047 RVA: 0x00077E00 File Offset: 0x00076000
		public void CreateEntity(string TemplateName, Vector3 position, ComponentMiner componentMiner, SubsystemAudio subsystemAudio)
		{
			if (CommonLib.WorkType == WorkType.Client)
			{
				return;
			}
			Entity entity = DatabaseManager.CreateEntity(base.Project, TemplateName, true);
			ComponentFrame componentFrame = entity.FindComponent<ComponentFrame>();
			componentFrame.Position = position;
			componentFrame.Rotation = Quaternion.CreateFromAxisAngle(Vector3.UnitY, this.m_random.Float(0f, 6.2831855f));
			entity.FindComponent<ComponentSpawn>(true).SpawnDuration = 0f;
			base.Project.AddEntity(entity);
			if (componentMiner != null)
			{
				componentMiner.RemoveActiveTool(1);
			}
			if (subsystemAudio != null)
			{
				subsystemAudio.PlaySound("Audio/BlockPlaced", 1f, 0f, position, 3f, true);
			}
		}

		// Token: 0x06000BE8 RID: 3048 RVA: 0x00077EA0 File Offset: 0x000760A0
		public override void OnEntityAdded(Entity entity)
		{
			foreach (ComponentCreature item in entity.FindComponents<ComponentCreature>())
			{
				this.m_creatures.Add(item, true);
			}
			CreatureSpawnEventManager.OnEntityAdded(this, entity);
		}

		// Token: 0x06000BE9 RID: 3049 RVA: 0x00077F04 File Offset: 0x00076104
		public override void OnEntityRemoved(Entity entity)
		{
			foreach (ComponentCreature item in entity.FindComponents<ComponentCreature>())
			{
				this.m_creatures.Remove(item);
			}
			CreatureSpawnEventManager.OnEntityRemoved(this, entity);
		}

		// Token: 0x06000BEA RID: 3050 RVA: 0x00077F68 File Offset: 0x00076168
		public void InitializeCreatureTypes()
		{
			this.m_creatureTypes.Add(new SubsystemCreatureSpawn.CreatureType("Duck", SpawnLocationType.Surface, true, false)
			{
				SpawnSuitabilityFunction = delegate(SubsystemCreatureSpawn.CreatureType creatureType, Point3 point)
				{
					float num97 = this.m_subsystemTerrain.TerrainContentsGenerator.CalculateOceanShoreDistance((float)point.X, (float)point.Z);
					int humidity26 = this.m_subsystemTerrain.Terrain.GetHumidity(point.X, point.Z);
					int temperature38 = this.m_subsystemTerrain.Terrain.GetTemperature(point.X, point.Z);
					int num98 = Terrain.ExtractContents(this.m_subsystemTerrain.Terrain.GetCellValueFast(point.X, point.Y - 1, point.Z));
					int topHeight3 = this.m_subsystemTerrain.Terrain.GetTopHeight(point.X, point.Z);
					if (humidity26 <= 8 || temperature38 <= 4 || num97 <= 30f || point.Y < topHeight3 || (!(BlocksManager.Blocks[num98] is LeavesBlock24) && num98 != 18 && num98 != 8 && num98 != 2))
					{
						return 0f;
					}
					return 2.5f;
				},
				SpawnFunction = ((SubsystemCreatureSpawn.CreatureType creatureType, Point3 point) => this.SpawnCreatures(creatureType, "Duck", point, 1).Count)
			});
			this.m_creatureTypes.Add(new SubsystemCreatureSpawn.CreatureType("Raven", SpawnLocationType.Surface, true, false)
			{
				SpawnSuitabilityFunction = delegate(SubsystemCreatureSpawn.CreatureType creatureType, Point3 point)
				{
					float num95 = this.m_subsystemTerrain.TerrainContentsGenerator.CalculateOceanShoreDistance((float)point.X, (float)point.Z);
					int temperature37 = this.m_subsystemTerrain.Terrain.GetTemperature(point.X, point.Z);
					int humidity25 = this.m_subsystemTerrain.Terrain.GetHumidity(point.X, point.Z);
					int num96 = Terrain.ExtractContents(this.m_subsystemTerrain.Terrain.GetCellValueFast(point.X, point.Y - 1, point.Z));
					int topHeight2 = this.m_subsystemTerrain.Terrain.GetTopHeight(point.X, point.Z);
					if ((humidity25 > 8 && temperature37 > 4) || num95 <= 30f || point.Y < topHeight2 || (!(BlocksManager.Blocks[num96] is LeavesBlock24) && num96 != 62 && num96 != 8 && num96 != 2 && num96 != 7))
					{
						return 0f;
					}
					return 2.5f;
				},
				SpawnFunction = ((SubsystemCreatureSpawn.CreatureType creatureType, Point3 point) => this.SpawnCreatures(creatureType, "Raven", point, 1).Count)
			});
			this.m_creatureTypes.Add(new SubsystemCreatureSpawn.CreatureType("Seagull", SpawnLocationType.Surface, true, false)
			{
				SpawnSuitabilityFunction = delegate(SubsystemCreatureSpawn.CreatureType creatureType, Point3 point)
				{
					float num93 = this.m_subsystemTerrain.TerrainContentsGenerator.CalculateOceanShoreDistance((float)point.X, (float)point.Z);
					int num94 = Terrain.ExtractContents(this.m_subsystemTerrain.Terrain.GetCellValueFast(point.X, point.Y - 1, point.Z));
					int topHeight = this.m_subsystemTerrain.Terrain.GetTopHeight(point.X, point.Z);
					if (num93 <= -100f || num93 >= 40f || point.Y < topHeight || (num94 != 18 && num94 != 7 && num94 != 6 && num94 != 62))
					{
						return 0f;
					}
					return 2.5f;
				},
				SpawnFunction = ((SubsystemCreatureSpawn.CreatureType creatureType, Point3 point) => this.SpawnCreatures(creatureType, "Seagull", point, 1).Count)
			});
			this.m_creatureTypes.Add(new SubsystemCreatureSpawn.CreatureType("Wildboar", SpawnLocationType.Surface, false, false)
			{
				SpawnSuitabilityFunction = delegate(SubsystemCreatureSpawn.CreatureType creatureType, Point3 point)
				{
					float num91 = this.m_subsystemTerrain.TerrainContentsGenerator.CalculateOceanShoreDistance((float)point.X, (float)point.Z);
					int humidity24 = this.m_subsystemTerrain.Terrain.GetHumidity(point.X, point.Z);
					int num92 = Terrain.ExtractContents(this.m_subsystemTerrain.Terrain.GetCellValueFast(point.X, point.Y - 1, point.Z));
					if (num91 <= 20f || humidity24 <= 8 || point.Y >= 80 || (num92 != 8 && num92 != 2))
					{
						return 0f;
					}
					return 0.25f;
				},
				SpawnFunction = ((SubsystemCreatureSpawn.CreatureType creatureType, Point3 point) => this.SpawnCreatures(creatureType, "Wildboar", point, 1).Count)
			});
			this.m_creatureTypes.Add(new SubsystemCreatureSpawn.CreatureType("Brown Cattle", SpawnLocationType.Surface, false, false)
			{
				SpawnSuitabilityFunction = delegate(SubsystemCreatureSpawn.CreatureType creatureType, Point3 point)
				{
					float num89 = this.m_subsystemTerrain.TerrainContentsGenerator.CalculateOceanShoreDistance((float)point.X, (float)point.Z);
					int humidity23 = this.m_subsystemTerrain.Terrain.GetHumidity(point.X, point.Z);
					int temperature36 = this.m_subsystemTerrain.Terrain.GetTemperature(point.X, point.Z);
					int num90 = Terrain.ExtractContents(this.m_subsystemTerrain.Terrain.GetCellValueFast(point.X, point.Y - 1, point.Z));
					if (num89 <= 20f || humidity23 <= 4 || temperature36 < 8 || point.Y >= 70 || (num90 != 8 && num90 != 2))
					{
						return 0f;
					}
					return 0.05f;
				},
				SpawnFunction = delegate(SubsystemCreatureSpawn.CreatureType creatureType, Point3 point)
				{
					int num87 = this.m_random.Int(3, 5);
					int num88 = MathUtils.Min(this.m_random.Int(1, 3), num87);
					int count2 = num87 - num88;
					return this.SpawnCreatures(creatureType, "Bull_Brown", point, num88).Count + this.SpawnCreatures(creatureType, "Cow_Brown", point, count2).Count;
				}
			});
			this.m_creatureTypes.Add(new SubsystemCreatureSpawn.CreatureType("Black Cattle", SpawnLocationType.Surface, false, false)
			{
				SpawnSuitabilityFunction = delegate(SubsystemCreatureSpawn.CreatureType creatureType, Point3 point)
				{
					float num85 = this.m_subsystemTerrain.TerrainContentsGenerator.CalculateOceanShoreDistance((float)point.X, (float)point.Z);
					int humidity22 = this.m_subsystemTerrain.Terrain.GetHumidity(point.X, point.Z);
					int temperature35 = this.m_subsystemTerrain.Terrain.GetTemperature(point.X, point.Z);
					int num86 = Terrain.ExtractContents(this.m_subsystemTerrain.Terrain.GetCellValueFast(point.X, point.Y - 1, point.Z));
					if (num85 <= 20f || humidity22 <= 4 || temperature35 >= 8 || point.Y >= 70 || (num86 != 8 && num86 != 2))
					{
						return 0f;
					}
					return 0.05f;
				},
				SpawnFunction = delegate(SubsystemCreatureSpawn.CreatureType creatureType, Point3 point)
				{
					int num83 = this.m_random.Int(3, 5);
					int num84 = MathUtils.Min(this.m_random.Int(1, 3), num83);
					int count = num83 - num84;
					return this.SpawnCreatures(creatureType, "Bull_Black", point, num84).Count + this.SpawnCreatures(creatureType, "Cow_Black", point, count).Count;
				}
			});
			this.m_creatureTypes.Add(new SubsystemCreatureSpawn.CreatureType("White Bull", SpawnLocationType.Surface, false, false)
			{
				SpawnSuitabilityFunction = delegate(SubsystemCreatureSpawn.CreatureType creatureType, Point3 point)
				{
					float num81 = this.m_subsystemTerrain.TerrainContentsGenerator.CalculateOceanShoreDistance((float)point.X, (float)point.Z);
					int humidity21 = this.m_subsystemTerrain.Terrain.GetHumidity(point.X, point.Z);
					int temperature34 = this.m_subsystemTerrain.Terrain.GetTemperature(point.X, point.Z);
					int num82 = Terrain.ExtractContents(this.m_subsystemTerrain.Terrain.GetCellValueFast(point.X, point.Y - 1, point.Z));
					if (num81 <= 20f || humidity21 <= 8 || temperature34 >= 4 || point.Y >= 70 || (num82 != 8 && num82 != 2))
					{
						return 0f;
					}
					return 0.01f;
				},
				SpawnFunction = ((SubsystemCreatureSpawn.CreatureType creatureType, Point3 point) => this.SpawnCreatures(creatureType, "Bull_White", point, 1).Count)
			});
			this.m_creatureTypes.Add(new SubsystemCreatureSpawn.CreatureType("Gray Wolves", SpawnLocationType.Surface, false, false)
			{
				SpawnSuitabilityFunction = delegate(SubsystemCreatureSpawn.CreatureType creatureType, Point3 point)
				{
					float num79 = this.m_subsystemTerrain.TerrainContentsGenerator.CalculateOceanShoreDistance((float)point.X, (float)point.Z);
					int humidity20 = this.m_subsystemTerrain.Terrain.GetHumidity(point.X, point.Z);
					int num80 = Terrain.ExtractContents(this.m_subsystemTerrain.Terrain.GetCellValueFast(point.X, point.Y - 1, point.Z));
					if (num79 <= 40f || humidity20 < 8 || point.Y >= 100 || (num80 != 8 && num80 != 2))
					{
						return 0f;
					}
					return 0.075f;
				},
				SpawnFunction = ((SubsystemCreatureSpawn.CreatureType creatureType, Point3 point) => this.SpawnCreatures(creatureType, "Wolf_Gray", point, this.m_random.Int(1, 3)).Count)
			});
			this.m_creatureTypes.Add(new SubsystemCreatureSpawn.CreatureType("Coyotes", SpawnLocationType.Surface, false, false)
			{
				SpawnSuitabilityFunction = delegate(SubsystemCreatureSpawn.CreatureType creatureType, Point3 point)
				{
					float num77 = this.m_subsystemTerrain.TerrainContentsGenerator.CalculateOceanShoreDistance((float)point.X, (float)point.Z);
					int humidity19 = this.m_subsystemTerrain.Terrain.GetHumidity(point.X, point.Z);
					int temperature33 = this.m_subsystemTerrain.Terrain.GetTemperature(point.X, point.Z);
					int num78 = Terrain.ExtractContents(this.m_subsystemTerrain.Terrain.GetCellValueFast(point.X, point.Y - 1, point.Z));
					if (num77 <= 40f || temperature33 <= 8 || humidity19 >= 8 || humidity19 < 2 || point.Y >= 100 || num78 != 7)
					{
						return 0f;
					}
					return 0.075f;
				},
				SpawnFunction = ((SubsystemCreatureSpawn.CreatureType creatureType, Point3 point) => this.SpawnCreatures(creatureType, "Wolf_Coyote", point, this.m_random.Int(1, 3)).Count)
			});
			this.m_creatureTypes.Add(new SubsystemCreatureSpawn.CreatureType("Brown Bears", SpawnLocationType.Surface, false, false)
			{
				SpawnSuitabilityFunction = delegate(SubsystemCreatureSpawn.CreatureType creatureType, Point3 point)
				{
					float num75 = this.m_subsystemTerrain.TerrainContentsGenerator.CalculateOceanShoreDistance((float)point.X, (float)point.Z);
					int temperature32 = this.m_subsystemTerrain.Terrain.GetTemperature(point.X, point.Z);
					int humidity18 = this.m_subsystemTerrain.Terrain.GetHumidity(point.X, point.Z);
					int num76 = Terrain.ExtractContents(this.m_subsystemTerrain.Terrain.GetCellValueFast(point.X, point.Y - 1, point.Z));
					if (num75 <= 40f || humidity18 < 4 || temperature32 < 8 || point.Y >= 110 || (num76 != 8 && num76 != 2 && num76 != 3))
					{
						return 0f;
					}
					return 0.1f;
				},
				SpawnFunction = ((SubsystemCreatureSpawn.CreatureType creatureType, Point3 point) => this.SpawnCreatures(creatureType, "Bear_Brown", point, 1).Count)
			});
			this.m_creatureTypes.Add(new SubsystemCreatureSpawn.CreatureType("Black Bears", SpawnLocationType.Surface, false, false)
			{
				SpawnSuitabilityFunction = delegate(SubsystemCreatureSpawn.CreatureType creatureType, Point3 point)
				{
					float num73 = this.m_subsystemTerrain.TerrainContentsGenerator.CalculateOceanShoreDistance((float)point.X, (float)point.Z);
					int temperature31 = this.m_subsystemTerrain.Terrain.GetTemperature(point.X, point.Z);
					int humidity17 = this.m_subsystemTerrain.Terrain.GetHumidity(point.X, point.Z);
					int num74 = Terrain.ExtractContents(this.m_subsystemTerrain.Terrain.GetCellValueFast(point.X, point.Y - 1, point.Z));
					if (num73 <= 40f || humidity17 < 4 || temperature31 >= 8 || point.Y >= 120 || (num74 != 8 && num74 != 2 && num74 != 3))
					{
						return 0f;
					}
					return 0.1f;
				},
				SpawnFunction = ((SubsystemCreatureSpawn.CreatureType creatureType, Point3 point) => this.SpawnCreatures(creatureType, "Bear_Black", point, 1).Count)
			});
			this.m_creatureTypes.Add(new SubsystemCreatureSpawn.CreatureType("Polar Bears", SpawnLocationType.Surface, false, false)
			{
				SpawnSuitabilityFunction = delegate(SubsystemCreatureSpawn.CreatureType creatureType, Point3 point)
				{
					float num71 = this.m_subsystemTerrain.TerrainContentsGenerator.CalculateOceanShoreDistance((float)point.X, (float)point.Z);
					int temperature30 = this.m_subsystemTerrain.Terrain.GetTemperature(point.X, point.Z);
					int num72 = Terrain.ExtractContents(this.m_subsystemTerrain.Terrain.GetCellValueFast(point.X, point.Y - 1, point.Z));
					if (num71 <= -40f || temperature30 >= 8 || point.Y >= 80 || num72 != 62)
					{
						return 0f;
					}
					return 0.1f;
				},
				SpawnFunction = ((SubsystemCreatureSpawn.CreatureType creatureType, Point3 point) => this.SpawnCreatures(creatureType, "Bear_Polar", point, 1).Count)
			});
			this.m_creatureTypes.Add(new SubsystemCreatureSpawn.CreatureType("Horses", SpawnLocationType.Surface, false, false)
			{
				SpawnSuitabilityFunction = delegate(SubsystemCreatureSpawn.CreatureType creatureType, Point3 point)
				{
					float num69 = this.m_subsystemTerrain.TerrainContentsGenerator.CalculateOceanShoreDistance((float)point.X, (float)point.Z);
					int temperature29 = this.m_subsystemTerrain.Terrain.GetTemperature(point.X, point.Z);
					int humidity16 = this.m_subsystemTerrain.Terrain.GetHumidity(point.X, point.Z);
					int num70 = Terrain.ExtractContents(this.m_subsystemTerrain.Terrain.GetCellValueFast(point.X, point.Y - 1, point.Z));
					if (num69 <= 20f || temperature29 <= 3 || humidity16 <= 6 || point.Y >= 80 || (num70 != 8 && num70 != 2 && num70 != 3))
					{
						return 0f;
					}
					return 0.05f;
				},
				SpawnFunction = delegate(SubsystemCreatureSpawn.CreatureType creatureType, Point3 point)
				{
					int temperature28 = this.m_subsystemTerrain.Terrain.GetTemperature(point.X, point.Z);
					int num68 = 0;
					if (this.m_random.Float(0f, 1f) < 0.35f)
					{
						num68 += this.SpawnCreatures(creatureType, "Horse_Black", point, 1).Count;
					}
					if (this.m_random.Float(0f, 1f) < 0.5f)
					{
						num68 += this.SpawnCreatures(creatureType, "Horse_Bay", point, 1).Count;
					}
					if (this.m_random.Float(0f, 1f) < 0.5f)
					{
						num68 += this.SpawnCreatures(creatureType, "Horse_Chestnut", point, 1).Count;
					}
					if (temperature28 > 8 && this.m_random.Float(0f, 1f) < 0.3f)
					{
						num68 += this.SpawnCreatures(creatureType, "Horse_Palomino", point, 1).Count;
					}
					if (temperature28 < 8 && this.m_random.Float(0f, 1f) < 0.3f)
					{
						num68 += this.SpawnCreatures(creatureType, "Horse_White", point, 1).Count;
					}
					return num68;
				}
			});
			this.m_creatureTypes.Add(new SubsystemCreatureSpawn.CreatureType("Camels", SpawnLocationType.Surface, false, false)
			{
				SpawnSuitabilityFunction = delegate(SubsystemCreatureSpawn.CreatureType creatureType, Point3 point)
				{
					float num66 = this.m_subsystemTerrain.TerrainContentsGenerator.CalculateOceanShoreDistance((float)point.X, (float)point.Z);
					int temperature27 = this.m_subsystemTerrain.Terrain.GetTemperature(point.X, point.Z);
					int humidity15 = this.m_subsystemTerrain.Terrain.GetHumidity(point.X, point.Z);
					int num67 = Terrain.ExtractContents(this.m_subsystemTerrain.Terrain.GetCellValueFast(point.X, point.Y - 1, point.Z));
					if (num66 <= 20f || temperature27 <= 8 || humidity15 >= 8 || point.Y >= 80 || num67 != 7)
					{
						return 0f;
					}
					return 0.05f;
				},
				SpawnFunction = ((SubsystemCreatureSpawn.CreatureType creatureType, Point3 point) => this.SpawnCreatures(creatureType, "Camel", point, this.m_random.Int(1, 2)).Count)
			});
			this.m_creatureTypes.Add(new SubsystemCreatureSpawn.CreatureType("Donkeys", SpawnLocationType.Surface, false, false)
			{
				SpawnSuitabilityFunction = delegate(SubsystemCreatureSpawn.CreatureType creatureType, Point3 point)
				{
					float num64 = this.m_subsystemTerrain.TerrainContentsGenerator.CalculateOceanShoreDistance((float)point.X, (float)point.Z);
					int temperature26 = this.m_subsystemTerrain.Terrain.GetTemperature(point.X, point.Z);
					int num65 = Terrain.ExtractContents(this.m_subsystemTerrain.Terrain.GetCellValueFast(point.X, point.Y - 1, point.Z));
					if (num64 <= 20f || temperature26 <= 6 || point.Y >= 120 || (num65 != 8 && num65 != 2 && num65 != 3 && num65 != 7))
					{
						return 0f;
					}
					return 0.05f;
				},
				SpawnFunction = ((SubsystemCreatureSpawn.CreatureType creatureType, Point3 point) => this.SpawnCreatures(creatureType, "Donkey", point, 1).Count)
			});
			this.m_creatureTypes.Add(new SubsystemCreatureSpawn.CreatureType("Giraffes", SpawnLocationType.Surface, false, false)
			{
				SpawnSuitabilityFunction = delegate(SubsystemCreatureSpawn.CreatureType creatureType, Point3 point)
				{
					float num62 = this.m_subsystemTerrain.TerrainContentsGenerator.CalculateOceanShoreDistance((float)point.X, (float)point.Z);
					int temperature25 = this.m_subsystemTerrain.Terrain.GetTemperature(point.X, point.Z);
					int humidity14 = this.m_subsystemTerrain.Terrain.GetHumidity(point.X, point.Z);
					int num63 = Terrain.ExtractContents(this.m_subsystemTerrain.Terrain.GetCellValueFast(point.X, point.Y - 1, point.Z));
					if (num62 <= 20f || temperature25 <= 8 || humidity14 <= 7 || point.Y >= 75 || (num63 != 8 && num63 != 2 && num63 != 3))
					{
						return 0f;
					}
					return 0.03f;
				},
				SpawnFunction = ((SubsystemCreatureSpawn.CreatureType creatureType, Point3 point) => this.SpawnCreatures(creatureType, "Giraffe", point, this.m_random.Int(1, 2)).Count)
			});
			this.m_creatureTypes.Add(new SubsystemCreatureSpawn.CreatureType("Rhinos", SpawnLocationType.Surface, false, false)
			{
				SpawnSuitabilityFunction = delegate(SubsystemCreatureSpawn.CreatureType creatureType, Point3 point)
				{
					float num60 = this.m_subsystemTerrain.TerrainContentsGenerator.CalculateOceanShoreDistance((float)point.X, (float)point.Z);
					int temperature24 = this.m_subsystemTerrain.Terrain.GetTemperature(point.X, point.Z);
					int humidity13 = this.m_subsystemTerrain.Terrain.GetHumidity(point.X, point.Z);
					int num61 = Terrain.ExtractContents(this.m_subsystemTerrain.Terrain.GetCellValueFast(point.X, point.Y - 1, point.Z));
					if (num60 <= 40f || temperature24 <= 8 || humidity13 <= 7 || point.Y >= 75 || (num61 != 8 && num61 != 2 && num61 != 3))
					{
						return 0f;
					}
					return 0.04f;
				},
				SpawnFunction = ((SubsystemCreatureSpawn.CreatureType creatureType, Point3 point) => this.SpawnCreatures(creatureType, "Rhino", point, 1).Count)
			});
			this.m_creatureTypes.Add(new SubsystemCreatureSpawn.CreatureType("Tigers", SpawnLocationType.Surface, false, false)
			{
				SpawnSuitabilityFunction = delegate(SubsystemCreatureSpawn.CreatureType creatureType, Point3 point)
				{
					float num58 = this.m_subsystemTerrain.TerrainContentsGenerator.CalculateOceanShoreDistance((float)point.X, (float)point.Z);
					int humidity12 = this.m_subsystemTerrain.Terrain.GetHumidity(point.X, point.Z);
					int num59 = Terrain.ExtractContents(this.m_subsystemTerrain.Terrain.GetCellValueFast(point.X, point.Y - 1, point.Z));
					if (num58 <= 40f || humidity12 <= 8 || point.Y >= 80 || (num59 != 8 && num59 != 2 && num59 != 3 && num59 != 7))
					{
						return 0f;
					}
					return 0.025f;
				},
				SpawnFunction = ((SubsystemCreatureSpawn.CreatureType creatureType, Point3 point) => this.SpawnCreatures(creatureType, "Tiger", point, 1).Count)
			});
			this.m_creatureTypes.Add(new SubsystemCreatureSpawn.CreatureType("White Tigers", SpawnLocationType.Surface, false, false)
			{
				SpawnSuitabilityFunction = delegate(SubsystemCreatureSpawn.CreatureType creatureType, Point3 point)
				{
					float num56 = this.m_subsystemTerrain.TerrainContentsGenerator.CalculateOceanShoreDistance((float)point.X, (float)point.Z);
					int temperature23 = this.m_subsystemTerrain.Terrain.GetTemperature(point.X, point.Z);
					this.m_subsystemTerrain.Terrain.GetHumidity(point.X, point.Z);
					int num57 = Terrain.ExtractContents(this.m_subsystemTerrain.Terrain.GetCellValueFast(point.X, point.Y - 1, point.Z));
					if (num56 <= 40f || temperature23 >= 2 || point.Y >= 90 || (num57 != 8 && num57 != 2 && num57 != 3 && num57 != 7 && num57 != 62))
					{
						return 0f;
					}
					return 0.025f;
				},
				SpawnFunction = ((SubsystemCreatureSpawn.CreatureType creatureType, Point3 point) => this.SpawnCreatures(creatureType, "Tiger_White", point, 1).Count)
			});
			this.m_creatureTypes.Add(new SubsystemCreatureSpawn.CreatureType("Lions", SpawnLocationType.Surface, false, false)
			{
				SpawnSuitabilityFunction = delegate(SubsystemCreatureSpawn.CreatureType creatureType, Point3 point)
				{
					float num54 = this.m_subsystemTerrain.TerrainContentsGenerator.CalculateOceanShoreDistance((float)point.X, (float)point.Z);
					int temperature22 = this.m_subsystemTerrain.Terrain.GetTemperature(point.X, point.Z);
					int num55 = Terrain.ExtractContents(this.m_subsystemTerrain.Terrain.GetCellValueFast(point.X, point.Y - 1, point.Z));
					if (num54 <= 40f || temperature22 <= 8 || point.Y >= 80 || (num55 != 8 && num55 != 2 && num55 != 3 && num55 != 7))
					{
						return 0f;
					}
					return 0.05f;
				},
				SpawnFunction = ((SubsystemCreatureSpawn.CreatureType creatureType, Point3 point) => this.SpawnCreatures(creatureType, "Lion", point, 1).Count)
			});
			this.m_creatureTypes.Add(new SubsystemCreatureSpawn.CreatureType("Jaguars", SpawnLocationType.Surface, false, false)
			{
				SpawnSuitabilityFunction = delegate(SubsystemCreatureSpawn.CreatureType creatureType, Point3 point)
				{
					float num52 = this.m_subsystemTerrain.TerrainContentsGenerator.CalculateOceanShoreDistance((float)point.X, (float)point.Z);
					int temperature21 = this.m_subsystemTerrain.Terrain.GetTemperature(point.X, point.Z);
					int humidity11 = this.m_subsystemTerrain.Terrain.GetHumidity(point.X, point.Z);
					int num53 = Terrain.ExtractContents(this.m_subsystemTerrain.Terrain.GetCellValueFast(point.X, point.Y - 1, point.Z));
					if (num52 <= 40f || humidity11 <= 8 || temperature21 <= 8 || point.Y >= 100 || (num53 != 8 && num53 != 2 && num53 != 3 && num53 != 7 && num53 != 12))
					{
						return 0f;
					}
					return 0.04f;
				},
				SpawnFunction = ((SubsystemCreatureSpawn.CreatureType creatureType, Point3 point) => this.SpawnCreatures(creatureType, "Jaguar", point, 1).Count)
			});
			this.m_creatureTypes.Add(new SubsystemCreatureSpawn.CreatureType("Leopards", SpawnLocationType.Surface, false, false)
			{
				SpawnSuitabilityFunction = delegate(SubsystemCreatureSpawn.CreatureType creatureType, Point3 point)
				{
					float num50 = this.m_subsystemTerrain.TerrainContentsGenerator.CalculateOceanShoreDistance((float)point.X, (float)point.Z);
					int temperature20 = this.m_subsystemTerrain.Terrain.GetTemperature(point.X, point.Z);
					this.m_subsystemTerrain.Terrain.GetHumidity(point.X, point.Z);
					int num51 = Terrain.ExtractContents(this.m_subsystemTerrain.Terrain.GetCellValueFast(point.X, point.Y - 1, point.Z));
					if (num50 <= 40f || temperature20 <= 8 || point.Y >= 120 || (num51 != 8 && num51 != 2 && num51 != 3 && num51 != 7 && num51 != 12))
					{
						return 0f;
					}
					return 0.04f;
				},
				SpawnFunction = ((SubsystemCreatureSpawn.CreatureType creatureType, Point3 point) => this.SpawnCreatures(creatureType, "Leopard", point, 1).Count)
			});
			this.m_creatureTypes.Add(new SubsystemCreatureSpawn.CreatureType("Zebras", SpawnLocationType.Surface, false, false)
			{
				SpawnSuitabilityFunction = delegate(SubsystemCreatureSpawn.CreatureType creatureType, Point3 point)
				{
					float num48 = this.m_subsystemTerrain.TerrainContentsGenerator.CalculateOceanShoreDistance((float)point.X, (float)point.Z);
					int temperature19 = this.m_subsystemTerrain.Terrain.GetTemperature(point.X, point.Z);
					int humidity10 = this.m_subsystemTerrain.Terrain.GetHumidity(point.X, point.Z);
					int num49 = Terrain.ExtractContents(this.m_subsystemTerrain.Terrain.GetCellValueFast(point.X, point.Y - 1, point.Z));
					if (num48 <= 20f || temperature19 <= 8 || humidity10 <= 7 || point.Y >= 80 || (num49 != 8 && num49 != 2 && num49 != 3))
					{
						return 0f;
					}
					return 0.05f;
				},
				SpawnFunction = ((SubsystemCreatureSpawn.CreatureType creatureType, Point3 point) => this.SpawnCreatures(creatureType, "Zebra", point, this.m_random.Int(1, 2)).Count)
			});
			this.m_creatureTypes.Add(new SubsystemCreatureSpawn.CreatureType("Gnus", SpawnLocationType.Surface, false, false)
			{
				SpawnSuitabilityFunction = delegate(SubsystemCreatureSpawn.CreatureType creatureType, Point3 point)
				{
					float num46 = this.m_subsystemTerrain.TerrainContentsGenerator.CalculateOceanShoreDistance((float)point.X, (float)point.Z);
					int temperature18 = this.m_subsystemTerrain.Terrain.GetTemperature(point.X, point.Z);
					int num47 = Terrain.ExtractContents(this.m_subsystemTerrain.Terrain.GetCellValueFast(point.X, point.Y - 1, point.Z));
					if (num46 <= 20f || temperature18 <= 8 || point.Y >= 80 || (num47 != 8 && num47 != 2 && num47 != 3))
					{
						return 0f;
					}
					return 0.05f;
				},
				SpawnFunction = ((SubsystemCreatureSpawn.CreatureType creatureType, Point3 point) => this.SpawnCreatures(creatureType, "Gnu", point, this.m_random.Int(1, 2)).Count)
			});
			this.m_creatureTypes.Add(new SubsystemCreatureSpawn.CreatureType("Reindeers", SpawnLocationType.Surface, false, false)
			{
				SpawnSuitabilityFunction = delegate(SubsystemCreatureSpawn.CreatureType creatureType, Point3 point)
				{
					int temperature17 = this.m_subsystemTerrain.Terrain.GetTemperature(point.X, point.Z);
					int num45 = Terrain.ExtractContents(this.m_subsystemTerrain.Terrain.GetCellValueFast(point.X, point.Y - 1, point.Z));
					if (temperature17 >= 3 || point.Y >= 90 || (num45 != 8 && num45 != 2 && num45 != 3 && num45 != 62))
					{
						return 0f;
					}
					return 0.05f;
				},
				SpawnFunction = ((SubsystemCreatureSpawn.CreatureType creatureType, Point3 point) => this.SpawnCreatures(creatureType, "Reindeer", point, this.m_random.Int(1, 3)).Count)
			});
			this.m_creatureTypes.Add(new SubsystemCreatureSpawn.CreatureType("Mooses", SpawnLocationType.Surface, false, false)
			{
				SpawnSuitabilityFunction = delegate(SubsystemCreatureSpawn.CreatureType creatureType, Point3 point)
				{
					int temperature16 = this.m_subsystemTerrain.Terrain.GetTemperature(point.X, point.Z);
					int num44 = Terrain.ExtractContents(this.m_subsystemTerrain.Terrain.GetCellValueFast(point.X, point.Y - 1, point.Z));
					if (temperature16 >= 7 || point.Y >= 90 || (num44 != 8 && num44 != 2 && num44 != 3 && num44 != 62))
					{
						return 0f;
					}
					return 0.1f;
				},
				SpawnFunction = ((SubsystemCreatureSpawn.CreatureType creatureType, Point3 point) => this.SpawnCreatures(creatureType, "Moose", point, this.m_random.Int(1, 1)).Count)
			});
			this.m_creatureTypes.Add(new SubsystemCreatureSpawn.CreatureType("Bisons", SpawnLocationType.Surface, false, false)
			{
				SpawnSuitabilityFunction = delegate(SubsystemCreatureSpawn.CreatureType creatureType, Point3 point)
				{
					int temperature15 = this.m_subsystemTerrain.Terrain.GetTemperature(point.X, point.Z);
					int humidity9 = this.m_subsystemTerrain.Terrain.GetHumidity(point.X, point.Z);
					int num43 = Terrain.ExtractContents(this.m_subsystemTerrain.Terrain.GetCellValueFast(point.X, point.Y - 1, point.Z));
					if (temperature15 >= 10 || humidity9 >= 12 || point.Y >= 80 || (num43 != 8 && num43 != 2 && num43 != 3 && num43 != 62))
					{
						return 0f;
					}
					return 0.1f;
				},
				SpawnFunction = ((SubsystemCreatureSpawn.CreatureType creatureType, Point3 point) => this.SpawnCreatures(creatureType, "Bison", point, this.m_random.Int(1, 4)).Count)
			});
			this.m_creatureTypes.Add(new SubsystemCreatureSpawn.CreatureType("Ostriches", SpawnLocationType.Surface, false, false)
			{
				SpawnSuitabilityFunction = delegate(SubsystemCreatureSpawn.CreatureType creatureType, Point3 point)
				{
					float num41 = this.m_subsystemTerrain.TerrainContentsGenerator.CalculateOceanShoreDistance((float)point.X, (float)point.Z);
					int temperature14 = this.m_subsystemTerrain.Terrain.GetTemperature(point.X, point.Z);
					int humidity8 = this.m_subsystemTerrain.Terrain.GetHumidity(point.X, point.Z);
					int num42 = Terrain.ExtractContents(this.m_subsystemTerrain.Terrain.GetCellValueFast(point.X, point.Y - 1, point.Z));
					if (num41 <= 20f || temperature14 <= 8 || humidity8 >= 8 || point.Y >= 75 || (num42 != 8 && num42 != 2 && num42 != 7))
					{
						return 0f;
					}
					return 0.05f;
				},
				SpawnFunction = ((SubsystemCreatureSpawn.CreatureType creatureType, Point3 point) => this.SpawnCreatures(creatureType, "Ostrich", point, this.m_random.Int(1, 2)).Count)
			});
			this.m_creatureTypes.Add(new SubsystemCreatureSpawn.CreatureType("Cassowaries", SpawnLocationType.Surface, false, false)
			{
				SpawnSuitabilityFunction = delegate(SubsystemCreatureSpawn.CreatureType creatureType, Point3 point)
				{
					float num39 = this.m_subsystemTerrain.TerrainContentsGenerator.CalculateOceanShoreDistance((float)point.X, (float)point.Z);
					int temperature13 = this.m_subsystemTerrain.Terrain.GetTemperature(point.X, point.Z);
					int humidity7 = this.m_subsystemTerrain.Terrain.GetHumidity(point.X, point.Z);
					int num40 = Terrain.ExtractContents(this.m_subsystemTerrain.Terrain.GetCellValueFast(point.X, point.Y - 1, point.Z));
					if (num39 <= 20f || temperature13 <= 8 || humidity7 >= 12 || point.Y >= 75 || (num40 != 8 && num40 != 2 && num40 != 7))
					{
						return 0f;
					}
					return 0.05f;
				},
				SpawnFunction = ((SubsystemCreatureSpawn.CreatureType creatureType, Point3 point) => this.SpawnCreatures(creatureType, "Cassowary", point, 1).Count)
			});
			this.m_creatureTypes.Add(new SubsystemCreatureSpawn.CreatureType("Hyenas", SpawnLocationType.Surface, false, false)
			{
				SpawnSuitabilityFunction = delegate(SubsystemCreatureSpawn.CreatureType creatureType, Point3 point)
				{
					float num37 = this.m_subsystemTerrain.TerrainContentsGenerator.CalculateOceanShoreDistance((float)point.X, (float)point.Z);
					int temperature12 = this.m_subsystemTerrain.Terrain.GetTemperature(point.X, point.Z);
					int num38 = Terrain.ExtractContents(this.m_subsystemTerrain.Terrain.GetCellValueFast(point.X, point.Y - 1, point.Z));
					if (num37 <= 40f || temperature12 <= 8 || point.Y >= 80 || (num38 != 8 && num38 != 2 && num38 != 7))
					{
						return 0f;
					}
					return 0.05f;
				},
				SpawnFunction = ((SubsystemCreatureSpawn.CreatureType creatureType, Point3 point) => this.SpawnCreatures(creatureType, "Hyena", point, this.m_random.Int(1, 2)).Count)
			});
			this.m_creatureTypes.Add(new SubsystemCreatureSpawn.CreatureType("Cave Bears", SpawnLocationType.Cave, false, false)
			{
				SpawnSuitabilityFunction = delegate(SubsystemCreatureSpawn.CreatureType creatureType, Point3 point)
				{
					int num36 = Terrain.ExtractContents(this.m_subsystemTerrain.Terrain.GetCellValueFast(point.X, point.Y - 1, point.Z));
					if (num36 != 3 && num36 != 67 && num36 != 4 && num36 != 66 && num36 != 2 && num36 != 7)
					{
						return 0f;
					}
					return 1f;
				},
				SpawnFunction = delegate(SubsystemCreatureSpawn.CreatureType creatureType, Point3 point)
				{
					string templateName11 = (this.m_random.Int(0, 1) == 0) ? "Bear_Black" : "Bear_Brown";
					return this.SpawnCreatures(creatureType, templateName11, point, 1).Count;
				}
			});
			this.m_creatureTypes.Add(new SubsystemCreatureSpawn.CreatureType("Cave Tigers", SpawnLocationType.Cave, false, false)
			{
				SpawnSuitabilityFunction = delegate(SubsystemCreatureSpawn.CreatureType creatureType, Point3 point)
				{
					int num35 = Terrain.ExtractContents(this.m_subsystemTerrain.Terrain.GetCellValueFast(point.X, point.Y - 1, point.Z));
					if (num35 != 3 && num35 != 67 && num35 != 4 && num35 != 66 && num35 != 2 && num35 != 7)
					{
						return 0f;
					}
					return 0.25f;
				},
				SpawnFunction = ((SubsystemCreatureSpawn.CreatureType creatureType, Point3 point) => this.SpawnCreatures(creatureType, "Tiger", point, 1).Count)
			});
			this.m_creatureTypes.Add(new SubsystemCreatureSpawn.CreatureType("Cave Lions", SpawnLocationType.Cave, false, false)
			{
				SpawnSuitabilityFunction = delegate(SubsystemCreatureSpawn.CreatureType creatureType, Point3 point)
				{
					int temperature11 = this.m_subsystemTerrain.Terrain.GetTemperature(point.X, point.Z);
					int humidity6 = this.m_subsystemTerrain.Terrain.GetHumidity(point.X, point.Z);
					int num34 = Terrain.ExtractContents(this.m_subsystemTerrain.Terrain.GetCellValueFast(point.X, point.Y - 1, point.Z));
					if ((num34 != 3 && num34 != 67 && num34 != 4 && num34 != 66 && num34 != 2 && num34 != 7) || temperature11 <= 8 || humidity6 >= 8)
					{
						return 0f;
					}
					return 0.25f;
				},
				SpawnFunction = ((SubsystemCreatureSpawn.CreatureType creatureType, Point3 point) => this.SpawnCreatures(creatureType, "Lion", point, 1).Count)
			});
			this.m_creatureTypes.Add(new SubsystemCreatureSpawn.CreatureType("Cave Jaguars", SpawnLocationType.Cave, false, false)
			{
				SpawnSuitabilityFunction = delegate(SubsystemCreatureSpawn.CreatureType creatureType, Point3 point)
				{
					int num33 = Terrain.ExtractContents(this.m_subsystemTerrain.Terrain.GetCellValueFast(point.X, point.Y - 1, point.Z));
					if (num33 != 3 && num33 != 67 && num33 != 4 && num33 != 66 && num33 != 2 && num33 != 7)
					{
						return 0f;
					}
					return 0.5f;
				},
				SpawnFunction = ((SubsystemCreatureSpawn.CreatureType creatureType, Point3 point) => this.SpawnCreatures(creatureType, "Jaguar", point, 1).Count)
			});
			this.m_creatureTypes.Add(new SubsystemCreatureSpawn.CreatureType("Cave Leopards", SpawnLocationType.Cave, false, false)
			{
				SpawnSuitabilityFunction = delegate(SubsystemCreatureSpawn.CreatureType creatureType, Point3 point)
				{
					int num32 = Terrain.ExtractContents(this.m_subsystemTerrain.Terrain.GetCellValueFast(point.X, point.Y - 1, point.Z));
					if (num32 != 3 && num32 != 67 && num32 != 4 && num32 != 66 && num32 != 2 && num32 != 7)
					{
						return 0f;
					}
					return 0.25f;
				},
				SpawnFunction = ((SubsystemCreatureSpawn.CreatureType creatureType, Point3 point) => this.SpawnCreatures(creatureType, "Leopard", point, 1).Count)
			});
			this.m_creatureTypes.Add(new SubsystemCreatureSpawn.CreatureType("Cave Hyenas", SpawnLocationType.Cave, false, false)
			{
				SpawnSuitabilityFunction = delegate(SubsystemCreatureSpawn.CreatureType creatureType, Point3 point)
				{
					int temperature10 = this.m_subsystemTerrain.Terrain.GetTemperature(point.X, point.Z);
					int num31 = Terrain.ExtractContents(this.m_subsystemTerrain.Terrain.GetCellValueFast(point.X, point.Y - 1, point.Z));
					if ((num31 != 3 && num31 != 67 && num31 != 4 && num31 != 66 && num31 != 2 && num31 != 7) || temperature10 <= 8)
					{
						return 0f;
					}
					return 1f;
				},
				SpawnFunction = ((SubsystemCreatureSpawn.CreatureType creatureType, Point3 point) => this.SpawnCreatures(creatureType, "Hyena", point, 1).Count)
			});
			this.m_creatureTypes.Add(new SubsystemCreatureSpawn.CreatureType("Bull Sharks", SpawnLocationType.Water, false, false)
			{
				SpawnSuitabilityFunction = delegate(SubsystemCreatureSpawn.CreatureType creatureType, Point3 point)
				{
					if (this.m_subsystemTerrain.TerrainContentsGenerator.CalculateOceanShoreDistance((float)point.X, (float)point.Z) < -2f)
					{
						return 0.4f;
					}
					return 0f;
				},
				SpawnFunction = delegate(SubsystemCreatureSpawn.CreatureType creatureType, Point3 point)
				{
					string templateName10 = "Shark_Bull";
					return this.SpawnCreatures(creatureType, templateName10, point, 1).Count;
				}
			});
			this.m_creatureTypes.Add(new SubsystemCreatureSpawn.CreatureType("Tiger Sharks", SpawnLocationType.Water, false, false)
			{
				SpawnSuitabilityFunction = delegate(SubsystemCreatureSpawn.CreatureType creatureType, Point3 point)
				{
					if (this.m_subsystemTerrain.TerrainContentsGenerator.CalculateOceanShoreDistance((float)point.X, (float)point.Z) < -5f)
					{
						return 0.3f;
					}
					return 0f;
				},
				SpawnFunction = delegate(SubsystemCreatureSpawn.CreatureType creatureType, Point3 point)
				{
					string templateName9 = "Shark_Tiger";
					return this.SpawnCreatures(creatureType, templateName9, point, 1).Count;
				}
			});
			this.m_creatureTypes.Add(new SubsystemCreatureSpawn.CreatureType("Great White Sharks", SpawnLocationType.Water, false, false)
			{
				SpawnSuitabilityFunction = delegate(SubsystemCreatureSpawn.CreatureType creatureType, Point3 point)
				{
					if (this.m_subsystemTerrain.TerrainContentsGenerator.CalculateOceanShoreDistance((float)point.X, (float)point.Z) < -20f)
					{
						return 0.2f;
					}
					return 0f;
				},
				SpawnFunction = delegate(SubsystemCreatureSpawn.CreatureType creatureType, Point3 point)
				{
					string templateName8 = "Shark_GreatWhite";
					return this.SpawnCreatures(creatureType, templateName8, point, 1).Count;
				}
			});
			this.m_creatureTypes.Add(new SubsystemCreatureSpawn.CreatureType("Barracudas", SpawnLocationType.Water, false, false)
			{
				SpawnSuitabilityFunction = delegate(SubsystemCreatureSpawn.CreatureType creatureType, Point3 point)
				{
					if (this.m_subsystemTerrain.TerrainContentsGenerator.CalculateOceanShoreDistance((float)point.X, (float)point.Z) < -2f)
					{
						return 0.5f;
					}
					return 0f;
				},
				SpawnFunction = delegate(SubsystemCreatureSpawn.CreatureType creatureType, Point3 point)
				{
					string templateName7 = "Barracuda";
					return this.SpawnCreatures(creatureType, templateName7, point, 1).Count;
				}
			});
			this.m_creatureTypes.Add(new SubsystemCreatureSpawn.CreatureType("Bass_Sea", SpawnLocationType.Water, false, false)
			{
				SpawnSuitabilityFunction = delegate(SubsystemCreatureSpawn.CreatureType creatureType, Point3 point)
				{
					if (this.m_subsystemTerrain.TerrainContentsGenerator.CalculateOceanShoreDistance((float)point.X, (float)point.Z) < -2f)
					{
						return 1f;
					}
					return 0f;
				},
				SpawnFunction = delegate(SubsystemCreatureSpawn.CreatureType creatureType, Point3 point)
				{
					string templateName6 = "Bass_Sea";
					return this.SpawnCreatures(creatureType, templateName6, point, 1).Count;
				}
			});
			this.m_creatureTypes.Add(new SubsystemCreatureSpawn.CreatureType("Bass_Freshwater", SpawnLocationType.Water, false, false)
			{
				SpawnSuitabilityFunction = delegate(SubsystemCreatureSpawn.CreatureType creatureType, Point3 point)
				{
					float num30 = this.m_subsystemTerrain.TerrainContentsGenerator.CalculateOceanShoreDistance((float)point.X, (float)point.Z);
					int temperature9 = this.m_subsystemTerrain.Terrain.GetTemperature(point.X, point.Z);
					if (num30 <= 10f || temperature9 < 4)
					{
						return 0f;
					}
					return 1f;
				},
				SpawnFunction = delegate(SubsystemCreatureSpawn.CreatureType creatureType, Point3 point)
				{
					string templateName5 = "Bass_Freshwater";
					return this.SpawnCreatures(creatureType, templateName5, point, this.m_random.Int(1, 2)).Count;
				}
			});
			this.m_creatureTypes.Add(new SubsystemCreatureSpawn.CreatureType("Rays", SpawnLocationType.Water, false, false)
			{
				SpawnSuitabilityFunction = delegate(SubsystemCreatureSpawn.CreatureType creatureType, Point3 point)
				{
					if (this.m_subsystemTerrain.TerrainContentsGenerator.CalculateOceanShoreDistance((float)point.X, (float)point.Z) < 10f)
					{
						return 0.5f;
					}
					return 1f;
				},
				SpawnFunction = delegate(SubsystemCreatureSpawn.CreatureType creatureType, Point3 point)
				{
					int num27 = 0;
					int num28 = 0;
					for (int i = point.X - 2; i <= point.X + 2; i++)
					{
						for (int j = point.Z - 2; j <= point.Z + 2; j++)
						{
							if (this.m_subsystemTerrain.Terrain.GetCellContents(point.X, point.Y, point.Z) == 18)
							{
								for (int num29 = point.Y - 1; num29 > 0; num29--)
								{
									int cellContents = this.m_subsystemTerrain.Terrain.GetCellContents(point.X, num29, point.Z);
									if (cellContents == 2)
									{
										num27++;
										break;
									}
									if (cellContents == 7)
									{
										num28++;
										break;
									}
								}
							}
						}
					}
					string templateName4 = (num27 >= num28) ? "Ray_Brown" : "Ray_Yellow";
					return this.SpawnCreatures(creatureType, templateName4, point, 1).Count;
				}
			});
			this.m_creatureTypes.Add(new SubsystemCreatureSpawn.CreatureType("Piranhas", SpawnLocationType.Water, false, false)
			{
				SpawnSuitabilityFunction = delegate(SubsystemCreatureSpawn.CreatureType creatureType, Point3 point)
				{
					float num26 = this.m_subsystemTerrain.TerrainContentsGenerator.CalculateOceanShoreDistance((float)point.X, (float)point.Z);
					int humidity5 = this.m_subsystemTerrain.Terrain.GetHumidity(point.X, point.Z);
					int temperature8 = this.m_subsystemTerrain.Terrain.GetTemperature(point.X, point.Z);
					if (num26 <= 10f || humidity5 < 4 || temperature8 < 7)
					{
						return 0f;
					}
					return 1f;
				},
				SpawnFunction = delegate(SubsystemCreatureSpawn.CreatureType creatureType, Point3 point)
				{
					string templateName3 = "Piranha";
					return this.SpawnCreatures(creatureType, templateName3, point, this.m_random.Int(2, 4)).Count;
				}
			});
			this.m_creatureTypes.Add(new SubsystemCreatureSpawn.CreatureType("Orcas", SpawnLocationType.Water, false, false)
			{
				SpawnSuitabilityFunction = delegate(SubsystemCreatureSpawn.CreatureType creatureType, Point3 point)
				{
					float num25 = this.m_subsystemTerrain.TerrainContentsGenerator.CalculateOceanShoreDistance((float)point.X, (float)point.Z);
					if (num25 < -100f)
					{
						return 0.05f;
					}
					if (num25 >= -20f)
					{
						return 0f;
					}
					return 0.01f;
				},
				SpawnFunction = delegate(SubsystemCreatureSpawn.CreatureType creatureType, Point3 point)
				{
					string templateName2 = "Orca";
					return this.SpawnCreatures(creatureType, templateName2, point, 1).Count;
				}
			});
			this.m_creatureTypes.Add(new SubsystemCreatureSpawn.CreatureType("Belugas", SpawnLocationType.Water, false, false)
			{
				SpawnSuitabilityFunction = delegate(SubsystemCreatureSpawn.CreatureType creatureType, Point3 point)
				{
					float num24 = this.m_subsystemTerrain.TerrainContentsGenerator.CalculateOceanShoreDistance((float)point.X, (float)point.Z);
					if (num24 < -100f)
					{
						return 0.05f;
					}
					if (num24 >= -20f)
					{
						return 0f;
					}
					return 0.01f;
				},
				SpawnFunction = delegate(SubsystemCreatureSpawn.CreatureType creatureType, Point3 point)
				{
					string templateName = "Beluga";
					return this.SpawnCreatures(creatureType, templateName, point, 1).Count;
				}
			});
			this.m_creatureTypes.Add(new SubsystemCreatureSpawn.CreatureType("Constant Gray Wolves", SpawnLocationType.Surface, false, true)
			{
				SpawnSuitabilityFunction = delegate(SubsystemCreatureSpawn.CreatureType creatureType, Point3 point)
				{
					if (this.m_subsystemSky.SkyLightIntensity < 0.1f)
					{
						float num21 = this.m_subsystemTerrain.TerrainContentsGenerator.CalculateOceanShoreDistance((float)point.X, (float)point.Z);
						int humidity4 = this.m_subsystemTerrain.Terrain.GetHumidity(point.X, point.Z);
						float num22 = (float)this.m_subsystemTerrain.Terrain.GetTemperature(point.X, point.Z);
						int num23 = Terrain.ExtractContents(this.m_subsystemTerrain.Terrain.GetCellValueFast(point.X, point.Y - 1, point.Z));
						int cellLightFast10 = this.m_subsystemTerrain.Terrain.GetCellLightFast(point.X, point.Y + 1, point.Z);
						if (((num21 > 20f && humidity4 >= 8) || (num22 <= 8f && point.Y < 90 && cellLightFast10 <= 7)) && (num23 == 8 || num23 == 2))
						{
							return 2f;
						}
					}
					return 0f;
				},
				SpawnFunction = ((SubsystemCreatureSpawn.CreatureType creatureType, Point3 point) => this.SpawnCreatures(creatureType, "Wolf_Gray", point, this.m_random.Int(1, 3)).Count)
			});
			this.m_creatureTypes.Add(new SubsystemCreatureSpawn.CreatureType("Constant Coyotes", SpawnLocationType.Surface, false, true)
			{
				SpawnSuitabilityFunction = delegate(SubsystemCreatureSpawn.CreatureType creatureType, Point3 point)
				{
					if (this.m_subsystemSky.SkyLightIntensity < 0.1f)
					{
						float num17 = this.m_subsystemTerrain.TerrainContentsGenerator.CalculateOceanShoreDistance((float)point.X, (float)point.Z);
						float num18 = (float)this.m_subsystemTerrain.Terrain.GetHumidity(point.X, point.Z);
						float num19 = (float)this.m_subsystemTerrain.Terrain.GetTemperature(point.X, point.Z);
						int num20 = Terrain.ExtractContents(this.m_subsystemTerrain.Terrain.GetCellValueFast(point.X, point.Y - 1, point.Z));
						int cellLightFast9 = this.m_subsystemTerrain.Terrain.GetCellLightFast(point.X, point.Y + 1, point.Z);
						if (num17 > 20f && num19 > 8f && num18 < 8f && point.Y < 90 && cellLightFast9 <= 7 && num20 == 7)
						{
							return 2f;
						}
					}
					return 0f;
				},
				SpawnFunction = ((SubsystemCreatureSpawn.CreatureType creatureType, Point3 point) => this.SpawnCreatures(creatureType, "Wolf_Coyote", point, this.m_random.Int(1, 3)).Count)
			});
			this.m_creatureTypes.Add(new SubsystemCreatureSpawn.CreatureType("Constant Brown Bears", SpawnLocationType.Surface, false, true)
			{
				SpawnSuitabilityFunction = delegate(SubsystemCreatureSpawn.CreatureType creatureType, Point3 point)
				{
					if (this.m_subsystemSky.SkyLightIntensity < 0.1f)
					{
						float num15 = this.m_subsystemTerrain.TerrainContentsGenerator.CalculateOceanShoreDistance((float)point.X, (float)point.Z);
						int temperature7 = this.m_subsystemTerrain.Terrain.GetTemperature(point.X, point.Z);
						int humidity3 = this.m_subsystemTerrain.Terrain.GetHumidity(point.X, point.Z);
						int num16 = Terrain.ExtractContents(this.m_subsystemTerrain.Terrain.GetCellValueFast(point.X, point.Y - 1, point.Z));
						int cellLightFast8 = this.m_subsystemTerrain.Terrain.GetCellLightFast(point.X, point.Y + 1, point.Z);
						if (num15 > 20f && humidity3 >= 4 && temperature7 >= 8 && point.Y < 100 && cellLightFast8 <= 7 && (num16 == 8 || num16 == 2 || num16 == 3))
						{
							return 0.5f;
						}
					}
					return 0f;
				},
				SpawnFunction = ((SubsystemCreatureSpawn.CreatureType creatureType, Point3 point) => this.SpawnCreatures(creatureType, "Bear_Brown", point, 1).Count)
			});
			this.m_creatureTypes.Add(new SubsystemCreatureSpawn.CreatureType("Constant Black Bears", SpawnLocationType.Surface, false, true)
			{
				SpawnSuitabilityFunction = delegate(SubsystemCreatureSpawn.CreatureType creatureType, Point3 point)
				{
					if (this.m_subsystemSky.SkyLightIntensity < 0.1f)
					{
						float num13 = this.m_subsystemTerrain.TerrainContentsGenerator.CalculateOceanShoreDistance((float)point.X, (float)point.Z);
						int temperature6 = this.m_subsystemTerrain.Terrain.GetTemperature(point.X, point.Z);
						this.m_subsystemTerrain.Terrain.GetHumidity(point.X, point.Z);
						int num14 = Terrain.ExtractContents(this.m_subsystemTerrain.Terrain.GetCellValueFast(point.X, point.Y - 1, point.Z));
						int cellLightFast7 = this.m_subsystemTerrain.Terrain.GetCellLightFast(point.X, point.Y + 1, point.Z);
						if (num13 > 20f && temperature6 < 8 && point.Y < 110 && cellLightFast7 <= 7 && (num14 == 8 || num14 == 2 || num14 == 3))
						{
							return 0.5f;
						}
					}
					return 0f;
				},
				SpawnFunction = ((SubsystemCreatureSpawn.CreatureType creatureType, Point3 point) => this.SpawnCreatures(creatureType, "Bear_Black", point, 1).Count)
			});
			this.m_creatureTypes.Add(new SubsystemCreatureSpawn.CreatureType("Constant Polar Bears", SpawnLocationType.Surface, false, true)
			{
				SpawnSuitabilityFunction = delegate(SubsystemCreatureSpawn.CreatureType creatureType, Point3 point)
				{
					if (this.m_subsystemSky.SkyLightIntensity < 0.1f)
					{
						float num11 = this.m_subsystemTerrain.TerrainContentsGenerator.CalculateOceanShoreDistance((float)point.X, (float)point.Z);
						int temperature5 = this.m_subsystemTerrain.Terrain.GetTemperature(point.X, point.Z);
						int num12 = Terrain.ExtractContents(this.m_subsystemTerrain.Terrain.GetCellValueFast(point.X, point.Y - 1, point.Z));
						int cellLightFast6 = this.m_subsystemTerrain.Terrain.GetCellLightFast(point.X, point.Y + 1, point.Z);
						if (num11 > -40f && temperature5 < 8 && point.Y < 90 && cellLightFast6 <= 7 && num12 == 62)
						{
							return 0.25f;
						}
					}
					return 0f;
				},
				SpawnFunction = ((SubsystemCreatureSpawn.CreatureType creatureType, Point3 point) => this.SpawnCreatures(creatureType, "Bear_Black", point, 1).Count)
			});
			this.m_creatureTypes.Add(new SubsystemCreatureSpawn.CreatureType("Constant Tigers", SpawnLocationType.Surface, false, true)
			{
				SpawnSuitabilityFunction = delegate(SubsystemCreatureSpawn.CreatureType creatureType, Point3 point)
				{
					if (this.m_subsystemSky.SkyLightIntensity < 0.1f)
					{
						float num9 = this.m_subsystemTerrain.TerrainContentsGenerator.CalculateOceanShoreDistance((float)point.X, (float)point.Z);
						int humidity2 = this.m_subsystemTerrain.Terrain.GetHumidity(point.X, point.Z);
						int num10 = Terrain.ExtractContents(this.m_subsystemTerrain.Terrain.GetCellValueFast(point.X, point.Y - 1, point.Z));
						int cellLightFast5 = this.m_subsystemTerrain.Terrain.GetCellLightFast(point.X, point.Y + 1, point.Z);
						if (num9 > 20f && humidity2 > 8 && point.Y < 90 && cellLightFast5 <= 7 && (num10 == 8 || num10 == 2 || num10 == 3))
						{
							return 0.05f;
						}
					}
					return 0f;
				},
				SpawnFunction = ((SubsystemCreatureSpawn.CreatureType creatureType, Point3 point) => this.SpawnCreatures(creatureType, "Tiger", point, 1).Count)
			});
			this.m_creatureTypes.Add(new SubsystemCreatureSpawn.CreatureType("Constant Lions", SpawnLocationType.Surface, false, true)
			{
				SpawnSuitabilityFunction = delegate(SubsystemCreatureSpawn.CreatureType creatureType, Point3 point)
				{
					if (this.m_subsystemSky.SkyLightIntensity < 0.1f)
					{
						float num7 = this.m_subsystemTerrain.TerrainContentsGenerator.CalculateOceanShoreDistance((float)point.X, (float)point.Z);
						int temperature4 = this.m_subsystemTerrain.Terrain.GetTemperature(point.X, point.Z);
						int num8 = Terrain.ExtractContents(this.m_subsystemTerrain.Terrain.GetCellValueFast(point.X, point.Y - 1, point.Z));
						int cellLightFast4 = this.m_subsystemTerrain.Terrain.GetCellLightFast(point.X, point.Y + 1, point.Z);
						if (num7 > 20f && temperature4 > 8 && point.Y < 90 && cellLightFast4 <= 7 && (num8 == 8 || num8 == 2 || num8 == 3 || num8 == 7))
						{
							return 0.25f;
						}
					}
					return 0f;
				},
				SpawnFunction = ((SubsystemCreatureSpawn.CreatureType creatureType, Point3 point) => this.SpawnCreatures(creatureType, "Lion", point, this.m_random.Int(1, 2)).Count)
			});
			this.m_creatureTypes.Add(new SubsystemCreatureSpawn.CreatureType("Constant Jaguars", SpawnLocationType.Surface, false, true)
			{
				SpawnSuitabilityFunction = delegate(SubsystemCreatureSpawn.CreatureType creatureType, Point3 point)
				{
					if (this.m_subsystemSky.SkyLightIntensity < 0.1f)
					{
						float num5 = this.m_subsystemTerrain.TerrainContentsGenerator.CalculateOceanShoreDistance((float)point.X, (float)point.Z);
						int temperature3 = this.m_subsystemTerrain.Terrain.GetTemperature(point.X, point.Z);
						int humidity = this.m_subsystemTerrain.Terrain.GetHumidity(point.X, point.Z);
						int num6 = Terrain.ExtractContents(this.m_subsystemTerrain.Terrain.GetCellValueFast(point.X, point.Y - 1, point.Z));
						int cellLightFast3 = this.m_subsystemTerrain.Terrain.GetCellLightFast(point.X, point.Y + 1, point.Z);
						if (num5 > 20f && temperature3 > 8 && humidity > 8 && point.Y < 100 && cellLightFast3 <= 7 && (num6 == 8 || num6 == 2 || num6 == 3 || num6 == 12))
						{
							return 0.25f;
						}
					}
					return 0f;
				},
				SpawnFunction = ((SubsystemCreatureSpawn.CreatureType creatureType, Point3 point) => this.SpawnCreatures(creatureType, "Jaguar", point, 1).Count)
			});
			this.m_creatureTypes.Add(new SubsystemCreatureSpawn.CreatureType("Constant Leopards", SpawnLocationType.Surface, false, true)
			{
				SpawnSuitabilityFunction = delegate(SubsystemCreatureSpawn.CreatureType creatureType, Point3 point)
				{
					if (this.m_subsystemSky.SkyLightIntensity < 0.1f)
					{
						float num3 = this.m_subsystemTerrain.TerrainContentsGenerator.CalculateOceanShoreDistance((float)point.X, (float)point.Z);
						int temperature2 = this.m_subsystemTerrain.Terrain.GetTemperature(point.X, point.Z);
						int num4 = Terrain.ExtractContents(this.m_subsystemTerrain.Terrain.GetCellValueFast(point.X, point.Y - 1, point.Z));
						int cellLightFast2 = this.m_subsystemTerrain.Terrain.GetCellLightFast(point.X, point.Y + 1, point.Z);
						if (num3 > 20f && temperature2 > 8 && point.Y < 110 && cellLightFast2 <= 7 && (num4 == 8 || num4 == 2 || num4 == 3 || num4 == 12))
						{
							return 0.25f;
						}
					}
					return 0f;
				},
				SpawnFunction = ((SubsystemCreatureSpawn.CreatureType creatureType, Point3 point) => this.SpawnCreatures(creatureType, "Leopard", point, 1).Count)
			});
			this.m_creatureTypes.Add(new SubsystemCreatureSpawn.CreatureType("Constant Hyenas", SpawnLocationType.Surface, false, true)
			{
				SpawnSuitabilityFunction = delegate(SubsystemCreatureSpawn.CreatureType creatureType, Point3 point)
				{
					if (this.m_subsystemSky.SkyLightIntensity < 0.1f)
					{
						float num = this.m_subsystemTerrain.TerrainContentsGenerator.CalculateOceanShoreDistance((float)point.X, (float)point.Z);
						int temperature = this.m_subsystemTerrain.Terrain.GetTemperature(point.X, point.Z);
						int num2 = Terrain.ExtractContents(this.m_subsystemTerrain.Terrain.GetCellValueFast(point.X, point.Y - 1, point.Z));
						int cellLightFast = this.m_subsystemTerrain.Terrain.GetCellLightFast(point.X, point.Y + 1, point.Z);
						if (num > 20f && temperature > 8 && point.Y < 100 && cellLightFast <= 7 && (num2 == 8 || num2 == 2 || num2 == 3 || num2 == 7))
						{
							return 1f;
						}
					}
					return 0f;
				},
				SpawnFunction = ((SubsystemCreatureSpawn.CreatureType creatureType, Point3 point) => this.SpawnCreatures(creatureType, "Hyena", point, this.m_random.Int(1, 2)).Count)
			});
			this.m_creatureTypes.Add(new SubsystemCreatureSpawn.CreatureType("Pigeon", SpawnLocationType.Surface, true, false)
			{
				SpawnSuitabilityFunction = delegate(SubsystemCreatureSpawn.CreatureType creatureType, Point3 point)
				{
					float num95 = this.m_subsystemTerrain.TerrainContentsGenerator.CalculateOceanShoreDistance((float)point.X, (float)point.Z);
					int temperature38 = this.m_subsystemTerrain.Terrain.GetTemperature(point.X, point.Z);
					this.m_subsystemTerrain.Terrain.GetHumidity(point.X, point.Z);
					int num96 = Terrain.ExtractContents(this.m_subsystemTerrain.Terrain.GetCellValueFast(point.X, point.Y - 1, point.Z));
					int topHeight2 = this.m_subsystemTerrain.Terrain.GetTopHeight(point.X, point.Z);
					if (temperature38 <= 3 || num95 <= 30f || point.Y < topHeight2 || (!(BlocksManager.Blocks[num96] is LeavesBlock24) && num96 != 8 && num96 != 2 && num96 != 7))
					{
						return 0f;
					}
					return 1.5f;
				},
				SpawnFunction = ((SubsystemCreatureSpawn.CreatureType creatureType, Point3 point) => this.SpawnCreatures(creatureType, "Pigeon", point, 1).Count)
			});
			this.m_creatureTypes.Add(new SubsystemCreatureSpawn.CreatureType("Sparrow", SpawnLocationType.Surface, true, false)
			{
				SpawnSuitabilityFunction = delegate(SubsystemCreatureSpawn.CreatureType creatureType, Point3 point)
				{
					float num93 = this.m_subsystemTerrain.TerrainContentsGenerator.CalculateOceanShoreDistance((float)point.X, (float)point.Z);
					int temperature37 = this.m_subsystemTerrain.Terrain.GetTemperature(point.X, point.Z);
					this.m_subsystemTerrain.Terrain.GetHumidity(point.X, point.Z);
					int num94 = Terrain.ExtractContents(this.m_subsystemTerrain.Terrain.GetCellValueFast(point.X, point.Y - 1, point.Z));
					int topHeight = this.m_subsystemTerrain.Terrain.GetTopHeight(point.X, point.Z);
					if (temperature37 <= 3 || num93 <= 20f || point.Y < topHeight || (!(BlocksManager.Blocks[num94] is LeavesBlock24) && num94 != 8 && num94 != 2 && num94 != 7))
					{
						return 0f;
					}
					return 2f;
				},
				SpawnFunction = delegate(SubsystemCreatureSpawn.CreatureType creatureType, Point3 point)
				{
					int count3 = this.m_random.Int(1, 2);
					return this.SpawnCreatures(creatureType, "Sparrow", point, count3).Count;
				}
			});
			CreatureSpawnEventManager.InitCreatureTypes(this, this.m_creatureTypes);
			ModsManager.HookAction("InitializeCreatureTypes", delegate(ModLoader loader)
			{
				loader.InitializeCreatureTypes(this, this.m_creatureTypes);
				return false;
			});
		}

		// Token: 0x06000BEB RID: 3051 RVA: 0x00078D30 File Offset: 0x00076F30
		public void SpawnRandomCreature()
		{
			if (this.GetSpawnFactorByPlayerCount() == 0)
			{
				return;
			}
			if (this.CountCreatures(false) < SubsystemCreatureSpawn.m_totalLimit)
			{
				foreach (GameWidget gameWidget in this.m_subsystemViews.GameWidgets)
				{
					Vector2 v = new Vector2(gameWidget.ActiveCamera.ViewPosition.X, gameWidget.ActiveCamera.ViewPosition.Z);
					if (this.CountCreaturesInArea(v - new Vector2(60f), v + new Vector2(60f), false) >= SubsystemCreatureSpawn.m_maxPlayerAreaLimit)
					{
						break;
					}
					SpawnLocationType spawnLocationType = this.GetRandomSpawnLocationType();
					Point3? spawnPoint = this.GetRandomSpawnPoint(gameWidget.ActiveCamera, spawnLocationType);
					if (spawnPoint != null)
					{
						Vector2 c2 = new Vector2((float)spawnPoint.Value.X, (float)spawnPoint.Value.Z) - new Vector2(16f);
						Vector2 c3 = new Vector2((float)spawnPoint.Value.X, (float)spawnPoint.Value.Z) + new Vector2(16f);
						if (this.CountCreaturesInArea(c2, c3, false) >= SubsystemCreatureSpawn.m_maxPointLimit)
						{
							break;
						}
						IEnumerable<SubsystemCreatureSpawn.CreatureType> source = from c in this.m_creatureTypes
						where c.SpawnLocationType == spawnLocationType && c.RandomSpawn
						select c;
						IEnumerable<float> items = from c in source
						select c.SpawnSuitabilityFunction(c, spawnPoint.Value);
						int randomWeightedItem = this.GetRandomWeightedItem(items);
						if (randomWeightedItem >= 0)
						{
							SubsystemCreatureSpawn.CreatureType creatureType = source.ElementAt(randomWeightedItem);
							creatureType.SpawnFunction(creatureType, spawnPoint.Value);
						}
					}
				}
			}
		}

		// Token: 0x06000BEC RID: 3052 RVA: 0x00078F2C File Offset: 0x0007712C
		public void SpawnChunkCreatures(SpawnChunk chunk, int maxAttempts, bool constantSpawn)
		{
			if (this.GetSpawnFactorByPlayerCount() == 0)
			{
				return;
			}
			int num = constantSpawn ? SubsystemCreatureSpawn.m_totalLimitConstant : SubsystemCreatureSpawn.m_totalLimit;
			int num2 = constantSpawn ? SubsystemCreatureSpawn.m_areaLimitConstant : SubsystemCreatureSpawn.m_areaLimit;
			float v = (float)(constantSpawn ? SubsystemCreatureSpawn.m_areaRadiusConstant : SubsystemCreatureSpawn.m_areaRadius);
			int num3 = this.CountCreatures(constantSpawn);
			Vector2 c2 = new Vector2((float)(chunk.Point.X * 16), (float)(chunk.Point.Y * 16)) - new Vector2(v);
			Vector2 c3 = new Vector2((float)((chunk.Point.X + 1) * 16), (float)((chunk.Point.Y + 1) * 16)) + new Vector2(v);
			int num4 = this.CountCreaturesInArea(c2, c3, constantSpawn);
			for (int i = 0; i < maxAttempts; i++)
			{
				if (num3 >= num || num4 >= num2)
				{
					break;
				}
				SpawnLocationType spawnLocationType = this.GetRandomSpawnLocationType();
				Point3? spawnPoint = this.GetRandomChunkSpawnPoint(chunk, spawnLocationType);
				if (spawnPoint != null)
				{
					IEnumerable<SubsystemCreatureSpawn.CreatureType> source = from c in this.m_creatureTypes
					where c.SpawnLocationType == spawnLocationType && c.ConstantSpawn == constantSpawn
					select c;
					IEnumerable<float> items = from c in source
					select c.SpawnSuitabilityFunction(c, spawnPoint.Value);
					int randomWeightedItem = this.GetRandomWeightedItem(items);
					if (randomWeightedItem >= 0)
					{
						SubsystemCreatureSpawn.CreatureType creatureType = source.ElementAt(randomWeightedItem);
						int num5 = creatureType.SpawnFunction(creatureType, spawnPoint.Value);
						num3 += num5;
						num4 += num5;
					}
				}
			}
		}

		// Token: 0x06000BED RID: 3053 RVA: 0x000790EC File Offset: 0x000772EC
		public List<Entity> SpawnCreatures(SubsystemCreatureSpawn.CreatureType creatureType, string templateName, Point3 point, int count)
		{
			List<Entity> list = new List<Entity>();
			int num = 0;
			while (count > 0 && num < 50)
			{
				Point3 spawnPoint = point;
				if (num > 0)
				{
					spawnPoint.X += this.m_random.Int(-8, 8);
					spawnPoint.Y += this.m_random.Int(-4, 8);
					spawnPoint.Z += this.m_random.Int(-8, 8);
				}
				Point3? point2 = this.ProcessSpawnPoint(spawnPoint, creatureType.SpawnLocationType);
				if (point2 != null && creatureType.SpawnSuitabilityFunction(creatureType, point2.Value) > 0f)
				{
					Vector3 position = new Vector3((float)point2.Value.X + this.m_random.Float(0.4f, 0.6f), (float)point2.Value.Y + 1.1f, (float)point2.Value.Z + this.m_random.Float(0.4f, 0.6f));
					Entity entity = this.SpawnCreature(templateName, position, creatureType.ConstantSpawn);
					if (entity != null)
					{
						list.Add(entity);
						count--;
					}
				}
				num++;
			}
			return list;
		}

		// Token: 0x06000BEE RID: 3054 RVA: 0x00079224 File Offset: 0x00077424
		public Entity SpawnCreature(string templateName, Vector3 position, bool constantSpawn)
		{
			Entity result;
			try
			{
				Entity entity = DatabaseManager.CreateEntity(base.Project, templateName, true);
				ComponentBody componentBody = entity.FindComponent<ComponentBody>();
				componentBody.Position = position;
				componentBody.Rotation = Quaternion.CreateFromAxisAngle(Vector3.UnitY, this.m_random.Float(0f, 6.2831855f));
				ComponentCreature componentCreature = entity.FindComponent<ComponentCreature>();
				if (componentCreature != null)
				{
					componentCreature.ConstantSpawn = constantSpawn;
				}
				base.Project.AddEntity(entity);
				result = entity;
			}
			catch (Exception ex)
			{
				Log.Error("Unable to spawn creature with template \"" + templateName + "\". Reason: " + ex.Message);
				result = null;
			}
			return result;
		}

		// Token: 0x06000BEF RID: 3055 RVA: 0x000792C8 File Offset: 0x000774C8
		public Point3? GetRandomChunkSpawnPoint(SpawnChunk chunk, SpawnLocationType spawnLocationType)
		{
			for (int i = 0; i < 5; i++)
			{
				int x = 16 * chunk.Point.X + this.m_random.Int(0, 15);
				int y = this.m_random.Int(10, 246);
				int z = 16 * chunk.Point.Y + this.m_random.Int(0, 15);
				Point3? result = this.ProcessSpawnPoint(new Point3(x, y, z), spawnLocationType);
				if (result != null)
				{
					return result;
				}
			}
			return null;
		}

		// Token: 0x06000BF0 RID: 3056 RVA: 0x00079358 File Offset: 0x00077558
		public Point3? GetRandomSpawnPoint(Camera camera, SpawnLocationType spawnLocationType)
		{
			for (int i = 0; i < 10; i++)
			{
				int x = Terrain.ToCell(camera.ViewPosition.X) + this.m_random.Sign() * this.m_random.Int(20, 40);
				int y = MathUtils.Clamp(Terrain.ToCell(camera.ViewPosition.Y) + this.m_random.Int(-30, 30), 2, 254);
				int z = Terrain.ToCell(camera.ViewPosition.Z) + this.m_random.Sign() * this.m_random.Int(20, 40);
				Point3? result = this.ProcessSpawnPoint(new Point3(x, y, z), spawnLocationType);
				if (result != null)
				{
					return result;
				}
			}
			return null;
		}

		// Token: 0x06000BF1 RID: 3057 RVA: 0x00079428 File Offset: 0x00077628
		public Point3? ProcessSpawnPoint(Point3 spawnPoint, SpawnLocationType spawnLocationType)
		{
			int x = spawnPoint.X;
			int num = MathUtils.Clamp(spawnPoint.Y, 1, 254);
			int z = spawnPoint.Z;
			TerrainChunk chunkAtCell = this.m_subsystemTerrain.Terrain.GetChunkAtCell(x, z);
			if (chunkAtCell != null && chunkAtCell.State > TerrainChunkState.InvalidPropagatedLight)
			{
				for (int i = 0; i < 30; i++)
				{
					Point3 point = new Point3(x, num + i, z);
					if (this.TestSpawnPoint(point, spawnLocationType))
					{
						return new Point3?(point);
					}
					Point3 point2 = new Point3(x, num - i, z);
					if (this.TestSpawnPoint(point2, spawnLocationType))
					{
						return new Point3?(point2);
					}
				}
			}
			return null;
		}

		// Token: 0x06000BF2 RID: 3058 RVA: 0x000794D0 File Offset: 0x000776D0
		public bool TestSpawnPoint(Point3 spawnPoint, SpawnLocationType spawnLocationType)
		{
			int x = spawnPoint.X;
			int y = spawnPoint.Y;
			int z = spawnPoint.Z;
			if (y <= 3 || y >= 253)
			{
				return false;
			}
			switch (spawnLocationType)
			{
			case SpawnLocationType.Surface:
			{
				int cellLightFast2 = this.m_subsystemTerrain.Terrain.GetCellLightFast(x, y, z);
				if (this.m_subsystemSky.SkyLightValue - cellLightFast2 > 3)
				{
					return false;
				}
				int cellContentsFast7 = this.m_subsystemTerrain.Terrain.GetCellContentsFast(x, y - 1, z);
				int cellContentsFast8 = this.m_subsystemTerrain.Terrain.GetCellContentsFast(x, y, z);
				int cellContentsFast9 = this.m_subsystemTerrain.Terrain.GetCellContentsFast(x, y + 1, z);
				Block block6 = BlocksManager.Blocks[cellContentsFast7];
				Block block7 = BlocksManager.Blocks[cellContentsFast8];
				Block block8 = BlocksManager.Blocks[cellContentsFast9];
				return (block6.IsCollidable || block6 is WaterBlock) && !block7.IsCollidable && !(block7 is WaterBlock) && !block8.IsCollidable && !(block8 is WaterBlock);
			}
			case SpawnLocationType.Cave:
			{
				int cellLightFast3 = this.m_subsystemTerrain.Terrain.GetCellLightFast(x, y, z);
				if (this.m_subsystemSky.SkyLightValue - cellLightFast3 < 5)
				{
					return false;
				}
				int cellContentsFast10 = this.m_subsystemTerrain.Terrain.GetCellContentsFast(x, y - 1, z);
				int cellContentsFast11 = this.m_subsystemTerrain.Terrain.GetCellContentsFast(x, y, z);
				int cellContentsFast12 = this.m_subsystemTerrain.Terrain.GetCellContentsFast(x, y + 1, z);
				Block block9 = BlocksManager.Blocks[cellContentsFast10];
				Block block10 = BlocksManager.Blocks[cellContentsFast11];
				Block block11 = BlocksManager.Blocks[cellContentsFast12];
				return (block9.IsCollidable || block9 is WaterBlock) && !block10.IsCollidable && !(block10 is WaterBlock) && !block11.IsCollidable && !(block11 is WaterBlock);
			}
			case SpawnLocationType.Water:
			{
				int cellContentsFast13 = this.m_subsystemTerrain.Terrain.GetCellContentsFast(x, y, z);
				int cellContentsFast14 = this.m_subsystemTerrain.Terrain.GetCellContentsFast(x, y + 1, z);
				int cellContentsFast15 = this.m_subsystemTerrain.Terrain.GetCellContentsFast(x, y + 2, z);
				Block obj = BlocksManager.Blocks[cellContentsFast13];
				Block block12 = BlocksManager.Blocks[cellContentsFast14];
				Block block13 = BlocksManager.Blocks[cellContentsFast15];
				return obj is WaterBlock && !block12.IsCollidable && !block13.IsCollidable;
			}
			default:
				throw new InvalidOperationException("Unknown spawn location type.");
			}
		}

		// Token: 0x06000BF3 RID: 3059 RVA: 0x0007972C File Offset: 0x0007792C
		public int CountCreatures(bool constantSpawn)
		{
			int num = 0;
			foreach (ComponentBody body in this.m_subsystemBodies.Bodies)
			{
				ComponentCreature componentCreature = body.Entity.FindComponent<ComponentCreature>();
				if (componentCreature != null && componentCreature.ConstantSpawn == constantSpawn)
				{
					num++;
				}
			}
			return num;
		}

		// Token: 0x06000BF4 RID: 3060 RVA: 0x0007979C File Offset: 0x0007799C
		public int CountCreaturesInArea(Vector2 c1, Vector2 c2, bool constantSpawn)
		{
			int num = 0;
			this.m_componentBodies.Clear();
			this.m_subsystemBodies.FindBodiesInArea(c1, c2, this.m_componentBodies);
			for (int i = 0; i < this.m_componentBodies.Count; i++)
			{
				ComponentBody componentBody = this.m_componentBodies.Array[i];
				ComponentCreature componentCreature = componentBody.Entity.FindComponent<ComponentCreature>();
				if (componentCreature != null && componentCreature.ConstantSpawn == constantSpawn)
				{
					Vector3 position = componentBody.Position;
					if (position.X >= c1.X && position.X <= c2.X && position.Z >= c1.Y && position.Z <= c2.Y)
					{
						num++;
					}
				}
			}
			Point2 point = Terrain.ToChunk(c1);
			Point2 point2 = Terrain.ToChunk(c2);
			for (int j = point.X; j <= point2.X; j++)
			{
				for (int k = point.Y; k <= point2.Y; k++)
				{
					SpawnChunk spawnChunk = this.m_subsystemSpawn.GetSpawnChunk(new Point2(j, k));
					if (spawnChunk != null)
					{
						foreach (SpawnEntityData spawnsDatum in spawnChunk.SpawnsData)
						{
							if (spawnsDatum.ConstantSpawn == constantSpawn)
							{
								Vector3 position2 = spawnsDatum.Position;
								if (position2.X >= c1.X && position2.X <= c2.X && position2.Z >= c1.Y && position2.Z <= c2.Y)
								{
									num++;
								}
							}
						}
					}
				}
			}
			return num;
		}

		// Token: 0x06000BF5 RID: 3061 RVA: 0x00079958 File Offset: 0x00077B58
		public int GetRandomWeightedItem(IEnumerable<float> items)
		{
			float max = MathUtils.Max(items.Sum(), 1f);
			float num = this.m_random.Float(0f, max);
			int num2 = 0;
			foreach (float item in items)
			{
				if (num < item)
				{
					return num2;
				}
				num -= item;
				num2++;
			}
			return -1;
		}

		// Token: 0x06000BF6 RID: 3062 RVA: 0x000799D8 File Offset: 0x00077BD8
		public SpawnLocationType GetRandomSpawnLocationType()
		{
			return SubsystemCreatureSpawn.m_spawnLocations[this.m_random.Int(0, SubsystemCreatureSpawn.m_spawnLocations.Length - 1)];
		}

		// Token: 0x06000BF7 RID: 3063 RVA: 0x000799F8 File Offset: 0x00077BF8
		public int GetSpawnFactorByPlayerCount()
		{
			int count = this.m_subsystemPlayers.ComponentPlayers.Count;
			if (count > 10)
			{
				count = 10;
			}
			return count;
		}

		// Token: 0x06000BF8 RID: 3064 RVA: 0x00079A24 File Offset: 0x00077C24
		public void InitializeCreatureTypesCave()
		{
			this.m_creatureTypes.Add(new SubsystemCreatureSpawn.CreatureType("Duck", SpawnLocationType.Surface, true, false)
			{
				SpawnSuitabilityFunction = delegate(SubsystemCreatureSpawn.CreatureType creatureType, Point3 point)
				{
					float num97 = this.m_subsystemTerrain.TerrainContentsGenerator.CalculateOceanShoreDistance((float)point.X, (float)point.Z);
					int humidity26 = this.m_subsystemTerrain.Terrain.GetHumidity(point.X, point.Z);
					int temperature38 = this.m_subsystemTerrain.Terrain.GetTemperature(point.X, point.Z);
					int num98 = Terrain.ExtractContents(this.m_subsystemTerrain.Terrain.GetCellValueFast(point.X, point.Y - 1, point.Z));
					int topHeight3 = this.m_subsystemTerrain.Terrain.GetTopHeight(point.X, point.Z);
					if (point.Y > 119 && temperature38 <= 1)
					{
						return 0.8f;
					}
					if (humidity26 <= 8 || temperature38 <= 4 || num97 <= 30f || point.Y < topHeight3 || (!(BlocksManager.Blocks[num98] is LeavesBlock24) && num98 != 18 && num98 != 8 && num98 != 2))
					{
						return 0f;
					}
					return 2.5f;
				},
				SpawnFunction = ((SubsystemCreatureSpawn.CreatureType creatureType, Point3 point) => this.SpawnCreatures(creatureType, "Duck", point, 1).Count)
			});
			this.m_creatureTypes.Add(new SubsystemCreatureSpawn.CreatureType("Raven", SpawnLocationType.Surface, true, false)
			{
				SpawnSuitabilityFunction = delegate(SubsystemCreatureSpawn.CreatureType creatureType, Point3 point)
				{
					float num95 = this.m_subsystemTerrain.TerrainContentsGenerator.CalculateOceanShoreDistance((float)point.X, (float)point.Z);
					int temperature37 = this.m_subsystemTerrain.Terrain.GetTemperature(point.X, point.Z);
					int humidity25 = this.m_subsystemTerrain.Terrain.GetHumidity(point.X, point.Z);
					int num96 = Terrain.ExtractContents(this.m_subsystemTerrain.Terrain.GetCellValueFast(point.X, point.Y - 1, point.Z));
					int topHeight2 = this.m_subsystemTerrain.Terrain.GetTopHeight(point.X, point.Z);
					if (point.Y > 119 && temperature37 <= 1)
					{
						return 0.8f;
					}
					if ((humidity25 > 8 && temperature37 > 4) || num95 <= 30f || point.Y < topHeight2 || (!(BlocksManager.Blocks[num96] is LeavesBlock24) && num96 != 62 && num96 != 8 && num96 != 2 && num96 != 7))
					{
						return 0f;
					}
					return 2.5f;
				},
				SpawnFunction = ((SubsystemCreatureSpawn.CreatureType creatureType, Point3 point) => this.SpawnCreatures(creatureType, "Raven", point, 1).Count)
			});
			this.m_creatureTypes.Add(new SubsystemCreatureSpawn.CreatureType("Seagull", SpawnLocationType.Surface, true, false)
			{
				SpawnSuitabilityFunction = delegate(SubsystemCreatureSpawn.CreatureType creatureType, Point3 point)
				{
					float num93 = this.m_subsystemTerrain.TerrainContentsGenerator.CalculateOceanShoreDistance((float)point.X, (float)point.Z);
					int num94 = Terrain.ExtractContents(this.m_subsystemTerrain.Terrain.GetCellValueFast(point.X, point.Y - 1, point.Z));
					int topHeight = this.m_subsystemTerrain.Terrain.GetTopHeight(point.X, point.Z);
					if (num93 <= -100f || num93 >= 40f || point.Y < topHeight || (num94 != 18 && num94 != 7 && num94 != 6 && num94 != 62))
					{
						return 0f;
					}
					return 2.5f;
				},
				SpawnFunction = ((SubsystemCreatureSpawn.CreatureType creatureType, Point3 point) => this.SpawnCreatures(creatureType, "Seagull", point, 1).Count)
			});
			this.m_creatureTypes.Add(new SubsystemCreatureSpawn.CreatureType("Wildboar", SpawnLocationType.Surface, false, false)
			{
				SpawnSuitabilityFunction = delegate(SubsystemCreatureSpawn.CreatureType creatureType, Point3 point)
				{
					float num91 = this.m_subsystemTerrain.TerrainContentsGenerator.CalculateOceanShoreDistance((float)point.X, (float)point.Z);
					int humidity24 = this.m_subsystemTerrain.Terrain.GetHumidity(point.X, point.Z);
					int temperature38 = this.m_subsystemTerrain.Terrain.GetTemperature(point.X, point.Z);
					int num92 = Terrain.ExtractContents(this.m_subsystemTerrain.Terrain.GetCellValueFast(point.X, point.Y - 1, point.Z));
					if (point.Y > 119 && temperature38 <= 1)
					{
						return 0.8f;
					}
					if (num91 <= 20f || humidity24 <= 8 || point.Y >= 80 || (num92 != 8 && num92 != 2))
					{
						return 0f;
					}
					return 0.25f;
				},
				SpawnFunction = ((SubsystemCreatureSpawn.CreatureType creatureType, Point3 point) => this.SpawnCreatures(creatureType, "Wildboar", point, this.m_random.Int(3, 5)).Count)
			});
			this.m_creatureTypes.Add(new SubsystemCreatureSpawn.CreatureType("Brown Cattle", SpawnLocationType.Surface, false, false)
			{
				SpawnSuitabilityFunction = delegate(SubsystemCreatureSpawn.CreatureType creatureType, Point3 point)
				{
					float num89 = this.m_subsystemTerrain.TerrainContentsGenerator.CalculateOceanShoreDistance((float)point.X, (float)point.Z);
					int humidity23 = this.m_subsystemTerrain.Terrain.GetHumidity(point.X, point.Z);
					int temperature36 = this.m_subsystemTerrain.Terrain.GetTemperature(point.X, point.Z);
					int num90 = Terrain.ExtractContents(this.m_subsystemTerrain.Terrain.GetCellValueFast(point.X, point.Y - 1, point.Z));
					if (point.Y > 119 && temperature36 <= 1)
					{
						return 0.8f;
					}
					if (num89 <= 20f || humidity23 <= 4 || temperature36 < 8 || point.Y >= 70 || (num90 != 8 && num90 != 2))
					{
						return 0f;
					}
					return 0.05f;
				},
				SpawnFunction = delegate(SubsystemCreatureSpawn.CreatureType creatureType, Point3 point)
				{
					int num87 = this.m_random.Int(3, 5);
					int num88 = MathUtils.Min(this.m_random.Int(1, 3), num87);
					int count2 = num87 - num88;
					return this.SpawnCreatures(creatureType, "Bull_Brown", point, num88).Count + this.SpawnCreatures(creatureType, "Cow_Brown", point, count2).Count;
				}
			});
			this.m_creatureTypes.Add(new SubsystemCreatureSpawn.CreatureType("Black Cattle", SpawnLocationType.Surface, false, false)
			{
				SpawnSuitabilityFunction = delegate(SubsystemCreatureSpawn.CreatureType creatureType, Point3 point)
				{
					float num85 = this.m_subsystemTerrain.TerrainContentsGenerator.CalculateOceanShoreDistance((float)point.X, (float)point.Z);
					int humidity22 = this.m_subsystemTerrain.Terrain.GetHumidity(point.X, point.Z);
					int temperature35 = this.m_subsystemTerrain.Terrain.GetTemperature(point.X, point.Z);
					int num86 = Terrain.ExtractContents(this.m_subsystemTerrain.Terrain.GetCellValueFast(point.X, point.Y - 1, point.Z));
					if (point.Y > 119 && temperature35 <= 1)
					{
						return 0.8f;
					}
					if (num85 <= 20f || humidity22 <= 4 || temperature35 >= 8 || point.Y >= 70 || (num86 != 8 && num86 != 2))
					{
						return 0f;
					}
					return 0.05f;
				},
				SpawnFunction = delegate(SubsystemCreatureSpawn.CreatureType creatureType, Point3 point)
				{
					int num83 = this.m_random.Int(3, 5);
					int num84 = MathUtils.Min(this.m_random.Int(1, 3), num83);
					int count = num83 - num84;
					return this.SpawnCreatures(creatureType, "Bull_Black", point, num84).Count + this.SpawnCreatures(creatureType, "Cow_Black", point, count).Count;
				}
			});
			this.m_creatureTypes.Add(new SubsystemCreatureSpawn.CreatureType("White Bull", SpawnLocationType.Surface, false, false)
			{
				SpawnSuitabilityFunction = delegate(SubsystemCreatureSpawn.CreatureType creatureType, Point3 point)
				{
					float num81 = this.m_subsystemTerrain.TerrainContentsGenerator.CalculateOceanShoreDistance((float)point.X, (float)point.Z);
					int humidity21 = this.m_subsystemTerrain.Terrain.GetHumidity(point.X, point.Z);
					int temperature34 = this.m_subsystemTerrain.Terrain.GetTemperature(point.X, point.Z);
					int num82 = Terrain.ExtractContents(this.m_subsystemTerrain.Terrain.GetCellValueFast(point.X, point.Y - 1, point.Z));
					if (point.Y > 119 && temperature34 <= 1)
					{
						return 0.2f;
					}
					if (num81 <= 20f || humidity21 <= 8 || temperature34 >= 4 || point.Y >= 70 || (num82 != 8 && num82 != 2))
					{
						return 0f;
					}
					return 0.01f;
				},
				SpawnFunction = ((SubsystemCreatureSpawn.CreatureType creatureType, Point3 point) => this.SpawnCreatures(creatureType, "Bull_White", point, 1).Count)
			});
			this.m_creatureTypes.Add(new SubsystemCreatureSpawn.CreatureType("Gray Wolves", SpawnLocationType.Surface, false, false)
			{
				SpawnSuitabilityFunction = delegate(SubsystemCreatureSpawn.CreatureType creatureType, Point3 point)
				{
					float num79 = this.m_subsystemTerrain.TerrainContentsGenerator.CalculateOceanShoreDistance((float)point.X, (float)point.Z);
					int humidity20 = this.m_subsystemTerrain.Terrain.GetHumidity(point.X, point.Z);
					int temperature35 = this.m_subsystemTerrain.Terrain.GetTemperature(point.X, point.Z);
					int num80 = Terrain.ExtractContents(this.m_subsystemTerrain.Terrain.GetCellValueFast(point.X, point.Y - 1, point.Z));
					if (point.Y > 119 && temperature35 <= 1)
					{
						return 0.8f;
					}
					if (num79 <= 40f || humidity20 < 8 || point.Y >= 100 || (num80 != 8 && num80 != 2))
					{
						return 0f;
					}
					return 0.075f;
				},
				SpawnFunction = ((SubsystemCreatureSpawn.CreatureType creatureType, Point3 point) => this.SpawnCreatures(creatureType, "Wolf_Gray", point, this.m_random.Int(1, 3)).Count)
			});
			this.m_creatureTypes.Add(new SubsystemCreatureSpawn.CreatureType("Coyotes", SpawnLocationType.Surface, false, false)
			{
				SpawnSuitabilityFunction = delegate(SubsystemCreatureSpawn.CreatureType creatureType, Point3 point)
				{
					float num77 = this.m_subsystemTerrain.TerrainContentsGenerator.CalculateOceanShoreDistance((float)point.X, (float)point.Z);
					int humidity19 = this.m_subsystemTerrain.Terrain.GetHumidity(point.X, point.Z);
					int temperature33 = this.m_subsystemTerrain.Terrain.GetTemperature(point.X, point.Z);
					int num78 = Terrain.ExtractContents(this.m_subsystemTerrain.Terrain.GetCellValueFast(point.X, point.Y - 1, point.Z));
					if (point.Y > 119 && temperature33 <= 1)
					{
						return 0.8f;
					}
					if (num77 <= 40f || temperature33 <= 8 || humidity19 >= 8 || humidity19 < 2 || point.Y >= 100 || num78 != 7)
					{
						return 0f;
					}
					return 0.075f;
				},
				SpawnFunction = ((SubsystemCreatureSpawn.CreatureType creatureType, Point3 point) => this.SpawnCreatures(creatureType, "Wolf_Coyote", point, this.m_random.Int(1, 3)).Count)
			});
			this.m_creatureTypes.Add(new SubsystemCreatureSpawn.CreatureType("Brown Bears", SpawnLocationType.Surface, false, false)
			{
				SpawnSuitabilityFunction = delegate(SubsystemCreatureSpawn.CreatureType creatureType, Point3 point)
				{
					float num75 = this.m_subsystemTerrain.TerrainContentsGenerator.CalculateOceanShoreDistance((float)point.X, (float)point.Z);
					int temperature32 = this.m_subsystemTerrain.Terrain.GetTemperature(point.X, point.Z);
					int humidity18 = this.m_subsystemTerrain.Terrain.GetHumidity(point.X, point.Z);
					int num76 = Terrain.ExtractContents(this.m_subsystemTerrain.Terrain.GetCellValueFast(point.X, point.Y - 1, point.Z));
					if (point.Y > 119 && temperature32 <= 1)
					{
						return 0.8f;
					}
					if (num75 <= 40f || humidity18 < 4 || temperature32 < 8 || point.Y >= 110 || (num76 != 8 && num76 != 2 && num76 != 3))
					{
						return 0f;
					}
					return 0.1f;
				},
				SpawnFunction = ((SubsystemCreatureSpawn.CreatureType creatureType, Point3 point) => this.SpawnCreatures(creatureType, "Bear_Brown", point, 1).Count)
			});
			this.m_creatureTypes.Add(new SubsystemCreatureSpawn.CreatureType("Black Bears", SpawnLocationType.Surface, false, false)
			{
				SpawnSuitabilityFunction = delegate(SubsystemCreatureSpawn.CreatureType creatureType, Point3 point)
				{
					float num73 = this.m_subsystemTerrain.TerrainContentsGenerator.CalculateOceanShoreDistance((float)point.X, (float)point.Z);
					int temperature31 = this.m_subsystemTerrain.Terrain.GetTemperature(point.X, point.Z);
					int humidity17 = this.m_subsystemTerrain.Terrain.GetHumidity(point.X, point.Z);
					int num74 = Terrain.ExtractContents(this.m_subsystemTerrain.Terrain.GetCellValueFast(point.X, point.Y - 1, point.Z));
					if (point.Y > 119 && temperature31 <= 1)
					{
						return 0.8f;
					}
					if (num73 <= 40f || humidity17 < 4 || temperature31 >= 8 || point.Y >= 120 || (num74 != 8 && num74 != 2 && num74 != 3))
					{
						return 0f;
					}
					return 0.1f;
				},
				SpawnFunction = ((SubsystemCreatureSpawn.CreatureType creatureType, Point3 point) => this.SpawnCreatures(creatureType, "Bear_Black", point, 1).Count)
			});
			this.m_creatureTypes.Add(new SubsystemCreatureSpawn.CreatureType("Polar Bears", SpawnLocationType.Surface, false, false)
			{
				SpawnSuitabilityFunction = delegate(SubsystemCreatureSpawn.CreatureType creatureType, Point3 point)
				{
					float num71 = this.m_subsystemTerrain.TerrainContentsGenerator.CalculateOceanShoreDistance((float)point.X, (float)point.Z);
					int temperature30 = this.m_subsystemTerrain.Terrain.GetTemperature(point.X, point.Z);
					int num72 = Terrain.ExtractContents(this.m_subsystemTerrain.Terrain.GetCellValueFast(point.X, point.Y - 1, point.Z));
					if (point.Y > 119 && temperature30 <= 1)
					{
						return 0.8f;
					}
					if (num71 <= -40f || temperature30 >= 8 || point.Y >= 80 || num72 != 62)
					{
						return 0f;
					}
					return 0.1f;
				},
				SpawnFunction = ((SubsystemCreatureSpawn.CreatureType creatureType, Point3 point) => this.SpawnCreatures(creatureType, "Bear_Polar", point, 1).Count)
			});
			this.m_creatureTypes.Add(new SubsystemCreatureSpawn.CreatureType("Horses", SpawnLocationType.Surface, false, false)
			{
				SpawnSuitabilityFunction = delegate(SubsystemCreatureSpawn.CreatureType creatureType, Point3 point)
				{
					float num69 = this.m_subsystemTerrain.TerrainContentsGenerator.CalculateOceanShoreDistance((float)point.X, (float)point.Z);
					int temperature29 = this.m_subsystemTerrain.Terrain.GetTemperature(point.X, point.Z);
					int humidity16 = this.m_subsystemTerrain.Terrain.GetHumidity(point.X, point.Z);
					int num70 = Terrain.ExtractContents(this.m_subsystemTerrain.Terrain.GetCellValueFast(point.X, point.Y - 1, point.Z));
					if (point.Y > 119 && temperature29 <= 1)
					{
						return 0.8f;
					}
					if (num69 <= 20f || temperature29 <= 3 || humidity16 <= 6 || point.Y >= 80 || (num70 != 8 && num70 != 2 && num70 != 3))
					{
						return 0f;
					}
					return 0.05f;
				},
				SpawnFunction = delegate(SubsystemCreatureSpawn.CreatureType creatureType, Point3 point)
				{
					int temperature28 = this.m_subsystemTerrain.Terrain.GetTemperature(point.X, point.Z);
					int num68 = 0;
					if (this.m_random.Float(0f, 1f) < 0.35f)
					{
						num68 += this.SpawnCreatures(creatureType, "Horse_Black", point, 1).Count;
					}
					if (this.m_random.Float(0f, 1f) < 0.5f)
					{
						num68 += this.SpawnCreatures(creatureType, "Horse_Bay", point, 1).Count;
					}
					if (this.m_random.Float(0f, 1f) < 0.5f)
					{
						num68 += this.SpawnCreatures(creatureType, "Horse_Chestnut", point, 1).Count;
					}
					if (temperature28 > 8 && this.m_random.Float(0f, 1f) < 0.3f)
					{
						num68 += this.SpawnCreatures(creatureType, "Horse_Palomino", point, 1).Count;
					}
					if (temperature28 < 8 && this.m_random.Float(0f, 1f) < 0.3f)
					{
						num68 += this.SpawnCreatures(creatureType, "Horse_White", point, 1).Count;
					}
					return num68;
				}
			});
			this.m_creatureTypes.Add(new SubsystemCreatureSpawn.CreatureType("Camels", SpawnLocationType.Surface, false, false)
			{
				SpawnSuitabilityFunction = delegate(SubsystemCreatureSpawn.CreatureType creatureType, Point3 point)
				{
					float num66 = this.m_subsystemTerrain.TerrainContentsGenerator.CalculateOceanShoreDistance((float)point.X, (float)point.Z);
					int temperature27 = this.m_subsystemTerrain.Terrain.GetTemperature(point.X, point.Z);
					int humidity15 = this.m_subsystemTerrain.Terrain.GetHumidity(point.X, point.Z);
					int num67 = Terrain.ExtractContents(this.m_subsystemTerrain.Terrain.GetCellValueFast(point.X, point.Y - 1, point.Z));
					if (point.Y > 119 && temperature27 <= 1)
					{
						return 0.8f;
					}
					if (num66 <= 20f || temperature27 <= 8 || humidity15 >= 8 || point.Y >= 80 || num67 != 7)
					{
						return 0f;
					}
					return 0.05f;
				},
				SpawnFunction = ((SubsystemCreatureSpawn.CreatureType creatureType, Point3 point) => this.SpawnCreatures(creatureType, "Camel", point, this.m_random.Int(1, 2)).Count)
			});
			this.m_creatureTypes.Add(new SubsystemCreatureSpawn.CreatureType("Donkeys", SpawnLocationType.Surface, false, false)
			{
				SpawnSuitabilityFunction = delegate(SubsystemCreatureSpawn.CreatureType creatureType, Point3 point)
				{
					float num64 = this.m_subsystemTerrain.TerrainContentsGenerator.CalculateOceanShoreDistance((float)point.X, (float)point.Z);
					int temperature26 = this.m_subsystemTerrain.Terrain.GetTemperature(point.X, point.Z);
					int num65 = Terrain.ExtractContents(this.m_subsystemTerrain.Terrain.GetCellValueFast(point.X, point.Y - 1, point.Z));
					if (point.Y > 119 && temperature26 <= 1)
					{
						return 0.8f;
					}
					if (num64 <= 20f || temperature26 <= 6 || point.Y >= 120 || (num65 != 8 && num65 != 2 && num65 != 3 && num65 != 7))
					{
						return 0f;
					}
					return 0.05f;
				},
				SpawnFunction = ((SubsystemCreatureSpawn.CreatureType creatureType, Point3 point) => this.SpawnCreatures(creatureType, "Donkey", point, 1).Count)
			});
			this.m_creatureTypes.Add(new SubsystemCreatureSpawn.CreatureType("Giraffes", SpawnLocationType.Surface, false, false)
			{
				SpawnSuitabilityFunction = delegate(SubsystemCreatureSpawn.CreatureType creatureType, Point3 point)
				{
					float num62 = this.m_subsystemTerrain.TerrainContentsGenerator.CalculateOceanShoreDistance((float)point.X, (float)point.Z);
					int temperature25 = this.m_subsystemTerrain.Terrain.GetTemperature(point.X, point.Z);
					int humidity14 = this.m_subsystemTerrain.Terrain.GetHumidity(point.X, point.Z);
					int num63 = Terrain.ExtractContents(this.m_subsystemTerrain.Terrain.GetCellValueFast(point.X, point.Y - 1, point.Z));
					if (point.Y > 119 && temperature25 <= 1)
					{
						return 0.8f;
					}
					if (num62 <= 20f || temperature25 <= 8 || humidity14 <= 7 || point.Y >= 75 || (num63 != 8 && num63 != 2 && num63 != 3))
					{
						return 0f;
					}
					return 0.03f;
				},
				SpawnFunction = ((SubsystemCreatureSpawn.CreatureType creatureType, Point3 point) => this.SpawnCreatures(creatureType, "Giraffe", point, this.m_random.Int(1, 2)).Count)
			});
			this.m_creatureTypes.Add(new SubsystemCreatureSpawn.CreatureType("Rhinos", SpawnLocationType.Surface, false, false)
			{
				SpawnSuitabilityFunction = delegate(SubsystemCreatureSpawn.CreatureType creatureType, Point3 point)
				{
					float num60 = this.m_subsystemTerrain.TerrainContentsGenerator.CalculateOceanShoreDistance((float)point.X, (float)point.Z);
					int temperature24 = this.m_subsystemTerrain.Terrain.GetTemperature(point.X, point.Z);
					int humidity13 = this.m_subsystemTerrain.Terrain.GetHumidity(point.X, point.Z);
					int num61 = Terrain.ExtractContents(this.m_subsystemTerrain.Terrain.GetCellValueFast(point.X, point.Y - 1, point.Z));
					if (point.Y > 119 && temperature24 <= 1)
					{
						return 0.8f;
					}
					if (num60 <= 40f || temperature24 <= 8 || humidity13 <= 7 || point.Y >= 75 || (num61 != 8 && num61 != 2 && num61 != 3))
					{
						return 0f;
					}
					return 0.04f;
				},
				SpawnFunction = ((SubsystemCreatureSpawn.CreatureType creatureType, Point3 point) => this.SpawnCreatures(creatureType, "Rhino", point, 1).Count)
			});
			this.m_creatureTypes.Add(new SubsystemCreatureSpawn.CreatureType("Tigers", SpawnLocationType.Surface, false, false)
			{
				SpawnSuitabilityFunction = delegate(SubsystemCreatureSpawn.CreatureType creatureType, Point3 point)
				{
					float num58 = this.m_subsystemTerrain.TerrainContentsGenerator.CalculateOceanShoreDistance((float)point.X, (float)point.Z);
					int humidity12 = this.m_subsystemTerrain.Terrain.GetHumidity(point.X, point.Z);
					int temperature35 = this.m_subsystemTerrain.Terrain.GetTemperature(point.X, point.Z);
					int num59 = Terrain.ExtractContents(this.m_subsystemTerrain.Terrain.GetCellValueFast(point.X, point.Y - 1, point.Z));
					if (point.Y > 119 && temperature35 <= 1)
					{
						return 0.8f;
					}
					if (num58 <= 40f || humidity12 <= 8 || point.Y >= 80 || (num59 != 8 && num59 != 2 && num59 != 3 && num59 != 7))
					{
						return 0f;
					}
					return 0.025f;
				},
				SpawnFunction = ((SubsystemCreatureSpawn.CreatureType creatureType, Point3 point) => this.SpawnCreatures(creatureType, "Tiger", point, 1).Count)
			});
			this.m_creatureTypes.Add(new SubsystemCreatureSpawn.CreatureType("White Tigers", SpawnLocationType.Surface, false, false)
			{
				SpawnSuitabilityFunction = delegate(SubsystemCreatureSpawn.CreatureType creatureType, Point3 point)
				{
					float num56 = this.m_subsystemTerrain.TerrainContentsGenerator.CalculateOceanShoreDistance((float)point.X, (float)point.Z);
					int temperature23 = this.m_subsystemTerrain.Terrain.GetTemperature(point.X, point.Z);
					this.m_subsystemTerrain.Terrain.GetHumidity(point.X, point.Z);
					int num57 = Terrain.ExtractContents(this.m_subsystemTerrain.Terrain.GetCellValueFast(point.X, point.Y - 1, point.Z));
					if (point.Y > 119 && temperature23 <= 1)
					{
						return 0.8f;
					}
					if (num56 <= 40f || temperature23 >= 2 || point.Y >= 90 || (num57 != 8 && num57 != 2 && num57 != 3 && num57 != 7 && num57 != 62))
					{
						return 0f;
					}
					return 0.025f;
				},
				SpawnFunction = ((SubsystemCreatureSpawn.CreatureType creatureType, Point3 point) => this.SpawnCreatures(creatureType, "Tiger_White", point, 1).Count)
			});
			this.m_creatureTypes.Add(new SubsystemCreatureSpawn.CreatureType("Lions", SpawnLocationType.Surface, false, false)
			{
				SpawnSuitabilityFunction = delegate(SubsystemCreatureSpawn.CreatureType creatureType, Point3 point)
				{
					float num54 = this.m_subsystemTerrain.TerrainContentsGenerator.CalculateOceanShoreDistance((float)point.X, (float)point.Z);
					int temperature22 = this.m_subsystemTerrain.Terrain.GetTemperature(point.X, point.Z);
					int num55 = Terrain.ExtractContents(this.m_subsystemTerrain.Terrain.GetCellValueFast(point.X, point.Y - 1, point.Z));
					if (point.Y > 119 && temperature22 <= 1)
					{
						return 0.8f;
					}
					if (num54 <= 40f || temperature22 <= 8 || point.Y >= 80 || (num55 != 8 && num55 != 2 && num55 != 3 && num55 != 7))
					{
						return 0f;
					}
					return 0.05f;
				},
				SpawnFunction = ((SubsystemCreatureSpawn.CreatureType creatureType, Point3 point) => this.SpawnCreatures(creatureType, "Lion", point, 1).Count)
			});
			this.m_creatureTypes.Add(new SubsystemCreatureSpawn.CreatureType("Jaguars", SpawnLocationType.Surface, false, false)
			{
				SpawnSuitabilityFunction = delegate(SubsystemCreatureSpawn.CreatureType creatureType, Point3 point)
				{
					float num52 = this.m_subsystemTerrain.TerrainContentsGenerator.CalculateOceanShoreDistance((float)point.X, (float)point.Z);
					int temperature21 = this.m_subsystemTerrain.Terrain.GetTemperature(point.X, point.Z);
					int humidity11 = this.m_subsystemTerrain.Terrain.GetHumidity(point.X, point.Z);
					int num53 = Terrain.ExtractContents(this.m_subsystemTerrain.Terrain.GetCellValueFast(point.X, point.Y - 1, point.Z));
					if (point.Y > 119 && temperature21 <= 1)
					{
						return 0.8f;
					}
					if (num52 <= 40f || humidity11 <= 8 || temperature21 <= 8 || point.Y >= 100 || (num53 != 8 && num53 != 2 && num53 != 3 && num53 != 7 && num53 != 12))
					{
						return 0f;
					}
					return 0.04f;
				},
				SpawnFunction = ((SubsystemCreatureSpawn.CreatureType creatureType, Point3 point) => this.SpawnCreatures(creatureType, "Jaguar", point, 1).Count)
			});
			this.m_creatureTypes.Add(new SubsystemCreatureSpawn.CreatureType("Leopards", SpawnLocationType.Surface, false, false)
			{
				SpawnSuitabilityFunction = delegate(SubsystemCreatureSpawn.CreatureType creatureType, Point3 point)
				{
					float num50 = this.m_subsystemTerrain.TerrainContentsGenerator.CalculateOceanShoreDistance((float)point.X, (float)point.Z);
					int temperature20 = this.m_subsystemTerrain.Terrain.GetTemperature(point.X, point.Z);
					this.m_subsystemTerrain.Terrain.GetHumidity(point.X, point.Z);
					int num51 = Terrain.ExtractContents(this.m_subsystemTerrain.Terrain.GetCellValueFast(point.X, point.Y - 1, point.Z));
					if (point.Y > 119 && temperature20 <= 1)
					{
						return 0.8f;
					}
					if (num50 <= 40f || temperature20 <= 8 || point.Y >= 120 || (num51 != 8 && num51 != 2 && num51 != 3 && num51 != 7 && num51 != 12))
					{
						return 0f;
					}
					return 0.04f;
				},
				SpawnFunction = ((SubsystemCreatureSpawn.CreatureType creatureType, Point3 point) => this.SpawnCreatures(creatureType, "Leopard", point, 1).Count)
			});
			this.m_creatureTypes.Add(new SubsystemCreatureSpawn.CreatureType("Zebras", SpawnLocationType.Surface, false, false)
			{
				SpawnSuitabilityFunction = delegate(SubsystemCreatureSpawn.CreatureType creatureType, Point3 point)
				{
					float num48 = this.m_subsystemTerrain.TerrainContentsGenerator.CalculateOceanShoreDistance((float)point.X, (float)point.Z);
					int temperature19 = this.m_subsystemTerrain.Terrain.GetTemperature(point.X, point.Z);
					int humidity10 = this.m_subsystemTerrain.Terrain.GetHumidity(point.X, point.Z);
					int num49 = Terrain.ExtractContents(this.m_subsystemTerrain.Terrain.GetCellValueFast(point.X, point.Y - 1, point.Z));
					if (point.Y > 119 && temperature19 <= 1)
					{
						return 0.8f;
					}
					if (num48 <= 20f || temperature19 <= 8 || humidity10 <= 7 || point.Y >= 80 || (num49 != 8 && num49 != 2 && num49 != 3))
					{
						return 0f;
					}
					return 0.05f;
				},
				SpawnFunction = ((SubsystemCreatureSpawn.CreatureType creatureType, Point3 point) => this.SpawnCreatures(creatureType, "Zebra", point, this.m_random.Int(1, 2)).Count)
			});
			this.m_creatureTypes.Add(new SubsystemCreatureSpawn.CreatureType("Gnus", SpawnLocationType.Surface, false, false)
			{
				SpawnSuitabilityFunction = delegate(SubsystemCreatureSpawn.CreatureType creatureType, Point3 point)
				{
					float num46 = this.m_subsystemTerrain.TerrainContentsGenerator.CalculateOceanShoreDistance((float)point.X, (float)point.Z);
					int temperature18 = this.m_subsystemTerrain.Terrain.GetTemperature(point.X, point.Z);
					int num47 = Terrain.ExtractContents(this.m_subsystemTerrain.Terrain.GetCellValueFast(point.X, point.Y - 1, point.Z));
					if (point.Y > 119 && temperature18 <= 1)
					{
						return 0.8f;
					}
					if (num46 <= 20f || temperature18 <= 8 || point.Y >= 80 || (num47 != 8 && num47 != 2 && num47 != 3))
					{
						return 0f;
					}
					return 0.05f;
				},
				SpawnFunction = ((SubsystemCreatureSpawn.CreatureType creatureType, Point3 point) => this.SpawnCreatures(creatureType, "Gnu", point, this.m_random.Int(1, 2)).Count)
			});
			this.m_creatureTypes.Add(new SubsystemCreatureSpawn.CreatureType("Reindeers", SpawnLocationType.Surface, false, false)
			{
				SpawnSuitabilityFunction = delegate(SubsystemCreatureSpawn.CreatureType creatureType, Point3 point)
				{
					int temperature17 = this.m_subsystemTerrain.Terrain.GetTemperature(point.X, point.Z);
					int num45 = Terrain.ExtractContents(this.m_subsystemTerrain.Terrain.GetCellValueFast(point.X, point.Y - 1, point.Z));
					if (point.Y > 119 && temperature17 <= 1)
					{
						return 0.8f;
					}
					if (temperature17 >= 3 || point.Y >= 90 || (num45 != 8 && num45 != 2 && num45 != 3 && num45 != 62))
					{
						return 0f;
					}
					return 0.05f;
				},
				SpawnFunction = ((SubsystemCreatureSpawn.CreatureType creatureType, Point3 point) => this.SpawnCreatures(creatureType, "Reindeer", point, this.m_random.Int(1, 3)).Count)
			});
			this.m_creatureTypes.Add(new SubsystemCreatureSpawn.CreatureType("Mooses", SpawnLocationType.Surface, false, false)
			{
				SpawnSuitabilityFunction = delegate(SubsystemCreatureSpawn.CreatureType creatureType, Point3 point)
				{
					int temperature16 = this.m_subsystemTerrain.Terrain.GetTemperature(point.X, point.Z);
					int num44 = Terrain.ExtractContents(this.m_subsystemTerrain.Terrain.GetCellValueFast(point.X, point.Y - 1, point.Z));
					if (point.Y > 119 && temperature16 <= 1)
					{
						return 0.8f;
					}
					if (temperature16 >= 7 || point.Y >= 90 || (num44 != 8 && num44 != 2 && num44 != 3 && num44 != 62))
					{
						return 0f;
					}
					return 0.1f;
				},
				SpawnFunction = ((SubsystemCreatureSpawn.CreatureType creatureType, Point3 point) => this.SpawnCreatures(creatureType, "Moose", point, this.m_random.Int(1, 1)).Count)
			});
			this.m_creatureTypes.Add(new SubsystemCreatureSpawn.CreatureType("Bisons", SpawnLocationType.Surface, false, false)
			{
				SpawnSuitabilityFunction = delegate(SubsystemCreatureSpawn.CreatureType creatureType, Point3 point)
				{
					int temperature15 = this.m_subsystemTerrain.Terrain.GetTemperature(point.X, point.Z);
					int humidity9 = this.m_subsystemTerrain.Terrain.GetHumidity(point.X, point.Z);
					int num43 = Terrain.ExtractContents(this.m_subsystemTerrain.Terrain.GetCellValueFast(point.X, point.Y - 1, point.Z));
					if (point.Y > 119 && temperature15 <= 1)
					{
						return 0.8f;
					}
					if (temperature15 >= 10 || humidity9 >= 12 || point.Y >= 80 || (num43 != 8 && num43 != 2 && num43 != 3 && num43 != 62))
					{
						return 0f;
					}
					return 0.1f;
				},
				SpawnFunction = ((SubsystemCreatureSpawn.CreatureType creatureType, Point3 point) => this.SpawnCreatures(creatureType, "Bison", point, this.m_random.Int(1, 4)).Count)
			});
			this.m_creatureTypes.Add(new SubsystemCreatureSpawn.CreatureType("Ostriches", SpawnLocationType.Surface, false, false)
			{
				SpawnSuitabilityFunction = delegate(SubsystemCreatureSpawn.CreatureType creatureType, Point3 point)
				{
					float num41 = this.m_subsystemTerrain.TerrainContentsGenerator.CalculateOceanShoreDistance((float)point.X, (float)point.Z);
					int temperature14 = this.m_subsystemTerrain.Terrain.GetTemperature(point.X, point.Z);
					int humidity8 = this.m_subsystemTerrain.Terrain.GetHumidity(point.X, point.Z);
					int num42 = Terrain.ExtractContents(this.m_subsystemTerrain.Terrain.GetCellValueFast(point.X, point.Y - 1, point.Z));
					if (point.Y > 119 && temperature14 <= 1)
					{
						return 0.8f;
					}
					if (num41 <= 20f || temperature14 <= 8 || humidity8 >= 8 || point.Y >= 75 || (num42 != 8 && num42 != 2 && num42 != 7))
					{
						return 0f;
					}
					return 0.05f;
				},
				SpawnFunction = ((SubsystemCreatureSpawn.CreatureType creatureType, Point3 point) => this.SpawnCreatures(creatureType, "Ostrich", point, this.m_random.Int(1, 2)).Count)
			});
			this.m_creatureTypes.Add(new SubsystemCreatureSpawn.CreatureType("Cassowaries", SpawnLocationType.Surface, false, false)
			{
				SpawnSuitabilityFunction = delegate(SubsystemCreatureSpawn.CreatureType creatureType, Point3 point)
				{
					float num39 = this.m_subsystemTerrain.TerrainContentsGenerator.CalculateOceanShoreDistance((float)point.X, (float)point.Z);
					int temperature13 = this.m_subsystemTerrain.Terrain.GetTemperature(point.X, point.Z);
					int humidity7 = this.m_subsystemTerrain.Terrain.GetHumidity(point.X, point.Z);
					int num40 = Terrain.ExtractContents(this.m_subsystemTerrain.Terrain.GetCellValueFast(point.X, point.Y - 1, point.Z));
					if (point.Y > 119 && temperature13 <= 1)
					{
						return 0.8f;
					}
					if (num39 <= 20f || temperature13 <= 8 || humidity7 >= 12 || point.Y >= 75 || (num40 != 8 && num40 != 2 && num40 != 7))
					{
						return 0f;
					}
					return 0.05f;
				},
				SpawnFunction = ((SubsystemCreatureSpawn.CreatureType creatureType, Point3 point) => this.SpawnCreatures(creatureType, "Cassowary", point, 1).Count)
			});
			this.m_creatureTypes.Add(new SubsystemCreatureSpawn.CreatureType("Hyenas", SpawnLocationType.Surface, false, false)
			{
				SpawnSuitabilityFunction = delegate(SubsystemCreatureSpawn.CreatureType creatureType, Point3 point)
				{
					float num37 = this.m_subsystemTerrain.TerrainContentsGenerator.CalculateOceanShoreDistance((float)point.X, (float)point.Z);
					int temperature12 = this.m_subsystemTerrain.Terrain.GetTemperature(point.X, point.Z);
					int num38 = Terrain.ExtractContents(this.m_subsystemTerrain.Terrain.GetCellValueFast(point.X, point.Y - 1, point.Z));
					if (point.Y > 119 && temperature12 <= 1)
					{
						return 0.8f;
					}
					if (num37 <= 40f || temperature12 <= 8 || point.Y >= 80 || (num38 != 8 && num38 != 2 && num38 != 7))
					{
						return 0f;
					}
					return 0.05f;
				},
				SpawnFunction = ((SubsystemCreatureSpawn.CreatureType creatureType, Point3 point) => this.SpawnCreatures(creatureType, "Hyena", point, this.m_random.Int(1, 2)).Count)
			});
			this.m_creatureTypes.Add(new SubsystemCreatureSpawn.CreatureType("Cave Bears", SpawnLocationType.Cave, false, false)
			{
				SpawnSuitabilityFunction = delegate(SubsystemCreatureSpawn.CreatureType creatureType, Point3 point)
				{
					int num36 = Terrain.ExtractContents(this.m_subsystemTerrain.Terrain.GetCellValueFast(point.X, point.Y - 1, point.Z));
					if (num36 != 3 && num36 != 67 && num36 != 4 && num36 != 66 && num36 != 2 && num36 != 7)
					{
						return 0f;
					}
					return 1f;
				},
				SpawnFunction = delegate(SubsystemCreatureSpawn.CreatureType creatureType, Point3 point)
				{
					string templateName11 = (this.m_random.Int(0, 1) == 0) ? "Bear_Black" : "Bear_Brown";
					return this.SpawnCreatures(creatureType, templateName11, point, 1).Count;
				}
			});
			this.m_creatureTypes.Add(new SubsystemCreatureSpawn.CreatureType("Cave Tigers", SpawnLocationType.Cave, false, false)
			{
				SpawnSuitabilityFunction = delegate(SubsystemCreatureSpawn.CreatureType creatureType, Point3 point)
				{
					int num35 = Terrain.ExtractContents(this.m_subsystemTerrain.Terrain.GetCellValueFast(point.X, point.Y - 1, point.Z));
					if (num35 != 3 && num35 != 67 && num35 != 4 && num35 != 66 && num35 != 2 && num35 != 7)
					{
						return 0f;
					}
					return 0.25f;
				},
				SpawnFunction = ((SubsystemCreatureSpawn.CreatureType creatureType, Point3 point) => this.SpawnCreatures(creatureType, "Tiger", point, 1).Count)
			});
			this.m_creatureTypes.Add(new SubsystemCreatureSpawn.CreatureType("Cave Lions", SpawnLocationType.Cave, false, false)
			{
				SpawnSuitabilityFunction = delegate(SubsystemCreatureSpawn.CreatureType creatureType, Point3 point)
				{
					int temperature11 = this.m_subsystemTerrain.Terrain.GetTemperature(point.X, point.Z);
					int humidity6 = this.m_subsystemTerrain.Terrain.GetHumidity(point.X, point.Z);
					int num34 = Terrain.ExtractContents(this.m_subsystemTerrain.Terrain.GetCellValueFast(point.X, point.Y - 1, point.Z));
					if ((num34 != 3 && num34 != 67 && num34 != 4 && num34 != 66 && num34 != 2 && num34 != 7) || temperature11 <= 8 || humidity6 >= 8)
					{
						return 0f;
					}
					return 0.25f;
				},
				SpawnFunction = ((SubsystemCreatureSpawn.CreatureType creatureType, Point3 point) => this.SpawnCreatures(creatureType, "Lion", point, 1).Count)
			});
			this.m_creatureTypes.Add(new SubsystemCreatureSpawn.CreatureType("Cave Jaguars", SpawnLocationType.Cave, false, false)
			{
				SpawnSuitabilityFunction = delegate(SubsystemCreatureSpawn.CreatureType creatureType, Point3 point)
				{
					int num33 = Terrain.ExtractContents(this.m_subsystemTerrain.Terrain.GetCellValueFast(point.X, point.Y - 1, point.Z));
					if (num33 != 3 && num33 != 67 && num33 != 4 && num33 != 66 && num33 != 2 && num33 != 7)
					{
						return 0f;
					}
					return 0.5f;
				},
				SpawnFunction = ((SubsystemCreatureSpawn.CreatureType creatureType, Point3 point) => this.SpawnCreatures(creatureType, "Jaguar", point, 1).Count)
			});
			this.m_creatureTypes.Add(new SubsystemCreatureSpawn.CreatureType("Cave Leopards", SpawnLocationType.Cave, false, false)
			{
				SpawnSuitabilityFunction = delegate(SubsystemCreatureSpawn.CreatureType creatureType, Point3 point)
				{
					int num32 = Terrain.ExtractContents(this.m_subsystemTerrain.Terrain.GetCellValueFast(point.X, point.Y - 1, point.Z));
					if (num32 != 3 && num32 != 67 && num32 != 4 && num32 != 66 && num32 != 2 && num32 != 7)
					{
						return 0f;
					}
					return 0.25f;
				},
				SpawnFunction = ((SubsystemCreatureSpawn.CreatureType creatureType, Point3 point) => this.SpawnCreatures(creatureType, "Leopard", point, 1).Count)
			});
			this.m_creatureTypes.Add(new SubsystemCreatureSpawn.CreatureType("Cave Hyenas", SpawnLocationType.Cave, false, false)
			{
				SpawnSuitabilityFunction = delegate(SubsystemCreatureSpawn.CreatureType creatureType, Point3 point)
				{
					int temperature10 = this.m_subsystemTerrain.Terrain.GetTemperature(point.X, point.Z);
					int num31 = Terrain.ExtractContents(this.m_subsystemTerrain.Terrain.GetCellValueFast(point.X, point.Y - 1, point.Z));
					if ((num31 != 3 && num31 != 67 && num31 != 4 && num31 != 66 && num31 != 2 && num31 != 7) || temperature10 <= 8)
					{
						return 0f;
					}
					return 1f;
				},
				SpawnFunction = ((SubsystemCreatureSpawn.CreatureType creatureType, Point3 point) => this.SpawnCreatures(creatureType, "Hyena", point, 1).Count)
			});
			this.m_creatureTypes.Add(new SubsystemCreatureSpawn.CreatureType("Bull Sharks", SpawnLocationType.Water, false, false)
			{
				SpawnSuitabilityFunction = delegate(SubsystemCreatureSpawn.CreatureType creatureType, Point3 point)
				{
					if (this.m_subsystemTerrain.TerrainContentsGenerator.CalculateOceanShoreDistance((float)point.X, (float)point.Z) < -2f)
					{
						return 0.4f;
					}
					return 0f;
				},
				SpawnFunction = delegate(SubsystemCreatureSpawn.CreatureType creatureType, Point3 point)
				{
					string templateName10 = "Shark_Bull";
					return this.SpawnCreatures(creatureType, templateName10, point, 1).Count;
				}
			});
			this.m_creatureTypes.Add(new SubsystemCreatureSpawn.CreatureType("Tiger Sharks", SpawnLocationType.Water, false, false)
			{
				SpawnSuitabilityFunction = delegate(SubsystemCreatureSpawn.CreatureType creatureType, Point3 point)
				{
					if (this.m_subsystemTerrain.TerrainContentsGenerator.CalculateOceanShoreDistance((float)point.X, (float)point.Z) < -5f)
					{
						return 0.3f;
					}
					return 0f;
				},
				SpawnFunction = delegate(SubsystemCreatureSpawn.CreatureType creatureType, Point3 point)
				{
					string templateName9 = "Shark_Tiger";
					return this.SpawnCreatures(creatureType, templateName9, point, 1).Count;
				}
			});
			this.m_creatureTypes.Add(new SubsystemCreatureSpawn.CreatureType("Great White Sharks", SpawnLocationType.Water, false, false)
			{
				SpawnSuitabilityFunction = delegate(SubsystemCreatureSpawn.CreatureType creatureType, Point3 point)
				{
					if (this.m_subsystemTerrain.TerrainContentsGenerator.CalculateOceanShoreDistance((float)point.X, (float)point.Z) < -20f)
					{
						return 0.2f;
					}
					return 0f;
				},
				SpawnFunction = delegate(SubsystemCreatureSpawn.CreatureType creatureType, Point3 point)
				{
					string templateName8 = "Shark_GreatWhite";
					return this.SpawnCreatures(creatureType, templateName8, point, 1).Count;
				}
			});
			this.m_creatureTypes.Add(new SubsystemCreatureSpawn.CreatureType("Barracudas", SpawnLocationType.Water, false, false)
			{
				SpawnSuitabilityFunction = delegate(SubsystemCreatureSpawn.CreatureType creatureType, Point3 point)
				{
					if (this.m_subsystemTerrain.TerrainContentsGenerator.CalculateOceanShoreDistance((float)point.X, (float)point.Z) < -2f)
					{
						return 0.5f;
					}
					return 0f;
				},
				SpawnFunction = delegate(SubsystemCreatureSpawn.CreatureType creatureType, Point3 point)
				{
					string templateName7 = "Barracuda";
					return this.SpawnCreatures(creatureType, templateName7, point, 1).Count;
				}
			});
			this.m_creatureTypes.Add(new SubsystemCreatureSpawn.CreatureType("Bass_Sea", SpawnLocationType.Water, false, false)
			{
				SpawnSuitabilityFunction = delegate(SubsystemCreatureSpawn.CreatureType creatureType, Point3 point)
				{
					if (this.m_subsystemTerrain.TerrainContentsGenerator.CalculateOceanShoreDistance((float)point.X, (float)point.Z) < -2f)
					{
						return 1f;
					}
					return 0f;
				},
				SpawnFunction = delegate(SubsystemCreatureSpawn.CreatureType creatureType, Point3 point)
				{
					string templateName6 = "Bass_Sea";
					return this.SpawnCreatures(creatureType, templateName6, point, 1).Count;
				}
			});
			this.m_creatureTypes.Add(new SubsystemCreatureSpawn.CreatureType("Bass_Freshwater", SpawnLocationType.Water, false, false)
			{
				SpawnSuitabilityFunction = delegate(SubsystemCreatureSpawn.CreatureType creatureType, Point3 point)
				{
					float num30 = this.m_subsystemTerrain.TerrainContentsGenerator.CalculateOceanShoreDistance((float)point.X, (float)point.Z);
					int temperature9 = this.m_subsystemTerrain.Terrain.GetTemperature(point.X, point.Z);
					if (num30 <= 10f || temperature9 < 4)
					{
						return 0f;
					}
					return 1f;
				},
				SpawnFunction = delegate(SubsystemCreatureSpawn.CreatureType creatureType, Point3 point)
				{
					string templateName5 = "Bass_Freshwater";
					return this.SpawnCreatures(creatureType, templateName5, point, this.m_random.Int(1, 2)).Count;
				}
			});
			this.m_creatureTypes.Add(new SubsystemCreatureSpawn.CreatureType("Rays", SpawnLocationType.Water, false, false)
			{
				SpawnSuitabilityFunction = delegate(SubsystemCreatureSpawn.CreatureType creatureType, Point3 point)
				{
					if (this.m_subsystemTerrain.TerrainContentsGenerator.CalculateOceanShoreDistance((float)point.X, (float)point.Z) < 10f)
					{
						return 0.5f;
					}
					return 1f;
				},
				SpawnFunction = delegate(SubsystemCreatureSpawn.CreatureType creatureType, Point3 point)
				{
					int num27 = 0;
					int num28 = 0;
					for (int i = point.X - 2; i <= point.X + 2; i++)
					{
						for (int j = point.Z - 2; j <= point.Z + 2; j++)
						{
							if (this.m_subsystemTerrain.Terrain.GetCellContents(point.X, point.Y, point.Z) == 18)
							{
								for (int num29 = point.Y - 1; num29 > 0; num29--)
								{
									int cellContents = this.m_subsystemTerrain.Terrain.GetCellContents(point.X, num29, point.Z);
									if (cellContents == 2)
									{
										num27++;
										break;
									}
									if (cellContents == 7)
									{
										num28++;
										break;
									}
								}
							}
						}
					}
					string templateName4 = (num27 >= num28) ? "Ray_Brown" : "Ray_Yellow";
					return this.SpawnCreatures(creatureType, templateName4, point, 1).Count;
				}
			});
			this.m_creatureTypes.Add(new SubsystemCreatureSpawn.CreatureType("Piranhas", SpawnLocationType.Water, false, false)
			{
				SpawnSuitabilityFunction = delegate(SubsystemCreatureSpawn.CreatureType creatureType, Point3 point)
				{
					float num26 = this.m_subsystemTerrain.TerrainContentsGenerator.CalculateOceanShoreDistance((float)point.X, (float)point.Z);
					int humidity5 = this.m_subsystemTerrain.Terrain.GetHumidity(point.X, point.Z);
					int temperature8 = this.m_subsystemTerrain.Terrain.GetTemperature(point.X, point.Z);
					if (num26 <= 10f || humidity5 < 4 || temperature8 < 7)
					{
						return 0f;
					}
					return 1f;
				},
				SpawnFunction = delegate(SubsystemCreatureSpawn.CreatureType creatureType, Point3 point)
				{
					string templateName3 = "Piranha";
					return this.SpawnCreatures(creatureType, templateName3, point, this.m_random.Int(2, 4)).Count;
				}
			});
			this.m_creatureTypes.Add(new SubsystemCreatureSpawn.CreatureType("Orcas", SpawnLocationType.Water, false, false)
			{
				SpawnSuitabilityFunction = delegate(SubsystemCreatureSpawn.CreatureType creatureType, Point3 point)
				{
					float num25 = this.m_subsystemTerrain.TerrainContentsGenerator.CalculateOceanShoreDistance((float)point.X, (float)point.Z);
					if (num25 < -100f)
					{
						return 0.05f;
					}
					if (num25 >= -20f)
					{
						return 0f;
					}
					return 0.01f;
				},
				SpawnFunction = delegate(SubsystemCreatureSpawn.CreatureType creatureType, Point3 point)
				{
					string templateName2 = "Orca";
					return this.SpawnCreatures(creatureType, templateName2, point, 1).Count;
				}
			});
			this.m_creatureTypes.Add(new SubsystemCreatureSpawn.CreatureType("Belugas", SpawnLocationType.Water, false, false)
			{
				SpawnSuitabilityFunction = delegate(SubsystemCreatureSpawn.CreatureType creatureType, Point3 point)
				{
					float num24 = this.m_subsystemTerrain.TerrainContentsGenerator.CalculateOceanShoreDistance((float)point.X, (float)point.Z);
					if (num24 < -100f)
					{
						return 0.05f;
					}
					if (num24 >= -20f)
					{
						return 0f;
					}
					return 0.01f;
				},
				SpawnFunction = delegate(SubsystemCreatureSpawn.CreatureType creatureType, Point3 point)
				{
					string templateName = "Beluga";
					return this.SpawnCreatures(creatureType, templateName, point, 1).Count;
				}
			});
			this.m_creatureTypes.Add(new SubsystemCreatureSpawn.CreatureType("Constant Gray Wolves", SpawnLocationType.Surface, false, true)
			{
				SpawnSuitabilityFunction = delegate(SubsystemCreatureSpawn.CreatureType creatureType, Point3 point)
				{
					if (this.m_subsystemSky.SkyLightIntensity < 0.1f)
					{
						float num21 = this.m_subsystemTerrain.TerrainContentsGenerator.CalculateOceanShoreDistance((float)point.X, (float)point.Z);
						int humidity4 = this.m_subsystemTerrain.Terrain.GetHumidity(point.X, point.Z);
						float num22 = (float)this.m_subsystemTerrain.Terrain.GetTemperature(point.X, point.Z);
						int num23 = Terrain.ExtractContents(this.m_subsystemTerrain.Terrain.GetCellValueFast(point.X, point.Y - 1, point.Z));
						int cellLightFast10 = this.m_subsystemTerrain.Terrain.GetCellLightFast(point.X, point.Y + 1, point.Z);
						if (((num21 > 20f && humidity4 >= 8) || (num22 <= 8f && point.Y < 90 && cellLightFast10 <= 7)) && (num23 == 8 || num23 == 2))
						{
							return 2f;
						}
					}
					return 0f;
				},
				SpawnFunction = ((SubsystemCreatureSpawn.CreatureType creatureType, Point3 point) => this.SpawnCreatures(creatureType, "Wolf_Gray", point, this.m_random.Int(1, 3)).Count)
			});
			this.m_creatureTypes.Add(new SubsystemCreatureSpawn.CreatureType("Constant Coyotes", SpawnLocationType.Surface, false, true)
			{
				SpawnSuitabilityFunction = delegate(SubsystemCreatureSpawn.CreatureType creatureType, Point3 point)
				{
					if (this.m_subsystemSky.SkyLightIntensity < 0.1f)
					{
						float num17 = this.m_subsystemTerrain.TerrainContentsGenerator.CalculateOceanShoreDistance((float)point.X, (float)point.Z);
						float num18 = (float)this.m_subsystemTerrain.Terrain.GetHumidity(point.X, point.Z);
						float num19 = (float)this.m_subsystemTerrain.Terrain.GetTemperature(point.X, point.Z);
						int num20 = Terrain.ExtractContents(this.m_subsystemTerrain.Terrain.GetCellValueFast(point.X, point.Y - 1, point.Z));
						int cellLightFast9 = this.m_subsystemTerrain.Terrain.GetCellLightFast(point.X, point.Y + 1, point.Z);
						if (num17 > 20f && num19 > 8f && num18 < 8f && point.Y < 90 && cellLightFast9 <= 7 && num20 == 7)
						{
							return 2f;
						}
					}
					return 0f;
				},
				SpawnFunction = ((SubsystemCreatureSpawn.CreatureType creatureType, Point3 point) => this.SpawnCreatures(creatureType, "Wolf_Coyote", point, this.m_random.Int(1, 3)).Count)
			});
			this.m_creatureTypes.Add(new SubsystemCreatureSpawn.CreatureType("Constant Brown Bears", SpawnLocationType.Surface, false, true)
			{
				SpawnSuitabilityFunction = delegate(SubsystemCreatureSpawn.CreatureType creatureType, Point3 point)
				{
					if (this.m_subsystemSky.SkyLightIntensity < 0.1f)
					{
						float num15 = this.m_subsystemTerrain.TerrainContentsGenerator.CalculateOceanShoreDistance((float)point.X, (float)point.Z);
						int temperature7 = this.m_subsystemTerrain.Terrain.GetTemperature(point.X, point.Z);
						int humidity3 = this.m_subsystemTerrain.Terrain.GetHumidity(point.X, point.Z);
						int num16 = Terrain.ExtractContents(this.m_subsystemTerrain.Terrain.GetCellValueFast(point.X, point.Y - 1, point.Z));
						int cellLightFast8 = this.m_subsystemTerrain.Terrain.GetCellLightFast(point.X, point.Y + 1, point.Z);
						if (num15 > 20f && humidity3 >= 4 && temperature7 >= 8 && point.Y < 100 && cellLightFast8 <= 7 && (num16 == 8 || num16 == 2 || num16 == 3))
						{
							return 0.5f;
						}
					}
					return 0f;
				},
				SpawnFunction = ((SubsystemCreatureSpawn.CreatureType creatureType, Point3 point) => this.SpawnCreatures(creatureType, "Bear_Brown", point, 1).Count)
			});
			this.m_creatureTypes.Add(new SubsystemCreatureSpawn.CreatureType("Constant Black Bears", SpawnLocationType.Surface, false, true)
			{
				SpawnSuitabilityFunction = delegate(SubsystemCreatureSpawn.CreatureType creatureType, Point3 point)
				{
					if (this.m_subsystemSky.SkyLightIntensity < 0.1f)
					{
						float num13 = this.m_subsystemTerrain.TerrainContentsGenerator.CalculateOceanShoreDistance((float)point.X, (float)point.Z);
						int temperature6 = this.m_subsystemTerrain.Terrain.GetTemperature(point.X, point.Z);
						this.m_subsystemTerrain.Terrain.GetHumidity(point.X, point.Z);
						int num14 = Terrain.ExtractContents(this.m_subsystemTerrain.Terrain.GetCellValueFast(point.X, point.Y - 1, point.Z));
						int cellLightFast7 = this.m_subsystemTerrain.Terrain.GetCellLightFast(point.X, point.Y + 1, point.Z);
						if (num13 > 20f && temperature6 < 8 && point.Y < 110 && cellLightFast7 <= 7 && (num14 == 8 || num14 == 2 || num14 == 3))
						{
							return 0.5f;
						}
					}
					return 0f;
				},
				SpawnFunction = ((SubsystemCreatureSpawn.CreatureType creatureType, Point3 point) => this.SpawnCreatures(creatureType, "Bear_Black", point, 1).Count)
			});
			this.m_creatureTypes.Add(new SubsystemCreatureSpawn.CreatureType("Constant Polar Bears", SpawnLocationType.Surface, false, true)
			{
				SpawnSuitabilityFunction = delegate(SubsystemCreatureSpawn.CreatureType creatureType, Point3 point)
				{
					if (this.m_subsystemSky.SkyLightIntensity < 0.1f)
					{
						float num11 = this.m_subsystemTerrain.TerrainContentsGenerator.CalculateOceanShoreDistance((float)point.X, (float)point.Z);
						int temperature5 = this.m_subsystemTerrain.Terrain.GetTemperature(point.X, point.Z);
						int num12 = Terrain.ExtractContents(this.m_subsystemTerrain.Terrain.GetCellValueFast(point.X, point.Y - 1, point.Z));
						int cellLightFast6 = this.m_subsystemTerrain.Terrain.GetCellLightFast(point.X, point.Y + 1, point.Z);
						if (num11 > -40f && temperature5 < 8 && point.Y < 90 && cellLightFast6 <= 7 && num12 == 62)
						{
							return 0.25f;
						}
					}
					return 0f;
				},
				SpawnFunction = ((SubsystemCreatureSpawn.CreatureType creatureType, Point3 point) => this.SpawnCreatures(creatureType, "Bear_Black", point, 1).Count)
			});
			this.m_creatureTypes.Add(new SubsystemCreatureSpawn.CreatureType("Constant Tigers", SpawnLocationType.Surface, false, true)
			{
				SpawnSuitabilityFunction = delegate(SubsystemCreatureSpawn.CreatureType creatureType, Point3 point)
				{
					if (this.m_subsystemSky.SkyLightIntensity < 0.1f)
					{
						float num9 = this.m_subsystemTerrain.TerrainContentsGenerator.CalculateOceanShoreDistance((float)point.X, (float)point.Z);
						int humidity2 = this.m_subsystemTerrain.Terrain.GetHumidity(point.X, point.Z);
						int num10 = Terrain.ExtractContents(this.m_subsystemTerrain.Terrain.GetCellValueFast(point.X, point.Y - 1, point.Z));
						int cellLightFast5 = this.m_subsystemTerrain.Terrain.GetCellLightFast(point.X, point.Y + 1, point.Z);
						if (num9 > 20f && humidity2 > 8 && point.Y < 90 && cellLightFast5 <= 7 && (num10 == 8 || num10 == 2 || num10 == 3))
						{
							return 0.05f;
						}
					}
					return 0f;
				},
				SpawnFunction = ((SubsystemCreatureSpawn.CreatureType creatureType, Point3 point) => this.SpawnCreatures(creatureType, "Tiger", point, 1).Count)
			});
			this.m_creatureTypes.Add(new SubsystemCreatureSpawn.CreatureType("Constant Lions", SpawnLocationType.Surface, false, true)
			{
				SpawnSuitabilityFunction = delegate(SubsystemCreatureSpawn.CreatureType creatureType, Point3 point)
				{
					if (this.m_subsystemSky.SkyLightIntensity < 0.1f)
					{
						float num7 = this.m_subsystemTerrain.TerrainContentsGenerator.CalculateOceanShoreDistance((float)point.X, (float)point.Z);
						int temperature4 = this.m_subsystemTerrain.Terrain.GetTemperature(point.X, point.Z);
						int num8 = Terrain.ExtractContents(this.m_subsystemTerrain.Terrain.GetCellValueFast(point.X, point.Y - 1, point.Z));
						int cellLightFast4 = this.m_subsystemTerrain.Terrain.GetCellLightFast(point.X, point.Y + 1, point.Z);
						if (num7 > 20f && temperature4 > 8 && point.Y < 90 && cellLightFast4 <= 7 && (num8 == 8 || num8 == 2 || num8 == 3 || num8 == 7))
						{
							return 0.25f;
						}
					}
					return 0f;
				},
				SpawnFunction = ((SubsystemCreatureSpawn.CreatureType creatureType, Point3 point) => this.SpawnCreatures(creatureType, "Lion", point, this.m_random.Int(1, 2)).Count)
			});
			this.m_creatureTypes.Add(new SubsystemCreatureSpawn.CreatureType("Constant Jaguars", SpawnLocationType.Surface, false, true)
			{
				SpawnSuitabilityFunction = delegate(SubsystemCreatureSpawn.CreatureType creatureType, Point3 point)
				{
					if (this.m_subsystemSky.SkyLightIntensity < 0.1f)
					{
						float num5 = this.m_subsystemTerrain.TerrainContentsGenerator.CalculateOceanShoreDistance((float)point.X, (float)point.Z);
						int temperature3 = this.m_subsystemTerrain.Terrain.GetTemperature(point.X, point.Z);
						int humidity = this.m_subsystemTerrain.Terrain.GetHumidity(point.X, point.Z);
						int num6 = Terrain.ExtractContents(this.m_subsystemTerrain.Terrain.GetCellValueFast(point.X, point.Y - 1, point.Z));
						int cellLightFast3 = this.m_subsystemTerrain.Terrain.GetCellLightFast(point.X, point.Y + 1, point.Z);
						if (num5 > 20f && temperature3 > 8 && humidity > 8 && point.Y < 100 && cellLightFast3 <= 7 && (num6 == 8 || num6 == 2 || num6 == 3 || num6 == 12))
						{
							return 0.25f;
						}
					}
					return 0f;
				},
				SpawnFunction = ((SubsystemCreatureSpawn.CreatureType creatureType, Point3 point) => this.SpawnCreatures(creatureType, "Jaguar", point, 1).Count)
			});
			this.m_creatureTypes.Add(new SubsystemCreatureSpawn.CreatureType("Constant Leopards", SpawnLocationType.Surface, false, true)
			{
				SpawnSuitabilityFunction = delegate(SubsystemCreatureSpawn.CreatureType creatureType, Point3 point)
				{
					if (this.m_subsystemSky.SkyLightIntensity < 0.1f)
					{
						float num3 = this.m_subsystemTerrain.TerrainContentsGenerator.CalculateOceanShoreDistance((float)point.X, (float)point.Z);
						int temperature2 = this.m_subsystemTerrain.Terrain.GetTemperature(point.X, point.Z);
						int num4 = Terrain.ExtractContents(this.m_subsystemTerrain.Terrain.GetCellValueFast(point.X, point.Y - 1, point.Z));
						int cellLightFast2 = this.m_subsystemTerrain.Terrain.GetCellLightFast(point.X, point.Y + 1, point.Z);
						if (num3 > 20f && temperature2 > 8 && point.Y < 110 && cellLightFast2 <= 7 && (num4 == 8 || num4 == 2 || num4 == 3 || num4 == 12))
						{
							return 0.25f;
						}
					}
					return 0f;
				},
				SpawnFunction = ((SubsystemCreatureSpawn.CreatureType creatureType, Point3 point) => this.SpawnCreatures(creatureType, "Leopard", point, 1).Count)
			});
			this.m_creatureTypes.Add(new SubsystemCreatureSpawn.CreatureType("Constant Hyenas", SpawnLocationType.Surface, false, true)
			{
				SpawnSuitabilityFunction = delegate(SubsystemCreatureSpawn.CreatureType creatureType, Point3 point)
				{
					if (this.m_subsystemSky.SkyLightIntensity < 0.1f)
					{
						float num = this.m_subsystemTerrain.TerrainContentsGenerator.CalculateOceanShoreDistance((float)point.X, (float)point.Z);
						int temperature = this.m_subsystemTerrain.Terrain.GetTemperature(point.X, point.Z);
						int num2 = Terrain.ExtractContents(this.m_subsystemTerrain.Terrain.GetCellValueFast(point.X, point.Y - 1, point.Z));
						int cellLightFast = this.m_subsystemTerrain.Terrain.GetCellLightFast(point.X, point.Y + 1, point.Z);
						if (num > 20f && temperature > 8 && point.Y < 100 && cellLightFast <= 7 && (num2 == 8 || num2 == 2 || num2 == 3 || num2 == 7))
						{
							return 1f;
						}
					}
					return 0f;
				},
				SpawnFunction = ((SubsystemCreatureSpawn.CreatureType creatureType, Point3 point) => this.SpawnCreatures(creatureType, "Hyena", point, this.m_random.Int(1, 2)).Count)
			});
			this.m_creatureTypes.Add(new SubsystemCreatureSpawn.CreatureType("Pigeon", SpawnLocationType.Surface, true, false)
			{
				SpawnSuitabilityFunction = delegate(SubsystemCreatureSpawn.CreatureType creatureType, Point3 point)
				{
					float num95 = this.m_subsystemTerrain.TerrainContentsGenerator.CalculateOceanShoreDistance((float)point.X, (float)point.Z);
					int temperature38 = this.m_subsystemTerrain.Terrain.GetTemperature(point.X, point.Z);
					this.m_subsystemTerrain.Terrain.GetHumidity(point.X, point.Z);
					int num96 = Terrain.ExtractContents(this.m_subsystemTerrain.Terrain.GetCellValueFast(point.X, point.Y - 1, point.Z));
					int topHeight2 = this.m_subsystemTerrain.Terrain.GetTopHeight(point.X, point.Z);
					if (temperature38 <= 3 || num95 <= 30f || point.Y < topHeight2 || (!(BlocksManager.Blocks[num96] is LeavesBlock24) && num96 != 8 && num96 != 2 && num96 != 7))
					{
						return 0f;
					}
					return 1.5f;
				},
				SpawnFunction = ((SubsystemCreatureSpawn.CreatureType creatureType, Point3 point) => this.SpawnCreatures(creatureType, "Pigeon", point, 1).Count)
			});
			this.m_creatureTypes.Add(new SubsystemCreatureSpawn.CreatureType("Sparrow", SpawnLocationType.Surface, true, false)
			{
				SpawnSuitabilityFunction = delegate(SubsystemCreatureSpawn.CreatureType creatureType, Point3 point)
				{
					float num93 = this.m_subsystemTerrain.TerrainContentsGenerator.CalculateOceanShoreDistance((float)point.X, (float)point.Z);
					int temperature37 = this.m_subsystemTerrain.Terrain.GetTemperature(point.X, point.Z);
					this.m_subsystemTerrain.Terrain.GetHumidity(point.X, point.Z);
					int num94 = Terrain.ExtractContents(this.m_subsystemTerrain.Terrain.GetCellValueFast(point.X, point.Y - 1, point.Z));
					int topHeight = this.m_subsystemTerrain.Terrain.GetTopHeight(point.X, point.Z);
					if (temperature37 <= 3 || num93 <= 20f || point.Y < topHeight || (!(BlocksManager.Blocks[num94] is LeavesBlock24) && num94 != 8 && num94 != 2 && num94 != 7))
					{
						return 0f;
					}
					return 2f;
				},
				SpawnFunction = delegate(SubsystemCreatureSpawn.CreatureType creatureType, Point3 point)
				{
					int count3 = this.m_random.Int(1, 2);
					return this.SpawnCreatures(creatureType, "Sparrow", point, count3).Count;
				}
			});
			CreatureSpawnEventManager.InitCreatureTypes(this, this.m_creatureTypes);
			ModsManager.HookAction("InitializeCreatureTypes", delegate(ModLoader loader)
			{
				loader.InitializeCreatureTypes(this, this.m_creatureTypes);
				return false;
			});
		}

		// Token: 0x04000798 RID: 1944
		public SubsystemGameInfo m_subsystemGameInfo;

		// Token: 0x04000799 RID: 1945
		public SubsystemSpawn m_subsystemSpawn;

		// Token: 0x0400079A RID: 1946
		public SubsystemTerrain m_subsystemTerrain;

		// Token: 0x0400079B RID: 1947
		public SubsystemTime m_subsystemTime;

		// Token: 0x0400079C RID: 1948
		public SubsystemSky m_subsystemSky;

		// Token: 0x0400079D RID: 1949
		public SubsystemBodies m_subsystemBodies;

		// Token: 0x0400079E RID: 1950
		public SubsystemGameWidgets m_subsystemViews;

		// Token: 0x0400079F RID: 1951
		public SubsystemPlayers m_subsystemPlayers;

		// Token: 0x040007A0 RID: 1952
		public Game.Random m_random = new Game.Random();

		// Token: 0x040007A1 RID: 1953
		public List<SubsystemCreatureSpawn.CreatureType> m_creatureTypes = new List<SubsystemCreatureSpawn.CreatureType>();

		// Token: 0x040007A2 RID: 1954
		public Dictionary<ComponentCreature, bool> m_creatures = new Dictionary<ComponentCreature, bool>();

		// Token: 0x040007A3 RID: 1955
		public DynamicArray<ComponentBody> m_componentBodies = new DynamicArray<ComponentBody>();

		// Token: 0x040007A4 RID: 1956
		public List<SpawnChunk> m_newSpawnChunks = new List<SpawnChunk>();

		// Token: 0x040007A5 RID: 1957
		public List<SpawnChunk> m_spawnChunks = new List<SpawnChunk>();

		// Token: 0x040007A6 RID: 1958
		public static SpawnLocationType[] m_spawnLocations = EnumUtils.GetEnumValues(typeof(SpawnLocationType)).Cast<SpawnLocationType>().ToArray<SpawnLocationType>();

		// Token: 0x040007A7 RID: 1959
		public static int m_areaLimit = SettingsManager.Creature_AreaLimit;

		// Token: 0x040007A8 RID: 1960
		public static int m_maxPlayerAreaLimit = SettingsManager.Creature_MaxPlayerAreaLimit;

		// Token: 0x040007A9 RID: 1961
		public static int m_maxPointLimit = SettingsManager.Creature_MaxPointLimit;

		// Token: 0x040007AA RID: 1962
		public static int m_areaRadius = SettingsManager.Creature_AreaRadius;

		// Token: 0x040007AB RID: 1963
		public static int m_totalLimitConstant = SettingsManager.Creature_TotalLimitConstant;

		// Token: 0x040007AC RID: 1964
		public static int m_areaLimitConstant = SettingsManager.Creature_AreaLimitConstant;

		// Token: 0x040007AD RID: 1965
		public static int m_areaRadiusConstant = SettingsManager.Creature_AreaRadiusConstant;

		// Token: 0x040007AE RID: 1966
		public static float m_spawnIntervalTime = SettingsManager.Creature_SpawnIntervalTime;

		// Token: 0x040007AF RID: 1967
		public static float m_constantSpawnIntervalTime = SettingsManager.Creature_ConstantSpawnIntervalTime;

		// Token: 0x020005C2 RID: 1474
		public class CreatureType
		{
			// Token: 0x06002DAF RID: 11695 RVA: 0x0015FCC1 File Offset: 0x0015DEC1
			public CreatureType(string name, SpawnLocationType spawnLocationType, bool randomSpawn, bool constantSpawn)
			{
				this.Name = name;
				this.SpawnLocationType = spawnLocationType;
				this.RandomSpawn = randomSpawn;
				this.ConstantSpawn = constantSpawn;
			}

			// Token: 0x06002DB0 RID: 11696 RVA: 0x0015FCE6 File Offset: 0x0015DEE6
			public override string ToString()
			{
				return this.Name;
			}

			// Token: 0x04001F54 RID: 8020
			public string Name;

			// Token: 0x04001F55 RID: 8021
			public SpawnLocationType SpawnLocationType;

			// Token: 0x04001F56 RID: 8022
			public bool RandomSpawn;

			// Token: 0x04001F57 RID: 8023
			public bool ConstantSpawn;

			// Token: 0x04001F58 RID: 8024
			public Func<SubsystemCreatureSpawn.CreatureType, Point3, float> SpawnSuitabilityFunction;

			// Token: 0x04001F59 RID: 8025
			public Func<SubsystemCreatureSpawn.CreatureType, Point3, int> SpawnFunction;
		}
	}
}
