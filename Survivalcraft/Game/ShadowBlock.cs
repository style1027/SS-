using System;
using Engine;
using Engine.Graphics;

namespace Game
{
	// Token: 0x020000F8 RID: 248
	public class ShadowBlock : Block
	{
		// Token: 0x0600050F RID: 1295 RVA: 0x0001D946 File Offset: 0x0001BB46
		public override void DrawBlock(PrimitivesRenderer3D primitivesRenderer, int value, Color color, float size, ref Matrix matrix, DrawBlockEnvironmentData environmentData)
		{
		}

		// Token: 0x06000510 RID: 1296 RVA: 0x0001D948 File Offset: 0x0001BB48
		public override void GenerateTerrainVertices(BlockGeometryGenerator generator, TerrainGeometry geometry, int value, int x, int y, int z)
		{
		}

		// Token: 0x06000511 RID: 1297 RVA: 0x0001D94A File Offset: 0x0001BB4A
		public override int GetShadowStrength(int value)
		{
			return Terrain.ExtractData(value) - 128;
		}

		// Token: 0x06000512 RID: 1298 RVA: 0x0001D958 File Offset: 0x0001BB58
		public static int SetShadowStrength(int data, int shadowStrength)
		{
			shadowStrength = MathUtils.Clamp(shadowStrength, -128, 128);
			return shadowStrength + 128;
		}

		// Token: 0x04000256 RID: 598
		public const int Index = 257;
	}
}
