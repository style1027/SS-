using System;
using Engine;
using Engine.Graphics;

namespace Game
{
	// Token: 0x0200006E RID: 110
	public abstract class FlatBlock : Block
	{
		// Token: 0x06000298 RID: 664 RVA: 0x000124EC File Offset: 0x000106EC
		public override void GenerateTerrainVertices(BlockGeometryGenerator generator, TerrainGeometry geometry, int value, int x, int y, int z)
		{
		}

		// Token: 0x06000299 RID: 665 RVA: 0x000124EE File Offset: 0x000106EE
		public override void DrawBlock(PrimitivesRenderer3D primitivesRenderer, int value, Color color, float size, ref Matrix matrix, DrawBlockEnvironmentData environmentData)
		{
			BlocksManager.DrawFlatOrImageExtrusionBlock(primitivesRenderer, value, size, ref matrix, null, color, false, environmentData);
		}
	}
}
