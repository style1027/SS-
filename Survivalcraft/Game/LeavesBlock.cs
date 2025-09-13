using System;
using System.Collections.Generic;
using Engine;
using Engine.Graphics;

namespace Game
{
	// Token: 0x020000A5 RID: 165
	public abstract class LeavesBlock : AlphaTestCubeBlock
	{
		// Token: 0x0600037B RID: 891 RVA: 0x00016A0D File Offset: 0x00014C0D
		public LeavesBlock(BlockColorsMap blockColorsMap)
		{
			this.m_blockColorsMap = blockColorsMap;
		}

		// Token: 0x0600037C RID: 892 RVA: 0x00016A28 File Offset: 0x00014C28
		public override void GenerateTerrainVertices(BlockGeometryGenerator generator, TerrainGeometry geometry, int value, int x, int y, int z)
		{
			Color color = this.m_blockColorsMap.Lookup(generator.Terrain, x, y, z);
			generator.GenerateCubeVertices(this, value, x, y, z, color, geometry.AlphaTestSubsetsByFace);
		}

		// Token: 0x0600037D RID: 893 RVA: 0x00016A62 File Offset: 0x00014C62
		public override void DrawBlock(PrimitivesRenderer3D primitivesRenderer, int value, Color color, float size, ref Matrix matrix, DrawBlockEnvironmentData environmentData)
		{
			color *= this.m_blockColorsMap.Lookup(environmentData.Temperature, environmentData.Humidity);
			BlocksManager.DrawCubeBlock(primitivesRenderer, value, new Vector3(size), ref matrix, color, color, environmentData);
		}

		// Token: 0x0600037E RID: 894 RVA: 0x00016A9C File Offset: 0x00014C9C
		public override BlockDebrisParticleSystem CreateDebrisParticleSystem(SubsystemTerrain subsystemTerrain, Vector3 position, int value, float strength)
		{
			Color color = this.m_blockColorsMap.Lookup(subsystemTerrain.Terrain, Terrain.ToCell(position.X), Terrain.ToCell(position.Y), Terrain.ToCell(position.Z));
			return new BlockDebrisParticleSystem(subsystemTerrain, position, strength, this.DestructionDebrisScale, color, this.GetFaceTextureSlot(4, value));
		}

		// Token: 0x0600037F RID: 895 RVA: 0x00016AF4 File Offset: 0x00014CF4
		public override void GetDropValues(SubsystemTerrain subsystemTerrain, int oldValue, int newValue, int toolLevel, List<BlockDropValue> dropValues, out bool showDebris)
		{
			if (this.m_random.Bool(0.15f))
			{
				dropValues.Add(new BlockDropValue
				{
					Value = 23,
					Count = 1
				});
				showDebris = true;
				return;
			}
			base.GetDropValues(subsystemTerrain, oldValue, newValue, toolLevel, dropValues, out showDebris);
		}

		// Token: 0x040001B2 RID: 434
		public BlockColorsMap m_blockColorsMap;

		// Token: 0x040001B3 RID: 435
		public Game.Random m_random = new Game.Random();
	}
}
