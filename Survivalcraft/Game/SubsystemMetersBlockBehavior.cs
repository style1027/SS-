using System;
using System.Collections.Generic;
using Engine;
using TemplatesDatabase;

namespace Game
{
	// Token: 0x020001E4 RID: 484
	public class SubsystemMetersBlockBehavior : SubsystemBlockBehavior, IUpdateable
	{
		// Token: 0x170000BF RID: 191
		// (get) Token: 0x06000E40 RID: 3648 RVA: 0x0008CDD0 File Offset: 0x0008AFD0
		public override int[] HandledBlocks
		{
			get
			{
				return new int[]
				{
					120,
					121
				};
			}
		}

		// Token: 0x170000C0 RID: 192
		// (get) Token: 0x06000E41 RID: 3649 RVA: 0x0008CDE2 File Offset: 0x0008AFE2
		public UpdateOrder UpdateOrder
		{
			get
			{
				return UpdateOrder.Default;
			}
		}

		// Token: 0x06000E42 RID: 3650 RVA: 0x0008CDE8 File Offset: 0x0008AFE8
		public override void OnNeighborBlockChanged(int x, int y, int z, int neighborX, int neighborY, int neighborZ)
		{
			Point3 point = CellFace.FaceToPoint3(Terrain.ExtractData(base.SubsystemTerrain.Terrain.GetCellValue(x, y, z)));
			int cellContents = base.SubsystemTerrain.Terrain.GetCellContents(x - point.X, y - point.Y, z - point.Z);
			if (BlocksManager.Blocks[cellContents].IsTransparent)
			{
				base.SubsystemTerrain.DestroyCell(0, x, y, z, 0, false, false, null);
			}
		}

		// Token: 0x06000E43 RID: 3651 RVA: 0x0008CE5D File Offset: 0x0008B05D
		public override void OnBlockAdded(int value, int oldValue, int x, int y, int z)
		{
			this.AddMeter(value, x, y, z);
		}

		// Token: 0x06000E44 RID: 3652 RVA: 0x0008CE6B File Offset: 0x0008B06B
		public override void OnBlockRemoved(int value, int oldValue, int x, int y, int z)
		{
			this.RemoveMeter(oldValue, x, y, z);
		}

		// Token: 0x06000E45 RID: 3653 RVA: 0x0008CE79 File Offset: 0x0008B079
		public override void OnBlockModified(int value, int oldValue, int x, int y, int z)
		{
			this.RemoveMeter(oldValue, x, y, z);
			this.AddMeter(value, x, y, z);
		}

		// Token: 0x06000E46 RID: 3654 RVA: 0x0008CE93 File Offset: 0x0008B093
		public override void OnBlockGenerated(int value, int x, int y, int z, bool isLoaded)
		{
			this.AddMeter(value, x, y, z);
		}

		// Token: 0x06000E47 RID: 3655 RVA: 0x0008CEA0 File Offset: 0x0008B0A0
		public override void OnChunkDiscarding(TerrainChunk chunk)
		{
			List<Point3> list = new List<Point3>();
			foreach (Point3 key in this.m_thermometersByPoint.Keys)
			{
				if (key.X >= chunk.Origin.X && key.X < chunk.Origin.X + 16 && key.Z >= chunk.Origin.Y && key.Z < chunk.Origin.Y + 16)
				{
					list.Add(key);
				}
			}
			foreach (Point3 item in list)
			{
				this.m_thermometersByPoint.Remove(item);
			}
		}

		// Token: 0x06000E48 RID: 3656 RVA: 0x0008CF98 File Offset: 0x0008B198
		public override void Load(ValuesDictionary valuesDictionary)
		{
			base.Load(valuesDictionary);
			this.m_subsystemTime = base.Project.FindSubsystem<SubsystemTime>(true);
			this.m_subsystemWeather = base.Project.FindSubsystem<SubsystemWeather>(true);
			this.m_subsystemSky = base.Project.FindSubsystem<SubsystemSky>(true);
		}

		// Token: 0x06000E49 RID: 3657 RVA: 0x0008CFD8 File Offset: 0x0008B1D8
		public void Update(float dt)
		{
			if (this.m_thermometersToSimulateIndex < this.m_thermometersToSimulate.Count)
			{
				double period = MathUtils.Max(5.0 / (double)this.m_thermometersToSimulate.Count, 1.0);
				if (this.m_subsystemTime.PeriodicGameTimeEvent(period, 0.0))
				{
					Point3 point = this.m_thermometersToSimulate.Array[this.m_thermometersToSimulateIndex];
					this.SimulateThermometer(point.X, point.Y, point.Z, true);
					this.m_thermometersToSimulateIndex++;
					return;
				}
			}
			else if (this.m_thermometersByPoint.Count > 0)
			{
				this.m_thermometersToSimulateIndex = 0;
				this.m_thermometersToSimulate.Clear();
				this.m_thermometersToSimulate.AddRange(this.m_thermometersByPoint.Keys);
			}
		}

		// Token: 0x06000E4A RID: 3658 RVA: 0x0008D0AC File Offset: 0x0008B2AC
		public int GetThermometerReading(int x, int y, int z)
		{
			int value;
			this.m_thermometersByPoint.TryGetValue(new Point3(x, y, z), out value);
			return value;
		}

		// Token: 0x06000E4B RID: 3659 RVA: 0x0008D0D0 File Offset: 0x0008B2D0
		public void CalculateTemperature(int x, int y, int z, float meterTemperature, float meterInsulation, out float temperature, out float temperatureFlux)
		{
			this.m_toVisit.Clear();
			for (int i = 0; i < this.m_visited.Length; i++)
			{
				this.m_visited[i] = 0;
			}
			float num = 0f;
			float num2 = 0f;
			float num3 = 0f;
			float num4 = 0f;
			float num5 = 0f;
			float num6 = 0f;
			this.m_toVisit.Add(133152);
			for (int j = 0; j < this.m_toVisit.Count; j++)
			{
				int num7 = this.m_toVisit.Array[j];
				if ((this.m_visited[num7 / 32] & 1 << num7) == 0)
				{
					this.m_visited[num7 / 32] |= 1 << num7;
					int num8 = (num7 & 63) - 32;
					int num9 = (num7 >> 6 & 63) - 32;
					int num10 = (num7 >> 12 & 63) - 32;
					int num11 = num8 + x;
					int num12 = num9 + y;
					int num13 = num10 + z;
					Terrain terrain = base.SubsystemTerrain.Terrain;
					TerrainChunk chunkAtCell = terrain.GetChunkAtCell(num11, num13);
					if (chunkAtCell != null && num12 >= 0 && num12 < 512)
					{
						int x2 = num11 & 15;
						int y2 = num12;
						int z2 = num13 & 15;
						int cellValueFast = chunkAtCell.GetCellValueFast(x2, y2, z2);
						int num14 = Terrain.ExtractContents(cellValueFast);
						Block block = BlocksManager.Blocks[num14];
						float heat = SubsystemMetersBlockBehavior.GetHeat(cellValueFast);
						if (heat > 0f)
						{
							int num15 = MathUtils.Abs(num8) + MathUtils.Abs(num9) + MathUtils.Abs(num10);
							int num16 = (num15 <= 0) ? 1 : (4 * num15 * num15 + 2);
							float num17 = 1f / (float)num16;
							num5 += num17 * 36f * heat;
							num6 += num17;
						}
						else if (block.IsHeatBlocker(cellValueFast))
						{
							int num18 = MathUtils.Abs(num8) + MathUtils.Abs(num9) + MathUtils.Abs(num10);
							int num19 = (num18 <= 0) ? 1 : (4 * num18 * num18 + 2);
							float num20 = 1f / (float)num19;
							float num21 = (float)terrain.SeasonTemperature;
							float num22 = (float)SubsystemWeather.GetTemperatureAdjustmentAtHeight(y2);
							float num23 = (block is WaterBlock) ? (MathUtils.Max((float)chunkAtCell.GetTemperatureFast(x2, z2) + num21 - 6f, 0f) + num22) : ((!(block is IceBlock)) ? ((float)chunkAtCell.GetTemperatureFast(x2, z2) + num21 + num22) : (0f + num21 + num22));
							num += num20 * num23;
							num2 += num20;
						}
						else if (y >= chunkAtCell.GetTopHeightFast(x2, z2))
						{
							int num24 = MathUtils.Abs(num8) + MathUtils.Abs(num9) + MathUtils.Abs(num10);
							int num25 = (num24 <= 0) ? 1 : (4 * num24 * num24 + 2);
							float num26 = 1f / (float)num25;
							PrecipitationShaftInfo precipitationShaftInfo = this.m_subsystemWeather.GetPrecipitationShaftInfo(x, z);
							float num27 = (float)terrain.SeasonTemperature;
							float num28 = (y >= precipitationShaftInfo.YLimit) ? MathUtils.Lerp(0f, -2f, precipitationShaftInfo.Intensity) : 0f;
							float num29 = MathUtils.Lerp(-6f, 0f, this.m_subsystemSky.SkyLightIntensity);
							float num30 = (float)SubsystemWeather.GetTemperatureAdjustmentAtHeight(y2);
							num3 += num26 * ((float)chunkAtCell.GetTemperatureFast(x2, z2) + num27 + num28 + num29 + num30);
							num4 += num26;
						}
						else if (this.m_toVisit.Count < 4090)
						{
							if (num8 > -30)
							{
								this.m_toVisit.Add(num7 - 1);
							}
							if (num8 < 30)
							{
								this.m_toVisit.Add(num7 + 1);
							}
							if (num9 > -30)
							{
								this.m_toVisit.Add(num7 - 64);
							}
							if (num9 < 30)
							{
								this.m_toVisit.Add(num7 + 64);
							}
							if (num10 > -30)
							{
								this.m_toVisit.Add(num7 - 4096);
							}
							if (num10 < 30)
							{
								this.m_toVisit.Add(num7 + 4096);
							}
						}
					}
				}
			}
			float num31 = 0f;
			for (int k = -7; k <= 7; k++)
			{
				for (int l = -7; l <= 7; l++)
				{
					TerrainChunk chunkAtCell2 = base.SubsystemTerrain.Terrain.GetChunkAtCell(x + k, z + l);
					if (chunkAtCell2 != null && chunkAtCell2.State >= TerrainChunkState.InvalidVertices1)
					{
						for (int m = -7; m <= 7; m++)
						{
							int num32 = k * k + m * m + l * l;
							if (num32 <= 49 && num32 > 0)
							{
								int x3 = x + k & 15;
								int num33 = y + m;
								int z3 = z + l & 15;
								if (num33 >= 0 && num33 < 512)
								{
									float heat2 = SubsystemMetersBlockBehavior.GetHeat(chunkAtCell2.GetCellValueFast(x3, num33, z3));
									if (heat2 > 0f)
									{
										if (base.SubsystemTerrain.Raycast(new Vector3((float)x, (float)y, (float)z) + new Vector3(0.5f, 0.75f, 0.5f), new Vector3((float)(x + k), (float)(y + m), (float)(z + l)) + new Vector3(0.5f, 0.75f, 0.5f), false, true, delegate(int raycastValue, float d)
										{
											Block block2 = BlocksManager.Blocks[Terrain.ExtractContents(raycastValue)];
											return block2.IsCollidable && !block2.IsTransparent;
										}) == null)
										{
											num31 += heat2 * 3f / (float)(num32 + 2);
										}
									}
								}
							}
						}
					}
				}
			}
			float num34 = 0f;
			float num35 = 0f;
			if (num31 > 0f)
			{
				float num36 = 3f * num31;
				num34 += 35f * num36;
				num35 += num36;
			}
			if (num2 > 0f)
			{
				float num37 = 1f;
				num34 += num / num2 * num37;
				num35 += num37;
			}
			if (num4 > 0f)
			{
				float num38 = 4f * MathUtils.Pow(num4, 0.25f);
				num34 += num3 / num4 * num38;
				num35 += num38;
			}
			if (num6 > 0f)
			{
				float num39 = 1.5f * MathUtils.Pow(num6, 0.25f);
				num34 += num5 / num6 * num39;
				num35 += num39;
			}
			if (meterInsulation > 0f)
			{
				num34 += meterTemperature * meterInsulation;
				num35 += meterInsulation;
			}
			temperature = ((num35 > 0f) ? (num34 / num35) : meterTemperature);
			temperatureFlux = num35 - meterInsulation;
		}

		// Token: 0x06000E4C RID: 3660 RVA: 0x0008D750 File Offset: 0x0008B950
		public static float GetHeat(int value)
		{
			int num = Terrain.ExtractContents(value);
			return BlocksManager.Blocks[num].GetHeat(value);
		}

		// Token: 0x06000E4D RID: 3661 RVA: 0x0008D774 File Offset: 0x0008B974
		public void SimulateThermometer(int x, int y, int z, bool invalidateTerrainOnChange)
		{
			Point3 key = new Point3(x, y, z);
			if (!this.m_thermometersByPoint.ContainsKey(key))
			{
				return;
			}
			int num = this.m_thermometersByPoint[key];
			float temperature;
			float num3;
			this.CalculateTemperature(x, y, z, 0f, 0f, out temperature, out num3);
			int num2 = MathUtils.Clamp((int)MathUtils.Round(temperature), 0, 15);
			if (num2 == num)
			{
				return;
			}
			this.m_thermometersByPoint[new Point3(x, y, z)] = num2;
			if (invalidateTerrainOnChange)
			{
				TerrainChunk chunkAtCell = base.SubsystemTerrain.Terrain.GetChunkAtCell(x, z);
				if (chunkAtCell != null)
				{
					base.SubsystemTerrain.TerrainUpdater.DowngradeChunkNeighborhoodState(chunkAtCell.Coords, 0, TerrainChunkState.InvalidVertices1, true);
				}
			}
		}

		// Token: 0x06000E4E RID: 3662 RVA: 0x0008D81D File Offset: 0x0008BA1D
		public void AddMeter(int value, int x, int y, int z)
		{
			if (Terrain.ExtractContents(value) == 120)
			{
				this.m_thermometersByPoint.Add(new Point3(x, y, z), 0);
				this.SimulateThermometer(x, y, z, false);
			}
		}

		// Token: 0x06000E4F RID: 3663 RVA: 0x0008D849 File Offset: 0x0008BA49
		public void RemoveMeter(int value, int x, int y, int z)
		{
			this.m_thermometersByPoint.Remove(new Point3(x, y, z));
		}

		// Token: 0x0400085C RID: 2140
		public SubsystemTime m_subsystemTime;

		// Token: 0x0400085D RID: 2141
		public SubsystemWeather m_subsystemWeather;

		// Token: 0x0400085E RID: 2142
		public SubsystemSky m_subsystemSky;

		// Token: 0x0400085F RID: 2143
		public Dictionary<Point3, int> m_thermometersByPoint = new Dictionary<Point3, int>();

		// Token: 0x04000860 RID: 2144
		public DynamicArray<Point3> m_thermometersToSimulate = new DynamicArray<Point3>();

		// Token: 0x04000861 RID: 2145
		public int m_thermometersToSimulateIndex;

		// Token: 0x04000862 RID: 2146
		public const int m_diameterBits = 6;

		// Token: 0x04000863 RID: 2147
		public const int m_diameter = 64;

		// Token: 0x04000864 RID: 2148
		public const int m_diameterMask = 63;

		// Token: 0x04000865 RID: 2149
		public const int m_radius = 32;

		// Token: 0x04000866 RID: 2150
		public DynamicArray<int> m_toVisit = new DynamicArray<int>();

		// Token: 0x04000867 RID: 2151
		public int[] m_visited = new int[8192];
	}
}
