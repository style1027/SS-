using System;
using Engine;
using Engine.Graphics;

namespace Game
{
	// Token: 0x0200004F RID: 79
	public abstract class CubeBlock : Block
	{
		// Token: 0x060001CD RID: 461 RVA: 0x0000E0E3 File Offset: 0x0000C2E3
		public override void GenerateTerrainVertices(BlockGeometryGenerator generator, TerrainGeometry geometry, int value, int x, int y, int z)
		{
			generator.GenerateCubeVertices(this, value, x, y, z, Color.White, geometry.OpaqueSubsetsByFace);
		}

		// Token: 0x060001CE RID: 462 RVA: 0x0000E0FE File Offset: 0x0000C2FE
		public override void DrawBlock(PrimitivesRenderer3D primitivesRenderer, int value, Color color, float size, ref Matrix matrix, DrawBlockEnvironmentData environmentData)
		{
			BlocksManager.DrawCubeBlock(primitivesRenderer, value, new Vector3(size), ref matrix, color, color, environmentData);
		}
	}
}
