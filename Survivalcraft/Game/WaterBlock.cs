using System;
using Engine;

namespace Game
{
	// Token: 0x02000120 RID: 288
	public class WaterBlock : FluidBlock
	{
		// Token: 0x060005E2 RID: 1506 RVA: 0x00022B6F File Offset: 0x00020D6F
		public WaterBlock() : base(WaterBlock.WaterMaxLevel)
		{
		}

		// Token: 0x060005E3 RID: 1507 RVA: 0x00022B7C File Offset: 0x00020D7C
		public override void GenerateTerrainVertices(BlockGeometryGenerator generator, TerrainGeometry geometry, int value, int x, int y, int z)
		{
			Color color;
			Color sideColor = color = BlockColorsMap.WaterColorsMap.Lookup(generator.Terrain, x, y, z);
			sideColor.A = byte.MaxValue;
			Color topColor = color;
			topColor.A = 0;
			base.GenerateFluidTerrainVertices(generator, value, x, y, z, sideColor, topColor, geometry.TransparentSubsetsByFace);
		}

		// Token: 0x040002AA RID: 682
		public const int Index = 18;

		// Token: 0x040002AB RID: 683
		public static int WaterMaxLevel = 7;
	}
}
