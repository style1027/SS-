using System;
using System.Collections.Generic;
using Engine;
using Engine.Graphics;
using Game.NetWork;
using Game.NetWork.Packages;
using Game.Server.Event;
using GameEntitySystem;
using TemplatesDatabase;

namespace Game
{
	// Token: 0x02000202 RID: 514
	public class SubsystemTerrain : Subsystem, IDrawable, IUpdateable
	{
		// Token: 0x170000FA RID: 250
		// (get) Token: 0x06000FD5 RID: 4053 RVA: 0x0009EF9A File Offset: 0x0009D19A
		// (set) Token: 0x06000FD6 RID: 4054 RVA: 0x0009EFA2 File Offset: 0x0009D1A2
		public SubsystemGameInfo SubsystemGameInfo { get; set; }

		// Token: 0x170000FB RID: 251
		// (get) Token: 0x06000FD7 RID: 4055 RVA: 0x0009EFAB File Offset: 0x0009D1AB
		// (set) Token: 0x06000FD8 RID: 4056 RVA: 0x0009EFB3 File Offset: 0x0009D1B3
		public SubsystemAnimatedTextures SubsystemAnimatedTextures { get; set; }

		// Token: 0x170000FC RID: 252
		// (get) Token: 0x06000FD9 RID: 4057 RVA: 0x0009EFBC File Offset: 0x0009D1BC
		// (set) Token: 0x06000FDA RID: 4058 RVA: 0x0009EFC4 File Offset: 0x0009D1C4
		public SubsystemFurnitureBlockBehavior SubsystemFurnitureBlockBehavior { get; set; }

		// Token: 0x170000FD RID: 253
		// (get) Token: 0x06000FDB RID: 4059 RVA: 0x0009EFCD File Offset: 0x0009D1CD
		// (set) Token: 0x06000FDC RID: 4060 RVA: 0x0009EFD5 File Offset: 0x0009D1D5
		public SubsystemPalette SubsystemPalette { get; set; }

		// Token: 0x170000FE RID: 254
		// (get) Token: 0x06000FDD RID: 4061 RVA: 0x0009EFDE File Offset: 0x0009D1DE
		// (set) Token: 0x06000FDE RID: 4062 RVA: 0x0009EFE6 File Offset: 0x0009D1E6
		public Terrain Terrain { get; set; }

		// Token: 0x170000FF RID: 255
		// (get) Token: 0x06000FDF RID: 4063 RVA: 0x0009EFEF File Offset: 0x0009D1EF
		// (set) Token: 0x06000FE0 RID: 4064 RVA: 0x0009EFF7 File Offset: 0x0009D1F7
		public TerrainUpdater TerrainUpdater { get; set; }

		// Token: 0x17000100 RID: 256
		// (get) Token: 0x06000FE1 RID: 4065 RVA: 0x0009F000 File Offset: 0x0009D200
		// (set) Token: 0x06000FE2 RID: 4066 RVA: 0x0009F008 File Offset: 0x0009D208
		public TerrainRenderer TerrainRenderer { get; set; }

		// Token: 0x17000101 RID: 257
		// (get) Token: 0x06000FE3 RID: 4067 RVA: 0x0009F011 File Offset: 0x0009D211
		// (set) Token: 0x06000FE4 RID: 4068 RVA: 0x0009F019 File Offset: 0x0009D219
		public TerrainSerializer23 TerrainSerializer { get; set; }

		// Token: 0x17000102 RID: 258
		// (get) Token: 0x06000FE5 RID: 4069 RVA: 0x0009F022 File Offset: 0x0009D222
		// (set) Token: 0x06000FE6 RID: 4070 RVA: 0x0009F02A File Offset: 0x0009D22A
		public ITerrainContentsGenerator TerrainContentsGenerator { get; set; }

		// Token: 0x17000103 RID: 259
		// (get) Token: 0x06000FE7 RID: 4071 RVA: 0x0009F033 File Offset: 0x0009D233
		// (set) Token: 0x06000FE8 RID: 4072 RVA: 0x0009F03B File Offset: 0x0009D23B
		public BlockGeometryGenerator BlockGeometryGenerator { get; set; }

		// Token: 0x17000104 RID: 260
		// (get) Token: 0x06000FE9 RID: 4073 RVA: 0x0009F044 File Offset: 0x0009D244
		public int[] DrawOrders
		{
			get
			{
				return SubsystemTerrain.m_drawOrders;
			}
		}

		// Token: 0x17000105 RID: 261
		// (get) Token: 0x06000FEA RID: 4074 RVA: 0x0009F04B File Offset: 0x0009D24B
		public UpdateOrder UpdateOrder
		{
			get
			{
				return UpdateOrder.Terrain;
			}
		}

		// Token: 0x06000FEB RID: 4075 RVA: 0x0009F050 File Offset: 0x0009D250
		private ValueTuple<Point2, int> FindMajority(IEnumerable<Point2> list)
		{
			Point2 current = default(Point2);
			int count = 0;
			foreach (Point2 p in list)
			{
				if (count == 0)
				{
					current = p;
					count++;
				}
				else if (p == current)
				{
					count++;
				}
				else
				{
					count--;
				}
			}
			return new ValueTuple<Point2, int>(current, count);
		}

		// Token: 0x06000FEC RID: 4076 RVA: 0x0009F0C0 File Offset: 0x0009D2C0
		public void ProcessModifiedCells()
		{
			this.m_modifiedList.Count = 0;
			foreach (Point3 key in this.m_modifiedCells.Keys)
			{
				this.m_modifiedList.Add(key);
			}
			this.m_modifiedCells.Clear();
			for (int i = 0; i < this.m_modifiedList.Count; i++)
			{
				Point3 point = this.m_modifiedList.Array[i];
				for (int j = 0; j < SubsystemTerrain.m_neighborOffsets.Length; j++)
				{
					Point3 point2 = SubsystemTerrain.m_neighborOffsets[j];
					int cellContents = this.Terrain.GetCellContents(point.X + point2.X, point.Y + point2.Y, point.Z + point2.Z);
					SubsystemBlockBehavior[] blockBehaviors = this.m_subsystemBlockBehaviors.GetBlockBehaviors(cellContents, null, null);
					for (int k = 0; k < blockBehaviors.Length; k++)
					{
						blockBehaviors[k].OnNeighborBlockChanged(point.X + point2.X, point.Y + point2.Y, point.Z + point2.Z, point.X, point.Y, point.Z);
					}
				}
			}
		}

		// Token: 0x06000FED RID: 4077 RVA: 0x0009F238 File Offset: 0x0009D438
		public TerrainRaycastResult? Raycast(Vector3 start, Vector3 end, bool useInteractionBoxes, bool skipAirBlocks, Func<int, float, bool> action)
		{
			float num = Vector3.Distance(start, end);
			if (num > 1000f)
			{
				Log.Warning("Terrain raycast too long, trimming.");
				end = start + 1000f * Vector3.Normalize(end - start);
			}
			Ray3 ray = new Ray3(start, Vector3.Normalize(end - start));
			float x = start.X;
			float y = start.Y;
			float z = start.Z;
			float x2 = end.X;
			float y2 = end.Y;
			float z2 = end.Z;
			int num2 = Terrain.ToCell(x);
			int num3 = Terrain.ToCell(y);
			int num4 = Terrain.ToCell(z);
			int num5 = Terrain.ToCell(x2);
			int num6 = Terrain.ToCell(y2);
			int num7 = Terrain.ToCell(z2);
			int num8 = (x < x2) ? 1 : ((x > x2) ? -1 : 0);
			int num9 = (y < y2) ? 1 : ((y > y2) ? -1 : 0);
			int num10 = (z < z2) ? 1 : ((z > z2) ? -1 : 0);
			float num11 = MathUtils.Floor(x);
			float num12 = num11 + 1f;
			float num13 = ((x > x2) ? (x - num11) : (num12 - x)) / Math.Abs(x2 - x);
			float num14 = MathUtils.Floor(y);
			float num15 = num14 + 1f;
			float num16 = ((y > y2) ? (y - num14) : (num15 - y)) / Math.Abs(y2 - y);
			float num17 = MathUtils.Floor(z);
			float num18 = num17 + 1f;
			float num19 = ((z > z2) ? (z - num17) : (num18 - z)) / Math.Abs(z2 - z);
			float num20 = 1f / Math.Abs(x2 - x);
			float num21 = 1f / Math.Abs(y2 - y);
			float num22 = 1f / Math.Abs(z2 - z);
			BoundingBox boundingBox;
			int collisionBoxIndex;
			float? num23;
			int cellValue;
			for (;;)
			{
				boundingBox = default(BoundingBox);
				collisionBoxIndex = 0;
				num23 = null;
				cellValue = this.Terrain.GetCellValue(num2, num3, num4);
				int num24 = Terrain.ExtractContents(cellValue);
				if (num24 != 0 || !skipAirBlocks)
				{
					Ray3 ray2 = new Ray3(ray.Position - new Vector3((float)num2, (float)num3, (float)num4), ray.Direction);
					int nearestBoxIndex;
					BoundingBox nearestBox;
					float? num25 = BlocksManager.Blocks[num24].Raycast(ray2, this, cellValue, useInteractionBoxes, out nearestBoxIndex, out nearestBox);
					if (num25 != null && (num23 == null || num25.Value < num23.Value))
					{
						num23 = num25;
						collisionBoxIndex = nearestBoxIndex;
						boundingBox = nearestBox;
					}
				}
				if (num23 != null && num23.Value <= num && (action == null || action(cellValue, num23.Value)))
				{
					break;
				}
				if (num13 <= num16 && num13 <= num19)
				{
					if (num2 == num5)
					{
						goto IL_472;
					}
					num13 += num20;
					num2 += num8;
				}
				else if (num16 <= num13 && num16 <= num19)
				{
					if (num3 == num6)
					{
						goto IL_472;
					}
					num16 += num21;
					num3 += num9;
				}
				else
				{
					if (num4 == num7)
					{
						goto IL_472;
					}
					num19 += num22;
					num4 += num10;
				}
			}
			int face = 0;
			Vector3 vector = start - new Vector3((float)num2, (float)num3, (float)num4) + num23.Value * ray.Direction;
			float num26 = float.MaxValue;
			float num27 = MathUtils.Abs(vector.X - boundingBox.Min.X);
			if (num27 < num26)
			{
				num26 = num27;
				face = 3;
			}
			num27 = MathUtils.Abs(vector.X - boundingBox.Max.X);
			if (num27 < num26)
			{
				num26 = num27;
				face = 1;
			}
			num27 = MathUtils.Abs(vector.Y - boundingBox.Min.Y);
			if (num27 < num26)
			{
				num26 = num27;
				face = 5;
			}
			num27 = MathUtils.Abs(vector.Y - boundingBox.Max.Y);
			if (num27 < num26)
			{
				num26 = num27;
				face = 4;
			}
			num27 = MathUtils.Abs(vector.Z - boundingBox.Min.Z);
			if (num27 < num26)
			{
				num26 = num27;
				face = 2;
			}
			num27 = MathUtils.Abs(vector.Z - boundingBox.Max.Z);
			if (num27 < num26)
			{
				face = 0;
			}
			return new TerrainRaycastResult?(new TerrainRaycastResult
			{
				Ray = ray,
				Value = cellValue,
				CellFace = new CellFace
				{
					X = num2,
					Y = num3,
					Z = num4,
					Face = face
				},
				CollisionBoxIndex = collisionBoxIndex,
				Distance = num23.Value
			});
			IL_472:
			return null;
		}

		// Token: 0x06000FEE RID: 4078 RVA: 0x0009F6C4 File Offset: 0x0009D8C4
		public List<TerrainChunk> GetVisibleChunks(Vector3 viewPosition, Vector3 viewDirection)
		{
			Vector3 vector = Vector3.Normalize(Vector3.Cross(viewDirection, Vector3.UnitY));
			Vector3 v = Vector3.Normalize(Vector3.Cross(viewDirection, vector));
			Vector3[] obj = new Vector3[]
			{
				viewPosition,
				viewPosition + 6f * viewDirection,
				viewPosition + 6f * viewDirection - 6f * vector,
				viewPosition + 6f * viewDirection + 6f * vector,
				viewPosition + 6f * viewDirection - 2f * v,
				viewPosition + 6f * viewDirection + 2f * v
			};
			List<TerrainChunk> list = new List<TerrainChunk>();
			foreach (Vector3 vector2 in obj)
			{
				TerrainChunk chunkAtCell = this.Terrain.GetChunkAtCell(Terrain.ToCell(vector2.X), Terrain.ToCell(vector2.Z));
				if (chunkAtCell != null && chunkAtCell.State == TerrainChunkState.Valid && !list.Contains(chunkAtCell))
				{
					list.Add(chunkAtCell);
				}
			}
			return list;
		}

		// Token: 0x06000FEF RID: 4079 RVA: 0x0009F824 File Offset: 0x0009DA24
		public void ChangeCellNet(int x, int y, int z, int value, bool updateModificationCounter = true, ComponentMiner miner = null)
		{
			int cellValueFast = this.Terrain.GetCellValueFast(x, y, z);
			value = Terrain.ReplaceLight(value, 0);
			cellValueFast = Terrain.ReplaceLight(cellValueFast, 0);
			if (value == cellValueFast)
			{
				return;
			}
			BlockChangeEventManager.ChangeCell(x, y, z, cellValueFast, value, miner);
			this.Terrain.SetCellValueFast(x, y, z, value);
			TerrainChunk chunkAtCell = this.Terrain.GetChunkAtCell(x, z);
			if (chunkAtCell != null)
			{
				if (updateModificationCounter)
				{
					chunkAtCell.ModificationCounter++;
				}
				this.TerrainUpdater.DowngradeChunkNeighborhoodState(chunkAtCell.Coords, 1, TerrainChunkState.InvalidLight, false);
			}
			this.m_modifiedCells[new Point3(x, y, z)] = true;
			int num = Terrain.ExtractContents(cellValueFast);
			int num2 = Terrain.ExtractContents(value);
			if (num2 != num)
			{
				SubsystemBlockBehavior[] blockBehaviors = this.m_subsystemBlockBehaviors.GetBlockBehaviors(num, null, null);
				for (int i = 0; i < blockBehaviors.Length; i++)
				{
					blockBehaviors[i].OnBlockRemoved(cellValueFast, value, x, y, z);
				}
				SubsystemBlockBehavior[] blockBehaviors2 = this.m_subsystemBlockBehaviors.GetBlockBehaviors(num2, null, null);
				for (int j = 0; j < blockBehaviors2.Length; j++)
				{
					if (miner == null)
					{
						blockBehaviors2[j].OnBlockAdded(value, cellValueFast, x, y, z);
					}
					else
					{
						blockBehaviors2[j].OnBlockAdded(value, cellValueFast, x, y, z);
						blockBehaviors2[j].OnBlockAdded(value, cellValueFast, x, y, z, miner);
					}
				}
				return;
			}
			SubsystemBlockBehavior[] blockBehaviors3 = this.m_subsystemBlockBehaviors.GetBlockBehaviors(num2, null, null);
			for (int k = 0; k < blockBehaviors3.Length; k++)
			{
				blockBehaviors3[k].OnBlockModified(value, cellValueFast, x, y, z);
			}
		}

		// Token: 0x06000FF0 RID: 4080 RVA: 0x0009F9B4 File Offset: 0x0009DBB4
		public void ChangeCell(int x, int y, int z, int value, bool updateModificationCounter = true, ComponentMiner miner = null)
		{
			bool pass = false;
			ModsManager.HookAction("TerrainChangeCell", delegate(ModLoader loader)
			{
				bool Skip;
				loader.TerrainChangeCell(this, x, y, z, value, out Skip);
				pass = (pass || Skip);
				return false;
			});
			if (pass)
			{
				return;
			}
			if (CommonLib.WorkType == WorkType.Client)
			{
				return;
			}
			Territoriy territoriy;
			if (SubsystemBedrockBlockBehavior.CheckIsInTerritoriy(x, z, out territoriy))
			{
				if (!territoriy.AllowBlockBehavior)
				{
					if (miner == null || !SubsystemBedrockBlockBehavior.AllowPlayerAction(miner.ComponentPlayer, territoriy))
					{
						if (miner != null)
						{
							miner.ComponentPlayer.ComponentGui.DisplaySmallMessage("你在这里没有方块行为权限", Color.Yellow, false, true);
						}
						return;
					}
				}
				else if (territoriy.IsVisible && SubsystemBedrockBlockBehavior.IsInTerritoriyBorder(territoriy, x, z) && (miner == null || !SubsystemBedrockBlockBehavior.AllowPlayerAction(miner.ComponentPlayer, territoriy)))
				{
					if (miner != null)
					{
						miner.ComponentPlayer.ComponentGui.DisplaySmallMessage("你在这里没有方块行为权限", Color.Yellow, false, true);
					}
					return;
				}
			}
			this.ChangeCellNet(x, y, z, value, updateModificationCounter, miner);
			CommonLib.Net.QueuePackage(new SubsystemTerrainPackage(x, y, z, value, false));
		}

		// Token: 0x06000FF1 RID: 4081 RVA: 0x0009FB0C File Offset: 0x0009DD0C
		public void DestroyCell(int toolLevel, int x, int y, int z, int newValue, bool noDrop, bool noParticleSystem, ComponentMiner miner = null)
		{
			if (CommonLib.WorkType == WorkType.Client)
			{
				return;
			}
			bool allowBlockBehavior = true;
			Territoriy territoriy;
			if (SubsystemBedrockBlockBehavior.CheckIsInTerritoriy(x, z, out territoriy))
			{
				if (!territoriy.AllowBlockBehavior)
				{
					allowBlockBehavior = false;
					if (miner == null || !SubsystemBedrockBlockBehavior.AllowPlayerAction(miner.ComponentPlayer, territoriy))
					{
						if (miner != null)
						{
							miner.ComponentPlayer.ComponentGui.DisplaySmallMessage("你在这里没有方块行为权限", Color.Yellow, false, true);
						}
						return;
					}
				}
				else if (territoriy.IsVisible && SubsystemBedrockBlockBehavior.IsInTerritoriyBorder(territoriy, x, z) && (miner == null || !SubsystemBedrockBlockBehavior.AllowPlayerAction(miner.ComponentPlayer, territoriy)))
				{
					if (miner != null)
					{
						miner.ComponentPlayer.ComponentGui.DisplaySmallMessage("你在这里没有方块行为权限", Color.Yellow, false, true);
					}
					return;
				}
			}
			int cellValue = this.Terrain.GetCellValue(x, y, z);
			int num = Terrain.ExtractContents(cellValue);
			Block block = BlocksManager.Blocks[num];
			if (!allowBlockBehavior && block is DoorBlock)
			{
				this.ChangeCell(x, y, z, newValue, true, miner);
				return;
			}
			if (num != 0)
			{
				bool showDebris = true;
				if (!noDrop)
				{
					this.m_dropValues.Clear();
					block.GetDropValues(this, cellValue, newValue, toolLevel, this.m_dropValues, out showDebris);
					for (int i = 0; i < this.m_dropValues.Count; i++)
					{
						BlockDropValue dropValue = this.m_dropValues[i];
						if (dropValue.Count > 0)
						{
							SubsystemBlockBehavior[] blockBehaviors = this.m_subsystemBlockBehaviors.GetBlockBehaviors(Terrain.ExtractContents(dropValue.Value), null, null);
							for (int j = 0; j < blockBehaviors.Length; j++)
							{
								blockBehaviors[j].OnItemHarvested(x, y, z, cellValue, ref dropValue, ref newValue);
							}
							if (dropValue.Count > 0 && Terrain.ExtractContents(dropValue.Value) != 0)
							{
								Vector3 position = new Vector3((float)x, (float)y, (float)z) + new Vector3(0.5f);
								this.m_subsystemPickables.AddPickable(dropValue.Value, dropValue.Count, position, null, null);
							}
						}
					}
				}
				if (showDebris && !noParticleSystem && this.m_subsystemViews.CalculateDistanceFromNearestView(new Vector3((float)x, (float)y, (float)z)) < 16f)
				{
					this.m_subsystemParticles.AddParticleSystem(block.CreateDebrisParticleSystem(this, new Vector3((float)x + 0.5f, (float)y + 0.5f, (float)z + 0.5f), cellValue, 1f));
				}
			}
			this.ChangeCell(x, y, z, newValue, true, miner);
		}

		// Token: 0x06000FF2 RID: 4082 RVA: 0x0009FD7C File Offset: 0x0009DF7C
		public void Draw(Camera camera, int drawOrder)
		{
			if (SubsystemTerrain.TerrainRenderingEnabled)
			{
				if (drawOrder == SubsystemTerrain.m_drawOrders[0])
				{
					this.TerrainUpdater.PrepareForDrawing(camera);
					this.TerrainRenderer.PrepareForDrawing(camera);
					this.TerrainRenderer.DrawOpaque(camera);
					this.TerrainRenderer.DrawAlphaTested(camera);
					return;
				}
				if (drawOrder == SubsystemTerrain.m_drawOrders[1])
				{
					this.TerrainRenderer.DrawTransparent(camera);
				}
			}
		}

		// Token: 0x06000FF3 RID: 4083 RVA: 0x0009FDE1 File Offset: 0x0009DFE1
		public void Update(float dt)
		{
			this.TerrainUpdater.Update();
			this.ProcessModifiedCells();
		}

		// Token: 0x06000FF4 RID: 4084 RVA: 0x0009FDF4 File Offset: 0x0009DFF4
		public override void Load(ValuesDictionary valuesDictionary)
		{
			this.m_subsystemViews = base.Project.FindSubsystem<SubsystemGameWidgets>(true);
			this.SubsystemGameInfo = base.Project.FindSubsystem<SubsystemGameInfo>(true);
			this.m_subsystemParticles = base.Project.FindSubsystem<SubsystemParticles>(true);
			this.m_subsystemPickables = base.Project.FindSubsystem<SubsystemPickables>(true);
			this.m_subsystemBlockBehaviors = base.Project.FindSubsystem<SubsystemBlockBehaviors>(true);
			this.SubsystemAnimatedTextures = base.Project.FindSubsystem<SubsystemAnimatedTextures>(true);
			this.SubsystemFurnitureBlockBehavior = base.Project.FindSubsystem<SubsystemFurnitureBlockBehavior>(true);
			this.SubsystemPalette = base.Project.FindSubsystem<SubsystemPalette>(true);
			this.Terrain = new Terrain();
			this.TerrainRenderer = new TerrainRenderer(this);
			this.TerrainUpdater = new TerrainUpdater(this);
			if (CommonLib.WorkType != WorkType.Client)
			{
				this.TerrainSerializer = new TerrainSerializer23(this.SubsystemGameInfo.DirectoryName, "");
			}
			else
			{
				this.TerrainSerializer = new TerrainSerializerNet();
			}
			this.BlockGeometryGenerator = new BlockGeometryGenerator(this.Terrain, this, base.Project.FindSubsystem<SubsystemElectricity>(true), this.SubsystemFurnitureBlockBehavior, base.Project.FindSubsystem<SubsystemMetersBlockBehavior>(true), this.SubsystemPalette);
			TerrainGenerationMode terrainGenerationMode = this.SubsystemGameInfo.WorldSettings.TerrainGenerationMode;
			if (string.CompareOrdinal(this.SubsystemGameInfo.WorldSettings.OriginalSerializationVersion, "2.1") <= 0)
			{
				if (terrainGenerationMode == TerrainGenerationMode.FlatContinent || terrainGenerationMode == TerrainGenerationMode.FlatIsland)
				{
					this.TerrainContentsGenerator = new TerrainContentsGeneratorFlat(this);
					return;
				}
				this.TerrainContentsGenerator = new TerrainContentsGenerator21(this);
				return;
			}
			else if (string.CompareOrdinal(this.SubsystemGameInfo.WorldSettings.OriginalSerializationVersion, "2.2") == 0)
			{
				if (terrainGenerationMode == TerrainGenerationMode.FlatContinent || terrainGenerationMode == TerrainGenerationMode.FlatIsland)
				{
					this.TerrainContentsGenerator = new TerrainContentsGeneratorFlat(this);
					return;
				}
				this.TerrainContentsGenerator = new TerrainContentsGenerator22(this);
				return;
			}
			else if (string.CompareOrdinal(this.SubsystemGameInfo.WorldSettings.OriginalSerializationVersion, "2.3") == 0)
			{
				if (terrainGenerationMode == TerrainGenerationMode.FlatContinent || terrainGenerationMode == TerrainGenerationMode.FlatIsland)
				{
					this.TerrainContentsGenerator = new TerrainContentsGeneratorFlat(this);
					return;
				}
				this.TerrainContentsGenerator = new TerrainContentsGenerator23(this);
				return;
			}
			else
			{
				if (terrainGenerationMode == TerrainGenerationMode.FlatContinent || terrainGenerationMode == TerrainGenerationMode.FlatIsland)
				{
					this.TerrainContentsGenerator = new TerrainContentsGeneratorFlat(this);
					return;
				}
				if (terrainGenerationMode == TerrainGenerationMode.Better)
				{
					this.TerrainContentsGenerator = new TerrainContentsGeneratorBetter(this);
					return;
				}
				if (terrainGenerationMode == TerrainGenerationMode.Huge)
				{
					this.TerrainContentsGenerator = new TerrainContentsGeneratorHuge(this);
					return;
				}
				if (terrainGenerationMode == TerrainGenerationMode.Cave)
				{
					this.TerrainContentsGenerator = new TerrainContentsGeneratorCave(this);
					return;
				}
				if (terrainGenerationMode == TerrainGenerationMode.KD)
				{
					this.TerrainContentsGenerator = new TerrainContentsGeneratorKD(this);
					return;
				}
				this.TerrainContentsGenerator = new TerrainContentsGenerator24(this);
				return;
			}
		}

		// Token: 0x06000FF5 RID: 4085 RVA: 0x000A004C File Offset: 0x0009E24C
		public void SaveChunk()
		{
			this.TerrainUpdater.UpdateEvent.WaitOne();
			try
			{
				TerrainChunk[] allocatedChunks = this.Terrain.AllocatedChunks;
				foreach (TerrainChunk chunk in allocatedChunks)
				{
					this.TerrainSerializer.SaveChunk(chunk);
				}
			}
			finally
			{
				this.TerrainUpdater.UpdateEvent.Set();
			}
		}

		// Token: 0x06000FF6 RID: 4086 RVA: 0x000A00BC File Offset: 0x0009E2BC
		public override void Save(ValuesDictionary valuesDictionary)
		{
			this.SaveChunk();
		}

		// Token: 0x06000FF7 RID: 4087 RVA: 0x000A00C4 File Offset: 0x0009E2C4
		public override void Dispose()
		{
			if (this.TerrainRenderer != null)
			{
				this.TerrainRenderer.Dispose();
				this.TerrainRenderer = null;
			}
			if (this.TerrainUpdater != null)
			{
				this.TerrainUpdater.Dispose();
				this.TerrainUpdater = null;
			}
			if (this.TerrainSerializer != null)
			{
				this.TerrainSerializer.Dispose();
				this.TerrainSerializer = null;
			}
			if (this.Terrain != null)
			{
				this.Terrain.Dispose();
				this.Terrain = null;
			}
			this.BlockGeometryGenerator = null;
		}

		// Token: 0x0400097B RID: 2427
		public static bool TerrainRenderingEnabled = false;

		// Token: 0x0400097C RID: 2428
		public SubsystemSky m_subsystemsky;

		// Token: 0x0400097D RID: 2429
		public SubsystemTime m_subsystemTime;

		// Token: 0x0400097E RID: 2430
		public SubsystemTimeOfDay m_subsystemTimeOfDay;

		// Token: 0x0400097F RID: 2431
		public Dictionary<Point3, bool> m_modifiedCells = new Dictionary<Point3, bool>();

		// Token: 0x04000980 RID: 2432
		public DynamicArray<Point3> m_modifiedList = new DynamicArray<Point3>();

		// Token: 0x04000981 RID: 2433
		public DynamicArray<Point3> m_cellsToSend = new DynamicArray<Point3>();

		// Token: 0x04000982 RID: 2434
		public static Point3[] m_neighborOffsets = new Point3[]
		{
			new Point3(0, 0, 0),
			new Point3(-1, 0, 0),
			new Point3(1, 0, 0),
			new Point3(0, -1, 0),
			new Point3(0, 1, 0),
			new Point3(0, 0, -1),
			new Point3(0, 0, 1)
		};

		// Token: 0x04000983 RID: 2435
		public SubsystemGameWidgets m_subsystemViews;

		// Token: 0x04000984 RID: 2436
		public SubsystemParticles m_subsystemParticles;

		// Token: 0x04000985 RID: 2437
		public SubsystemPickables m_subsystemPickables;

		// Token: 0x04000986 RID: 2438
		public SubsystemBlockBehaviors m_subsystemBlockBehaviors;

		// Token: 0x04000987 RID: 2439
		public List<BlockDropValue> m_dropValues = new List<BlockDropValue>();

		// Token: 0x04000988 RID: 2440
		public PrimitivesRenderer3D primitivesRenderer = new PrimitivesRenderer3D();

		// Token: 0x04000989 RID: 2441
		public static int[] m_drawOrders = new int[]
		{
			0,
			100
		};
	}
}
