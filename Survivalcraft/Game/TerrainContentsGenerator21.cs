using System;
using System.Collections.Generic;
using System.Diagnostics;
using Engine;

namespace Game
{
	// Token: 0x02000364 RID: 868
	public class TerrainContentsGenerator21 : ITerrainContentsGenerator
	{
		// Token: 0x170003FE RID: 1022
		// (get) Token: 0x06001D0F RID: 7439 RVA: 0x0010215A File Offset: 0x0010035A
		public int OceanLevel
		{
			get
			{
				return 64 + this.m_worldSettings.SeaLevelOffset;
			}
		}

		// Token: 0x06001D10 RID: 7440 RVA: 0x0010216C File Offset: 0x0010036C
		static TerrainContentsGenerator21()
		{
			TerrainContentsGenerator21.CreateBrushes();
		}

		// Token: 0x06001D11 RID: 7441 RVA: 0x00102228 File Offset: 0x00100428
		public TerrainContentsGenerator21(SubsystemTerrain subsystemTerrain)
		{
			this.m_subsystemTerrain = subsystemTerrain;
			this.m_subsystemBottomSuckerBlockBehavior = subsystemTerrain.Project.FindSubsystem<SubsystemBottomSuckerBlockBehavior>(true);
			SubsystemGameInfo subsystemGameInfo = subsystemTerrain.Project.FindSubsystem<SubsystemGameInfo>(true);
			this.m_worldSettings = subsystemGameInfo.WorldSettings;
			this.m_seed = subsystemGameInfo.WorldSeed;
			this.m_islandSize = ((this.m_worldSettings.TerrainGenerationMode == TerrainGenerationMode.Island) ? new Vector2?(this.m_worldSettings.IslandSize) : null);
			TerrainContentsGenerator21.OldRandom oldRandom = new TerrainContentsGenerator21.OldRandom(100 + this.m_seed);
			TerrainContentsGenerator21.Random random = new TerrainContentsGenerator21.Random(this.m_seed);
			if (string.IsNullOrEmpty(subsystemGameInfo.WorldSettings.OriginalSerializationVersion))
			{
				this.m_oceanCorner = new Vector2(oldRandom.UniformFloat(2000f, 4000f), oldRandom.UniformFloat(2000f, 4000f));
				this.m_temperatureOffset = new Vector2(1000f, 1000f);
				this.m_humidityOffset = new Vector2(0f, 0f);
				this.m_mountainsOffset = new Vector2(0f, 0f);
				this.m_riversOffset = new Vector2(0f, 0f);
				this.TGNewBiomeNoise = false;
				this.TGBiomeScaling = 1f;
				this.TGShoreFluctuations = 100f;
				this.TGShoreFluctuationsScaling = 1f;
				this.TGOceanSlope = 0.015f;
				this.TGOceanSlopeVariation = 0f;
				this.TGIslandsFrequency = 0.017f;
				this.TGDensityBias = 57f;
				this.TGHeightBias = 1f;
				this.TGRiversStrength = 0f;
				this.TGMountainsStrength = 56f;
				this.TGMountainsPeriod = 0.0014f;
				this.TGMountainsPercentage = 0.15f;
				this.TGHillsStrength = 13f;
				this.TGTurbulenceStrength = 13f;
				this.TGTurbulenceTopOffset = 3f;
				this.TGTurbulencePower = 0.5f;
				TerrainContentsGenerator21.TGSurfaceMultiplier = 1f;
				this.TGWater = true;
				this.TGExtras = true;
				this.TGCavesAndPockets = true;
				return;
			}
			if (string.CompareOrdinal(subsystemGameInfo.WorldSettings.OriginalSerializationVersion, "2.1") < 0)
			{
				this.m_oceanCorner = new Vector2(oldRandom.UniformFloat(2000f, 4000f), oldRandom.UniformFloat(2000f, 4000f));
				this.m_temperatureOffset = new Vector2(1000f, 1000f);
				this.m_humidityOffset = new Vector2(0f, 0f);
				this.m_mountainsOffset = new Vector2(0f, 0f);
				this.m_riversOffset = new Vector2(0f, 0f);
				this.TGNewBiomeNoise = false;
				this.TGBiomeScaling = 1f;
				this.TGShoreFluctuations = 100f;
				this.TGShoreFluctuationsScaling = 1f;
				this.TGOceanSlope = 0.015f;
				this.TGOceanSlopeVariation = 0f;
				this.TGIslandsFrequency = 0.017f;
				this.TGDensityBias = 57f;
				this.TGHeightBias = 1f;
				this.TGRiversStrength = 0f;
				this.TGMountainsStrength = 50f;
				this.TGMountainsPeriod = 0.0014f;
				this.TGMountainsPercentage = 0.15f;
				this.TGHillsStrength = 10f;
				this.TGTurbulenceStrength = 24f;
				this.TGTurbulenceTopOffset = 0f;
				this.TGTurbulencePower = 0.3f;
				TerrainContentsGenerator21.TGSurfaceMultiplier = 1f;
				this.TGWater = true;
				this.TGExtras = true;
				this.TGCavesAndPockets = true;
				return;
			}
			float num = (this.m_islandSize != null) ? MathUtils.Min(this.m_islandSize.Value.X, this.m_islandSize.Value.Y) : float.MaxValue;
			this.m_oceanCorner = new Vector2(random.UniformFloat(-100f, -100f), random.UniformFloat(-100f, -100f));
			this.m_temperatureOffset = new Vector2(random.UniformFloat(-2000f, 2000f), random.UniformFloat(-2000f, 2000f));
			this.m_humidityOffset = new Vector2(random.UniformFloat(-2000f, 2000f), random.UniformFloat(-2000f, 2000f));
			this.m_mountainsOffset = new Vector2(random.UniformFloat(-2000f, 2000f), random.UniformFloat(-2000f, 2000f));
			this.m_riversOffset = new Vector2(random.UniformFloat(-2000f, 2000f), random.UniformFloat(-2000f, 2000f));
			this.TGNewBiomeNoise = true;
			this.TGBiomeScaling = 1.5f * this.m_worldSettings.BiomeSize;
			this.TGShoreFluctuations = MathUtils.Clamp(2f * num, 0f, 150f);
			this.TGShoreFluctuationsScaling = MathUtils.Clamp(0.04f * num, 0.5f, 3f);
			this.TGOceanSlope = 0.006f;
			this.TGOceanSlopeVariation = 0.004f;
			this.TGIslandsFrequency = 0.01f;
			this.TGDensityBias = 55f;
			this.TGHeightBias = 1f;
			this.TGRiversStrength = 1f;
			this.TGMountainsStrength = 85f;
			this.TGMountainsPeriod = 0.0015f;
			this.TGMountainsPercentage = 0.15f;
			this.TGHillsStrength = 8f;
			this.TGTurbulenceStrength = 35f;
			this.TGTurbulenceTopOffset = 0f;
			this.TGTurbulencePower = 0.3f;
			TerrainContentsGenerator21.TGSurfaceMultiplier = 2f;
			this.TGWater = true;
			this.TGExtras = true;
			this.TGCavesAndPockets = true;
		}

		// Token: 0x06001D12 RID: 7442 RVA: 0x001027B8 File Offset: 0x001009B8
		public Vector3 FindCoarseSpawnPosition()
		{
			Vector2 vector = Vector2.Zero;
			float num = float.MinValue;
			for (int i = 0; i < 800; i += 2)
			{
				for (int j = 4; j <= 8; j += 2)
				{
					for (int k = 0; k < 2; k++)
					{
						float num2;
						float x;
						if (k == 0)
						{
							num2 = this.m_oceanCorner.Y + (float)i;
							x = this.CalculateOceanShoreX(num2) + (float)j;
						}
						else
						{
							x = this.m_oceanCorner.X + (float)i;
							num2 = this.CalculateOceanShoreZ(x) + (float)j;
						}
						float num3 = this.ScoreSpawnPosition(Terrain.ToCell(x), Terrain.ToCell(num2));
						if (num3 > num)
						{
							vector = new Vector2(x, num2);
							num = num3;
						}
					}
				}
			}
			return new Vector3(vector.X, this.CalculateHeight(vector.X, vector.Y), vector.Y);
		}

		// Token: 0x06001D13 RID: 7443 RVA: 0x00102892 File Offset: 0x00100A92
		public void GenerateChunkContentsPass1(TerrainChunk chunk)
		{
			this.GenerateSurfaceParameters(chunk, 0, 0, 16, 8);
			this.GenerateTerrain(chunk, 0, 0, 16, 8);
		}

		// Token: 0x06001D14 RID: 7444 RVA: 0x001028AC File Offset: 0x00100AAC
		public void GenerateChunkContentsPass2(TerrainChunk chunk)
		{
			this.GenerateSurfaceParameters(chunk, 0, 8, 16, 16);
			this.GenerateTerrain(chunk, 0, 8, 16, 16);
		}

		// Token: 0x06001D15 RID: 7445 RVA: 0x001028C8 File Offset: 0x00100AC8
		public void GenerateChunkContentsPass3(TerrainChunk chunk)
		{
			this.GenerateCaves(chunk);
			this.GeneratePockets(chunk);
			this.GenerateMinerals(chunk);
			this.GenerateSurface(chunk);
			this.PropagateFluidsDownwards(chunk);
		}

		// Token: 0x06001D16 RID: 7446 RVA: 0x001028F0 File Offset: 0x00100AF0
		public void GenerateChunkContentsPass4(TerrainChunk chunk)
		{
			this.GenerateGrassAndPlants(chunk);
			this.GenerateTreesAndLogs(chunk);
			this.GenerateCacti(chunk);
			this.GeneratePumpkins(chunk);
			this.GenerateKelp(chunk);
			this.GenerateSeagrass(chunk);
			this.GenerateBottomSuckers(chunk);
			this.GenerateTraps(chunk);
			this.GenerateIvy(chunk);
			this.GenerateGraves(chunk);
			this.GenerateSnowAndIce(chunk);
			this.GenerateBedrockAndAir(chunk);
			this.UpdateFluidIsTop(chunk);
		}

		// Token: 0x06001D17 RID: 7447 RVA: 0x00102958 File Offset: 0x00100B58
		public float CalculateOceanShoreDistance(float x, float z)
		{
			if (this.m_islandSize != null)
			{
				float num = this.CalculateOceanShoreX(z);
				float num2 = this.CalculateOceanShoreZ(x);
				float num3 = this.CalculateOceanShoreX(z + 1000f) + this.m_islandSize.Value.X;
				float num4 = this.CalculateOceanShoreZ(x + 1000f) + this.m_islandSize.Value.Y;
				return MathUtils.Min(x - num, z - num2, num3 - x, num4 - z);
			}
			float num5 = this.CalculateOceanShoreX(z);
			float num6 = this.CalculateOceanShoreZ(x);
			return MathUtils.Min(x - num5, z - num6);
		}

		// Token: 0x06001D18 RID: 7448 RVA: 0x001029F4 File Offset: 0x00100BF4
		public float CalculateMountainRangeFactor(float x, float z)
		{
			return 1f - MathUtils.Abs(2f * SimplexNoise.OctavedNoise(x + this.m_mountainsOffset.X, z + this.m_mountainsOffset.Y, this.TGMountainsPeriod / this.TGBiomeScaling, 3, 1.91f, 0.75f, false) - 1f);
		}

		// Token: 0x06001D19 RID: 7449 RVA: 0x00102A50 File Offset: 0x00100C50
		public float CalculateHeight(float x, float z)
		{
			float num = this.TGOceanSlope + this.TGOceanSlopeVariation * MathUtils.PowSign(2f * SimplexNoise.OctavedNoise(x + this.m_mountainsOffset.X, z + this.m_mountainsOffset.Y, 0.01f, 1, 2f, 0.5f, false) - 1f, 0.5f);
			float num2 = this.CalculateOceanShoreDistance(x, z);
			float num3 = MathUtils.Saturate(1f - 0.05f * MathUtils.Abs(num2));
			float num4 = MathUtils.Saturate(MathUtils.Sin(this.TGIslandsFrequency * num2));
			float num5 = MathUtils.Saturate(MathUtils.Saturate((0f - num) * num2) - 0.85f * num4);
			float num6 = MathUtils.Saturate(MathUtils.Saturate(0.05f * (0f - num2 - 10f)) - num4);
			float num7 = this.CalculateMountainRangeFactor(x, z);
			float f = (1f - num3) * SimplexNoise.OctavedNoise(x, z, 0.001f / this.TGBiomeScaling, 2, 1.97f, 0.8f, false);
			float f2 = (1f - num3) * SimplexNoise.OctavedNoise(x, z, 0.0017f / this.TGBiomeScaling, 2, 1.93f, 0.7f, false);
			float num8 = (1f - num6) * (1f - num3) * MathUtils.Saturate((num7 - 0.6f) / 0.4f);
			float num9 = (1f - num6) * MathUtils.Saturate((num7 - (1f - this.TGMountainsPercentage)) / this.TGMountainsPercentage);
			float num10 = 2f * SimplexNoise.OctavedNoise(x, z, 0.02f, 3, 1.93f, 0.8f, false) - 1f;
			float num11 = 1.5f * SimplexNoise.OctavedNoise(x, z, 0.004f, 4, 1.98f, 0.9f, false) - 0.5f;
			float num12 = MathUtils.Lerp(60f, 30f, MathUtils.Saturate(1f * num9 + 0.5f * num8 + MathUtils.Saturate(1f - num2 / 30f)));
			float x2 = MathUtils.Lerp(-2f, -4f, MathUtils.Saturate(num9 + 0.5f * num8));
			float num13 = MathUtils.Saturate(1.5f - num12 * MathUtils.Abs(2f * SimplexNoise.OctavedNoise(x + this.m_riversOffset.X, z + this.m_riversOffset.Y, 0.001f, 4, 2f, 0.5f, false) - 1f));
			float num14 = -50f * num5 + this.TGHeightBias;
			float num15 = MathUtils.Lerp(0f, 8f, f);
			float num16 = MathUtils.Lerp(0f, -6f, f2);
			float num17 = this.TGHillsStrength * num8 * num10;
			float num18 = this.TGMountainsStrength * num9 * num11;
			float f3 = this.TGRiversStrength * num13;
			float num19 = num14 + num15 + num16 + num18 + num17;
			float num20 = MathUtils.Min(MathUtils.Lerp(num19, x2, f3), num19);
			return MathUtils.Clamp(64f + num20, 10f, 251f);
		}

		// Token: 0x06001D1A RID: 7450 RVA: 0x00102D60 File Offset: 0x00100F60
		public int CalculateTemperature(float x, float z)
		{
			if (this.TGNewBiomeNoise)
			{
				return MathUtils.Clamp((int)(MathUtils.Saturate(4f * SimplexNoise.OctavedNoise(x + this.m_temperatureOffset.X, z + this.m_temperatureOffset.Y, 0.0015f / this.TGBiomeScaling, 5, 2f, 0.7f, false) - 1.6f + this.m_worldSettings.TemperatureOffset / 16f) * 16f), 0, 15);
			}
			return MathUtils.Clamp((int)((MathUtils.Saturate(4f * SimplexNoise.OctavedNoise(x + this.m_temperatureOffset.X, z + this.m_temperatureOffset.Y, 0.0006f / this.TGBiomeScaling, 4, 1.93f, 1f, false) - 1.6f) + this.m_worldSettings.TemperatureOffset / 16f) * 16f), 0, 15);
		}

		// Token: 0x06001D1B RID: 7451 RVA: 0x00102E48 File Offset: 0x00101048
		public int CalculateHumidity(float x, float z)
		{
			if (this.TGNewBiomeNoise)
			{
				return MathUtils.Clamp((int)(MathUtils.Saturate(4f * SimplexNoise.OctavedNoise(x + this.m_humidityOffset.X, z + this.m_humidityOffset.Y, 0.0012f / this.TGBiomeScaling, 5, 2f, 0.7f, false) - 1.2f + this.m_worldSettings.HumidityOffset / 16f) * 16f), 0, 15);
			}
			return MathUtils.Clamp((int)((MathUtils.Saturate(4f * SimplexNoise.OctavedNoise(x + this.m_humidityOffset.X, z + this.m_humidityOffset.Y, 0.0008f / this.TGBiomeScaling, 5, 1.97f, 1f, false) - 1.5f) + this.m_worldSettings.HumidityOffset / 16f) * 16f), 0, 15);
		}

		// Token: 0x06001D1C RID: 7452 RVA: 0x00102F30 File Offset: 0x00101130
		public float CalculateOceanShoreX(float z)
		{
			return this.m_oceanCorner.X + this.TGShoreFluctuations * SimplexNoise.OctavedNoise(z, 0f, 0.005f / this.TGShoreFluctuationsScaling, 4, 1.95f, 1f, false);
		}

		// Token: 0x06001D1D RID: 7453 RVA: 0x00102F74 File Offset: 0x00101174
		public float CalculateOceanShoreZ(float x)
		{
			return this.m_oceanCorner.Y + this.TGShoreFluctuations * SimplexNoise.OctavedNoise(0f, x, 0.005f / this.TGShoreFluctuationsScaling, 4, 1.95f, 1f, false);
		}

		// Token: 0x06001D1E RID: 7454 RVA: 0x00102FB8 File Offset: 0x001011B8
		public float ScoreSpawnPosition(int x, int z)
		{
			float num = 0f;
			float num2 = this.CalculateOceanShoreDistance((float)x, (float)z);
			float num3 = this.CalculateMountainRangeFactor((float)x, (float)z);
			int num4 = this.CalculateHumidity((float)x, (float)z);
			int num5 = this.CalculateTemperature((float)x, (float)z);
			if (num2 < 0f)
			{
				num -= 1f;
			}
			if (num2 > 10f)
			{
				num -= 1f;
			}
			if (num3 > 0.66f)
			{
				num -= 0.5f;
			}
			if (num4 < 10)
			{
				num -= 1f;
			}
			if (num5 < 2)
			{
				num -= 0.5f;
			}
			float x2 = this.CalculateHeight((float)x, (float)z);
			float x3 = this.CalculateHeight((float)(x - 5), (float)(z - 5));
			float x4 = this.CalculateHeight((float)(x - 5), (float)(z + 5));
			float x5 = this.CalculateHeight((float)(x + 5), (float)(z - 5));
			float x6 = this.CalculateHeight((float)(x + 5), (float)(z + 5));
			float num6 = MathUtils.Min(x2, MathUtils.Min(x3, x4, x5, x6));
			float num7 = MathUtils.Max(x2, MathUtils.Max(x3, x4, x5, x6));
			if (num6 < 64f || num7 > 75f)
			{
				num -= 1f;
			}
			return num;
		}

		// Token: 0x06001D1F RID: 7455 RVA: 0x001030D8 File Offset: 0x001012D8
		public void GenerateSurfaceParameters(TerrainChunk chunk, int x1, int z1, int x2, int z2)
		{
			for (int i = x1; i < x2; i++)
			{
				for (int j = z1; j < z2; j++)
				{
					int num = i + chunk.Origin.X;
					int num2 = j + chunk.Origin.Y;
					int temperature = this.CalculateTemperature((float)num, (float)num2);
					int humidity = this.CalculateHumidity((float)num, (float)num2);
					chunk.SetTemperatureFast(i, j, temperature);
					chunk.SetHumidityFast(i, j, humidity);
				}
			}
		}

		// Token: 0x06001D20 RID: 7456 RVA: 0x00103148 File Offset: 0x00101348
		public void GenerateTerrain(TerrainChunk chunk, int x1, int z1, int x2, int z2)
		{
			int num = x2 - x1;
			int num2 = z2 - z1;
			Terrain terrain = this.m_subsystemTerrain.Terrain;
			int num3 = chunk.Origin.X + x1;
			int num4 = chunk.Origin.Y + z1;
			TerrainContentsGenerator21.Grid2d grid2d = new TerrainContentsGenerator21.Grid2d(num, num2);
			TerrainContentsGenerator21.Grid2d grid2d2 = new TerrainContentsGenerator21.Grid2d(num, num2);
			for (int i = 0; i < num2; i++)
			{
				for (int j = 0; j < num; j++)
				{
					grid2d.Set(j, i, this.CalculateOceanShoreDistance((float)(j + num3), (float)(i + num4)));
					grid2d2.Set(j, i, this.CalculateMountainRangeFactor((float)(j + num3), (float)(i + num4)));
				}
			}
			TerrainContentsGenerator21.Grid3d grid3d = new TerrainContentsGenerator21.Grid3d(num / 4 + 1, 33, num2 / 4 + 1);
			for (int k = 0; k < grid3d.SizeX; k++)
			{
				for (int l = 0; l < grid3d.SizeZ; l++)
				{
					int num5 = k * 4 + num3;
					int num6 = l * 4 + num4;
					float num7 = this.CalculateHeight((float)num5, (float)num6);
					float num8 = this.CalculateMountainRangeFactor((float)num5, (float)num6);
					float num9 = MathUtils.Saturate(0.9f * (num8 - 0.8f) / 0.2f + 0.1f);
					for (int m = 0; m < grid3d.SizeY; m++)
					{
						int num10 = m * 8;
						float num11 = num7 - this.TGTurbulenceTopOffset;
						float num12 = MathUtils.Lerp(0f, this.TGTurbulenceStrength * num9, MathUtils.Saturate((num11 - (float)num10) * 0.2f)) * MathUtils.PowSign(2f * SimplexNoise.OctavedNoise((float)num5, (float)(num10 + 1000), (float)num6, 0.008f, 3, 2f, 0.75f, false) - 1f, this.TGTurbulencePower);
						float num13 = (float)num10 + num12;
						float num14 = num7 - num13;
						num14 += MathUtils.Max(4f * (this.TGDensityBias - (float)num10), 0f);
						grid3d.Set(k, m, l, num14);
					}
				}
			}
			int oceanLevel = this.OceanLevel;
			for (int n = 0; n < grid3d.SizeX - 1; n++)
			{
				for (int num15 = 0; num15 < grid3d.SizeZ - 1; num15++)
				{
					for (int num16 = 0; num16 < grid3d.SizeY - 1; num16++)
					{
						float v;
						float v2;
						float v3;
						float v4;
						float v5;
						float v6;
						float v7;
						float v8;
						grid3d.Get8(n, num16, num15, out v, out v2, out v3, out v4, out v5, out v6, out v7, out v8);
						float num17 = (v2 - v) / 4f;
						float num18 = (v4 - v3) / 4f;
						float num19 = (v6 - v5) / 4f;
						float num20 = (v8 - v7) / 4f;
						float num21 = v;
						float num22 = v3;
						float num23 = v5;
						float num24 = v7;
						for (int num25 = 0; num25 < 4; num25++)
						{
							float num26 = (num23 - num21) / 4f;
							float num27 = (num24 - num22) / 4f;
							float num28 = num21;
							float num29 = num22;
							for (int num30 = 0; num30 < 4; num30++)
							{
								float num31 = (num29 - num28) / 8f;
								float num32 = num28;
								int num33 = num25 + n * 4;
								int num34 = num30 + num15 * 4;
								int x3 = x1 + num33;
								int z3 = z1 + num34;
								float x4 = grid2d.Get(num33, num34);
								float num35 = grid2d2.Get(num33, num34);
								int temperatureFast = chunk.GetTemperatureFast(x3, z3);
								int humidityFast = chunk.GetHumidityFast(x3, z3);
								float f = num35 - 0.01f * (float)humidityFast;
								float num36 = MathUtils.Lerp(100f, 0f, f);
								float num37 = MathUtils.Lerp(300f, 30f, f);
								bool flag = (temperatureFast > 8 && humidityFast < 8 && num35 < 0.95f) || (MathUtils.Abs(x4) < 12f && num35 < 0.9f);
								int num38 = TerrainChunk.CalculateCellIndex(x3, 0, z3);
								for (int num39 = 0; num39 < 8; num39++)
								{
									int num40 = num39 + num16 * 8;
									int value = 0;
									if (num32 < 0f)
									{
										if (num40 <= oceanLevel)
										{
											value = 18;
										}
									}
									else
									{
										value = ((!flag) ? ((num32 >= num37) ? 67 : 3) : ((num32 >= num36) ? ((num32 >= num37) ? 67 : 3) : 4));
									}
									chunk.SetCellValueFast(num38 + num40, value);
									num32 += num31;
								}
								num28 += num26;
								num29 += num27;
							}
							num21 += num17;
							num22 += num18;
							num23 += num19;
							num24 += num20;
						}
					}
				}
			}
		}

		// Token: 0x06001D21 RID: 7457 RVA: 0x001035D0 File Offset: 0x001017D0
		public void GenerateSurface(TerrainChunk chunk)
		{
			Terrain terrain = this.m_subsystemTerrain.Terrain;
			TerrainContentsGenerator21.Random random = new TerrainContentsGenerator21.Random(this.m_seed + chunk.Coords.X + 101 * chunk.Coords.Y);
			for (int i = 0; i < 16; i++)
			{
				for (int j = 0; j < 16; j++)
				{
					int num = i + chunk.Origin.X;
					int num2 = j + chunk.Origin.Y;
					int num3 = TerrainChunk.CalculateCellIndex(i, 254, j);
					int num4 = 254;
					while (num4 >= 0)
					{
						int num5 = Terrain.ExtractContents(chunk.GetCellValueFast(num3));
						if (!BlocksManager.Blocks[num5].IsTransparent)
						{
							float num6 = this.CalculateMountainRangeFactor((float)num, (float)num2);
							int temperature = terrain.GetTemperature(num, num2);
							int humidity = terrain.GetHumidity(num, num2);
							float f = MathUtils.Saturate(MathUtils.Saturate((num6 - 0.9f) / 0.1f) - MathUtils.Saturate(((float)humidity - 3f) / 12f) + TerrainContentsGenerator21.TGSurfaceMultiplier * MathUtils.Saturate(((float)num4 - 85f) * 0.05f));
							int min = (int)MathUtils.Lerp(4f, 0f, f);
							int max = (int)MathUtils.Lerp(7f, 0f, f);
							int num7 = MathUtils.Min(random.UniformInt(min, max), num4);
							int num8;
							if (num5 == 4)
							{
								num8 = ((temperature > 4 && temperature < 7) ? 6 : 7);
							}
							else
							{
								int num9 = temperature / 4;
								int num10 = (num4 + 1 < 255) ? chunk.GetCellContentsFast(i, num4 + 1, j) : 0;
								num8 = (((num4 < 66 || num4 == 84 + num9 || num4 == 103 + num9) && humidity == 9 && temperature % 6 == 1) ? 66 : ((num10 != 18 || humidity <= 8 || humidity % 2 != 0 || temperature % 3 != 0) ? 2 : 72));
							}
							int num11 = TerrainChunk.CalculateCellIndex(i, num4 + 1, j);
							for (int k = num11 - num7; k < num11; k++)
							{
								if (Terrain.ExtractContents(chunk.GetCellValueFast(k)) != 0)
								{
									int value = Terrain.ReplaceContents(0, num8);
									chunk.SetCellValueFast(k, value);
								}
							}
							break;
						}
						num4--;
						num3--;
					}
				}
			}
		}

		// Token: 0x06001D22 RID: 7458 RVA: 0x00103818 File Offset: 0x00101A18
		public void GenerateMinerals(TerrainChunk chunk)
		{
			if (!this.TGCavesAndPockets)
			{
				return;
			}
			int x = chunk.Coords.X;
			int y = chunk.Coords.Y;
			for (int i = x - 1; i <= x + 1; i++)
			{
				for (int j = y - 1; j <= y + 1; j++)
				{
					TerrainContentsGenerator21.Random random = new TerrainContentsGenerator21.Random(this.m_seed + i + 119 * j);
					int num = random.UniformInt(0, 10);
					for (int k = 0; k < num; k++)
					{
						random.UniformInt(0, 1);
					}
					float num2 = this.CalculateMountainRangeFactor((float)(i * 16), (float)(j * 16));
					int num3 = (int)(5f + 2f * num2 * SimplexNoise.OctavedNoise((float)i, (float)j, 0.33f, 1, 1f, 1f, false));
					for (int l = 0; l < num3; l++)
					{
						int x2 = i * 16 + random.UniformInt(0, 15);
						int y2 = random.UniformInt(5, 80);
						int z = j * 16 + random.UniformInt(0, 15);
						TerrainContentsGenerator21.m_coalBrushes[random.UniformInt(0, TerrainContentsGenerator21.m_coalBrushes.Count - 1)].PaintFastSelective(chunk, x2, y2, z, 3);
					}
					int num4 = (int)(6f + 2f * num2 * SimplexNoise.OctavedNoise((float)(i + 1211), (float)(j + 396), 0.33f, 1, 1f, 1f, false));
					for (int m = 0; m < num4; m++)
					{
						int x3 = i * 16 + random.UniformInt(0, 15);
						int y3 = random.UniformInt(20, 65);
						int z2 = j * 16 + random.UniformInt(0, 15);
						TerrainContentsGenerator21.m_copperBrushes[random.UniformInt(0, TerrainContentsGenerator21.m_copperBrushes.Count - 1)].PaintFastSelective(chunk, x3, y3, z2, 3);
					}
					int num5 = (int)(5f + 2f * num2 * SimplexNoise.OctavedNoise((float)(i + 713), (float)(j + 211), 0.33f, 1, 1f, 1f, false));
					for (int n = 0; n < num5; n++)
					{
						int x4 = i * 16 + random.UniformInt(0, 15);
						int y4 = random.UniformInt(2, 40);
						int z3 = j * 16 + random.UniformInt(0, 15);
						TerrainContentsGenerator21.m_ironBrushes[random.UniformInt(0, TerrainContentsGenerator21.m_ironBrushes.Count - 1)].PaintFastSelective(chunk, x4, y4, z3, 67);
					}
					int num6 = (int)(3f + 2f * num2 * SimplexNoise.OctavedNoise((float)(i + 915), (float)(j + 272), 0.33f, 1, 1f, 1f, false));
					for (int num7 = 0; num7 < num6; num7++)
					{
						int x5 = i * 16 + random.UniformInt(0, 15);
						int y5 = random.UniformInt(50, 70);
						int z4 = j * 16 + random.UniformInt(0, 15);
						TerrainContentsGenerator21.m_saltpeterBrushes[random.UniformInt(0, TerrainContentsGenerator21.m_saltpeterBrushes.Count - 1)].PaintFastSelective(chunk, x5, y5, z4, 4);
					}
					int num8 = (int)(3f + 2f * num2 * SimplexNoise.OctavedNoise((float)(i + 711), (float)(j + 1194), 0.33f, 1, 1f, 1f, false));
					for (int num9 = 0; num9 < num8; num9++)
					{
						int x6 = i * 16 + random.UniformInt(0, 15);
						int y6 = random.UniformInt(2, 40);
						int z5 = j * 16 + random.UniformInt(0, 15);
						TerrainContentsGenerator21.m_sulphurBrushes[random.UniformInt(0, TerrainContentsGenerator21.m_sulphurBrushes.Count - 1)].PaintFastSelective(chunk, x6, y6, z5, 67);
					}
					int num10 = (int)(0.5f + 2f * num2 * SimplexNoise.OctavedNoise((float)(i + 432), (float)(j + 907), 0.33f, 1, 1f, 1f, false));
					for (int num11 = 0; num11 < num10; num11++)
					{
						int x7 = i * 16 + random.UniformInt(0, 15);
						int y7 = random.UniformInt(2, 15);
						int z6 = j * 16 + random.UniformInt(0, 15);
						TerrainContentsGenerator21.m_diamondBrushes[random.UniformInt(0, TerrainContentsGenerator21.m_diamondBrushes.Count - 1)].PaintFastSelective(chunk, x7, y7, z6, 67);
					}
					int num12 = (int)(3f + 2f * num2 * SimplexNoise.OctavedNoise((float)(i + 799), (float)(j + 131), 0.33f, 1, 1f, 1f, false));
					for (int num13 = 0; num13 < num12; num13++)
					{
						int x8 = i * 16 + random.UniformInt(0, 15);
						int y8 = random.UniformInt(2, 50);
						int z7 = j * 16 + random.UniformInt(0, 15);
						TerrainContentsGenerator21.m_germaniumBrushes[random.UniformInt(0, TerrainContentsGenerator21.m_germaniumBrushes.Count - 1)].PaintFastSelective(chunk, x8, y8, z7, 67);
					}
				}
			}
		}

		// Token: 0x06001D23 RID: 7459 RVA: 0x00103D28 File Offset: 0x00101F28
		public void GeneratePockets(TerrainChunk chunk)
		{
			if (!this.TGCavesAndPockets)
			{
				return;
			}
			for (int i = -1; i <= 1; i++)
			{
				for (int j = -1; j <= 1; j++)
				{
					int num = i + chunk.Coords.X;
					int num2 = j + chunk.Coords.Y;
					TerrainContentsGenerator21.Random random = new TerrainContentsGenerator21.Random(this.m_seed + num + 71 * num2);
					int num3 = random.UniformInt(0, 10);
					for (int k = 0; k < num3; k++)
					{
						random.UniformInt(0, 1);
					}
					float num4 = this.CalculateMountainRangeFactor((float)(num * 16), (float)(num2 * 16));
					for (int l = 0; l < 3; l++)
					{
						int x = num * 16 + random.UniformInt(0, 15);
						int y = random.UniformInt(50, 100);
						int z = num2 * 16 + random.UniformInt(0, 15);
						TerrainContentsGenerator21.m_dirtPocketBrushes[random.UniformInt(0, TerrainContentsGenerator21.m_dirtPocketBrushes.Count - 1)].PaintFastSelective(chunk, x, y, z, 3);
					}
					for (int m = 0; m < 10; m++)
					{
						int x2 = num * 16 + random.UniformInt(0, 15);
						int y2 = random.UniformInt(20, 80);
						int z2 = num2 * 16 + random.UniformInt(0, 15);
						TerrainContentsGenerator21.m_gravelPocketBrushes[random.UniformInt(0, TerrainContentsGenerator21.m_gravelPocketBrushes.Count - 1)].PaintFastSelective(chunk, x2, y2, z2, 3);
					}
					for (int n = 0; n < 2; n++)
					{
						int x3 = num * 16 + random.UniformInt(0, 15);
						int y3 = random.UniformInt(20, 120);
						int z3 = num2 * 16 + random.UniformInt(0, 15);
						TerrainContentsGenerator21.m_limestonePocketBrushes[random.UniformInt(0, TerrainContentsGenerator21.m_limestonePocketBrushes.Count - 1)].PaintFastSelective(chunk, x3, y3, z3, 3);
					}
					for (int num5 = 0; num5 < 1; num5++)
					{
						int x4 = num * 16 + random.UniformInt(0, 15);
						int y4 = random.UniformInt(50, 70);
						int z4 = num2 * 16 + random.UniformInt(0, 15);
						TerrainContentsGenerator21.m_clayPocketBrushes[random.UniformInt(0, TerrainContentsGenerator21.m_clayPocketBrushes.Count - 1)].PaintFastSelective(chunk, x4, y4, z4, 3);
					}
					for (int num6 = 0; num6 < 6; num6++)
					{
						int x5 = num * 16 + random.UniformInt(0, 15);
						int y5 = random.UniformInt(40, 80);
						int z5 = num2 * 16 + random.UniformInt(0, 15);
						TerrainContentsGenerator21.m_sandPocketBrushes[random.UniformInt(0, TerrainContentsGenerator21.m_sandPocketBrushes.Count - 1)].PaintFastSelective(chunk, x5, y5, z5, 4);
					}
					for (int num7 = 0; num7 < 4; num7++)
					{
						int x6 = num * 16 + random.UniformInt(0, 15);
						int y6 = random.UniformInt(40, 60);
						int z6 = num2 * 16 + random.UniformInt(0, 15);
						TerrainContentsGenerator21.m_basaltPocketBrushes[random.UniformInt(0, TerrainContentsGenerator21.m_basaltPocketBrushes.Count - 1)].PaintFastSelective(chunk, x6, y6, z6, 4);
					}
					for (int num8 = 0; num8 < 3; num8++)
					{
						int x7 = num * 16 + random.UniformInt(0, 15);
						int y7 = random.UniformInt(20, 40);
						int z7 = num2 * 16 + random.UniformInt(0, 15);
						TerrainContentsGenerator21.m_basaltPocketBrushes[random.UniformInt(0, TerrainContentsGenerator21.m_basaltPocketBrushes.Count - 1)].PaintFastSelective(chunk, x7, y7, z7, 3);
					}
					for (int num9 = 0; num9 < 6; num9++)
					{
						int x8 = num * 16 + random.UniformInt(0, 15);
						int y8 = random.UniformInt(4, 50);
						int z8 = num2 * 16 + random.UniformInt(0, 15);
						TerrainContentsGenerator21.m_granitePocketBrushes[random.UniformInt(0, TerrainContentsGenerator21.m_granitePocketBrushes.Count - 1)].PaintFastSelective(chunk, x8, y8, z8, 67);
					}
					if (random.Bool(0.02f + 0.01f * num4))
					{
						int num10 = num * 16;
						int num11 = random.UniformInt(40, 60);
						int num12 = num2 * 16;
						int num13 = random.UniformInt(1, 3);
						for (int num14 = 0; num14 < num13; num14++)
						{
							Vector2 vector = random.Vector2(7f, false);
							int num15 = 8 + (int)MathUtils.Round(vector.X);
							int num16 = 0;
							int num17 = 8 + (int)MathUtils.Round(vector.Y);
							TerrainContentsGenerator21.m_waterPocketBrushes[random.UniformInt(0, TerrainContentsGenerator21.m_waterPocketBrushes.Count - 1)].PaintFast(chunk, num10 + num15, num11 + num16, num12 + num17);
						}
					}
					if (random.Bool(0.06f + 0.05f * num4))
					{
						int num18 = num * 16;
						int num19 = random.UniformInt(15, 42);
						int num20 = num2 * 16;
						int num21 = random.UniformInt(1, 2);
						for (int num22 = 0; num22 < num21; num22++)
						{
							Vector2 vector2 = random.Vector2(7f, false);
							int num23 = 8 + (int)MathUtils.Round(vector2.X);
							int num24 = random.UniformInt(0, 1);
							int num25 = 8 + (int)MathUtils.Round(vector2.Y);
							TerrainContentsGenerator21.m_magmaPocketBrushes[random.UniformInt(0, TerrainContentsGenerator21.m_magmaPocketBrushes.Count - 1)].PaintFast(chunk, num18 + num23, num19 + num24, num20 + num25);
						}
					}
				}
			}
		}

		// Token: 0x06001D24 RID: 7460 RVA: 0x00104290 File Offset: 0x00102490
		public void GenerateCaves(TerrainChunk chunk)
		{
			if (!this.TGCavesAndPockets)
			{
				return;
			}
			List<TerrainContentsGenerator21.CavePoint> list = new List<TerrainContentsGenerator21.CavePoint>();
			int x = chunk.Coords.X;
			int y = chunk.Coords.Y;
			for (int i = x - 2; i <= x + 2; i++)
			{
				for (int j = y - 2; j <= y + 2; j++)
				{
					list.Clear();
					TerrainContentsGenerator21.Random random = new TerrainContentsGenerator21.Random(this.m_seed + i + 9973 * j);
					int num = i * 16 + random.UniformInt(0, 15);
					int num2 = j * 16 + random.UniformInt(0, 15);
					float probability = 0.5f;
					if (random.Bool(probability))
					{
						int num3 = (int)this.CalculateHeight((float)num, (float)num2);
						int num4 = (int)this.CalculateHeight((float)(num + 3), (float)num2);
						int num5 = (int)this.CalculateHeight((float)num, (float)(num2 + 3));
						Vector3 position = new Vector3((float)num, (float)(num3 - 1), (float)num2);
						Vector3 v = new Vector3(3f, (float)(num4 - num3), 0f);
						Vector3 v2 = new Vector3(0f, (float)(num5 - num3), 3f);
						Vector3 direction = Vector3.Normalize(Vector3.Cross(v, v2));
						if (direction.Y > -0.6f)
						{
							list.Add(new TerrainContentsGenerator21.CavePoint
							{
								Position = position,
								Direction = direction,
								BrushType = 0,
								Length = random.UniformInt(80, 240)
							});
						}
						int num6 = i * 16 + 8;
						int num7 = j * 16 + 8;
						int num8 = 0;
						while (num8 < list.Count)
						{
							TerrainContentsGenerator21.CavePoint cavePoint = list[num8];
							List<TerrainBrush> list2 = TerrainContentsGenerator21.m_caveBrushesByType[cavePoint.BrushType];
							list2[random.UniformInt(0, list2.Count - 1)].PaintFastAvoidWater(chunk, Terrain.ToCell(cavePoint.Position.X), Terrain.ToCell(cavePoint.Position.Y), Terrain.ToCell(cavePoint.Position.Z));
							cavePoint.Position += 2f * cavePoint.Direction;
							cavePoint.StepsTaken += 2;
							float num9 = cavePoint.Position.X - (float)num6;
							float num10 = cavePoint.Position.Z - (float)num7;
							if (random.Bool(0.5f))
							{
								Vector3 v3 = Vector3.Normalize(random.Vector3(1f, true));
								if ((num9 < -25.5f && v3.X < 0f) || (num9 > 25.5f && v3.X > 0f))
								{
									v3.X = 0f - v3.X;
								}
								if ((num10 < -25.5f && v3.Z < 0f) || (num10 > 25.5f && v3.Z > 0f))
								{
									v3.Z = 0f - v3.Z;
								}
								if ((cavePoint.Direction.Y < -0.5f && v3.Y < -10f) || (cavePoint.Direction.Y > 0.1f && v3.Y > 0f))
								{
									v3.Y = 0f - v3.Y;
								}
								cavePoint.Direction = Vector3.Normalize(cavePoint.Direction + 0.5f * v3);
							}
							if (cavePoint.StepsTaken > 20 && random.Bool(0.06f))
							{
								cavePoint.Direction = Vector3.Normalize(random.Vector3(1f, true) * new Vector3(1f, 0.33f, 1f));
							}
							if (cavePoint.StepsTaken > 20 && random.Bool(0.05f))
							{
								cavePoint.Direction.Y = 0f;
								cavePoint.BrushType = MathUtils.Min(cavePoint.BrushType + 2, TerrainContentsGenerator21.m_caveBrushesByType.Count - 1);
							}
							if (cavePoint.StepsTaken > 30 && random.Bool(0.03f))
							{
								cavePoint.Direction.X = 0f;
								cavePoint.Direction.Y = -1f;
								cavePoint.Direction.Z = 0f;
							}
							if (cavePoint.StepsTaken > 30 && cavePoint.Position.Y < 30f && random.Bool(0.02f))
							{
								cavePoint.Direction.X = 0f;
								cavePoint.Direction.Y = 1f;
								cavePoint.Direction.Z = 0f;
							}
							if (random.Bool(0.33f))
							{
								cavePoint.BrushType = (int)(MathUtils.Pow(random.UniformFloat(0f, 0.999f), 7f) * (float)TerrainContentsGenerator21.m_caveBrushesByType.Count);
							}
							if (random.Bool(0.06f) && list.Count < 12 && cavePoint.StepsTaken > 20 && cavePoint.Position.Y < 58f)
							{
								list.Add(new TerrainContentsGenerator21.CavePoint
								{
									Position = cavePoint.Position,
									Direction = Vector3.Normalize(random.UniformVector3(1f, 1f, false) * new Vector3(1f, 0.33f, 1f)),
									BrushType = (int)(MathUtils.Pow(random.UniformFloat(0f, 0.999f), 7f) * (float)TerrainContentsGenerator21.m_caveBrushesByType.Count),
									Length = random.UniformInt(40, 180)
								});
							}
							if (cavePoint.StepsTaken >= cavePoint.Length || MathUtils.Abs(num9) > 34f || MathUtils.Abs(num10) > 34f || cavePoint.Position.Y < 5f || cavePoint.Position.Y > 246f)
							{
								num8++;
							}
							else if (cavePoint.StepsTaken % 20 == 0)
							{
								float num11 = this.CalculateHeight(cavePoint.Position.X, cavePoint.Position.Z);
								if (cavePoint.Position.Y > num11 + 1f)
								{
									num8++;
								}
							}
						}
					}
				}
			}
		}

		// Token: 0x06001D25 RID: 7461 RVA: 0x00104910 File Offset: 0x00102B10
		public void GenerateTreesAndLogs(TerrainChunk chunk)
		{
			if (!this.TGExtras)
			{
				return;
			}
			Terrain terrain = this.m_subsystemTerrain.Terrain;
			int x = chunk.Origin.X;
			int num = x + 16;
			int y = chunk.Origin.Y;
			int num2 = y + 16;
			int x2 = chunk.Coords.X;
			int y2 = chunk.Coords.Y;
			for (int i = x2; i <= x2; i++)
			{
				for (int j = y2; j <= y2; j++)
				{
					Game.Random random = new Game.Random(this.m_seed + i + 3943 * j);
					int humidity = this.CalculateHumidity((float)(i * 16), (float)(j * 16));
					int num3 = this.CalculateTemperature((float)(i * 16), (float)(j * 16));
					float num4 = MathUtils.Saturate((SimplexNoise.OctavedNoise((float)i, (float)j, 0.1f, 2, 2f, 0.5f, false) - 0.25f) / 0.2f + (random.Bool(0.25f) ? 0.5f : 0f));
					int num5 = 0;
					if (num4 > 0.95f)
					{
						num5 = ((true + (random.Bool(0.25f) > false)) ? 1 : 0);
					}
					else if (num4 > 0.5f)
					{
						num5 = ((random.Bool(0.25f) > false) ? 1 : 0);
					}
					int num6 = 0;
					int k = 0;
					while (k < 8 && num6 < num5)
					{
						int num7 = i * 16 + random.Int(0, 15);
						int num8 = j * 16 + random.Int(0, 15);
						int num9 = terrain.CalculateTopmostCellHeight(num7, num8);
						if (num9 >= 66)
						{
							int cellContentsFast = terrain.GetCellContentsFast(num7, num9, num8);
							if (cellContentsFast == 2 || cellContentsFast == 8)
							{
								num9++;
								int num10 = random.Int(3, 7);
								Point3 point = CellFace.FaceToPoint3(random.Int(0, 3));
								if (point.X < 0 && num7 - num10 + 1 < 0)
								{
									point.X *= -1;
								}
								if (point.X > 0 && num7 + num10 - 1 > 15)
								{
									point.X *= -1;
								}
								if (point.Z < 0 && num8 - num10 + 1 < 0)
								{
									point.Z *= -1;
								}
								if (point.Z > 0 && num8 + num10 - 1 > 15)
								{
									point.Z *= -1;
								}
								bool flag = true;
								bool flag2 = false;
								bool flag3 = false;
								for (int l = 0; l < num10; l++)
								{
									int num11 = num7 + point.X * l;
									int num12 = num8 + point.Z * l;
									if (num11 < x + 1 || num11 >= num - 1 || num12 < y + 1 || num12 >= num2 - 1)
									{
										flag = false;
										break;
									}
									if (BlocksManager.Blocks[terrain.GetCellContentsFast(num11, num9, num12)].IsCollidable)
									{
										flag = false;
										break;
									}
									if (BlocksManager.Blocks[terrain.GetCellContentsFast(num11, num9 - 1, num12)].IsCollidable)
									{
										if (l <= MathUtils.Max(num10 / 2, 0))
										{
											flag2 = true;
										}
										if (l >= MathUtils.Min(num10 / 2 + 1, num10 - 1))
										{
											flag3 = true;
										}
									}
								}
								if (flag && flag2 && flag3)
								{
									Point3 point2 = (point.X != 0) ? new Point3(0, 0, 1) : new Point3(1, 0, 0);
									TreeType? treeType = PlantsManager.GenerateRandomTreeType(random, num3 + SubsystemWeather.GetTemperatureAdjustmentAtHeight(num9), humidity, num9, 1f);
									if (treeType != null)
									{
										int treeTrunkValue = PlantsManager.GetTreeTrunkValue(treeType.Value);
										treeTrunkValue = Terrain.ReplaceData(treeTrunkValue, WoodBlock.SetCutFace(Terrain.ExtractData(treeTrunkValue), (point.X != 0) ? 1 : 0));
										int treeLeavesValue = PlantsManager.GetTreeLeavesValue(treeType.Value);
										for (int m = 0; m < num10; m++)
										{
											int num13 = num7 + point.X * m;
											int num14 = num8 + point.Z * m;
											terrain.SetCellValueFast(num13, num9, num14, treeTrunkValue);
											if (m > num10 / 2)
											{
												if (random.Bool(0.3f) && !BlocksManager.Blocks[terrain.GetCellContentsFast(num13 + point2.X, num9, num14 + point2.Z)].IsCollidable)
												{
													terrain.SetCellValueFast(num13 + point2.X, num9, num14 + point2.Z, treeLeavesValue);
												}
												if (random.Bool(0.05f) && !BlocksManager.Blocks[terrain.GetCellContentsFast(num13 + point2.X, num9, num14 + point2.Z)].IsCollidable)
												{
													terrain.SetCellValueFast(num13 + point2.X, num9, num14 + point2.Z, treeTrunkValue);
												}
												if (random.Bool(0.3f) && !BlocksManager.Blocks[terrain.GetCellContentsFast(num13 - point2.X, num9, num14 - point2.Z)].IsCollidable)
												{
													terrain.SetCellValueFast(num13 - point2.X, num9, num14 - point2.Z, treeLeavesValue);
												}
												if (random.Bool(0.05f) && !BlocksManager.Blocks[terrain.GetCellContentsFast(num13 - point2.X, num9, num14 - point2.Z)].IsCollidable)
												{
													terrain.SetCellValueFast(num13 - point2.X, num9, num14 - point2.Z, treeTrunkValue);
												}
												if (random.Bool(0.1f) && !BlocksManager.Blocks[terrain.GetCellContentsFast(num13, num9 + 1, num14)].IsCollidable)
												{
													terrain.SetCellValueFast(num13, num9 + 1, num14, treeLeavesValue);
												}
											}
										}
									}
									num6++;
								}
							}
						}
						k++;
					}
					int num15 = (int)(5f * num4);
					int num16 = 0;
					int n = 0;
					while (n < 32 && num16 < num15)
					{
						int num17 = i * 16 + random.Int(2, 13);
						int num18 = j * 16 + random.Int(2, 13);
						int num19 = terrain.CalculateTopmostCellHeight(num17, num18);
						if (num19 >= 66)
						{
							int cellContentsFast2 = terrain.GetCellContentsFast(num17, num19, num18);
							if (cellContentsFast2 == 2 || cellContentsFast2 == 8)
							{
								num19++;
								if (!BlocksManager.Blocks[terrain.GetCellContentsFast(num17 + 1, num19, num18)].IsCollidable && !BlocksManager.Blocks[terrain.GetCellContentsFast(num17 - 1, num19, num18)].IsCollidable && !BlocksManager.Blocks[terrain.GetCellContentsFast(num17, num19, num18 + 1)].IsCollidable && !BlocksManager.Blocks[terrain.GetCellContentsFast(num17, num19, num18 - 1)].IsCollidable)
								{
									TreeType? treeType2 = PlantsManager.GenerateRandomTreeType(random, num3 + SubsystemWeather.GetTemperatureAdjustmentAtHeight(num19), humidity, num19, 1f);
									if (treeType2 != null)
									{
										ReadOnlyList<TerrainBrush> treeBrushes = PlantsManager.GetTreeBrushes(treeType2.Value);
										treeBrushes[random.Int(treeBrushes.Count)].PaintFast(chunk, num17, num19, num18);
									}
									num16++;
								}
							}
						}
						n++;
					}
				}
			}
		}

		// Token: 0x06001D26 RID: 7462 RVA: 0x00105000 File Offset: 0x00103200
		public void GenerateBedrockAndAir(TerrainChunk chunk)
		{
			int value = Terrain.MakeBlockValue(1);
			for (int i = 0; i < 16; i++)
			{
				for (int j = 0; j < 16; j++)
				{
					int num = i + chunk.Origin.X;
					int num2 = j + chunk.Origin.Y;
					float num3 = (float)(2 + (int)(4f * SimplexNoise.OctavedNoise((float)num, (float)num2, 0.1f, 1, 1f, 1f, false)));
					int k = 0;
					while ((float)k < num3)
					{
						chunk.SetCellValueFast(i, k, j, value);
						k++;
					}
					chunk.SetCellValueFast(i, 255, j, 0);
				}
			}
		}

		// Token: 0x06001D27 RID: 7463 RVA: 0x001050A4 File Offset: 0x001032A4
		public void GenerateGrassAndPlants(TerrainChunk chunk)
		{
			if (!this.TGExtras)
			{
				return;
			}
			Game.Random random = new Game.Random(this.m_seed + chunk.Coords.X + 3943 * chunk.Coords.Y);
			for (int i = 0; i < 16; i++)
			{
				for (int j = 0; j < 16; j++)
				{
					int num = 254;
					while (num >= 0)
					{
						int cellValueFast = chunk.GetCellValueFast(i, num, j);
						int num2 = Terrain.ExtractContents(cellValueFast);
						if (num2 != 0)
						{
							if (BlocksManager.Blocks[num2] is FluidBlock)
							{
								break;
							}
							int temperatureFast = chunk.GetTemperatureFast(i, j);
							int humidityFast = chunk.GetHumidityFast(i, j);
							int num3 = PlantsManager.GenerateRandomPlantValue(random, cellValueFast, temperatureFast, humidityFast, num + 1);
							if (num3 != 0)
							{
								chunk.SetCellValueFast(i, num + 1, j, num3);
							}
							if (num2 == 2)
							{
								chunk.SetCellValueFast(i, num, j, Terrain.MakeBlockValue(8, 0, 0));
								break;
							}
							break;
						}
						else
						{
							num--;
						}
					}
				}
			}
		}

		// Token: 0x06001D28 RID: 7464 RVA: 0x00105190 File Offset: 0x00103390
		public void GenerateBottomSuckers(TerrainChunk chunk)
		{
			if (!this.TGExtras)
			{
				return;
			}
			TerrainContentsGenerator21.Random random = new TerrainContentsGenerator21.Random(this.m_seed + chunk.Coords.X + 2210 * chunk.Coords.Y);
			for (int i = 0; i < 16; i++)
			{
				for (int j = 0; j < 16; j++)
				{
					if (random.Bool(0.2f))
					{
						int num = chunk.Origin.X + i;
						int num2 = chunk.Origin.Y + j;
						int temperatureFast = chunk.GetTemperatureFast(i, j);
						if (this.CalculateOceanShoreDistance((float)num, (float)num2) <= 10f)
						{
							int num3 = 0;
							for (int num4 = 254; num4 >= 0; num4--)
							{
								if (Terrain.ExtractContents(chunk.GetCellValueFast(i, num4, j)) == 18)
								{
									num3++;
									int face = random.UniformInt(0, 5);
									Point3 point = CellFace.FaceToPoint3(face);
									if (i + point.X >= 0 && i + point.X < 16 && num4 + point.Y >= 0 && num4 + point.Y < 254 && j + point.Z >= 0 && j + point.Z < 16)
									{
										int cellValueFast = chunk.GetCellValueFast(i + point.X, num4 + point.Y, j + point.Z);
										if (this.m_subsystemBottomSuckerBlockBehavior.IsSupport(cellValueFast, CellFace.OppositeFace(face)))
										{
											int num5 = 0;
											float num6 = 0.6f;
											float num7 = 0.4f;
											if (temperatureFast < 8)
											{
												num6 = 0.9f;
												num7 = 0.1f;
											}
											if (num3 > 6)
											{
												num6 *= 0.25f;
											}
											if (num3 > 12)
											{
												num7 *= 0.5f;
											}
											if (num3 < 4)
											{
												num7 *= 0.5f;
											}
											if (num4 < 45)
											{
												num6 *= 0.1f;
												num7 *= 0.1f;
											}
											float num8 = random.UniformFloat(0f, 1f);
											num8 -= num6;
											if (num5 == 0 && num8 < 0f)
											{
												num5 = 226;
											}
											num8 -= num7;
											if (num5 == 0 && num8 < 0f)
											{
												num5 = 229;
											}
											if (num5 != 0)
											{
												int face2 = random.UniformInt(0, 3);
												int data = BottomSuckerBlock.SetFace(BottomSuckerBlock.SetSubvariant(0, face2), CellFace.OppositeFace(face));
												int value = Terrain.MakeBlockValue(num5, 0, data);
												chunk.SetCellValueFast(i, num4, j, value);
											}
										}
									}
								}
								else
								{
									num3 = 0;
								}
							}
						}
					}
				}
			}
		}

		// Token: 0x06001D29 RID: 7465 RVA: 0x00105424 File Offset: 0x00103624
		public void GenerateCacti(TerrainChunk chunk)
		{
			if (!this.TGExtras)
			{
				return;
			}
			int x = chunk.Coords.X;
			int y = chunk.Coords.Y;
			TerrainContentsGenerator21.Random random = new TerrainContentsGenerator21.Random(this.m_seed + x + 1991 * y);
			if (!random.Bool(0.5f))
			{
				return;
			}
			int num = random.UniformInt(0, MathUtils.Max(1, 1));
			for (int i = 0; i < num; i++)
			{
				int num2 = random.UniformInt(3, 12);
				int num3 = random.UniformInt(3, 12);
				int humidityFast = chunk.GetHumidityFast(num2, num3);
				int temperatureFast = chunk.GetTemperatureFast(num2, num3);
				if (humidityFast < 6 && temperatureFast > 8)
				{
					for (int j = 0; j < 8; j++)
					{
						int num4 = num2 + random.UniformInt(-2, 2);
						int num5 = num3 + random.UniformInt(-2, 2);
						int num6 = 251;
						while (num6 >= 0)
						{
							int num7 = Terrain.ExtractContents(chunk.GetCellValueFast(num4, num6, num5));
							if (num7 != 0)
							{
								if (num7 == 7)
								{
									int k = num6 + 1;
									while (k <= num6 + 3 && chunk.GetCellContentsFast(num4 + 1, k, num5) == 0 && chunk.GetCellContentsFast(num4 - 1, k, num5) == 0 && chunk.GetCellContentsFast(num4, k, num5 + 1) == 0)
									{
										if (chunk.GetCellContentsFast(num4, k, num5 - 1) != 0)
										{
											break;
										}
										chunk.SetCellValueFast(num4, k, num5, Terrain.MakeBlockValue(127));
										k++;
									}
									break;
								}
								break;
							}
							else
							{
								num6--;
							}
						}
					}
				}
			}
		}

		// Token: 0x06001D2A RID: 7466 RVA: 0x001055AC File Offset: 0x001037AC
		public void GeneratePumpkins(TerrainChunk chunk)
		{
			if (!this.TGExtras)
			{
				return;
			}
			int x = chunk.Coords.X;
			int y = chunk.Coords.Y;
			TerrainContentsGenerator21.Random random = new TerrainContentsGenerator21.Random(this.m_seed + x + 1495 * y);
			if (!random.Bool(0.2f))
			{
				return;
			}
			int num = random.UniformInt(0, MathUtils.Max(1, 1));
			for (int i = 0; i < num; i++)
			{
				int num2 = random.UniformInt(1, 14);
				int num3 = random.UniformInt(1, 14);
				int humidityFast = chunk.GetHumidityFast(num2, num3);
				int temperatureFast = chunk.GetTemperatureFast(num2, num3);
				if (humidityFast >= 10 && temperatureFast > 6)
				{
					for (int j = 0; j < 5; j++)
					{
						int x2 = num2 + random.UniformInt(-1, 1);
						int z = num3 + random.UniformInt(-1, 1);
						int num4 = 254;
						while (num4 >= 0)
						{
							int num5 = Terrain.ExtractContents(chunk.GetCellValueFast(x2, num4, z));
							if (num5 != 0)
							{
								if (num5 == 8)
								{
									chunk.SetCellValueFast(x2, num4 + 1, z, random.Bool(0.25f) ? Terrain.MakeBlockValue(244) : Terrain.MakeBlockValue(131));
									break;
								}
								break;
							}
							else
							{
								num4--;
							}
						}
					}
				}
			}
		}

		// Token: 0x06001D2B RID: 7467 RVA: 0x001056F8 File Offset: 0x001038F8
		public void GenerateKelp(TerrainChunk chunk)
		{
			if (!this.TGExtras)
			{
				return;
			}
			int x = chunk.Coords.X;
			int y = chunk.Coords.Y;
			TerrainContentsGenerator21.Random random = new TerrainContentsGenerator21.Random(0);
			float num = 0f;
			for (int i = 0; i < 9; i++)
			{
				int num2 = i % 3 - 1;
				int num3 = i / 3 - 1;
				random.Reset(this.m_seed + x + num2 + 850 * (y + num3));
				if (random.Bool(0.2f))
				{
					num = MathUtils.Max(num, 0.025f);
					if (i == 4)
					{
						num = MathUtils.Max(num, 0.1f);
					}
				}
			}
			if (num == 0f)
			{
				return;
			}
			random.Reset(this.m_seed + x + 850 * y);
			int num4 = random.UniformInt(0, MathUtils.Max((int)(256f * num), 1));
			for (int j = 0; j < num4; j++)
			{
				int num5 = random.UniformInt(2, 13);
				int num6 = random.UniformInt(2, 13);
				int num7 = num5 + chunk.Origin.X;
				int num8 = num6 + chunk.Origin.Y;
				int num9 = random.UniformInt(10, 26);
				int num10 = 6;
				bool flag = true;
				if (this.CalculateOceanShoreDistance((float)num7, (float)num8) > 5f)
				{
					num10 = 4;
					flag = false;
				}
				if (num9 > 0)
				{
					for (int k = 0; k < num9; k++)
					{
						int x2 = num5 + random.UniformInt(-2, 2);
						int z = num6 + random.UniformInt(-2, 2);
						int num11 = 0;
						for (int num12 = 254; num12 >= 0; num12--)
						{
							int num13 = Terrain.ExtractContents(chunk.GetCellValueFast(x2, num12, z));
							Block block = BlocksManager.Blocks[num13];
							if (num13 != 0)
							{
								if (!(block is WaterBlock))
								{
									if ((num13 == 2 || num13 == 7 || num13 == 72) && num11 >= 2)
									{
										int num14 = flag ? random.UniformInt(num11 - 2, num11 - 1) : random.UniformInt(num11 - 1, num11);
										for (int l = 0; l < num14; l++)
										{
											chunk.SetCellValueFast(x2, num12 + 1 + l, z, Terrain.MakeBlockValue(232));
										}
										break;
									}
									break;
								}
								else
								{
									num11++;
									if (num11 > num10)
									{
										break;
									}
								}
							}
						}
					}
				}
			}
		}

		// Token: 0x06001D2C RID: 7468 RVA: 0x0010593C File Offset: 0x00103B3C
		public void GenerateSeagrass(TerrainChunk chunk)
		{
			if (!this.TGExtras)
			{
				return;
			}
			int x = chunk.Coords.X;
			int y = chunk.Coords.Y;
			TerrainContentsGenerator21.Random random = new TerrainContentsGenerator21.Random(this.m_seed + x + 378 * y);
			for (int i = 0; i < 6; i++)
			{
				int num = random.UniformInt(1, 14);
				int num2 = random.UniformInt(1, 14);
				int num3 = chunk.Origin.X + num;
				int num4 = chunk.Origin.Y + num2;
				bool flag = this.CalculateOceanShoreDistance((float)num3, (float)num4) < 10f;
				int num5 = random.UniformInt(1, 3);
				for (int j = 0; j < num5; j++)
				{
					int x2 = num + random.UniformInt(-1, 1);
					int z = num2 + random.UniformInt(-1, 1);
					int num6 = 0;
					for (int num7 = 254; num7 >= 0; num7--)
					{
						int num8 = Terrain.ExtractContents(chunk.GetCellValueFast(x2, num7, z));
						if (num8 != 0)
						{
							if (num8 == 18)
							{
								num6++;
								if (num6 > 16)
								{
									break;
								}
							}
							else
							{
								if (num6 > 1 && (num8 == 2 || num8 == 7 || num8 == 72 || num8 == 3))
								{
									int x3 = (!random.Bool(0.1f)) ? 1 : 2;
									x3 = (flag ? MathUtils.Min(x3, num6 - 1) : MathUtils.Min(x3, num6));
									for (int k = 0; k < x3; k++)
									{
										chunk.SetCellValueFast(x2, num7 + 1 + k, z, Terrain.MakeBlockValue(233));
									}
									break;
								}
								break;
							}
						}
					}
				}
			}
		}

		// Token: 0x06001D2D RID: 7469 RVA: 0x00105AE0 File Offset: 0x00103CE0
		public void GenerateIvy(TerrainChunk chunk)
		{
			if (!this.TGExtras)
			{
				return;
			}
			TerrainContentsGenerator21.Random random = new TerrainContentsGenerator21.Random(this.m_seed + chunk.Coords.X + 2191 * chunk.Coords.Y);
			int num = random.UniformInt(0, MathUtils.Max(12, 1));
			for (int i = 0; i < num; i++)
			{
				int num2 = random.UniformInt(4, 11);
				int num3 = random.UniformInt(4, 11);
				int humidityFast = chunk.GetHumidityFast(num2, num3);
				int temperatureFast = chunk.GetTemperatureFast(num2, num3);
				if (humidityFast > 10 && temperatureFast > 10)
				{
					int num4 = chunk.CalculateTopmostCellHeight(num2, num3);
					int j = 0;
					while (j < 100)
					{
						int num5 = num2 + random.UniformInt(-3, 3);
						int num6 = MathUtils.Clamp(num4 + random.UniformInt(-10, 1), 1, 255);
						int num7 = num3 + random.UniformInt(-3, 3);
						int num10 = Terrain.ExtractContents(chunk.GetCellValueFast(num5, num6, num7));
						if (num10 <= 9)
						{
							if (num10 - 2 <= 1 || num10 - 8 <= 1)
							{
								goto IL_10B;
							}
						}
						else if (num10 == 12 || num10 - 66 <= 1)
						{
							goto IL_10B;
						}
						IL_246:
						j++;
						continue;
						IL_10B:
						int num8 = random.UniformInt(0, 3);
						int k = 0;
						while (k < 4)
						{
							int face = (k + num8) % 4;
							Point3 point = CellFace.FaceToPoint3(face);
							if (chunk.GetCellContentsFast(num5 + point.X, num6, num7 + point.Z) == 0)
							{
								int num9 = num6 - 1;
								while (num9 >= 1 && chunk.GetCellContentsFast(num5 + point.X, num9, num7 + point.Z) == 0 && chunk.GetCellContentsFast(num5, num9, num7) != 0)
								{
									num9--;
								}
								if (chunk.GetCellContentsFast(num5 + point.X, num9, num7 + point.Z) == 0)
								{
									num9++;
									int value = Terrain.MakeBlockValue(197, 0, IvyBlock.SetFace(0, CellFace.OppositeFace(face)));
									while (num9 >= 1)
									{
										if (chunk.GetCellContentsFast(num5 + point.X, num9, num7 + point.Z) != 0)
										{
											break;
										}
										chunk.SetCellValueFast(num5 + point.X, num9, num7 + point.Z, value);
										if (IvyBlock.IsGrowthStopCell(num5 + point.X, num9, num7 + point.Z))
										{
											break;
										}
										num9--;
									}
									break;
								}
								break;
							}
							else
							{
								k++;
							}
						}
						goto IL_246;
					}
				}
			}
		}

		// Token: 0x06001D2E RID: 7470 RVA: 0x00105D50 File Offset: 0x00103F50
		public void GenerateTraps(TerrainChunk chunk)
		{
			if (!this.TGExtras)
			{
				return;
			}
			int x = chunk.Coords.X;
			int y = chunk.Coords.Y;
			Terrain terrain = this.m_subsystemTerrain.Terrain;
			TerrainContentsGenerator21.Random random = new TerrainContentsGenerator21.Random(this.m_seed + x + 2113 * y);
			if (!random.Bool(0.15f) || this.CalculateOceanShoreDistance((float)chunk.Origin.X, (float)chunk.Origin.Y) <= 50f)
			{
				return;
			}
			int num = random.UniformInt(0, MathUtils.Max(2, 1));
			for (int i = 0; i < num; i++)
			{
				int num2 = random.UniformInt(2, 5);
				int num3 = random.UniformInt(2, 5);
				int num4 = random.UniformInt(1, 16 - num2 - 2);
				int num5 = random.UniformInt(1, 16 - num3 - 2);
				bool flag = random.UniformFloat(0f, 1f) < 0.5f;
				int num6 = random.UniformInt(3, 5);
				int? num7 = null;
				for (int num8 = num4 - 1; num8 < num4 + num2 + 1; num8++)
				{
					for (int j = num5 - 1; j < num5 + num3 + 1; j++)
					{
						int num9 = chunk.CalculateTopmostCellHeight(num8, j);
						int num10 = MathUtils.Max(num9 - 20, 5);
						while (num9 >= num10 && chunk.GetCellContentsFast(num8, num9, j) != 8)
						{
							num9--;
						}
						if (num7 != null)
						{
							int? num12 = num7;
							int num13 = num9;
							if (!(num12.GetValueOrDefault() == num13 & num12 != null))
							{
								break;
							}
						}
						num7 = new int?(num9);
						if (chunk.GetCellContentsFast(num8, num9, j) != 8)
						{
							break;
						}
					}
				}
				if (num7 != null)
				{
					int? num12 = num7 - num6;
					int num13 = 5;
					if (!(num12.GetValueOrDefault() < num13 & num12 != null))
					{
						for (int k = num4; k < num4 + num2; k++)
						{
							for (int l = num5; l < num5 + num3; l++)
							{
								int num11 = num7.Value - 1;
								for (;;)
								{
									int num14 = num11;
									int? num15 = num7;
									num13 = num6;
									num12 = ((num15 != null) ? new int?(num15.GetValueOrDefault() - num13 + 1) : null);
									if (!(num14 >= num12.GetValueOrDefault() & num12 != null))
									{
										break;
									}
									chunk.SetCellValueFast(k, num11, l, Terrain.MakeBlockValue(0));
									num11--;
								}
								chunk.SetCellValueFast(k, num7.Value, l, Terrain.MakeBlockValue(87));
								if (flag)
								{
									int data = SpikedPlankBlock.SetSpikesState(0, random.UniformFloat(0f, 1f) < 0.33f);
									chunk.SetCellValueFast(k, num7.Value - num6 + 1, l, Terrain.MakeBlockValue(86, 0, data));
								}
							}
						}
					}
				}
			}
		}

		// Token: 0x06001D2F RID: 7471 RVA: 0x0010605C File Offset: 0x0010425C
		public void GenerateGraves(TerrainChunk chunk)
		{
			if (!this.TGExtras)
			{
				return;
			}
			int x = chunk.Coords.X;
			int y = chunk.Coords.Y;
			TerrainContentsGenerator21.Random random = new TerrainContentsGenerator21.Random((int)MathUtils.Hash((uint)(this.m_seed + x + 10323 * y)));
			if (random.UniformFloat(0f, 1f) >= 0.033f || this.CalculateOceanShoreDistance((float)chunk.Origin.X, (float)chunk.Origin.Y) <= 10f)
			{
				return;
			}
			int num = random.UniformInt(0, MathUtils.Max(1, 1));
			for (int i = 0; i < num; i++)
			{
				int num2 = random.UniformInt(6, 9);
				int num3 = random.UniformInt(6, 9);
				int num4 = random.Bool(0.2f) ? random.UniformInt(6, 20) : random.UniformInt(1, 5);
				bool flag = random.Bool(0.5f);
				for (int j = 0; j < num4; j++)
				{
					int num5 = num2 + random.UniformInt(-4, 4);
					int num6 = num3 + random.UniformInt(-4, 4);
					int num7 = chunk.CalculateTopmostCellHeight(num5, num6);
					if (num7 >= 10 && num7 <= 246)
					{
						int num8 = random.UniformInt(0, 3);
						int k = 0;
						IL_6B1:
						while (k < 4)
						{
							int num9 = (k + num8) % 4;
							Point3 p = CellFace.FaceToPoint3(num9);
							Point3 p2 = new Point3(-p.Z, p.Y, p.X);
							int num10 = (p.X < 0) ? (num5 - 2) : (num5 - 1);
							int num11 = (p.X > 0) ? (num5 + 2) : (num5 + 1);
							int num12 = (p.Z < 0) ? (num6 - 2) : (num6 - 1);
							int num13 = (p.Z > 0) ? (num6 + 2) : (num6 + 1);
							for (int l = num10; l <= num11; l++)
							{
								for (int m = num7 - 2; m <= num7 + 2; m++)
								{
									int n = num12;
									while (n <= num13)
									{
										int num14 = Terrain.ExtractContents(chunk.GetCellValueFast(l, m, n));
										Block block = BlocksManager.Blocks[num14];
										if (m > num7)
										{
											if (block.IsCollidable)
											{
												goto IL_6AB;
											}
										}
										else if (num14 != 8 && num14 != 2 && num14 != 7 && num14 != 3 && num14 != 4)
										{
											goto IL_6AB;
										}
										n++;
										continue;
										IL_6AB:
										k++;
										goto IL_6B1;
									}
								}
							}
							int num15 = random.UniformInt(0, 7);
							int data = GravestoneBlock.SetVariant(GravestoneBlock.SetRotation(0, num9 % 2), num15);
							int? num16 = null;
							int contents = 217;
							int contents2 = 136;
							if (num15 >= 4 && !flag)
							{
								int cellContentsFast = chunk.GetCellContentsFast(num5, num7, num6);
								if (cellContentsFast == 7 || cellContentsFast == 4)
								{
									num16 = new int?(Terrain.MakeBlockValue(4));
									contents = 51;
									contents2 = 52;
								}
								else if (random.UniformFloat(0f, 1f) < 0.5f)
								{
									num16 = new int?(Terrain.MakeBlockValue(3));
									contents = 217;
									contents2 = 136;
								}
								else
								{
									num16 = new int?(Terrain.MakeBlockValue(67));
									contents = 96;
									contents2 = 95;
								}
							}
							bool flag2 = num16 != null && random.Bool(0.33f);
							float num17 = random.UniformFloat(0f, 1f);
							float num18 = random.UniformFloat(0f, 1f);
							int num19 = random.UniformInt(-1, 0);
							int num20 = random.UniformInt(1, 2);
							int num21 = flag2 ? (num7 + 2) : (num7 + 1);
							chunk.SetCellValueFast(num5, num21, num6, Terrain.MakeBlockValue(189, 0, data));
							for (int num22 = num19; num22 <= num20; num22++)
							{
								int num23 = num5 + p.X * num22;
								int num24 = num6 + p.Z * num22;
								if (num22 == 0 || num22 == 1)
								{
									chunk.SetCellValueFast(num23, num21 - 2, num24, Terrain.MakeBlockValue(190));
									if (num16 != null)
									{
										chunk.SetCellValueFast(num23, num21 - 1, num24, num16.Value);
										if (num22 == 1)
										{
											int num25 = 0;
											if (num18 < 0.2f)
											{
												num25 = Terrain.MakeBlockValue(20);
											}
											else if (num18 < 0.3f)
											{
												num25 = Terrain.MakeBlockValue(24);
											}
											else if (num18 < 0.4f)
											{
												num25 = Terrain.MakeBlockValue(25);
											}
											else if (num18 < 0.5f)
											{
												num25 = Terrain.MakeBlockValue(31, 0, 4);
											}
											else if (num18 < 0.6f)
											{
												num25 = Terrain.MakeBlockValue(132, 0, CellFace.OppositeFace(num9));
											}
											if (num25 != 0)
											{
												chunk.SetCellValueFast(num23, num21, num24, num25);
											}
										}
									}
								}
								if (flag2)
								{
									if (num17 < 0.3f)
									{
										int value = Terrain.MakeBlockValue(contents, 0, StairsBlock.SetRotation(0, CellFace.Point3ToFace(p2, 5)));
										int value2 = Terrain.MakeBlockValue(contents, 0, StairsBlock.SetRotation(0, CellFace.OppositeFace(CellFace.Point3ToFace(p2, 5))));
										chunk.SetCellValueFast(num23 + p2.X, num21 - 1, num24 + p2.Z, value);
										chunk.SetCellValueFast(num23 - p2.X, num21 - 1, num24 - p2.Z, value2);
										if (num22 == -1)
										{
											int value3 = Terrain.MakeBlockValue(contents, 0, StairsBlock.SetRotation(0, CellFace.OppositeFace(CellFace.Point3ToFace(p, 5))));
											chunk.SetCellValueFast(num23, num21 - 1, num24, value3);
										}
										if (num22 == 2)
										{
											int value4 = Terrain.MakeBlockValue(contents, 0, StairsBlock.SetRotation(0, CellFace.Point3ToFace(p, 5)));
											chunk.SetCellValueFast(num23, num21 - 1, num24, value4);
										}
									}
									else if (num17 < 0.4f)
									{
										chunk.SetCellValueFast(num23 + p2.X, num21 - 1, num24 + p2.Z, Terrain.MakeBlockValue(contents2));
										chunk.SetCellValueFast(num23 - p2.X, num21 - 1, num24 - p2.Z, Terrain.MakeBlockValue(contents2));
										if (num22 == -1)
										{
											chunk.SetCellValueFast(num23, num21 - 1, num24, Terrain.MakeBlockValue(contents2));
										}
										if (num22 == 2)
										{
											chunk.SetCellValueFast(num23, num21 - 1, num24, Terrain.MakeBlockValue(contents2));
										}
									}
									else if (num17 < 0.6f)
									{
										if (num22 == 0 || num22 == 1)
										{
											chunk.SetCellValueFast(num23 + p2.X, num21 - 1, num24 + p2.Z, Terrain.MakeBlockValue(31, 0, CellFace.Point3ToFace(p2, 5)));
											chunk.SetCellValueFast(num23 - p2.X, num21 - 1, num24 - p2.Z, Terrain.MakeBlockValue(31, 0, CellFace.OppositeFace(CellFace.Point3ToFace(p2, 5))));
										}
										if (num22 == -1)
										{
											chunk.SetCellValueFast(num23, num21 - 1, num24, Terrain.MakeBlockValue(31, 0, CellFace.OppositeFace(num9)));
										}
										if (num22 == 2)
										{
											chunk.SetCellValueFast(num23, num21 - 1, num24, Terrain.MakeBlockValue(31, 0, num9));
										}
									}
								}
							}
							break;
						}
					}
				}
			}
		}

		// Token: 0x06001D30 RID: 7472 RVA: 0x00106740 File Offset: 0x00104940
		public void GenerateSnowAndIce(TerrainChunk chunk)
		{
			for (int i = 0; i < 16; i++)
			{
				for (int j = 0; j < 16; j++)
				{
					int num = i + chunk.Origin.X;
					int num2 = j + chunk.Origin.Y;
					int num3 = 254;
					while (num3 >= 0)
					{
						int cellValueFast = chunk.GetCellValueFast(i, num3, j);
						int num4 = Terrain.ExtractContents(cellValueFast);
						if (num4 != 0)
						{
							if (!SubsystemWeather.IsPlaceFrozen(chunk.GetTemperatureFast(i, j), num3))
							{
								break;
							}
							if (BlocksManager.Blocks[num4] is WaterBlock)
							{
								if (this.CalculateOceanShoreDistance((float)num, (float)num2) > -20f)
								{
									float num5 = (float)(1 + (int)(2f * MathUtils.Sqr(SimplexNoise.OctavedNoise((float)num, (float)num2, 0.2f, 1, 2f, 1f, false))));
									int k = 0;
									while ((float)k < num5)
									{
										if (num3 - k > 0)
										{
											if (!(BlocksManager.Blocks[chunk.GetCellContentsFast(i, num3 - k, j)] is WaterBlock))
											{
												break;
											}
											chunk.SetCellValueFast(i, num3 - k, j, 62);
										}
										k++;
									}
									if (SubsystemWeather.ShaftHasSnowOnIce(num, num2))
									{
										chunk.SetCellValueFast(i, num3 + 1, j, 61);
									}
								}
							}
							else if (SubsystemSnowBlockBehavior.CanSupportSnow(cellValueFast))
							{
								chunk.SetCellValueFast(i, num3 + 1, j, 61);
							}
							if (num4 == 8)
							{
								chunk.SetCellValueFast(i, num3, j, Terrain.MakeBlockValue(8, 0, 1));
								break;
							}
							break;
						}
						else
						{
							num3--;
						}
					}
				}
			}
		}

		// Token: 0x06001D31 RID: 7473 RVA: 0x001068B8 File Offset: 0x00104AB8
		public void PropagateFluidsDownwards(TerrainChunk chunk)
		{
			for (int i = 0; i < 16; i++)
			{
				for (int j = 0; j < 16; j++)
				{
					int num = TerrainChunk.CalculateCellIndex(i, 255, j);
					int num2 = 0;
					int num3 = 255;
					while (num3 >= 0)
					{
						int num4 = Terrain.ExtractContents(chunk.GetCellValueFast(num));
						if (num4 == 0 && num2 != 0 && BlocksManager.FluidBlocks[num2] != null)
						{
							chunk.SetCellValueFast(num, num2);
							num4 = num2;
						}
						num2 = num4;
						num3--;
						num--;
					}
				}
			}
		}

		// Token: 0x06001D32 RID: 7474 RVA: 0x00106934 File Offset: 0x00104B34
		public void UpdateFluidIsTop(TerrainChunk chunk)
		{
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
						if (num4 != num2 && BlocksManager.FluidBlocks[num4] != null && BlocksManager.FluidBlocks[num2] == null)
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

		// Token: 0x06001D33 RID: 7475 RVA: 0x001069D8 File Offset: 0x00104BD8
		public static void CreateBrushes()
		{
			TerrainContentsGenerator21.Random random = new TerrainContentsGenerator21.Random(17);
			for (int i = 0; i < 16; i++)
			{
				TerrainBrush terrainBrush = new TerrainBrush();
				int num = random.UniformInt(4, 12);
				for (int j = 0; j < num; j++)
				{
					Vector3 vector = 0.5f * Vector3.Normalize(new Vector3(random.UniformFloat(-1f, 1f), random.UniformFloat(-1f, 1f), random.UniformFloat(-1f, 1f)));
					int num2 = random.UniformInt(3, 8);
					Vector3 zero = Vector3.Zero;
					for (int k = 0; k < num2; k++)
					{
						terrainBrush.AddBox((int)MathUtils.Floor(zero.X), (int)MathUtils.Floor(zero.Y), (int)MathUtils.Floor(zero.Z), 1, 1, 1, 16);
						zero += vector;
					}
				}
				if (i == 0)
				{
					terrainBrush.AddCell(0, 0, 0, 150);
				}
				terrainBrush.Compile();
				TerrainContentsGenerator21.m_coalBrushes.Add(terrainBrush);
			}
			for (int l = 0; l < 16; l++)
			{
				TerrainBrush terrainBrush2 = new TerrainBrush();
				int num3 = random.UniformInt(3, 7);
				for (int m = 0; m < num3; m++)
				{
					Vector3 vector2 = 0.5f * Vector3.Normalize(new Vector3(random.UniformFloat(-1f, 1f), random.UniformFloat(-1f, 1f), random.UniformFloat(-1f, 1f)));
					int num4 = random.UniformInt(3, 6);
					Vector3 zero2 = Vector3.Zero;
					for (int n = 0; n < num4; n++)
					{
						terrainBrush2.AddBox((int)MathUtils.Floor(zero2.X), (int)MathUtils.Floor(zero2.Y), (int)MathUtils.Floor(zero2.Z), 1, 1, 1, 39);
						zero2 += vector2;
					}
				}
				terrainBrush2.Compile();
				TerrainContentsGenerator21.m_ironBrushes.Add(terrainBrush2);
			}
			for (int num5 = 0; num5 < 16; num5++)
			{
				TerrainBrush terrainBrush3 = new TerrainBrush();
				int num6 = random.UniformInt(4, 10);
				for (int num7 = 0; num7 < num6; num7++)
				{
					Vector3 vector3 = 0.5f * Vector3.Normalize(new Vector3(random.UniformFloat(-1f, 1f), random.UniformFloat(-2f, 2f), random.UniformFloat(-1f, 1f)));
					int num8 = random.UniformInt(3, 6);
					Vector3 zero3 = Vector3.Zero;
					for (int num9 = 0; num9 < num8; num9++)
					{
						terrainBrush3.AddBox((int)MathUtils.Floor(zero3.X), (int)MathUtils.Floor(zero3.Y), (int)MathUtils.Floor(zero3.Z), 1, 1, 1, 41);
						zero3 += vector3;
					}
				}
				terrainBrush3.Compile();
				TerrainContentsGenerator21.m_copperBrushes.Add(terrainBrush3);
			}
			for (int num10 = 0; num10 < 16; num10++)
			{
				TerrainBrush terrainBrush4 = new TerrainBrush();
				int num11 = random.UniformInt(8, 16);
				for (int num12 = 0; num12 < num11; num12++)
				{
					Vector3 vector4 = 0.5f * Vector3.Normalize(new Vector3(random.UniformFloat(-1f, 1f), random.UniformFloat(-0.25f, 0.25f), random.UniformFloat(-1f, 1f)));
					int num13 = random.UniformInt(4, 8);
					Vector3 zero4 = Vector3.Zero;
					for (int num14 = 0; num14 < num13; num14++)
					{
						terrainBrush4.AddBox((int)MathUtils.Floor(zero4.X), (int)MathUtils.Floor(zero4.Y), (int)MathUtils.Floor(zero4.Z), 1, 1, 1, 100);
						zero4 += vector4;
					}
				}
				terrainBrush4.Compile();
				TerrainContentsGenerator21.m_saltpeterBrushes.Add(terrainBrush4);
			}
			for (int num15 = 0; num15 < 16; num15++)
			{
				TerrainBrush terrainBrush5 = new TerrainBrush();
				int num16 = random.UniformInt(4, 10);
				for (int num17 = 0; num17 < num16; num17++)
				{
					Vector3 vector5 = 0.5f * Vector3.Normalize(new Vector3(random.UniformFloat(-1f, 1f), random.UniformFloat(-1f, 1f), random.UniformFloat(-1f, 1f)));
					int num18 = random.UniformInt(3, 6);
					Vector3 zero5 = Vector3.Zero;
					for (int num19 = 0; num19 < num18; num19++)
					{
						terrainBrush5.AddBox((int)MathUtils.Floor(zero5.X), (int)MathUtils.Floor(zero5.Y), (int)MathUtils.Floor(zero5.Z), 1, 1, 1, 101);
						zero5 += vector5;
					}
				}
				terrainBrush5.Compile();
				TerrainContentsGenerator21.m_sulphurBrushes.Add(terrainBrush5);
			}
			for (int num20 = 0; num20 < 16; num20++)
			{
				TerrainBrush terrainBrush6 = new TerrainBrush();
				int num21 = random.UniformInt(2, 6);
				for (int num22 = 0; num22 < num21; num22++)
				{
					Vector3 vector6 = 0.5f * Vector3.Normalize(new Vector3(random.UniformFloat(-1f, 1f), random.UniformFloat(-1f, 1f), random.UniformFloat(-1f, 1f)));
					int num23 = random.UniformInt(3, 6);
					Vector3 zero6 = Vector3.Zero;
					for (int num24 = 0; num24 < num23; num24++)
					{
						terrainBrush6.AddBox((int)MathUtils.Floor(zero6.X), (int)MathUtils.Floor(zero6.Y), (int)MathUtils.Floor(zero6.Z), 1, 1, 1, 112);
						zero6 += vector6;
					}
				}
				terrainBrush6.Compile();
				TerrainContentsGenerator21.m_diamondBrushes.Add(terrainBrush6);
			}
			for (int num25 = 0; num25 < 16; num25++)
			{
				TerrainBrush terrainBrush7 = new TerrainBrush();
				int num26 = random.UniformInt(4, 10);
				for (int num27 = 0; num27 < num26; num27++)
				{
					Vector3 vector7 = 0.5f * Vector3.Normalize(new Vector3(random.UniformFloat(-1f, 1f), random.UniformFloat(-1f, 1f), random.UniformFloat(-1f, 1f)));
					int num28 = random.UniformInt(3, 6);
					Vector3 zero7 = Vector3.Zero;
					for (int num29 = 0; num29 < num28; num29++)
					{
						terrainBrush7.AddBox((int)MathUtils.Floor(zero7.X), (int)MathUtils.Floor(zero7.Y), (int)MathUtils.Floor(zero7.Z), 1, 1, 1, 148);
						zero7 += vector7;
					}
				}
				terrainBrush7.Compile();
				TerrainContentsGenerator21.m_germaniumBrushes.Add(terrainBrush7);
			}
			for (int num30 = 0; num30 < 16; num30++)
			{
				TerrainBrush terrainBrush8 = new TerrainBrush();
				int num31 = random.UniformInt(16, 32);
				for (int num32 = 0; num32 < num31; num32++)
				{
					Vector3 vector8 = 0.5f * Vector3.Normalize(new Vector3(random.UniformFloat(-1f, 1f), random.UniformFloat(-0.75f, 0.75f), random.UniformFloat(-1f, 1f)));
					int num33 = random.UniformInt(6, 12);
					Vector3 zero8 = Vector3.Zero;
					for (int num34 = 0; num34 < num33; num34++)
					{
						terrainBrush8.AddBox((int)MathUtils.Floor(zero8.X), (int)MathUtils.Floor(zero8.Y), (int)MathUtils.Floor(zero8.Z), 1, 1, 1, 2);
						zero8 += vector8;
					}
				}
				terrainBrush8.Compile();
				TerrainContentsGenerator21.m_dirtPocketBrushes.Add(terrainBrush8);
			}
			for (int num35 = 0; num35 < 16; num35++)
			{
				TerrainBrush terrainBrush9 = new TerrainBrush();
				int num36 = random.UniformInt(16, 32);
				for (int num37 = 0; num37 < num36; num37++)
				{
					Vector3 vector9 = 0.5f * Vector3.Normalize(new Vector3(random.UniformFloat(-1f, 1f), random.UniformFloat(-0.75f, 0.75f), random.UniformFloat(-1f, 1f)));
					int num38 = random.UniformInt(6, 12);
					Vector3 zero9 = Vector3.Zero;
					for (int num39 = 0; num39 < num38; num39++)
					{
						terrainBrush9.AddBox((int)MathUtils.Floor(zero9.X), (int)MathUtils.Floor(zero9.Y), (int)MathUtils.Floor(zero9.Z), 1, 1, 1, 6);
						zero9 += vector9;
					}
				}
				terrainBrush9.Compile();
				TerrainContentsGenerator21.m_gravelPocketBrushes.Add(terrainBrush9);
			}
			for (int num40 = 0; num40 < 16; num40++)
			{
				TerrainBrush terrainBrush10 = new TerrainBrush();
				int num41 = random.UniformInt(16, 32);
				for (int num42 = 0; num42 < num41; num42++)
				{
					Vector3 vector10 = 0.5f * Vector3.Normalize(new Vector3(random.UniformFloat(-1f, 1f), random.UniformFloat(-0.75f, 0.75f), random.UniformFloat(-1f, 1f)));
					int num43 = random.UniformInt(6, 12);
					Vector3 zero10 = Vector3.Zero;
					for (int num44 = 0; num44 < num43; num44++)
					{
						terrainBrush10.AddBox((int)MathUtils.Floor(zero10.X), (int)MathUtils.Floor(zero10.Y), (int)MathUtils.Floor(zero10.Z), 1, 1, 1, 66);
						zero10 += vector10;
					}
				}
				terrainBrush10.Compile();
				TerrainContentsGenerator21.m_limestonePocketBrushes.Add(terrainBrush10);
			}
			for (int num45 = 0; num45 < 16; num45++)
			{
				TerrainBrush terrainBrush11 = new TerrainBrush();
				int num46 = random.UniformInt(16, 32);
				for (int num47 = 0; num47 < num46; num47++)
				{
					Vector3 vector11 = 0.5f * Vector3.Normalize(new Vector3(random.UniformFloat(-1f, 1f), random.UniformFloat(-0.1f, 0.1f), random.UniformFloat(-1f, 1f)));
					int num48 = random.UniformInt(6, 12);
					Vector3 zero11 = Vector3.Zero;
					for (int num49 = 0; num49 < num48; num49++)
					{
						terrainBrush11.AddBox((int)MathUtils.Floor(zero11.X), (int)MathUtils.Floor(zero11.Y), (int)MathUtils.Floor(zero11.Z), 1, 1, 1, 72);
						zero11 += vector11;
					}
				}
				terrainBrush11.Compile();
				TerrainContentsGenerator21.m_clayPocketBrushes.Add(terrainBrush11);
			}
			for (int num50 = 0; num50 < 16; num50++)
			{
				TerrainBrush terrainBrush12 = new TerrainBrush();
				int num51 = random.UniformInt(16, 32);
				for (int num52 = 0; num52 < num51; num52++)
				{
					Vector3 vector12 = 0.5f * Vector3.Normalize(new Vector3(random.UniformFloat(-1f, 1f), random.UniformFloat(-0.75f, 0.75f), random.UniformFloat(-1f, 1f)));
					int num53 = random.UniformInt(6, 12);
					Vector3 zero12 = Vector3.Zero;
					for (int num54 = 0; num54 < num53; num54++)
					{
						terrainBrush12.AddBox((int)MathUtils.Floor(zero12.X), (int)MathUtils.Floor(zero12.Y), (int)MathUtils.Floor(zero12.Z), 1, 1, 1, 7);
						zero12 += vector12;
					}
				}
				terrainBrush12.Compile();
				TerrainContentsGenerator21.m_sandPocketBrushes.Add(terrainBrush12);
			}
			for (int num55 = 0; num55 < 16; num55++)
			{
				TerrainBrush terrainBrush13 = new TerrainBrush();
				int num56 = random.UniformInt(16, 32);
				for (int num57 = 0; num57 < num56; num57++)
				{
					Vector3 vector13 = 0.5f * Vector3.Normalize(new Vector3(random.UniformFloat(-1f, 1f), random.UniformFloat(-0.75f, 0.75f), random.UniformFloat(-1f, 1f)));
					int num58 = random.UniformInt(6, 12);
					Vector3 zero13 = Vector3.Zero;
					for (int num59 = 0; num59 < num58; num59++)
					{
						terrainBrush13.AddBox((int)MathUtils.Floor(zero13.X), (int)MathUtils.Floor(zero13.Y), (int)MathUtils.Floor(zero13.Z), 1, 1, 1, 67);
						zero13 += vector13;
					}
				}
				terrainBrush13.Compile();
				TerrainContentsGenerator21.m_basaltPocketBrushes.Add(terrainBrush13);
			}
			for (int num60 = 0; num60 < 16; num60++)
			{
				TerrainBrush terrainBrush14 = new TerrainBrush();
				int num61 = random.UniformInt(16, 32);
				for (int num62 = 0; num62 < num61; num62++)
				{
					Vector3 vector14 = 0.5f * Vector3.Normalize(new Vector3(random.UniformFloat(-1f, 1f), random.UniformFloat(-1f, 1f), random.UniformFloat(-1f, 1f)));
					int num63 = random.UniformInt(5, 10);
					Vector3 zero14 = Vector3.Zero;
					for (int num64 = 0; num64 < num63; num64++)
					{
						terrainBrush14.AddBox((int)MathUtils.Floor(zero14.X), (int)MathUtils.Floor(zero14.Y), (int)MathUtils.Floor(zero14.Z), 1, 1, 1, 3);
						zero14 += vector14;
					}
				}
				terrainBrush14.Compile();
				TerrainContentsGenerator21.m_granitePocketBrushes.Add(terrainBrush14);
			}
			int[] array = new int[]
			{
				4,
				6,
				8
			};
			for (int num65 = 0; num65 < 4 * array.Length; num65++)
			{
				TerrainBrush terrainBrush15 = new TerrainBrush();
				int num66 = array[num65 / 4];
				int num67 = num65 % 2 + 1;
				float num68 = (num65 % 4 == 2) ? 0.5f : 1f;
				bool circular = num65 % 4 >= 2;
				int num69 = (num65 % 4 == 1) ? (num66 * num66) : (2 * num66 * num66);
				for (int num70 = 0; num70 < num69; num70++)
				{
					Vector2 vector15 = random.UniformVector2(0f, (float)num66, circular);
					float num71 = vector15.Length();
					int num72 = random.UniformInt(3, 4);
					int sizeY = 1 + (int)MathUtils.Lerp(MathUtils.Max((float)(num66 / 3), 2.5f) * num68, 0f, num71 / (float)num66) + random.UniformInt(0, 1);
					terrainBrush15.AddBox((int)MathUtils.Floor(vector15.X), 0, (int)MathUtils.Floor(vector15.Y), num72, sizeY, num72, 0);
					terrainBrush15.AddBox((int)MathUtils.Floor(vector15.X), -num67, (int)MathUtils.Floor(vector15.Y), num72, num67, num72, 18);
				}
				terrainBrush15.Compile();
				TerrainContentsGenerator21.m_waterPocketBrushes.Add(terrainBrush15);
			}
			int[] array2 = new int[]
			{
				8,
				12,
				14,
				16
			};
			for (int num73 = 0; num73 < 4 * array2.Length; num73++)
			{
				TerrainBrush terrainBrush16 = new TerrainBrush();
				int num74 = array2[num73 / 4];
				int num75 = num74 + 2;
				float num76 = (num73 % 4 == 2) ? 0.5f : 1f;
				bool circular2 = num73 % 4 >= 2;
				int num77 = (num73 % 4 == 1) ? (num74 * num74) : (2 * num74 * num74);
				for (int num78 = 0; num78 < num77; num78++)
				{
					Vector2 vector16 = random.UniformVector2(0f, (float)num74, circular2);
					float num79 = vector16.Length();
					int num80 = random.UniformInt(3, 4);
					int sizeY2 = 1 + (int)MathUtils.Lerp(MathUtils.Max((float)(num74 / 3), 2.5f) * num76, 0f, num79 / (float)num74) + random.UniformInt(0, 1);
					int num81 = 1 + (int)MathUtils.Lerp((float)num75, 0f, num79 / (float)num74) + random.UniformInt(0, 1);
					terrainBrush16.AddBox((int)MathUtils.Floor(vector16.X), 0, (int)MathUtils.Floor(vector16.Y), num80, sizeY2, num80, 0);
					terrainBrush16.AddBox((int)MathUtils.Floor(vector16.X), -num81, (int)MathUtils.Floor(vector16.Y), num80, num81, num80, 92);
				}
				terrainBrush16.Compile();
				TerrainContentsGenerator21.m_magmaPocketBrushes.Add(terrainBrush16);
			}
			for (int num82 = 0; num82 < 7; num82++)
			{
				TerrainContentsGenerator21.m_caveBrushesByType.Add(new List<TerrainBrush>());
				for (int num83 = 0; num83 < 3; num83++)
				{
					TerrainBrush terrainBrush17 = new TerrainBrush();
					int num84 = 6 + 4 * num82;
					int max = 3 + num82 / 3;
					int max2 = 9 + num82;
					for (int num85 = 0; num85 < num84; num85++)
					{
						int num86 = random.UniformInt(2, max);
						int num87 = random.UniformInt(8, max2) - 2 * num86;
						Vector3 vector17 = 0.5f * new Vector3(random.UniformFloat(-1f, 1f), random.UniformFloat(0f, 1f), random.UniformFloat(-1f, 1f));
						Vector3 zero15 = Vector3.Zero;
						for (int num88 = 0; num88 < num87; num88++)
						{
							terrainBrush17.AddBox((int)MathUtils.Floor(zero15.X) - num86 / 2, (int)MathUtils.Floor(zero15.Y) - num86 / 2, (int)MathUtils.Floor(zero15.Z) - num86 / 2, num86, num86, num86, 0);
							zero15 += vector17;
						}
					}
					terrainBrush17.Compile();
					TerrainContentsGenerator21.m_caveBrushesByType[num82].Add(terrainBrush17);
				}
			}
		}

		// Token: 0x0400143C RID: 5180
		public static List<TerrainBrush> m_coalBrushes = new List<TerrainBrush>();

		// Token: 0x0400143D RID: 5181
		public static List<TerrainBrush> m_ironBrushes = new List<TerrainBrush>();

		// Token: 0x0400143E RID: 5182
		public static List<TerrainBrush> m_copperBrushes = new List<TerrainBrush>();

		// Token: 0x0400143F RID: 5183
		public static List<TerrainBrush> m_saltpeterBrushes = new List<TerrainBrush>();

		// Token: 0x04001440 RID: 5184
		public static List<TerrainBrush> m_sulphurBrushes = new List<TerrainBrush>();

		// Token: 0x04001441 RID: 5185
		public static List<TerrainBrush> m_diamondBrushes = new List<TerrainBrush>();

		// Token: 0x04001442 RID: 5186
		public static List<TerrainBrush> m_germaniumBrushes = new List<TerrainBrush>();

		// Token: 0x04001443 RID: 5187
		public static List<TerrainBrush> m_dirtPocketBrushes = new List<TerrainBrush>();

		// Token: 0x04001444 RID: 5188
		public static List<TerrainBrush> m_gravelPocketBrushes = new List<TerrainBrush>();

		// Token: 0x04001445 RID: 5189
		public static List<TerrainBrush> m_limestonePocketBrushes = new List<TerrainBrush>();

		// Token: 0x04001446 RID: 5190
		public static List<TerrainBrush> m_sandPocketBrushes = new List<TerrainBrush>();

		// Token: 0x04001447 RID: 5191
		public static List<TerrainBrush> m_basaltPocketBrushes = new List<TerrainBrush>();

		// Token: 0x04001448 RID: 5192
		public static List<TerrainBrush> m_granitePocketBrushes = new List<TerrainBrush>();

		// Token: 0x04001449 RID: 5193
		public static List<TerrainBrush> m_clayPocketBrushes = new List<TerrainBrush>();

		// Token: 0x0400144A RID: 5194
		public static List<TerrainBrush> m_waterPocketBrushes = new List<TerrainBrush>();

		// Token: 0x0400144B RID: 5195
		public static List<TerrainBrush> m_magmaPocketBrushes = new List<TerrainBrush>();

		// Token: 0x0400144C RID: 5196
		public static List<List<TerrainBrush>> m_caveBrushesByType = new List<List<TerrainBrush>>();

		// Token: 0x0400144D RID: 5197
		public SubsystemTerrain m_subsystemTerrain;

		// Token: 0x0400144E RID: 5198
		public SubsystemBottomSuckerBlockBehavior m_subsystemBottomSuckerBlockBehavior;

		// Token: 0x0400144F RID: 5199
		public WorldSettings m_worldSettings;

		// Token: 0x04001450 RID: 5200
		public int m_seed;

		// Token: 0x04001451 RID: 5201
		public Vector2? m_islandSize;

		// Token: 0x04001452 RID: 5202
		public Vector2 m_oceanCorner;

		// Token: 0x04001453 RID: 5203
		public Vector2 m_temperatureOffset;

		// Token: 0x04001454 RID: 5204
		public Vector2 m_humidityOffset;

		// Token: 0x04001455 RID: 5205
		public Vector2 m_mountainsOffset;

		// Token: 0x04001456 RID: 5206
		public Vector2 m_riversOffset;

		// Token: 0x04001457 RID: 5207
		public bool TGNewBiomeNoise;

		// Token: 0x04001458 RID: 5208
		public float TGBiomeScaling;

		// Token: 0x04001459 RID: 5209
		public float TGShoreFluctuations;

		// Token: 0x0400145A RID: 5210
		public float TGShoreFluctuationsScaling;

		// Token: 0x0400145B RID: 5211
		public float TGOceanSlope;

		// Token: 0x0400145C RID: 5212
		public float TGOceanSlopeVariation;

		// Token: 0x0400145D RID: 5213
		public float TGIslandsFrequency;

		// Token: 0x0400145E RID: 5214
		public float TGDensityBias;

		// Token: 0x0400145F RID: 5215
		public float TGHeightBias;

		// Token: 0x04001460 RID: 5216
		public float TGHillsStrength;

		// Token: 0x04001461 RID: 5217
		public float TGMountainsStrength;

		// Token: 0x04001462 RID: 5218
		public float TGMountainsPeriod;

		// Token: 0x04001463 RID: 5219
		public float TGMountainsPercentage;

		// Token: 0x04001464 RID: 5220
		public float TGRiversStrength;

		// Token: 0x04001465 RID: 5221
		public float TGTurbulenceStrength;

		// Token: 0x04001466 RID: 5222
		public float TGTurbulenceTopOffset;

		// Token: 0x04001467 RID: 5223
		public float TGTurbulencePower;

		// Token: 0x04001468 RID: 5224
		public static float TGSurfaceMultiplier;

		// Token: 0x04001469 RID: 5225
		public bool TGWater;

		// Token: 0x0400146A RID: 5226
		public bool TGExtras;

		// Token: 0x0400146B RID: 5227
		public bool TGCavesAndPockets;

		// Token: 0x020006DC RID: 1756
		public class Random
		{
			// Token: 0x0600307F RID: 12415 RVA: 0x00166EB3 File Offset: 0x001650B3
			public Random() : this(997 * TerrainContentsGenerator21.Random.m_counter++)
			{
			}

			// Token: 0x06003080 RID: 12416 RVA: 0x00166ECE File Offset: 0x001650CE
			public Random(int seed)
			{
				this.Reset(seed);
			}

			// Token: 0x06003081 RID: 12417 RVA: 0x00166EDD File Offset: 0x001650DD
			public void Reset(int seed)
			{
				this.m_seed = (ulong)((long)seed ^ 25214903917L);
			}

			// Token: 0x06003082 RID: 12418 RVA: 0x00166EF1 File Offset: 0x001650F1
			public int Sign()
			{
				if (this.Int() % 2 != 0)
				{
					return 1;
				}
				return -1;
			}

			// Token: 0x06003083 RID: 12419 RVA: 0x00166F00 File Offset: 0x00165100
			public bool Bool()
			{
				return this.Int() % 2 == 0;
			}

			// Token: 0x06003084 RID: 12420 RVA: 0x00166F0D File Offset: 0x0016510D
			public bool Bool(float probability)
			{
				return (float)this.Int() / 2.147484E+09f < probability;
			}

			// Token: 0x06003085 RID: 12421 RVA: 0x00166F1F File Offset: 0x0016511F
			public int Int()
			{
				this.m_seed = (this.m_seed * 25214903917UL + 11UL & 281474976710655UL);
				return (int)(this.m_seed >> 17);
			}

			// Token: 0x06003086 RID: 12422 RVA: 0x00166F4F File Offset: 0x0016514F
			public int UniformInt(int min, int max)
			{
				return (int)((long)min + (long)this.Int() * (long)(max - min + 1) / (long)((ulong)int.MinValue));
			}

			// Token: 0x06003087 RID: 12423 RVA: 0x00166F6C File Offset: 0x0016516C
			public float UniformFloat(float min, float max)
			{
				float num = (float)this.Int() / 2.147484E+09f;
				return min + num * (max - min);
			}

			// Token: 0x06003088 RID: 12424 RVA: 0x00166F90 File Offset: 0x00165190
			public float NormalFloat(float mean, float stddev)
			{
				float num = this.UniformFloat(0f, 1f);
				if ((double)num < 0.5)
				{
					float num2 = MathUtils.Sqrt(-2f * MathUtils.Log(num));
					float num3 = 0.32223243f + num2 * (1f + num2 * (0.3422421f + num2 * (0.020423122f + num2 * 4.536422E-05f)));
					float num4 = 0.09934846f + num2 * (0.58858156f + num2 * (0.5311035f + num2 * (0.10353775f + num2 * 0.00385607f)));
					return mean + stddev * (num3 / num4 - num2);
				}
				float num5 = MathUtils.Sqrt(-2f * MathUtils.Log(1f - num));
				float num6 = 0.32223243f + num5 * (1f + num5 * (0.3422421f + num5 * (0.020423122f + num5 * 4.536422E-05f)));
				float num7 = 0.09934846f + num5 * (0.58858156f + num5 * (0.5311035f + num5 * (0.10353775f + num5 * 0.00385607f)));
				return mean - stddev * (num6 / num7 - num5);
			}

			// Token: 0x06003089 RID: 12425 RVA: 0x001670A0 File Offset: 0x001652A0
			public Vector2 Vector2(float length, bool circular = false)
			{
				Vector2 v;
				float num;
				do
				{
					v = new Vector2(this.UniformFloat(-1f, 1f), this.UniformFloat(-1f, 1f));
					num = v.LengthSquared();
				}
				while (circular && num > 1f);
				return v * (length / MathUtils.Sqrt(num));
			}

			// Token: 0x0600308A RID: 12426 RVA: 0x001670F8 File Offset: 0x001652F8
			public Vector2 UniformVector2(float minLength, float maxLength, bool circular = false)
			{
				Vector2 v;
				float num;
				do
				{
					v = new Vector2(this.UniformFloat(-1f, 1f), this.UniformFloat(-1f, 1f));
					num = v.LengthSquared();
				}
				while (circular && num > 1f);
				return v * (this.UniformFloat(minLength, maxLength) / MathUtils.Sqrt(num));
			}

			// Token: 0x0600308B RID: 12427 RVA: 0x00167154 File Offset: 0x00165354
			public Vector3 Vector3(float length, bool spherical = false)
			{
				Vector3 v;
				float num;
				do
				{
					v = new Vector3(this.UniformFloat(-1f, 1f), this.UniformFloat(-1f, 1f), this.UniformFloat(-1f, 1f));
					num = v.LengthSquared();
				}
				while (spherical && num > 1f);
				return v * (length / MathUtils.Sqrt(num));
			}

			// Token: 0x0600308C RID: 12428 RVA: 0x001671BC File Offset: 0x001653BC
			public Vector3 UniformVector3(float minLength, float maxLength, bool spherical = false)
			{
				Vector3 v;
				float num;
				do
				{
					v = new Vector3(this.UniformFloat(-1f, 1f), this.UniformFloat(-1f, 1f), this.UniformFloat(-1f, 1f));
					num = v.LengthSquared();
				}
				while (spherical && num > 1f);
				return v * (this.UniformFloat(minLength, maxLength) / MathUtils.Sqrt(num));
			}

			// Token: 0x040022E7 RID: 8935
			public static int m_counter = (int)Stopwatch.GetTimestamp();

			// Token: 0x040022E8 RID: 8936
			public ulong m_seed;

			// Token: 0x040022E9 RID: 8937
			public const ulong m_multiplier = 25214903917UL;

			// Token: 0x040022EA RID: 8938
			public const ulong m_addend = 11UL;

			// Token: 0x040022EB RID: 8939
			public const ulong m_mask = 281474976710655UL;

			// Token: 0x040022EC RID: 8940
			public static readonly TerrainContentsGenerator21.Random GlobalRandom = new TerrainContentsGenerator21.Random(0);
		}

		// Token: 0x020006DD RID: 1757
		public class OldRandom
		{
			// Token: 0x0600308E RID: 12430 RVA: 0x00167240 File Offset: 0x00165440
			public OldRandom()
			{
				this.m_random = new TerrainContentsGenerator21.OldRandom.InternalRandom(997 * TerrainContentsGenerator21.OldRandom.m_seed++);
			}

			// Token: 0x0600308F RID: 12431 RVA: 0x00167266 File Offset: 0x00165466
			public OldRandom(int seed)
			{
				this.m_random = new TerrainContentsGenerator21.OldRandom.InternalRandom(seed);
			}

			// Token: 0x06003090 RID: 12432 RVA: 0x0016727A File Offset: 0x0016547A
			public int Sign()
			{
				if (this.m_random.Next() % 2 != 0)
				{
					return 1;
				}
				return -1;
			}

			// Token: 0x06003091 RID: 12433 RVA: 0x0016728E File Offset: 0x0016548E
			public bool Bool()
			{
				return this.m_random.Next() % 2 == 0;
			}

			// Token: 0x06003092 RID: 12434 RVA: 0x001672A0 File Offset: 0x001654A0
			public int UniformInt(int min, int max)
			{
				return this.m_random.Next(min, max + 1);
			}

			// Token: 0x06003093 RID: 12435 RVA: 0x001672B1 File Offset: 0x001654B1
			public float UniformFloat(float min, float max)
			{
				return (float)this.m_random.NextDouble() * (max - min) + min;
			}

			// Token: 0x06003094 RID: 12436 RVA: 0x001672C8 File Offset: 0x001654C8
			public float NormalFloat(float mean, float stddev)
			{
				float num = this.UniformFloat(0f, 1f);
				if ((double)num < 0.5)
				{
					float num2 = MathUtils.Sqrt(-2f * MathUtils.Log(num));
					float num3 = 0.32223243f + num2 * (1f + num2 * (0.3422421f + num2 * (0.020423122f + num2 * 4.536422E-05f)));
					float num4 = 0.09934846f + num2 * (0.58858156f + num2 * (0.5311035f + num2 * (0.10353775f + num2 * 0.00385607f)));
					return mean + stddev * (num3 / num4 - num2);
				}
				float num5 = MathUtils.Sqrt(-2f * MathUtils.Log(1f - num));
				float num6 = 0.32223243f + num5 * (1f + num5 * (0.3422421f + num5 * (0.020423122f + num5 * 4.536422E-05f)));
				float num7 = 0.09934846f + num5 * (0.58858156f + num5 * (0.5311035f + num5 * (0.10353775f + num5 * 0.00385607f)));
				return mean - stddev * (num6 / num7 - num5);
			}

			// Token: 0x06003095 RID: 12437 RVA: 0x001673D6 File Offset: 0x001655D6
			public Vector2 Vector2(float length)
			{
				return Engine.Vector2.Normalize(new Vector2(this.UniformFloat(-1f, 1f), this.UniformFloat(-1f, 1f))) * length;
			}

			// Token: 0x06003096 RID: 12438 RVA: 0x00167408 File Offset: 0x00165608
			public Vector2 UniformVector2(float minLength, float maxLength)
			{
				return Engine.Vector2.Normalize(new Vector2(this.UniformFloat(-1f, 1f), this.UniformFloat(-1f, 1f))) * this.UniformFloat(minLength, maxLength);
			}

			// Token: 0x06003097 RID: 12439 RVA: 0x00167444 File Offset: 0x00165644
			public Vector3 Vector3(float length)
			{
				return Engine.Vector3.Normalize(new Vector3(this.UniformFloat(-1f, 1f), this.UniformFloat(-1f, 1f), this.UniformFloat(-1f, 1f))) * length;
			}

			// Token: 0x06003098 RID: 12440 RVA: 0x00167494 File Offset: 0x00165694
			public Vector3 UniformVector3(float minLength, float maxLength)
			{
				return Engine.Vector3.Normalize(new Vector3(this.UniformFloat(-1f, 1f), this.UniformFloat(-1f, 1f), this.UniformFloat(-1f, 1f))) * this.UniformFloat(minLength, maxLength);
			}

			// Token: 0x040022ED RID: 8941
			public TerrainContentsGenerator21.OldRandom.InternalRandom m_random;

			// Token: 0x040022EE RID: 8942
			public static int m_seed = (int)Stopwatch.GetTimestamp();

			// Token: 0x040022EF RID: 8943
			public static readonly TerrainContentsGenerator21.OldRandom GlobalRandom = new TerrainContentsGenerator21.OldRandom(0);

			// Token: 0x020007CB RID: 1995
			public class InternalRandom
			{
				// Token: 0x060032D6 RID: 13014 RVA: 0x0016F4CC File Offset: 0x0016D6CC
				public InternalRandom(int seed)
				{
					this.m_seedArray = new int[56];
					int num = (seed == int.MinValue) ? int.MaxValue : Math.Abs(seed);
					int num2 = 161803398 - num;
					this.m_seedArray[55] = num2;
					int num3 = 1;
					for (int i = 1; i < 55; i++)
					{
						int num4 = 21 * i % 55;
						this.m_seedArray[num4] = num3;
						num3 = num2 - num3;
						if (num3 < 0)
						{
							num3 += int.MaxValue;
						}
						num2 = this.m_seedArray[num4];
					}
					for (int j = 1; j < 5; j++)
					{
						for (int k = 1; k < 56; k++)
						{
							this.m_seedArray[k] -= this.m_seedArray[1 + (k + 30) % 55];
							if (this.m_seedArray[k] < 0)
							{
								this.m_seedArray[k] += int.MaxValue;
							}
						}
					}
					this.m_inext = 0;
					this.m_inextp = 21;
				}

				// Token: 0x060032D7 RID: 13015 RVA: 0x0016F5C4 File Offset: 0x0016D7C4
				public double GetSampleForLargeRange()
				{
					int num = this.InternalSample();
					if (this.InternalSample() % 2 == 0)
					{
						num = -num;
					}
					return ((double)num + 2147483646.0) / 4294967293.0;
				}

				// Token: 0x060032D8 RID: 13016 RVA: 0x0016F5FC File Offset: 0x0016D7FC
				public int InternalSample()
				{
					int inext = this.m_inext;
					int inextp = this.m_inextp;
					if (++inext >= 56)
					{
						inext = 1;
					}
					if (++inextp >= 56)
					{
						inextp = 1;
					}
					int num = this.m_seedArray[inext] - this.m_seedArray[inextp];
					if (num == 2147483647)
					{
						num--;
					}
					if (num < 0)
					{
						num += int.MaxValue;
					}
					this.m_seedArray[inext] = num;
					this.m_inext = inext;
					this.m_inextp = inextp;
					return num;
				}

				// Token: 0x060032D9 RID: 13017 RVA: 0x0016F66F File Offset: 0x0016D86F
				public int Next()
				{
					return this.InternalSample();
				}

				// Token: 0x060032DA RID: 13018 RVA: 0x0016F677 File Offset: 0x0016D877
				public int Next(int maxValue)
				{
					if (maxValue < 0)
					{
						throw new ArgumentOutOfRangeException("maxValue");
					}
					return (int)(this.Sample() * (double)maxValue);
				}

				// Token: 0x060032DB RID: 13019 RVA: 0x0016F694 File Offset: 0x0016D894
				public int Next(int minValue, int maxValue)
				{
					if (minValue > maxValue)
					{
						throw new ArgumentOutOfRangeException("minValue");
					}
					long num = (long)(maxValue - minValue);
					if (num <= 2147483647L)
					{
						return (int)(this.Sample() * (double)num) + minValue;
					}
					return (int)((long)(this.GetSampleForLargeRange() * (double)num)) + minValue;
				}

				// Token: 0x060032DC RID: 13020 RVA: 0x0016F6D8 File Offset: 0x0016D8D8
				public void NextBytes(byte[] buffer)
				{
					if (buffer == null)
					{
						throw new ArgumentNullException("buffer");
					}
					for (int i = 0; i < buffer.Length; i++)
					{
						buffer[i] = (byte)(this.InternalSample() % 256);
					}
				}

				// Token: 0x060032DD RID: 13021 RVA: 0x0016F711 File Offset: 0x0016D911
				public double NextDouble()
				{
					return this.Sample();
				}

				// Token: 0x060032DE RID: 13022 RVA: 0x0016F719 File Offset: 0x0016D919
				public double Sample()
				{
					return (double)this.InternalSample() * 4.656612875245797E-10;
				}

				// Token: 0x04002600 RID: 9728
				public int m_inext;

				// Token: 0x04002601 RID: 9729
				public int m_inextp;

				// Token: 0x04002602 RID: 9730
				public int[] m_seedArray;
			}
		}

		// Token: 0x020006DE RID: 1758
		public class CavePoint
		{
			// Token: 0x040022F0 RID: 8944
			public Vector3 Position;

			// Token: 0x040022F1 RID: 8945
			public Vector3 Direction;

			// Token: 0x040022F2 RID: 8946
			public int BrushType;

			// Token: 0x040022F3 RID: 8947
			public int Length;

			// Token: 0x040022F4 RID: 8948
			public int StepsTaken;
		}

		// Token: 0x020006DF RID: 1759
		public class Grid2d
		{
			// Token: 0x170007EF RID: 2031
			// (get) Token: 0x0600309B RID: 12443 RVA: 0x00167508 File Offset: 0x00165708
			public int SizeX
			{
				get
				{
					return this.m_sizeX;
				}
			}

			// Token: 0x170007F0 RID: 2032
			// (get) Token: 0x0600309C RID: 12444 RVA: 0x00167510 File Offset: 0x00165710
			public int SizeY
			{
				get
				{
					return this.m_sizeY;
				}
			}

			// Token: 0x0600309D RID: 12445 RVA: 0x00167518 File Offset: 0x00165718
			public Grid2d(int sizeX, int sizeY)
			{
				this.m_sizeX = sizeX;
				this.m_sizeY = sizeY;
				this.m_data = new float[this.m_sizeX * this.m_sizeY];
			}

			// Token: 0x0600309E RID: 12446 RVA: 0x00167546 File Offset: 0x00165746
			public float Get(int x, int y)
			{
				return this.m_data[x + y * this.m_sizeX];
			}

			// Token: 0x0600309F RID: 12447 RVA: 0x00167559 File Offset: 0x00165759
			public void Set(int x, int y, float value)
			{
				this.m_data[x + y * this.m_sizeX] = value;
			}

			// Token: 0x060030A0 RID: 12448 RVA: 0x00167570 File Offset: 0x00165770
			public float Sample(float x, float y)
			{
				int num = (int)MathUtils.Floor(x);
				int num2 = (int)MathUtils.Floor(y);
				int num3 = (int)MathUtils.Ceiling(x);
				int num4 = (int)MathUtils.Ceiling(y);
				float f = x - (float)num;
				float f2 = y - (float)num2;
				float x2 = this.m_data[num + num2 * this.m_sizeX];
				float x3 = this.m_data[num3 + num2 * this.m_sizeX];
				float x4 = this.m_data[num + num4 * this.m_sizeX];
				float x5 = this.m_data[num3 + num4 * this.m_sizeX];
				float x6 = MathUtils.Lerp(x2, x3, f);
				float x7 = MathUtils.Lerp(x4, x5, f);
				return MathUtils.Lerp(x6, x7, f2);
			}

			// Token: 0x040022F5 RID: 8949
			public int m_sizeX;

			// Token: 0x040022F6 RID: 8950
			public int m_sizeY;

			// Token: 0x040022F7 RID: 8951
			public float[] m_data;
		}

		// Token: 0x020006E0 RID: 1760
		public class Grid3d
		{
			// Token: 0x170007F1 RID: 2033
			// (get) Token: 0x060030A1 RID: 12449 RVA: 0x0016761A File Offset: 0x0016581A
			public int SizeX
			{
				get
				{
					return this.m_sizeX;
				}
			}

			// Token: 0x170007F2 RID: 2034
			// (get) Token: 0x060030A2 RID: 12450 RVA: 0x00167622 File Offset: 0x00165822
			public int SizeY
			{
				get
				{
					return this.m_sizeY;
				}
			}

			// Token: 0x170007F3 RID: 2035
			// (get) Token: 0x060030A3 RID: 12451 RVA: 0x0016762A File Offset: 0x0016582A
			public int SizeZ
			{
				get
				{
					return this.m_sizeZ;
				}
			}

			// Token: 0x060030A4 RID: 12452 RVA: 0x00167634 File Offset: 0x00165834
			public Grid3d(int sizeX, int sizeY, int sizeZ)
			{
				this.m_sizeX = sizeX;
				this.m_sizeY = sizeY;
				this.m_sizeZ = sizeZ;
				this.m_sizeXY = this.m_sizeX * this.m_sizeY;
				this.m_data = new float[this.m_sizeX * this.m_sizeY * this.m_sizeZ];
			}

			// Token: 0x060030A5 RID: 12453 RVA: 0x00167690 File Offset: 0x00165890
			public void Get8(int x, int y, int z, out float v111, out float v211, out float v121, out float v221, out float v112, out float v212, out float v122, out float v222)
			{
				int num = x + y * this.m_sizeX + z * this.m_sizeXY;
				v111 = this.m_data[num];
				v211 = this.m_data[num + 1];
				v121 = this.m_data[num + this.m_sizeX];
				v221 = this.m_data[num + 1 + this.m_sizeX];
				v112 = this.m_data[num + this.m_sizeXY];
				v212 = this.m_data[num + 1 + this.m_sizeXY];
				v122 = this.m_data[num + this.m_sizeX + this.m_sizeXY];
				v222 = this.m_data[num + 1 + this.m_sizeX + this.m_sizeXY];
			}

			// Token: 0x060030A6 RID: 12454 RVA: 0x00167749 File Offset: 0x00165949
			public float Get(int x, int y, int z)
			{
				return this.m_data[x + y * this.m_sizeX + z * this.m_sizeXY];
			}

			// Token: 0x060030A7 RID: 12455 RVA: 0x00167765 File Offset: 0x00165965
			public void Set(int x, int y, int z, float value)
			{
				this.m_data[x + y * this.m_sizeX + z * this.m_sizeXY] = value;
			}

			// Token: 0x060030A8 RID: 12456 RVA: 0x00167784 File Offset: 0x00165984
			public float Sample(float x, float y, float z)
			{
				int num = (int)MathUtils.Floor(x);
				int num2 = (int)MathUtils.Ceiling(x);
				int num3 = (int)MathUtils.Floor(y);
				int num4 = (int)MathUtils.Ceiling(y);
				int num5 = (int)MathUtils.Floor(z);
				int num6 = (int)MathUtils.Ceiling(z);
				float f = x - (float)num;
				float f2 = y - (float)num3;
				float f3 = z - (float)num5;
				float x2 = this.m_data[num + num3 * this.m_sizeX + num5 * this.m_sizeX * this.m_sizeY];
				float x3 = this.m_data[num2 + num3 * this.m_sizeX + num5 * this.m_sizeX * this.m_sizeY];
				float x4 = this.m_data[num + num4 * this.m_sizeX + num5 * this.m_sizeX * this.m_sizeY];
				float x5 = this.m_data[num2 + num4 * this.m_sizeX + num5 * this.m_sizeX * this.m_sizeY];
				float x6 = this.m_data[num + num3 * this.m_sizeX + num6 * this.m_sizeX * this.m_sizeY];
				float x7 = this.m_data[num2 + num3 * this.m_sizeX + num6 * this.m_sizeX * this.m_sizeY];
				float x8 = this.m_data[num + num4 * this.m_sizeX + num6 * this.m_sizeX * this.m_sizeY];
				float x9 = this.m_data[num2 + num4 * this.m_sizeX + num6 * this.m_sizeX * this.m_sizeY];
				float x10 = MathUtils.Lerp(x2, x3, f);
				float x11 = MathUtils.Lerp(x4, x5, f);
				float x12 = MathUtils.Lerp(x6, x7, f);
				float x13 = MathUtils.Lerp(x8, x9, f);
				float x14 = MathUtils.Lerp(x10, x11, f2);
				float x15 = MathUtils.Lerp(x12, x13, f2);
				return MathUtils.Lerp(x14, x15, f3);
			}

			// Token: 0x040022F8 RID: 8952
			public int m_sizeX;

			// Token: 0x040022F9 RID: 8953
			public int m_sizeY;

			// Token: 0x040022FA RID: 8954
			public int m_sizeZ;

			// Token: 0x040022FB RID: 8955
			public int m_sizeXY;

			// Token: 0x040022FC RID: 8956
			public float[] m_data;
		}
	}
}
