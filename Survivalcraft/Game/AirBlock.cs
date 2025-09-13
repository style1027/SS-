using System;
using Engine;
using Engine.Graphics;

namespace Game
{
	// Token: 0x0200000E RID: 14
	public class AirBlock : Block
	{
		// Token: 0x060000C0 RID: 192 RVA: 0x00009589 File Offset: 0x00007789
		public override void DrawBlock(PrimitivesRenderer3D primitivesRenderer, int value, Color color, float size, ref Matrix matrix, DrawBlockEnvironmentData environmentData)
		{
		}

		// Token: 0x060000C1 RID: 193 RVA: 0x0000958B File Offset: 0x0000778B
		public override void GenerateTerrainVertices(BlockGeometryGenerator generator, TerrainGeometry geometry, int value, int x, int y, int z)
		{
		}

		// Token: 0x04000079 RID: 121
		public const int Index = 0;
	}
}
