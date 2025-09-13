using System;
using Engine;
using Engine.Graphics;

namespace Game
{
	// Token: 0x0200009F RID: 159
	public class KelpBlock : WaterPlantBlock
	{
		// Token: 0x06000366 RID: 870 RVA: 0x00016522 File Offset: 0x00014722
		public override int GetFaceTextureSlot(int face, int value)
		{
			if (face < 0)
			{
				return 104;
			}
			return base.GetFaceTextureSlot(face, value);
		}

		// Token: 0x06000367 RID: 871 RVA: 0x00016534 File Offset: 0x00014734
		public override void DrawBlock(PrimitivesRenderer3D primitivesRenderer, int value, Color color, float size, ref Matrix matrix, DrawBlockEnvironmentData environmentData)
		{
			BlocksManager.DrawFlatOrImageExtrusionBlock(primitivesRenderer, value, size, ref matrix, null, color * BlockColorsMap.KelpColorsMap.Lookup(environmentData.Temperature, environmentData.Humidity), false, environmentData);
		}

		// Token: 0x06000368 RID: 872 RVA: 0x00016570 File Offset: 0x00014770
		public override void GenerateTerrainVertices(BlockGeometryGenerator generator, TerrainGeometry geometry, int value, int x, int y, int z)
		{
			Color color = BlockColorsMap.KelpColorsMap.Lookup(generator.Terrain, x, y, z);
			generator.GenerateCrossfaceVertices(this, value, x, y, z, color, this.GetFaceTextureSlot(-1, value), geometry.SubsetAlphaTest);
			base.GenerateTerrainVertices(generator, geometry, value, x, y, z);
		}

		// Token: 0x06000369 RID: 873 RVA: 0x000165C0 File Offset: 0x000147C0
		public override BlockDebrisParticleSystem CreateDebrisParticleSystem(SubsystemTerrain subsystemTerrain, Vector3 position, int value, float strength)
		{
			return new BlockDebrisParticleSystem(subsystemTerrain, position, 0.75f * strength, this.DestructionDebrisScale, BlockColorsMap.KelpColorsMap.Lookup(subsystemTerrain.Terrain, Terrain.ToCell(position.X), Terrain.ToCell(position.Y), Terrain.ToCell(position.Z)), 104);
		}

		// Token: 0x040001A7 RID: 423
		public new const int Index = 232;
	}
}
