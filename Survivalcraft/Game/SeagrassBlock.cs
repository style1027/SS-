using System;
using Engine;
using Engine.Graphics;

namespace Game
{
	// Token: 0x020000F3 RID: 243
	public class SeagrassBlock : WaterPlantBlock
	{
		// Token: 0x060004EA RID: 1258 RVA: 0x0001CBF5 File Offset: 0x0001ADF5
		public override int GetFaceTextureSlot(int face, int value)
		{
			if (face < 0)
			{
				return 105;
			}
			return base.GetFaceTextureSlot(face, value);
		}

		// Token: 0x060004EB RID: 1259 RVA: 0x0001CC08 File Offset: 0x0001AE08
		public override void DrawBlock(PrimitivesRenderer3D primitivesRenderer, int value, Color color, float size, ref Matrix matrix, DrawBlockEnvironmentData environmentData)
		{
			BlocksManager.DrawFlatOrImageExtrusionBlock(primitivesRenderer, value, size, ref matrix, null, color * BlockColorsMap.SeagrassColorsMap.Lookup(environmentData.Temperature, environmentData.Humidity), false, environmentData);
		}

		// Token: 0x060004EC RID: 1260 RVA: 0x0001CC44 File Offset: 0x0001AE44
		public override void GenerateTerrainVertices(BlockGeometryGenerator generator, TerrainGeometry geometry, int value, int x, int y, int z)
		{
			Color color = BlockColorsMap.SeagrassColorsMap.Lookup(generator.Terrain, x, y, z);
			generator.GenerateCrossfaceVertices(this, value, x, y, z, color, this.GetFaceTextureSlot(-1, value), geometry.SubsetAlphaTest);
			base.GenerateTerrainVertices(generator, geometry, value, x, y, z);
		}

		// Token: 0x060004ED RID: 1261 RVA: 0x0001CC94 File Offset: 0x0001AE94
		public override BlockDebrisParticleSystem CreateDebrisParticleSystem(SubsystemTerrain subsystemTerrain, Vector3 position, int value, float strength)
		{
			return new BlockDebrisParticleSystem(subsystemTerrain, position, 0.75f * strength, this.DestructionDebrisScale, BlockColorsMap.SeagrassColorsMap.Lookup(subsystemTerrain.Terrain, Terrain.ToCell(position.X), Terrain.ToCell(position.Y), Terrain.ToCell(position.Z)), 104);
		}

		// Token: 0x04000249 RID: 585
		public new const int Index = 233;
	}
}
