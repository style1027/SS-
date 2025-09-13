using System;
using Engine;

namespace Game
{
	// Token: 0x0200000F RID: 15
	public abstract class AlphaTestCubeBlock : CubeBlock
	{
		// Token: 0x060000C3 RID: 195 RVA: 0x00009595 File Offset: 0x00007795
		public override void GenerateTerrainVertices(BlockGeometryGenerator generator, TerrainGeometry geometry, int value, int x, int y, int z)
		{
			generator.GenerateCubeVertices(this, value, x, y, z, Color.White, geometry.AlphaTestSubsetsByFace);
		}
	}
}
