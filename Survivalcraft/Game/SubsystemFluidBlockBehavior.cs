using System;
using System.Collections.Generic;
using Engine;
using TemplatesDatabase;

namespace Game
{
	// Token: 0x020001D2 RID: 466
	public abstract class SubsystemFluidBlockBehavior : SubsystemBlockBehavior
	{
		// Token: 0x1700009F RID: 159
		// (get) Token: 0x06000D94 RID: 3476 RVA: 0x00087DDF File Offset: 0x00085FDF
		// (set) Token: 0x06000D95 RID: 3477 RVA: 0x00087DE7 File Offset: 0x00085FE7
		public SubsystemTime SubsystemTime { get; set; }

		// Token: 0x170000A0 RID: 160
		// (get) Token: 0x06000D96 RID: 3478 RVA: 0x00087DF0 File Offset: 0x00085FF0
		// (set) Token: 0x06000D97 RID: 3479 RVA: 0x00087DF8 File Offset: 0x00085FF8
		public SubsystemAudio SubsystemAudio { get; set; }

		// Token: 0x170000A1 RID: 161
		// (get) Token: 0x06000D98 RID: 3480 RVA: 0x00087E01 File Offset: 0x00086001
		// (set) Token: 0x06000D99 RID: 3481 RVA: 0x00087E09 File Offset: 0x00086009
		public SubsystemAmbientSounds SubsystemAmbientSounds { get; set; }

		// Token: 0x06000D9A RID: 3482 RVA: 0x00087E14 File Offset: 0x00086014
		public SubsystemFluidBlockBehavior(FluidBlock fluidBlock, bool generateSources)
		{
			this.m_fluidBlock = fluidBlock;
			this.m_generateSources = generateSources;
		}

		// Token: 0x06000D9B RID: 3483 RVA: 0x00087E64 File Offset: 0x00086064
		public void UpdateIsTop(int value, int x, int y, int z)
		{
			Terrain terrain = base.SubsystemTerrain.Terrain;
			if (y < 255)
			{
				TerrainChunk chunkAtCell = terrain.GetChunkAtCell(x, z);
				if (chunkAtCell != null)
				{
					int num = TerrainChunk.CalculateCellIndex(x & 15, y, z & 15);
					int contents = Terrain.ExtractContents(chunkAtCell.GetCellValueFast(num + 1));
					int data = Terrain.ExtractData(value);
					bool isTop = !this.m_fluidBlock.IsTheSameFluid(contents);
					chunkAtCell.SetCellValueFast(num, Terrain.ReplaceData(value, FluidBlock.SetIsTop(data, isTop)));
				}
			}
		}

		// Token: 0x06000D9C RID: 3484 RVA: 0x00087EE0 File Offset: 0x000860E0
		public override void OnBlockAdded(int value, int oldValue, int x, int y, int z)
		{
			this.UpdateIsTop(value, x, y, z);
		}

		// Token: 0x06000D9D RID: 3485 RVA: 0x00087EEE File Offset: 0x000860EE
		public override void OnBlockModified(int value, int oldValue, int x, int y, int z)
		{
			this.UpdateIsTop(value, x, y, z);
		}

		// Token: 0x06000D9E RID: 3486 RVA: 0x00087EFC File Offset: 0x000860FC
		public override void OnNeighborBlockChanged(int x, int y, int z, int neighborX, int neighborY, int neighborZ)
		{
			this.m_toUpdate[new Point3
			{
				X = x,
				Y = y,
				Z = z
			}] = true;
			if (neighborY == y + 1)
			{
				this.UpdateIsTop(base.SubsystemTerrain.Terrain.GetCellValueFast(x, y, z), x, y, z);
			}
		}

		// Token: 0x06000D9F RID: 3487 RVA: 0x00087F59 File Offset: 0x00086159
		public override void OnItemHarvested(int x, int y, int z, int blockValue, ref BlockDropValue dropValue, ref int newBlockValue)
		{
			newBlockValue = Terrain.MakeBlockValue(this.m_fluidBlock.BlockIndex);
			dropValue.Value = 0;
			dropValue.Count = 0;
		}

		// Token: 0x06000DA0 RID: 3488 RVA: 0x00087F80 File Offset: 0x00086180
		public float? GetSurfaceHeight(int x, int y, int z, out FluidBlock surfaceFluidBlock)
		{
			if (y >= 0 && y < 255)
			{
				TerrainChunk chunkAtCell = base.SubsystemTerrain.Terrain.GetChunkAtCell(x, z);
				if (chunkAtCell != null)
				{
					int num = TerrainChunk.CalculateCellIndex(x & 15, 0, z & 15);
					while (y < 255)
					{
						int num2 = Terrain.ExtractContents(chunkAtCell.GetCellValueFast(num + y + 1));
						if (BlocksManager.FluidBlocks[num2] == null)
						{
							int cellValueFast = chunkAtCell.GetCellValueFast(num + y);
							int num3 = Terrain.ExtractContents(cellValueFast);
							FluidBlock fluidBlock = BlocksManager.FluidBlocks[num3];
							if (fluidBlock != null)
							{
								surfaceFluidBlock = fluidBlock;
								int level = FluidBlock.GetLevel(Terrain.ExtractData(cellValueFast));
								return new float?((float)y + surfaceFluidBlock.GetLevelHeight(level));
							}
							surfaceFluidBlock = null;
							return null;
						}
						else
						{
							y++;
						}
					}
				}
			}
			surfaceFluidBlock = null;
			return null;
		}

		// Token: 0x06000DA1 RID: 3489 RVA: 0x00088054 File Offset: 0x00086254
		public float? GetSurfaceHeight(int x, int y, int z)
		{
			FluidBlock fluidBlock;
			return this.GetSurfaceHeight(x, y, z, out fluidBlock);
		}

		// Token: 0x06000DA2 RID: 3490 RVA: 0x0008806C File Offset: 0x0008626C
		public Vector2? CalculateFlowSpeed(int x, int y, int z, out FluidBlock surfaceBlock, out float? surfaceHeight)
		{
			surfaceHeight = this.GetSurfaceHeight(x, y, z, out surfaceBlock);
			if (surfaceHeight != null)
			{
				y = (int)surfaceHeight.Value;
				int cellValue = base.SubsystemTerrain.Terrain.GetCellValue(x, y, z);
				int num = Terrain.ExtractContents(cellValue);
				if (BlocksManager.Blocks[num] is FluidBlock)
				{
					int cellValue2 = base.SubsystemTerrain.Terrain.GetCellValue(x - 1, y, z);
					int cellValue3 = base.SubsystemTerrain.Terrain.GetCellValue(x + 1, y, z);
					int cellValue4 = base.SubsystemTerrain.Terrain.GetCellValue(x, y, z - 1);
					int cellValue5 = base.SubsystemTerrain.Terrain.GetCellValue(x, y, z + 1);
					int num2 = Terrain.ExtractContents(cellValue2);
					int num3 = Terrain.ExtractContents(cellValue3);
					int num4 = Terrain.ExtractContents(cellValue4);
					int num5 = Terrain.ExtractContents(cellValue5);
					int level = FluidBlock.GetLevel(Terrain.ExtractData(cellValue));
					int num6 = (num2 == num) ? FluidBlock.GetLevel(Terrain.ExtractData(cellValue2)) : level;
					int num7 = (num3 == num) ? FluidBlock.GetLevel(Terrain.ExtractData(cellValue3)) : level;
					int num8 = (num4 == num) ? FluidBlock.GetLevel(Terrain.ExtractData(cellValue4)) : level;
					int num9 = (num5 == num) ? FluidBlock.GetLevel(Terrain.ExtractData(cellValue5)) : level;
					Vector2 v = new Vector2
					{
						X = (float)(MathUtils.Sign(level - num6) - MathUtils.Sign(level - num7)),
						Y = (float)(MathUtils.Sign(level - num8) - MathUtils.Sign(level - num9))
					};
					if (v.LengthSquared() > 1f)
					{
						v = Vector2.Normalize(v);
					}
					Vector2 value;
					if (!this.m_fluidRandomFlowDirections.TryGetValue(new Point3(x, y, z), out value))
					{
						value.X = 0.05f * (2f * SimplexNoise.OctavedNoise((float)x + 0.2f * (float)this.SubsystemTime.GameTime, (float)z, 0.1f, 1, 1f, 1f, false) - 1f);
						value.Y = 0.05f * (2f * SimplexNoise.OctavedNoise((float)x + 0.2f * (float)this.SubsystemTime.GameTime + 100f, (float)z, 0.1f, 1, 1f, 1f, false) - 1f);
						if (this.m_fluidRandomFlowDirections.Count < 1000)
						{
							this.m_fluidRandomFlowDirections[new Point3(x, y, z)] = value;
						}
						else
						{
							this.m_fluidRandomFlowDirections.Clear();
						}
					}
					v += value;
					return new Vector2?(v * 2f);
				}
			}
			return null;
		}

		// Token: 0x06000DA3 RID: 3491 RVA: 0x00088314 File Offset: 0x00086514
		public Vector2? CalculateFlowSpeed(int x, int y, int z)
		{
			FluidBlock fluidBlock;
			float? num;
			return this.CalculateFlowSpeed(x, y, z, out fluidBlock, out num);
		}

		// Token: 0x06000DA4 RID: 3492 RVA: 0x0008832E File Offset: 0x0008652E
		public override void Load(ValuesDictionary valuesDictionary)
		{
			base.Load(valuesDictionary);
			this.SubsystemTime = base.Project.FindSubsystem<SubsystemTime>(true);
			this.SubsystemAudio = base.Project.FindSubsystem<SubsystemAudio>(true);
			this.SubsystemAmbientSounds = base.Project.FindSubsystem<SubsystemAmbientSounds>(true);
		}

		// Token: 0x06000DA5 RID: 3493 RVA: 0x00088370 File Offset: 0x00086570
		public void SpreadFluid()
		{
			for (int i = 0; i < 2; i++)
			{
				foreach (Point3 key in this.m_toUpdate.Keys)
				{
					int x = key.X;
					int y = key.Y;
					int z = key.Z;
					int cellValue = base.SubsystemTerrain.Terrain.GetCellValue(x, y, z);
					int contents = Terrain.ExtractContents(cellValue);
					int data = Terrain.ExtractData(cellValue);
					int level = FluidBlock.GetLevel(data);
					if (this.m_fluidBlock.IsTheSameFluid(contents))
					{
						int cellValue2 = base.SubsystemTerrain.Terrain.GetCellValue(x, y - 1, z);
						int contents2 = Terrain.ExtractContents(cellValue2);
						int data2 = Terrain.ExtractData(cellValue2);
						int level2 = FluidBlock.GetLevel(data2);
						int num = this.m_fluidBlock.MaxLevel + 1;
						int num2 = 0;
						for (int j = 0; j < 4; j++)
						{
							int cellValue3 = base.SubsystemTerrain.Terrain.GetCellValue(x + SubsystemFluidBlockBehavior.m_sideNeighbors[j].X, y, z + SubsystemFluidBlockBehavior.m_sideNeighbors[j].Y);
							int contents3 = Terrain.ExtractContents(cellValue3);
							if (this.m_fluidBlock.IsTheSameFluid(contents3))
							{
								int level3 = FluidBlock.GetLevel(Terrain.ExtractData(cellValue3));
								num = MathUtils.Min(num, level3);
								if (level3 == 0)
								{
									num2++;
								}
							}
						}
						if (level != 0 && level <= num)
						{
							int contents4 = Terrain.ExtractContents(base.SubsystemTerrain.Terrain.GetCellValue(x, y + 1, z));
							if (!this.m_fluidBlock.IsTheSameFluid(contents4))
							{
								if (num + 1 > this.m_fluidBlock.MaxLevel)
								{
									this.Set(x, y, z, 0);
									continue;
								}
								this.Set(x, y, z, Terrain.MakeBlockValue(contents, 0, FluidBlock.SetLevel(data, num + 1)));
								continue;
							}
						}
						if (this.m_generateSources && level != 0 && num2 >= 2)
						{
							this.Set(x, y, z, Terrain.MakeBlockValue(contents, 0, FluidBlock.SetLevel(data, 0)));
						}
						else if (this.m_fluidBlock.IsTheSameFluid(contents2))
						{
							if (level2 > 1)
							{
								this.Set(x, y - 1, z, Terrain.MakeBlockValue(contents2, 0, FluidBlock.SetLevel(data2, 1)));
							}
						}
						else if (!this.OnFluidInteract(cellValue2, x, y - 1, z, Terrain.MakeBlockValue(this.m_fluidBlock.BlockIndex, 0, FluidBlock.SetLevel(0, 1))) && level < this.m_fluidBlock.MaxLevel)
						{
							this.m_visited.Clear();
							int num3 = this.LevelAtNearestFall(x + 1, y, z, level + 1, this.m_visited);
							int num4 = this.LevelAtNearestFall(x - 1, y, z, level + 1, this.m_visited);
							int num5 = this.LevelAtNearestFall(x, y, z + 1, level + 1, this.m_visited);
							int num6 = this.LevelAtNearestFall(x, y, z - 1, level + 1, this.m_visited);
							int num7 = MathUtils.Min(num3, num4, num5, num6);
							if (num3 == num7)
							{
								this.FlowTo(x + 1, y, z, level + 1);
								this.FlowTo(x, y, z - 1, this.m_fluidBlock.MaxLevel);
								this.FlowTo(x, y, z + 1, this.m_fluidBlock.MaxLevel);
							}
							if (num4 == num7)
							{
								this.FlowTo(x - 1, y, z, level + 1);
								this.FlowTo(x, y, z - 1, this.m_fluidBlock.MaxLevel);
								this.FlowTo(x, y, z + 1, this.m_fluidBlock.MaxLevel);
							}
							if (num5 == num7)
							{
								this.FlowTo(x, y, z + 1, level + 1);
								this.FlowTo(x - 1, y, z, this.m_fluidBlock.MaxLevel);
								this.FlowTo(x + 1, y, z, this.m_fluidBlock.MaxLevel);
							}
							if (num6 == num7)
							{
								this.FlowTo(x, y, z - 1, level + 1);
								this.FlowTo(x - 1, y, z, this.m_fluidBlock.MaxLevel);
								this.FlowTo(x + 1, y, z, this.m_fluidBlock.MaxLevel);
							}
						}
					}
				}
				this.m_toUpdate.Clear();
				foreach (KeyValuePair<Point3, int> item in this.m_toSet)
				{
					int x2 = item.Key.X;
					int y2 = item.Key.Y;
					int z2 = item.Key.Z;
					int value = item.Value;
					int contents5 = Terrain.ExtractContents(item.Value);
					int cellContents = base.SubsystemTerrain.Terrain.GetCellContents(x2, y2, z2);
					FluidBlock fluidBlock = BlocksManager.FluidBlocks[cellContents];
					if (fluidBlock != null && !fluidBlock.IsTheSameFluid(contents5))
					{
						base.SubsystemTerrain.DestroyCell(0, x2, y2, z2, value, false, false, null);
					}
					else
					{
						base.SubsystemTerrain.ChangeCell(x2, y2, z2, value, true, null);
					}
				}
				this.m_toSet.Clear();
				base.SubsystemTerrain.ProcessModifiedCells();
			}
		}

		// Token: 0x06000DA6 RID: 3494 RVA: 0x000888E0 File Offset: 0x00086AE0
		public virtual bool OnFluidInteract(int interactValue, int x, int y, int z, int fluidValue)
		{
			if (!BlocksManager.Blocks[Terrain.ExtractContents(interactValue)].IsFluidBlocker)
			{
				base.SubsystemTerrain.DestroyCell(0, x, y, z, 0, false, false, null);
				this.Set(x, y, z, fluidValue);
				return true;
			}
			return false;
		}

		// Token: 0x06000DA7 RID: 3495 RVA: 0x00088924 File Offset: 0x00086B24
		public float? CalculateDistanceToFluid(Vector3 p, int radius, bool flowingFluidOnly)
		{
			float num = float.MaxValue;
			Terrain terrain = base.SubsystemTerrain.Terrain;
			int num2 = Terrain.ToCell(p.X) - radius;
			int num3 = Terrain.ToCell(p.X) + radius;
			int num4 = MathUtils.Clamp(Terrain.ToCell(p.Y) - radius, 0, 254);
			int num5 = MathUtils.Clamp(Terrain.ToCell(p.Y) + radius, 0, 254);
			int num6 = Terrain.ToCell(p.Z) - radius;
			int num7 = Terrain.ToCell(p.Z) + radius;
			for (int i = num6; i <= num7; i++)
			{
				for (int j = num2; j <= num3; j++)
				{
					TerrainChunk chunkAtCell = terrain.GetChunkAtCell(j, i);
					if (chunkAtCell != null)
					{
						int k = TerrainChunk.CalculateCellIndex(j & 15, num4, i & 15);
						int l = num4;
						while (l <= num5)
						{
							int cellValueFast = chunkAtCell.GetCellValueFast(k);
							int contents = Terrain.ExtractContents(cellValueFast);
							if (this.m_fluidBlock.IsTheSameFluid(contents))
							{
								if (flowingFluidOnly)
								{
									if (FluidBlock.GetLevel(Terrain.ExtractData(cellValueFast)) == 0)
									{
										goto IL_169;
									}
									int contents2 = Terrain.ExtractContents(chunkAtCell.GetCellValueFast(k + 1));
									if (this.m_fluidBlock.IsTheSameFluid(contents2))
									{
										goto IL_169;
									}
								}
								float num8 = p.X - ((float)j + 0.5f);
								float num9 = p.Y - ((float)l + 1f);
								float num10 = p.Z - ((float)i + 0.5f);
								float num11 = num8 * num8 + num9 * num9 + num10 * num10;
								if (num11 < num)
								{
									num = num11;
								}
							}
							IL_169:
							l++;
							k++;
						}
					}
				}
			}
			if (num == 3.4028235E+38f)
			{
				return null;
			}
			return new float?(MathUtils.Sqrt(num));
		}

		// Token: 0x06000DA8 RID: 3496 RVA: 0x00088AEC File Offset: 0x00086CEC
		public void Set(int x, int y, int z, int value)
		{
			Point3 key = new Point3(x, y, z);
			if (!this.m_toSet.ContainsKey(key))
			{
				this.m_toSet[key] = value;
			}
		}

		// Token: 0x06000DA9 RID: 3497 RVA: 0x00088B20 File Offset: 0x00086D20
		public void FlowTo(int x, int y, int z, int level)
		{
			if (level > this.m_fluidBlock.MaxLevel)
			{
				return;
			}
			int cellValue = base.SubsystemTerrain.Terrain.GetCellValue(x, y, z);
			int contents = Terrain.ExtractContents(cellValue);
			int data = Terrain.ExtractData(cellValue);
			if (this.m_fluidBlock.IsTheSameFluid(contents))
			{
				int level2 = FluidBlock.GetLevel(data);
				if (level < level2)
				{
					this.Set(x, y, z, Terrain.MakeBlockValue(contents, 0, FluidBlock.SetLevel(data, level)));
					return;
				}
			}
			else
			{
				this.OnFluidInteract(cellValue, x, y, z, Terrain.MakeBlockValue(this.m_fluidBlock.BlockIndex, 0, FluidBlock.SetLevel(0, level)));
			}
		}

		// Token: 0x06000DAA RID: 3498 RVA: 0x00088BB8 File Offset: 0x00086DB8
		public int LevelAtNearestFall(int x, int y, int z, int level, Dictionary<Point3, int> levels)
		{
			if (level > this.m_fluidBlock.MaxLevel)
			{
				return int.MaxValue;
			}
			int value;
			if (!levels.TryGetValue(new Point3(x, y, z), out value))
			{
				value = int.MaxValue;
			}
			if (level >= value)
			{
				return int.MaxValue;
			}
			levels[new Point3(x, y, z)] = level;
			int cellValue = base.SubsystemTerrain.Terrain.GetCellValue(x, y, z);
			int num = Terrain.ExtractContents(cellValue);
			if (this.m_fluidBlock.IsTheSameFluid(num))
			{
				if (FluidBlock.GetLevel(Terrain.ExtractData(cellValue)) < level)
				{
					return int.MaxValue;
				}
			}
			else if (BlocksManager.Blocks[num].IsFluidBlocker)
			{
				return int.MaxValue;
			}
			int num2 = Terrain.ExtractContents(base.SubsystemTerrain.Terrain.GetCellValue(x, y - 1, z));
			Block block = BlocksManager.Blocks[num2];
			if (this.m_fluidBlock.IsTheSameFluid(num2) || !block.IsFluidBlocker)
			{
				return level;
			}
			int x2 = this.LevelAtNearestFall(x - 1, y, z, level + 1, levels);
			int x3 = this.LevelAtNearestFall(x + 1, y, z, level + 1, levels);
			int x4 = this.LevelAtNearestFall(x, y, z - 1, level + 1, levels);
			int x5 = this.LevelAtNearestFall(x, y, z + 1, level + 1, levels);
			return MathUtils.Min(x2, x3, x4, x5);
		}

		// Token: 0x0400081C RID: 2076
		public static Point2[] m_sideNeighbors = new Point2[]
		{
			new Point2(-1, 0),
			new Point2(1, 0),
			new Point2(0, -1),
			new Point2(0, 1)
		};

		// Token: 0x0400081D RID: 2077
		public FluidBlock m_fluidBlock;

		// Token: 0x0400081E RID: 2078
		public Dictionary<Point3, bool> m_toUpdate = new Dictionary<Point3, bool>();

		// Token: 0x0400081F RID: 2079
		public Dictionary<Point3, int> m_toSet = new Dictionary<Point3, int>();

		// Token: 0x04000820 RID: 2080
		public Dictionary<Point3, int> m_visited = new Dictionary<Point3, int>();

		// Token: 0x04000821 RID: 2081
		public Dictionary<Point3, Vector2> m_fluidRandomFlowDirections = new Dictionary<Point3, Vector2>();

		// Token: 0x04000822 RID: 2082
		public bool m_generateSources;
	}
}
