using System;
using Engine;

namespace Game
{
	// Token: 0x020002F0 RID: 752
	public interface ITerrainContentsGenerator
	{
		// Token: 0x1700033E RID: 830
		// (get) Token: 0x060019B0 RID: 6576
		int OceanLevel { get; }

		// Token: 0x060019B1 RID: 6577
		Vector3 FindCoarseSpawnPosition();

		// Token: 0x060019B2 RID: 6578
		float CalculateOceanShoreDistance(float x, float z);

		// Token: 0x060019B3 RID: 6579
		float CalculateHeight(float x, float z);

		// Token: 0x060019B4 RID: 6580
		int CalculateTemperature(float x, float z);

		// Token: 0x060019B5 RID: 6581
		int CalculateHumidity(float x, float z);

		// Token: 0x060019B6 RID: 6582
		float CalculateMountainRangeFactor(float x, float z);

		// Token: 0x060019B7 RID: 6583
		void GenerateChunkContentsPass1(TerrainChunk chunk);

		// Token: 0x060019B8 RID: 6584
		void GenerateChunkContentsPass2(TerrainChunk chunk);

		// Token: 0x060019B9 RID: 6585
		void GenerateChunkContentsPass3(TerrainChunk chunk);

		// Token: 0x060019BA RID: 6586
		void GenerateChunkContentsPass4(TerrainChunk chunk);
	}
}
