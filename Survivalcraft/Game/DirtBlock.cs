using System;
using Engine;

namespace Game
{
	// Token: 0x0200005D RID: 93
	public class DirtBlock : CubeBlock
	{
		// Token: 0x060001FD RID: 509 RVA: 0x0000ED93 File Offset: 0x0000CF93
		public override void GenerateTerrainVertices(BlockGeometryGenerator generator, TerrainGeometry geometry, int value, int x, int y, int z)
		{
			generator.GenerateCubeVertices(this, value, x, y, z, Color.White, geometry.OpaqueSubsetsByFace);
		}

		// Token: 0x0400011C RID: 284
		public const int Index = 2;
	}
}
