using System;
using Engine;

namespace Game
{
	// Token: 0x02000366 RID: 870
	public class TerrainContentsGeneratorFlat : ITerrainContentsGenerator
	{
		// Token: 0x17000400 RID: 1024
		// (get) Token: 0x06001D5A RID: 7514 RVA: 0x0010D4E6 File Offset: 0x0010B6E6
		public int OceanLevel
		{
			get
			{
				return this.m_worldSettings.TerrainLevel + this.m_worldSettings.SeaLevelOffset;
			}
		}

		// Token: 0x06001D5B RID: 7515 RVA: 0x0010D500 File Offset: 0x0010B700
		public TerrainContentsGeneratorFlat(SubsystemTerrain subsystemTerrain)
		{
			this.m_subsystemTerrain = subsystemTerrain;
			SubsystemGameInfo subsystemGameInfo = subsystemTerrain.Project.FindSubsystem<SubsystemGameInfo>(true);
			this.m_worldSettings = subsystemGameInfo.WorldSettings;
			this.m_oceanCorner = ((string.CompareOrdinal(subsystemGameInfo.WorldSettings.OriginalSerializationVersion, "2.1") < 0) ? (this.m_oceanCorner = new Vector2(2001f, 2001f)) : (this.m_oceanCorner = new Vector2(-199f, -199f)));
			this.m_islandSize = ((this.m_worldSettings.TerrainGenerationMode == TerrainGenerationMode.FlatIsland) ? new Vector2?(this.m_worldSettings.IslandSize) : null);
			this.m_shoreRoughnessAmplitude.X = MathUtils.Pow(this.m_worldSettings.ShoreRoughness, 2f) * ((this.m_islandSize != null) ? MathUtils.Min(4f * this.m_islandSize.Value.X, 400f) : 400f);
			this.m_shoreRoughnessAmplitude.Y = MathUtils.Pow(this.m_worldSettings.ShoreRoughness, 2f) * ((this.m_islandSize != null) ? MathUtils.Min(4f * this.m_islandSize.Value.Y, 400f) : 400f);
			this.m_shoreRoughnessFrequency = MathUtils.Lerp(0.5f, 1f, this.m_worldSettings.ShoreRoughness) * new Vector2(1f) / this.m_shoreRoughnessAmplitude;
			this.m_shoreRoughnessOctaves.X = (float)((int)MathUtils.Clamp(MathUtils.Log(1f / this.m_shoreRoughnessFrequency.X) / MathUtils.Log(2f) - 1f, 1f, 7f));
			this.m_shoreRoughnessOctaves.Y = (float)((int)MathUtils.Clamp(MathUtils.Log(1f / this.m_shoreRoughnessFrequency.Y) / MathUtils.Log(2f) - 1f, 1f, 7f));
			Game.Random random = new Game.Random(subsystemGameInfo.WorldSeed);
			this.m_shoreRoughnessOffset[0] = random.Float(-2000f, 2000f);
			this.m_shoreRoughnessOffset[1] = random.Float(-2000f, 2000f);
			this.m_shoreRoughnessOffset[2] = random.Float(-2000f, 2000f);
			this.m_shoreRoughnessOffset[3] = random.Float(-2000f, 2000f);
		}

		// Token: 0x06001D5C RID: 7516 RVA: 0x0010D794 File Offset: 0x0010B994
		public Vector3 FindCoarseSpawnPosition()
		{
			for (int i = -400; i <= 400; i += 10)
			{
				for (int j = -400; j <= 400; j += 10)
				{
					Vector2 vector = this.m_oceanCorner + new Vector2((float)i, (float)j);
					float num = this.CalculateOceanShoreDistance(vector.X, vector.Y);
					if (num >= 1f && num <= 20f)
					{
						return new Vector3(vector.X, this.CalculateHeight(vector.X, vector.Y), vector.Y);
					}
				}
			}
			return new Vector3(this.m_oceanCorner.X, this.CalculateHeight(this.m_oceanCorner.X, this.m_oceanCorner.Y), this.m_oceanCorner.Y);
		}

		// Token: 0x06001D5D RID: 7517 RVA: 0x0010D860 File Offset: 0x0010BA60
		public void GenerateChunkContentsPass1(TerrainChunk chunk)
		{
			if (this.m_worldSettings.TerrainGenerationMode == TerrainGenerationMode.Nihility)
			{
				for (int i = 0; i < 16; i++)
				{
					for (int j = 0; j < 16; j++)
					{
						int num = i + chunk.Origin.X;
						int num2 = j + chunk.Origin.Y;
						chunk.SetTemperatureFast(i, j, this.CalculateTemperature((float)num, (float)num2));
						chunk.SetHumidityFast(i, j, this.CalculateHumidity((float)num, (float)num2));
					}
				}
				return;
			}
			for (int k = 0; k < 16; k++)
			{
				for (int l = 0; l < 16; l++)
				{
					int num3 = k + chunk.Origin.X;
					int num4 = l + chunk.Origin.Y;
					chunk.SetTemperatureFast(k, l, this.CalculateTemperature((float)num3, (float)num4));
					chunk.SetHumidityFast(k, l, this.CalculateHumidity((float)num3, (float)num4));
					bool flag = this.CalculateOceanShoreDistance((float)num3, (float)num4) >= 0f;
					int num5 = TerrainChunk.CalculateCellIndex(k, 0, l);
					for (int m = 0; m < 256; m++)
					{
						int value = Terrain.MakeBlockValue(0);
						if (flag)
						{
							if (m < 2)
							{
								value = Terrain.MakeBlockValue(1);
							}
							else if (m < this.m_worldSettings.TerrainLevel)
							{
								value = Terrain.MakeBlockValue((this.m_worldSettings.TerrainBlockIndex == 8) ? 2 : this.m_worldSettings.TerrainBlockIndex);
							}
							else if (m == this.m_worldSettings.TerrainLevel)
							{
								value = Terrain.MakeBlockValue(this.m_worldSettings.TerrainBlockIndex);
							}
							else if (m <= this.OceanLevel)
							{
								value = Terrain.MakeBlockValue(this.m_worldSettings.TerrainOceanBlockIndex);
							}
						}
						else if (m < 2)
						{
							value = Terrain.MakeBlockValue(1);
						}
						else if (m <= this.OceanLevel)
						{
							value = Terrain.MakeBlockValue(this.m_worldSettings.TerrainOceanBlockIndex);
						}
						chunk.SetCellValueFast(num5 + m, value);
					}
				}
			}
		}

		// Token: 0x06001D5E RID: 7518 RVA: 0x0010DA5C File Offset: 0x0010BC5C
		public void GenerateChunkContentsPass2(TerrainChunk chunk)
		{
			if (this.m_worldSettings.TerrainGenerationMode == TerrainGenerationMode.Nihility)
			{
				return;
			}
			this.UpdateFluidIsTop(chunk);
		}

		// Token: 0x06001D5F RID: 7519 RVA: 0x0010DA74 File Offset: 0x0010BC74
		public void GenerateChunkContentsPass3(TerrainChunk chunk)
		{
		}

		// Token: 0x06001D60 RID: 7520 RVA: 0x0010DA76 File Offset: 0x0010BC76
		public void GenerateChunkContentsPass4(TerrainChunk chunk)
		{
		}

		// Token: 0x06001D61 RID: 7521 RVA: 0x0010DA78 File Offset: 0x0010BC78
		public float CalculateOceanShoreDistance(float x, float z)
		{
			float x2 = 0f;
			float x3 = 0f;
			float y = 0f;
			float y2 = 0f;
			if (this.m_shoreRoughnessAmplitude.X > 0f)
			{
				x2 = this.m_shoreRoughnessAmplitude.X * SimplexNoise.OctavedNoise(z + this.m_shoreRoughnessOffset[0], this.m_shoreRoughnessFrequency.X, (int)this.m_shoreRoughnessOctaves.X, 2f, 0.6f, false);
				x3 = this.m_shoreRoughnessAmplitude.X * SimplexNoise.OctavedNoise(z + this.m_shoreRoughnessOffset[1], this.m_shoreRoughnessFrequency.X, (int)this.m_shoreRoughnessOctaves.X, 2f, 0.6f, false);
			}
			if (this.m_shoreRoughnessAmplitude.Y > 0f)
			{
				y = this.m_shoreRoughnessAmplitude.Y * SimplexNoise.OctavedNoise(x + this.m_shoreRoughnessOffset[2], this.m_shoreRoughnessFrequency.Y, (int)this.m_shoreRoughnessOctaves.Y, 2f, 0.6f, false);
				y2 = this.m_shoreRoughnessAmplitude.Y * SimplexNoise.OctavedNoise(x + this.m_shoreRoughnessOffset[3], this.m_shoreRoughnessFrequency.Y, (int)this.m_shoreRoughnessOctaves.Y, 2f, 0.6f, false);
			}
			Vector2 vector = this.m_oceanCorner + new Vector2(x2, y);
			Vector2 vector2 = this.m_oceanCorner + ((this.m_islandSize != null) ? this.m_islandSize.Value : new Vector2(float.MaxValue)) + new Vector2(x3, y2);
			return MathUtils.Min(x - vector.X, vector2.X - x, z - vector.Y, vector2.Y - z);
		}

		// Token: 0x06001D62 RID: 7522 RVA: 0x0010DC33 File Offset: 0x0010BE33
		public float CalculateHeight(float x, float z)
		{
			return (float)this.m_worldSettings.TerrainLevel;
		}

		// Token: 0x06001D63 RID: 7523 RVA: 0x0010DC41 File Offset: 0x0010BE41
		public int CalculateTemperature(float x, float z)
		{
			return MathUtils.Clamp(12 + (int)this.m_worldSettings.TemperatureOffset, 0, 15);
		}

		// Token: 0x06001D64 RID: 7524 RVA: 0x0010DC5A File Offset: 0x0010BE5A
		public int CalculateHumidity(float x, float z)
		{
			return MathUtils.Clamp(12 + (int)this.m_worldSettings.HumidityOffset, 0, 15);
		}

		// Token: 0x06001D65 RID: 7525 RVA: 0x0010DC73 File Offset: 0x0010BE73
		public float CalculateMountainRangeFactor(float x, float z)
		{
			return 0f;
		}

		// Token: 0x06001D66 RID: 7526 RVA: 0x0010DC7C File Offset: 0x0010BE7C
		public void UpdateFluidIsTop(TerrainChunk chunk)
		{
			Terrain terrain = this.m_subsystemTerrain.Terrain;
			for (int i = 0; i < 16; i++)
			{
				for (int j = 0; j < 16; j++)
				{
					int num = TerrainChunk.CalculateCellIndex(i, 255, j);
					int num2 = 0;
					int num3 = 255;
					while (num3 >= 0)
					{
						int cellValueFast = chunk.GetCellValueFast(num);
						int num4 = Terrain.ExtractContents(cellValueFast);
						if (num4 != 0 && num4 != num2 && BlocksManager.Blocks[num4] is FluidBlock)
						{
							int data = Terrain.ExtractData(cellValueFast);
							chunk.SetCellValueFast(num, Terrain.MakeBlockValue(num4, 0, FluidBlock.SetIsTop(data, true)));
						}
						num2 = num4;
						num3--;
						num--;
					}
				}
			}
		}

		// Token: 0x040014A7 RID: 5287
		public SubsystemTerrain m_subsystemTerrain;

		// Token: 0x040014A8 RID: 5288
		public WorldSettings m_worldSettings;

		// Token: 0x040014A9 RID: 5289
		public Vector2 m_oceanCorner;

		// Token: 0x040014AA RID: 5290
		public Vector2? m_islandSize;

		// Token: 0x040014AB RID: 5291
		public Vector2 m_shoreRoughnessFrequency;

		// Token: 0x040014AC RID: 5292
		public Vector2 m_shoreRoughnessAmplitude;

		// Token: 0x040014AD RID: 5293
		public Vector2 m_shoreRoughnessOctaves;

		// Token: 0x040014AE RID: 5294
		public float[] m_shoreRoughnessOffset = new float[4];
	}
}
