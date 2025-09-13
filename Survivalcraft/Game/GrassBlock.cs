using System;
using Engine;
using Engine.Graphics;

namespace Game
{
	// Token: 0x0200007D RID: 125
	public class GrassBlock : CubeBlock
	{
		// Token: 0x060002FD RID: 765 RVA: 0x00014447 File Offset: 0x00012647
		public override int GetFaceTextureSlot(int face, int value)
		{
			if (face == 4)
			{
				return 0;
			}
			if (face == 5)
			{
				return 2;
			}
			if (Terrain.ExtractData(value) == 0)
			{
				return 3;
			}
			return 68;
		}

		// Token: 0x060002FE RID: 766 RVA: 0x00014464 File Offset: 0x00012664
		public override void DrawBlock(PrimitivesRenderer3D primitivesRenderer, int value, Color color, float size, ref Matrix matrix, DrawBlockEnvironmentData environmentData)
		{
			Color topColor = color * BlockColorsMap.GrassColorsMap.Lookup(environmentData.Temperature, environmentData.Humidity);
			BlocksManager.DrawCubeBlock(primitivesRenderer, value, new Vector3(size), ref matrix, color, topColor, environmentData);
		}

		// Token: 0x060002FF RID: 767 RVA: 0x000144A4 File Offset: 0x000126A4
		public override void GenerateTerrainVertices(BlockGeometryGenerator generator, TerrainGeometry geometry, int value, int x, int y, int z)
		{
			Color topColor = BlockColorsMap.GrassColorsMap.Lookup(generator.Terrain, x, y, z);
			Color topColor2 = BlockColorsMap.GrassColorsMap.Lookup(generator.Terrain, x + 1, y, z);
			Color topColor3 = BlockColorsMap.GrassColorsMap.Lookup(generator.Terrain, x + 1, y, z + 1);
			Color topColor4 = BlockColorsMap.GrassColorsMap.Lookup(generator.Terrain, x, y, z + 1);
			generator.GenerateCubeVertices(this, value, x, y, z, 1f, 1f, 1f, 1f, Color.White, topColor, topColor2, topColor3, topColor4, -1, geometry.OpaqueSubsetsByFace);
		}

		// Token: 0x06000300 RID: 768 RVA: 0x00014547 File Offset: 0x00012747
		public override BlockDebrisParticleSystem CreateDebrisParticleSystem(SubsystemTerrain subsystemTerrain, Vector3 position, int value, float strength)
		{
			return new BlockDebrisParticleSystem(subsystemTerrain, position, strength, this.DestructionDebrisScale, Color.White, 2);
		}

		// Token: 0x04000170 RID: 368
		public const int Index = 8;
	}
}
