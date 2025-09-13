using System;
using Engine;
using Engine.Graphics;

namespace Game
{
	// Token: 0x0200011E RID: 286
	public class TreasureGeneratorBlock : Block
	{
		// Token: 0x060005DC RID: 1500 RVA: 0x00022AA6 File Offset: 0x00020CA6
		public override void GenerateTerrainVertices(BlockGeometryGenerator generator, TerrainGeometry geometry, int value, int x, int y, int z)
		{
		}

		// Token: 0x060005DD RID: 1501 RVA: 0x00022AA8 File Offset: 0x00020CA8
		public override void DrawBlock(PrimitivesRenderer3D primitivesRenderer, int value, Color color, float size, ref Matrix matrix, DrawBlockEnvironmentData environmentData)
		{
		}

		// Token: 0x040002A8 RID: 680
		public const int Index = 190;
	}
}
